using Stringer.Shared;
using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>
    /// All the props of the take. They exist once in the scene (the pool). At start the catalog's masses and
    /// values are applied; <see cref="ResetToBag"/> puts every prop back where it started (p1-take-loop).
    /// </summary>
    public class PropSet : MonoBehaviour
    {
        [SerializeField] PropCatalog catalog;
        [SerializeField] PropTag[] props;

        Vector3[] startPositions;
        Quaternion[] startRotations;

        public PropTag[] Props => props;

        void Awake()
        {
            startPositions = new Vector3[props.Length];
            startRotations = new Quaternion[props.Length];
            for (int i = 0; i < props.Length; i++)
            {
                var t = props[i].transform;
                startPositions[i] = t.position;
                startRotations[i] = t.rotation;
                ApplyCatalog(props[i]);
            }
        }

        void ApplyCatalog(PropTag tag)
        {
            var entry = catalog != null ? catalog.Find(tag.id) : null;
            if (entry == null) return;
            tag.GetComponent<Rigidbody>().mass = entry.massKg;
            var subject = tag.GetComponent<ShotSubject>();
            if (subject == null) return;
            subject.category = entry.category;
            subject.baseValue = entry.baseValue;
            subject.flags = entry.flags;
        }

        public void ResetToBag()
        {
            for (int i = 0; i < props.Length; i++)
            {
                var g = props[i].GetComponent<Grabbable>();
                if (g.IsTaped) g.Peel()?.SetActive(false);
                var rb = g.Body;
                if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
                rb.position = startPositions[i];
                rb.rotation = startRotations[i];
                props[i].transform.SetPositionAndRotation(startPositions[i], startRotations[i]);
                var flare = props[i].GetComponent<RoadFlare>();
                if (flare != null) flare.ResetFlare();
            }
        }
    }
}
