using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace Stringer.Recording
{
    /// <summary>
    /// Copies the game camera's pixel-resolution image (after post-processing, before any screen UI) into a
    /// render texture when asked. GPU only: no readback. Used for the results screen's best still.
    /// </summary>
    public class StillCaptureFeature : ScriptableRendererFeature
    {
        static RenderTexture request;

        /// <summary>Copy the next rendered game frame into this texture.</summary>
        public static void Request(RenderTexture target) => request = target;

        class CapturePass : ScriptableRenderPass
        {
            readonly RTHandle[] handles = new RTHandle[4];
            readonly RenderTexture[] textures = new RenderTexture[4];
            public RenderTexture Target;

            public CapturePass() => renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing + 1;

            RTHandle HandleFor(RenderTexture rt)
            {
                for (int i = 0; i < textures.Length; i++) if (textures[i] == rt) return handles[i];
                for (int i = 0; i < textures.Length; i++)
                {
                    if (textures[i] != null) continue;
                    textures[i] = rt;
                    handles[i] = RTHandles.Alloc(rt);
                    return handles[i];
                }
                return RTHandles.Alloc(rt); // more than 4 targets: not expected (two pooled stills)
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var resources = frameData.Get<UniversalResourceData>();
                if (Target == null || resources.isActiveTargetBackBuffer) return;
                var destination = renderGraph.ImportTexture(HandleFor(Target));
                renderGraph.AddBlitPass(resources.activeColorTexture, destination, Vector2.one, Vector2.zero, passName: "Stringer Still Capture");
                Target = null;
            }
        }

        CapturePass pass;

        public override void Create() => pass = new CapturePass();

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (request == null || renderingData.cameraData.cameraType != CameraType.Game) return;
            pass.Target = request;
            request = null;
            renderer.EnqueuePass(pass);
        }
    }
}
