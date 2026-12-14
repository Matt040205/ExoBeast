using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

// Divisões de conjuntos do FBX. A planta especifica a distância máxima
// entre as ilhas de uma mesma peça antes dos ajustes locais.
[ScriptedImporter(6,"solanagrupos")]
public sealed class ConjuntosSolana : ScriptedImporter
{
    const string Folder="Assets/Mapas/Solana/";
    static IEnumerable<string[]> Read(string path)=>File.ReadLines(path)
        .Where(l=>!string.IsNullOrWhiteSpace(l)&&!l.StartsWith("#")).Select(l=>l.Split('|'));

    static string[] GatherDependenciesFromSourceFile(string path)=>
        Read(path).Select(r=>Folder+r[0]).Distinct().ToArray();

    public override void OnImportAsset(AssetImportContext ctx)
    {
        var manifest=new TextAsset(File.ReadAllText(ctx.assetPath)){name="Conjuntos de Solana"};
        ctx.AddObjectToAsset("Planta",manifest);
        ctx.SetMainObject(manifest);
        foreach(var set in Read(ctx.assetPath).GroupBy(r=>r[0]))
        {
            string path=Folder+set.Key;
            var assets=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToList();
            foreach(var row in set)
            {
                var source=assets.SingleOrDefault(m=>m.name==row[1]);
                if(!source && path.EndsWith(".fbx"))
                    source=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MeshFilter>(true)
                        .SingleOrDefault(f=>f.name==row[1])?.sharedMesh;
                if(!source)throw new InvalidDataException("Malha de origem ausente em "+path+" / "+row[1]);
                string name=row[1].StartsWith("Base · ")?row[1].Split('·')[1].Trim():row[1];
                Split(ctx,source,name,float.Parse(row[2],CultureInfo.InvariantCulture),int.Parse(row[3]),!set.Key.EndsWith(".asset"));
            }
        }
    }

    // Conectar primeiro as faces que compartilham posição, inclusive nas
    // costuras de UV. Depois unir apenas as ilhas do mesmo objeto físico.
    static void Split(AssetImportContext ctx,Mesh source,string name,float gap,int expected,bool fbx)
    {
        using var read=MeshUtility.AcquireReadOnlyMeshData(source);
        var data=read[0];
        if(data.subMeshCount!=1)throw new InvalidDataException("Materiais de "+name);
        int n=data.vertexCount;
        using var posBuffer=new NativeArray<Vector3>(n,Allocator.TempJob);
        var pos=posBuffer;
        using var normals=new NativeArray<Vector3>(n,Allocator.TempJob);
        using var colors=new NativeArray<Color32>(n,Allocator.TempJob);
        using var uv=new NativeArray<Vector2>(n,Allocator.TempJob);
        using var indexBuffer=new NativeArray<int>(data.GetSubMesh(0).indexCount,Allocator.TempJob);
        var indices=indexBuffer;
        data.GetVertices(pos);data.GetIndices(indices,0);
        if(data.HasVertexAttribute(VertexAttribute.Normal))data.GetNormals(normals);
        if(data.HasVertexAttribute(VertexAttribute.Color))data.GetColors(colors);
        else { var white=colors;for(int i=0;i<n;i++)white[i]=Color.white; }
        bool textured=data.HasVertexAttribute(VertexAttribute.TexCoord0);
        if(textured)data.GetUVs(0,uv);
        var parent=Enumerable.Range(0,n).ToArray();
        int Root(int i)
        {
            while(parent[i]!=i)i=parent[i]=parent[parent[i]];
            return i;
        }
        void Join(int a,int b)=>parent[Root(a)]=Root(b);
        var shared=new Dictionary<Vector3,int>();
        foreach(int i in indices)
            if(shared.TryGetValue(pos[i],out int v))Join(i,v);
            else shared.Add(pos[i],i);
        for(int i=0;i<indices.Length;i+=3)
        {
            Join(indices[i],indices[i+1]);
            Join(indices[i],indices[i+2]);
        }
        Dictionary<int,Bounds> Boxes()
        {
            var result=new Dictionary<int,Bounds>();
            foreach(int i in indices)
            {
                var p=fbx?PecasSolana.World(pos[i]):pos[i];
                int id=Root(i);
                if(result.TryGetValue(id,out var bb))bb.Encapsulate(p);
                else bb=new Bounds(p,Vector3.zero);
                result[id]=bb;
            }
            return result;
        }
        if(gap>=0)
        {
            var islands=Boxes().ToArray();
            for(int i=0;i<islands.Length;i++)
            {
                var box=islands[i].Value;
                box.Expand(2*gap);
                for(int k=0;k<i;k++)
                {
                    var other=islands[k].Value;
                    if(!box.Intersects(other))continue;
                    if((name=="Linhas das vagas" || name=="Guias") &&
                       Title(name,islands[i].Value)!=Title(name,other))continue;
                    if(name=="42 Pacific Park" && Court(islands[i].Value)!=Court(other))continue;
                    Join(islands[i].Key,islands[k].Key);
                }
            }
        }
        var groups=Boxes();
        if(expected!=0 && groups.Count!=expected)
            throw new InvalidDataException($"{name} gerou {groups.Count} peças. Esperadas {expected}. Confira a planta.");
        var parts=new PecasSolana();
        var ids=new Dictionary<int,int>();
        foreach(var (key,b) in groups)
        {
            var pivot=b.center;
            pivot.y=b.min.y;
            ids.Add(key,parts.Add(Title(name,b),pivot));
        }
        foreach(int i in indices)parts.Mark(i,ids[Root(i)]);
        if(name=="03 Drive In")
        {
            int portal=groups.Single(g=>Title(name,g.Value)=="Pórtico Solana").Key;
            indices=CitySign(pos,colors,indices,i=>Root(i)==portal);
        }
        var mesh=new Mesh{name=name,indexFormat=n>=65535?IndexFormat.UInt32:IndexFormat.UInt16};
        try
        {
            mesh.SetVertices(pos);mesh.SetNormals(normals);mesh.SetColors(colors);
            if(textured)mesh.SetUVs(0,uv);
            PecasSolana.CopyGlass(data,mesh);
            mesh.SetIndices(indices,MeshTopology.Triangles,0);
            parts.Export(ctx,mesh,fbx,collision:name=="COL Tratamento");
        }
        finally{DestroyImmediate(mesh);}
    }

    // As duas faces do pórtico usam as mesmas cores de vértice por inscrição.
    // Filtrar depois da divisão preserva o pivô e a referência da peça na cena.
    static NativeArray<int> CitySign(NativeArray<Vector3> pos,NativeArray<Color32> colors,
                                     NativeArray<int> indices,Func<int,bool> onSign)
    {
        var subtitle=new Color32(255,196,86,0); // RIVER DRIVE
        var title=new Color32(255,244,216,0);  // SOLANA
        int kept=0;
        for(int t=0;t<indices.Length;t+=3)
        {
            int a=indices[t];
            if(onSign(a) && colors[a].Equals(subtitle))continue;
            indices[kept++]=a;
            indices[kept++]=indices[t+1];
            indices[kept++]=indices[t+2];
        }
        // Z é a altura no FBX. O centro das letras passa de 30,18 para 29,85 m.
        for(int i=0;i<pos.Length;i++)
            if(onSign(i) && colors[i].Equals(title))pos[i]-=Vector3.forward*.33f;
        return indices.GetSubArray(0,kept);
    }

    static string Court(Bounds b)
    {
        var p=b.center;
        if(p.z< -105.2f)return p.x<51 || p.x>73?"Refletor sul":"Banco sul";
        if(b.max.y<20.13f)return "Piso da quadra";
        if(Mathf.Abs(p.z+95.5f)<1.7f && p.x>46 && p.x<78 && b.size.z<3)return "Cesta";
        return "Alambrado";
    }

    static string Title(string name,Bounds b)
    {
        var p=b.center;
        return name switch
        {
            "03 Drive In"=>p.x< -100?"Pórtico oeste":p.z< -90?"Pórtico sul":"Pórtico Solana",
            "04 Plataformas"=>"Plataforma",
            "Guia Base"=>p.y>30?"Guia da base":"Guia da plataforma",
            "07 Downtown"=>"Torre do centro",
            "14 Sinalizacao"=>b.size.y>.05f?"Batente de vaga":"Linha de vaga",
            "15 Alameda"=>"Base de pórtico",
            "33 Octane"=>b.size.x>5?"Loja e cobertura":"Bomba",
            "COL Tratamento"=>"Colisão do reservatório",
            "37 Passeios"=>"Marcação do passeio",
            "38 Cais"=>p.z<0?"Cais Aqua":"Passeio do clube",
            "42 Pacific Park"=>Court(b),
            "45 Residuos"=>"Resíduo",
            "Bicicletário"=>"Arco do bicicletário",
            "Linhas das vagas"=>b.size.z>5?"Limite das vagas":b.size.z>.5f?"Hachura":"Divisória de vagas",
            "Guias"=>b.size.z>5?"Guia lateral":"Guia transversal",
            _=>name
        };
    }
}

// Ao substituir os subassets durante uma reimportação com a cena aberta,
// o Unity pode manter a referência do MeshCollider sem a forma no PhysX.
// Recupere só os volumes vazios e preserve a malha atribuída na cena.
internal sealed class VolumesSolana : AssetPostprocessor
{
    static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] previous)
    {
        if(!imported.Contains("Assets/Mapas/Solana/Conjuntos.solanagrupos"))return;
        EditorApplication.delayCall-=RefreshVolumes;
        EditorApplication.delayCall+=RefreshVolumes;
    }

    static void RefreshVolumes()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        var district=GameObject.Find("Solana/Distrito");
        if(!district || district.scene.path!="Assets/Cenas/CenaMapaNOVO.unity")return;
        foreach(var c in district.GetComponentsInChildren<MeshCollider>())
        {
            var mesh=c.sharedMesh;
            if(!c.enabled || !mesh || c.bounds.size.sqrMagnitude>0 ||
               !mesh.name.StartsWith("Peça · Colisão do reservatório · ",StringComparison.Ordinal))continue;
            c.sharedMesh=null;
            c.sharedMesh=mesh;
        }
    }
}
