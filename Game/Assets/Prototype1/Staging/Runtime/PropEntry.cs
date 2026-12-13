using System;
using Stringer.Shared;
using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>One prop type in the catalog.</summary>
    [Serializable]
    public class PropEntry
    {
        public PropId id;
        [Tooltip("Name shown in the scene.")] public string displayName;
        [Tooltip("Off for props that are tools, not subjects (the clamp light).")] public bool isSubject = true;
        public ShotCategory category;
        [Range(0f, 20f)] public float baseValue;
        [Range(0.05f, 200f)] public float massKg = 1f;
        public ShotFlags flags;
        [Tooltip("How many are in the bag.")] [Range(1, 10)] public int count = 1;
    }
}
