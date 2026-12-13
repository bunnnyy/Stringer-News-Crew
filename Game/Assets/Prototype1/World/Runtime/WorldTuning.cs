using UnityEngine;

namespace Stringer.World
{
    /// <summary>Street block numbers the director can change in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Stringer/World Tuning", fileName = "WorldTuning")]
    public class WorldTuning : ScriptableObject
    {
        [Header("Ambient")]
        [Tooltip("How bright the unlit night is everywhere, 0 = black, 1 = daylight grey.")]
        [Range(0f, 1f)] public float ambientLevel = 0.2f;

        [Tooltip("Colour of the ambient night light (multiplied by the level above).")]
        public Color ambientTint = new Color(0.85f, 0.9f, 1.1f);

        [Header("Streetlights")]
        [Tooltip("How lit a streetlight's zone counts as for grading, 0-1.")]
        [Range(0f, 1f)] public float streetlightZoneIntensity = 0.9f;

        [Tooltip("How far a streetlight's lit zone reaches, in metres.")]
        [Range(1f, 30f)] public float streetlightZoneRadius = 9f;

        [Tooltip("Brightness of the two real spot lights by the crash.")]
        [Range(0f, 60f)] public float spotIntensity = 18f;

        [Tooltip("Reach of the two real spot lights, in metres.")]
        [Range(1f, 40f)] public float spotRange = 12f;

        [Header("Smoke")]
        [Tooltip("Most smoke particles alive at once (performance cap).")]
        [Range(10, 300)] public int maxSmokeParticles = 300;

        [Tooltip("Smoke puffs per second from the wreck.")]
        [Range(1f, 80f)] public float smokeRate = 24f;
    }
}
