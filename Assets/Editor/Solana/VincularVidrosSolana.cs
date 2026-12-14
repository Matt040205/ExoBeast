using System.Collections.Generic;
using ExoBeasts.Solana;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

// No Player, a malha combinada não identifica a variante original. Conservar
// a correspondência exata só na cópia processada pelo Unity para o jogo.
public sealed class VincularVidrosSolana : IProcessSceneWithReport
{
    public int callbackOrder=>-1000;
    public void OnProcessScene(Scene cena,BuildReport report)
    {
        if(cena.path!="Assets/Cenas/CenaMapaNOVO.unity")return;
        var catalogo=AssetDatabase.LoadAssetAtPath<CatalogoVidros>("Assets/Mapas/Solana/Resources/Vidros.solanavidros");
        if(!catalogo)return;
        var fontes=new HashSet<Mesh>();
        foreach(var p in catalogo.pecas)if(p.origem && p.pelicula)fontes.Add(p.origem);
        var modelos=new List<Mesh>();
        var receptores=new List<MeshRenderer>();
        foreach(var raiz in cena.GetRootGameObjects())
        {
            if(raiz.GetComponent<VinculosVidrosSolana>())return;
            foreach(var filtro in raiz.GetComponentsInChildren<MeshFilter>(true))
            {
                if(!fontes.Contains(filtro.sharedMesh) || !filtro.TryGetComponent(out MeshRenderer r))continue;
                receptores.Add(r);modelos.Add(filtro.sharedMesh);
            }
        }
        if(receptores.Count==0)return;
        var go=new GameObject("Solana · Vínculos dos vidros");
        SceneManager.MoveGameObjectToScene(go,cena);
        var mapa=go.AddComponent<VinculosVidrosSolana>();
        mapa.receptores=receptores.ToArray();
        mapa.originais=modelos.ToArray();
    }
}
