namespace Stringer.Staging
{
    /// <summary>Staging rules (spec p1-grab-tape). Pure C#, no engine calls.</summary>
    public static class StagingRules
    {
        /// <summary>
        /// Walking speed multiplier while holding something: clamp(1 - mass / referenceMass, min, max).
        /// For a ragdoll limb the mass is the whole ragdoll.
        /// </summary>
        public static float SpeedMultiplier(float massKg, float referenceMassKg, float min, float max)
        {
            float m = referenceMassKg > 0f ? 1f - massKg / referenceMassKg : max;
            return m < min ? min : m > max ? max : m;
        }
    }
}
