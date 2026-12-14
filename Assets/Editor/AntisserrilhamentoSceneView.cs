using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ExoBeasts.Editor
{
    // O URP dá à Scene View um destino de uma amostra e desliga o AA da câmera.
    // Alteramos apenas os dados transitórios do quadro, antes de criar os alvos do Render Graph.
    [InitializeOnLoad]
    internal sealed class AntisserrilhamentoSceneView : ScriptableRendererFeature
    {
        const string MenuPath = "Tools/ExoBeast/Antisserrilhamento na Scene";
        const string SessionKey = "ExoBeasts.SceneView.Antisserrilhamento";
        static bool ativo = SessionState.GetBool(SessionKey, true);

        // No URP 17.3 a lista do renderer em execução é protegida. A lista pública de
        // ScriptableRendererData pertence ao asset e não deve receber objetos do Editor.
        static readonly PropertyInfo Features = typeof(ScriptableRenderer).GetProperty(
            "rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        static ScriptableRenderer rendererAtual;
        static List<ScriptableRendererFeature> lista;
        static AntisserrilhamentoSceneView efeito;
        static Camera cameraAtual;

        static AntisserrilhamentoSceneView()
        {
            if (Features == null || Features.PropertyType != typeof(List<ScriptableRendererFeature>))
            {
                Debug.LogWarning("ExoBeast | A versão do URP mudou. Revise o antisserrilhamento da Scene View.");
                return;
            }

            RenderPipelineManager.beginCameraRendering += Iniciar;
            RenderPipelineManager.endCameraRendering += Encerrar;
            AssemblyReloadEvents.beforeAssemblyReload += Liberar;
            EditorApplication.quitting += Liberar;
        }

        [MenuItem(MenuPath)]
        static void Alternar()
        {
            ativo = !ativo;
            SessionState.SetBool(SessionKey, ativo);
            SceneView.RepaintAll();
        }

        [MenuItem(MenuPath, true)]
        static bool Estado()
        {
            Menu.SetChecked(MenuPath, ativo);
            return Features != null && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;
        }

        static bool VistaSombreada(Camera camera)
        {
            foreach (SceneView vista in SceneView.sceneViews)
                if (vista.camera == camera)
                    return vista.cameraMode.drawMode == DrawCameraMode.Textured && !vista.isUsingSceneFiltering;
            return false;
        }

        static void Iniciar(ScriptableRenderContext _, Camera camera)
        {
            if (!ativo || camera.cameraType != CameraType.SceneView || !VistaSombreada(camera) ||
                GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp ||
                urp.scriptableRenderer is not UniversalRenderer renderer)
                return;

            if (rendererAtual != renderer)
            {
                lista?.Remove(efeito);
                rendererAtual = renderer;
                lista = (List<ScriptableRendererFeature>)Features.GetValue(renderer);
            }

            if (!efeito)
            {
                efeito = CreateInstance<AntisserrilhamentoSceneView>();
                efeito.hideFlags = HideFlags.HideAndDontSave;
            }

            cameraAtual = camera;
            if (!lista.Contains(efeito))
                lista.Add(efeito);
        }

        static void Encerrar(ScriptableRenderContext _, Camera camera)
        {
            if (camera != cameraAtual) return;
            lista.Remove(efeito);
            cameraAtual = null;
        }

        static void Liberar()
        {
            RenderPipelineManager.beginCameraRendering -= Iniciar;
            RenderPipelineManager.endCameraRendering -= Encerrar;
            lista?.Remove(efeito);
            if (efeito) DestroyImmediate(efeito);
            rendererAtual = null;
            lista = null;
            cameraAtual = null;
        }

        public override void Create() { }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData dados)
        {
            ref var camera = ref dados.cameraData;
            if (!camera.isSceneViewCamera || camera.camera != cameraAtual) return;

            if (camera.postProcessEnabled)
            {
                camera.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                camera.antialiasingQuality = AntialiasingQuality.High;
            }

            if (!renderer.supportedRenderingFeatures.msaa || !SystemInfo.supportsStoreAndResolveAction)
                return;

            var alvo = camera.cameraTargetDescriptor;
            alvo.msaaSamples = UniversalRenderPipeline.asset.msaaSampleCount;
            camera.cameraTargetDescriptor.msaaSamples = SystemInfo.GetRenderTextureSupportedMSAASampleCount(alvo);
        }
    }
}
