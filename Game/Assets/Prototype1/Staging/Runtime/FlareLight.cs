using UnityEngine;

namespace Stringer.Staging
{
    /// <summary>
    /// The scene's one real flare light (spec p1-flare-light): every few tenths of a second it moves to the lit
    /// flare nearest the active camera, flickers a little like fire, and switches off when no flare burns.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class FlareLight : MonoBehaviour
    {
        [SerializeField] StagingTuning tuning;

        Light lamp;
        RoadFlare[] flares;
        RoadFlare current;
        float timer;

        void Awake()
        {
            lamp = GetComponent<Light>();
            lamp.enabled = false;
        }

        void Start() => flares = FindObjectsByType<RoadFlare>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        void Update()
        {
            if (tuning == null) return;
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = tuning.flareLightRetarget;
                current = Nearest();
            }
            if (current == null || !current.IsLit)
            {
                if (lamp.enabled) lamp.enabled = false;
                return;
            }
            transform.position = current.transform.position + Vector3.up * tuning.flareLightHeight;
            float flicker = 1f + tuning.flareFlicker * Mathf.Sin(Time.time * tuning.flareFlickerHz * Mathf.PI * 2f);
            lamp.intensity = tuning.flareLightIntensity * flicker;
            lamp.range = tuning.flareLightRange;
            if (!lamp.enabled) lamp.enabled = true;
        }

        RoadFlare Nearest()
        {
            var cam = Camera.main;
            if (cam == null || flares == null) return null;
            Vector3 eye = cam.transform.position;
            RoadFlare best = null;
            float bestSq = float.MaxValue;
            for (int i = 0; i < flares.Length; i++)
            {
                var f = flares[i];
                if (f == null || !f.IsLit) continue;
                float d = (f.transform.position - eye).sqrMagnitude;
                if (d < bestSq) { bestSq = d; best = f; }
            }
            return best;
        }
    }
}
