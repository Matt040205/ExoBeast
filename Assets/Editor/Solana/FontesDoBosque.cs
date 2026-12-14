using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ExoBeasts.Solana;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static ExoBeasts.Solana.FontesFolhasSolana;
using static UnityEngine.Mathf;

// A espécie vem do recorte de FolhasDoParque. A malha, e não o nome do
// GameObject, identifica a árvore mesmo após mover, renomear ou duplicar.
public sealed class FontesDoBosque : IProcessSceneWithReport
{
    const string Pasta = "Assets/Mapas/Solana/";
    const string Vale = Pasta+"Arredores.solanavale";
    const string Bosque = Pasta+"Bosque.solanacopas";
    const string Mapa = "Assets/Cenas/CenaMapaNOVO.unity";
    static readonly Dictionary<Mesh, Copa[]> modelos = new();
    static readonly Dictionary<string, List<Copa>> setores = new();

    [InitializeOnLoadMethod]
    static void Instalar()
    {
        FontesFolhasSolana.LerNoEditor = Ler;
        FontesFolhasSolana.LerRuas = PisoDasFolhas.Ler;
        EditorApplication.hierarchyChanged -= PisoDasFolhas.Limpar;
        EditorApplication.hierarchyChanged += PisoDasFolhas.Limpar;
        EditorApplication.projectChanged -= Limpar;
        EditorApplication.projectChanged += Limpar;
    }

    static void Limpar() { modelos.Clear(); setores.Clear(); PisoDasFolhas.Limpar(); }

    // Só o plantio que ValeSolana não separou em peças continua nos setores.
    // Remover pela chave original evita duplicatas mesmo se uma peça for apagada.
    static void LerSetores()
    {
        var separados = new HashSet<string>(AssetDatabase.LoadAllAssetsAtPath(Vale)
            .OfType<Mesh>().Where(m=>m.name.StartsWith("Peça · Árvore do vale ")).Select(m=>m.name));
        foreach (var linha in File.ReadLines(Vale))
        {
            if (linha.Length == 0 || "FVJ".IndexOf(linha[0])<0) continue;
            var colunas = linha.Split(new[]{' ','\t'}, System.StringSplitOptions.RemoveEmptyEntries);
            float N(int i)=>float.Parse(colunas[i], CultureInfo.InvariantCulture);
            float x=N(1), y=N(2), z=N(3), h=N(4), r=N(5);
            string setor = $"{FloorToInt(x/108)} {FloorToInt(z/108)}";
            string nome = FormattableString.Invariant($"Peça · Árvore do vale {setor} · {x:0.###} {y:0.###} {z:0.###} · 01");
            if (separados.Contains(nome)) continue;
            if (!setores.TryGetValue("Vale "+setor, out var lista))
                setores.Add("Vale "+setor, lista=new List<Copa>());
            lista.Add(new Copa {
                centro=new Vector3(x,y+h-r*.98f,z), piso=y, raio=r*.79f,
                especie=linha[0]=='V'?0:linha[0]=='F'?1:2
            });
        }
    }

    static Copa[] Modelo(Mesh m)
    {
        string nome=m.name;
        if (nome.StartsWith("Base · Vale ") || nome.StartsWith("Vale "))
        {
            if (setores.Count==0) LerSetores();
            string chave=nome.StartsWith("Base · ")?nome.Split(" · ")[1]:nome;
            return setores.TryGetValue(chave, out var lista)?lista.ToArray():System.Array.Empty<Copa>();
        }
        if (!nome.StartsWith("Peça · Árvore")) return System.Array.Empty<Copa>();
        using var leitura=MeshUtility.AcquireReadOnlyMeshData(m);
        var malha=leitura[0];
        var copa=malha.GetSubMesh(1);
        using var uv=new NativeArray<Vector2>(malha.vertexCount, Allocator.Temp);
        malha.GetUVs(0,uv);
        Vector2 ramo=uv[copa.firstVertex];
        int tile=FloorToInt(ramo.x*4)+4*FloorToInt(ramo.y*2);
        var b=copa.bounds;
        bool cidade=AssetDatabase.GetAssetPath(m)==Vale;
        return new[]{new Copa {
            centro=b.center-Vector3.up*b.extents.y*(cidade ? .33f : .47f),
            raio=Min(b.extents.x,b.extents.z)*.69f,
            especie=tile<2?0:tile<5?1:2, urbana=cidade
        }};
    }

    public static Copa[] Ler(Scene cena)
    {
        var lista=new List<Copa>();
        var material=AssetDatabase.LoadAssetAtPath<Material>(Pasta+"Copas.mat");
        var materiais=new List<Material>();
        foreach (var raiz in cena.GetRootGameObjects())
        {
            if (raiz.name!="Solana") continue;
            foreach (var mf in raiz.GetComponentsInChildren<MeshFilter>(true))
            {
                var m=mf.sharedMesh;
                if (!m || m.subMeshCount!=2 || !mf.TryGetComponent<MeshRenderer>(out var r)) continue;
                r.GetSharedMaterials(materiais);
                if (materiais.Count!=2 || materiais[1]!=material) continue;
                if (!modelos.TryGetValue(m,out var fontes))
                {
                    var caminho=AssetDatabase.GetAssetPath(m);
                    if (caminho!=Vale && caminho!=Bosque) continue;
                    modelos.Add(m,fontes=Modelo(m));
                }
                foreach (var fonte in fontes)
                {
                    var c=fonte;
                    c.origem=r;
                    lista.Add(c);
                }
            }
        }
        return lista.ToArray();
    }

    public int callbackOrder=>-1001;
    public void OnProcessScene(Scene cena, BuildReport report)
    {
        if (cena.path!=Mapa || cena.GetRootGameObjects().Any(r=>r.GetComponent<FontesFolhasSolana>())) return;
        var fontes=Ler(cena);
        if (fontes.Length==0) return;
        var go=new GameObject("Solana · Origens das folhas");
        SceneManager.MoveGameObjectToScene(go,cena);
        var registro=go.AddComponent<FontesFolhasSolana>();
        registro.copas=fontes;
        registro.ruas=PisoDasFolhas.Ler(cena);
    }
}
