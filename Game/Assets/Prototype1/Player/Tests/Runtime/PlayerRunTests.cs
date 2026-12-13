using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Stringer.Player.Tests
{
    public class PlayerRunTests
    {
        // Spec p1-walk Done-when (range per scope answer 1).
        const float MinMetres = 9.5f, MaxMetres = 11.5f;

        GameObject ground, player;
        PlayerTuning tuning;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.localScale = new Vector3(10f, 1f, 10f); // 100 m x 100 m

            tuning = ScriptableObject.CreateInstance<PlayerTuning>(); // spec numbers are the defaults
            player = new GameObject("Test Runner Character");
            player.transform.position = new Vector3(0f, 0.05f, -40f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            player.AddComponent<PlayerController>().Configure(tuning, null);

            for (int i = 0; i < 20; i++) yield return null; // settle onto the ground
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(player);
            Object.Destroy(ground);
            Object.Destroy(tuning);
            yield return null;
        }

        [UnityTest]
        public IEnumerator RunningForwardForTwoSecondsFromRestCoversTheSpecDistance()
        {
            var controller = player.GetComponent<PlayerController>();
            Vector3 start = player.transform.position;
            float startTime = Time.time;
            controller.SetInputOverride(Vector2.up, true);
            while (Time.time - startTime < 2f) yield return null;
            controller.ClearInputOverride();

            Vector3 moved = player.transform.position - start;
            moved.y = 0f;
            float metres = moved.magnitude;
            Assert.That(metres, Is.InRange(MinMetres, MaxMetres), $"ran {metres:0.00} m in 2 s");
        }
    }
}
