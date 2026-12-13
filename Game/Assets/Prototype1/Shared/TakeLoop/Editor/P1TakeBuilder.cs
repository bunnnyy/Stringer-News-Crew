using System.IO;
using Stringer.Cops;
using Stringer.Recording;
using Stringer.Render;
using Stringer.TakeLoop;
using Stringer.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Stringer.EditorTools
{
    /// <summary>
    /// The take loop (spec p1-take-loop): TakeTuning, the director, the in-take HUD and pause menu, the results screen
    /// and an EventSystem for the menu, built into P1_Crash. Last step of BuildAll.P1 before the perf probe.
    /// </summary>
    public static class P1TakeBuilder
    {
        const string TuningDir = "Assets/Prototype1/Shared/Tuning";
        const string TuningPath = TuningDir + "/TakeTuning.asset";
        const string UiGen = "Assets/Prototype1/UI/Generated";
        const string PixelFont = "Assets/Prototype1/UI/Fonts/PressStart2P-Regular.ttf";
        const string TermFont = "Assets/Prototype1/UI/Fonts/VT323-Regular.ttf";
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";
        static readonly string[] Roots = { "Take Director", "Take UI", "EventSystem" };

        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(TuningDir)) AssetDatabase.CreateFolder("Assets/Prototype1/Shared", "Tuning");
            var sides = Gradient("DimSides", 64, 1, (x, y) => SideAlpha(x / 63f), false);
            var bottom = Gradient("DimBottom", 1, 64, (x, y) => y / 63f < 0.24f ? 0.85f * (1f - y / 63f / 0.24f) : 0f, false);
            Gradient("HeatGradientH", 64, 1, (x, y) => 1f, true);
            var heat = AssetDatabase.LoadAssetAtPath<Sprite>($"{UiGen}/HeatGradientH.png");
            var frame = AssetDatabase.LoadAssetAtPath<Sprite>($"{UiGen}/TagFrame.png");
            var scan = AssetDatabase.LoadAssetAtPath<Texture2D>($"{UiGen}/Scanlines.png");
            if (AssetDatabase.LoadAssetAtPath<TakeTuning>(TuningPath) == null)
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<TakeTuning>(), TuningPath);
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var tuning = AssetDatabase.LoadAssetAtPath<TakeTuning>(TuningPath); // after opening: the scene load can drop it
            foreach (var n in Roots) { var old = GameObject.Find(n); if (old != null) Object.DestroyImmediate(old); }

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();

            var director = new GameObject("Take Director").AddComponent<TakeDirector>();
            Set(director, "tuning", tuning);

            var ui = new GameObject("Take UI", typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var canvas = ui.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;
            var scaler = ui.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            ui.AddComponent<GraphicRaycaster>();

            var pixelFont = AssetDatabase.LoadAssetAtPath<Font>(PixelFont);
            var termFont = AssetDatabase.LoadAssetAtPath<Font>(TermFont);
            var hud = Child(ui.transform, "Take HUD").AddComponent<TakeHud>();
            var hso = new SerializedObject(hud);
            hso.FindProperty("director").objectReferenceValue = director;
            hso.FindProperty("camcorder").objectReferenceValue = Object.FindFirstObjectByType<Camcorder>();
            hso.FindProperty("pixelFont").objectReferenceValue = pixelFont;
            hso.FindProperty("termFont").objectReferenceValue = termFont;
            hso.ApplyModifiedPropertiesWithoutUndo();

            var results = Child(ui.transform, "Results Screen").AddComponent<ResultsScreen>();
            var rso = new SerializedObject(results);
            rso.FindProperty("director").objectReferenceValue = director;
            rso.FindProperty("pixelFont").objectReferenceValue = pixelFont;
            rso.FindProperty("termFont").objectReferenceValue = termFont;
            rso.FindProperty("frameSprite").objectReferenceValue = frame;
            rso.FindProperty("heatGradient").objectReferenceValue = heat;
            rso.FindProperty("dimSides").objectReferenceValue = sides;
            rso.FindProperty("dimBottom").objectReferenceValue = bottom;
            rso.FindProperty("scanlines").objectReferenceValue = scan;
            rso.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("P1TakeBuilder: built.");
        }

        /// <summary>
        /// Picture proof: a finished take's results. One clip is recorded (10 samples) at the victim, lit by a flare,
        /// and the take is wrapped at 2:47; the still is that view.
        /// </summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            const int w = 1920, h = 1080;
            var pixel = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = pixel.GetComponent<Camera>();
            pixel.ApplyNow(pixel.Tuning.pixelScale, w, h);
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(6f, true, true);

            var victim = GameObject.Find("Victim").transform;
            var flare = GameObject.Find("Road Flare 1");
            flare.transform.position = victim.position + new Vector3(0.9f, 0.05f, -0.9f);
            var fso = new SerializedObject(flare.GetComponent("RoadFlare"));
            ((Renderer)fso.FindProperty("tip").objectReferenceValue).sharedMaterial = (Material)fso.FindProperty("litMaterial").objectReferenceValue;
            var glow = (Transform)fso.FindProperty("glow").objectReferenceValue;
            glow.gameObject.SetActive(true);
            glow.SetPositionAndRotation(flare.transform.position + Vector3.up * 0.15f, Quaternion.identity);
            var lamp = GameObject.Find("Flare Light").GetComponent<Light>();
            lamp.transform.position = flare.transform.position + Vector3.up * 0.3f;
            lamp.enabled = true;
            Physics.SyncTransforms();

            var eye = victim.position + new Vector3(2.2f, 1.6f, -3.2f);
            camera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(victim.position + new Vector3(-0.8f, 0.3f, 1.2f) - eye));
            camera.cullingMask &= ~(1 << LayerMask.NameToLayer("Player"));
            var cam = Object.FindFirstObjectByType<Camcorder>();
            cam.PreviewForShot(camera, 41.3f, 167f);
            var still = RenderShot.Render(camera, w, h);

            var director = Object.FindFirstObjectByType<TakeDirector>();
            director.PreviewForShot(167f);
            director.EndTake(TakeEnd.Wrapped);
            Time.timeScale = 1f;
            director.Summary.Still = still;
            director.Summary.StillClip = 1; // the preview takes no GPU still, so name its clip by hand
            director.Summary.StillTape = 41.3f;

            var results = Object.FindFirstObjectByType<ResultsScreen>();
            results.Show(director.Summary);
            var shot = HudShot.Over(still, camera, results.GetComponentInParent<Canvas>(), w, h);
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));
            RenderShot.Save(shot, Path.Combine(outDir, "p1-take-loop.png"));
        }

        static float SideAlpha(float t)
        {
            if (t < 0.34f) return Mathf.Lerp(0.8f, 0.1f, t / 0.34f);
            if (t < 0.62f) return 0.1f;
            return Mathf.Lerp(0.1f, 0.8f, (t - 0.62f) / 0.38f);
        }

        static Texture2D Gradient(string name, int w, int h, System.Func<int, int, float> alpha, bool heatColours)
        {
            var path = $"{UiGen}/{name}.png";
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color dark = new Color(5f / 255f, 6f / 255f, 9f / 255f);
            Color blue = new Color32(0x3F, 0x72, 0xC9, 0xFF), red = new Color32(0xC8, 0x38, 0x3A, 0xFF);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = heatColours ? Color.Lerp(blue, red, x / (float)(w - 1)) : dark;
                    c.a = alpha(x, y);
                    tex.SetPixel(x, y, c);
                }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = heatColours ? TextureImporterType.Sprite : TextureImporterType.Default;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static GameObject Child(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return go;
        }

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
