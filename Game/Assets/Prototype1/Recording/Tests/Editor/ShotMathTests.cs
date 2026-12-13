using NUnit.Framework;
using UnityEngine;

namespace Stringer.Recording.Tests
{
    public class ShotMathTests
    {
        // Camera at the origin looking along +Z, 50 degree vertical field of view, 16:9.
        static Matrix4x4 ViewProjection()
        {
            var view = Matrix4x4.Scale(new Vector3(1f, 1f, -1f)); // Unity view space looks down -Z
            return Matrix4x4.Perspective(50f, 16f / 9f, 0.1f, 120f) * view;
        }

        [Test]
        public void CentredBoxAndBoxBehindTheCamera()
        {
            // A 2 m cube 10 m ahead: its near face (9 m) spans 1 m / 9 m / tan(25 deg) of the half-height.
            Assert.IsTrue(ShotMath.Measure(ViewProjection(), new Bounds(new Vector3(0f, 0f, 10f), Vector3.one * 2f), out float area, out float off));
            float halfY = (1f / 9f) / Mathf.Tan(25f * Mathf.Deg2Rad);
            float halfX = halfY / (16f / 9f);
            Assert.AreEqual(halfX * halfY, area, 1e-4f, "screen area");
            Assert.AreEqual(0f, off, 1e-4f, "centred");

            Assert.IsFalse(ShotMath.Measure(ViewProjection(), new Bounds(new Vector3(0f, 0f, -10f), Vector3.one * 2f), out area, out _));
            Assert.AreEqual(0f, area, "behind the camera");
        }
    }
}
