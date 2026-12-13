using System.Collections.Generic;
using System.Globalization;
using Stringer.Rules;
using Stringer.TakeLoop;
using UnityEngine;
using UnityEngine.UI;

namespace Stringer.UI
{
    /// <summary>
    /// Results, the director's pick "B - Freeze frame" (mockups/approved/p1-results-2.png), laid out at 1920x1080:
    /// the best clip's still (darkened at the edges) or a VHS blue "NO TAPE" screen, the big letter and deadpan line,
    /// the "WHY THIS CLIP" panel, clip tiles and PEAK HEAT. Built once when the take ends.
    /// </summary>
    public class ResultsScreen : MonoBehaviour
    {
        [SerializeField] TakeDirector director;
        [SerializeField] Font pixelFont, termFont;
        [SerializeField] Sprite frameSprite, heatGradient;
        [SerializeField] Texture2D dimSides, dimBottom, scanlines;

        static readonly Color Paper = new Color32(0xE6, 0xE0, 0xD2, 0xFF), Fog = new Color32(0x4F, 0x56, 0x63, 0xFF),
            FogLight = new Color32(0x8A, 0x90, 0x9B, 0xFF), Sodium = new Color32(0xF0, 0x96, 0x2F, 0xFF),
            Rec = new Color32(0xE0, 0x31, 0x2B, 0xFF), CopBlue = new Color32(0x3F, 0x72, 0xC9, 0xFF),
            Good = new Color32(0x8F, 0xBF, 0x5A, 0xFF), Tragedy = new Color32(0xB9, 0xB2, 0xA4, 0xFF),
            Absurd = new Color32(0xC5, 0x8A, 0xD9, 0xFF), Panel = new Color(11f / 255f, 13f / 255f, 18f / 255f, 0.85f),
            Blue = new Color32(0x1F, 0x3A, 0x8F, 0xFF);

        GameObject root;
        bool shown;

        void LateUpdate()
        {
            if (director == null) return;
            if (!shown && director.Summary != null) Show(director.Summary);
        }

        public void Show(TakeSummary s)
        {
            shown = true;
            if (root != null) Destroy(root);
            root = new GameObject("Results", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            Stretch((RectTransform)root.transform);

            bool noTape = s.End == TakeEnd.TapeConfiscated || s.Clips.Count == 0 || s.Still == null;
            if (noTape) Fill(Blue);
            else
            {
                var still = Full("Still").AddComponent<RawImage>();
                still.texture = s.Still;
                Raw("Dim Sides", dimSides);
                Raw("Dim Bottom", dimBottom);
            }
            var scan = Raw("Scanlines", scanlines);
            scan.uvRect = new Rect(0f, 0f, 1f, 1080f / 6f);

            Label(noTape ? "NO TAPE" : "PAUSE ||", pixelFont, 28, TextAnchor.UpperLeft, 120f, 96f, 900f, Paper);
            if (!noTape)
                Label($"CLIP {s.StillClip} {Timecode(s.StillTape)}", pixelFont, 28, TextAnchor.UpperRight, 1800f, 96f, 900f, Paper);
            string head = s.End == TakeEnd.Wrapped ? $"WRAPPED AT {Clock(s.EndedAt)}"
                : s.End == TakeEnd.SceneCleared ? "SCENE CLEARED AT 5:00"
                : $"<color=#E0312B>TAPE CONFISCATED</color> AT {Clock(s.EndedAt)}";
            var h = Label(head, pixelFont, 20, TextAnchor.UpperCenter, 960f, 100f, 1200f, FogLight);
            h.supportRichText = true;

            bool hasClips = s.Clips.Count > 0;
            var best = hasClips ? s.Clips[s.Best] : null;
            Grade letter = hasClips ? best.Letter : Grade.F;
            if (hasClips) Label($"BEST CLIP #{s.Best + 1}", pixelFont, 24, TextAnchor.UpperLeft, 120f, 190f, 700f, Sodium);
            var big = Label(letter.ToString(), pixelFont, 300, TextAnchor.UpperLeft, 100f, 240f, 600f, letter == Grade.F ? Rec : Sodium);
            big.GetComponent<Shadow>().effectDistance = new Vector2(12f, -12f);
            var line = Label("\"" + s.Line + "\"", termFont, 44, TextAnchor.UpperLeft, 120f, 600f, 560f, Paper);
            line.horizontalOverflow = HorizontalWrapMode.Wrap;

            WhyPanel(s, best);
            Tiles(s);
            Hint();
        }

        void WhyPanel(TakeSummary s, ClipBreakdown b)
        {
            const float x = 1800f - 540f, y = 170f, w = 540f;
            float hgt = 572f;
            Box("Why", x, y, w, hgt, Fog);
            Label("WHY THIS CLIP", pixelFont, 28, TextAnchor.UpperLeft, x + 32f, y + 32f, w, Sodium);
            float row = y + 84f;
            Bar("SIZE", null, b != null ? b.Size : 0f, x, ref row);
            Bar("CENTRE", null, b != null ? b.Centre : 0f, x, ref row);
            Bar("STEADINESS", null, b != null ? b.Steadiness : 0f, x, ref row);
            Bar("LIGHT", null, b != null ? b.Light : 0f, x, ref row);
            Bar("FRESHNESS", s.CopsOnSceneAtBest ? "COPS ON SCENE" : "GOLDEN MINUTES", b != null ? b.Freshness : 0f, x, ref row);
            int combos = b != null ? b.ComboCount : 0;
            KeyValue("COMBOS", combos > 0 ? $"FAMILY TRAGEDY x{combos}" : "NONE", x + 32f, row);
            KeyValue("SCORE", (b != null ? b.Score : 0f).ToString("0.0", CultureInfo.InvariantCulture), x + 32f, row + 34f);
            float tx = x + 32f, ty = row + 76f;
            if (b != null)
            {
                for (int c = 0; c < 5; c++)
                    if (((int)b.Categories & (1 << c)) != 0) Tag(CategoryName(c), CategoryColour(c), ref tx, ty);
                if ((b.Penalties & SampleFlags.Shaky) != 0) Tag("SHAKY", Rec, ref tx, ty);
                if ((b.Penalties & SampleFlags.Dark) != 0) Tag("DARK", Rec, ref tx, ty);
                if ((b.Penalties & SampleFlags.Obstructed) != 0) Tag("OBSTRUCTED", Rec, ref tx, ty);
                if ((b.Penalties & SampleFlags.FactCheck) != 0) Tag("FACT-CHECK", Rec, ref tx, ty);
                if (b.Confiscated) { tx = x + 32f; Tag(ClipBreakdown.ConfiscatedTag.ToUpperInvariant(), Rec, ref tx, ty + 52f); }
            }
        }

        void Bar(string label, string extra, float value, float x, ref float y)
        {
            Label(extra == null ? label : $"{label} <color=#E6E0D2>{extra}</color>", pixelFont, 16, TextAnchor.UpperLeft, x + 32f, y, 470f, FogLight).supportRichText = true;
            Label($"{Mathf.RoundToInt(value * 100f)}%", pixelFont, 18, TextAnchor.UpperRight, x + 508f, y, 200f, Paper);
            Rect("Meter Frame", x + 32f, y + 26f, 476f, 20f, FogLight);
            Rect("Meter", x + 36f, y + 30f, 468f, 12f, Color.black);
            Rect("Meter Fill", x + 36f, y + 30f, 468f * Mathf.Clamp01(value), 12f, Sodium);
            y += 71f;
        }

        void KeyValue(string key, string value, float x, float y) =>
            Label($"{key} <color=#E6E0D2>{value}</color>", pixelFont, 16, TextAnchor.UpperLeft, x, y, 470f, FogLight).supportRichText = true;

        void Tag(string text, Color colour, ref float x, float y)
        {
            float w = text.Length * 16f + 28f;
            var frame = Rect("Tag", x, y, w, 44f, colour);
            frame.sprite = frameSprite;
            frame.type = Image.Type.Sliced;
            var t = Label(text, pixelFont, 16, TextAnchor.MiddleCenter, x + w / 2f, y + 22f, w, colour);
            t.GetComponent<Shadow>().enabled = false;
            x += w + 8f;
        }

        void Tiles(TakeSummary s)
        {
            // The 6 best clips, shown in clip order.
            var order = new List<int>();
            for (int i = 0; i < s.Clips.Count; i++) order.Add(i);
            order.Sort((a, b) => s.Clips[b].Score.CompareTo(s.Clips[a].Score));
            if (order.Count > 6) order.RemoveRange(6, order.Count - 6);
            order.Sort();

            float x = 120f, y = 830f;
            foreach (int i in order)
            {
                bool top = i == s.Best;
                var c = s.Clips[i];
                Box("Tile", x, y, 230f, 116f, top ? Sodium : Fog);
                Label($"CLIP {i + 1}  {Clock(s.ClipSeconds[i])}", pixelFont, 14, TextAnchor.UpperLeft, x + 22f, y + 22f, 220f, top ? Sodium : FogLight);
                Label(c.Letter.ToString(), pixelFont, 40, TextAnchor.UpperLeft, x + 22f, y + 52f, 100f, top ? Sodium : Paper);
                Label(c.Score.ToString("0.0", CultureInfo.InvariantCulture), pixelFont, 18, TextAnchor.UpperRight, x + 208f, y + 72f, 120f, Paper);
                x += 250f;
            }

            Box("Peak Heat", x, y, 440f, 116f, Fog);
            Label("PEAK HEAT", pixelFont, 14, TextAnchor.UpperLeft, x + 22f, y + 22f, 300f, FogLight);
            string step = s.PeakHeat >= s.Confiscated ? "TAPE TAKEN" : s.PeakHeat >= s.KickedOff ? "KICKED OFF"
                : s.PeakHeat >= s.Warning ? "WARNING" : "NONE";
            Label($"{Mathf.RoundToInt(s.PeakHeat)} - {step}", pixelFont, 18, TextAnchor.UpperLeft, x + 22f, y + 46f, 400f,
                s.PeakHeat >= s.Confiscated ? Rec : Paper);
            Rect("Heat Frame", x + 22f, y + 78f, 396f, 24f, FogLight);
            Rect("Heat Back", x + 26f, y + 82f, 388f, 16f, Color.black);
            var fill = Rect("Heat Fill", x + 26f, y + 82f, 388f, 16f, Color.white);
            fill.sprite = heatGradient;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = Mathf.Clamp01(s.PeakHeat / 100f);
            foreach (float m in new[] { s.Warning, s.KickedOff, s.Confiscated })
                Rect("Mark", x + 26f + 388f * m / 100f - 2f, y + 74f, 4f, 32f, Paper);
        }

        void Hint()
        {
            Key("R", 1336f, 1012f);
            Label("GO AGAIN", pixelFont, 18, TextAnchor.UpperLeft, 1388f, 1020f, 300f, FogLight);
            Key("ESC", 1622f, 1012f);
            Label("PAUSE", pixelFont, 18, TextAnchor.UpperLeft, 1710f, 1020f, 300f, FogLight);
        }

        void Key(string k, float x, float y)
        {
            float w = k.Length * 18f + 24f;
            var f = Rect("Key", x, y, w, 34f, FogLight);
            f.sprite = frameSprite;
            f.type = Image.Type.Sliced;
            var t = Label(k, pixelFont, 18, TextAnchor.MiddleCenter, x + w / 2f, y + 17f, w, Paper);
            t.GetComponent<Shadow>().enabled = false;
        }

        // ---------- helpers (positions are top-left in a 1920x1080 frame) ----------

        static string Clock(float seconds)
        {
            int t = Mathf.Max(0, (int)seconds);
            return $"{t / 60}:{t % 60:00}";
        }

        static string Timecode(float seconds)
        {
            int t = Mathf.Max(0, (int)seconds);
            int f = (int)((seconds - t) * 25f) % 25;
            return $"{t / 3600:00}:{t / 60 % 60:00}:{t % 60:00}:{f:00}";
        }

        static string CategoryName(int c) => c == 0 ? "TRAGEDY" : c == 1 ? "SPECTACLE" : c == 2 ? "CRIME" : c == 3 ? "HUMAN" : "ABSURD";
        static Color CategoryColour(int c) => c == 0 ? Tragedy : c == 1 ? Sodium : c == 2 ? CopBlue : c == 3 ? Good : Absurd;

        void Box(string name, float x, float y, float w, float h, Color border)
        {
            Rect(name + " Back", x, y, w, h, Panel);
            var f = Rect(name + " Border", x, y, w, h, border);
            f.sprite = frameSprite;
            f.type = Image.Type.Sliced;
        }

        Image Rect(string name, float x, float y, float w, float h, Color colour)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            var img = go.AddComponent<Image>();
            img.color = colour;
            img.raycastTarget = false;
            return img;
        }

        Text Label(string text, Font font, int size, TextAnchor align, float x, float y, float width, Color colour)
        {
            var go = new GameObject("Text", typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = align == TextAnchor.UpperRight ? new Vector2(1f, 1f)
                : align == TextAnchor.UpperCenter ? new Vector2(0.5f, 1f)
                : align == TextAnchor.MiddleCenter ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(width, size * 3f);
            var t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.color = colour;
            t.text = text;
            t.raycastTarget = false;
            t.supportRichText = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(4f, -4f);
            return t;
        }

        GameObject Full(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            Stretch((RectTransform)go.transform);
            return go;
        }

        void Fill(Color c) => Full("Blue Screen").AddComponent<Image>().color = c;

        RawImage Raw(string name, Texture tex)
        {
            var img = Full(name).AddComponent<RawImage>();
            img.texture = tex;
            img.raycastTarget = false;
            return img;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
