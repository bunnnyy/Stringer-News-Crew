using UnityEngine;

namespace Stringer.World
{
    /// <summary>Applies the street block's tuning at scene start (ambient light, smoke cap and rate).</summary>
    public class WorldLook : MonoBehaviour
    {
        [SerializeField] WorldTuning tuning;
        [SerializeField] ParticleSystem smoke;

        void Awake()
        {
            if (tuning == null) return;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = tuning.ambientTint * tuning.ambientLevel;
            if (smoke != null)
            {
                var main = smoke.main;
                main.maxParticles = tuning.maxSmokeParticles;
                var emission = smoke.emission;
                emission.rateOverTime = tuning.smokeRate;
            }
        }
    }
}
