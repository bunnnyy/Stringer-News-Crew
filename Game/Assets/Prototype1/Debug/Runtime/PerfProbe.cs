using System;
using System.Globalization;
using System.IO;
using Stringer.Staging;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Stringer.Debugging
{
    /// <summary>
    /// Frame budget probe (spec p1-perf-probe). F3 toggles a corner overlay (frame ms, fps, main-thread ms, active
    /// ragdolls, real lights). In a desktop build it writes one CSV row per second (average and worst frame ms,
    /// main-thread ms, physics ms, active ragdolls) next to Player.log; at most 600 rows a file, last 10 files kept.
    /// Nothing is allocated per frame: the overlay text and the CSV row are made once a second or less.
    /// Player flag "-perfQuitAfter seconds" quits after that long (headless check).
    /// </summary>
    public class PerfProbe : MonoBehaviour
    {
        [SerializeField] Text overlay;

        const int MaxRows = 600, KeepFiles = 10;
        const float OverlayInterval = 0.5f;

        ProfilerRecorder mainThread, physics;
        Ragdoll[] ragdolls;
        Light[] lights;
        StreamWriter log;
        int rows;
        float second, overlayTimer, quitAfter = -1f;
        double frameSum, mainSum, physicsSum;
        float worst;
        int frames;

        public float LastMainThreadMs { get; private set; }
        public float LastPhysicsMs { get; private set; }

        void OnEnable()
        {
            mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
            physics = ProfilerRecorder.StartNew(ProfilerCategory.Physics, "FixedUpdate.PhysicsFixedUpdate", 15);
        }

        void OnDisable()
        {
            mainThread.Dispose();
            physics.Dispose();
            CloseLog();
        }

        void Start()
        {
            ragdolls = FindObjectsByType<Ragdoll>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            lights = FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (overlay != null) overlay.gameObject.SetActive(false);
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-perfQuitAfter" && float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float s))
                    quitAfter = s;
            if (!Application.isEditor) StartNewLog();
        }

        /// <summary>Close the current CSV and start a new one (the take loop calls this for each take).</summary>
        public void StartNewLog()
        {
            CloseLog();
            try
            {
                string dir = Application.persistentDataPath;
                Directory.CreateDirectory(dir);
                var old = Directory.GetFiles(dir, "perf-*.csv");
                Array.Sort(old, StringComparer.Ordinal);
                for (int i = 0; i <= old.Length - KeepFiles; i++) File.Delete(old[i]);
                string path = Path.Combine(dir, "perf-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".csv");
                log = new StreamWriter(path, false);
                log.WriteLine("second,avg_frame_ms,worst_frame_ms,main_thread_ms,physics_ms,active_ragdolls");
                rows = 0;
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("PerfProbe: no perf log: " + e.Message);
                log = null;
            }
        }

        void CloseLog()
        {
            if (log == null) return;
            log.Flush();
            log.Dispose();
            log = null;
        }

        void Update()
        {
            float ms = Time.unscaledDeltaTime * 1000f;
            LastMainThreadMs = mainThread.Valid ? mainThread.LastValue * 1e-6f : 0f;
            LastPhysicsMs = physics.Valid ? physics.LastValue * 1e-6f : 0f;
            frameSum += ms;
            mainSum += LastMainThreadMs;
            physicsSum += LastPhysicsMs;
            if (ms > worst) worst = ms;
            frames++;

            var keyboard = Keyboard.current;
            if (overlay != null && keyboard != null && keyboard.f3Key.wasPressedThisFrame)
                overlay.gameObject.SetActive(!overlay.gameObject.activeSelf);

            overlayTimer += Time.unscaledDeltaTime;
            if (overlay != null && overlay.gameObject.activeSelf && overlayTimer >= OverlayInterval)
            {
                overlayTimer = 0f;
                overlay.text = string.Format(CultureInfo.InvariantCulture,
                    "{0:0.0} ms  {1:0} fps\nmain {2:0.0} ms\nragdolls {3}  lights {4}",
                    ms, 1000f / Mathf.Max(ms, 0.01f), LastMainThreadMs, ActiveRagdolls(), EnabledLights());
            }

            second += Time.unscaledDeltaTime;
            if (second >= 1f) WriteRow();

            if (quitAfter > 0f && Time.realtimeSinceStartup >= quitAfter)
            {
                CloseLog();
                quitAfter = -1f;
                Application.Quit();
            }
        }

        void WriteRow()
        {
            if (log != null && rows < MaxRows && frames > 0)
            {
                log.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0},{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5}",
                    rows + 1, frameSum / frames, worst, mainSum / frames, physicsSum / frames, ActiveRagdolls()));
                rows++;
                if (rows % 10 == 0) log.Flush();
            }
            second = 0f;
            frameSum = mainSum = physicsSum = 0d;
            worst = 0f;
            frames = 0;
        }

        int ActiveRagdolls()
        {
            int n = 0;
            if (ragdolls != null)
                for (int i = 0; i < ragdolls.Length; i++)
                    if (ragdolls[i] != null && ragdolls[i].State != RagdollState.Asleep) n++;
            return n;
        }

        int EnabledLights()
        {
            int n = 0;
            if (lights != null)
                for (int i = 0; i < lights.Length; i++)
                    if (lights[i] != null && lights[i].isActiveAndEnabled) n++;
            return n;
        }

        void OnApplicationQuit() => CloseLog();
    }
}
