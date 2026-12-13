namespace Stringer.Staging
{
    /// <summary>Numbers for the ragdoll sleep rule (copied from StagingTuning).</summary>
    public readonly struct RagdollSleepSettings
    {
        public readonly float StillSpeed, StillFor, MaxSettle;

        public RagdollSleepSettings(float stillSpeed, float stillFor, float maxSettle)
        {
            StillSpeed = stillSpeed;
            StillFor = stillFor;
            MaxSettle = maxSettle;
        }
    }
}
