using System;

namespace Stringer.Shared
{
    /// <summary>Extra facts grading combines: family props near a family anchor, the wreck itself.</summary>
    [Flags]
    public enum ShotFlags { None = 0, FamilyProp = 1, FamilyAnchor = 2, Wreck = 4, Victim = 8 }
}
