using Stringer.Player;
using Stringer.Shared;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Stringer.Staging
{
    /// <summary>
    /// On the player: aim the centre dot, hold F to grab, scroll for distance, Q/E to turn, G to tape the held
    /// thing (or peel a taped one you aim at). The held body chases a point in front of the chest with a capped
    /// force, so heavy things trail. Raises StagingEvents for the cop.
    /// </summary>
    public class Grabber : MonoBehaviour
    {
        [SerializeField] StagingTuning tuning;
        [Tooltip("The camera the centre dot belongs to. Empty = the main camera.")]
        [SerializeField] Transform aim;
        [SerializeField] Material tapeMaterial;
        [SerializeField] TapeCounterLabel tapeLabel;
        [Tooltip("What the aim ray can hit. Leave the Player layer out.")]
        [SerializeField] LayerMask aimMask = ~0;

        PlayerController player;
        InputAction grabAction, tapeAction, rotateAction, distanceAction;
        Grabbable held;
        float holdDistance;
        float savedAngularDamping;
        float rotateInput;
        GameObject[] strips;
        int stripsLeft;

        public Grabbable Held => held;
        public int StripsLeft => stripsLeft;

        /// <summary>Set up from code (tests) before the first frame.</summary>
        public void Configure(StagingTuning stagingTuning, Transform aimFrom, PlayerController playerController)
        {
            tuning = stagingTuning;
            aim = aimFrom;
            player = playerController;
            ResetForTake();
        }

        void Awake()
        {
            player = GetComponent<PlayerController>();
            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer >= 0) aimMask &= ~(1 << playerLayer);
            var actions = InputSystem.actions;
            if (actions != null)
            {
                grabAction = actions.FindAction("Player/Grab");
                tapeAction = actions.FindAction("Player/Tape");
                rotateAction = actions.FindAction("Player/RotateHeld");
                distanceAction = actions.FindAction("Player/HoldDistance");
            }
            if (tuning != null) ResetForTake();
        }

        void OnEnable() => StagingEvents.ReleaseRequested += DropOnRequest;
        void OnDisable() => StagingEvents.ReleaseRequested -= DropOnRequest;

        /// <summary>Let go where it is (taped things stay taped): the thing drops instead of flying off.</summary>
        void DropOnRequest()
        {
            if (held == null) return;
            var rb = held.Body;
            Release();
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        }

        void Start()
        {
            if (aim == null && Camera.main != null) aim = Camera.main.transform;
        }

        /// <summary>New take: a full roll of tape, nothing held, no strips in the world.</summary>
        public void ResetForTake()
        {
            if (held != null) Release();
            if (strips == null)
            {
                strips = new GameObject[tuning.stripsPerTake];
                for (int i = 0; i < strips.Length; i++) strips[i] = MakeStrip(i);
            }
            foreach (var s in strips) s.SetActive(false);
            stripsLeft = strips.Length;
            holdDistance = tuning.holdDistance;
            if (tapeLabel != null) tapeLabel.Show(stripsLeft);
        }

        Vector3 Chest => transform.position + Vector3.up * tuning.chestHeight;

        void Update()
        {
            if (tuning == null || aim == null) return;
            if (held != null)
            {
                if (grabAction != null && grabAction.WasReleasedThisFrame()) { Release(); return; }
                if (distanceAction != null)
                {
                    float scroll = distanceAction.ReadValue<float>();
                    if (scroll != 0f)
                        holdDistance = Mathf.Clamp(holdDistance + Mathf.Sign(scroll) * tuning.scrollStep,
                            tuning.holdDistanceMin, tuning.holdDistanceMax);
                }
                rotateInput = rotateAction != null ? rotateAction.ReadValue<float>() : 0f;
                if (tapeAction != null && tapeAction.WasPressedThisFrame()) { TapeHeld(); return; }
                StagingEvents.SetHandling(held.isBody ? StagingActionKind.HandleBody : StagingActionKind.HandleProp, held.Body.position);
                return;
            }

            if (grabAction != null && grabAction.WasPressedThisFrame())
            {
                var target = Aimed();
                if (target != null && !target.IsTaped) Begin(target);
            }
            else if (tapeAction != null && tapeAction.WasPressedThisFrame())
            {
                var target = Aimed();
                if (target != null && target.IsTaped) Peel(target);
            }
        }

        void FixedUpdate()
        {
            if (held == null) return;
            var rb = held.Body;
            Vector3 holdPoint = Chest + aim.forward * holdDistance;
            bool liftable = held.TotalMass <= tuning.liftLimit;
            if (!liftable) holdPoint.y = rb.worldCenterOfMass.y;

            float dt = Time.fixedDeltaTime;
            Vector3 desiredVelocity = (holdPoint - rb.worldCenterOfMass) * tuning.followRate;
            Vector3 force = (desiredVelocity - rb.linearVelocity) / dt * rb.mass;
            if (liftable && rb.useGravity) force -= Physics.gravity * rb.mass;
            rb.AddForce(Vector3.ClampMagnitude(force, tuning.maxForce), ForceMode.Force);

            Vector3 spin = rb.angularVelocity;
            spin.y = rotateInput * tuning.rotateSpeed * Mathf.Deg2Rad;
            rb.angularVelocity = spin;
        }

        /// <summary>Start holding a grabbable (also the test entry point).</summary>
        public void Begin(Grabbable target)
        {
            held = target;
            held.IsHeld = true;
            var rb = held.Body;
            rb.isKinematic = false;
            rb.WakeUp();
            savedAngularDamping = rb.angularDamping;
            rb.angularDamping = tuning.heldAngularDrag;
            if (player != null)
                player.SetSpeedFactor(SpeedSource.Grab, StagingRules.SpeedMultiplier(held.TotalMass,
                    tuning.speedReferenceMass, tuning.minSpeedMultiplier, 1f));
            var kind = held.isBody ? StagingActionKind.HandleBody : StagingActionKind.HandleProp;
            StagingEvents.Raise(kind, rb.position, Time.time);
            StagingEvents.SetHandling(kind, rb.position);
        }

        public void Release()
        {
            if (held == null) return;
            held.Body.angularDamping = savedAngularDamping;
            held.IsHeld = false;
            held = null;
            rotateInput = 0f;
            if (player != null) player.ClearSpeedFactor(SpeedSource.Grab);
            StagingEvents.ClearHandling();
        }

        /// <summary>Tape the held thing where it is. False when nothing is held or the roll is empty.</summary>
        public bool TapeHeld()
        {
            if (held == null || stripsLeft <= 0) return false;
            var target = held;
            Release();
            var strip = strips[strips.Length - stripsLeft];
            stripsLeft--;
            PlaceStrip(strip, target);
            target.Tape(strip);
            if (tapeLabel != null) tapeLabel.Show(stripsLeft);
            StagingEvents.Raise(StagingActionKind.Tape, target.Body.position, Time.time);
            return true;
        }

        public void Peel(Grabbable target)
        {
            var strip = target.Peel();
            if (strip != null) strip.SetActive(false); // used tape is gone: no strip back
        }

        Grabbable Aimed()
        {
            float range = Vector3.Distance(aim.position, Chest) + tuning.reach;
            if (!Physics.Raycast(aim.position, aim.forward, out RaycastHit hit, range, aimMask, QueryTriggerInteraction.Ignore))
                return null;
            if (hit.rigidbody == null || (hit.point - Chest).sqrMagnitude > tuning.reach * tuning.reach) return null;
            return hit.rigidbody.GetComponent<Grabbable>();
        }

        void PlaceStrip(GameObject strip, Grabbable target)
        {
            var col = target.GetComponent<Collider>();
            Bounds b = col != null ? col.bounds : new Bounds(target.transform.position, Vector3.one * 0.2f);
            strip.transform.SetPositionAndRotation(new Vector3(b.center.x, b.max.y + 0.005f, b.center.z),
                Quaternion.Euler(0f, aim.eulerAngles.y + 90f, 0f));
            strip.SetActive(true);
        }

        GameObject MakeStrip(int index)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Tape Strip " + index;
            Destroy(go.GetComponent<Collider>());
            go.transform.localScale = new Vector3(tuning.stripLength, 0.01f, 0.06f);
            if (tapeMaterial != null) go.GetComponent<MeshRenderer>().sharedMaterial = tapeMaterial;
            go.SetActive(false);
            return go;
        }
    }
}
