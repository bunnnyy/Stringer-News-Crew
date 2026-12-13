using UnityEngine;

namespace Stringer.Recording
{
    /// <summary>
    /// Where a subject sits in the frame, from its bounds' 8 corners (spec p1-viewfinder): the fraction of the frame
    /// its screen rectangle covers and how far its centre is from the frame centre (0 = centre, 1 = edge).
    /// </summary>
    public static class ShotMath
    {
        /// <summary>False (area 0) when the subject is entirely behind the camera or outside the frame.</summary>
        public static bool Measure(Matrix4x4 viewProjection, Bounds bounds, out float area, out float offCentre)
        {
            area = 0f;
            offCentre = 1f;
            Vector3 c = bounds.center, e = bounds.extents;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            int inFront = 0;
            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector4(
                    c.x + ((i & 1) == 0 ? -e.x : e.x),
                    c.y + ((i & 2) == 0 ? -e.y : e.y),
                    c.z + ((i & 4) == 0 ? -e.z : e.z), 1f);
                Vector4 clip = viewProjection * corner;
                if (clip.w <= 1e-4f) continue; // behind the camera
                inFront++;
                float x = clip.x / clip.w, y = clip.y / clip.w;
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
            if (inFront == 0) return false;

            float cx0 = Mathf.Max(minX, -1f), cx1 = Mathf.Min(maxX, 1f);
            float cy0 = Mathf.Max(minY, -1f), cy1 = Mathf.Min(maxY, 1f);
            if (cx1 <= cx0 || cy1 <= cy0) return false;

            area = (cx1 - cx0) * (cy1 - cy0) / 4f;
            offCentre = Mathf.Min(1f, Mathf.Max(Mathf.Abs((cx0 + cx1) * 0.5f), Mathf.Abs((cy0 + cy1) * 0.5f)));
            return true;
        }
    }
}
