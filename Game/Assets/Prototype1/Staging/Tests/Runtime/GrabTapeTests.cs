using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Stringer.Shared;
using UnityEngine;
using UnityEngine.TestTools;

namespace Stringer.Staging.Tests
{
    public class GrabTapeTests
    {
        GameObject ground, crate, holder;
        StagingTuning tuning;
        readonly List<StagingActionKind> raised = new List<StagingActionKind>();

        void OnRaised(StagingAction a) => raised.Add(a.Kind);

        [SetUp]
        public void SetUp()
        {
            raised.Clear();
            StagingEvents.Raised += OnRaised;

            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.localScale = new Vector3(5f, 1f, 5f);

            crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Test Crate";
            crate.transform.position = new Vector3(0f, 0.5f, 1.5f);
            crate.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            crate.AddComponent<Rigidbody>().mass = 10f;
            crate.AddComponent<Grabbable>();

            tuning = ScriptableObject.CreateInstance<StagingTuning>();
            holder = new GameObject("Test Holder");
            var aim = new GameObject("Aim").transform;
            aim.SetParent(holder.transform, false);
            aim.localPosition = new Vector3(0f, tuning.chestHeight, 0f);
            holder.AddComponent<Grabber>().Configure(tuning, aim, null);
        }

        [TearDown]
        public void TearDown()
        {
            StagingEvents.Raised -= OnRaised;
            Object.Destroy(holder);
            Object.Destroy(crate);
            Object.Destroy(ground);
            Object.Destroy(tuning);
        }

        [UnityTest]
        public IEnumerator GrabThenTapeRaisesHandlePropThenTapeAndTheTapedCrateStaysPut()
        {
            var grabber = holder.GetComponent<Grabber>();
            grabber.Begin(crate.GetComponent<Grabbable>());
            yield return new WaitForSeconds(0.5f); // lifted towards the hold point
            Assert.IsTrue(grabber.TapeHeld(), "tape the held crate");

            Vector3 taped = crate.transform.position;
            yield return new WaitForSeconds(2f);

            CollectionAssert.AreEqual(new[] { StagingActionKind.HandleProp, StagingActionKind.Tape }, raised);
            Assert.Less(Vector3.Distance(taped, crate.transform.position), 0.01f, "taped crate moved");
            Assert.Greater(taped.y, 0.5f, "crate was lifted off the ground before taping");
        }
    }
}
