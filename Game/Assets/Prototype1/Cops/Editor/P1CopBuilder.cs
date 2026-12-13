using System.IO;
using Stringer.Cops;
using Stringer.Player;
using Stringer.Render;
using Stringer.Rules;
using Stringer.Shared;
using Stringer.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Stringer.EditorTools
{
    /// <summary>
    /// The cop, the patrol car, the police tape ring, the cop director and the Heat HUD (spec p1-cop-heat), built
    /// into P1_Crash. Runs in BuildAll.P1 after the viewfinder.
    /// </summary>
    public static class P1CopBuilder
    {
        const string Dir = "Assets/Prototype1/Cops";
        const string Gen = Dir + "/Generated";
        const string TuningPath = Dir + "/Tuning/HeatTuning.asset";
        const string RenderGen = "Assets/Prototype1/Render/Generated";
        const string UiGen = "Assets/Prototype1/UI/Generated";
        const string FontPath = "Assets/Prototype1/UI/Fonts/PressStart2P-Regular.ttf";
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";
        static readonly string[] Roots = { "Patrol Car", "Police Officer", "Police Tape", "Cop Director", "Heat HUD" };

        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Dir, "Generated");
            if (!AssetDatabase.IsValidFolder(Dir + "/Tuning")) AssetDatabase.CreateFolder(Dir, "Tuning");
            var gradient = GradientSprite(); // before the tuning: the texture import can unload freshly made assets
            var tuning = AssetDatabase.LoadAssetAtPath<HeatTuning>(TuningPath);
            if (tuning == null) { tuning = ScriptableObject.CreateInstance<HeatTuning>(); AssetDatabase.CreateAsset(tuning, TuningPath); }

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            tuning = AssetDatabase.LoadAssetAtPath<HeatTuning>(TuningPath); // opening a scene can drop the loaded copy
            foreach (var n in Roots) { var old = GameObject.Find(n); if (old != null) Object.DestroyImmediate(old); }
            var markers = Object.FindFirstObjectByType<CrashSceneMarkers>();

            var navy = Lit("CopNavy", new Color(0.1f, 0.13f, 0.22f));
            var white = Lit("CarWhite", new Color(0.6f, 0.62f, 0.66f));
            var skin = Lit("CopSkin", new Color(0.55f, 0.44f, 0.36f));
            var tape = Lit("PoliceTapeYellow", new Color(0.85f, 0.72f, 0.18f));
            var barOff = Lit("LightBarOff", new Color(0.12f, 0.12f, 0.14f));
            var redOn = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/EmissiveCopRed.mat");
            var blueOn = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/EmissiveCopBlue.mat");
            var coneRed = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/ConeCopRed.mat");
            var coneBlue = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/ConeCopBlue.mat");
            var coneMesh = AssetDatabase.LoadAssetAtPath<Mesh>(PixelRenderBuilder.ConeMeshPath);
            int world = LayerMask.NameToLayer("World"), copLayer = LayerMask.NameToLayer("Cop");

            // Patrol car (starts hidden at the path start).
            var car = new GameObject("Patrol Car") { layer = world };
            car.transform.SetPositionAndRotation(markers.copPath[0].position,
                Quaternion.LookRotation(markers.copPath[1].position - markers.copPath[0].position));
            Part(car.transform, PrimitiveType.Cube, "Body", new Vector3(0f, 0.6f, 0f), new Vector3(1.9f, 0.8f, 4.6f), navy, world, true);
            Part(car.transform, PrimitiveType.Cube, "Cabin", new Vector3(0f, 1.25f, -0.3f), new Vector3(1.7f, 0.55f, 2.3f), white, world, true);
            var red = Part(car.transform, PrimitiveType.Cube, "Light Bar Red", new Vector3(-0.35f, 1.6f, -0.3f), new Vector3(0.6f, 0.16f, 0.3f), redOn, world, false);
            var blue = Part(car.transform, PrimitiveType.Cube, "Light Bar Blue", new Vector3(0.35f, 1.6f, -0.3f), new Vector3(0.6f, 0.16f, 0.3f), blueOn, world, false);
            var redCone = Cone(car.transform, "Red Cone", new Vector3(-0.4f, 1.6f, -0.3f), Quaternion.Euler(0f, 0f, -55f), coneMesh, coneRed);
            var blueCone = Cone(car.transform, "Blue Cone", new Vector3(0.4f, 1.6f, -0.3f), Quaternion.Euler(0f, 0f, 55f), coneMesh, coneBlue);
            var lights = car.AddComponent<PoliceCar>();
            var lso = new SerializedObject(lights);
            lso.FindProperty("redBar").objectReferenceValue = red.GetComponent<Renderer>();
            lso.FindProperty("blueBar").objectReferenceValue = blue.GetComponent<Renderer>();
            lso.FindProperty("redOn").objectReferenceValue = redOn;
            lso.FindProperty("blueOn").objectReferenceValue = blueOn;
            lso.FindProperty("barOff").objectReferenceValue = barOff;
            lso.FindProperty("redCone").objectReferenceValue = redCone;
            lso.FindProperty("blueCone").objectReferenceValue = blueCone;
            lso.ApplyModifiedPropertiesWithoutUndo();
            car.SetActive(false);

            // The cop: an adult officer, Cop layer, a Crime subject ("Police Activity").
            var cop = new GameObject("Police Officer") { layer = copLayer };
            cop.transform.position = markers.copPath[0].position;
            var capsule = cop.AddComponent<CapsuleCollider>();
            capsule.height = 1.8f; capsule.radius = 0.3f; capsule.center = new Vector3(0f, 0.9f, 0f);
            Part(cop.transform, PrimitiveType.Cube, "Legs", new Vector3(0f, 0.42f, 0f), new Vector3(0.34f, 0.84f, 0.2f), navy, copLayer, false);
            var chest = Part(cop.transform, PrimitiveType.Capsule, "Torso", new Vector3(0f, 1.18f, 0f), new Vector3(0.52f, 0.36f, 0.32f), navy, copLayer, false);
            Part(cop.transform, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.66f, 0.02f), new Vector3(0.24f, 0.26f, 0.25f), skin, copLayer, false);
            Part(cop.transform, PrimitiveType.Cylinder, "Cap", new Vector3(0f, 1.8f, 0.02f), new Vector3(0.27f, 0.04f, 0.27f), navy, copLayer, false);
            var subject = cop.AddComponent<ShotSubject>();
            subject.category = ShotCategory.Crime;
            subject.baseValue = 2f;
            subject.aimPoint = chest.transform;

            // Police tape ring around the wreck (shown 10 s after the cop parks).
            var ring = new GameObject("Police Tape") { layer = world };
            Vector3 c = markers.perimeterCentre.position;
            const int posts = 16;
            for (int i = 0; i < posts; i++)
            {
                float a0 = i * Mathf.PI * 2f / posts, a1 = (i + 1) * Mathf.PI * 2f / posts;
                var p0 = c + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * tuning.perimeterRadius;
                var p1 = c + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * tuning.perimeterRadius;
                Part(ring.transform, PrimitiveType.Cube, "Post", p0 + Vector3.up * 0.5f, new Vector3(0.05f, 1f, 0.05f), barOff, world, false, true);
                var seg = Part(ring.transform, PrimitiveType.Cube, "Tape", (p0 + p1) * 0.5f + Vector3.up * 0.95f,
                    new Vector3(0.02f, 0.08f, Vector3.Distance(p0, p1)), tape, world, false, true);
                seg.transform.rotation = Quaternion.LookRotation(p1 - p0);
            }
            ring.SetActive(false);

            var director = new GameObject("Cop Director").AddComponent<CopDirector>();
            var dso = new SerializedObject(director);
            dso.FindProperty("tuning").objectReferenceValue = tuning;
            dso.FindProperty("markers").objectReferenceValue = markers;
            dso.FindProperty("car").objectReferenceValue = car.transform;
            dso.FindProperty("carLights").objectReferenceValue = lights;
            dso.FindProperty("cop").objectReferenceValue = cop.transform;
            dso.FindProperty("tapeRing").objectReferenceValue = ring;
            dso.ApplyModifiedPropertiesWithoutUndo();

            var hudGo = new GameObject("Heat HUD", typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var canvas = hudGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 11;
            canvas.pixelPerfect = true;
            var scaler = hudGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var hud = hudGo.AddComponent<HeatHud>();
            var hso = new SerializedObject(hud);
            hso.FindProperty("director").objectReferenceValue = director;
            hso.FindProperty("pixelFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            hso.FindProperty("gradient").objectReferenceValue = gradient;
            hso.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("P1CopBuilder: built.");
        }

        /// <summary>Picture proof: third person by the tape with Heat at Warning and the cop's bark.</summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            const int w = 1920, h = 1080;
            var pixel = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = pixel.GetComponent<Camera>();
            pixel.ApplyNow(pixel.Tuning.pixelScale, w, h);
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(6f, true, true);

            var markers = Object.FindFirstObjectByType<CrashSceneMarkers>();
            var player = Object.FindFirstObjectByType<PlayerController>().transform;
            Vector3 c = markers.perimeterCentre.position;
            player.position = c + new Vector3(4.5f, 0f, -5.5f);
            player.rotation = Quaternion.LookRotation(new Vector3(c.x - player.position.x, 0f, c.z - player.position.z));
            var director = Object.FindFirstObjectByType<CopDirector>();
            director.PreviewForShot(38f, c + new Vector3(2f, 0f, 7.7f), player);
            Physics.SyncTransforms();
            camera.GetComponent<OrbitCamera>().Snap();

            var sceneShot = RenderShot.Render(camera, w, h);
            var hud = Object.FindFirstObjectByType<HeatHud>();
            hud.EnsureBuilt();
            var hudCanvas = hud.GetComponent<Canvas>();
            hudCanvas.renderMode = RenderMode.ScreenSpaceCamera; // place the bark against the 1920x1080 shot
            hudCanvas.worldCamera = camera;
            var sizing = new RenderTexture(w, h, 24);
            camera.targetTexture = sizing;
            Canvas.ForceUpdateCanvases();
            hud.Refresh();
            camera.targetTexture = null;
            Object.DestroyImmediate(sizing);
            var shot = HudShot.Over(sceneShot, camera, hud.GetComponent<Canvas>(), w, h);
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));
            RenderShot.Save(shot, Path.Combine(outDir, "p1-cop-heat.png"));
        }

        static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material m,
            int layer, bool collider, bool worldPos = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.layer = layer;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            if (worldPos) go.transform.position = pos; else go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        static GameObject Cone(Transform parent, string name, Vector3 pos, Quaternion rot, Mesh mesh, Material m)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            go.transform.localScale = new Vector3(2.2f, 4f, 2.2f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        static Material Lit(string name, Color colour)
        {
            var path = $"{Gen}/{name}.mat";
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", colour);
            m.SetFloat("_Smoothness", 0.3f);
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) { AssetDatabase.CreateAsset(m, path); return m; }
            existing.CopyPropertiesFromMaterial(m);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        static Sprite GradientSprite()
        {
            var path = $"{UiGen}/HeatGradient.png";
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false);
            Color blue = new Color32(0x3F, 0x72, 0xC9, 0xFF), red = new Color32(0xC8, 0x38, 0x3A, 0xFF);
            for (int y = 0; y < 64; y++) tex.SetPixel(0, y, Color.Lerp(blue, red, y / 63f));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.filterMode = FilterMode.Point;
            imp.mipmapEnabled = false;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
