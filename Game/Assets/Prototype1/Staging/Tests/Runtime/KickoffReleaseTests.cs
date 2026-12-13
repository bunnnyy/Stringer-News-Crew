using System.Collections;
using NUnit.Framework;
using Stringer.Shared;
using UnityEngine;
using UnityEngine.TestTools;

namespace Stringer.Staging.Tests
{
    public class KickoffReleaseTests
    {
        [UnityTest]
        public IEnumerator KickedOffRequestDropsTheHeldCrateWhereItWas()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.localScale = new Vector3(5f, 1f, 5f);
            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.transform.position = new Vector3(0f, 0.5f, 1.5f);
            crate.transform.localScale = Vector3.one * 0.6f;
            crate.AddComponent<Rigidbody>().mass = 10f;
            var grabbable = crate.AddComponent<Grabbable>();
            var tuning = ScriptableObject.CreateInstance<StagingTuning>();
            var holder = new GameObject("Test Holder");
            var aim = new GameObject("Aim").transform;
            aim.SetParent(holder.transform, false);
            aim.localPosition = new Vector3(0f, tuning.chestHeight, 0f);
            var grabber = holder.AddComponent<Grabber>();
            grabber.Configure(tuning, aim, null);
            try
            {
                grabber.Begin(grabbable);
                yield return new WaitForSeconds(0.5f);
                Vector3 held = crate.transform.position;

                StagingEvents.RequestRelease();                    // what the cop raises on Kicked off
                holder.transform.position += new Vector3(0f, 0f, -12f); // the player is moved outside the tape
                yield return new WaitForSeconds(1f);

                Assert.IsNull(grabber.Held, "let go");
                Vector3 moved = crate.transform.position - held;
                moved.y = 0f; // it falls to the ground where it was
                Assert.Less(moved.magnitude, 0.5f, "crate stayed where it was held");
            }
            finally
            {
                Object.Destroy(holder);
                Object.Destroy(crate);
                Object.Destroy(ground);
                Object.Destroy(tuning);
            }
        }
    }
}
