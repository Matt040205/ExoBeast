using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.SceneManagement;

namespace ExoBeast.CharacterNPR
{
    /// Only enqueue for this base camera or its active scene's editor view.
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class OutlineCamera : MonoBehaviour
    {
        public bool drawOutline = true;
        [System.NonSerialized] public bool muted;
        public bool includeSceneView = true;
        public int submissions { get; private set; }
        public int executions { get; private set; }
        Camera owner;
        OutlinePass pass;

        void OnEnable()
        {
            owner = GetComponent<Camera>();
            pass = new OutlinePass(this);
            RenderPipelineManager.beginCameraRendering += Begin;
        }
        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= Begin;
            pass = null;
        }

        void Begin(ScriptableRenderContext context, Camera cam)
        {
            if (muted || !drawOutline || !owner || !cam || !owner.enabled) return;
            bool sceneView = includeSceneView && cam.cameraType == CameraType.SceneView &&
                             owner.gameObject.scene == SceneManager.GetActiveScene() && owner.CompareTag("MainCamera");
            if (cam != owner && !sceneView) return;
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)) return;
            ScriptableRenderer renderer = null;
            if (!sceneView && cam.TryGetComponent(out UniversalAdditionalCameraData data))
            {
                if (data.renderType != CameraRenderType.Base) return;
                renderer = data.scriptableRenderer;
            }
            renderer ??= asset.scriptableRenderer;
            if (renderer == null) return;
            renderer.EnqueuePass(pass);
            submissions++;
        }

        sealed class OutlinePass : ScriptableRenderPass
        {
            static readonly ShaderTagId Tag = new ShaderTagId("CharacterNPROutline");
            readonly OutlineCamera owner;
            public OutlinePass(OutlineCamera owner)
            {
                this.owner = owner;
                renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
            }
            sealed class Data { public RendererListHandle list; public OutlineCamera owner; }
            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var res = frame.Get<UniversalResourceData>();
                var cam = frame.Get<UniversalCameraData>();
                var render = frame.Get<UniversalRenderingData>();
                var draw = RenderingUtils.CreateDrawingSettings(Tag, render, cam,
                    frame.Get<UniversalLightData>(), cam.defaultOpaqueSortFlags);
                var filter = new FilteringSettings(RenderQueueRange.opaque,cam.camera.cullingMask);
                using var builder = graph.AddRasterRenderPass<Data>("Character NPR / Outline", out var data);
                data.owner = owner;
                data.list = graph.CreateRendererList(new RendererListParams(render.cullResults,draw,filter));
                builder.UseRendererList(data.list);
                builder.SetRenderAttachment(res.activeColorTexture, 0, AccessFlags.Write);
                builder.SetRenderAttachmentDepth(res.activeDepthTexture, AccessFlags.Read);
                builder.SetRenderFunc(static (Data d, RasterGraphContext ctx) =>
                {
                    ctx.cmd.DrawRendererList(d.list);
                    d.owner.executions++;
                });
            }
        }
    }
}
