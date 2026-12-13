using System;

namespace Stringer.Rules
{
    /// <summary>What went wrong (or right) in one sample. The first four are penalty tags.</summary>
    [Flags]
    public enum SampleFlags { None = 0, Shaky = 1, Dark = 2, Obstructed = 4, FactCheck = 8, Combo = 16 }
}
