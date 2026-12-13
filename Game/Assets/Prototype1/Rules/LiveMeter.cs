namespace Stringer.Rules
{
    /// <summary>
    /// The viewfinder's live grade: mean sample score over the last 2 s, plus the clip tag rules over the same
    /// samples. A ring buffer: adding a sample never allocates.
    /// </summary>
    public sealed class LiveMeter
    {
        readonly GradingSettings settings;
        readonly SampleResult[] ring;
        int count, next;

        public LiveMeter(GradingSettings s)
        {
            settings = s;
            ring = new SampleResult[s.LiveSamples > 0 ? s.LiveSamples : 1];
        }

        public void Clear() { count = 0; next = 0; }

        public void Add(in SampleResult r)
        {
            ring[next] = r;
            next = (next + 1) % ring.Length;
            if (count < ring.Length) count++;
        }

        public float Score
        {
            get
            {
                if (count == 0) return 0f;
                float sum = 0f;
                for (int i = 0; i < count; i++) sum += ring[i].Score;
                return sum / count;
            }
        }

        public Grade Letter => Letters.FromScore(Score, settings);

        public void Tags(out CategoryTags categories, out SampleFlags penalties)
        {
            var t = new TagCounter();
            for (int i = 0; i < count; i++) t.Add(ring[i]);
            categories = t.Categories(settings);
            penalties = t.Penalties(settings);
        }
    }
}
