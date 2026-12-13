namespace Stringer.Rules
{
    /// <summary>A clip's grade and the reasons for it (results screen, p1-take-loop).</summary>
    public sealed class ClipBreakdown
    {
        public float Score;
        public Grade Letter;
        /// <summary>Averages over the best window.</summary>
        public float Size, Centre, Steadiness, Light, Freshness;
        /// <summary>Separate combo runs in the clip.</summary>
        public int ComboCount;
        public CategoryTags Categories;
        public SampleFlags Penalties;
        public bool Confiscated;
        public int SampleCount, WindowStart, WindowLength;

        public const string ConfiscatedTag = "Tape confiscated";
    }
}
