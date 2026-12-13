namespace Stringer.Rules
{
    public static class Letters
    {
        /// <summary>S >= 24, A >= 17, B >= 11, C >= 6, D >= 3, else F (numbers from the settings).</summary>
        public static Grade FromScore(float score, GradingSettings s)
        {
            if (score >= s.LetterS) return Grade.S;
            if (score >= s.LetterA) return Grade.A;
            if (score >= s.LetterB) return Grade.B;
            if (score >= s.LetterC) return Grade.C;
            if (score >= s.LetterD) return Grade.D;
            return Grade.F;
        }
    }
}
