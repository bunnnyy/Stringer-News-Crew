using System.Collections.Generic;

namespace Stringer.Rules
{
    /// <summary>Grades a whole clip from its samples (spec p1-grading-rules).</summary>
    public static class ClipGrader
    {
        /// <summary>
        /// Mean of the best window (10 s = 50 samples). A shorter clip: mean of all its samples x (length / 10 s).
        /// </summary>
        public static float ClipScore(IReadOnlyList<SampleResult> samples, GradingSettings s, out int windowStart, out int windowLength)
        {
            int n = samples.Count, w = s.WindowSamples;
            windowStart = 0;
            windowLength = n;
            if (n == 0) return 0f;
            if (n < w)
            {
                float all = 0f;
                for (int i = 0; i < n; i++) all += samples[i].Score;
                float seconds = (float)n / s.SamplesPerSecond;
                return all / n * (seconds / s.BestWindowSeconds);
            }

            float sum = 0f;
            for (int i = 0; i < w; i++) sum += samples[i].Score;
            float best = sum;
            for (int i = w; i < n; i++)
            {
                sum += samples[i].Score - samples[i - w].Score;
                if (sum > best) { best = sum; windowStart = i - w + 1; }
            }
            windowLength = w;
            return best / w;
        }

        public static ClipBreakdown Grade(IReadOnlyList<SampleResult> samples, GradingSettings s)
        {
            var b = new ClipBreakdown { SampleCount = samples.Count };
            b.Score = ClipScore(samples, s, out b.WindowStart, out b.WindowLength);
            b.Letter = Letters.FromScore(b.Score, s);

            for (int i = b.WindowStart; i < b.WindowStart + b.WindowLength; i++)
            {
                var r = samples[i];
                b.Size += r.TopSize;
                b.Centre += r.TopCentre;
                b.Light += r.TopLight;
                b.Steadiness += r.Steadiness;
                b.Freshness += r.Freshness;
            }
            if (b.WindowLength > 0)
            {
                float k = 1f / b.WindowLength;
                b.Size *= k; b.Centre *= k; b.Light *= k; b.Steadiness *= k; b.Freshness *= k;
            }

            var tags = new TagCounter();
            bool inCombo = false;
            for (int i = 0; i < samples.Count; i++)
            {
                var r = samples[i];
                tags.Add(r);
                bool combo = (r.Flags & SampleFlags.Combo) != 0;
                if (combo && !inCombo) b.ComboCount++;
                inCombo = combo;
            }
            b.Categories = tags.Categories(s);
            b.Penalties = tags.Penalties(s);
            return b;
        }

        /// <summary>The cop took the tape: every clip is an F tagged "Tape confiscated".</summary>
        public static ClipBreakdown Confiscated(int sampleCount) =>
            new ClipBreakdown { Score = 0f, Letter = Rules.Grade.F, Confiscated = true, SampleCount = sampleCount };
    }
}
