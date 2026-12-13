using Stringer.Recording;
using Stringer.TakeLoop;
using UnityEngine;
using UnityEngine.UI;

namespace Stringer.UI
{
    /// <summary>
    /// During a take: the opening line, the take clock top-centre (third person; the viewfinder shows its own),
    /// "WRAP IT UP" while Tab is held, and the Esc pause menu (Resume, Restart, Pixel scale, Quit).
    /// Changing text comes from cached strings.
    /// </summary>
    public class TakeHud : MonoBehaviour
    {
        [SerializeField] TakeDirector director;
        [SerializeField] Camcorder camcorder;
        [SerializeField] Font pixelFont, termFont;

        static readonly Color Paper = new Color32(0xE6, 0xE0, 0xD2, 0xFF), FogLight = new Color32(0x8A, 0x90, 0x9B, 0xFF),
            Sodium = new Color32(0xF0, 0x96, 0x2F, 0xFF), Panel = new Color(11f / 255f, 13f / 255f, 18f / 255f, 0.92f);

        static string[] clocks;
        Text intro, clock, wrap;
        GameObject menu;
        int lastSecond = -1;

        void Awake()
        {
            if (clocks == null)
            {
                clocks = new string[3600];
                for (int i = 0; i < clocks.Length; i++) clocks[i] = "TAKE " + (i / 60) + ":" + (i % 60).ToString("00");
            }
            intro = Label(director != null ? director.Tuning.introLine : "", termFont, 44, new Vector2(0.5f, 0f), new Vector2(0f, 220f), Paper);
            clock = Label("TAKE 0:00", pixelFont, 20, new Vector2(0.5f, 1f), new Vector2(0f, -100f), FogLight);
            wrap = Label("WRAP IT UP", pixelFont, 24, new Vector2(0.5f, 0.5f), new Vector2(0f, -120f), Sodium);
            BuildMenu();
        }

        void LateUpdate()
        {
            if (director == null) return;
            bool results = director.State == TakeState.Results;
            bool raised = camcorder != null && camcorder.Raised;
            intro.enabled = director.IntroVisible;
            clock.enabled = !results && !raised;
            int s = Mathf.Clamp((int)director.TakeTime, 0, clocks.Length - 1);
            if (s != lastSecond) { lastSecond = s; clock.text = clocks[s]; }
            wrap.enabled = !results && director.WrapProgress > 0f;
            if (menu.activeSelf != director.Paused) menu.SetActive(director.Paused);
        }

        void BuildMenu()
        {
            menu = new GameObject("Pause Menu", typeof(RectTransform));
            menu.transform.SetParent(transform, false);
            var rt = (RectTransform)menu.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(560f, 420f);
            menu.AddComponent<Image>().color = Panel;
            Label("PAUSED", pixelFont, 28, new Vector2(0.5f, 1f), new Vector2(0f, -40f), Sodium, menu.transform);
            Button("RESUME", -110f, () => director.SetPaused(false));
            Button("RESTART", -180f, () => director.Restart());
            Button("PIXEL SCALE", -250f, () => director.CyclePixelScale());
            Button("QUIT", -320f, () => director.Quit());
            menu.SetActive(false);
        }

        void Button(string text, float y, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(text, typeof(RectTransform));
            go.transform.SetParent(menu.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.sizeDelta = new Vector2(400f, 52f);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.31f, 0.34f, 0.39f, 0.9f);
            var b = go.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(onClick);
            Label(text, pixelFont, 20, new Vector2(0.5f, 0.5f), Vector2.zero, Paper, go.transform).raycastTarget = false;
        }

        Text Label(string text, Font font, int size, Vector2 anchor, Vector2 pos, Color colour, Transform parent = null)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(parent != null ? parent : transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, anchor.y);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(1400f, size * 2f);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = colour;
            t.text = text;
            t.raycastTarget = false;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(4f, -4f);
            return t;
        }
    }
}
