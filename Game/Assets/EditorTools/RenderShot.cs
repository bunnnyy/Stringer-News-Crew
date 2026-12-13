using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Picture proof: renders a camera to a PNG in batchmode (no window). The camera goes through the
    /// active render pipeline exactly as in play, including render scale and post-processing.
    /// </summary>
    public static class RenderShot
    {
        /// <summary>Renders <paramref name="camera"/> at width x height and returns the pixels.</summary>
        public static Texture2D Render(Camera camera, int width, int height) =>
            Render(camera, width, height, RenderTextureFormat.ARGB32, false);

        /// <summary>As above; keepAlpha reads the alpha channel too (for layering UI over a scene render).</summary>
        public static Texture2D Render(Camera camera, int width, int height, RenderTextureFormat format, bool keepAlpha)
        {
            var rt = new RenderTexture(width, height, 24, format, RenderTextureReadWrite.sRGB);
            var oldTarget = camera.targetTexture;
            try
            {
                var request = new RenderPipeline.StandardRequest { destination = rt };
                if (RenderPipeline.SupportsRenderRequest(camera, request))
                    RenderPipeline.SubmitRenderRequest(camera, request);
                else
                {
                    camera.targetTexture = rt;
                    camera.Render();
                }

                var previous = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(width, height, keepAlpha ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
                RenderTexture.active = previous;
                return tex;
            }
            finally
            {
                camera.targetTexture = oldTarget;
                rt.Release();
                Object.DestroyImmediate(rt);
            }
        }

        /// <summary>Writes a texture to a PNG, making the folder if needed.</summary>
        public static void Save(Texture2D tex, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Debug.Log($"RenderShot: wrote {Path.GetFullPath(path)}");
        }

        /// <summary>Places pictures of equal height side by side with a gap between them.</summary>
        public static Texture2D SideBySide(Texture2D[] pictures, int gap, Color gapColour)
        {
            int width = gap * (pictures.Length - 1), height = 0;
            foreach (var p in pictures) { width += p.width; height = Mathf.Max(height, p.height); }
            var outTex = new Texture2D(width, height, TextureFormat.RGB24, false);
            var fill = new Color[width * height];
            for (int i = 0; i < fill.Length; i++) fill[i] = gapColour;
            outTex.SetPixels(fill);
            int x = 0;
            foreach (var p in pictures)
            {
                outTex.SetPixels(x, 0, p.width, p.height, p.GetPixels());
                x += p.width + gap;
            }
            outTex.Apply();
            return outTex;
        }
    }
}
