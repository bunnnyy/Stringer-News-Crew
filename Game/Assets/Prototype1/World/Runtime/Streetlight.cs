using UnityEngine;

namespace Stringer.World
{
    /// <summary>Marks a streetlight. A dead one gives no light and has no LightZone.</summary>
    public class Streetlight : MonoBehaviour
    {
        [Tooltip("A dead streetlight is dark: no glowing head, no light cone, no lit zone.")]
        public bool dead;
    }
}
