using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Stringer.Recording;
using Stringer.Rules;
using Stringer.Staging;
using Unity.PerformanceTesting;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Stringer.Debugging.Tests
{
    /// <summary>
    /// The one speed test (spec p1-perf-probe): the crash scene, 3 ragdolls being dragged and a grading sample every
    /// 0.2 s for 10 s. Fails if the median main-thread time is over 6 ms or physics over 3 ms. Full suite only.
    /// </summary>
    public class PerfSpeedTest
    {
        const float MainBudgetMs = 6f, PhysicsBudgetMs = 3f, Seconds = 10f, Warmup = 1f;

        [UnityTest, Performance, Category("Perf")]
        public IEnumerator CrashSceneWithThreeDraggedRagdollsHoldsTheFrameBudget()
        {
            SceneManager.LoadScene("P1_Crash");
            yield return null;
            yield return null;

            var victim = GameObject.Find("Victim");
            Assert.IsNotNull(victim, "the crash scene has its victim");
            var roots = new[]
            {
                victim,
                Object.Instantiate(victim, victim.transform.position + new Vector3(2f, 0f, -2f), victim.transform.rotation),
                Object.Instantiate(victim, victim.transform.position + new Vector3(3.5f, 0f, 1f), victim.transform.rotation),
            };
            var tuning = ScriptableObject.CreateInstance<StagingTuning>();
            var holders = new Transform[3];
            var centres = new Vector3[3];
            for (int i = 0; i < 3; i++)
            {
                var limb = roots[i].GetComponentsInChildren<Grabbable>()[1]; // the chest
                var holder = new GameObject("Perf Test Holder " + i).transform;
                holder.position = limb.transform.position + new Vector3(0f, -tuning.chestHeight + 0.6f, -1.5f);
                var aim = new GameObject("Aim").transform;
                aim.SetParent(holder, false);
                aim.localPosition = new Vector3(0f, tuning.chestHeight, 0f);
                var grabber = holder.gameObject.AddComponent<Grabber>();
                grabber.Configure(tuning, aim, null);
                grabber.Begin(limb);
                holders[i] = holder;
                centres[i] = holder.position;
            }

            var sampler = new ShotSampler();
            var settings = new GradingSettings();
            var cam = Camera.main;
            var main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
            var physics = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "FixedUpdate.PhysicsFixedUpdate", 1);
            var mainMs = new List<float>(1200);
            var physicsMs = new List<float>(1200);
            var mainGroup = new SampleGroup("MainThread", SampleUnit.Millisecond);
            var physicsGroup = new SampleGroup("Physics", SampleUnit.Millisecond);
            float start = Time.time, nextSample = 0f;
            try
            {
                while (Time.time - start < Seconds)
                {
                    float t = Time.time - start;
                    for (int i = 0; i < 3; i++) // drag each body round a 2 m circle
                        holders[i].position = centres[i] + new Vector3(Mathf.Cos(t + i), 0f, Mathf.Sin(t + i)) * 2f;
                    if (t >= nextSample)
                    {
                        nextSample += 0.2f;
                        SampleGrader.Score(sampler.Sample(cam, 5f, 0.8f, 40f), settings);
                    }
                    yield return null;
                    if (t < Warmup) continue;
                    float m = main.LastValue * 1e-6f, p = physics.LastValue * 1e-6f;
                    mainMs.Add(m);
                    Measure.Custom(mainGroup, m);
                    if (p > 0f) // headless frames run far faster than physics: only frames with a physics step count
                    {
                        physicsMs.Add(p);
                        Measure.Custom(physicsGroup, p);
                    }
                }
                Assert.IsTrue(main.Valid && physics.Valid, "profiler markers found");
                Assert.Greater(physicsMs.Count, 100, "physics steps measured");
                float mainMedian = Median(mainMs), physicsMedian = Median(physicsMs);
                Debug.Log($"PerfSpeedTest: median main thread {mainMedian:0.00} ms, physics {physicsMedian:0.00} ms over {mainMs.Count} frames ({physicsMs.Count} with physics)");
                Assert.LessOrEqual(mainMedian, MainBudgetMs, "median main-thread ms");
                Assert.LessOrEqual(physicsMedian, PhysicsBudgetMs, "median physics ms");
            }
            finally
            {
                main.Dispose();
                physics.Dispose();
                Object.Destroy(tuning);
            }
        }

        static float Median(List<float> values)
        {
            values.Sort();
            return values.Count == 0 ? 0f : values[values.Count / 2];
        }
    }
}
