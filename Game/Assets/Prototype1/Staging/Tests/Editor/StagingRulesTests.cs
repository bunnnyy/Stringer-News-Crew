using NUnit.Framework;

namespace Stringer.Staging.Tests
{
    public class StagingRulesTests
    {
        [TestCase(0.3f, 0.9975f)]
        [TestCase(75f, 0.375f)]
        [TestCase(200f, 0.35f)]
        public void SpeedMultiplierWhileHolding(float massKg, float expected)
        {
            Assert.AreEqual(expected, StagingRules.SpeedMultiplier(massKg, 120f, 0.35f, 1f), 1e-4f);
        }
    }
}
