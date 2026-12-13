using System;

namespace Stringer.Rules.Heat
{
    /// <summary>Thresholds crossed upward during one step.</summary>
    [Flags]
    public enum HeatEvents { None = 0, Warning = 1, KickedOff = 2, Confiscated = 4 }
}
