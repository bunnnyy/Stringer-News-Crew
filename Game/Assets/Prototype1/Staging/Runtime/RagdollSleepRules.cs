using System.Collections.Generic;

namespace Stringer.Staging
{
    /// <summary>
    /// Ragdoll sleep (spec p1-victim-props). A held ragdoll simulates and never sleeps. On release it settles;
    /// when every body has moved slower than StillSpeed for StillFor seconds, or MaxSettle seconds have passed,
    /// it goes to sleep (kinematic). At most a capped number simulate at once. Pure C#.
    /// </summary>
    public static class RagdollSleepRules
    {
        /// <summary>Advance one ragdoll by dt. maxBodySpeed = fastest body's speed, m/s.</summary>
        public static void Step(RagdollSleepState s, bool held, float maxBodySpeed, float dt, RagdollSleepSettings settings)
        {
            if (held)
            {
                s.State = RagdollState.Held;
                s.SettleTime = 0f;
                s.StillTime = 0f;
                return;
            }
            if (s.State == RagdollState.Held)
            {
                s.State = RagdollState.Settling;
                s.SettleTime = 0f;
                s.StillTime = 0f;
            }
            if (s.State != RagdollState.Settling) return;

            s.SettleTime += dt;
            s.StillTime = maxBodySpeed < settings.StillSpeed ? s.StillTime + dt : 0f;
            if (s.StillTime >= settings.StillFor || s.SettleTime >= settings.MaxSettle)
                s.State = RagdollState.Asleep;
        }

        /// <summary>
        /// When more than cap ragdolls simulate, the index of the one to put to sleep now: the one settling
        /// longest. Held ragdolls are never picked. -1 when none needs to (or can) sleep.
        /// </summary>
        public static int PickToSleep(IReadOnlyList<RagdollSleepState> all, int cap)
        {
            int simulating = 0, pick = -1;
            float longest = -1f;
            for (int i = 0; i < all.Count; i++)
            {
                var s = all[i];
                if (!s.Simulates) continue;
                simulating++;
                if (s.State == RagdollState.Settling && s.SettleTime > longest)
                {
                    longest = s.SettleTime;
                    pick = i;
                }
            }
            return simulating > cap ? pick : -1;
        }
    }
}
