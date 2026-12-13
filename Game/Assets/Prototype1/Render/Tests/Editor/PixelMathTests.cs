using NUnit.Framework;

namespace Stringer.Render.Tests
{
    public class PixelMathTests
    {
        [TestCase(1920, 1080, 2, 960, 540)]
        [TestCase(1920, 1080, 4, 480, 270)]
        [TestCase(1920, 1080, 6, 320, 180)]
        [TestCase(1366, 768, 4, 342, 192)]
        public void InternalSizeIsOutputOverScaleRoundedUp(int w, int h, int scale, int expectW, int expectH)
        {
            var (iw, ih) = PixelMath.InternalSize(w, h, scale);
            Assert.AreEqual(expectW, iw, "width");
            Assert.AreEqual(expectH, ih, "height");
        }
    }
}
