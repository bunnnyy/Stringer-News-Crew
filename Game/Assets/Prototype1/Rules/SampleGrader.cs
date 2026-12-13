namespace Stringer.Rules
{
    /// <summary>Scores one sample of footage (spec p1-grading-rules). Pure, allocation-free.</summary>
    public static class SampleGrader
    {
        public static float Size(float area, GradingSettings s)
        {
            if (area < s.SizeMin) return 0f;
            if (area < s.SizeFull) return (area - s.SizeMin) / (s.SizeFull - s.SizeMin);
            if (area <= s.SizeBig) return 1f;
            if (area < s.SizeHuge) return Lerp(1f, s.SizeHugeValue, (area - s.SizeBig) / (s.SizeHuge - s.SizeBig));
            return s.SizeHugeValue;
        }

        public static float Centre(float offCentre, GradingSettings s)
        {
            if (offCentre <= s.CentreFree) return 1f;
            if (offCentre >= 1f) return s.CentreEdgeValue;
            return Lerp(1f, s.CentreEdgeValue, (offCentre - s.CentreFree) / (1f - s.CentreFree));
        }

        public static float Steadiness(float turnSpeed, GradingSettings s)
        {
            if (turnSpeed <= s.SteadyFree) return 1f;
            if (turnSpeed >= s.SteadyWorst) return s.SteadyWorstValue;
            return Lerp(1f, s.SteadyWorstValue, (turnSpeed - s.SteadyFree) / (s.SteadyWorst - s.SteadyFree));
        }

        public static float LightFactor(float light, GradingSettings s) => s.LightBase + s.LightSpan * Clamp01(light);

        public static float Freshness(IncidentPhase phase, GradingSettings s) =>
            phase == IncidentPhase.Golden ? s.FreshGolden : s.FreshCopsOnScene;

        /// <summary>A family prop is believable when an anchor is close and that anchor is close to the wreck.</summary>
        public static bool Believable(in SubjectInput x, GradingSettings s) =>
            x.DistanceToAnchor <= s.AnchorReach && x.AnchorToWreck <= s.AnchorToWreckMax;

        public static SampleResult Score(SampleInput input, GradingSettings s)
        {
            var r = new SampleResult();
            float sum = 0f, best = -1f;
            bool factCheck = false, obstructed = false, topDark = false;
            bool anchorSeen = false, victimOrWreckSeen = false;
            int believableFamilySeen = 0;

            for (int i = 0; i < input.Count; i++)
            {
                ref readonly var x = ref input.Subjects[i];
                bool family = (x.Role & SubjectRole.FamilyProp) != 0;
                if (family && !Believable(x, s)) { factCheck = true; continue; } // scores 0

                float size = Size(x.ScreenArea, s);
                float centre = Centre(x.OffCentre, s);
                float occlusion = x.Visibility == Visibility.Visible ? 1f : s.BlockedValue;
                if (x.Visibility == Visibility.BlockedByCop) obstructed = true;
                float light = LightFactor(x.Light, s);
                float score = x.BaseValue * size * centre * occlusion * input.CameraQuality * light;

                r.AddCategory(x.Category, score);
                sum += score;
                if (score > best)
                {
                    best = score;
                    r.TopSize = size;
                    r.TopCentre = centre;
                    r.TopLight = light;
                    topDark = x.Light < s.DarkUnder;
                }

                if (x.Visibility != Visibility.Visible || size <= 0f) continue;
                if ((x.Role & SubjectRole.FamilyAnchor) != 0) anchorSeen = true;
                if (family) believableFamilySeen++;
                if ((x.Role & (SubjectRole.Wreck | SubjectRole.Victim)) != 0) victimOrWreckSeen = true;
            }

            r.Steadiness = Steadiness(input.TurnSpeed, s);
            r.Freshness = Freshness(input.Phase, s);
            bool combo = anchorSeen && victimOrWreckSeen && believableFamilySeen >= s.ComboOtherFamilyProps;

            float total = sum * r.Steadiness * r.Freshness;
            if (combo) total *= s.ComboMultiplier;
            if (factCheck) total *= s.FactCheckMultiplier;
            r.Score = total;

            if (input.TurnSpeed > s.ShakyOver) r.Flags |= SampleFlags.Shaky;
            if (topDark) r.Flags |= SampleFlags.Dark;
            if (obstructed) r.Flags |= SampleFlags.Obstructed;
            if (factCheck) r.Flags |= SampleFlags.FactCheck;
            if (combo) r.Flags |= SampleFlags.Combo;
            return r;
        }

        static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);
        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
