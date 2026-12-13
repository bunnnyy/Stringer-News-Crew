using Stringer.Cops;
using UnityEngine;
using UnityEngine.UI;

namespace Stringer.UI
{
    /// <summary>
    /// The Heat side of "B - Side rails" (mockups/approved/p1-viewfinder-2.png), shown in third person and in the
    /// viewfinder: HEAT label, rail filling blue to red, WARNING / KICKED OFF / TAPE TAKEN at the thresholds (a
    /// crossed one turns red and larger), the Cop ETA siren box, the cop's bark and the kick-off fade.
    /// Built once from code; updates use cached strings.
    /// </summary>
    public class HeatHud : MonoBehaviour
    {
        [SerializeField] CopDirector director;
        [SerializeField] Font pixelFont;
        [Tooltip("Vertical blue-to-red gradient for the rail fill.")]
        [SerializeField] Sprite gradient;

        static readonly Color Paper = new Color32(0xE6, 0xE0, 0xD2, 0xFF), FogLight = new Color32(0x8A, 0x90, 0x9B, 0xFF),
            RecRed = new Color32(0xE0, 0x31, 0x2B, 0xFF), CopRed = new Color32(0xC8, 0x38, 0x3A, 0xFF),
            CopBlue = new Color32(0x3F, 0x72, 0xC9, 0xFF), Box = new Color(11f / 255f, 13f / 255f, 18f / 255f, 0.85f);

        const float RailLeft = 120f, RailTop = 330f, RailHeight = 420f, RailWidth = 32f;
        static readonly string[] Words = { "WARNING", "KICKED OFF", "TAPE TAKEN" };
        static string[] seconds;

        GameObject root, siren;
        Image fill, fade;
        Text[] words;
        Text eta, bark;
        bool built;

        void Awake() => EnsureBuilt();

        public void EnsureBuilt()
        {
            if (built) return;
            built = true;
            if (seconds == null)
            {
                seconds = new string[100];
                for (int i = 0; i < 100; i++) seconds[i] = "Cop ETA 0:" + i.ToString("00");
            }
            Build();
        }

        void LateUpdate() => Refresh();

        public void Refresh()
        {
            if (director == null || director.Settings == null) return;
            var s = director.Settings;
            float heat = director.Heat;
            fill.fillAmount = heat / s.Max;
            for (int i = 0; i < 3; i++)
            {
                float mark = i == 0 ? s.Warning : i == 1 ? s.KickedOff : s.Confiscated; // no per-frame array
                bool crossed = heat >= mark;
                words[i].color = crossed ? RecRed : FogLight;
                words[i].fontSize = crossed ? 18 : 14;
            }

            bool showEta = director.EtaVisible;
            if (siren.activeSelf != showEta) siren.SetActive(showEta);
            if (showEta) eta.text = seconds[Mathf.Clamp(Mathf.CeilToInt(director.EtaSeconds), 0, 99)];

            bool showBark = director.BarkVisible && PlaceBark();
            bark.enabled = showBark;
            var c = fade.color;
            c.a = director.Fade;
            fade.color = c;
        }

        /// <summary>Keeps the bark over the cop's head on screen; false when the cop is behind the camera.</summary>
        bool PlaceBark()
        {
            var canvas = GetComponent<Canvas>();
            var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? Camera.main : canvas.worldCamera;
            if (cam == null) return false;
            Vector3 screen = cam.WorldToScreenPoint(director.BarkAnchor);
            if (screen.z <= 0f) return false;
            var uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : cam;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)root.transform, screen, uiCam, out Vector2 local))
                return false;
            bark.rectTransform.anchoredPosition = local;
            return true;
        }

        // ---------- building (1920x1080 layout, scaled by the canvas) ----------

        void Build()
        {
            root = new GameObject("Heat", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            var rt = (RectTransform)root.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            Label("Heat Label", 18, new Vector2(RailLeft, -292f), Paper, "HEAT", root.transform);
            Block("Rail Frame", new Vector2(RailLeft - 4f, -RailTop + 4f), new Vector2(RailWidth + 8f, RailHeight + 8f), FogLight, root.transform);
            Block("Rail", new Vector2(RailLeft, -RailTop), new Vector2(RailWidth, RailHeight), Color.black, root.transform);
            fill = Block("Rail Fill", new Vector2(RailLeft, -RailTop), new Vector2(RailWidth, RailHeight), Color.white, root.transform);
            fill.sprite = gradient;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Vertical;
            fill.fillOrigin = (int)Image.OriginVertical.Bottom;
            fill.fillAmount = 0f;

            float[] at = { 0.25f, 0.5f, 0.8f }; // spec defaults; the tuning asset wins when present
            if (director != null && director.Tuning != null)
            {
                at[0] = director.Tuning.warning / 100f;
                at[1] = director.Tuning.kickedOff / 100f;
                at[2] = director.Tuning.confiscated / 100f;
            }
            words = new Text[3];
            for (int i = 0; i < 3; i++)
            {
                float y = RailTop + RailHeight - at[i] * RailHeight;
                Block("Mark", new Vector2(RailLeft - 6f, -y + 2f), new Vector2(RailWidth + 12f, 4f), Paper, root.transform);
                words[i] = Label(Words[i], 14, new Vector2(172f, -y + 7f), FogLight, Words[i], root.transform);
            }

            siren = new GameObject("Cop ETA", typeof(RectTransform));
            siren.transform.SetParent(root.transform, false);
            Block("Border Red", new Vector2(RailLeft, -196f), new Vector2(340f, 52f), CopRed, siren.transform);
            Block("Border Blue Right", new Vector2(RailLeft + 336f, -196f), new Vector2(4f, 52f), CopBlue, siren.transform);
            Block("Border Blue Bottom", new Vector2(RailLeft, -244f), new Vector2(340f, 4f), CopBlue, siren.transform);
            Block("Box", new Vector2(RailLeft + 4f, -200f), new Vector2(332f, 44f), Box, siren.transform);
            Block("Dome Red", new Vector2(RailLeft + 18f, -212f), new Vector2(14f, 20f), CopRed, siren.transform);
            Block("Dome Blue", new Vector2(RailLeft + 32f, -212f), new Vector2(14f, 20f), CopBlue, siren.transform);
            Block("Dome Base", new Vector2(RailLeft + 18f, -232f), new Vector2(28f, 4f), FogLight, siren.transform);
            eta = Label("Eta", 22, new Vector2(RailLeft + 58f, -210f), Paper, "Cop ETA 0:15", siren.transform);
            eta.GetComponent<Shadow>().enabled = false;
            siren.SetActive(false);

            bark = Label("Bark", 22, new Vector2(700f, -640f), Color.white, "\"Hey. Back off.\"", root.transform);
            var brt = bark.rectTransform;
            brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.pivot = new Vector2(0.5f, 0f);
            bark.alignment = TextAnchor.LowerCenter;
            bark.enabled = false;

            fade = Block("Fade", Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f), root.transform);
            var frt = fade.rectTransform;
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = Vector2.one;
            frt.offsetMin = frt.offsetMax = Vector2.zero;
        }

        Text Label(string name, int size, Vector2 topLeft, Color colour, string text, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeft;
            rt.sizeDelta = new Vector2(text.Length * size + 40f, size * 2f);
            var t = go.AddComponent<Text>();
            t.font = pixelFont;
            t.fontSize = size;
            t.color = colour;
            t.text = text;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        static Image Block(string name, Vector2 topLeft, Vector2 size, Color colour, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeft;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = colour;
            img.raycastTarget = false;
            return img;
        }
    }
}
