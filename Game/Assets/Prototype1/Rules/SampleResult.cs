namespace Stringer.Rules
{
    /// <summary>One graded sample. A plain value: storing it never allocates.</summary>
    public struct SampleResult
    {
        public float Score;
        public SampleFlags Flags;
        // Subject score per category (after continuity, before sample multipliers), for category tags.
        public float Tragedy, Spectacle, Crime, HumanInterest, Absurd;
        // Factors of the top-scoring subject, and the sample's own factors, for the breakdown.
        public float TopSize, TopCentre, TopLight, Steadiness, Freshness;

        public float CategoryScore(GradeCategory c)
        {
            switch (c)
            {
                case GradeCategory.Tragedy: return Tragedy;
                case GradeCategory.Spectacle: return Spectacle;
                case GradeCategory.Crime: return Crime;
                case GradeCategory.HumanInterest: return HumanInterest;
                default: return Absurd;
            }
        }

        public void AddCategory(GradeCategory c, float score)
        {
            switch (c)
            {
                case GradeCategory.Tragedy: Tragedy += score; break;
                case GradeCategory.Spectacle: Spectacle += score; break;
                case GradeCategory.Crime: Crime += score; break;
                case GradeCategory.HumanInterest: HumanInterest += score; break;
                default: Absurd += score; break;
            }
        }
    }
}
