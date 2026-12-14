using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;
using static UnityEngine.Mathf;

// As duas peças compartilham o mesmo atlas. O eixo +Z do poste aponta para a pista.
// Os pivôs são o centro das sapatas, no nível do passeio, em metros.
[ScriptedImporter(1, "solanaluz")]
public sealed class LuzSolana : ScriptedImporter
{
    enum Finish { Marinho, Petroleo, Latao, Sombra, Estrias, Opala, Lente, Brasao }
    const int Tile = 128;
    const float Tau = 2 * PI;
    readonly List<Vector3> positions = new(), normals = new();
    readonly List<Vector2> uv = new();
    readonly List<int> triangles = new();
    static readonly Vector3 Up = Vector3.up, X = Vector3.right, Z = Vector3.forward;

    public override void OnImportAsset(AssetImportContext ctx)
    {
        var palette = new Dictionary<Finish, Color>();
        foreach (var line in File.ReadLines(ctx.assetPath))
        {
            var s = line.Trim();
            if (s.Length == 0 || s.StartsWith("#")) continue;
            var pair = s.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (pair.Length != 2 || !ColorUtility.TryParseHtmlString("#"+pair[1], out var tone))
                throw new InvalidDataException(s);
            palette.Add(Enum.Parse<Finish>(pair[0]), tone);
        }
        var atlas = Paint(palette);
        ctx.AddObjectToAsset("Esmalte", atlas);
        ctx.SetMainObject(atlas);
        Street();
        Export(ctx, "Poste da avenida");
        Plaza();
        Export(ctx, "Lanterna da praça");
    }

    // Cada faixa da malha ocupa a região interna de um ladrilho. Oito texels
    // de sangria preservam a cor das juntas nas primeiras reduções de mip.
    static Texture2D Paint(Dictionary<Finish, Color> palette)
    {
        var tex = new Texture2D(Tile*4, Tile*2, TextureFormat.RGBA32, true)
            { name = "Esmalte e opalina", wrapMode = TextureWrapMode.Clamp,
              filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        var pixels = new Color32[tex.width*tex.height];
        var random = new System.Random(18011);
        foreach (Finish finish in Enum.GetValues(typeof(Finish)))
        for (int y=0; y<Tile; ++y)
        for (int x=0; x<Tile; ++x)
        {
            float u=Clamp01((x-7.5f)/(Tile-16)), v=Clamp01((y-7.5f)/(Tile-16));
            float grain=((float)random.NextDouble()-.5f)*.037f;
            float bevel = Min(v,1-v);
            float edge = SmoothStep(.74f,1,bevel*11);
            float sheen = Pow(Abs(Sin(PI*u)),6);
            float line = Exp(-Abs(v-.91f)*92);
            var color = palette[finish];
            // O alfa do atlas é a emissão, independente da cor e da luz direcional.
            float glow = 0;
            switch (finish)
            {
                case Finish.Opala:
                case Finish.Lente:
                    float groove=Pow(Abs(Cos(u*PI*7)),10);
                    float soft=Sin(v*PI)*(.8f+.2f*sheen);
                    color=Color.Lerp(color,new Color(1,.994f,.864f),soft*.8f);
                    color*=.85f+.15f*edge-.052f*groove;
                    glow=.71f+.21f*soft-.13f*groove;
                    break;
                case Finish.Estrias:
                    float flute=Sin(Tau*u);
                    color*=edge*(.93f+.145f*flute+.11f*sheen+grain);
                    color+=new Color(.055f,.104f,.081f)*Pow(Max(0,flute),12);
                    break;
                case Finish.Brasao:
                    // Medalhão do passeio. Sol baixo sobre duas ondas de latão.
                    float dx=u-.5f, dy=(v-.53f)*1.37f;
                    float wave=.036f*Sin(2*Tau*u);
                    float band=dy-wave;
                    bool mark=(dx*dx+dy*dy<.034f && band>-.03f)
                        || (Abs(dx)<.3f && (Abs(band+.106f)<.021f || Abs(band+.196f)<.017f));
                    color=mark ? palette[Finish.Latao] : color*(.79f+.27f*sheen);
                    color*=edge+grain;
                    break;
                case Finish.Latao:
                    color*=edge*(.84f+.18f*sheen+.18f*v+.22f*line+grain);
                    break;
                default:
                    color*=edge*(.935f+.09f*sheen+.17f*line+grain);
                    color+=new Color(.028f,.049f,.073f)*v;
                    break;
            }
            color.a=glow;
            pixels[((int)finish/4*Tile+y)*tex.width+(int)finish%4*Tile+x]=color;
        }
        tex.SetPixels32(pixels);
        tex.Apply(true,true);
        return tex;
    }

    void Export(AssetImportContext ctx, string title)
    {
        var mesh = new Mesh { name=title };
        mesh.SetVertices(positions);
        mesh.SetNormals(normals);
        mesh.SetUVs(0,uv);
        mesh.SetTriangles(triangles,0);
        mesh.UploadMeshData(true);
        ctx.AddObjectToAsset(title,mesh);
        positions.Clear(); normals.Clear(); uv.Clear(); triangles.Clear();
    }

    void Vertex(Vector3 p, Vector3 n, Finish finish, float u, float v)
    {
        positions.Add(p);
        normals.Add(n);
        uv.Add(new Vector2(((int)finish%4 + .0625f + .875f*u)*.25f,
                           ((int)finish/4 + .0625f + .875f*v)*.5f));
    }

    // O mesmo corte forma o fuste cônico, os anéis planos e as curvas do braço.
    void Strip(Vector3 a, Vector3 b, Vector3 side, Vector3 va, Vector3 vb,
               float r, float s, Finish finish, int count)
    {
        for (int i=0; i<count; ++i)
        {
            float t0=(i-.5f)*Tau/count, t1=(i+.5f)*Tau/count;
            Vector3 Rim(Vector3 v, float theta) => side*Cos(theta)+v*Sin(theta);
            Vector3 p=a+Rim(va,t0)*r, q=a+Rim(va,t1)*r;
            Vector3 t=b+Rim(vb,t0)*s, w=b+Rim(vb,t1)*s;
            var n=Vector3.Cross(w-p,t-q).normalized;
            int k=positions.Count;
            int repeat=finish==Finish.Brasao ? 3 : 1;
            float u=(i%repeat)/(float)repeat;
            Vertex(p,n,finish,u,0); Vertex(q,n,finish,u+1f/repeat,0);
            Vertex(w,n,finish,u+1f/repeat,1); Vertex(t,n,finish,u,1);
            if (r>0) { triangles.Add(k); triangles.Add(k+1); triangles.Add(k+2); }
            if (s>0) { triangles.Add(k); triangles.Add(k+2); triangles.Add(k+3); }
        }
    }

    // A cor de cada seção vale até a próxima mudança de raio.
    void Profile(Vector3 origin, int count, float depth,
                 params (float y, float r, Finish finish)[] rings)
    {
        for (int i=0; i+1<rings.Length; ++i)
        {
            var a=rings[i]; var b=rings[i+1];
            Strip(origin+Up*a.y,origin+Up*b.y,X,-Z*depth,-Z*depth,a.r,b.r,a.finish,count);
        }
    }

    void Pipe(Vector3 a, Vector3 b, float radius, Finish finish, int sides=8)
    {
        Vector3 along=(b-a).normalized;
        Vector3 side=Abs(along.x)<.9f ? X : Z;
        Vector3 v=Vector3.Cross(along,side).normalized;
        side=Vector3.Cross(v,along);
        Strip(a,a,side,v,v,0,radius,finish,sides);
        Strip(a,b,side,v,v,radius,radius,finish,sides);
        Strip(b,b,side,v,v,radius,0,finish,sides);
    }

    const Finish Blue=Finish.Marinho, Green=Finish.Petroleo, Gold=Finish.Latao,
                 Dark=Finish.Sombra, Flute=Finish.Estrias, Glass=Finish.Opala;
    void Column(float width, float scale, float height, float radius)
    {
        Profile(Vector3.zero,12,1,
            (-.16f,0,Dark),(-.16f,.345f*width,Blue),(.10f*scale,.345f*width,Green),
            (.16f*scale,.309f*width,Gold),(.20f*scale,.309f*width,Blue),
            (.26f*scale,.28f*width,Finish.Brasao),(.81f*scale,.245f*width,Green),
            (.88f*scale,.264f*width,Gold),(.926f*scale,.264f*width,Green),
            (1.04f*scale,.199f*width,Dark),(1.04f*scale,.168f*width,Flute),
            (height-.26f,radius,Green),(height-.23f,radius*1.34f,Gold),
            (height-.16f,radius*1.34f,Green),(height,radius*1.15f,Blue),(height,0,Blue));
    }

    void Street()
    {
        Column(1,1.13f,7.52f,.112f);
        // Braço curvo de seção decrescente e tirante por dentro da curva.
        Vector3 Point(float angle) => Up*(7.5f+1.24f*Sin(angle))+Z*(1.24f-1.24f*Cos(angle));
        Vector3 Normal(float angle) => Up*Sin(angle)-Z*Cos(angle);
        for (int i=0; i<8; ++i)
        {
            float a=i*PI/16, b=(i+1)*PI/16;
            Strip(Point(a),Point(b),X,Normal(a),Normal(b),
                .118f-.003f*i,.115f-.003f*i,Green,8);
        }
        Vector3 Shoulder(float z) => Up*8.74f+Z*z;
        Pipe(Shoulder(1.24f),Shoulder(3.1f),.094f,Green);
        Pipe(Shoulder(1.22f),Shoulder(1.35f),.115f,Gold);
        Pipe(Shoulder(2.35f),Shoulder(2.48f),.115f,Gold);
        Pipe(Up*6.73f,Up*6.93f,.149f,Green,12);
        Pipe(Up*6.84f,Shoulder(1.94f),.051f,Gold,6);
        Pipe(Shoulder(1.84f),Shoulder(2.01f),.116f,Blue);
        // Remate em sino achatado com difusor estriado sob o beiral.
        Profile(Z*3.06f,12,1.47f,
            (8.012f,0,Finish.Lente),(8.039f,.23f,Finish.Lente),
            (8.112f,.362f,Glass),(8.202f,.391f,Dark),(8.202f,.485f,Gold),
            (8.266f,.485f,Green),(8.30f,.451f,Green),(8.43f,.362f,Blue),
            (8.566f,.158f,Gold),(8.612f,.158f,Green),(8.65f,.126f,Green),
            (8.795f,.126f,Gold),(8.85f,.089f,Gold),(8.85f,0,Gold));
    }

    void Plaza()
    {
        Column(.61f,.66f,2.82f,.076f);
        Profile(Vector3.zero,12,1,
            (2.785f,0,Green),(2.785f,.094f,Green),(2.96f,.283f,Gold),
            (3.016f,.283f,Dark),(3.016f,.237f,Glass),(3.624f,.303f,Blue),
            (3.624f,.383f,Gold),(3.676f,.383f,Green),(3.721f,.343f,Green),
            (3.847f,.162f,Blue),(3.88f,.083f,Gold),(3.925f,.083f,Gold),
            (3.995f,.024f,Gold),(3.995f,0,Gold));
        for (int i=0; i<6; ++i)
        {
            float a=Tau*(i+.25f)/6;
            var radial=X*Cos(a)+Z*Sin(a);
            Pipe(Up*3+radial*.24f,Up*3.64f+radial*.309f,.022f,Blue,5);
        }
    }
}

