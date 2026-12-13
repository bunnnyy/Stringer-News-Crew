using System.Collections.Generic;
using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>Every prop's story value and mass, plus the victim and the flares (spec p1-victim-props).</summary>
    [CreateAssetMenu(menuName = "Stringer/Prop Catalog", fileName = "PropCatalog")]
    public class PropCatalog : ScriptableObject
    {
        public List<PropEntry> props = new List<PropEntry>();

        [Header("Victim (adult only)")]
        [Tooltip("Whole ragdoll mass, kg.")] [Range(30f, 150f)] public float victimMassKg = 75f;
        [Tooltip("Tragedy value of the victim in a shot.")] [Range(0f, 20f)] public float victimValue = 10f;

        [Header("Scene subjects")]
        [Tooltip("Spectacle value of the wreck.")] [Range(0f, 20f)] public float wreckValue = 6f;
        [Tooltip("Spectacle value of the smoke.")] [Range(0f, 20f)] public float smokeValue = 2f;

        [Header("Road flare")]
        [Tooltip("Seconds a flare burns after it is first picked up.")] [Range(5f, 600f)] public float flareBurnSeconds = 120f;
        [Tooltip("How far a lit flare's light reaches for grading, metres.")] [Range(1f, 20f)] public float flareZoneRadius = 6f;
        [Tooltip("How lit a lit flare's zone counts as, 0-1.")] [Range(0f, 1f)] public float flareZoneIntensity = 0.8f;

        [Header("Clamp light")]
        [Tooltip("Reach of the clamp light, metres.")] [Range(1f, 30f)] public float clampRange = 10f;
        [Tooltip("How lit the clamp light's cone counts as, 0-1.")] [Range(0f, 1f)] public float clampZoneIntensity = 1f;
        [Tooltip("Brightness of the clamp light's real spot light.")] [Range(0f, 60f)] public float clampSpotIntensity = 12f;

        public PropEntry Find(PropId id)
        {
            for (int i = 0; i < props.Count; i++) if (props[i].id == id) return props[i];
            return null;
        }
    }
}
