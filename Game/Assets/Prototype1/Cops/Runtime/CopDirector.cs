using Stringer.Player;
using Stringer.Rules;
using Stringer.Rules.Heat;
using Stringer.Shared;
using UnityEngine;

namespace Stringer.Cops
{
    /// <summary>
    /// The one cop (spec p1-cop-heat): parks at a random 50-70 s, walks to the wreck, puts up the tape ring and
    /// patrols it. Five times a second it looks for the player; what it sees feeds the Heat rules. Warning = it
    /// turns and barks, Kicked off = fade and the player stands outside the tape, Tape confiscated = take ends.
    /// </summary>
    public class CopDirector : MonoBehaviour
    {
        enum Phase { Waiting, Driving, ToWreck, Waiting2, Patrol }

        [SerializeField] HeatTuning tuning;
        [SerializeField] CrashSceneMarkers markers;
        [SerializeField] Transform car;
        [SerializeField] PoliceCar carLights;
        [SerializeField] Transform cop;
        [SerializeField] GameObject tapeRing;

        HeatMeter heat;
        HeatSettings settings;
        Phase phase;
        float takeTime, arriveAt, driveStart, arrivedAt, pauseTimer, visionTimer, barkTimer, fadeTimer;
        int pathIndex, patrolIndex, tapesSinceCheck;
        bool perimeterUp, kickPending;
        Transform player;
        CharacterController playerController;
        Renderer[] copRenderers;
        Collider copCollider;
        readonly Vector3[] patrol = new Vector3[4];

        // ---- read by the Heat HUD ----
        public float Heat => heat != null ? heat.Heat : 0f;
        public HeatSettings Settings => settings;
        public HeatTuning Tuning => tuning;
        public bool EtaVisible => phase <= Phase.Driving && arriveAt - takeTime <= tuning.etaWarning && takeTime < arriveAt;
        public float EtaSeconds => Mathf.Max(0f, arriveAt - takeTime);
        public bool BarkVisible => barkTimer > 0f;
        /// <summary>Where the bark floats: above the cop's head.</summary>
        public Vector3 BarkAnchor => cop.position + Vector3.up * 2.2f;
        /// <summary>0 = clear, 1 = black (kicked off).</summary>
        public float Fade { get; private set; }

        void Awake()
        {
            settings = tuning.ToSettings();
            heat = new HeatMeter(settings);
            copRenderers = cop.GetComponentsInChildren<Renderer>();
            copCollider = cop.GetComponent<Collider>();
            StagingEvents.Raised += OnStaging;
        }

        void OnDestroy() => StagingEvents.Raised -= OnStaging;

        void OnStaging(StagingAction a)
        {
            if (a.Kind == StagingActionKind.Tape) tapesSinceCheck++;
        }

        void Start()
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) { player = pc.transform; playerController = pc.GetComponent<CharacterController>(); }
            ResetForTake();
        }

        /// <summary>New take: the cop is back to not having arrived.</summary>
        public void ResetForTake()
        {
            heat.Reset();
            IncidentState.Reset();
            takeTime = 0f;
            arriveAt = Random.Range(tuning.arriveMin, tuning.arriveMax);
            float length = 0f;
            for (int i = 1; i < markers.copPath.Length; i++)
                length += Vector3.Distance(markers.copPath[i - 1].position, markers.copPath[i].position);
            driveStart = Mathf.Max(0f, arriveAt - length / tuning.carSpeed);
            phase = Phase.Waiting;
            pathIndex = 1;
            car.gameObject.SetActive(false);
            car.position = markers.copPath[0].position;
            ShowCop(false);
            tapeRing.SetActive(false);
            perimeterUp = false;
            barkTimer = fadeTimer = 0f;
            Fade = 0f;
            tapesSinceCheck = 0;
            carLights.FlashHz = tuning.flashHz;
            Vector3 c = markers.perimeterCentre.position;
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                patrol[i] = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * tuning.perimeterRadius;
            }
        }

        void ShowCop(bool show)
        {
            for (int i = 0; i < copRenderers.Length; i++) copRenderers[i].enabled = show;
            if (copCollider != null) copCollider.enabled = show;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            takeTime += dt;
            if (barkTimer > 0f) barkTimer -= dt;
            UpdateFade(dt);

            switch (phase)
            {
                case Phase.Waiting:
                    if (takeTime >= driveStart) { phase = Phase.Driving; car.gameObject.SetActive(true); }
                    break;
                case Phase.Driving:
                    if (MoveTowards(car, markers.copPath[pathIndex].position, tuning.carSpeed, dt))
                    {
                        pathIndex++;
                        if (pathIndex >= markers.copPath.Length) Arrive();
                    }
                    break;
                case Phase.ToWreck:
                    Vector3 c = markers.perimeterCentre.position;
                    Vector3 stand = c + (cop.position - c).normalized * 2f;
                    MoveTowards(cop, stand, tuning.walkSpeed, dt);
                    PerimeterCheck();
                    break;
                case Phase.Waiting2:
                    PerimeterCheck();
                    break;
                case Phase.Patrol:
                    Patrol(dt);
                    break;
            }

            if (phase >= Phase.ToWreck)
            {
                visionTimer -= dt;
                if (visionTimer <= 0f)
                {
                    float interval = 1f / tuning.visionChecksPerSecond;
                    visionTimer += interval;
                    Look(interval);
                }
            }
        }

        void Arrive()
        {
            phase = Phase.ToWreck;
            arrivedAt = takeTime;
            heat.CopArrives();
            IncidentState.CopsOnScene = true;
            cop.position = car.position + car.right * 1.5f;
            ShowCop(true);
        }

        void PerimeterCheck()
        {
            if (takeTime - arrivedAt < tuning.perimeterDelay) return;
            perimeterUp = true;
            tapeRing.SetActive(true);
            phase = Phase.Patrol;
            patrolIndex = 0;
            pauseTimer = 0f;
        }

        void Patrol(float dt)
        {
            if (barkTimer > 0f && player != null) { Face(player.position); return; } // turned to the player
            if (pauseTimer > 0f)
            {
                pauseTimer -= dt;
                Face(markers.perimeterCentre.position);
                if (pauseTimer <= 0f) patrolIndex = (patrolIndex + 1) % patrol.Length;
                return;
            }
            if (MoveTowards(cop, patrol[patrolIndex], tuning.walkSpeed, dt)) pauseTimer = tuning.patrolPause;
        }

        void Look(float interval)
        {
            if (player == null) return;
            bool seen = Sees();
            var input = new HeatInput
            {
                Seen = seen,
                HandlingBody = StagingEvents.IsHandling && StagingEvents.HandlingKind == StagingActionKind.HandleBody,
                HandlingProp = StagingEvents.IsHandling && StagingEvents.HandlingKind == StagingActionKind.HandleProp,
                InsidePerimeter = perimeterUp && Flat(player.position - markers.perimeterCentre.position).magnitude < tuning.perimeterRadius,
                Tapes = tapesSinceCheck,
            };
            tapesSinceCheck = 0;
            var events = heat.Step(input, interval);
            if ((events & HeatEvents.Warning) != 0) barkTimer = tuning.barkSeconds;
            if ((events & HeatEvents.KickedOff) != 0)
            {
                StagingEvents.RequestRelease(); // let go before being moved (p1-kickoff-release)
                CameraSignals.RequestLower();
                fadeTimer = tuning.kickFadeSeconds * 2f;
                kickPending = true;
            }
            if ((events & HeatEvents.Confiscated) != 0) TakeSignals.RaiseTapeConfiscated();
        }

        bool Sees()
        {
            Vector3 eye = cop.position + Vector3.up * 1.6f;
            Vector3 head = player.position + Vector3.up * 1.6f, chest = player.position + Vector3.up * 1.2f;
            Vector3 toPlayer = head - eye;
            if (toPlayer.magnitude > tuning.visionRange) return false;
            if (Vector3.Angle(Flat(cop.forward), Flat(toPlayer)) > tuning.visionAngle * 0.5f) return false;
            return LineOfSight(eye, head) || LineOfSight(eye, chest);
        }

        bool LineOfSight(Vector3 from, Vector3 to)
        {
            Vector3 d = to - from;
            float len = d.magnitude;
            if (!Physics.Raycast(from, d / len, out RaycastHit hit, len + 0.5f, ~0, QueryTriggerInteraction.Ignore)) return true;
            return hit.transform == player || hit.transform.IsChildOf(player) || hit.transform == cop || hit.transform.IsChildOf(cop);
        }

        void UpdateFade(float dt)
        {
            if (fadeTimer <= 0f) { Fade = 0f; return; }
            fadeTimer -= dt;
            float half = tuning.kickFadeSeconds;
            if (kickPending && fadeTimer <= half) { kickPending = false; MovePlayerOutside(); }
            Fade = fadeTimer > half ? 1f - (fadeTimer - half) / half : fadeTimer / half;
        }

        void MovePlayerOutside()
        {
            if (player == null) return;
            Vector3 c = markers.perimeterCentre.position;
            Vector3 dir = Flat(player.position - c);
            if (dir.sqrMagnitude < 1e-4f) dir = Vector3.forward;
            Vector3 target = c + dir.normalized * (tuning.perimeterRadius + 1.5f);
            target.y = player.position.y;
            if (playerController != null) playerController.enabled = false;
            player.position = target;
            if (playerController != null) playerController.enabled = true;
        }

        bool MoveTowards(Transform t, Vector3 target, float speed, float dt)
        {
            Vector3 to = Flat(target - t.position);
            float step = speed * dt;
            if (to.magnitude <= step) { t.position = new Vector3(target.x, t.position.y, target.z); return true; }
            t.position += to.normalized * step;
            t.rotation = Quaternion.LookRotation(to);
            return false;
        }

        void Face(Vector3 point)
        {
            Vector3 to = Flat(point - cop.position);
            if (to.sqrMagnitude > 1e-4f) cop.rotation = Quaternion.LookRotation(to);
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        /// <summary>Editor screenshots only: everything parked and patrolling, Heat at the given value, bark up.</summary>
        public void PreviewForShot(float heatValue, Vector3 copPosition, Transform look)
        {
            if (heat == null) Awake();
            car.gameObject.SetActive(true);
            car.position = markers.copPath[markers.copPath.Length - 1].position;
            Vector3 last = markers.copPath[markers.copPath.Length - 1].position - markers.copPath[markers.copPath.Length - 2].position;
            car.rotation = Quaternion.LookRotation(Flat(last));
            cop.position = copPosition;
            ShowCop(true);
            tapeRing.SetActive(true);
            heat.CopArrives();
            var body = new HeatInput { Seen = true, HandlingBody = true };
            while (heat.Heat < heatValue) heat.Step(body, 0.01f);
            barkTimer = tuning.barkSeconds;
            phase = Phase.Patrol;
            player = look;
            Face(look.position);
        }
    }
}
