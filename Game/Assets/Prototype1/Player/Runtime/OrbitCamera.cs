using UnityEngine;
using UnityEngine.InputSystem;

namespace Stringer.Player
{
    /// <summary>
    /// Over-the-shoulder orbit for the game camera (the PixelCamera). The mouse turns it while the cursor is
    /// locked; it pulls in when a wall is between the camera and the character.
    /// </summary>
    public class OrbitCamera : MonoBehaviour
    {
        [SerializeField] PlayerTuning tuning;
        [SerializeField] Transform target;
        [Tooltip("What the camera cannot pass through (walls, cars). Leave the Player layer out.")]
        [SerializeField] LayerMask collisionMask = 1;

        InputAction lookAction;
        float yaw, pitch;
        bool started;

        public float Yaw => yaw;
        public float Pitch => pitch;

        /// <summary>While suspended the mouse still turns yaw/pitch, but something else (the camcorder) places the camera.</summary>
        public bool Suspended { get; set; }

        public void Configure(PlayerTuning playerTuning, Transform follow, LayerMask mask)
        {
            tuning = playerTuning;
            target = follow;
            collisionMask = mask;
        }

        void Awake()
        {
            lookAction = InputSystem.actions?.FindAction("Player/Look");
        }

        void Start() => Snap();

        /// <summary>Put the camera straight behind the character at the start pitch (also for editor screenshots).</summary>
        public void Snap()
        {
            if (target == null || tuning == null) return;
            yaw = target.eulerAngles.y;
            pitch = tuning.startPitch;
            started = true;
            Place();
        }

        void LateUpdate()
        {
            if (!started) Snap();
            if (target == null || tuning == null) return;
            if (lookAction != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = lookAction.ReadValue<Vector2>();
                yaw += look.x * tuning.mouseSensitivity;
                pitch = Mathf.Clamp(pitch - look.y * tuning.mouseSensitivity, tuning.pitchMin, tuning.pitchMax);
            }
            if (!Suspended) Place();
        }

        void Place()
        {
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * tuning.pivotHeight;
            Vector3 shoulder = Quaternion.Euler(0f, yaw, 0f) * Vector3.right * tuning.shoulderOffset;
            Vector3 desired = pivot + shoulder - rotation * Vector3.forward * tuning.orbitDistance;

            Vector3 toCamera = desired - pivot;
            float length = toCamera.magnitude;
            if (length > 1e-4f)
            {
                Vector3 direction = toCamera / length;
                if (Physics.SphereCast(pivot, tuning.cameraRadius, direction, out RaycastHit hit, length, collisionMask,
                        QueryTriggerInteraction.Ignore))
                    desired = pivot + direction * Mathf.Max(hit.distance, tuning.cameraMinDistance);
            }
            transform.SetPositionAndRotation(desired, rotation);
        }
    }
}
