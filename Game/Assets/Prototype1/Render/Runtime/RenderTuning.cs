using UnityEngine;

namespace Stringer.Render
{
    /// <summary>Pixel look numbers the director can change in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Stringer/Render Tuning", fileName = "RenderTuning")]
    public class RenderTuning : ScriptableObject
    {
        [Header("Pixels")]
        [Tooltip("How many screen pixels make one game pixel. Bigger = chunkier. F5 cycles it while playing.")]
        [Range(1, 8)] public int pixelScale = 4;

        [Tooltip("The smallest pixel scale F5 goes to.")]
        [Range(1, 8)] public int minPixelScale = 2;

        [Tooltip("The largest pixel scale F5 goes to before it wraps back to the smallest.")]
        [Range(1, 8)] public int maxPixelScale = 6;

        [Header("Fog")]
        [Tooltip("Colour of the fog, and of the sky behind it.")]
        public Color fogColor = new Color32(0x4F, 0x56, 0x63, 0xFF);

        [Tooltip("How thick the fog is. Higher = the far end of the street disappears sooner.")]
        [Range(0f, 0.2f)] public float fogDensity = 0.025f;

        [Tooltip("Nothing further than this many metres from the camera is drawn.")]
        [Range(20f, 500f)] public float farClip = 120f;

        [Header("Colour steps")]
        [Tooltip("Reduce the picture to a fixed number of colour steps per channel, for a retro look.")]
        public bool quantise = true;

        [Tooltip("Colour steps per channel when the option above is on. Fewer = harsher banding.")]
        [Range(2, 256)] public int quantiseLevels = 32;
    }
}
