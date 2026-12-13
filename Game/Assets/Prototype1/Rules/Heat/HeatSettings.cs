namespace Stringer.Rules.Heat
{
    /// <summary>Heat numbers (spec p1-cop-heat). Defaults are the spec's first guess.</summary>
    public sealed class HeatSettings
    {
        public float Max = 100f;
        public float HandlingBodyPerSecond = 30f, HandlingPropPerSecond = 12f, TapeSeen = 15f;
        public float InsidePerimeterPerSecond = 8f, ReenterAfterKickPerSecond = 20f;
        public float DecayPerSecond = 4f, DecayDelay = 3f;
        public float Warning = 25f, KickedOff = 50f, Confiscated = 80f;
    }
}
