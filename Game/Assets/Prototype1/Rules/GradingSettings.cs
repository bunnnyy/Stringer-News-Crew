namespace Stringer.Rules
{
    /// <summary>Every grading number (spec p1-grading-rules). Defaults are the spec's first guess.</summary>
    public sealed class GradingSettings
    {
        // Size: area < SizeMin = 0; SizeMin..SizeFull rises 0-1; SizeFull..SizeBig = 1; SizeBig..SizeHuge falls to SizeHugeValue.
        public float SizeMin = 0.005f, SizeFull = 0.15f, SizeBig = 0.45f, SizeHuge = 0.8f, SizeHugeValue = 0.6f;
        // Centre: off-centre up to CentreFree = 1, falling to CentreEdgeValue at the edge.
        public float CentreFree = 0.35f, CentreEdgeValue = 0.4f;
        // Occlusion.
        public float BlockedValue = 0.25f;
        // Steadiness: turn speed up to SteadyFree = 1, falling to SteadyWorstValue at SteadyWorst; over ShakyOver flags Shaky.
        public float SteadyFree = 15f, SteadyWorst = 120f, SteadyWorstValue = 0.3f, ShakyOver = 60f;
        // Light factor = LightBase + LightSpan x light; under DarkUnder flags Dark.
        public float LightBase = 0.25f, LightSpan = 0.75f, DarkUnder = 0.2f;
        // Freshness.
        public float FreshGolden = 1f, FreshCopsOnScene = 0.75f;
        // Continuity.
        public float AnchorReach = 6f, AnchorToWreckMax = 8f, FactCheckMultiplier = 0.85f;
        // Combo "Family Tragedy".
        public int ComboOtherFamilyProps = 2;
        public float ComboMultiplier = 1.5f;
        // Clips.
        public int SamplesPerSecond = 5;
        public float BestWindowSeconds = 10f;
        // Letters (score at or above).
        public float LetterS = 24f, LetterA = 17f, LetterB = 11f, LetterC = 6f, LetterD = 3f;
        // Tags.
        public float CategoryTagShare = 0.2f, PenaltyTagShare = 0.25f;
        // Live meter.
        public float LiveSeconds = 2f;

        public int WindowSamples => (int)(BestWindowSeconds * SamplesPerSecond + 0.5f);
        public int LiveSamples => (int)(LiveSeconds * SamplesPerSecond + 0.5f);
    }
}
