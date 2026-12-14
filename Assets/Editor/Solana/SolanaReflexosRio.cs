using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Os perfis laterais e a distância horizontal à margem compartilham uma textura.
// As câmeras ortográficas só existem enquanto este comando de Editor está rodando.
internal static class SolanaReflexosRio
{
    const string Menu = "Tools/ExoBeast/Solana/Atualizar reflexos do rio";
    const string Pasta = "Assets/Mapas/Solana/";
    const string Arquivo = Pasta + "Ribeira.png";
    const int Largura = 384, Altura = 2048, Faixa = 32;
    const float Alcance = 24f;

    [MenuItem(Menu, true)]
    static bool Disponivel() => !EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path == "Assets/Cenas/CenaMapaNOVO.unity" &&
        GameObject.Find("Mapa/Water")?.GetComponent<Renderer>();

    [MenuItem(Menu)]
    internal static void Atualizar()
    {
        if (!Disponivel()) return;
        var material = AssetDatabase.LoadAssetAtPath<Material>(Pasta + "Rio.mat");
        var agua = GameObject.Find("Mapa/Water").GetComponent<Renderer>();
        if (!material || agua.sharedMaterial != material || !material.HasProperty("_Banks")) return;
        Vector4 area = material.GetVector("_DepthRect");
        float passo = area.z / Largura;
        var fundo = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
        Color32[] leito;
        try
        {
            if (!fundo.LoadImage(File.ReadAllBytes(Pasta + "Fundo.png")) ||
                fundo.width != Largura || fundo.height != Altura ||
                !Mathf.Approximately(area.w / Altura, passo))
                throw new InvalidDataException("Atualize a profundidade do rio primeiro.");
            leito = fundo.GetPixels32();
        }
        finally { Object.DestroyImmediate(fundo); }

        var atlas = new Color32[leito.Length];
        Capturar(agua.bounds.max.y, area, passo, leito, atlas);
        Distancias(passo, leito, atlas);
        var imagem = new Texture2D(Altura, Largura, TextureFormat.RGBA32, false, true);
        try
        {
            imagem.SetPixels32(atlas);
            imagem.Apply(false);
            File.WriteAllBytes(Arquivo, imagem.EncodeToPNG());
        }
        finally { Object.DestroyImmediate(imagem); }
        AssetDatabase.ImportAsset(Arquivo, ImportAssetOptions.ForceSynchronousImport);
        var imp = (TextureImporter)AssetImporter.GetAtPath(Arquivo);
        imp.sRGBTexture = false;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.mipmapEnabled = true;
        imp.filterMode = FilterMode.Bilinear;
        imp.alphaIsTransparency = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.npotScale = TextureImporterNPOTScale.None;
        imp.SaveAndReimport();
        var perfil = AssetDatabase.LoadAssetAtPath<Texture2D>(Arquivo);
        if (material.GetTexture("_Banks") == perfil) return;
        material.SetTexture("_Banks", perfil);
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssetIfDirty(material);
    }

    static void Capturar(float nivel, Vector4 area, float passo, Color32[] leito, Color32[] atlas)
    {
        const int h = Largura / 2;
        var objeto = new GameObject("Margens do rio") { hideFlags = HideFlags.HideAndDontSave };
        var rt = RenderTexture.GetTemporary(Faixa, h, 24, RenderTextureFormat.ARGB32);
        var anterior = RenderTexture.active;
        var faixa = new Texture2D(Faixa, h, TextureFormat.RGB24, false);
        try
        {
            var cam = objeto.AddComponent<Camera>();
            cam.enabled = false;
            cam.targetTexture = rt;
            cam.orthographic = true;
            cam.orthographicSize = Alcance * .5f;
            cam.aspect = Faixa * passo / Alcance;
            cam.nearClipPlane = .05f;
            cam.farClipPlane = 92f;
            cam.cullingMask = ~LayerMask.GetMask("UI", "Trilhas");
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            var dados = cam.GetUniversalAdditionalCameraData();
            dados.renderShadows = false;
            dados.renderPostProcessing = false;

            // Acompanhar as curvas do canal, sem capturar a margem oposta.
            for (int z = 0; z < Altura; z += Faixa)
            {
                float peso = 0, soma = 0;
                for (int j = z; j < z + Faixa; j++)
                for (int x = 0; x < Largura; x++)
                {
                    float d = leito[j * Largura + x].r;
                    peso += d;
                    soma += d * (x + .5f);
                }
                if (peso == 0) continue;
                cam.transform.position = new Vector3(area.x + passo * soma / peso,
                    nivel + Alcance * .5f, area.y + (z + Faixa * .5f) * passo);
                for (int lado = 0; lado < 2; lado++)
                {
                    cam.transform.rotation = Quaternion.Euler(0, lado == 0 ? -90 : 90, 0);
                    cam.Render();
                    RenderTexture.active = rt;
                    faixa.ReadPixels(new Rect(0, 0, Faixa, h), 0, 0, false);
                    var cores = faixa.GetPixels32();
                    for (int y = 0; y < h; y++)
                    for (int x = 0; x < Faixa; x++)
                        atlas[(lado * h + y) * Altura + z + x] =
                            cores[y * Faixa + (lado == 0 ? x : Faixa - 1 - x)];
                }
            }

            // Uma fatia rente à água inclui pedras e pilares ausentes do
            // terreno e ignora a copa das árvores e o tabuleiro do viaduto.
            Contatos(cam, nivel, area, leito);
        }
        finally
        {
            RenderTexture.active = anterior;
            Object.DestroyImmediate(objeto);
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(faixa);
        }
    }

    static void Contatos(Camera cam, float nivel, Vector4 area, Color32[] leito)
    {
        var rt = RenderTexture.GetTemporary(Largura, Altura, 24, RenderTextureFormat.ARGB32);
        var corte = new Texture2D(Largura, Altura, TextureFormat.RGB24, false);
        var anterior = RenderTexture.active;
        try
        {
            cam.transform.SetPositionAndRotation(
                new Vector3(area.x + area.z * .5f, nivel + .42f, area.y + area.w * .5f),
                Quaternion.Euler(90, 0, 0));
            cam.targetTexture = rt;
            cam.aspect = area.z / area.w;
            cam.orthographicSize = area.w * .5f;
            cam.farClipPlane = .405f;
            cam.Render();
            RenderTexture.active = rt;
            corte.ReadPixels(new Rect(0, 0, Largura, Altura), 0, 0, false);
            var pixels = corte.GetPixels32();
            int Solido(int i)
            {
                var c = pixels[i];
                return c.r + c.g + c.b > 28 ? 1 : 0;
            }

            // Descartar hastes e folhas isoladas que virariam ilhas de espuma.
            for (int y = 1; y < Altura - 1; y++)
            for (int x = 1; x < Largura - 1; x++)
            {
                int i = x + y * Largura;
                if (leito[i].r == 0 || Solido(i) == 0) continue;
                int vizinhos = Solido(i - 1) + Solido(i + 1) + Solido(i - Largura) + Solido(i + Largura);
                if (vizinhos >= 2) leito[i].r = 0;
            }
        }
        finally
        {
            cam.targetTexture = null;
            RenderTexture.active = anterior;
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(corte);
        }
    }

    // Transformada de distância em duas varreduras. A raiz reserva mais
    // precisão para os primeiros centímetros da espuma. O atlas usa Z na horizontal.
    static void Distancias(float passo, Color32[] leito, Color32[] atlas)
    {
        var d = new float[leito.Length];
        for (int i = 0; i < d.Length; i++) d[i] = leito[i].r == 0 ? 0 : Alcance;
        for (int s = 1; s >= -1; s -= 2)
        for (int i = s > 0 ? 0 : d.Length - 1; i >= 0 && i < d.Length; i += s)
        {
            int x = i % Largura, j = i - s * Largura;
            if (x - s >= 0 && x - s < Largura) d[i] = Mathf.Min(d[i], d[i - s] + passo);
            if (j < 0 || j >= d.Length) continue;
            d[i] = Mathf.Min(d[i], d[j] + passo);
            if (x > 0) d[i] = Mathf.Min(d[i], d[j - 1] + 1.414214f * passo);
            if (x + 1 < Largura) d[i] = Mathf.Min(d[i], d[j + 1] + 1.414214f * passo);
        }
        for (int i = 0; i < d.Length; i++)
            atlas[(i % Largura) * Altura + i / Largura].a =
                (byte)Mathf.RoundToInt(255 * Mathf.Sqrt(d[i] / Alcance));
    }
}
