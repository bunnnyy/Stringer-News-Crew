using UnityEngine;

namespace Stringer.Recording
{
    /// <summary>Camcorder and viewfinder numbers the director can change in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Stringer/Camcorder Tuning", fileName = "CamcorderTuning")]
    public class CamcorderTuning : ScriptableObject
    {
        [Header("Looking through it")]
        [Tooltip("Eye height of the camcorder view, metres.")] [Range(1f, 2f)] public float eyeHeight = 1.6f;
        [Tooltip("Field of view when raised, degrees.")] [Range(20f, 80f)] public float fieldOfView = 50f;
        [Tooltip("Tightest zoom, degrees.")] [Range(10f, 60f)] public float zoomMin = 30f;
        [Tooltip("Widest zoom, degrees.")] [Range(30f, 90f)] public float zoomMax = 60f;
        [Tooltip("Degrees of zoom per scroll notch.")] [Range(1f, 15f)] public float zoomStep = 5f;
        [Tooltip("Walking speed multiplier while raised (walk 3 m/s x 0.5 = 1.5 m/s).")] [Range(0.35f, 1f)] public float raisedSpeedFactor = 0.5f;

        [Header("Walking sway (makes standing still steadier)")]
        [Tooltip("How far the view bobs while walking, metres.")] [Range(0f, 0.1f)] public float swayHeight = 0.02f;
        [Tooltip("How far the view rolls and nods while walking, degrees.")] [Range(0f, 5f)] public float swayAngle = 0.8f;
        [Tooltip("Sways per metre walked.")] [Range(0f, 4f)] public float swaysPerMetre = 1.2f;

        [Header("Tape and sampling")]
        [Tooltip("Seconds of tape per take.")] [Range(10f, 900f)] public float tapeSeconds = 180f;
        [Tooltip("Seconds between grading samples.")] [Range(0.05f, 1f)] public float sampleInterval = 0.2f;
        [Tooltip("Subjects further than this (metres) are not graded.")] [Range(5f, 120f)] public float maxSubjectDistance = 40f;
        [Tooltip("Camcorder picture quality (grading).")] [Range(0f, 1f)] public float cameraQuality = 0.8f;

        [Header("Viewfinder look")]
        [Tooltip("Score at the top of the shot bar.")] [Range(10f, 60f)] public float railTopScore = 30f;
        [Tooltip("Picture noise in good light (0-1).")] [Range(0f, 1f)] public float noiseMin = 0.04f;
        [Tooltip("Picture noise in the dark (0-1).")] [Range(0f, 1f)] public float noiseMax = 0.175f;
        [Tooltip("Seconds the combo pop-up stays up.")] [Range(0.3f, 5f)] public float comboPopupSeconds = 1.6f;
    }
}
