using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

// Amostra o piso real na importação da cena do Player e na prévia do Editor.
// O deslocamento de cada ponto depende só de XZ, inclusive nas emendas dos setores.
internal sealed class PisoDasFolhas
{
    const float Passo=.69f;
    const string Pasta="Assets/Mapas/Solana/";
    static Scene cena;
    static Vector4[] pontos;
    readonly Dictionary<Vector2Int,Vector4> piso=new();
    readonly HashSet<Vector2Int> bloqueio=new();

    public static void Limpar()=>pontos=null;
    public static Vector4[] Ler(Scene mapa)
    {
        if (pontos!=null && cena==mapa) return pontos;
        cena=mapa;
        var vias=AssetDatabase.LoadAssetAtPath<Material>(Pasta+"ViasUrbanas.mat");
        var amostra=new PisoDasFolhas();
        foreach (var raiz in mapa.GetRootGameObjects())
        {
            if (raiz.name!="Mapa") continue;
            var ruas=raiz.transform.Find("ruas/Vias");
            if (!ruas) continue;
            foreach (var mf in ruas.GetComponentsInChildren<MeshFilter>())
            {
                if (!mf.sharedMesh || !mf.TryGetComponent<MeshRenderer>(out var r) || !r.enabled) continue;
                if (r.sharedMaterial==vias) amostra.Amostrar(mf);
            }
            var terra=raiz.transform.Find("Terrain");
            if (terra && terra.TryGetComponent<Terrain>(out var terreno) && terreno.terrainData)
                amostra.Passeios(terreno);
        }
        var resultado=new List<Vector4>(amostra.piso.Count);
        foreach (var par in amostra.piso)
        {
            var k=par.Key;
            if (amostra.bloqueio.Contains(k)) continue;
            var p=par.Value;
            bool Pista(int x,int z)=>amostra.piso.TryGetValue(k+new Vector2Int(x,z),out var v) && v.w==0;
            if (p.w==0) p.w=Pista(-2,0)&&Pista(2,0)&&Pista(0,-2)&&Pista(0,2)? .43f:.93f;
            resultado.Add(p);
        }
        return pontos=resultado.ToArray();
    }

    static Vector2 Posicao(int i,int j)
    {
        uint s=unchecked((uint)i*73856093u ^ (uint)j*19349663u);
        s=unchecked((s^(s>>16))*0x7feb352du);
        s=unchecked((s^(s>>15))*0x846ca68bu);
        return new Vector2(i+.05f+(s&65535)*(.9f/65536),j+.05f+(s>>16)*(.9f/65536))*Passo;
    }

    // Na mata, a calçada faz parte do terreno. Usar os dois metros mais
    // próximos da pista, sem avançar até os taludes ou os jardins.
    void Passeios(Terrain terreno)
    {
        var candidatos=new HashSet<Vector2Int>();
        foreach (var par in piso)
        {
            if (par.Value.w!=0) continue;
            for (int j=-3;j<=3;j++)
            for (int i=-3;i<=3;i++)
            {
                var k=par.Key+new Vector2Int(i,j);
                if (i*i+j*j<=10 && !piso.ContainsKey(k) && !bloqueio.Contains(k)) candidatos.Add(k);
            }
        }
        var origem=terreno.transform.position;
        var fim=origem+terreno.terrainData.size;
        foreach (var k in candidatos)
        {
            var p=Posicao(k.x,k.y);
            if (p.x<origem.x || p.y<origem.z || p.x>=fim.x || p.y>=fim.z) continue;
            float y=origem.y+terreno.SampleHeight(new Vector3(p.x,0,p.y));
            if (Abs(y-20)<.015f) piso[k]=new Vector4(p.x,y,p.y,.72f);
        }
    }

    void Amostrar(MeshFilter mf)
    {
        var m=mf.sharedMesh;
        using var leitura=MeshUtility.AcquireReadOnlyMeshData(m);
        var malha=leitura[0];
        using var vertices=new NativeArray<Vector3>(malha.vertexCount,Allocator.Temp);
        using var uv=new NativeArray<Vector2>(malha.vertexCount,Allocator.Temp);
        using var indices=new NativeArray<int>((int)m.GetIndexCount(0),Allocator.Temp);
        malha.GetVertices(vertices);
        malha.GetIndices(indices,0);
        malha.GetUVs(0,uv);
        var matriz=mf.transform.localToWorldMatrix;
        Vector3 P(int i)=>matriz.MultiplyPoint3x4(vertices[indices[i]]);
        for (int k=0;k<indices.Length;k+=3)
        {
            var a=P(k);var b=P(k+1);var c=P(k+2);
            var n=Vector3.Cross(b-a,c-a);
            if (n.y<.00001f) continue;
            // Em ViasUrbanas, UV.x = 0 é asfalto, 1 é passeio e 2 inclui
            // pintura e guias. A margem reserva espaço para a folha inteira.
            float faixa=uv[indices[k]].x;
            bool excluir=faixa>1.5f;
            if (!excluir && Abs(n.x)+Abs(n.z)>.025f*n.y) continue;
            float pad=excluir?.14f:0;
            var de=Vector3.Min(a,Vector3.Min(b,c))-Vector3.one*pad;
            var ate=Vector3.Max(a,Vector3.Max(b,c))+Vector3.one*pad;
            int x0=FloorToInt(de.x/Passo), x1=FloorToInt(ate.x/Passo);
            int z0=FloorToInt(de.z/Passo), z1=FloorToInt(ate.z/Passo);
            var ab=b-a;var ac=c-a;
            float uMin=-pad*ac.magnitude, vMin=-pad*ab.magnitude, limite=n.y+pad*(b-c).magnitude;
            for (int j=z0;j<=z1;j++)
            for (int i=x0;i<=x1;i++)
            {
                var chave=new Vector2Int(i,j);
                var p=Posicao(i,j);
                float dx=p.x-a.x, dz=p.y-a.z;
                float u=dz*ac.x-dx*ac.z, v=dx*ab.z-dz*ab.x;
                if (u<uMin || v<vMin || u+v>limite) continue;
                if (excluir) { bloqueio.Add(chave);continue; }
                float y=a.y+(u*ab.y+v*ac.y)/n.y;
                if (!piso.TryGetValue(chave,out var outro) || y>outro.y)
                    piso[chave]=new Vector4(p.x,y,p.y,faixa);
            }
        }
    }
}
