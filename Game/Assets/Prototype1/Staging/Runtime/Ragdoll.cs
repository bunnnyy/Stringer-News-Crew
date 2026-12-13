using System.Collections.Generic;
using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>
    /// Applies the ragdoll sleep rule to one ragdoll: kinematic while asleep, simulating while held or settling.
    /// Taped limbs stay kinematic. A cap (tuning) limits how many simulate at once.
    /// </summary>
    public class Ragdoll : MonoBehaviour
    {
        [SerializeField] StagingTuning tuning;
        [SerializeField] Rigidbody[] bodies;
        [SerializeField] Grabbable[] limbs;

        static readonly List<Ragdoll> Active = new List<Ragdoll>(8);
        static readonly List<RagdollSleepState> ActiveStates = new List<RagdollSleepState>(8);

        readonly RagdollSleepState sleep = new RagdollSleepState();
        bool simulating = true;

        public RagdollState State => sleep.State;

        void OnEnable()
        {
            Active.Add(this);
            sleep.State = RagdollState.Asleep;
            ApplyKinematic(false);
        }

        void OnDisable() => Active.Remove(this);

        void FixedUpdate()
        {
            if (tuning == null) return;
            bool held = false;
            for (int i = 0; i < limbs.Length; i++) if (limbs[i].IsHeld) { held = true; break; }

            float maxSpeed = 0f;
            bool disturbed = false;
            for (int i = 0; i < bodies.Length; i++)
            {
                var rb = bodies[i];
                if (rb.isKinematic) continue;
                if (!simulating && !limbs[i].IsTaped) disturbed = true; // e.g. a limb peeled while asleep
                float v = rb.linearVelocity.magnitude;
                if (v > maxSpeed) maxSpeed = v;
            }
            if (disturbed && sleep.State == RagdollState.Asleep) sleep.State = RagdollState.Settling;

            RagdollSleepRules.Step(sleep, held, maxSpeed, Time.fixedDeltaTime,
                new RagdollSleepSettings(tuning.ragdollStillSpeed, tuning.ragdollStillFor, tuning.ragdollMaxSettle));
            if (sleep.Simulates != simulating)
            {
                ApplyKinematic(sleep.Simulates);
                if (sleep.Simulates) EnforceCap(tuning.maxActiveRagdolls);
            }
        }

        void ApplyKinematic(bool simulate)
        {
            simulating = simulate;
            for (int i = 0; i < bodies.Length; i++)
            {
                var rb = bodies[i];
                bool kinematic = !simulate || limbs[i].IsTaped;
                if (rb.isKinematic == kinematic) continue;
                if (kinematic && !rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
                rb.isKinematic = kinematic;
                if (!kinematic) rb.WakeUp();
            }
        }

        void ForceSleep()
        {
            sleep.State = RagdollState.Asleep;
            ApplyKinematic(false);
        }

        static void EnforceCap(int cap)
        {
            ActiveStates.Clear();
            for (int i = 0; i < Active.Count; i++) ActiveStates.Add(Active[i].sleep);
            int pick = RagdollSleepRules.PickToSleep(ActiveStates, cap);
            if (pick >= 0) Active[pick].ForceSleep();
        }
    }
}
