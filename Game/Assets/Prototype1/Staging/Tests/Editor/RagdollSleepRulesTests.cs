using NUnit.Framework;

namespace Stringer.Staging.Tests
{
    public class RagdollSleepRulesTests
    {
        static readonly RagdollSleepSettings Settings = new RagdollSleepSettings(0.05f, 0.5f, 3f);
        const float Dt = 0.02f;

        static RagdollSleepState Released()
        {
            var s = new RagdollSleepState();
            RagdollSleepRules.Step(s, true, 1f, Dt, Settings);
            RagdollSleepRules.Step(s, false, 1f, Dt, Settings);
            return s;
        }

        [Test]
        public void SettledRagdollGoesKinematic()
        {
            var s = Released();
            for (float t = 0f; t < 0.45f; t += Dt) RagdollSleepRules.Step(s, false, 0.01f, Dt, Settings);
            Assert.IsTrue(s.Simulates, "still settling before 0.5 s of stillness");
            for (int i = 0; i < 5; i++) RagdollSleepRules.Step(s, false, 0.01f, Dt, Settings);
            Assert.IsFalse(s.Simulates, "asleep (kinematic) after 0.5 s under 0.05 m/s");

            var moving = Released();
            for (float t = 0f; t < 3.1f; t += Dt) RagdollSleepRules.Step(moving, false, 1f, Dt, Settings);
            Assert.IsFalse(moving.Simulates, "asleep after 3 s even while still moving");
        }

        [Test]
        public void HeldRagdollIsNeverKinematic()
        {
            var s = new RagdollSleepState();
            for (float t = 0f; t < 10f; t += Dt) RagdollSleepRules.Step(s, true, 0f, Dt, Settings);
            Assert.IsTrue(s.Simulates);
            Assert.AreEqual(RagdollState.Held, s.State);
        }

        [Test]
        public void AtMostThreeSimulateAndTheLongestSettlingSleepsFirst()
        {
            var held = new RagdollSleepState();
            RagdollSleepRules.Step(held, true, 1f, Dt, Settings);
            var a = Released(); var b = Released(); var c = Released();
            RagdollSleepRules.Step(a, false, 1f, 1.0f, Settings);
            RagdollSleepRules.Step(b, false, 1f, 2.0f, Settings);
            RagdollSleepRules.Step(c, false, 1f, 0.5f, Settings);

            var all = new[] { held, a, b, c };
            Assert.AreEqual(2, RagdollSleepRules.PickToSleep(all, 3), "four simulate: the longest settling (b) sleeps");
            Assert.AreEqual(-1, RagdollSleepRules.PickToSleep(new[] { held, a, c }, 3), "three is within the cap");

            var held2 = new RagdollSleepState(); RagdollSleepRules.Step(held2, true, 1f, Dt, Settings);
            var held3 = new RagdollSleepState(); RagdollSleepRules.Step(held3, true, 1f, Dt, Settings);
            var held4 = new RagdollSleepState(); RagdollSleepRules.Step(held4, true, 1f, Dt, Settings);
            Assert.AreEqual(-1, RagdollSleepRules.PickToSleep(new[] { held, held2, held3, held4 }, 3), "held ones are never forced");
        }
    }
}
