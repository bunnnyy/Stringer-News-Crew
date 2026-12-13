namespace Stringer.Shared
{
    /// <summary>Where the incident is: golden minutes until the cops are on scene (set by p1-cop-heat).</summary>
    public static class IncidentState
    {
        public static bool CopsOnScene;

        public static void Reset() => CopsOnScene = false;
    }
}
