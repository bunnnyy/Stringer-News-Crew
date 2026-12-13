using Stringer.Cops;
using Stringer.Player;
using Stringer.Recording;
using Stringer.Render;
using Stringer.Rules;
using Stringer.Shared;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Stringer.TakeLoop
{
    /// <summary>
    /// One take (spec p1-take-loop): Arrival -> Golden (first move) -> CopsOnScene -> Results. The take ends on a
    /// 1 s Tab hold (wrapped), the tape being confiscated, or 5:00 (scene cleared). Then every clip is graded and the
    /// results screen shows. R reloads the scene for a fresh take; Esc pauses.
    /// </summary>
    [DefaultExecutionOrder(200)] // after the player, so its cursor state wins
    public class TakeDirector : MonoBehaviour
    {
        [SerializeField] TakeTuning tuning;

        Camcorder camcorder;
        CopDirector cop;
        PlayerController player;
        PixelRenderController pixel;
        InputAction endAction, restartAction, pauseAction;
        float takeTime, wrapHeld, peakHeat;
        Vector3 startPos;
        bool confiscated;

        public TakeState State { get; private set; } = TakeState.Arrival;
        public TakeSummary Summary { get; private set; }
        public bool Paused { get; private set; }
        public float TakeTime => takeTime;
        public float WrapProgress => tuning != null ? Mathf.Clamp01(wrapHeld / tuning.wrapHoldSeconds) : 0f;
        public bool IntroVisible => takeTime < tuning.introSeconds && State != TakeState.Results;
        public TakeTuning Tuning => tuning;

        void Awake()
        {
            StagingEvents.Reset();
            IncidentState.Reset();
            TakeSignals.TapeConfiscated += OnConfiscated;
            var actions = InputSystem.actions;
            if (actions == null) return;
            endAction = actions.FindAction("Player/EndTake");
            restartAction = actions.FindAction("Player/Restart");
            pauseAction = actions.FindAction("Player/Pause");
        }

        void OnDestroy()
        {
            TakeSignals.TapeConfiscated -= OnConfiscated;
            Time.timeScale = 1f;
        }

        void Start()
        {
            camcorder = FindFirstObjectByType<Camcorder>();
            cop = FindFirstObjectByType<CopDirector>();
            player = FindFirstObjectByType<PlayerController>();
            pixel = FindFirstObjectByType<PixelRenderController>();
            if (player != null) startPos = player.transform.position;
            Time.timeScale = 1f;
        }

        void OnConfiscated() => confiscated = true;

        /// <summary>Editor screenshots only: find the scene parts and set the take clock, as Start would in play.</summary>
        public void PreviewForShot(float takeSeconds)
        {
            Start();
            takeTime = takeSeconds;
            State = TakeState.Golden;
        }

        void Update()
        {
            if (State == TakeState.Results)
            {
                if (restartAction != null && restartAction.WasPressedThisFrame()) Restart();
                if (pauseAction != null && pauseAction.WasPressedThisFrame()) SetPaused(!Paused);
                return;
            }
            if (pauseAction != null && pauseAction.WasPressedThisFrame()) SetPaused(!Paused);
            if (Paused) return;

            takeTime += Time.deltaTime;
            if (cop != null && cop.Heat > peakHeat) peakHeat = cop.Heat;

            if (State == TakeState.Arrival && player != null && (player.transform.position - startPos).sqrMagnitude > 0.25f)
                State = TakeState.Golden;
            if (State != TakeState.Arrival && IncidentState.CopsOnScene) State = TakeState.CopsOnScene;

            wrapHeld = endAction != null && endAction.IsPressed() ? wrapHeld + Time.unscaledDeltaTime : 0f;
            if (confiscated) EndTake(TakeEnd.TapeConfiscated);
            else if (wrapHeld >= tuning.wrapHoldSeconds) EndTake(TakeEnd.Wrapped);
            else if (takeTime >= tuning.takeSeconds) EndTake(TakeEnd.SceneCleared);
        }

        /// <summary>End the take now and grade every clip (also used by tests).</summary>
        public void EndTake(TakeEnd how)
        {
            if (State == TakeState.Results) return;
            CameraSignals.RequestLower(); // stops recording, closes the clip
            StagingEvents.RequestRelease();
            State = TakeState.Results;
            Summary = Summarise(how);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        TakeSummary Summarise(TakeEnd how)
        {
            var s = new TakeSummary { End = how, EndedAt = how == TakeEnd.SceneCleared ? tuning.takeSeconds : takeTime, PeakHeat = peakHeat };
            var settings = camcorder != null ? camcorder.Settings : new GradingSettings();
            var heat = cop != null && cop.Settings != null ? cop.Settings : new Stringer.Rules.Heat.HeatSettings();
            s.Warning = heat.Warning;
            s.KickedOff = heat.KickedOff;
            s.Confiscated = heat.Confiscated;
            if (camcorder != null)
            {
                float best = -1f;
                for (int i = 0; i < camcorder.Clips.Count; i++)
                {
                    var clip = camcorder.Clips[i];
                    var graded = ClipGrader.Grade(clip.Samples, settings);
                    float score = graded.Score; // the best clip by its own score, also when the tape was taken
                    if (how == TakeEnd.TapeConfiscated)
                    {
                        var taken = ClipGrader.Confiscated(clip.Samples.Count);
                        taken.Size = graded.Size; taken.Centre = graded.Centre; taken.Steadiness = graded.Steadiness;
                        taken.Light = graded.Light; taken.Freshness = graded.Freshness; taken.ComboCount = graded.ComboCount;
                        taken.Categories = graded.Categories; taken.Penalties = graded.Penalties;
                        graded = taken;
                    }
                    s.Clips.Add(graded);
                    s.ClipSeconds.Add(clip.Seconds);
                    s.ClipTapeStart.Add(clip.TapeStart);
                    if (score > best) { best = score; s.Best = i; }
                }
                s.Still = camcorder.BestStill;
                s.StillClip = camcorder.BestStillClip;
                s.StillTape = camcorder.BestStillTape;
            }
            s.CopsOnSceneAtBest = IncidentState.CopsOnScene;
            s.Line = s.Clips.Count == 0 ? tuning.lineNoFootage : LineFor(s.Clips[s.Best].Letter);
            return s;
        }

        string LineFor(Grade g)
        {
            switch (g)
            {
                case Grade.S: return tuning.lineS;
                case Grade.A: return tuning.lineA;
                case Grade.B: return tuning.lineB;
                case Grade.C: return tuning.lineC;
                case Grade.D: return tuning.lineD;
                default: return tuning.lineF;
            }
        }

        public void SetPaused(bool paused)
        {
            Paused = paused;
            if (State != TakeState.Results) Time.timeScale = paused ? 0f : 1f;
            bool free = paused || State == TakeState.Results;
            Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = free;
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void CyclePixelScale()
        {
            if (pixel == null) return;
            var t = pixel.Tuning;
            pixel.ApplyNow(PixelMath.NextScale(pixel.PixelScale, t.minPixelScale, t.maxPixelScale), Screen.width, Screen.height);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
