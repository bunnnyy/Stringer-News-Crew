using UnityEngine;

namespace Stringer.Shared
{
    /// <summary>One staging moment: a grab start or a tape, where and when.</summary>
    public readonly struct StagingAction
    {
        public readonly StagingActionKind Kind;
        public readonly Vector3 Position;
        public readonly float Time;

        public StagingAction(StagingActionKind kind, Vector3 position, float time)
        {
            Kind = kind;
            Position = position;
            Time = time;
        }
    }
}
