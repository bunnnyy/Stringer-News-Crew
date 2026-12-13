using System.Collections.Generic;
using Stringer.Rules;

namespace Stringer.Recording
{
    /// <summary>One start-stop of recording: its samples and where on the tape it starts.</summary>
    public sealed class Clip
    {
        public readonly int Number;
        /// <summary>Tape position (seconds) where the clip starts.</summary>
        public readonly float TapeStart;
        public readonly List<SampleResult> Samples;
        public float Seconds;
        public bool ComboShown;

        public Clip(int number, float tapeStart, int capacity)
        {
            Number = number;
            TapeStart = tapeStart;
            Samples = new List<SampleResult>(capacity);
        }
    }
}
