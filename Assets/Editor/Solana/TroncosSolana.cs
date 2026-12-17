using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// A posição de cada peça é da cena. Medir de novo o tronco do subasset
// após mudar o plantio ou a espécie, sem usar os limites da copa.
internal static class TroncosSolana
{
    const string Menu="Tools/ExoBeast/Solana/Ajustar colisões dos troncos";

    [MenuItem(Menu,true)]
    static bool Disponivel()=>!EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path=="Assets/Cenas/CenaMapaNOVO.unity";

    internal static bool Acessivel(Vector3 p)
    {
        // Faces internas das seis barreiras de Mapa/VoltaCidade, com uma
        // folga para troncos cujo eixo fica imediatamente atrás da barreira.
        return p.x>=-165.4f && p.x<=128.81f && p.z>=-132.3f && p.z<=79.67f &&
               (p.x<=-7.09f || p.z>=-88.74f);
    }

    internal static bool Arvore(MeshFilter f)
    {
        var m=f.sharedMesh;
        return m && (m.name.StartsWith("Peça · Árvore ") || m.name.StartsWith("Peça · Coqueiro "));
    }

    // Centro e diâmetro da seção horizontal da madeira, no referencial
    // local da peça. O canal de folhas nunca participa da medida.
    static Bounds Secao(Mesh m, float y)
    {
        using var data=MeshUtility.AcquireReadOnlyMeshData(m);
        using var v=new NativeArray<Vector3>(m.vertexCount,Allocator.Temp);
        using var t=new NativeArray<int>((int)m.GetIndexCount(0),Allocator.Temp);
        data[0].GetVertices(v);
        data[0].GetIndices(t,0);
        var b=new Bounds();
        bool iniciou=false;
        for(int i=0;i<t.Length;i+=3)
        for(int j=0;j<3;j++)
        {
            var a=v[t[i+j]];
            var d=v[t[i+(j+1)%3]];
            if((a.y<y)==(d.y<y))continue;
            var p=Vector3.Lerp(a,d,(y-a.y)/(d.y-a.y));
            if(!iniciou){b=new Bounds(p,Vector3.zero);iniciou=true;}
            else b.Encapsulate(p);
        }
        if(!iniciou)throw new InvalidDataException("Sem seção de tronco em "+m.name);
        return b;
    }

    [MenuItem(Menu)]
    internal static void Aplicar()
    {
        if(!Disponivel())return;
        int total=0;
        var solana=GameObject.Find("Solana");
        foreach(var f in solana.GetComponentsInChildren<MeshFilter>())
        {
            var tr=f.transform;
            if(!Arvore(f))continue;
            if(!Acessivel(tr.position))
            {
                // As palmeiras da avenida cenográfica preservam seu volume
                // de autoria, mas não ocupam o PhysX atrás das barreiras.
                var distante=f.GetComponent<Collider>();
                if(distante && distante.enabled && !distante.isTrigger &&
                   (distante is BoxCollider || distante is CapsuleCollider))
                {
                    Undo.RecordObject(distante,"Colisão fora da área acessível");
                    distante.enabled=false;
                }
                continue;
            }
            var mesh=f.sharedMesh;
            var escala=tr.lossyScale;
            var secao=Secao(mesh,1.05f/Mathf.Abs(escala.y));
            float raio=Mathf.Clamp((secao.extents.x+secao.extents.z)*.5f,.16f,.72f);
            float altura=Mathf.Clamp(mesh.bounds.max.y*.43f,2.75f,4.4f);
            // Alguns troncos têm a base enterrada na encosta.
            // Em árvores inclinadas a cápsula vertical cobre também o pé.
            var centro=Vector3.ClampMagnitude(new Vector3(secao.center.x,0,secao.center.z),raio*.8f);
            centro.y=altura*.5f-.22f;
            var atual=f.GetComponent<Collider>();
            if(atual && atual is not CapsuleCollider && atual is not BoxCollider)
                throw new InvalidDataException("Colisor personalizado em "+tr.name);
            var material=atual ? atual.sharedMaterial : null;
            if(atual is BoxCollider)Undo.DestroyObjectImmediate(atual);
            var col=f.GetComponent<CapsuleCollider>();
            if(!col)col=Undo.AddComponent<CapsuleCollider>(f.gameObject);
            Undo.RecordObject(col,"Ajustar colisão do tronco");
            col.enabled=true;
            col.sharedMaterial=material;
            col.isTrigger=false;
            col.direction=1;
            col.center=centro;
            col.radius=raio;
            col.height=altura;
            if(Physics.GetIgnoreLayerCollision(f.gameObject.layer,LayerMask.NameToLayer("Player")))
            {
                Undo.RecordObject(f.gameObject,"Camada do tronco");
                f.gameObject.layer=LayerMask.NameToLayer("Default");
            }
            total++;
        }
        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(solana.scene);
        Debug.Log($"Solana | {total} colisões ajustadas à madeira.");
    }
}
