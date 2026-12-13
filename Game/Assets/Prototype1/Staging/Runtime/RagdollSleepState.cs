namespace Stringer.Staging
{
    /// <summary>One ragdoll's sleep bookkeeping (pure C#).</summary>
    public sealed class RagdollSleepState
    {
        public RagdollState State = RagdollState.Asleep;
        /// <summary>Seconds since release.</summary>
        public float SettleTime;
        /// <summary>Seconds every body has been slower than the still speed.</summary>
        public float StillTime;

        public bool Simulates => State != RagdollState.Asleep;
    }
}
