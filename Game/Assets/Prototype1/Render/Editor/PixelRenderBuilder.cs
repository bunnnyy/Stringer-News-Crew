using System.IO;
using Stringer.Render;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Builds everything for p1-pixel-render, headless and repeatable:
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.PixelRenderBuilder.Build -quit
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.PixelRenderBuilder.Shots -quit
    /// Tuning assets (RenderTuning, NightGrade) are made once and then left alone so the director's
    /// Inspector changes survive; everything in Generated/ is rebuilt every time.
    /// </summary>
    public static class PixelRenderBuilder
    {
        const string Root = "Assets/Prototype1/Render";
        const string Gen = Root + "/Generated";
        const string TuningDir = Root + "/Tuning";
        const string PipelinePath = "Assets/Settings/PC_RPAsset.asset";
        const string RendererPath = "Assets/Settings/PC_Renderer.asset";
        public const string TuningPath = TuningDir + "/RenderTuning.asset";
        public const string GradePath = TuningDir + "/NightGrade.asset";
        public const string CameraPrefabPath = Gen + "/PixelCamera.prefab";
        public const string TestScenePath = Gen + "/PixelRenderTest.unity";
        public const string ConeMeshPath = Gen + "/FakeLightCone.asset";

        // mockups/_kit/kit.css palette
        static readonly Color Sodium = Hex(0xF0962F), CopRed = Hex(0xC8383A), CopBlue = Hex(0x3F72C9),
            FlareRed = Hex(0xE0312B), LitWindow = Hex(0xE6C88A), ClampWhite = Hex(0xE6E0D2);

        public static void Build()
        {
            EnsureFolder(Root, "Generated");
            EnsureFolder(Root, "Tuning");

            var tuning = LoadOrCreate<RenderTuning>(TuningPath);
            var grade = NightGrade();
            var quantise = SaveMaterial(new Material(FindShader("Stringer/PixelQuantise")) { name = "PixelQuantise" }, Gen + "/PixelQuantise.mat");
            SetUpPipeline(quantise);
            SetUpQualityLevels();

            var cone = SaveMesh(ConeMesh(), ConeMeshPath);
            var coneSodium = Cone("ConeSodium", Sodium, 0.45f);
            Cone("ConeCopRed", CopRed, 0.6f);
            Cone("ConeCopBlue", CopBlue, 0.6f);
            Cone("ConeFlareRed", FlareRed, 0.5f);
            Cone("ConeClampWhite", ClampWhite, 0.4f);

            var sodiumHead = Emissive("EmissiveSodiumHead", Sodium);
            var window = Emissive("EmissiveLitWindow", LitWindow);
            var copRed = Emissive("EmissiveCopRed", CopRed);
            var copBlue = Emissive("EmissiveCopBlue", CopBlue);
            var flare = Emissive("EmissiveFlareRed", FlareRed);

            var prefab = CameraPrefab(tuning, grade);
            AssetDatabase.SaveAssets();

            TestScene(tuning, prefab, cone, coneSodium, sodiumHead, window, copRed, copBlue, flare);
            AssetDatabase.SaveAssets();
            Debug.Log("PixelRenderBuilder: built.");
        }

        /// <summary>Picture proof: the test view at pixel scale 4 and 2, side by side.</summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(TestScenePath, OpenSceneMode.Single);
            var controller = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = controller.GetComponent<Camera>();
            const int w = 1920, h = 1080;
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));

            var shots = new Texture2D[2];
            int[] scales = { 4, 2 };
            for (int i = 0; i < scales.Length; i++)
            {
                controller.ApplyNow(scales[i], w, h);
                shots[i] = RenderShot.Render(camera, w, h);
                RenderShot.Save(shots[i], Path.Combine(outDir, $"p1-pixel-render-scale{scales[i]}.png"));
            }
            RenderShot.Save(RenderShot.SideBySide(shots, 32, Color.black), Path.Combine(outDir, "p1-pixel-render.png"));
            controller.ApplyNow(controller.Tuning.pixelScale, w, h);
        }

        // ---------- pipeline ----------

        static void SetUpPipeline(Material quantise)
        {
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            asset.renderScale = PixelMath.RenderScaleFor(1920, 1080, 4);
            asset.upscalingFilter = UpscalingFilterSelection.Point;
            asset.msaaSampleCount = 1;
            asset.supportsHDR = true;
            asset.maxAdditionalLightsCount = 4;
            asset.supportsCameraOpaqueTexture = false;
            asset.supportsCameraDepthTexture = false;
            var so = new SerializedObject(asset);
            so.FindProperty("m_MainLightShadowsSupported").boolValue = false;
            so.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
            so.FindProperty("m_SoftShadowsSupported").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);

            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            FullScreenPassRendererFeature pass = null;
            foreach (var f in data.rendererFeatures)
            {
                if (f is ScreenSpaceAmbientOcclusion) f.SetActive(false); // costly, and blotchy at low resolution
                if (f is FullScreenPassRendererFeature fs && f.name == "PixelQuantise") pass = fs;
            }
            if (pass == null)
            {
                pass = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
                pass.name = "PixelQuantise";
                AssetDatabase.AddObjectToAsset(pass, data);
                data.rendererFeatures.Add(pass);
                var dso = new SerializedObject(data);
                var map = dso.FindProperty("m_RendererFeatureMap");
                map.arraySize = data.rendererFeatures.Count;
                for (int i = 0; i < data.rendererFeatures.Count; i++)
                {
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(data.rendererFeatures[i], out _, out long id);
                    map.GetArrayElementAtIndex(i).longValue = id;
                }
                dso.ApplyModifiedPropertiesWithoutUndo();
            }
            pass.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing;
            pass.fetchColorBuffer = true;
            pass.requirements = ScriptableRenderPassInput.None;
            pass.passMaterial = quantise;
            pass.passIndex = 0;
            pass.bindDepthStencilAttachment = false;
            pass.SetActive(true);
            EditorUtility.SetDirty(pass);
            data.SetDirty();
            EditorUtility.SetDirty(data);
        }

        /// <summary>One render path: only the PC quality level, on PC_RPAsset; the Mobile assets go.</summary>
        static void SetUpQualityLevels()
        {
            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0];
            var so = new SerializedObject(settings);
            var levels = so.FindProperty("m_QualitySettings");
            for (int i = levels.arraySize - 1; i >= 0; i--)
                if (levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue != "PC")
                    levels.DeleteArrayElementAtIndex(i);
            so.FindProperty("m_CurrentQuality").intValue = 0;
            var perPlatform = so.FindProperty("m_PerPlatformDefaultQuality");
            for (int i = 0; perPlatform != null && i < perPlatform.arraySize; i++)
            {
                var second = perPlatform.GetArrayElementAtIndex(i).FindPropertyRelative("second");
                if (second != null) second.intValue = 0;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);

            var pc = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(PipelinePath);
            QualitySettings.SetQualityLevel(0, false);
            QualitySettings.renderPipeline = pc;
            GraphicsSettings.defaultRenderPipeline = pc;

            AssetDatabase.DeleteAsset("Assets/Settings/Mobile_RPAsset.asset");
            AssetDatabase.DeleteAsset("Assets/Settings/Mobile_Renderer.asset");
        }

        static VolumeProfile NightGrade()
        {
            var existing = AssetDatabase.LoadAssetAtPath<VolumeProfile>(GradePath);
            if (existing != null) return existing;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, GradePath);

            var adjust = profile.Add<ColorAdjustments>();
            adjust.name = "ColorAdjustments";
            adjust.saturation.Override(-30f);
            adjust.postExposure.Override(-0.5f);
            AssetDatabase.AddObjectToAsset(adjust, profile);

            var tone = profile.Add<SplitToning>();
            tone.name = "SplitToning";
            tone.shadows.Override(new Color(0.42f, 0.48f, 0.58f)); // slightly cool
            tone.highlights.Override(new Color(0.58f, 0.5f, 0.42f)); // slightly warm
            tone.balance.Override(0f);
            AssetDatabase.AddObjectToAsset(tone, profile);

            // The URP template's default profile adds vignette and bloom; colour steps turn the vignette
            // into visible rings, and bloom costs a pass for nothing. Both off.
            var vignette = profile.Add<Vignette>();
            vignette.name = "Vignette";
            vignette.intensity.Override(0f);
            AssetDatabase.AddObjectToAsset(vignette, profile);

            var bloom = profile.Add<Bloom>();
            bloom.name = "Bloom";
            bloom.intensity.Override(0f);
            AssetDatabase.AddObjectToAsset(bloom, profile);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        // ---------- materials and meshes ----------

        static Material Cone(string name, Color colour, float brightness)
        {
            var m = new Material(FindShader("Stringer/FakeLightCone")) { name = name, enableInstancing = true };
            m.SetColor("_Color", colour);
            m.SetFloat("_Intensity", brightness);
            return SaveMaterial(m, $"{Gen}/{name}.mat");
        }

        static Material Emissive(string name, Color colour)
        {
            var m = new Material(FindShader("Universal Render Pipeline/Unlit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", colour);
            return SaveMaterial(m, $"{Gen}/{name}.mat");
        }

        static Material Lit(string name, float grey)
        {
            var m = new Material(FindShader("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", new Color(grey, grey, grey));
            m.SetFloat("_Smoothness", 0.15f);
            return SaveMaterial(m, $"{Gen}/{name}.mat");
        }

        /// <summary>Open cone, tip at the origin, opening along -Y, height 1, radius 1; uv.y 0 at tip, 1 at rim.</summary>
        static Mesh ConeMesh()
        {
            const int segments = 24;
            var vertices = new Vector3[(segments + 1) * 2];
            var normals = new Vector3[vertices.Length];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[segments * 3];
            for (int i = 0; i <= segments; i++)
            {
                float u = (float)i / segments, a = u * Mathf.PI * 2f;
                float x = Mathf.Cos(a), z = Mathf.Sin(a);
                var n = new Vector3(x, 1f, z).normalized;
                vertices[i * 2] = Vector3.zero;
                vertices[i * 2 + 1] = new Vector3(x, -1f, z);
                normals[i * 2] = normals[i * 2 + 1] = n;
                uvs[i * 2] = new Vector2(u, 0f);
                uvs[i * 2 + 1] = new Vector2(u, 1f);
                if (i < segments)
                {
                    triangles[i * 3] = i * 2;
                    triangles[i * 3 + 1] = i * 2 + 3;
                    triangles[i * 3 + 2] = i * 2 + 1;
                }
            }
            var mesh = new Mesh { name = "FakeLightCone", vertices = vertices, normals = normals, uv = uvs, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }

        // ---------- prefab and scene ----------

        static GameObject CameraPrefab(RenderTuning tuning, VolumeProfile grade)
        {
            var go = new GameObject("PixelCamera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = tuning.farClip;
            cam.fieldOfView = 60f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = tuning.fogColor;
            cam.allowMSAA = false;
            cam.allowHDR = true;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.None;
            data.dithering = false;
            go.AddComponent<AudioListener>();

            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = grade;

            var controller = go.AddComponent<PixelRenderController>();
            var cso = new SerializedObject(controller);
            cso.FindProperty("tuning").objectReferenceValue = tuning;
            cso.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, CameraPrefabPath);
            Object.DestroyImmediate(go);
            return prefab;
        }

        static void TestScene(RenderTuning tuning, GameObject cameraPrefab, Mesh coneMesh, Material coneSodium,
            Material sodiumHead, Material window, Material copRed, Material copBlue, Material flare)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.10f, 0.11f, 0.15f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = tuning.fogColor;
            RenderSettings.fogDensity = tuning.fogDensity;

            var grey = Lit("GreyboxGrey", 0.45f);
            var road = Lit("GreyboxRoad", 0.2f);

            var moon = new GameObject("Moonlight").AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(0.55f, 0.62f, 0.8f);
            moon.intensity = 0.3f;
            moon.shadows = LightShadows.None;
            moon.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            Box("Road", new Vector3(0f, -0.05f, 60f), new Vector3(40f, 0.1f, 140f), road);
            for (int i = 0; i < 10; i++)
            {
                float z = 8f + i * 11f, height = 4f + (i % 3) * 3f;
                Box($"Building L{i}", new Vector3(-10f, height / 2f, z), new Vector3(6f, height, 8f), grey);
                Box($"Building R{i}", new Vector3(10f, height / 2f, z), new Vector3(6f, height + 2f, 8f), grey);
                if (i % 2 == 0)
                {
                    Box($"Window L{i}", new Vector3(-6.97f, 2.5f, z - 1.5f), new Vector3(0.05f, 1f, 1.4f), window);
                    Box($"Window R{i}", new Vector3(6.97f, 3.5f, z + 1.5f), new Vector3(0.05f, 1f, 1.4f), window);
                }
            }

            // One streetlight with its fake cone.
            Box("Streetlight Pole", new Vector3(4f, 2.5f, 16f), new Vector3(0.15f, 5f, 0.15f), grey);
            Box("Streetlight Arm", new Vector3(3.2f, 5f, 16f), new Vector3(1.6f, 0.1f, 0.1f), grey);
            Box("Streetlight Head", new Vector3(2.5f, 4.95f, 16f), new Vector3(0.6f, 0.15f, 0.35f), sodiumHead);
            var coneGo = new GameObject("Streetlight Cone");
            coneGo.transform.position = new Vector3(2.5f, 4.85f, 16f);
            coneGo.transform.localScale = new Vector3(2.4f, 4.85f, 2.4f);
            coneGo.AddComponent<MeshFilter>().sharedMesh = coneMesh;
            var coneRenderer = coneGo.AddComponent<MeshRenderer>();
            coneRenderer.sharedMaterial = coneSodium;
            coneRenderer.shadowCastingMode = ShadowCastingMode.Off;
            coneRenderer.receiveShadows = false;

            // A wrecked car, a police car light bar and a road flare for the palette.
            var car = Box("Crashed Car", new Vector3(-1.5f, 0.7f, 24f), new Vector3(1.9f, 1.4f, 4.4f), grey);
            car.transform.rotation = Quaternion.Euler(0f, 25f, 4f);
            Box("Police Car", new Vector3(2f, 0.7f, 38f), new Vector3(1.9f, 1.4f, 4.6f), grey);
            Box("Light Bar Red", new Vector3(1.6f, 1.5f, 38f), new Vector3(0.7f, 0.18f, 0.3f), copRed);
            Box("Light Bar Blue", new Vector3(2.4f, 1.5f, 38f), new Vector3(0.7f, 0.18f, 0.3f), copBlue);
            Box("Road Flare", new Vector3(0.6f, 0.06f, 20f), new Vector3(0.08f, 0.12f, 0.3f), flare);

            var cam = (GameObject)PrefabUtility.InstantiatePrefab(cameraPrefab, scene);
            cam.transform.SetPositionAndRotation(new Vector3(0f, 1.7f, 0f), Quaternion.Euler(6f, 0f, 0f));

            EditorSceneManager.SaveScene(scene, TestScenePath);
        }

        static GameObject Box(string name, Vector3 position, Vector3 size, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        // ---------- helpers ----------

        static Shader FindShader(string name)
        {
            var s = Shader.Find(name);
            if (s == null) throw new System.Exception($"PixelRenderBuilder: shader '{name}' not found");
            return s;
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            var created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, path);
            return created;
        }

        static Material SaveMaterial(Material m, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) { AssetDatabase.CreateAsset(m, path); return m; }
            existing.shader = m.shader;
            existing.CopyPropertiesFromMaterial(m);
            existing.enableInstancing = m.enableInstancing;
            EditorUtility.SetDirty(existing);
            return existing;
        }

        static Mesh SaveMesh(Mesh mesh, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null) { AssetDatabase.CreateAsset(mesh, path); return mesh; }
            EditorUtility.CopySerialized(mesh, existing);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}")) AssetDatabase.CreateFolder(parent, name);
        }

        static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    }
}
