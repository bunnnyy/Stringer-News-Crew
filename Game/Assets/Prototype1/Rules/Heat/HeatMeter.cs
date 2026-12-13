namespace Stringer.Rules.Heat
{
    /// <summary>
    /// Heat 0-100 (spec p1-cop-heat). Nothing happens before the cop arrives. Being seen staging adds Heat; after
    /// DecayDelay seconds without a gain it decays. Crossing Warning, Kicked off and Tape confiscated upward raises
    /// an event; Warning and Kicked off can fire again after Heat has fallen below them, confiscation only once.
    /// </summary>
    public sealed class HeatMeter
    {
        readonly HeatSettings s;
        float sinceGain;

        public float Heat { get; private set; }
        public bool CopArrived { get; private set; }
        public bool WasKickedOff { get; private set; }
        public bool IsConfiscated { get; private set; }

        public HeatMeter(HeatSettings settings) => s = settings;

        public void CopArrives() => CopArrived = true;

        public void Reset()
        {
            Heat = 0f;
            sinceGain = 0f;
            CopArrived = false;
            WasKickedOff = false;
            IsConfiscated = false;
        }

        public HeatEvents Step(HeatInput input, float dt)
        {
            if (!CopArrived || IsConfiscated) return HeatEvents.None;
            float before = Heat;
            float gain = 0f;
            if (input.Seen)
            {
                if (input.HandlingBody) gain += s.HandlingBodyPerSecond * dt;
                else if (input.HandlingProp) gain += s.HandlingPropPerSecond * dt;
                if (input.InsidePerimeter)
                    gain += (WasKickedOff ? s.ReenterAfterKickPerSecond : s.InsidePerimeterPerSecond) * dt;
                gain += input.Tapes * s.TapeSeen;
            }

            if (gain > 0f)
            {
                Heat += gain;
                sinceGain = 0f;
            }
            else
            {
                sinceGain += dt;
                if (sinceGain >= s.DecayDelay) Heat -= s.DecayPerSecond * dt;
            }
            if (Heat < 0f) Heat = 0f;
            if (Heat > s.Max) Heat = s.Max;

            var events = HeatEvents.None;
            if (before < s.Warning && Heat >= s.Warning) events |= HeatEvents.Warning;
            if (before < s.KickedOff && Heat >= s.KickedOff) { events |= HeatEvents.KickedOff; WasKickedOff = true; }
            if (before < s.Confiscated && Heat >= s.Confiscated) { events |= HeatEvents.Confiscated; IsConfiscated = true; }
            return events;
        }
    }
}
