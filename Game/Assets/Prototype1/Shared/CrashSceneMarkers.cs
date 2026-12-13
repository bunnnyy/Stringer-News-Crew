using UnityEngine;

namespace Stringer.Shared
{
    /// <summary>
    /// Scene markers other Prototype 1 items read once at start: where the player spawns, the cop's
    /// arrival path (intersection to a stop near the wreck) and the perimeter centre.
    /// </summary>
    public class CrashSceneMarkers : MonoBehaviour
    {
        [Tooltip("Where the player starts, beside their parked car.")]
        public Transform spawn;

        [Tooltip("The cop's arrival path, in order, from the intersection to the stop 15 m from the wreck.")]
        public Transform[] copPath;

        [Tooltip("Centre of the police perimeter (the wreck).")]
        public Transform perimeterCentre;
    }
}
