using UnityEngine;

namespace Stringer.Cops
{
    /// <summary>Red/blue light bar: emissive bars and fake cones swap at the tuning's flash rate. No real lights.</summary>
    public class PoliceCar : MonoBehaviour
    {
        [SerializeField] Renderer redBar, blueBar;
        [SerializeField] Material redOn, blueOn, barOff;
        [SerializeField] GameObject redCone, blueCone;

        public float FlashHz = 2f;
        bool redShowing;

        void Update()
        {
            bool red = Mathf.Repeat(Time.time * FlashHz, 1f) < 0.5f;
            if (red == redShowing) return;
            redShowing = red;
            redBar.sharedMaterial = red ? redOn : barOff;
            blueBar.sharedMaterial = red ? barOff : blueOn;
            redCone.SetActive(red);
            blueCone.SetActive(!red);
        }
    }
}
