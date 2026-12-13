using Stringer.Rules.Heat;
using UnityEngine;

namespace Stringer.Rules
{
    /// <summary>Heat rules and the cop's behaviour, changeable in the Inspector (spec p1-cop-heat).</summary>
    [CreateAssetMenu(menuName = "Stringer/Heat Tuning", fileName = "HeatTuning")]
    public class HeatTuning : ScriptableObject
    {
        [Header("Heat gains (per second while the cop sees you)")]
        [Tooltip("Handling a body.")] [Range(0f, 100f)] public float handlingBody = 30f;
        [Tooltip("Handling a prop.")] [Range(0f, 100f)] public float handlingProp = 12f;
        [Tooltip("Each tape strip the cop sees you put down (once).")] [Range(0f, 100f)] public float tapeSeen = 15f;
        [Tooltip("Standing inside the police tape.")] [Range(0f, 100f)] public float insidePerimeter = 8f;
        [Tooltip("Inside the tape again after being kicked off.")] [Range(0f, 100f)] public float reenterAfterKick = 20f;

        [Header("Decay")]
        [Tooltip("Heat lost per second once you have been clean for a while.")] [Range(0f, 50f)] public float decayPerSecond = 4f;
        [Tooltip("Seconds without a gain before Heat starts to fall.")] [Range(0f, 30f)] public float decayDelay = 3f;

        [Header("Thresholds (0-100)")]
        [Tooltip("The cop warns you.")] [Range(0f, 100f)] public float warning = 25f;
        [Tooltip("You are moved outside the tape.")] [Range(0f, 100f)] public float kickedOff = 50f;
        [Tooltip("The tape is taken and the take ends.")] [Range(0f, 100f)] public float confiscated = 80f;

        [Header("The cop")]
        [Tooltip("Earliest the cop parks, seconds into the take.")] [Range(5f, 300f)] public float arriveMin = 50f;
        [Tooltip("Latest the cop parks, seconds into the take.")] [Range(5f, 300f)] public float arriveMax = 70f;
        [Tooltip("Seconds of 'Cop ETA' warning before the cop parks.")] [Range(0f, 60f)] public float etaWarning = 15f;
        [Tooltip("Patrol car speed, metres per second.")] [Range(1f, 40f)] public float carSpeed = 12f;
        [Tooltip("Light bar flashes per second.")] [Range(0.5f, 10f)] public float flashHz = 2f;
        [Tooltip("Seconds after parking before the tape goes up.")] [Range(0f, 60f)] public float perimeterDelay = 10f;
        [Tooltip("Radius of the police tape ring around the wreck, metres.")] [Range(2f, 20f)] public float perimeterRadius = 8f;
        [Tooltip("Cop walking speed, metres per second.")] [Range(0.5f, 5f)] public float walkSpeed = 1.4f;
        [Tooltip("Seconds the cop pauses at each patrol point, facing the wreck.")] [Range(0f, 20f)] public float patrolPause = 3f;
        [Tooltip("Cop's field of view, degrees.")] [Range(10f, 360f)] public float visionAngle = 100f;
        [Tooltip("How far the cop sees, metres.")] [Range(2f, 60f)] public float visionRange = 18f;
        [Tooltip("Vision checks per second.")] [Range(1f, 30f)] public float visionChecksPerSecond = 5f;

        [Header("Screen")]
        [Tooltip("Seconds the cop's bark stays on screen.")] [Range(0.5f, 10f)] public float barkSeconds = 3f;
        [Tooltip("Seconds of the fade when you are kicked off.")] [Range(0.1f, 3f)] public float kickFadeSeconds = 0.4f;

        public HeatSettings ToSettings() => new HeatSettings
        {
            HandlingBodyPerSecond = handlingBody, HandlingPropPerSecond = handlingProp, TapeSeen = tapeSeen,
            InsidePerimeterPerSecond = insidePerimeter, ReenterAfterKickPerSecond = reenterAfterKick,
            DecayPerSecond = decayPerSecond, DecayDelay = decayDelay,
            Warning = warning, KickedOff = kickedOff, Confiscated = confiscated,
        };
    }
}
