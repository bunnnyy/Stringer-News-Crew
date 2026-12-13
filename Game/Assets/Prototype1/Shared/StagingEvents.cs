using System;
using UnityEngine;

namespace Stringer.Shared
{
    /// <summary>
    /// Staging news for anyone who cares (the cop). <see cref="Raised"/> fires on every grab start and every tape;
    /// the handling state is updated every frame while something is held. Single-player prototype: one player.
    /// </summary>
    public static class StagingEvents
    {
        public static event Action<StagingAction> Raised;

        /// <summary>Someone (the cop, on Kicked off) wants the player to let go of whatever they hold.</summary>
        public static event Action ReleaseRequested;

        public static void RequestRelease() => ReleaseRequested?.Invoke();

        public static bool IsHandling { get; private set; }
        public static StagingActionKind HandlingKind { get; private set; }
        public static Vector3 HandlingPosition { get; private set; }

        public static void Raise(StagingActionKind kind, Vector3 position, float time) =>
            Raised?.Invoke(new StagingAction(kind, position, time));

        public static void SetHandling(StagingActionKind kind, Vector3 position)
        {
            IsHandling = true;
            HandlingKind = kind;
            HandlingPosition = position;
        }

        public static void ClearHandling() => IsHandling = false;

        /// <summary>For a new take: forget the handling state (listeners stay subscribed).</summary>
        public static void Reset() => IsHandling = false;
    }
}
