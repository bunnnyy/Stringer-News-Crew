namespace Stringer.Rules
{
    /// <summary>Adds up samples and turns them into category and penalty tags (shared by clips and the live meter).</summary>
    public struct TagCounter
    {
        float tragedy, spectacle, crime, human, absurd;
        int samples, shaky, dark, obstructed, factCheck;

        public void Add(in SampleResult r)
        {
            tragedy += r.Tragedy;
            spectacle += r.Spectacle;
            crime += r.Crime;
            human += r.HumanInterest;
            absurd += r.Absurd;
            samples++;
            if ((r.Flags & SampleFlags.Shaky) != 0) shaky++;
            if ((r.Flags & SampleFlags.Dark) != 0) dark++;
            if ((r.Flags & SampleFlags.Obstructed) != 0) obstructed++;
            if ((r.Flags & SampleFlags.FactCheck) != 0) factCheck++;
        }

        public CategoryTags Categories(GradingSettings s)
        {
            float total = tragedy + spectacle + crime + human + absurd;
            if (total <= 0f) return CategoryTags.None;
            float min = s.CategoryTagShare * total;
            var tags = CategoryTags.None;
            if (tragedy >= min) tags |= CategoryTags.Tragedy;
            if (spectacle >= min) tags |= CategoryTags.Spectacle;
            if (crime >= min) tags |= CategoryTags.Crime;
            if (human >= min) tags |= CategoryTags.HumanInterest;
            if (absurd >= min) tags |= CategoryTags.Absurd;
            return tags;
        }

        public SampleFlags Penalties(GradingSettings s)
        {
            if (samples == 0) return SampleFlags.None;
            float min = s.PenaltyTagShare * samples;
            var tags = SampleFlags.None;
            if (shaky >= min) tags |= SampleFlags.Shaky;
            if (dark >= min) tags |= SampleFlags.Dark;
            if (obstructed >= min) tags |= SampleFlags.Obstructed;
            if (factCheck >= min) tags |= SampleFlags.FactCheck;
            return tags;
        }
    }
}
