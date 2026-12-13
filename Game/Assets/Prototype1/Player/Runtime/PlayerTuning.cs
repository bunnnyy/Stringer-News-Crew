using UnityEngine;

namespace Stringer.Player
{
    /// <summary>Walking and camera numbers the director can change in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Stringer/Player Tuning", fileName = "PlayerTuning")]
    public class PlayerTuning : ScriptableObject
    {
        [Header("Moving")]
        [Tooltip("Walking speed, metres per second.")]
        [Range(0.5f, 10f)] public float walkSpeed = 3f;

        [Tooltip("Running speed (hold Shift), metres per second.")]
        [Range(0.5f, 15f)] public float runSpeed = 5.5f;

        [Tooltip("How fast the player speeds up and slows down, metres per second per second.")]
        [Range(1f, 60f)] public float acceleration = 12f;

        [Tooltip("Gravity, metres per second per second (negative pulls down).")]
        [Range(-60f, -1f)] public float gravity = -20f;

        [Tooltip("Small downward push that keeps the player glued to the ground on slopes and kerbs.")]
        [Range(0f, 5f)] public float groundStick = 1f;

        [Tooltip("How fast the character turns to face where it walks, degrees per second.")]
        [Range(90f, 2000f)] public float turnSpeed = 720f;

        [Header("Walk bob")]
        [Tooltip("How far the body bobs up and down while moving, metres.")]
        [Range(0f, 0.2f)] public float bobHeight = 0.04f;

        [Tooltip("Bobs per metre walked.")]
        [Range(0f, 4f)] public float bobsPerMetre = 1.4f;

        [Header("Camera")]
        [Tooltip("How far behind the character the camera sits, metres.")]
        [Range(1f, 10f)] public float orbitDistance = 3.5f;

        [Tooltip("How far right of the character the camera sits (over-the-shoulder), metres.")]
        [Range(-2f, 2f)] public float shoulderOffset = 0.6f;

        [Tooltip("Height on the character the camera looks from, metres.")]
        [Range(0.5f, 2.5f)] public float pivotHeight = 1.6f;

        [Tooltip("Lowest camera pitch, degrees (negative = looking up).")]
        [Range(-89f, 0f)] public float pitchMin = -60f;

        [Tooltip("Highest camera pitch, degrees (positive = looking down).")]
        [Range(0f, 89f)] public float pitchMax = 70f;

        [Tooltip("Camera pitch at the start, degrees.")]
        [Range(-30f, 45f)] public float startPitch = 8f;

        [Tooltip("Mouse sensitivity, degrees per mouse unit.")]
        [Range(0.01f, 1f)] public float mouseSensitivity = 0.12f;

        [Tooltip("Size of the camera's 'head' when it pulls in in front of walls, metres.")]
        [Range(0.05f, 0.5f)] public float cameraRadius = 0.2f;

        [Tooltip("Closest the camera may pull in to the character, metres.")]
        [Range(0.1f, 2f)] public float cameraMinDistance = 0.4f;
    }
}
