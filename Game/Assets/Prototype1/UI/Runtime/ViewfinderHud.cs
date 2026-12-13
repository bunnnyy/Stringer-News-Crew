using Stringer.Recording;
using Stringer.Rules;
using UnityEngine;
using UnityEngine.UI;

namespace Stringer.UI
{
    /// <summary>
    /// The VHS viewfinder, layout "B - Side rails" (mockups/approved/p1-viewfinder-2.png), drawn at 1920x1080 and
    /// scaled. Built once from code at start; every update writes cached strings and sizes, so nothing allocates
    /// per frame. Shown only while the camcorder is raised. The Heat rail and siren box (left side) are p1-cop-heat's.
    /// </summary>
    public class ViewfinderHud : MonoBehaviour
    {
        [SerializeField] Camcorder camcorder;
        [SerializeField] Font pixelFont;
        [Tooltip("A 12x12 hollow square with a 4 px border (9-sliced) for tag frames.")]
        [SerializeField] Sprite frameSprite;
        [SerializeField] Sprite circleSprite;
        [SerializeField] Texture2D scanlines;
        [SerializeField] Texture2D noise;

        // Kit palette (mockups/_kit/kit.css)
        static readonly Color Paper = new Color32(0xE6, 0xE0, 0xD2, 0xFF), FogLight = new Color32(0x8A, 0x90, 0x9B, 0xFF),
            Sodium = new Color32(0xF0, 0x96, 0x2F, 0xFF), RecRed = new Color32(0xE0, 0x31, 0x2B, 0xFF),
            CopBlue = new Color32(0x3F, 0x72, 0xC9, 0xFF), Good = new Color32(0x8F, 0xBF, 0x5A, 0xFF),
            Tragedy = new Color32(0xB9, 0xB2, 0xA4, 0xFF), Absurd = new Color32(0xC5, 0x8A, 0xD9, 0xFF);

        const float RailTop = 330f, RailHeight = 420f, RailRight = 120f, RailWidth = 32f;

        static string[] pairs, singles;
        static readonly string[] LetterText = { "F", "D", "C", "B", "A", "S" };
        static readonly string[] TagNames = { "TRAGEDY", "SPECTACLE", "CRIME", "HUMAN", "ABSURD", "SHAKY", "DARK", "OBSTRUCTED", "FACT-CHECK" };

        GameObject root;
        Image recDot;
        Text recText, gradeLetter, popup;
        Text[] timecode, take, tape;
        RectTransform fill;
        Text[] ladder;
        RectTransform[] tags;
        RawImage noiseImage;
        int lastTagMask = -1, lastPops;
        float popupTimer;
        bool built;

        void Awake() => EnsureBuilt();

        public void EnsureBuilt()
        {
            if (built) return;
            built = true;
            if (pairs == null)
            {
                pairs = new string[100];
                singles = new string[100];
                for (int i = 0; i < 100; i++) { pairs[i] = i.ToString("00"); singles[i] = i.ToString(); }
            }
            Build();
            root.SetActive(false);
        }

        void LateUpdate()
        {
            if (camcorder == null) return;
            bool raised = camcorder.Raised;
            if (root.activeSelf != raised) root.SetActive(raised);
            if (raised) Refresh(Time.deltaTime);
        }

        /// <summary>Show the viewfinder now with the camcorder's current state (also for editor screenshots).</summary>
        public void Refresh(float dt)
        {
            var t = camcorder.Tuning;
            bool rec = camcorder.Recording;
            recDot.enabled = rec;
            recText.text = rec ? "REC" : "STBY";

            SetTime(timecode, camcorder.TapeUsed, true);
            SetTime(take, camcorder.TakeTime, false);
            SetTime(tape, camcorder.TapeLeft, false);

            var meter = camcorder.Meter;
            float score = meter.Score;
            int letter = (int)meter.Letter;
            gradeLetter.text = LetterText[letter];
            float h = Mathf.Clamp01(score / t.railTopScore) * RailHeight;
            fill.sizeDelta = new Vector2(RailWidth, h);
            for (int i = 0; i < ladder.Length; i++) ladder[i].color = i == letter ? Sodium : FogLight;

            int mask = (int)camcorder.LiveCategories | ((int)camcorder.LivePenalties << 5);
            if (mask != lastTagMask) { lastTagMask = mask; LayoutTags(mask); }

            if (camcorder.ComboPops != lastPops)
            {
                lastPops = camcorder.ComboPops;
                popupTimer = t.comboPopupSeconds;
                popup.rectTransform.anchoredPosition = new Vector2(-(RailRight + RailWidth + 84f), -(RailTop + RailHeight - h) + 24f);
            }
            if (popupTimer > 0f) popupTimer -= dt;
            var pc = popup.color;
            pc.a = popupTimer > 0f ? Mathf.Clamp01(popupTimer / (t.comboPopupSeconds * 0.4f)) : 0f;
            popup.color = pc;

            float light = camcorder.ViewLight;
            noiseImage.color = new Color(1f, 1f, 1f, Mathf.Lerp(t.noiseMax, t.noiseMin, light));
            noiseImage.uvRect = new Rect(Random.value, Random.value, 1920f / 1024f, 1080f / 1024f); // one noise texel = 4 screen px
        }

        /// <summary>Show the combo pop-up now (editor screenshots).</summary>
        public void ShowComboPopup()
        {
            popupTimer = camcorder.Tuning.comboPopupSeconds;
            lastPops = camcorder.ComboPops + 1;
            float h = Mathf.Clamp01(camcorder.Meter.Score / camcorder.Tuning.railTopScore) * RailHeight;
            popup.rectTransform.anchoredPosition = new Vector2(-(RailRight + RailWidth + 84f), -(RailTop + RailHeight - h) + 24f);
            popup.color = Sodium;
        }

        static void SetTime(Text[] parts, float seconds, bool frames)
        {
            int total = Mathf.Max(0, (int)seconds);
            if (frames)
            {
                parts[0].text = pairs[Mathf.Min(99, total / 3600)];
                parts[1].text = pairs[total / 60 % 60];
                parts[2].text = pairs[total % 60];
                parts[3].text = pairs[(int)((seconds - total) * 25f) % 25];
            }
            else
            {
                parts[0].text = singles[Mathf.Min(99, total / 60)];
                parts[1].text = pairs[total % 60];
            }
        }

        void LayoutTags(int mask)
        {
            float y = 784f;
            for (int i = 0; i < tags.Length; i++)
            {
                bool on = (mask & (1 << i)) != 0;
                tags[i].gameObject.SetActive(on);
                if (!on) continue;
                tags[i].anchoredPosition = new Vector2(-RailRight, -y);
                y += 52f;
            }
        }

        // ---------- building ----------

        void Build()
        {
            root = new GameObject("Viewfinder", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            Stretch((RectTransform)root.transform);

            // Picture effects first, then the readouts on top.
            var scan = Raw("Scanlines", scanlines, new Color(1f, 1f, 1f, 1f));
            scan.uvRect = new Rect(0f, 0f, 1f, 1080f / 6f);
            noiseImage = Raw("Noise", noise, new Color(1f, 1f, 1f, 0.1f));

            // Corner brackets at a 64 px inset, 120 x 4 px arms.
            for (int corner = 0; corner < 4; corner++)
            {
                bool right = (corner & 1) != 0, bottom = (corner & 2) != 0;
                var anchor = new Vector2(right ? 1f : 0f, bottom ? 0f : 1f);
                var dir = new Vector2(right ? -1f : 1f, bottom ? 1f : -1f);
                Block("Bracket", anchor, new Vector2(64f, 64f) * dir, new Vector2(120f, 4f), anchor, new Color(Paper.r, Paper.g, Paper.b, 0.8f));
                Block("Bracket", anchor, new Vector2(64f, 64f) * dir, new Vector2(4f, 120f), anchor, new Color(Paper.r, Paper.g, Paper.b, 0.8f));
            }
            // Faint centre +.
            var half = new Color(Paper.r, Paper.g, Paper.b, 0.5f);
            Block("Centre", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40f, 4f), new Vector2(0.5f, 0.5f), half);
            Block("Centre", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4f, 40f), new Vector2(0.5f, 0.5f), half);

            // REC top-left.
            recDot = Block("Rec Dot", new Vector2(0f, 1f), new Vector2(120f, -102f), new Vector2(22f, 22f), new Vector2(0f, 1f), RecRed);
            recDot.sprite = circleSprite;
            recText = Label("Rec", 28, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(156f, -96f), Paper, "REC");

            // Clip timecode top-right: HH:MM:SS:FF, 28 px cells (monospace).
            timecode = Cells("Timecode", 28, new Vector2(1f, 1f), new Vector2(-120f, -96f), Paper, "00:00:00:00", new[] { 0, 3, 6, 9 }, new[] { 2, 2, 2, 2 });
            // Take clock top-centre.
            take = Cells("Take", 20, new Vector2(0.5f, 1f), new Vector2(0f, -100f), FogLight, "TAKE 0:00", new[] { 5, 7 }, new[] { 1, 2 });
            // Tape bottom-left, battery bottom-right.
            tape = Cells("Tape", 20, new Vector2(0f, 0f), new Vector2(120f, 116f), Paper, "TAPE 3:00", new[] { 5, 7 }, new[] { 1, 2 });
            Label("Batt", 20, TextAnchor.LowerRight, new Vector2(1f, 0f), new Vector2(-224f, 96f), Paper, "BATT");
            for (int i = 0; i < 4; i++)
                Block("Batt Cell", new Vector2(1f, 0f), new Vector2(-120f - (3 - i) * 22f, 98f), new Vector2(14f, 18f), new Vector2(1f, 0f), Paper);

            // Shot rail on the right: letter, SHOT, bar, ladder, tags.
            gradeLetter = Label("Grade", 96, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(-RailRight, -200f), Sodium, "F");
            Label("Shot", 14, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(-RailRight, -306f), FogLight, "SHOT");
            Block("Rail Frame", new Vector2(1f, 1f), new Vector2(-RailRight + 4f, -RailTop + 4f), new Vector2(RailWidth + 8f, RailHeight + 8f), new Vector2(1f, 1f), FogLight);
            Block("Rail", new Vector2(1f, 1f), new Vector2(-RailRight, -RailTop), new Vector2(RailWidth, RailHeight), new Vector2(1f, 1f), Color.black);
            fill = Block("Rail Fill", new Vector2(1f, 1f), new Vector2(-RailRight, -(RailTop + RailHeight)), new Vector2(RailWidth, 0f), new Vector2(1f, 0f), Sodium).rectTransform;

            var t = camcorder != null ? camcorder.Tuning : null;
            var s = camcorder != null && camcorder.Settings != null ? camcorder.Settings : new GradingSettings();
            float top = t != null ? t.railTopScore : 30f;
            float[] marks = { 0.9f, s.LetterD, s.LetterC, s.LetterB, s.LetterA, s.LetterS }; // F sits near the bottom
            ladder = new Text[6];
            for (int i = 0; i < 6; i++)
            {
                float y = RailTop + RailHeight - marks[i] / top * RailHeight;
                ladder[i] = Label("Ladder " + LetterText[i], 16, TextAnchor.MiddleRight, new Vector2(1f, 1f), new Vector2(-176f, -y), FogLight, LetterText[i]);
            }

            Color[] tagColours = { Tragedy, Sodium, CopBlue, Good, Absurd, RecRed, RecRed, RecRed, RecRed };
            tags = new RectTransform[TagNames.Length];
            for (int i = 0; i < TagNames.Length; i++)
            {
                var frame = Block("Tag " + TagNames[i], new Vector2(1f, 1f), Vector2.zero, new Vector2(TagNames[i].Length * 16f + 28f, 44f), new Vector2(1f, 1f), tagColours[i]);
                frame.sprite = frameSprite;
                frame.type = Image.Type.Sliced;
                var label = Label("Text", 16, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, tagColours[i], TagNames[i], frame.transform);
                label.GetComponent<Shadow>().enabled = false;
                tags[i] = frame.rectTransform;
                frame.gameObject.SetActive(false);
            }

            popup = Label("Combo Popup", 28, TextAnchor.UpperRight, new Vector2(1f, 1f), Vector2.zero, Sodium, "+FAMILY TRAGEDY\nx1.5");
            popup.lineSpacing = 1.5f;
            popup.color = new Color(Sodium.r, Sodium.g, Sodium.b, 0f);
        }

        Text[] Cells(string name, int size, Vector2 anchor, Vector2 pos, Color colour, string text, int[] digitAt, int[] digitLen)
        {
            // Monospace font: each character is one cell `size` px wide. Fixed parts are one label;
            // each changing part is its own label so updates use cached strings.
            var row = new GameObject(name, typeof(RectTransform));
            row.transform.SetParent(root.transform, false);
            var rt = (RectTransform)row.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(anchor.x, 1f);
            rt.sizeDelta = new Vector2(text.Length * size, size);
            rt.anchoredPosition = pos;
            Label("Fixed", size, TextAnchor.UpperLeft, new Vector2(0f, 1f), Vector2.zero, colour, Blank(text, digitAt), row.transform);
            var parts = new Text[digitAt.Length];
            for (int i = 0; i < digitAt.Length; i++)
                parts[i] = Label("Digits", size, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(digitAt[i] * size, 0f), colour,
                    text.Substring(digitAt[i], digitLen[i]), row.transform);
            return parts;
        }

        static string Blank(string text, int[] digitAt)
        {
            var chars = text.ToCharArray();
            foreach (int i in digitAt)
                for (int k = i; k < chars.Length && char.IsDigit(chars[k]); k++) chars[k] = ' ';
            return new string(chars);
        }

        Text Label(string name, int size, TextAnchor align, Vector2 anchor, Vector2 pos, Color colour, string text, Transform parent = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent != null ? parent : root.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = PivotFor(align);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(Mathf.Max(text.Length, 15) * size, size * 3f);
            var t = go.AddComponent<Text>();
            t.font = pixelFont;
            t.fontSize = size;
            t.alignment = align;
            t.color = colour;
            t.text = text;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(4f, -4f);
            return t;
        }

        Image Block(string name, Vector2 anchor, Vector2 pos, Vector2 size, Vector2 pivot, Color colour)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = colour;
            img.raycastTarget = false;
            return img;
        }

        RawImage Raw(string name, Texture tex, Color colour)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            Stretch((RectTransform)go.transform);
            var img = go.AddComponent<RawImage>();
            img.texture = tex;
            img.color = colour;
            img.raycastTarget = false;
            return img;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        static Vector2 PivotFor(TextAnchor a)
        {
            switch (a)
            {
                case TextAnchor.UpperLeft: return new Vector2(0f, 1f);
                case TextAnchor.UpperRight: return new Vector2(1f, 1f);
                case TextAnchor.LowerRight: return new Vector2(1f, 0f);
                case TextAnchor.LowerLeft: return new Vector2(0f, 0f);
                case TextAnchor.MiddleRight: return new Vector2(1f, 0.5f);
                default: return new Vector2(0.5f, 0.5f);
            }
        }
    }
}
