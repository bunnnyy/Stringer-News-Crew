using UnityEngine;

namespace Stringer.Rules
{
    /// <summary>Grading numbers the director can change in the Inspector; the rules read them as GradingSettings.</summary>
    [CreateAssetMenu(menuName = "Stringer/Grading Tuning", fileName = "GradingTuning")]
    public class GradingTuning : ScriptableObject
    {
        [Header("Subject size (fraction of the frame)")]
        [Tooltip("Smaller than this scores nothing.")] [Range(0f, 0.1f)] public float sizeMin = 0.005f;
        [Tooltip("From the minimum up to this, the size score rises to full.")] [Range(0.01f, 0.5f)] public float sizeFull = 0.15f;
        [Tooltip("Full size score up to this.")] [Range(0.1f, 0.9f)] public float sizeBig = 0.45f;
        [Tooltip("Past 'big' the score falls until this size...")] [Range(0.2f, 1f)] public float sizeHuge = 0.8f;
        [Tooltip("...where it stays at this value (too close).")] [Range(0f, 1f)] public float sizeHugeValue = 0.6f;

        [Header("Framing")]
        [Tooltip("Off-centre up to this (0 = centre, 1 = edge) costs nothing.")] [Range(0f, 1f)] public float centreFree = 0.35f;
        [Tooltip("Score multiplier for a subject right at the frame edge.")] [Range(0f, 1f)] public float centreEdgeValue = 0.4f;
        [Tooltip("Score multiplier for a subject that is partly blocked.")] [Range(0f, 1f)] public float blockedValue = 0.25f;

        [Header("Steadiness (camera turn speed, degrees per second)")]
        [Tooltip("Turning slower than this costs nothing.")] [Range(0f, 90f)] public float steadyFree = 15f;
        [Tooltip("At this turn speed and faster, steadiness is at its worst.")] [Range(30f, 360f)] public float steadyWorst = 120f;
        [Tooltip("Worst steadiness multiplier.")] [Range(0f, 1f)] public float steadyWorstValue = 0.3f;
        [Tooltip("Turning faster than this tags the footage Shaky.")] [Range(10f, 360f)] public float shakyOver = 60f;

        [Header("Light and freshness")]
        [Tooltip("Light factor in total darkness.")] [Range(0f, 1f)] public float lightBase = 0.25f;
        [Tooltip("Light factor added at full light.")] [Range(0f, 1f)] public float lightSpan = 0.75f;
        [Tooltip("Light under this tags the footage Dark.")] [Range(0f, 1f)] public float darkUnder = 0.2f;
        [Tooltip("Freshness before the cops arrive.")] [Range(0f, 2f)] public float freshGolden = 1f;
        [Tooltip("Freshness once the cops are on scene.")] [Range(0f, 2f)] public float freshCopsOnScene = 0.75f;
        [Tooltip("Camcorder picture quality.")] [Range(0f, 1f)] public float camcorderQuality = 0.8f;

        [Header("Continuity and combo")]
        [Tooltip("A family prop is believable only within this many metres of a family anchor (car seat).")]
        [Range(0f, 30f)] public float anchorReach = 6f;
        [Tooltip("...and only if that anchor is within this many metres of the wreck.")] [Range(0f, 50f)] public float anchorToWreckMax = 8f;
        [Tooltip("Score multiplier when an unbelievable family prop is in shot.")] [Range(0f, 1f)] public float factCheckMultiplier = 0.85f;
        [Tooltip("Believable family props (besides the car seat) needed for Family Tragedy.")] [Range(1, 8)] public int comboOtherFamilyProps = 2;
        [Tooltip("Family Tragedy score multiplier.")] [Range(1f, 5f)] public float comboMultiplier = 1.5f;

        [Header("Clips and letters")]
        [Tooltip("Length of the best window a clip is graded on, seconds.")] [Range(1f, 60f)] public float bestWindowSeconds = 10f;
        [Tooltip("Score for an S.")] public float letterS = 24f;
        [Tooltip("Score for an A.")] public float letterA = 17f;
        [Tooltip("Score for a B.")] public float letterB = 11f;
        [Tooltip("Score for a C.")] public float letterC = 6f;
        [Tooltip("Score for a D.")] public float letterD = 3f;
        [Tooltip("A category is tagged when it gives at least this share of the clip's score.")] [Range(0f, 1f)] public float categoryTagShare = 0.2f;
        [Tooltip("A penalty is tagged when at least this share of samples has it.")] [Range(0f, 1f)] public float penaltyTagShare = 0.25f;
        [Tooltip("The live meter averages this many seconds.")] [Range(0.4f, 10f)] public float liveSeconds = 2f;

        public GradingSettings ToSettings() => new GradingSettings
        {
            SizeMin = sizeMin, SizeFull = sizeFull, SizeBig = sizeBig, SizeHuge = sizeHuge, SizeHugeValue = sizeHugeValue,
            CentreFree = centreFree, CentreEdgeValue = centreEdgeValue, BlockedValue = blockedValue,
            SteadyFree = steadyFree, SteadyWorst = steadyWorst, SteadyWorstValue = steadyWorstValue, ShakyOver = shakyOver,
            LightBase = lightBase, LightSpan = lightSpan, DarkUnder = darkUnder,
            FreshGolden = freshGolden, FreshCopsOnScene = freshCopsOnScene,
            AnchorReach = anchorReach, AnchorToWreckMax = anchorToWreckMax, FactCheckMultiplier = factCheckMultiplier,
            ComboOtherFamilyProps = comboOtherFamilyProps, ComboMultiplier = comboMultiplier,
            BestWindowSeconds = bestWindowSeconds,
            LetterS = letterS, LetterA = letterA, LetterB = letterB, LetterC = letterC, LetterD = letterD,
            CategoryTagShare = categoryTagShare, PenaltyTagShare = penaltyTagShare, LiveSeconds = liveSeconds,
        };
    }
}
