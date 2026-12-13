using System.IO;
using Stringer.Player;
using Stringer.Render;
using Stringer.Shared;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Builds the player (spec p1-walk) and puts it into P1_Crash, headless and repeatable:
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.P1PlayerBuilder.Build -quit
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.P1PlayerBuilder.Shots -quit
    /// Rebuild order: PixelRenderBuilder.Build, then P1SceneBuilder.Build, then this.
    /// </summary>
    public static class P1PlayerBuilder
    {
        const string Dir = "Assets/Prototype1/Player";
        const string Gen = Dir + "/Generated";
        const string TuningPath = Dir + "/Tuning/PlayerTuning.asset";
        public const string PrefabPath = Gen + "/Player.prefab";
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";

        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Dir, "Generated");
            if (!AssetDatabase.IsValidFolder(Dir + "/Tuning")) AssetDatabase.CreateFolder(Dir, "Tuning");
            var tuning = AssetDatabase.LoadAssetAtPath<PlayerTuning>(TuningPath);
            if (tuning == null)
            {
                tuning = ScriptableObject.CreateInstance<PlayerTuning>();
                AssetDatabase.CreateAsset(tuning, TuningPath);
            }

            var prefab = PlayerPrefab(tuning);
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var old in Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
                Object.DestroyImmediate(old.gameObject);

            var markers = Object.FindFirstObjectByType<CrashSceneMarkers>();
            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            player.transform.SetPositionAndRotation(markers.spawn.position, Quaternion.Euler(0f, markers.spawn.eulerAngles.y, 0f));

            var cam = Object.FindFirstObjectByType<PixelRenderController>().gameObject;
            var orbit = cam.GetComponent<OrbitCamera>();
            if (orbit == null) orbit = cam.AddComponent<OrbitCamera>();
            int mask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("World"));
            orbit.Configure(tuning, player.transform, mask);
            EditorUtility.SetDirty(orbit);

            var pc = player.GetComponent<PlayerController>();
            pc.Configure(tuning, orbit);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pc);
            orbit.Snap();

            EditorSceneManager.SaveScene(scene);
            Debug.Log("P1PlayerBuilder: built.");
        }

        /// <summary>Picture proof: the character at the spawn point, crash in the fog behind.</summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var controller = Object.FindFirstObjectByType<PixelRenderController>();
            const int w = 1920, h = 1080;
            controller.ApplyNow(controller.Tuning.pixelScale, w, h);
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(6f, true, true);
            Physics.SyncTransforms();
            controller.GetComponent<OrbitCamera>().Snap();
            var shot = RenderShot.Render(controller.GetComponent<Camera>(), w, h);
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));
            RenderShot.Save(shot, Path.Combine(outDir, "p1-walk.png"));
        }

        static GameObject PlayerPrefab(PlayerTuning tuning)
        {
            int layer = LayerMask.NameToLayer("Player");
            var jacket = Lit("StringerJacket", new Color(0.30f, 0.32f, 0.24f));
            var trousers = Lit("StringerTrousers", new Color(0.16f, 0.17f, 0.2f));
            var skin = Lit("StringerSkin", new Color(0.62f, 0.5f, 0.42f));
            var camcorder = Lit("Camcorder", new Color(0.12f, 0.12f, 0.13f));

            var root = new GameObject("Player") { layer = layer };
            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;
            cc.slopeLimit = 45f;

            var body = new GameObject("Body") { layer = layer }.transform;
            body.SetParent(root.transform, false);
            Part(body, PrimitiveType.Cube, "Leg Left", new Vector3(-0.12f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), trousers, layer);
            Part(body, PrimitiveType.Cube, "Leg Right", new Vector3(0.12f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), trousers, layer);
            Part(body, PrimitiveType.Capsule, "Torso", new Vector3(0f, 1.18f, 0f), new Vector3(0.5f, 0.36f, 0.32f), jacket, layer);
            Part(body, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.66f, 0.02f), new Vector3(0.24f, 0.26f, 0.25f), skin, layer);
            Part(body, PrimitiveType.Cube, "Arm Left", new Vector3(-0.32f, 1.12f, 0.04f), new Vector3(0.12f, 0.55f, 0.13f), jacket, layer);
            var arm = Part(body, PrimitiveType.Cube, "Arm Right", new Vector3(0.3f, 1.2f, 0.18f), new Vector3(0.12f, 0.5f, 0.13f), jacket, layer);
            arm.transform.localRotation = Quaternion.Euler(-60f, 0f, 0f);
            Part(body, PrimitiveType.Cube, "Camcorder", new Vector3(0.3f, 1.3f, 0.42f), new Vector3(0.13f, 0.15f, 0.3f), camcorder, layer);
            Part(body, PrimitiveType.Cylinder, "Camcorder Lens", new Vector3(0.3f, 1.32f, 0.6f), new Vector3(0.08f, 0.04f, 0.08f), camcorder, layer)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            CentreDot(root.transform);

            var pc = root.AddComponent<PlayerController>();
            var so = new SerializedObject(pc);
            so.FindProperty("tuning").objectReferenceValue = tuning;
            so.FindProperty("body").objectReferenceValue = body;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static void CentreDot(Transform parent)
        {
            var canvasGo = new GameObject("Centre Dot", typeof(RectTransform));
            canvasGo.transform.SetParent(parent, false);
            canvasGo.layer = LayerMask.NameToLayer("UI");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var dot = new GameObject("Dot", typeof(RectTransform));
            dot.transform.SetParent(canvasGo.transform, false);
            dot.layer = canvasGo.layer;
            var rt = (RectTransform)dot.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(6f, 6f);
            rt.anchoredPosition = Vector2.zero;
            var image = dot.AddComponent<Image>();
            image.color = new Color32(0xE6, 0xE0, 0xD2, 0xCC); // kit paper
            image.raycastTarget = false;
        }

        static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material m, int layer)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.layer = layer;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        static Material Lit(string name, Color colour)
        {
            var path = $"{Gen}/{name}.mat";
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", colour);
            m.SetFloat("_Smoothness", 0.15f);
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) { AssetDatabase.CreateAsset(m, path); return m; }
            existing.CopyPropertiesFromMaterial(m);
            EditorUtility.SetDirty(existing);
            return existing;
        }
    }
}
