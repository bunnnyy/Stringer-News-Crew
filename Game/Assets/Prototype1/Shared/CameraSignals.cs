using System;

namespace Stringer.Shared
{
    /// <summary>Requests to the camcorder from other systems (the cop, on Kicked off).</summary>
    public static class CameraSignals
    {
        /// <summary>Lower the camcorder now and stop recording (closes the clip).</summary>
        public static event Action LowerRequested;

        public static void RequestLower() => LowerRequested?.Invoke();
    }
}
