using UnityEngine;

namespace Stringer.Shared
{
    public enum LightZoneShape { Sphere, Cone }

    /// <summary>
    /// A volume of "how lit is it here", 0-1, read by grading (p1-grading-rules) to judge a subject's light.
    /// Costs nothing at runtime: it is data, not a light.
    /// </summary>
    public class LightZone : MonoBehaviour
    {
        [Tooltip("Sphere: lit all round. Cone: lit only inside a cone pointing along this object's forward.")]
        public LightZoneShape shape = LightZoneShape.Sphere;

        [Tooltip("How lit the centre of the zone is, 0 = dark, 1 = fully lit.")]
        [Range(0f, 1f)] public float intensity = 0.9f;

        [Tooltip("How far the light reaches, in metres. It fades evenly to nothing at this distance.")]
        [Range(0.5f, 50f)] public float radius = 9f;

        [Tooltip("Cone only: half the opening angle, in degrees.")]
        [Range(1f, 89f)] public float coneAngle = 35f;

        /// <summary>Light level 0-1 this zone gives at a world point (linear fade to 0 at the radius).</summary>
        public float LevelAt(Vector3 worldPoint)
        {
            var offset = worldPoint - transform.position;
            float distance = offset.magnitude;
            if (distance >= radius) return 0f;
            if (shape == LightZoneShape.Cone && distance > 1e-4f && Vector3.Angle(transform.forward, offset) > coneAngle)
                return 0f;
            return intensity * (1f - distance / radius);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
