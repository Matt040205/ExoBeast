using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

// Cada peça é um subasset do importador de origem. O Transform pertence à
// cena, inclusive depois de renomear, duplicar ou trocar uma peça de grupo.
internal sealed class PecasSolana
{
    const string Prefix="Peça · ";
    const string Remainder="Base · ";
    internal static bool IsPart(Mesh mesh)=>mesh.name.StartsWith(Prefix,StringComparison.Ordinal)
        || mesh.name.StartsWith(Remainder,StringComparison.Ordinal);
    internal static string BaseName(string group)=>Remainder+group;

    internal static Material[] Materials(Mesh part,Material[] slots)=>
        part.name.Substring(part.name.LastIndexOf(' ')+1).Select(i=>slots[i-'0']).ToArray();

    // A cena convertida não deve reinstalar os antigos lotes sobre peças
    // editadas à mão. A verificação inclui peças desativadas e renomeadas.
    internal static bool Editable(Transform root)=>root.GetComponentsInChildren<MeshFilter>(true)
        .Any(f=>f.sharedMesh && IsPart(f.sharedMesh));

    readonly struct Part
    {
        internal readonly string title;
        internal readonly Vector3 pivot;
        internal Part(string title, Vector3 pivot){this.title=title;this.pivot=pivot;}
    }

    readonly List<Part> parts=new(){default};
    readonly List<int> owner=new();

    // Durante a modelagem os vértices de cada peça são contíguos. O molde
    // original das floreiras também permite marcar vértices avulsos.
    internal int Add(string name,Vector3 pivot)
    {
        parts.Add(new Part(name,pivot));
        return parts.Count-1;
    }
    internal void Mark(int index,int part)
    {
        while(owner.Count<=index)owner.Add(0);
        owner[index]=part;
    }
    internal void Range(int start,int end,string name,Vector3 pivot)
    {
        if(end<=start)throw new InvalidDataException(name+" sem geometria");
        int id=Add(name,pivot);
        for(int i=start;i<end;i++)Mark(i,id);
    }
    internal static Vector3 World(Vector3 v)=>new Vector3(v.x,v.z,-v.y);

    internal static void CopyGlass(Mesh.MeshData data,Mesh target)
    {
        if(!data.HasVertexAttribute(VertexAttribute.TexCoord2))return;
        using var tag=new NativeArray<Vector2>(data.vertexCount,Allocator.TempJob);
        data.GetUVs(2,tag);
        target.SetUVs(2,tag);
    }

    // Mantém cor de vértice, movimento, UV, normais e ordem dos materiais.
    // Partes locais usam Y para cima. A base continua no referencial do FBX.
    internal void Export(AssetImportContext ctx, Mesh mesh, bool fbx=false,
                         Func<Vector3,int> region=null,bool collision=false)
    {
        if(parts.Count==1)return;
        var pos=mesh.vertices;
        var normal=mesh.normals;
        var colors=mesh.colors32;
        var uv=mesh.uv;
        var glass=mesh.uv3;
        bool hasUV=uv.Length==pos.Length;
        var batches=new List<int>[parts.Count,mesh.subMeshCount];
        int Owner(int i)=>i<owner.Count?owner[i]:0;
        for(int sub=0;sub<mesh.subMeshCount;sub++)
        {
            var indices=mesh.GetTriangles(sub);
            for(int t=0;t<indices.Length;t+=3)
            {
                int a=indices[t],b=indices[t+1],c=indices[t+2];
                int id=Owner(a);
                if(region!=null)
                {
                    id=region(World((pos[a]+pos[b]+pos[c])/3));
                    if(id<0)continue;
                }
                else if(Owner(b)!=id||Owner(c)!=id)
                    throw new InvalidDataException("Triângulo entre duas peças em "+mesh.name);
                var list=batches[id,sub]??=new List<int>();
                list.Add(a); list.Add(b); list.Add(c);
            }
        }
        for(int i=0;i<parts.Count;i++)
        {
            var channels=Enumerable.Range(0,mesh.subMeshCount).Where(j=>batches[i,j]!=null).ToArray();
            if(channels.Length==0)
            {
                if(i==0)continue;
                throw new InvalidDataException("Peça vazia em "+mesh.name+" · "+parts[i].title);
            }
            var piece=parts[i];
            var p=piece.pivot;
            // A chave só depende da origem lógica da peça. Não usa o índice
            // na lista, o nome do GameObject ou a posição atual na cena.
            string id=i==0?BaseName(mesh.name):Prefix+piece.title+
                FormattableString.Invariant($" · {p.x:0.###} {p.y:0.###} {p.z:0.###}");
            var map=new Dictionary<int,int>();
            var source=new List<int>();
            foreach(int ch in channels)
            {
                var list=batches[i,ch];
                for(int j=0;j<list.Count;j++)
                {
                    int old=list[j];
                    if(!map.TryGetValue(old,out int k))
                    {
                        k=source.Count;
                        source.Add(old);
                        map.Add(old,k);
                    }
                    list[j]=k;
                }
            }
            var vertices=new Vector3[source.Count];
            var normals=new Vector3[source.Count];
            var tint=new Color32[source.Count];
            var tex=hasUV?new Vector2[source.Count]:null;
            for(int j=0;j<source.Count;j++)
            {
                int k=source[j];
                vertices[j]=(fbx&&i!=0?World(pos[k]):pos[k])-p;
                normals[j]=fbx&&i!=0?World(normal[k]):normal[k];
                tint[j]=colors[k];
                if(hasUV)tex[j]=uv[k];
            }
            // O sufixo registra os slots de material usados, sem submalhas vazias.
            var result=new Mesh{name=id+" · "+string.Concat(channels)};
            if(vertices.Length>=65535)result.indexFormat=IndexFormat.UInt32;
            result.vertices=vertices;result.normals=normals;result.colors32=tint;
            if(hasUV)result.uv=tex;
            if(glass.Length==pos.Length)result.uv3=source.Select(k=>glass[k]).ToArray();
            result.subMeshCount=channels.Length;
            for(int j=0;j<channels.Length;j++)result.SetTriangles(batches[i,channels[j]],j,false);
            result.RecalculateBounds();
            var bb=result.bounds;
            if(channels.Length>1)bb.Expand(.68f);
            result.bounds=bb;
            // A física precisa dos vértices para reconstruir os MeshColliders após reimportar.
            if(!collision)result.UploadMeshData(true);
            ctx.AddObjectToAsset(id,result);
        }
    }

    // Peças do modelo original, com os limites locais de cada plataforma.
    // Conserva na base apenas piso, marcações, quadra e alambrados.
    internal static void District(AssetImportContext ctx,GameObject model)
    {
        foreach(var f in model.GetComponentsInChildren<MeshFilter>(true))
        {
            if(f.name!="18 Pacific Transit"&&f.name!="42 Pacific Park"&&f.name!="43 Pacific Line 06")continue;
            var m=f.sharedMesh;
            using var raw=MeshUtility.AcquireReadOnlyMeshData(m);
            var data=raw[0];
            if(data.subMeshCount!=1)throw new InvalidDataException(f.name);
            using var p=new NativeArray<Vector3>(m.vertexCount,Allocator.TempJob);
            using var n=new NativeArray<Vector3>(m.vertexCount,Allocator.TempJob);
            using var c=new NativeArray<Color32>(m.vertexCount,Allocator.TempJob);
            using var ix=new NativeArray<int>((int)m.GetIndexCount(0),Allocator.TempJob);
            data.GetVertices(p);data.GetNormals(n);data.GetColors(c);data.GetIndices(ix,0);
            var mesh=new Mesh{name=f.name};
            try
            {
                mesh.SetVertices(p);mesh.SetNormals(n);mesh.SetColors(c);
                mesh.SetIndices(ix,MeshTopology.Triangles,0);
                CopyGlass(data,mesh);
                if(data.HasVertexAttribute(VertexAttribute.TexCoord0))
                {
                    using var uv=new NativeArray<Vector2>(m.vertexCount,Allocator.TempJob);
                    data.GetUVs(0,uv);
                    mesh.SetUVs(0,uv);
                }
                var batch=new PecasSolana();
                batch.Export(ctx,mesh,true,batch.Areas(f.name));
            }
            finally{UnityEngine.Object.DestroyImmediate(mesh);}
        }
    }

    Func<Vector3,int> Areas(string name)
    {
        int At(string title,float x,float z,float y=20)=>Add(title,new Vector3(x,y,z));
        if(name=="43 Pacific Line 06")
        {
            int bus=At("Ônibus 06",137.15f,48.05f);
            int stop=At("Placa da linha 06",132.68f,50.33f);
            int seat=At("Banco da parada",135.446f,53.025f);
            return v=>v.z>51?seat:v.z>49.7f?stop:bus;
        }
        if(name=="42 Pacific Park")
        {
            int a=At("Banco da quadra",54.55f,-85.32f), b=At("Banco da quadra",69.75f,-85.32f);
            int c=At("Refletor",49.74f,-85.46f), d=At("Refletor",74.56f,-85.46f);
            return v=>v.z< -85.84f?0:v.x<51?c:v.x>73?d:v.x<62?a:b;
        }
        int west=At("Abrigo oeste",-31.32f,4.07f,19.9f);
        int arcade=At("Abrigo do Arcade",85.4727f,39.08f,20.03f);
        int roof=At("Abrigo central",92.05f,-59.84f);
        int clock=At("Horários",90.57f,-60.81f);
        int seats=At("Banco da linha 06",91.05f,-56.96f);
        int soda=At("Máquina de bebidas",91.353f,-64.806f);
        int water=At("Máquina de bebidas",91.353f,-62.614f);
        return v=>{
            // A nova placa BUS 06 e seu colisor ficam na lateral da cobertura.
            // Remova do abrigo original o letreiro suspenso da face sul
            // com o suporte, as molduras luminosas e as letras.
            if(v.x>89.9f && v.x<94.2f && v.y>23.01f && v.y<23.91f &&
               v.z> -67.30f && v.z< -66.52f)return -1;
            if(v.x<0)return west;
            if(v.x<89)return arcade;
            if(v.x>94 && v.y<20.2f)return 0;
            if(v.y>=23.64f || v.z< -66.15f || v.z> -53.6f || v.x>93)return roof;
            if(v.z> -59.82f)return seats;
            if(v.z> -61.58f || (v.x<90.68f && v.z> -61.76f))return clock;
            return v.z< -63.71f?soda:water;
        };
    }
}
