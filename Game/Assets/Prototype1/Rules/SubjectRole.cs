using System;

namespace Stringer.Rules
{
    /// <summary>Roles that matter for continuity and combos.</summary>
    [Flags]
    public enum SubjectRole { None = 0, FamilyProp = 1, FamilyAnchor = 2, Wreck = 4, Victim = 8 }
}
