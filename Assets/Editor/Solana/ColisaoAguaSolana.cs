using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

// Malhas exclusivamente físicas. Os renderizadores continuam usando as originais.
[ScriptedImporter(1, "solanaagua")]
public sealed class ColisaoAguaSolana : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext ctx)
    {
        var paths = File.ReadAllLines(ctx.assetPath);
        foreach (var path in paths)
            ctx.DependsOnArtifact(path);

        var fountain = AssetDatabase.LoadAllAssetsAtPath(paths[0]).OfType<Mesh>().ToArray();
        var bowl = fountain.Single(m => m.name == "FonteBlueBay");
        var core = fountain.Single(m => m.name == "Colisão da bacia");
        var intake = AssetDatabase.LoadAllAssetsAtPath(paths[1]).OfType<Mesh>()
            .Single(m => m.name == "Captação Aqua 06");

        var root = new TextAsset(string.Join("\n", paths)) { name = "Colisões das fontes e da captação" };
        ctx.AddObjectToAsset("origem", root);
        ctx.SetMainObject(root);

        // O núcleo existente é um prisma regular maciço. Só descartar faces
        // inteiras dentro do círculo inscrito, com folga nas tampas e laterais.
        const int sides = 32;
        var bounds = core.bounds;
        var profile = core.vertices;
        float radius = bounds.extents.x;
        if (profile.Length != 2 * sides || profile.Any(p =>
            Mathf.Abs(new Vector2(p.x, p.z).magnitude - radius) > .0001f ||
            Mathf.Abs(Mathf.Abs(p.y - bounds.center.y) - bounds.extents.y) > .0001f))
            throw new InvalidDataException("Revisar o perfil do núcleo das fontes.");

        float inner = radius * Mathf.Cos(Mathf.PI / sides) - .001f;
        bool Inside(Vector3 v) => v.y > bounds.min.y + .001f && v.y < bounds.max.y - .001f &&
                                  v.x * v.x + v.z * v.z < inner * inner;
        ctx.AddObjectToAsset("bacia", Build(bowl, "Bacia externa",
            (a, b, c) => !(Inside(a) && Inside(b) && Inside(c))));

        // Dividir no vão entre as duas estações. Mantém as 20 faces dos tubos,
        // luvas e anéis, inclusive as saliências que sustentam a cápsula.
        float mid = intake.bounds.center.z;
        bool North(Vector3 a, Vector3 b, Vector3 c)
        {
            if ((a.z > mid) != (b.z > mid) || (a.z > mid) != (c.z > mid))
                throw new InvalidDataException("A captação passou a cruzar o vão entre os reservatórios.");
            return a.z > mid;
        }
        ctx.AddObjectToAsset("norte", Build(intake, "Captação norte", North));
        ctx.AddObjectToAsset("sul", Build(intake, "Captação sul", (a, b, c) => !North(a, b, c)));
    }

    static Mesh Build(Mesh source, string name, Func<Vector3, Vector3, Vector3, bool> keep)
    {
        var vertices = source.vertices;
        var indices = source.triangles;
        var positions = new List<Vector3>();
        var faces = new List<int>();
        var map = new Dictionary<Vector3, int>();

        // Compartilhar somente posições exatamente iguais, sem arredondamento.
        void Add(Vector3 p)
        {
            if (!map.TryGetValue(p, out int index))
            {
                index = positions.Count;
                positions.Add(p);
                map.Add(p, index);
            }
            faces.Add(index);
        }

        for (int i = 0; i < indices.Length; i += 3)
        {
            var a = vertices[indices[i]];
            var b = vertices[indices[i + 1]];
            var c = vertices[indices[i + 2]];
            if (!keep(a, b, c)) continue;
            Add(a);
            Add(b);
            Add(c);
        }

        if (faces.Count == 0) throw new InvalidDataException("Colisão vazia em " + name);
        var mesh = new Mesh { name = name };
        mesh.SetVertices(positions);
        mesh.SetTriangles(faces, 0);
        return mesh;
    }
}
