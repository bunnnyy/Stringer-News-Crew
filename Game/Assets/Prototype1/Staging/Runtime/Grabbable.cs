using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>
    /// Something the player can grab and tape. Ragdoll limbs each get one, with <see cref="massGroup"/> set to the
    /// ragdoll root so the whole body's mass slows the player.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Grabbable : MonoBehaviour
    {
        [Tooltip("On for a body (victim limb): grabbing it counts as handling a body, not a prop.")]
        public bool isBody;

        [Tooltip("Ragdoll root for a limb: the mass of every rigidbody under it counts. Empty for a single prop.")]
        public Transform massGroup;

        Rigidbody body;
        float groupMass = -1f;
        GameObject tapeStrip;

        public Rigidbody Body => body != null ? body : (body = GetComponent<Rigidbody>());
        public bool IsTaped { get; private set; }
        public bool IsHeld { get; internal set; }

        /// <summary>Mass that slows the player: the whole ragdoll for a limb, else this body.</summary>
        public float TotalMass
        {
            get
            {
                if (massGroup == null) return Body.mass;
                if (groupMass < 0f)
                {
                    groupMass = 0f;
                    foreach (var rb in massGroup.GetComponentsInChildren<Rigidbody>()) groupMass += rb.mass;
                }
                return groupMass;
            }
        }

        internal void Tape(GameObject strip)
        {
            var rb = Body;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            IsTaped = true;
            tapeStrip = strip;
        }

        internal GameObject Peel()
        {
            var rb = Body;
            rb.isKinematic = false;
            rb.WakeUp();
            IsTaped = false;
            var strip = tapeStrip;
            tapeStrip = null;
            return strip;
        }
    }
}
