using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Stringer.Render
{
    /// <summary>
    /// Sits on the game camera. Applies the pixel look from <see cref="RenderTuning"/>: low internal
    /// resolution with a point-filtered upscale (URP render scale), fog, far clip and colour steps.
    /// F5 cycles the pixel scale (prototype stand-in for a settings menu).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PixelRenderController : MonoBehaviour
    {
        /// <summary>Global shader value read by the PixelQuantise pass (0 = off).</summary>
        public static readonly int QuantiseLevelsId = Shader.PropertyToID("_StringerQuantiseLevels");

        [SerializeField] RenderTuning tuning;

        Camera cam;
        int pixelScale;
        int lastWidth, lastHeight;
        bool savedAsset;
        float savedRenderScale;
        UpscalingFilterSelection savedFilter;

        public int PixelScale => pixelScale;
        public RenderTuning Tuning => tuning;

        Camera Cam => cam != null ? cam : (cam = GetComponent<Camera>());

        void OnEnable()
        {
            if (tuning == null) { enabled = false; return; }
            if (pixelScale == 0) pixelScale = tuning.pixelScale;
            ApplyLook();
            ApplyScale(Cam.pixelWidth, Cam.pixelHeight);
        }

        void OnDisable()
        {
            // Put the shared URP asset back so play mode never leaves it changed.
            if (!savedAsset) return;
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)
            {
                asset.renderScale = savedRenderScale;
                asset.upscalingFilter = savedFilter;
            }
            savedAsset = false;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f5Key.wasPressedThisFrame)
            {
                pixelScale = PixelMath.NextScale(pixelScale, tuning.minPixelScale, tuning.maxPixelScale);
                ApplyScale(Cam.pixelWidth, Cam.pixelHeight);
            }
            else if (Cam.pixelWidth != lastWidth || Cam.pixelHeight != lastHeight)
            {
                ApplyScale(Cam.pixelWidth, Cam.pixelHeight);
            }
        }

        /// <summary>
        /// Sets the pixel scale and applies the whole look now for an output of the given size
        /// (editor screenshots render to a texture, not the screen).
        /// </summary>
        public void ApplyNow(int scale, int outputWidth, int outputHeight)
        {
            pixelScale = scale < 1 ? 1 : scale;
            ApplyLook();
            ApplyScale(outputWidth, outputHeight);
        }

        void ApplyLook()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = tuning.fogColor;
            RenderSettings.fogDensity = tuning.fogDensity;

            var c = Cam;
            c.farClipPlane = tuning.farClip;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = tuning.fogColor;

            Shader.SetGlobalFloat(QuantiseLevelsId, tuning.quantise ? tuning.quantiseLevels : 0f);
        }

        void ApplyScale(int outputWidth, int outputHeight)
        {
            lastWidth = outputWidth;
            lastHeight = outputHeight;
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)) return;
            if (!savedAsset)
            {
                savedRenderScale = asset.renderScale;
                savedFilter = asset.upscalingFilter;
                savedAsset = true;
            }
            asset.renderScale = PixelMath.RenderScaleFor(outputWidth, outputHeight, pixelScale);
            asset.upscalingFilter = UpscalingFilterSelection.Point;
        }
    }
}
