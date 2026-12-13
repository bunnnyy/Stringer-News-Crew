namespace Stringer.Rules
{
    /// <summary>
    /// Everything one sample (a fifth of a second of footage) needs. Reused every sample: fill Subjects[0..Count).
    /// </summary>
    public sealed class SampleInput
    {
        public readonly SubjectInput[] Subjects;
        public int Count;
        /// <summary>Camera turn speed, degrees per second.</summary>
        public float TurnSpeed;
        public IncidentPhase Phase;
        /// <summary>Camera tier picture quality (camcorder 0.8).</summary>
        public float CameraQuality = 0.8f;

        public SampleInput(int capacity = 32) => Subjects = new SubjectInput[capacity];

        public void Add(SubjectInput s)
        {
            if (Count < Subjects.Length) Subjects[Count++] = s;
        }
    }
}
