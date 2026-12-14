using System;
using System.IO;
using System.Globalization;
using UnityEditor.AssetImporters;
using UnityEngine;

// O importador só prepara primitivos em 3D. A forma visível depende da
// umidade e do campo de vento que o shader avalia em coordenadas do mundo.
[ScriptedImporter(1, "solanaceu")]
public sealed class SolanaNuvens : ScriptedImporter
{
    const int N = 256, H = 64, Passo = 16;
    const float Alcance = 112;
    uint estado;
    byte[] distancias;

    float Sorte()
    {
        estado = unchecked(1664525u * estado + 1013904223u);
        return (estado >> 8) * (1f / 16777216f);
    }

    public override void OnImportAsset(AssetImportContext ctx)
    {
        var linhas = File.ReadAllLines(ctx.assetPath);
        estado = uint.Parse(linhas[0], CultureInfo.InvariantCulture);
        var mapa = new Texture3D(N,H,N,TextureFormat.R8,false)
        {
            name = "Relevo", wrapMode = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        distancias = new byte[N*H*N];
        for (int i = 1; i < linhas.Length; i++)
        {
            var s = linhas[i].Trim();
            if (s.Length == 0 || s[0] == '#') continue;
            var a = Array.ConvertAll(s.Split(new[]{' ','\t'}, StringSplitOptions.RemoveEmptyEntries),
                n => float.Parse(n, CultureInfo.InvariantCulture));
            if (a.Length != 6) throw new InvalidDataException($"Linha {i+1}: informar centro e raios XYZ.");
            Grupo(new Vector3(a[0],a[1],a[2]), new Vector3(a[3],a[4],a[5]));
        }
        mapa.SetPixelData(distancias,0);
        mapa.Apply(false,true);
        distancias = null;
        ctx.AddObjectToAsset("Relevo",mapa);
        ctx.SetMainObject(mapa);

        // Lattice periódico. RGB serve para deslocamento vetorial, A para erosão.
        var ruido = new Texture3D(64,64,64,TextureFormat.RGBA32,true)
        {
            name = "Turbulencia", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear
        };
        var dados = new byte[64*64*64*4];
        for (int i = 0; i < dados.Length; ++i) dados[i] = (byte)(Sorte()*256);
        ruido.SetPixelData(dados,0);
        ruido.Apply(true,true);
        ctx.AddObjectToAsset("Turbulencia",ruido);
    }

    void Grupo(Vector3 centro, Vector3 raios)
    {
        Elipsoide(centro,raios);
        for (int i=0; i<23; i++)
        {
            float angulo = i*2.399963f;
            float altura = 1.72f*Sorte()-.72f;
            float largura = Mathf.Sqrt(1-altura*altura);
            Vector3 normal = new Vector3(Mathf.Cos(angulo)*largura, altura, Mathf.Sin(angulo)*largura);
            var meio = centro + Vector3.Scale(normal,raios)*(.77f+.17f*Sorte());
            var r = raios*(.19f+.25f*Sorte());
            Elipsoide(meio,r);
            if (r.x < 40) continue;
            for (int k=0; k<4; k++)
            {
                var v = new Vector3(Sorte()-.5f,Sorte()-.4f,Sorte()-.5f).normalized;
                var pos = meio + .86f*Vector3.Scale(v,r);
                Elipsoide(pos,r*(.23f+.26f*Sorte()));
            }
        }
    }

    void Elipsoide(Vector3 c, Vector3 r)
    {
        // Distância assinada aproximada. Apenas X e Z se repetem.
        float raio = Mathf.Min(r.x,r.y,r.z);
        float fim = 1+Mathf.Min(Alcance/raio,2.3f);
        Vector3 largura = r*fim;
        var lo = Vector3Int.FloorToInt((c-largura)/Passo);
        var hi = Vector3Int.CeilToInt((c+largura)/Passo);
        for(int z=lo.z;z<=hi.z;z++)
        {
            float dz = ((z+.5f)*Passo-c.z)/r.z;
            for(int y=Math.Max(lo.y,0); y<=Math.Min(H-1,hi.y);y++)
            {
                float dy = ((y+.5f)*Passo-c.y)/r.y;
                float yz = dz*dz + dy*dy;
                if(yz >= fim*fim) continue;
                int linha = (((z+N/2)&(N-1))*H+y)*N;
                for(int x=lo.x;x<=hi.x;x++)
                {
                    float dx = ((x+.5f)*Passo-c.x)/r.x;
                    float d = dx*dx + yz;
                    if(d >= fim*fim) continue;
                    float valor = 127.5f + (1-Mathf.Sqrt(d))*(127.5f*raio/Alcance);
                    int p = linha + ((x+N/2)&(N-1));
                    if(valor > distancias[p]) distancias[p] = (byte)Math.Min(255,valor+.5f);
                }
            }
        }
    }
}
