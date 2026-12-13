using UnityEngine;
using UnityEngine.InputSystem;

namespace Stringer.Player
{
    /// <summary>
    /// Third-person walking and running on a CharacterController (spec p1-walk). Movement is relative to the
    /// orbit camera's yaw; the character turns to face where it moves. Grab and the viewfinder slow the player
    /// through <see cref="SetSpeedFactor"/>.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] PlayerTuning tuning;
        [Tooltip("The visual body that bobs while walking (no colliders).")]
        [SerializeField] Transform body;
        [SerializeField] OrbitCamera orbit;

        const float MinSpeedFactor = 0.35f, MaxSpeedFactor = 1f;

        CharacterController controller;
        InputAction moveAction, runAction, pauseAction;
        Vector3 horizontalVelocity;
        float verticalVelocity;
        readonly float[] speedFactors = { 1f, 1f };
        bool hasOverride;
        Vector2 overrideMove;
        bool overrideRun;
        float bobPhase;
        Vector3 bodyRest;

        public PlayerTuning Tuning => tuning;
        public Vector3 HorizontalVelocity => horizontalVelocity;

        /// <summary>The slowest factor any source has set (0.35-1).</summary>
        public float SpeedFactor
        {
            get
            {
                float f = MaxSpeedFactor;
                for (int i = 0; i < speedFactors.Length; i++) if (speedFactors[i] < f) f = speedFactors[i];
                return f;
            }
        }

        /// <summary>Slow the player for one source (grab, viewfinder); 1 = no slow-down.</summary>
        public void SetSpeedFactor(SpeedSource source, float factor) =>
            speedFactors[(int)source] = Mathf.Clamp(factor, MinSpeedFactor, MaxSpeedFactor);

        public void ClearSpeedFactor(SpeedSource source) => speedFactors[(int)source] = MaxSpeedFactor;

        /// <summary>Set up from code (tests, builders) before the first frame.</summary>
        public void Configure(PlayerTuning playerTuning, OrbitCamera orbitCamera)
        {
            tuning = playerTuning;
            orbit = orbitCamera;
        }

        /// <summary>Test hook: drive the player without the keyboard.</summary>
        public void SetInputOverride(Vector2 move, bool run)
        {
            hasOverride = true;
            overrideMove = move;
            overrideRun = run;
        }

        public void ClearInputOverride() => hasOverride = false;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            // At high frame rates one frame's move can be under a millimetre; never drop it.
            controller.minMoveDistance = 0f;
            if (body != null) bodyRest = body.localPosition;
            var actions = InputSystem.actions;
            if (actions == null) return;
            moveAction = actions.FindAction("Player/Move");
            runAction = actions.FindAction("Player/Run");
            pauseAction = actions.FindAction("Player/Pause");
        }

        void OnEnable()
        {
            InputSystem.actions?.FindActionMap("Player")?.Enable();
            SetCursorLocked(true);
        }

        void Update()
        {
            if (tuning == null) return;
            if (pauseAction != null && pauseAction.WasPressedThisFrame())
                SetCursorLocked(Cursor.lockState != CursorLockMode.Locked);

            Vector2 move = hasOverride ? overrideMove : (moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero);
            bool run = hasOverride ? overrideRun : runAction != null && runAction.IsPressed();
            Step(move, run, Time.deltaTime);
        }

        void Step(Vector2 move, bool run, float dt)
        {
            if (move.sqrMagnitude > 1f) move.Normalize();
            float yaw = orbit != null ? orbit.Yaw : transform.eulerAngles.y;
            Vector3 wish = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
            float targetSpeed = (run ? tuning.runSpeed : tuning.walkSpeed) * SpeedFactor;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, wish * targetSpeed, tuning.acceleration * dt);

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -tuning.groundStick;
            verticalVelocity += tuning.gravity * dt;
            controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);

            if (wish.sqrMagnitude > 1e-4f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(wish), tuning.turnSpeed * dt);

            if (body != null)
            {
                float speed = horizontalVelocity.magnitude;
                bobPhase += speed * dt * tuning.bobsPerMetre * Mathf.PI * 2f;
                float amount = Mathf.Clamp01(speed / tuning.walkSpeed);
                body.localPosition = bodyRest + Vector3.up * (Mathf.Abs(Mathf.Sin(bobPhase)) * tuning.bobHeight * amount);
            }
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
