using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

// Cada árvore mantém o tronco e a copa juntos. Os setores originais
// continuam disponíveis para as cenas anteriores à individualização.
[ScriptedImporter(5, "solanacopas")]
public sealed class SolanaCopas : ScriptedImporter
{
    const string Folder = "Assets/Mapas/Solana/";
    const string Layout = Folder + "Bosque.solanacopas";
    const string Menu = "Tools/ExoBeast/Solana/Aplicar árvores do parque";
    readonly List<Vector3> vertices = new List<Vector3>();
    readonly List<Vector3> normals = new List<Vector3>();
    readonly List<Vector2> uv = new List<Vector2>();
    readonly List<Color32> colors = new List<Color32>();
    readonly List<int> wood = new List<int>(), leaves = new List<int>();
    uint state;
    char species;
    bool distant;
    Color bark, canopy;
    static readonly Vector3 Up = Vector3.up;

    public override void OnImportAsset(AssetImportContext ctx)
    {
        var atlas = new FolhasDoParque().Bake();
        ctx.AddObjectToAsset("folhas", atlas);
        ctx.SetMainObject(atlas);
        var groups = File.ReadLines(ctx.assetPath)
            .Where(s => !string.IsNullOrWhiteSpace(s) && !s.StartsWith("#"))
            .Select(s => s.Split(new[] {' ', '\t'}, StringSplitOptions.RemoveEmptyEntries))
            .GroupBy(row => row[0]);
        foreach (var sector in groups)
        {
            vertices.Clear(); normals.Clear(); uv.Clear(); colors.Clear(); wood.Clear(); leaves.Clear();
            var pieces = new PecasSolana();
            foreach (var row in sector)
            {
                if (row.Length != 8 || !"ABC".Contains(row[1]) || row[1].Length != 1)
                    throw new InvalidDataException(string.Join(" ", row));
                float N(int i) => float.Parse(row[i], CultureInfo.InvariantCulture);
                state = uint.Parse(row[7], CultureInfo.InvariantCulture);
                species = row[1][0];
                var p = new Vector3(N(2), N(3), N(4));
                distant = p.x < -126 || p.z < -118 || p.z > 88;
                int first = vertices.Count;
                Tree(p, N(5), N(6));
                pieces.Range(first, vertices.Count, "Árvore do parque " + sector.Key, p);
            }
            var mesh = new Mesh { name = "16 Parque " + sector.Key };
            if (vertices.Count >= 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            mesh.SetColors(colors);
            mesh.subMeshCount = 2;
            mesh.SetTriangles(wood, 0, false);
            mesh.SetTriangles(leaves, 1);
            var bounds = mesh.bounds;
            bounds.Expand(.65f);
            mesh.bounds = bounds;
            pieces.Export(ctx,mesh,true);
            mesh.UploadMeshData(true);
            ctx.AddObjectToAsset(mesh.name, mesh);
        }
    }

    float Range(float a, float b)
    {
        state = unchecked(state * 1664525u + 1013904223u);
        return Lerp(a, b, (state >> 8) * (1f / 16777216f));
    }

    static Vector3 Ray(float angle) => new Vector3(Cos(angle), 0, Sin(angle));

    // O pai do setor tem a rotação -90° em X do FBX.
    static Vector3 Local(Vector3 world) => new Vector3(world.x, -world.z, world.y);

    void Vertex(Vector3 p, Vector3 n, Vector2 tex, Color color, float movement)
    {
        vertices.Add(Local(p));
        normals.Add(Local(n.normalized));
        uv.Add(tex);
        color.a = movement;
        colors.Add(color);
    }

    // Anéis orientados pela tangente. A base mais larga forma raízes estilizadas.
    void Limb(Vector3[] points, float[] radii, int sides, bool trunk = false)
    {
        // Um ponto de Catmull-Rom entre anéis suaviza as curvas mais visíveis.
        if (!distant && (trunk || sides == 6))
        {
            var curve = new Vector3[points.Length * 2 - 1];
            var widths = new float[curve.Length];
            for (int k = 0; k < points.Length - 1; k++)
            {
                curve[2*k] = points[k];
                widths[2*k] = radii[k];
                curve[2*k+1] = (9*(points[k]+points[k+1])-points[Max(0,k-1)]-points[Min(points.Length-1,k+2)]) / 16;
                widths[2*k+1] = .5f*(radii[k]+radii[k+1]);
            }
            curve[curve.Length-1] = points[points.Length-1];
            widths[curve.Length-1] = radii[radii.Length-1];
            points = curve;
            radii = widths;
        }
        Vector3 basis = Vector3.right;
        float phase = Range(0, 2 * PI);
        for (int i = 0; i < points.Length; i++)
        {
            int offset = vertices.Count;
            var axis = (points[Min(points.Length-1, i+1)] - points[Max(i-1, 0)]).normalized;
            if (i == 0 && Abs(axis.x) > .86f) basis = Vector3.forward;
            basis = Vector3.ProjectOnPlane(basis, axis).normalized;
            var across = Vector3.Cross(axis, basis);
            for (int j = 0; j < sides; j++)
            {
                float angle = phase + j * (2 * PI / sides);
                var normal = basis * Cos(angle) + across * Sin(angle);
                float root = trunk ? .26f * Cos(angle * 4) * (1-SmoothStep(0,1,InverseLerp(.97f,2.24f,points[i].y - points[0].y))) : 0;
                var point = points[i] + normal * (radii[i] * (1 + root));
                float tone = (trunk && i < 3 ? .82f : 1) * (.98f + .092f * Cos(angle * 3 + i * .52f));
                Vertex(point, normal, new Vector2(Cos(angle), Sin(angle)), bark * tone, 0);
                if (i == 0) continue;
                int a = offset + j, b = offset + (j + 1) % sides;
                wood.Add(a - sides); wood.Add(b - sides); wood.Add(a);
                wood.Add(a); wood.Add(b - sides); wood.Add(b);
            }
        }
    }

    void Tree(Vector3 p, float h, float radius)
    {
        bool oak = species == 'B', violet = species == 'C';
        bark = oak ? new Color(.347f,.228f,.226f) : violet ? new Color(.418f,.286f,.258f) : new Color(.594f,.443f,.349f);
        bark *= Range(.84f, 1.12f);
        canopy = oak ? Color.Lerp(new Color(.084f,.355f,.274f), new Color(.246f,.488f,.19f), Range(0,1))
                     : Color.Lerp(new Color(.232f,.456f,.214f), new Color(.474f,.633f,.182f), Range(0,1));
        if (violet) canopy = Color.Lerp(canopy, new Color(.09f,.24f,.254f), .54f);
        float yaw = Range(0, 2*PI);
        var drift = Ray(yaw) * (h * (violet ? .129f : Range(.031f,.077f)));
        var bow = Ray(yaw + Range(1.45f,2.7f)) * (h * (oak ? .072f : .044f));
        float girth = Clamp(h * (oak ? .042f : .0315f), .184f, .68f) * Range(.87f,1.12f);
        float fork = h * (oak ? .355f : violet ? .402f : .464f);
        Vector3 hub = p + Up * fork + drift * .74f - bow * .13f;
        Vector3 elbow = p + Up * (fork * .59f) + drift * .31f + bow * .48f;
        var top = p + Up * (h * .834f) + drift + bow * .65f;
        Limb(new[] {p - Up * .88f, p + Up * .09f, p + Up * (fork * .254f) + bow * .26f,
                    elbow, hub, Vector3.Lerp(hub,top,.51f) - bow*.3f, top},
             new[] {girth*1.72f,girth*1.49f,girth,girth*.89f,girth*.78f,girth*.46f,girth*.082f},
             distant ? 6 : 10, true);

        int arms = distant ? 4 : oak ? 6 : 5;
        float mass = radius * (oak ? .564f : .49f);
        for (int i = 0; i < arms; i++)
        {
            float t = (i + .5f) / arms;
            float angle = yaw + i * 2.4f + Range(-.25f,.25f);
            var dir = Ray(angle);
            var bend = Ray(angle + 1.57f) * Range(-.29f,.29f) * radius;
            var root = t < .4f ? Vector3.Lerp(elbow, hub, .46f + 1.35f*t)
                              : Vector3.Lerp(hub, top, (t-.4f) * .63f);
            float level = (oak ? .503f : .584f) + t * (oak ? .284f : .22f) + Range(-.042f,.04f);
            var end = p + drift + dir * radius * Range(.444f,.648f) + Up * h * level;
            var middle = Vector3.Lerp(root, end, .54f) + bend * .35f - Up * h * .037f;
            float r = girth * (.52f - .21f*t);
            Limb(new[] {root, Vector3.Lerp(root,middle,.49f) + bend*.17f + Up*h*.018f, middle, end},
                 new[] {r*1.13f,r*.8f,r*.538f,.021f}, distant ? 4 : 6);
            var side = middle + Ray(angle + (i % 2 == 0 ? .94f : -.94f)) * radius * .436f + Up * h * .145f;
            if (!distant)
                Limb(new[] {middle, Vector3.Lerp(middle,side,.57f) - Up*.081f, side},
                     new[] {r*.5f,r*.31f,.024f}, 4);
            Cluster(end, mass * Range(.82f,1.12f), t, angle, false);
            if (!distant) Cluster(side, mass * .68f, t, angle + 1.12f, true);
        }
        Cluster(top, mass * 1.17f, 1, yaw, false);
    }

    // Cada tufo tem ramos inclinados em torno de um centro, mais um teto
    // para a câmera aérea. As normais acompanham o volume e não cada plano.
    static readonly int[] Crown={0,2,4,2,3,4,3,1,4,1,0,4};

    void Cluster(Vector3 center, float radius, float level, float yaw, bool small)
    {
        float flatten = species == 'B' ? .74f : .64f;
        int sprays = small ? 5 : distant ? 7 : 12;
        Color tint = canopy * (Range(.86f, 1.1f) * (.78f + .25f * level));
        for (int i = 0; i < sprays; i++)
        {
            float fraction = i / (float)(sprays - 1);
            float angle = yaw + i * 2.4f + Range(-.18f,.18f);
            float tilt = i == sprays-1 ? 1.48f : Lerp(-.71f, 1.24f, fraction);
            var dir = Ray(angle);
            var normal = dir * Cos(tilt) + Up * Sin(tilt);
            var right = Ray(angle + PI * .5f);
            var vertical = Up * Cos(tilt) - dir * Sin(tilt);
            float roll = Range(-.42f,.42f);
            Vector3 Scale(Vector3 v) => new Vector3(v.x,v.y*flatten,v.z) * radius;
            var h = Scale(right * Cos(roll) + vertical * Sin(roll)) * Range(.81f,1.075f);
            var v = Scale(vertical * Cos(roll) - right * Sin(roll)) * Range(.8f,1.05f);
            var origin = center + Scale(normal) * Range(.416f,.667f);
            int tile = species == 'A' ? (int)Range(0,2) :
                       species == 'B' ? (int)Range(2,5) : (int)Range(5,8);
            if (species == 'C' && tile != 5)
            {
                // Os cachos pendem na periferia da copa.
                origin += Scale(normal)*.17f;
                h *= .84f;
                v *= .89f;
            }
            float sway = Range(.47f,.88f);
            int first = vertices.Count;
            void Point(int a, int b)
            {
                var edge = h*a + v*b;
                var n = normal + edge * (.98f / radius) + Up * (.094f + level * .14f);
                var tex = new Vector2((tile % 4 + .5f + .493f * a)*.25f, (tile / 4 + .5f + .493f * b)*.5f);
                Vertex(origin+edge, n, tex, tint, sway*(b<0 ? .63f : 1));
            }
            Point(-1,-1); Point(1,-1); Point(-1,1); Point(1,1);
            // Uma almofada de folhas convexa, com a mesma silhueta e UV
            // no contorno. As abas mais baixas continuam leves.
            if (!distant && (fraction>.42f || i==1))
            {
                var mid=origin+Scale(normal)*.39f;
                var tex=new Vector2((tile%4+.5f)*.25f,(tile/4+.5f)*.5f);
                Vertex(mid, normal+Up*.19f, tex, tint*1.065f, sway*.815f);
                foreach(int j in Crown)leaves.Add(first+j);
                continue;
            }
            leaves.Add(first); leaves.Add(first+2); leaves.Add(first+1);
            leaves.Add(first+1); leaves.Add(first+2); leaves.Add(first+3);
        }
    }

    [MenuItem(Menu, true)]
    static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path == "Assets/Cenas/CenaMapaNOVO.unity";

    [MenuItem(Menu)]
    internal static void Apply()
    {
        if (!Available()) return;
        var district = GameObject.Find("Solana/Distrito");
        var targets = district.GetComponentsInChildren<MeshFilter>(true)
            .Where(f => f.name.StartsWith("16 Parque ", StringComparison.Ordinal)).ToArray();
        var meshes = AssetDatabase.LoadAllAssetsAtPath(Layout).OfType<Mesh>().Where(m=>!PecasSolana.IsPart(m)).ToDictionary(m => m.name);
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Layout);
        if (!atlas || targets.Length != 15 || meshes.Count != targets.Length ||
            targets.Any(f => !meshes.ContainsKey(f.name) || !f.GetComponent<MeshRenderer>()))
            throw new InvalidDataException("Verifique os setores do parque e o arquivo de plantio.");

        Material Surface(string name)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + name + ".shader");
            if (!shader || ShaderUtil.ShaderHasError(shader)) throw new InvalidDataException(name);
            var path = Folder + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }
        var trunks = Surface("Troncos");
        var foliage = Surface("Copas");
        foliage.SetTexture("_Ramos", atlas);
        EditorUtility.SetDirty(foliage);
        AssetDatabase.SaveAssetIfDirty(foliage);
        foreach (var f in targets)
        {
            var renderer = f.GetComponent<MeshRenderer>();
            Undo.RecordObjects(new UnityEngine.Object[]{ f, renderer }, "Aplicar árvores do parque");
            f.sharedMesh = meshes[f.name];
            renderer.sharedMaterials = new[] { trunks, foliage };
            PrefabUtility.RecordPrefabInstancePropertyModifications(f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }
        EditorSceneManager.MarkSceneDirty(district.scene);
        Debug.Log("Solana | Parque com " + meshes.Count + " setores e " +
                  meshes.Values.Sum(m => (long)(m.GetIndexCount(0)+m.GetIndexCount(1))/3) + " triângulos.");
    }
}
