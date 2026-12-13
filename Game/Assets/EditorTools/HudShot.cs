using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Picture proof with screen UI: batchmode has no screen, so an overlay canvas is drawn once through the camera
    /// at full resolution (render scale 1, UI layer only) onto transparent black, then laid over the scene render.
    /// The canvas is left in camera mode afterwards; screenshot methods never save the scene.
    /// </summary>
    public static class HudShot
    {
        public static Texture2D Over(Texture2D sceneShot, Camera camera, Canvas canvas, int width, int height)
        {
            int ui = LayerMask.NameToLayer("UI");
            foreach (var t in canvas.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = ui;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            var layout = new RenderTexture(width, height, 24);
            camera.targetTexture = layout; // lay the canvas out at the shot size, not the batchmode screen
            Canvas.ForceUpdateCanvases();

            var asset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            float scale = asset.renderScale;
            int mask = camera.cullingMask;
            var clear = camera.clearFlags;
            var bg = camera.backgroundColor;
            var data = camera.GetUniversalAdditionalCameraData();
            bool post = data.renderPostProcessing;
            bool hdr = camera.allowHDR;

            asset.renderScale = 1f;
            camera.cullingMask = 1 << ui;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            camera.allowHDR = false;
            data.renderPostProcessing = false;
            var uiShot = RenderShot.Render(camera, width, height, RenderTextureFormat.ARGB32, true);

            asset.renderScale = scale;
            camera.cullingMask = mask;
            camera.clearFlags = clear;
            camera.backgroundColor = bg;
            camera.allowHDR = hdr;
            data.renderPostProcessing = post;
            camera.targetTexture = null;
            Object.DestroyImmediate(layout);

            var a = sceneShot.GetPixels32();
            var b = uiShot.GetPixels32();
            for (int i = 0; i < a.Length; i++)
            {
                // UI on transparent black: colour arrives multiplied by alpha, alpha arrives squared.
                float alpha = Mathf.Sqrt(b[i].a / 255f);
                a[i].r = (byte)Mathf.Clamp(b[i].r + a[i].r * (1f - alpha), 0f, 255f);
                a[i].g = (byte)Mathf.Clamp(b[i].g + a[i].g * (1f - alpha), 0f, 255f);
                a[i].b = (byte)Mathf.Clamp(b[i].b + a[i].b * (1f - alpha), 0f, 255f);
            }
            var outTex = new Texture2D(width, height, TextureFormat.RGB24, false);
            outTex.SetPixels32(a);
            outTex.Apply();
            return outTex;
        }
    }
}
