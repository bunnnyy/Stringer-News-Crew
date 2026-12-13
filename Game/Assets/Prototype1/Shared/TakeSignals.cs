using System;

namespace Stringer.Shared
{
    /// <summary>Take-level news: the cop took the tape (p1-cop-heat); the take loop ends the take (p1-take-loop).</summary>
    public static class TakeSignals
    {
        public static event Action TapeConfiscated;

        public static void RaiseTapeConfiscated() => TapeConfiscated?.Invoke();
    }
}
