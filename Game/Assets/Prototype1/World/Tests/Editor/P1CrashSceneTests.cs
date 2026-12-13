using NUnit.Framework;
using Stringer.Shared;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Stringer.World.Tests
{
    public class P1CrashSceneTests
    {
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";

        [Test]
        public void AtMostFourRealLightsAndEveryWorkingStreetlightHasALightZone()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.LessOrEqual(lights.Length, 4, "real Light components in the scene");

            var streetlights = Object.FindObjectsByType<Streetlight>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(6, streetlights.Length, "streetlights");
            int dead = 0;
            foreach (var s in streetlights)
            {
                var zone = s.GetComponentInChildren<LightZone>(true);
                if (s.dead) { dead++; Assert.IsNull(zone, $"{s.name} is dead but has a LightZone"); }
                else Assert.IsNotNull(zone, $"{s.name} has no LightZone");
            }
            Assert.AreEqual(1, dead, "dead streetlights");
        }
    }
}
