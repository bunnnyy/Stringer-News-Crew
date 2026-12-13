using NUnit.Framework;
using Stringer.Rules.Heat;

namespace Stringer.Rules.Tests
{
    public class HeatRulesTests
    {
        const float Dt = 0.2f; // the cop checks 5 times a second

        static HeatEvents Run(HeatMeter m, HeatInput input, float seconds)
        {
            var all = HeatEvents.None;
            for (int i = 0; i < (int)(seconds / Dt + 0.5f); i++) all |= m.Step(input, Dt);
            return all;
        }

        [Test]
        public void NoHeatBeforeTheCopArrives()
        {
            var m = new HeatMeter(new HeatSettings());
            Run(m, new HeatInput { Seen = true, HandlingBody = true, InsidePerimeter = true, Tapes = 1 }, 5f);
            Assert.AreEqual(0f, m.Heat);
        }

        [Test]
        public void GainsAndDecayOverAScripted20Seconds()
        {
            var m = new HeatMeter(new HeatSettings());
            m.CopArrives();
            Run(m, new HeatInput { Seen = true, HandlingProp = true }, 1f);       // +12
            Assert.AreEqual(12f, m.Heat, 1e-3f);
            m.Step(new HeatInput { Seen = true, Tapes = 1 }, Dt);                  // +15 once
            Assert.AreEqual(27f, m.Heat, 1e-3f);
            Run(m, new HeatInput { Seen = false, HandlingBody = true }, 2.8f);     // unseen: no gain, decay not yet
            Assert.AreEqual(27f, m.Heat, 1e-3f);
            Run(m, new HeatInput(), 5f);                                           // decay -4/s
            Assert.AreEqual(7f, m.Heat, 0.85f);
            Run(m, new HeatInput { Seen = true, InsidePerimeter = true }, 1f);     // +8 inside the ring
            Assert.AreEqual(15f, m.Heat, 0.85f);
            Run(m, new HeatInput { Seen = true, HandlingBody = true }, 1f);        // +30 handling a body
            Assert.AreEqual(45f, m.Heat, 0.85f);
            Run(m, new HeatInput(), 8.8f);                                         // 3 s grace, then -4/s
            Assert.AreEqual(45f - 4f * 5.8f, m.Heat, 0.85f);
        }

        [Test]
        public void TheThreeThresholds()
        {
            var m = new HeatMeter(new HeatSettings());
            m.CopArrives();
            var body = new HeatInput { Seen = true, HandlingBody = true };
            Assert.AreEqual(HeatEvents.None, Run(m, body, 0.8f));                  // 24
            Assert.AreEqual(HeatEvents.Warning, m.Step(body, Dt));                 // 30
            Assert.AreEqual(HeatEvents.KickedOff, Run(m, body, 0.8f));             // 54
            Assert.IsTrue(m.WasKickedOff);
            Assert.AreEqual(HeatEvents.Confiscated, Run(m, body, 1f));             // 84
            Assert.IsTrue(m.IsConfiscated);
            Assert.AreEqual(HeatEvents.None, m.Step(body, Dt), "nothing after confiscation");

            var again = new HeatMeter(new HeatSettings());
            again.CopArrives();
            Run(again, body, 1.8f);                                                // kicked off at 54
            Run(again, new HeatInput { Seen = true, InsidePerimeter = true }, 1f); // re-entering: +20/s, not +8
            Assert.AreEqual(74f, again.Heat, 1e-3f);
        }
    }
}
