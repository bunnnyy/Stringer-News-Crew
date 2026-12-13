using Stringer.Rules;
using Stringer.Shared;
using UnityEngine;

namespace Stringer.Recording
{
    /// <summary>
    /// Turns what the camera sees into one grading SampleInput: every ShotSubject within range and in view, with
    /// its screen area, off-centre, occlusion (one raycast), light (LightZones + ambient) and family distances.
    /// Subjects, renderers and zones are found once; a sample allocates nothing.
    /// </summary>
    public sealed class ShotSampler
    {
        readonly ShotSubject[] subjects;
        readonly Renderer[][] renderers;
        readonly Transform[] occlusionRoots;
        readonly LightZone[] zones;
        readonly int anchorCount;
        readonly int[] anchors;
        readonly int wreck = -1;
        readonly int copLayer;
        readonly int rayMask;
        public readonly SampleInput Input = new SampleInput(64);

        public ShotSampler()
        {
            subjects = Object.FindObjectsByType<ShotSubject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            renderers = new Renderer[subjects.Length][];
            occlusionRoots = new Transform[subjects.Length];
            anchors = new int[subjects.Length];
            for (int i = 0; i < subjects.Length; i++)
            {
                var s = subjects[i];
                renderers[i] = s.GetComponentsInChildren<Renderer>();
                // A subject with no collider of its own (smoke) is hit through its parent (the wreck).
                bool hasCollider = s.GetComponentInChildren<Collider>() != null;
                occlusionRoots[i] = hasCollider || s.transform.parent == null ? s.transform : s.transform.parent;
                if ((s.flags & ShotFlags.FamilyAnchor) != 0) anchors[anchorCount++] = i;
                if ((s.flags & ShotFlags.Wreck) != 0) wreck = i;
            }
            zones = Object.FindObjectsByType<LightZone>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            copLayer = LayerMask.NameToLayer("Cop");
            int playerLayer = LayerMask.NameToLayer("Player");
            rayMask = playerLayer >= 0 ? ~(1 << playerLayer) : ~0;
        }

        /// <summary>Light 0-1 at a point: every enabled LightZone plus the scene ambient, capped at 1.</summary>
        public float LightAt(Vector3 point)
        {
            float light = RenderSettings.ambientLight.grayscale;
            for (int i = 0; i < zones.Length; i++)
            {
                var z = zones[i];
                if (z != null && z.isActiveAndEnabled) light += z.LevelAt(point);
            }
            return light > 1f ? 1f : light;
        }

        public SampleInput Sample(Camera cam, float turnSpeed, float cameraQuality, float maxDistance)
        {
            var input = Input;
            input.Count = 0;
            input.TurnSpeed = turnSpeed;
            input.CameraQuality = cameraQuality;
            input.Phase = IncidentState.CopsOnScene ? IncidentPhase.CopsOnScene : IncidentPhase.Golden;

            Matrix4x4 viewProjection = cam.projectionMatrix * cam.worldToCameraMatrix;
            Vector3 eye = cam.transform.position;
            float maxSq = maxDistance * maxDistance;

            for (int i = 0; i < subjects.Length; i++)
            {
                var s = subjects[i];
                if (s == null || !s.isActiveAndEnabled) continue;
                Vector3 aim = s.AimPosition;
                if ((aim - eye).sqrMagnitude > maxSq) continue;
                if (!Bounds(i, out Bounds b)) continue;
                if (!ShotMath.Measure(viewProjection, b, out float area, out float off)) continue;

                var subject = new SubjectInput
                {
                    Category = (GradeCategory)(int)s.category,
                    BaseValue = s.baseValue,
                    ScreenArea = area,
                    OffCentre = off,
                    Visibility = Occlusion(i, eye, aim),
                    Light = LightAt(aim),
                    Role = Role(s.flags),
                };
                if ((s.flags & ShotFlags.FamilyProp) != 0) Family(aim, ref subject);
                input.Add(subject);
            }
            return input;
        }

        bool Bounds(int i, out Bounds b)
        {
            b = default;
            bool any = false;
            var list = renderers[i];
            for (int r = 0; r < list.Length; r++)
            {
                var rend = list[r];
                if (rend == null || !rend.enabled || !rend.gameObject.activeInHierarchy) continue;
                if (!any) { b = rend.bounds; any = true; }
                else b.Encapsulate(rend.bounds);
            }
            return any;
        }

        Visibility Occlusion(int i, Vector3 eye, Vector3 aim)
        {
            Vector3 toAim = aim - eye;
            float distance = toAim.magnitude;
            if (distance < 1e-3f) return Visibility.Visible;
            if (!Physics.Raycast(eye, toAim / distance, out RaycastHit hit, distance, rayMask, QueryTriggerInteraction.Ignore))
                return Visibility.Visible;
            if (hit.transform.IsChildOf(occlusionRoots[i])) return Visibility.Visible;
            return hit.collider.gameObject.layer == copLayer ? Visibility.BlockedByCop : Visibility.Blocked;
        }

        void Family(Vector3 aim, ref SubjectInput subject)
        {
            float best = float.MaxValue;
            int bestAnchor = -1;
            for (int a = 0; a < anchorCount; a++)
            {
                float d = Vector3.Distance(aim, subjects[anchors[a]].AimPosition);
                if (d < best) { best = d; bestAnchor = anchors[a]; }
            }
            subject.DistanceToAnchor = best;
            subject.AnchorToWreck = bestAnchor >= 0 && wreck >= 0
                ? Vector3.Distance(subjects[bestAnchor].AimPosition, subjects[wreck].AimPosition)
                : float.MaxValue;
        }

        static SubjectRole Role(ShotFlags f)
        {
            var r = SubjectRole.None;
            if ((f & ShotFlags.FamilyProp) != 0) r |= SubjectRole.FamilyProp;
            if ((f & ShotFlags.FamilyAnchor) != 0) r |= SubjectRole.FamilyAnchor;
            if ((f & ShotFlags.Wreck) != 0) r |= SubjectRole.Wreck;
            if ((f & ShotFlags.Victim) != 0) r |= SubjectRole.Victim;
            return r;
        }
    }
}
