using Stringer.Shared;
using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>
    /// A road flare: lights on its first grab, glows red on the ground around it (fake glow, no real light) and
    /// lights its LightZone, then burns out after the catalog's burn time.
    /// </summary>
    [RequireComponent(typeof(Grabbable))]
    public class RoadFlare : MonoBehaviour
    {
        [SerializeField] PropCatalog catalog;
        [SerializeField] Renderer tip;
        [SerializeField] Material litMaterial;
        [SerializeField] Material outMaterial;
        [Tooltip("Ground glow (a flat fake light cone). Kept level under the flare, not rotated with it.")]
        [SerializeField] Transform glow;
        [SerializeField] LightZone zone;

        Grabbable grabbable;
        bool lit, burntOut;
        float litAt;

        public bool IsLit => lit && !burntOut;

        void Awake()
        {
            grabbable = GetComponent<Grabbable>();
            ResetFlare();
        }

        public void ResetFlare()
        {
            lit = false;
            burntOut = false;
            if (tip != null) tip.sharedMaterial = outMaterial;
            if (glow != null) glow.gameObject.SetActive(false);
            if (zone != null)
            {
                zone.radius = catalog.flareZoneRadius;
                zone.intensity = catalog.flareZoneIntensity;
                zone.enabled = false;
            }
        }

        void Update()
        {
            if (!lit)
            {
                if (!grabbable.IsHeld) return;
                lit = true;
                litAt = Time.time;
                if (tip != null) tip.sharedMaterial = litMaterial;
                if (glow != null) glow.gameObject.SetActive(true);
                if (zone != null) zone.enabled = true;
            }
            if (burntOut) return;
            if (Time.time - litAt >= catalog.flareBurnSeconds)
            {
                burntOut = true;
                if (tip != null) tip.sharedMaterial = outMaterial;
                if (glow != null) glow.gameObject.SetActive(false);
                if (zone != null) zone.enabled = false;
            }
        }

        void LateUpdate()
        {
            if (glow != null && IsLit) glow.SetPositionAndRotation(transform.position + Vector3.up * 0.15f, Quaternion.identity);
        }
    }
}
