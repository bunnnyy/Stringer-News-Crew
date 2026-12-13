using System.Collections;
using NUnit.Framework;
using Stringer.Recording;
using Stringer.Rules;
using Stringer.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Stringer.TakeLoop.Tests
{
    public class TakeLoopTests
    {
        [UnityTest]
        public IEnumerator EndingATakeWithOneClipShowsThatClipAndItsLetter()
        {
            SceneManager.LoadScene("P1_Crash");
            yield return null;
            yield return null;

            var camcorder = Object.FindFirstObjectByType<Camcorder>();
            var director = Object.FindFirstObjectByType<TakeDirector>();
            camcorder.PreviewForShot(Camera.main, 12f, 30f); // records one clip of 10 samples of the current view
            Assert.AreEqual(1, camcorder.Clips.Count, "one recorded clip");
            var expected = ClipGrader.Grade(camcorder.Clips[0].Samples, camcorder.Settings).Letter;

            director.EndTake(TakeEnd.Wrapped);
            yield return null;
            Time.timeScale = 1f;

            Assert.AreEqual(TakeState.Results, director.State);
            Assert.AreEqual(1, director.Summary.Clips.Count);
            var screen = Object.FindFirstObjectByType<ResultsScreen>();
            bool tile = false, letter = false;
            foreach (var t in screen.GetComponentsInChildren<Text>())
            {
                if (t.text.StartsWith("CLIP 1 ")) tile = true;
                if (t.fontSize == 300 && t.text == expected.ToString()) letter = true;
            }
            Assert.IsTrue(tile, "a tile for clip 1");
            Assert.IsTrue(letter, $"the big letter {expected}");
        }
    }
}
