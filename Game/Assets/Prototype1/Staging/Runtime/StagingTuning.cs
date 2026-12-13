using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>Grab and gaffer-tape numbers the director can change in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Stringer/Staging Tuning", fileName = "StagingTuning")]
    public class StagingTuning : ScriptableObject
    {
        [Header("Reaching")]
        [Tooltip("How far from the character's chest something can be and still be grabbed, metres.")]
        [Range(0.5f, 5f)] public float reach = 2.5f;

        [Tooltip("Height of the character's chest, where reach and the hold point are measured from, metres.")]
        [Range(0.5f, 2f)] public float chestHeight = 1.3f;

        [Header("Holding")]
        [Tooltip("How far in front of the chest a held thing floats at first, metres.")]
        [Range(0.5f, 4f)] public float holdDistance = 1.5f;

        [Tooltip("Closest the scroll wheel brings a held thing, metres.")]
        [Range(0.3f, 4f)] public float holdDistanceMin = 1f;

        [Tooltip("Furthest the scroll wheel pushes a held thing, metres.")]
        [Range(0.5f, 6f)] public float holdDistanceMax = 3f;

        [Tooltip("Metres per scroll-wheel notch.")]
        [Range(0.05f, 1f)] public float scrollStep = 0.25f;

        [Tooltip("How eagerly a held thing chases the hold point (per second). Higher = snappier.")]
        [Range(1f, 40f)] public float followRate = 12f;

        [Tooltip("Strongest pull on a held thing, newtons. Heavy things trail behind.")]
        [Range(50f, 5000f)] public float maxForce = 900f;

        [Tooltip("Anything heavier than this (kg, whole ragdoll for a limb) is dragged along the ground, never lifted.")]
        [Range(10f, 500f)] public float liftLimit = 150f;

        [Tooltip("Q/E turning speed of a held thing, degrees per second.")]
        [Range(10f, 360f)] public float rotateSpeed = 90f;

        [Tooltip("Spin damping on a held thing so it does not twirl.")]
        [Range(0f, 30f)] public float heldAngularDrag = 8f;

        [Header("Slowing the player")]
        [Tooltip("Speed multiplier = 1 - mass / this (kg).")]
        [Range(10f, 500f)] public float speedReferenceMass = 120f;

        [Tooltip("The slowest the player gets while holding something.")]
        [Range(0.1f, 1f)] public float minSpeedMultiplier = 0.35f;

        [Header("Gaffer tape")]
        [Tooltip("Tape strips per take.")]
        [Range(1, 50)] public int stripsPerTake = 10;

        [Tooltip("Length of a tape strip, metres.")]
        [Range(0.1f, 1f)] public float stripLength = 0.35f;

        [Header("Ragdoll sleep (performance)")]
        [Tooltip("A released ragdoll counts as still when every body is slower than this, metres per second.")]
        [Range(0.01f, 1f)] public float ragdollStillSpeed = 0.05f;

        [Tooltip("Seconds a released ragdoll must stay still before it freezes.")]
        [Range(0.1f, 5f)] public float ragdollStillFor = 0.5f;

        [Tooltip("A released ragdoll freezes after this many seconds even if it is still moving.")]
        [Range(0.5f, 20f)] public float ragdollMaxSettle = 3f;

        [Tooltip("Most ragdolls simulating at once; extra ones freeze, longest-settling first.")]
        [Range(1, 10)] public int maxActiveRagdolls = 3;

        [Header("Flare light (the scene's one real light for flares)")]
        [Tooltip("Brightness of the red light at the lit flare nearest the camera.")]
        [Range(0f, 30f)] public float flareLightIntensity = 4f;

        [Tooltip("How far the flare light reaches, metres.")]
        [Range(1f, 20f)] public float flareLightRange = 6f;

        [Tooltip("Height of the light above the flare, metres.")]
        [Range(0f, 2f)] public float flareLightHeight = 0.3f;

        [Tooltip("Flicker strength: 0.1 = brightness wobbles 10 % up and down.")]
        [Range(0f, 0.5f)] public float flareFlicker = 0.1f;

        [Tooltip("Flickers per second.")]
        [Range(0f, 30f)] public float flareFlickerHz = 8f;

        [Tooltip("Seconds between checks for the lit flare nearest the camera.")]
        [Range(0.05f, 2f)] public float flareLightRetarget = 0.2f;
    }
}
