using System.Collections.Generic;
using Stringer.Rules;
using UnityEngine;

namespace Stringer.TakeLoop
{
    /// <summary>Everything the results screen shows about a finished take.</summary>
    public sealed class TakeSummary
    {
        public TakeEnd End;
        public float EndedAt;
        public readonly List<ClipBreakdown> Clips = new List<ClipBreakdown>();
        public readonly List<float> ClipSeconds = new List<float>();
        public readonly List<float> ClipTapeStart = new List<float>();
        /// <summary>Index of the best clip, -1 when there are none.</summary>
        public int Best = -1;
        public float PeakHeat;
        public float Warning, KickedOff, Confiscated;
        public Texture Still;
        public int StillClip;
        public float StillTape;
        public string Line;
        public bool CopsOnSceneAtBest;
    }
}
