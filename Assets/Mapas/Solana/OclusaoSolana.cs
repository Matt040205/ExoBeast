using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ExoBeasts.Solana
{
    // O mapa usa iluminação própria. Aplicar o contato aos opacos antes das
    // transparências, sem modificar o Renderer compartilhado com o menu.
    internal static class OclusaoSolana
    {
        const string Mapa = "Assets/Cenas/CenaMapaNOVO.unity";
        static ContatoPass contato;

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Instalar()
        {
            Liberar();
            RenderPipelineManager.beginCameraRendering -= Preparar;
            RenderPipelineManager.beginCameraRendering += Preparar;
            SceneManager.sceneUnloaded -= AoDescarregar;
            SceneManager.sceneUnloaded += AoDescarregar;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.hierarchyChanged -= ReflexosSolana.Invalidar;
            UnityEditor.EditorApplication.hierarchyChanged += ReflexosSolana.Invalidar;
            UnityEditor.EditorApplication.projectChanged -= ReflexosSolana.Invalidar;
            UnityEditor.EditorApplication.projectChanged += ReflexosSolana.Invalidar;
            UnityEditor.Undo.undoRedoPerformed -= ReflexosSolana.Invalidar;
            UnityEditor.Undo.undoRedoPerformed += ReflexosSolana.Invalidar;
            UnityEditor.EditorApplication.hierarchyChanged -= SolPoente.Invalidar;
            UnityEditor.EditorApplication.hierarchyChanged += SolPoente.Invalidar;
            UnityEditor.EditorApplication.projectChanged -= SolPoente.Invalidar;
            UnityEditor.EditorApplication.projectChanged += SolPoente.Invalidar;
            UnityEditor.Undo.postprocessModifications -= ReflexosSolana.AoEditar;
            UnityEditor.Undo.postprocessModifications += ReflexosSolana.AoEditar;
            UnityEditor.Undo.postprocessModifications -= SolPoente.AoEditar;
            UnityEditor.Undo.postprocessModifications += SolPoente.AoEditar;
            UnityEditor.Undo.undoRedoPerformed -= SolPoente.Invalidar;
            UnityEditor.Undo.undoRedoPerformed += SolPoente.Invalidar;
            UnityEditor.EditorApplication.hierarchyChanged -= QuedaFolhasSolana.Invalidar;
            UnityEditor.EditorApplication.hierarchyChanged += QuedaFolhasSolana.Invalidar;
            UnityEditor.EditorApplication.projectChanged -= QuedaFolhasSolana.Invalidar;
            UnityEditor.EditorApplication.projectChanged += QuedaFolhasSolana.Invalidar;
            UnityEditor.Undo.postprocessModifications -= QuedaFolhasSolana.AoEditar;
            UnityEditor.Undo.postprocessModifications += QuedaFolhasSolana.AoEditar;
            UnityEditor.Undo.undoRedoPerformed -= QuedaFolhasSolana.Invalidar;
            UnityEditor.Undo.undoRedoPerformed += QuedaFolhasSolana.Invalidar;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= Liberar;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += Liberar;
#endif
        }

        static void AoDescarregar(Scene cena)
        {
            if (cena.path == Mapa) Liberar();
        }

        static void Liberar()
        {
            ReflexosSolana.Liberar();
            QuedaFolhasSolana.Liberar();
            CeuSolana.Liberar();
            SolPoente.Liberar();
            if (contato != null) CoreUtils.Destroy(contato.material);
            contato = null;
        }

        static void Preparar(ScriptableRenderContext contexto, Camera camera)
        {
            var cena = SceneManager.GetActiveScene();
            if (cena.path != Mapa ||
                !(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp))
                return;

            ScriptableRenderer renderer;
            if (camera.cameraType == CameraType.SceneView)
                renderer = urp.scriptableRenderer;
            else if (camera.cameraType == CameraType.Game && camera.CompareTag("MainCamera") &&
                     camera.gameObject.scene.path == Mapa &&
                     camera.TryGetComponent(out UniversalAdditionalCameraData dados) &&
                     dados.renderType == CameraRenderType.Base)
                renderer = dados.scriptableRenderer;
            else
                return;

            if (renderer == null) return;
            SolPoente.Preparar(cena);
            var nuvens = CeuSolana.Preparar(camera);
            // A fila do renderer é consumida por cada vista. Enfileirar os passes
            // principais somente depois das capturas.
            ReflexosSolana.Preparar(cena,camera,renderer);
            QuedaFolhasSolana.Preparar(cena,camera,renderer);
            if (!camera.orthographic && camera.transform.position.y < 70f)
                PrepararContato(renderer);
            if (nuvens != null) renderer.EnqueuePass(nuvens);
        }

        static void PrepararContato(ScriptableRenderer renderer)
        {
            if (contato == null || !contato.material)
            {
                var shader = Resources.Load<Shader>("OclusaoSolana");
                if (!shader || !shader.isSupported) return;
                contato = new ContatoPass(CoreUtils.CreateEngineMaterial(shader));
            }
            renderer.EnqueuePass(contato);
        }

        sealed class ContatoPass : ScriptableRenderPass
        {
            internal readonly Material material;

            public ContatoPass(Material material)
            {
                this.material = material;
                renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            sealed class Dados
            {
                public Material material;
                public TextureHandle fonte;
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var recursos = frame.Get<UniversalResourceData>();
                if (!recursos.cameraDepthTexture.IsValid()) return;

                // Um único alvo temporário com o contato e a profundidade em metros.
                var desc = graph.GetTextureDesc(recursos.cameraDepthTexture);
                desc.name = "Solana · Oclusão e distância";
                desc.format = GraphicsFormat.R16G16_SFloat;
                desc.msaaSamples = MSAASamples.None;
                desc.bindTextureMS = false;
                desc.clearBuffer = false;
                var contato = graph.CreateTexture(desc);

                using (var pass = graph.AddRasterRenderPass<Dados>("Solana · Oclusão", out var dados))
                {
                    dados.material = material;
                    pass.UseTexture(recursos.cameraDepthTexture, AccessFlags.Read);
                    pass.SetRenderAttachment(contato, 0, AccessFlags.WriteAll);
                    pass.SetRenderFunc(static (Dados d, RasterGraphContext ctx) =>
                        ctx.cmd.DrawProcedural(Matrix4x4.identity, d.material, 0, MeshTopology.Triangles, 3, 1));
                }

                using (var pass = graph.AddRasterRenderPass<Dados>("Solana · Contato", out var dados))
                {
                    dados.material = material;
                    dados.fonte = contato;
                    pass.UseTexture(contato, AccessFlags.Read);
                    pass.SetRenderAttachment(recursos.activeColorTexture, 0, AccessFlags.Write);
                    pass.SetRenderFunc(static (Dados d, RasterGraphContext ctx) =>
                        Blitter.BlitTexture(ctx.cmd, d.fonte, new Vector4(1, 1, 0, 0), d.material, 1));
                }
            }
        }
    }
}
