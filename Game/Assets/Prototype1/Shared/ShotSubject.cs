using UnityEngine;

namespace Stringer.Shared
{
    /// <summary>Something worth filming: its story category, base value and where the camera should aim.</summary>
    public class ShotSubject : MonoBehaviour
    {
        [Tooltip("What kind of story this subject tells.")]
        public ShotCategory category;

        [Tooltip("How much this subject is worth in a shot before framing, light and combos.")]
        [Range(0f, 20f)] public float baseValue = 1f;

        [Tooltip("The point the camera has to frame. Empty = this object's position.")]
        public Transform aimPoint;

        [Tooltip("Extra facts for combos.")]
        public ShotFlags flags;

        public Vector3 AimPosition => aimPoint != null ? aimPoint.position : transform.position;
    }
}
