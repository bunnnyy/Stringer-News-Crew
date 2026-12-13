namespace Stringer.Rules.Heat
{
    /// <summary>What the cop saw since the last check.</summary>
    public struct HeatInput
    {
        public bool Seen;
        public bool HandlingBody, HandlingProp;
        public bool InsidePerimeter;
        /// <summary>Tapes put down since the last check (they count only if Seen).</summary>
        public int Tapes;
    }
}
