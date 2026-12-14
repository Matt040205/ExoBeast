using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// R guarda até 4,5 m de profundidade. G e B guardam o sentido da vazão para jusante.
// A malha da rampa cobre o leito e também delimita a espuma junto ao concreto.
internal static class SolanaRio
{
    const string Menu = "Tools/ExoBeast/Solana/Atualizar profundidade do rio";
    const string Pasta = "Assets/Mapas/Solana/";
    const string Arquivo = Pasta + "Fundo.png";
    const int Largura = 384;
    const float ProfundidadeMaxima = 4.5f;
    const float Passo = .25f;
    const int RaioSuavizacao = 28;
    const int Altura = 2048;

    [MenuItem(Menu, true)]
    static bool Disponivel() => !Application.isPlaying &&
        SceneManager.GetActiveScene().path == "Assets/Cenas/CenaMapaNOVO.unity" &&
        GameObject.Find("Mapa/Water")?.GetComponent<Renderer>() &&
        GameObject.Find("Mapa/Terrain")?.GetComponent<Terrain>() &&
        GameObject.Find("Solana/Distrito/COL Arroyo")?.GetComponent<MeshCollider>();

    [MenuItem(Menu)]
    internal static void Atualizar()
    {
        if (!Disponivel()) return;
        var rio = GameObject.Find("Mapa/Water").GetComponent<Renderer>();
        var terreno = GameObject.Find("Mapa/Terrain").GetComponent<Terrain>();
        var leito = terreno.terrainData;
        var origem = terreno.transform.position;
        var altura = rio.bounds.max.y;
        var oeste = rio.bounds.min.x;
        var sul = origem.z - .8f;
        if (Mathf.Abs(rio.bounds.size.x - Largura * Passo) > .05f)
        {
            Debug.LogError("A largura da água deve corresponder à área de amostragem do leito.");
            return;
        }
        var rampa = GameObject.Find("Solana/Distrito/COL Arroyo").GetComponent<MeshCollider>();
        Physics.SyncTransforms();
        var limites = rampa.bounds;
        var pixels = new Color32[Largura * Altura];
        var centros = new float[Altura];
        var pesos = new float[Altura];
        for (int v = 0; v < Altura; v++)
        for (int u = 0; u < Largura; u++)
        {
            float x = oeste + (u + .5f) * Passo;
            float z = sul + (v + .5f) * Passo;
            float y = origem.y + leito.GetInterpolatedHeight(
                Mathf.Clamp01((x - origem.x) / leito.size.x), Mathf.Clamp01((z - origem.z) / leito.size.z));
            var raio = new Ray(new Vector3(x, 32, z), Vector3.down);
            if (limites.IntersectRay(raio) && rampa.Raycast(raio, out var hit, 40))
                y = Mathf.Max(y, hit.point.y);
            float fundo = Mathf.Clamp(altura - y, 0f, ProfundidadeMaxima);
            centros[v] += x * fundo;
            pesos[v] += fundo;
            pixels[u + v * Largura].r = (byte)Mathf.RoundToInt(255 * fundo / ProfundidadeMaxima);
        }

        // A média ponderada pelo fundo acompanha primeiro o canal principal.
        // Filtrar a linha central antes de derivar a tangente evita mudanças bruscas junto às pedras.
        var eixo = new float[Altura];
        for (int v = 0; v < Altura; v++)
        {
            float soma = 0f, peso = 0f;
            for (int j = Mathf.Max(0, v - RaioSuavizacao); j <= Mathf.Min(Altura - 1, v + RaioSuavizacao); j++)
            {
                float k = RaioSuavizacao + 1 - Mathf.Abs(v - j);
                soma += centros[j] * k;
                peso += pesos[j] * k;
            }
            eixo[v] = peso > .001f ? soma / peso : rio.bounds.center.x;
        }
        for (int v = 0; v < Altura; v++)
        {
            int a = Mathf.Max(0, v - 12), b = Mathf.Min(Altura - 1, v + 12);
            Vector2 fluxo = new Vector2(eixo[a] - eixo[b], (a - b) * Passo).normalized;
            byte dx = (byte)Mathf.RoundToInt(127.5f * (1 + fluxo.x));
            byte dz = (byte)Mathf.RoundToInt(127.5f * (1 + fluxo.y));
            for (int u = 0; u < Largura; u++)
            {
                int i = u + v * Largura;
                pixels[i].g = dx;
                pixels[i].b = dz;
            }
        }
        var textura = new Texture2D(Largura, Altura, TextureFormat.RGB24, false, true);
        try
        {
            textura.SetPixels32(pixels);
            textura.Apply(false);
            File.WriteAllBytes(Arquivo, textura.EncodeToPNG());
        }
        finally { Object.DestroyImmediate(textura); }
        AssetDatabase.ImportAsset(Arquivo, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(Arquivo);
        importer.sRGBTexture = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.textureType = TextureImporterType.Default;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.SaveAndReimport();
        var material = AssetDatabase.LoadAssetAtPath<Material>(Pasta + "Rio.mat");
        material.SetVector("_DepthRect", new Vector4(oeste, sul, Largura * Passo, Altura * Passo));
        material.SetFloat("_DepthRange", ProfundidadeMaxima);
        material.SetTexture("_DepthMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Arquivo));
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
    }
}


