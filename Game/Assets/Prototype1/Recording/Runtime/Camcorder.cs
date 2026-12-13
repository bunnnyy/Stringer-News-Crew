using System.Collections.Generic;
using Stringer.Player;
using Stringer.Render;
using Stringer.Rules;
using Stringer.Shared;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stringer.Recording
{
    /// <summary>
    /// The camcorder on the player (spec p1-viewfinder). Hold right mouse to raise it into a first-person view,
    /// left mouse records (one clip per start-stop), scroll zooms. While raised it samples the shot every 0.2 s
    /// for the live meter; while recording the samples go into the clip and the take's best still is captured.
    /// </summary>
    [DefaultExecutionOrder(100)] // after the orbit camera has turned
    public class Camcorder : MonoBehaviour
    {
        [SerializeField] CamcorderTuning tuning;
        [SerializeField] GradingTuning grading;
        [Tooltip("The game camera (the PixelCamera). Empty = the main camera.")]
        [SerializeField] Camera gameCamera;
        [Tooltip("Shown in third person only (the centre dot).")]
        [SerializeField] GameObject thirdPersonHud;

        PlayerController player;
        OrbitCamera orbit;
        InputAction raiseAction, recordAction, zoomAction;
        ShotSampler sampler;
        GradingSettings settings;
        LiveMeter meter;
        readonly List<Clip> clips = new List<Clip>();
        Clip current;
        float tapeUsed, takeTime, sampleTimer, zoomFov, swayPhase;
        float normalFov;
        int normalMask, playerLayerBit;
        Vector3 lastForward;
        float bestScore = -1f;
        RenderTexture[] stills;
        int bestStill;

        // ---- read by the viewfinder HUD ----
        public bool Raised { get; private set; }
        public bool Recording => current != null;
        public float TapeLeft => Mathf.Max(0f, tuning.tapeSeconds - tapeUsed);
        public float TapeUsed => tapeUsed;
        public float TakeTime => takeTime;
        public LiveMeter Meter => meter;
        public CamcorderTuning Tuning => tuning;
        public GradingSettings Settings => settings;
        public CategoryTags LiveCategories { get; private set; }
        public SampleFlags LivePenalties { get; private set; }
        /// <summary>Light 0-1 where the centre of the view lands (drives the noise).</summary>
        public float ViewLight { get; private set; } = 1f;
        /// <summary>Counts up each time a combo first hits in a clip (the HUD shows a pop-up).</summary>
        public int ComboPops { get; private set; }
        public IReadOnlyList<Clip> Clips => clips;

        // ---- read by the results screen ----
        public RenderTexture BestStill => bestScore >= 0f ? stills[bestStill] : null;
        public int BestStillClip { get; private set; }
        public float BestStillTape { get; private set; }

        void Awake()
        {
            player = GetComponent<PlayerController>();
            var actions = InputSystem.actions;
            if (actions != null)
            {
                raiseAction = actions.FindAction("Player/RaiseCamera");
                recordAction = actions.FindAction("Player/Record");
                zoomAction = actions.FindAction("Player/Zoom");
            }
            settings = grading != null ? grading.ToSettings() : new GradingSettings();
            meter = new LiveMeter(settings);
            playerLayerBit = 1 << LayerMask.NameToLayer("Player");
        }

        void Start()
        {
            if (gameCamera == null) gameCamera = Camera.main;
            orbit = gameCamera != null ? gameCamera.GetComponent<OrbitCamera>() : null;
            sampler = new ShotSampler();
            var (w, h) = PixelMath.InternalSize(Screen.width, Screen.height, 4);
            stills = new RenderTexture[2];
            for (int i = 0; i < stills.Length; i++)
            {
                stills[i] = new RenderTexture(Mathf.Max(w, 16), Mathf.Max(h, 16), 0, RenderTextureFormat.ARGB32)
                    { filterMode = FilterMode.Point, name = "Best Still " + i };
                stills[i].Create();
            }
        }

        bool holdDown; // after a forced lower, right mouse must be let go before the camcorder can go up again

        void OnEnable() => CameraSignals.LowerRequested += ForceLower;
        void OnDisable() => CameraSignals.LowerRequested -= ForceLower;

        void ForceLower()
        {
            if (!Raised) return;
            SetRaised(false); // also stops recording, closing the clip
            holdDown = true;
        }

        void OnDestroy()
        {
            if (stills == null) return;
            foreach (var rt in stills) if (rt != null) { rt.Release(); Destroy(rt); }
        }

        /// <summary>New take: full tape, no clips, no best still.</summary>
        public void ResetForTake()
        {
            StopRecording();
            clips.Clear();
            tapeUsed = 0f;
            takeTime = 0f;
            bestScore = -1f;
            meter.Clear();
            ComboPops = 0;
        }

        /// <summary>
        /// Editor screenshots only: set the camcorder up as if raised and recording, sample the current view a few
        /// times, and fake the tape and take clocks.
        /// </summary>
        public void PreviewForShot(Camera cam, float tapeSeconds, float takeSeconds)
        {
            gameCamera = cam;
            if (settings == null) Awake();
            sampler = new ShotSampler();
            normalFov = cam.fieldOfView;   // so a later lower restores real values
            normalMask = cam.cullingMask;
            Raised = true;
            current = new Clip(clips.Count + 1, 0f, 64);
            clips.Add(current);
            lastForward = cam.transform.forward;
            for (int i = 0; i < 10; i++) TakeSample(tuning.sampleInterval);
            tapeUsed = tapeSeconds;
            takeTime = takeSeconds;
        }

        void Update()
        {
            if (tuning == null || gameCamera == null) return;
            takeTime += Time.deltaTime;

            bool wantRaised = raiseAction != null && raiseAction.IsPressed();
            if (!wantRaised) holdDown = false;
            if (holdDown) wantRaised = false;
            if (wantRaised != Raised) SetRaised(wantRaised);
            if (!Raised) return;

            if (recordAction != null && recordAction.WasPressedThisFrame())
            {
                if (Recording) StopRecording();
                else if (TapeLeft > 0f) StartRecording();
            }
            if (zoomAction != null)
            {
                float scroll = zoomAction.ReadValue<float>();
                if (scroll != 0f)
                    zoomFov = Mathf.Clamp(zoomFov - Mathf.Sign(scroll) * tuning.zoomStep, tuning.zoomMin, tuning.zoomMax);
            }

            if (Recording)
            {
                tapeUsed += Time.deltaTime;
                current.Seconds += Time.deltaTime;
                if (TapeLeft <= 0f) StopRecording();
            }

            sampleTimer += Time.deltaTime;
            if (sampleTimer >= tuning.sampleInterval)
            {
                sampleTimer -= tuning.sampleInterval;
                TakeSample(tuning.sampleInterval);
            }
        }

        void LateUpdate()
        {
            if (!Raised || orbit == null) return;
            // First person at eye height; walking sways the view a little.
            float speed = player != null ? player.HorizontalVelocity.magnitude : 0f;
            swayPhase += speed * Time.deltaTime * tuning.swaysPerMetre * Mathf.PI * 2f;
            float amount = player != null && player.Tuning != null ? Mathf.Clamp01(speed / player.Tuning.walkSpeed) : 0f;
            float s = Mathf.Sin(swayPhase), c = Mathf.Cos(swayPhase * 0.5f);
            Vector3 eye = transform.position + Vector3.up * (tuning.eyeHeight + Mathf.Abs(s) * tuning.swayHeight * amount);
            var rotation = Quaternion.Euler(orbit.Pitch + s * tuning.swayAngle * 0.5f * amount, orbit.Yaw, c * tuning.swayAngle * amount);
            gameCamera.transform.SetPositionAndRotation(eye, rotation);
            gameCamera.fieldOfView = zoomFov;
        }

        void SetRaised(bool raised)
        {
            Raised = raised;
            if (raised)
            {
                normalFov = gameCamera.fieldOfView;
                normalMask = gameCamera.cullingMask;
                gameCamera.cullingMask = normalMask & ~playerLayerBit; // do not see your own head
                zoomFov = tuning.fieldOfView;
                if (orbit != null) orbit.Suspended = true;
                if (player != null) player.SetSpeedFactor(SpeedSource.Viewfinder, tuning.raisedSpeedFactor);
                lastForward = gameCamera.transform.forward;
                meter.Clear();
                sampleTimer = 0f;
            }
            else
            {
                StopRecording();
                gameCamera.fieldOfView = normalFov;
                gameCamera.cullingMask = normalMask;
                if (orbit != null) orbit.Suspended = false;
                if (player != null) player.ClearSpeedFactor(SpeedSource.Viewfinder);
            }
            if (thirdPersonHud != null) thirdPersonHud.SetActive(!raised);
        }

        void StartRecording()
        {
            current = new Clip(clips.Count + 1, tapeUsed, Mathf.CeilToInt(tuning.tapeSeconds / tuning.sampleInterval) + 1);
            clips.Add(current);
        }

        void StopRecording() => current = null;

        void TakeSample(float dt)
        {
            Vector3 forward = gameCamera.transform.forward;
            float turnSpeed = Vector3.Angle(lastForward, forward) / dt;
            lastForward = forward;

            var input = sampler.Sample(gameCamera, turnSpeed, tuning.cameraQuality, tuning.maxSubjectDistance);
            var result = SampleGrader.Score(input, settings);
            meter.Add(result);
            meter.Tags(out var cats, out var pens);
            LiveCategories = cats;
            LivePenalties = pens;

            var centre = gameCamera.transform;
            ViewLight = sampler.LightAt(Physics.Raycast(centre.position, centre.forward, out RaycastHit hit, tuning.maxSubjectDistance)
                ? hit.point : centre.position + centre.forward * 10f);

            if (!Recording) return;
            current.Samples.Add(result);
            if ((result.Flags & SampleFlags.Combo) != 0 && !current.ComboShown)
            {
                current.ComboShown = true;
                ComboPops++;
            }
            if (result.Score > bestScore && stills != null)
            {
                bestScore = result.Score;
                int next = 1 - bestStill;
                StillCaptureFeature.Request(stills[next]);
                bestStill = next; // the copy lands at the end of this frame
                BestStillClip = current.Number;
                BestStillTape = tapeUsed;
            }
        }
    }
}
