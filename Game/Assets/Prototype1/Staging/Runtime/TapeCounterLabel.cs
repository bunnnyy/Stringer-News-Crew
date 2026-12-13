using UnityEngine;
using UnityEngine.UI;

namespace Stringer.Staging
{
    /// <summary>"TAPE n" under the centre dot. Strings are made once, so showing a count never allocates.</summary>
    public class TapeCounterLabel : MonoBehaviour
    {
        [SerializeField] Text text;

        const int MaxShown = 50;
        string[] labels;

        public void Show(int stripsLeft)
        {
            if (text == null) return;
            if (labels == null)
            {
                labels = new string[MaxShown + 1];
                for (int i = 0; i <= MaxShown; i++) labels[i] = "TAPE " + i;
            }
            text.text = labels[Mathf.Clamp(stripsLeft, 0, MaxShown)];
        }
    }
}
