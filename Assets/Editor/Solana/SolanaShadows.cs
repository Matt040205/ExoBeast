using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

internal static class SolanaShadows
{
    const string Folder = "Assets/Mapas/Solana/";
    const string Path = Folder + "Sombras.png";
    const string Menu = "Tools/ExoBeast/Solana/Atualizar sombras do piso";

    [MenuItem(Menu, true)]
    static bool Available() =>
        !EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path == "Assets/Cenas/CenaMapaNOVO.unity" &&
        RenderSettings.sun && GameObject.Find("Mapa") && GameObject.Find("Solana");

    // R = contato, G = sombra distante. Somente geometria estatica da arena.
    [MenuItem(Menu)]
    internal static void Bake()
    {
        if (!Available()) return;
        var shader = Shader.Find("Hidden/ExoBeast/ProjecaoSolana");
        if (!shader || !shader.isSupported) return;
        var meshes = new[] { GameObject.Find("Mapa"), GameObject.Find("Solana") }
            .SelectMany(root => root.GetComponentsInChildren<MeshRenderer>())
            .Where(r => r.enabled && r.bounds.max.y > 20.35f &&
                        r.shadowCastingMode != ShadowCastingMode.Off && r.gameObject.layer != 12)
            .ToArray();
        var sun = RenderSettings.sun.transform.forward;
        if (sun.y >= -.01f)
        {
            Debug.LogWarning("Solana | Sol no horizonte ou abaixo dele. Máscara preservada.");
            return;
        }
        var offset = new Vector2(sun.x, sun.z) / -sun.y;
        const int Size = 2048;
        var previous = RenderTexture.active;
        var target = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        var image = new Texture2D(Size, Size, TextureFormat.RGB24, false, true);
        var material = new Material(shader);
        try
        {
            using var cmd = new CommandBuffer { name = "Solana" };
            cmd.SetRenderTarget(target);
            cmd.ClearRenderTarget(false, true, Color.black);
            void Project(Vector4 projection)
            {
                cmd.SetGlobalVector("_SolanaProjection", projection);
                foreach (var r in meshes)
                {
                    var mesh = r.GetComponent<MeshFilter>()?.sharedMesh;
                    if (!mesh) continue;
                    var surfaces = r.sharedMaterials;
                    for (int i = 0; i < mesh.subMeshCount; i++)
                    {
                        // Projete o recorte das folhas em vez do retângulo inteiro.
                        var mat = i < surfaces.Length ? surfaces[i] : null;
                        int pass = mat ? mat.FindPass("ProjetarCopas") : -1;
                        if (pass < 0) cmd.DrawMesh(mesh, r.localToWorldMatrix, material, i, 0);
                        else if (projection.w > 0) cmd.DrawMesh(mesh, r.localToWorldMatrix, mat, i, pass);
                    }
                }
            }
            // A mesma direção para o contato e para a reserva distante.
            Project(new Vector4(offset.x, offset.y, 1, 0));
            Project(new Vector4(offset.x, offset.y, 0, 1));
            cmd.SetGlobalVector("_SolanaProjection", Vector4.zero);
            Graphics.ExecuteCommandBuffer(cmd);
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            File.WriteAllBytes(Path, image.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(material);
            Object.DestroyImmediate(image);
        }

        AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(Path);
        importer.sRGBTexture = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = true;
        importer.filterMode = FilterMode.Trilinear;
        importer.SaveAndReimport();
        var map = AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        foreach (var name in new[] { "Calcada", "Asfalto", "ViasUrbanas" })
        {
            var floor = AssetDatabase.LoadAssetAtPath<Material>(Folder + name + ".mat");
            floor.SetTexture("_GroundMask", map);
            EditorUtility.SetDirty(floor);
            AssetDatabase.SaveAssetIfDirty(floor);
        }
        Debug.Log($"Solana | Sombras atualizadas em {meshes.Length} objetos.");
    }
}
