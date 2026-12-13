using System;

namespace Stringer.Rules
{
    /// <summary>Category tags a clip earns (bit = 1 << GradeCategory).</summary>
    [Flags]
    public enum CategoryTags { None = 0, Tragedy = 1, Spectacle = 2, Crime = 4, HumanInterest = 8, Absurd = 16 }
}
