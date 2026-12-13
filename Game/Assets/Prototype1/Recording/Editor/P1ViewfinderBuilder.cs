using System.IO;
using Stringer.Recording;
using Stringer.Render;
using Stringer.Rules;
using Stringer.Shared;
using Stringer.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Camcorder + viewfinder (spec p1-viewfinder): tuning assets, fonts, HUD sprites, the camcorder and HUD on the
    /// Player prefab, the still-capture pass on PC_Renderer, the Victim flag in the scene. Runs in BuildAll.P1.
    /// </summary>
    public static class P1ViewfinderBuilder
    {
        const string RecDir = "Assets/Prototype1/Recording";
        const string UiDir = "Assets/Prototype1/UI";
        const string UiGen = UiDir + "/Generated";
        const string FontPath = UiDir + "/Fonts/PressStart2P-Regular.ttf";
        const string RendererPath = "Assets/Settings/PC_Renderer.asset";
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";

        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(RecDir + "/Tuning")) AssetDatabase.CreateFolder(RecDir, "Tuning");
            if (!AssetDatabase.IsValidFolder(UiGen)) AssetDatabase.CreateFolder(UiDir, "Generated");
            var camTuning = LoadOrCreate<CamcorderTuning>(RecDir + "/Tuning/CamcorderTuning.asset");
            var grading = LoadOrCreate<GradingTuning>(RecDir + "/Tuning/GradingTuning.asset");

            var fontImporter = (TrueTypeFontImporter)AssetImporter.GetAtPath(FontPath);
            if (fontImporter.fontRenderingMode != FontRenderingMode.HintedRaster)
            {
                fontImporter.fontRenderingMode = FontRenderingMode.HintedRaster;
                fontImporter.SaveAndReimport();
            }
            var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);

            var frame = Sprite("TagFrame", 12, 12, (x, y) => x < 4 || y < 4 || x >= 8 || y >= 8 ? Color.white : Color.clear, new Vector4(4, 4, 4, 4));
            var circle = Sprite("Circle", 22, 22, (x, y) => (new Vector2(x + 0.5f, y + 0.5f) - new Vector2(11f, 11f)).magnitude <= 11f ? Color.white : Color.clear, Vector4.zero);
            var scan = Texture("Scanlines", 1, 6, (x, y) => y >= 4 ? new Color(0f, 0f, 0f, 0.18f) : Color.clear, TextureWrapMode.Repeat);
            var rng = new System.Random(5);
            // Sparse sparkles, not a grey wash: most pixels clear, a few light or dark specks.
            var noise = Texture("Noise", 256, 256, (x, y) => { double r = rng.NextDouble(); float v = (float)rng.NextDouble(); return r < 0.06 ? new Color(v, v, v, 1f) : Color.clear; }, TextureWrapMode.Repeat);

            AddCapturePass();
            AssetDatabase.SaveAssets();

            var root = PrefabUtility.LoadPrefabContents(P1PlayerBuilder.PrefabPath);
            try
            {
                var cam = root.GetComponent<Camcorder>();
                if (cam == null) cam = root.AddComponent<Camcorder>();
                var cso = new SerializedObject(cam);
                cso.FindProperty("tuning").objectReferenceValue = camTuning;
                cso.FindProperty("grading").objectReferenceValue = grading;
                cso.FindProperty("thirdPersonHud").objectReferenceValue = root.transform.Find("Centre Dot").gameObject;
                cso.ApplyModifiedPropertiesWithoutUndo();

                var old = root.transform.Find("Viewfinder HUD");
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var hudGo = new GameObject("Viewfinder HUD", typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
                hudGo.transform.SetParent(root.transform, false);
                var canvas = hudGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 10;
                canvas.pixelPerfect = true;
                var scaler = hudGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
                var hud = hudGo.AddComponent<ViewfinderHud>();
                var hso = new SerializedObject(hud);
                hso.FindProperty("camcorder").objectReferenceValue = cam;
                hso.FindProperty("pixelFont").objectReferenceValue = font;
                hso.FindProperty("frameSprite").objectReferenceValue = frame;
                hso.FindProperty("circleSprite").objectReferenceValue = circle;
                hso.FindProperty("scanlines").objectReferenceValue = scan;
                hso.FindProperty("noise").objectReferenceValue = noise;
                hso.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, P1PlayerBuilder.PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var victim = GameObject.Find("Victim");
            if (victim != null && victim.TryGetComponent<ShotSubject>(out var subject))
            {
                subject.flags |= ShotFlags.Victim;
                EditorUtility.SetDirty(subject);
            }
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("P1ViewfinderBuilder: built.");
        }

        /// <summary>
        /// Picture proof: the raised viewfinder at the wreck, the HUD drawn over the pixel render (UI at full
        /// resolution, composited here because batchmode has no screen).
        /// </summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            const int w = 1920, h = 1080;
            var pixel = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = pixel.GetComponent<Camera>();
            pixel.ApplyNow(pixel.Tuning.pixelScale, w, h);
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(6f, true, true);
            Physics.SyncTransforms();

            var cam = Object.FindFirstObjectByType<Camcorder>();
            var eye = new Vector3(1.8f, 1.6f, 30.5f);
            var target = GameObject.Find("Victim").transform.position + new Vector3(-0.6f, 0.6f, 1.2f);
            camera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye));
            camera.fieldOfView = cam.Tuning.fieldOfView;
            camera.cullingMask &= ~(1 << LayerMask.NameToLayer("Player")) & ~(1 << LayerMask.NameToLayer("UI"));
            cam.PreviewForShot(camera, 38.5f, 47f);
            var sceneShot = RenderShot.Render(camera, w, h);

            var hud = cam.GetComponentInChildren<ViewfinderHud>(true);
            hud.EnsureBuilt();
            var vf = hud.transform.Find("Viewfinder").gameObject;
            vf.SetActive(true);
            hud.Refresh(0f);
            hud.ShowComboPopup();
            foreach (var t in hud.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LayerMask.NameToLayer("UI");
            var canvas = hud.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            var layoutTarget = new RenderTexture(w, h, 24); // lay the canvas out at 1920x1080, not the batchmode screen size
            camera.targetTexture = layoutTarget;
            Canvas.ForceUpdateCanvases();

            var asset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            float scale = asset.renderScale;
            asset.renderScale = 1f;
            camera.cullingMask = 1 << LayerMask.NameToLayer("UI");
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            camera.allowHDR = false;
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = false;
            var uiShot = RenderShot.Render(camera, w, h, RenderTextureFormat.ARGB32, true);
            asset.renderScale = scale;
            camera.targetTexture = null;
            Object.DestroyImmediate(layoutTarget);

            var outTex = Composite(sceneShot, uiShot);
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));
            RenderShot.Save(outTex, Path.Combine(outDir, "p1-viewfinder.png"));
        }

        static Texture2D Composite(Texture2D scene, Texture2D ui)
        {
            var a = scene.GetPixels32();
            var b = ui.GetPixels32();
            for (int i = 0; i < a.Length; i++)
            {
                // UI drawn on transparent black: colour arrives multiplied by alpha, alpha arrives squared.
                float alpha = Mathf.Sqrt(b[i].a / 255f);
                a[i].r = (byte)Mathf.Clamp(b[i].r + a[i].r * (1f - alpha), 0f, 255f);
                a[i].g = (byte)Mathf.Clamp(b[i].g + a[i].g * (1f - alpha), 0f, 255f);
                a[i].b = (byte)Mathf.Clamp(b[i].b + a[i].b * (1f - alpha), 0f, 255f);
            }
            var outTex = new Texture2D(scene.width, scene.height, TextureFormat.RGB24, false);
            outTex.SetPixels32(a);
            outTex.Apply();
            return outTex;
        }

        static void AddCapturePass()
        {
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            foreach (var f in data.rendererFeatures) if (f is StillCaptureFeature) return;
            var pass = ScriptableObject.CreateInstance<StillCaptureFeature>();
            pass.name = "StillCapture";
            AssetDatabase.AddObjectToAsset(pass, data);
            data.rendererFeatures.Add(pass);
            var so = new SerializedObject(data);
            var map = so.FindProperty("m_RendererFeatureMap");
            map.arraySize = data.rendererFeatures.Count;
            for (int i = 0; i < data.rendererFeatures.Count; i++)
            {
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(data.rendererFeatures[i], out _, out long id);
                map.GetArrayElementAtIndex(i).longValue = id;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            data.SetDirty();
            EditorUtility.SetDirty(data);
        }

        static Texture2D Texture(string name, int w, int h, System.Func<int, int, Color> pixel, TextureWrapMode wrap)
        {
            var path = $"{UiGen}/{name}.png";
            WritePng(path, w, h, pixel);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Default;
            imp.alphaIsTransparency = true;
            imp.filterMode = FilterMode.Point;
            imp.mipmapEnabled = false;
            imp.wrapMode = wrap;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Sprite Sprite(string name, int w, int h, System.Func<int, int, Color> pixel, Vector4 border)
        {
            var path = $"{UiGen}/{name}.png";
            WritePng(path, w, h, pixel);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spriteBorder = border;
            imp.spritePixelsPerUnit = 100f;
            imp.alphaIsTransparency = true;
            imp.filterMode = FilterMode.Point;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void WritePng(string path, int w, int h, System.Func<int, int, Color> pixel)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, pixel(x, y));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }
    }
}
