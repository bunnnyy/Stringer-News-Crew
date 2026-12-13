namespace Stringer.Render
{
    /// <summary>
    /// Pixel-look maths (spec p1-pixel-render "Rules"). Pure C#, no engine calls.
    /// </summary>
    public static class PixelMath
    {
        /// <summary>
        /// The low internal resolution: output size divided by the pixel scale, rounded up to whole pixels.
        /// 1920x1080 at 4 = 480x270; 1366x768 at 4 = 342x192.
        /// </summary>
        public static (int width, int height) InternalSize(int outputWidth, int outputHeight, int pixelScale)
        {
            if (pixelScale < 1) pixelScale = 1;
            return (CeilDiv(outputWidth, pixelScale), CeilDiv(outputHeight, pixelScale));
        }

        /// <summary>
        /// The URP render scale that gives <see cref="InternalSize"/>'s width. URP truncates
        /// (output width x render scale), so the value is nudged up a hair to land on the rounded-up width.
        /// </summary>
        public static float RenderScaleFor(int outputWidth, int outputHeight, int pixelScale)
        {
            if (outputWidth < 1) return 1f / (pixelScale < 1 ? 1 : pixelScale);
            var (width, _) = InternalSize(outputWidth, outputHeight, pixelScale);
            return (width + 0.01f) / outputWidth;
        }

        /// <summary>The next pixel scale for the F5 cycle: min, min+1 ... max, then back to min.</summary>
        public static int NextScale(int current, int min, int max)
        {
            return current < min || current >= max ? min : current + 1;
        }

        static int CeilDiv(int value, int divisor)
        {
            if (value <= 0) return 0;
            return (value + divisor - 1) / divisor;
        }
    }
}
