using UnityEngine;

namespace Stringer.TakeLoop
{
    /// <summary>Take length, wrap-up hold and the deadpan lines (spec p1-take-loop). Original lines only.</summary>
    [CreateAssetMenu(menuName = "Stringer/Take Tuning", fileName = "TakeTuning")]
    public class TakeTuning : ScriptableObject
    {
        [Tooltip("The scene clears after this many seconds.")] [Range(30f, 1800f)] public float takeSeconds = 300f;
        [Tooltip("Hold Tab this long to wrap the take, seconds.")] [Range(0.2f, 5f)] public float wrapHoldSeconds = 1f;
        [Tooltip("Seconds the opening line stays on screen.")] [Range(0f, 15f)] public float introSeconds = 4f;
        [Tooltip("Opening line.")] public string introLine = "Golden minutes. Find the angle.";

        [Header("Deadpan line per letter")]
        public string lineS = "That's not a crash. That's a content pillar.";
        public string lineA = "Strong deliverable. Let's circle back to the bleeding.";
        public string lineB = "Solid. Mediocrity is a choice, and today you chose it partially.";
        public string lineC = "We learn more from our failures. Unfortunately, so do the police.";
        public string lineD = "Every no brings you closer to a yes. This was a no.";
        public string lineF = "Setbacks are just setups. Also, they kept the tape.";
        [Tooltip("Shown when the take has no clips.")] public string lineNoFootage = "No footage. No story.";
    }
}
