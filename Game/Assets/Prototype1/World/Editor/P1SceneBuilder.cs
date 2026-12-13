using System.IO;
using Stringer.Render;
using Stringer.Shared;
using Stringer.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Builds the Prototype 1 street block with its fresh crash (spec p1-street-block), headless and repeatable:
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.P1SceneBuilder.Build -quit
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.P1SceneBuilder.Shots -quit
    /// Needs PixelRenderBuilder.Build to have run (camera prefab, cone and emissive materials).
    /// Street runs along +Z (z 0-60), cross street at z 60-68; road x -4..4, sidewalks to x +-7, buildings beyond.
    /// </summary>
    public static class P1SceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/P1_Crash.unity";
        const string WorldDir = "Assets/Prototype1/World";
        const string Gen = WorldDir + "/Generated";
        const string TuningPath = WorldDir + "/Tuning/WorldTuning.asset";
        const string RenderGen = "Assets/Prototype1/Render/Generated";

        static readonly string[] Layers = { "Player", "Props", "Victim", "Cop", "World", "Perimeter" };
        const int FirstLayer = 6;
        static int worldLayer;

        static readonly Vector3 PolePosition = new Vector3(-4.4f, 0f, 37f);     // the pole the sedan hit
        static readonly Vector3 SpawnPosition = new Vector3(5.2f, 0.15f, 8.5f);

        static Material grey, asphalt, sidewalk, paint, rust, sedanPaint, glass, debris, deadHead;
        static Material sodiumHead, window, coneSodium;
        static Mesh coneMesh;

        public static void Build()
        {
            SetUpLayers();
            worldLayer = LayerMask.NameToLayer("World");
            EnsureFolder(WorldDir, "Generated");
            EnsureFolder(WorldDir, "Tuning");
            var tuning = LoadOrCreate<WorldTuning>(TuningPath);
            LoadMaterials();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            tuning = AssetDatabase.LoadAssetAtPath<WorldTuning>(TuningPath); // opening a scene can drop the loaded copy
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = tuning.ambientTint * tuning.ambientLevel;
            RenderSettings.reflectionIntensity = 0.3f; // wet sheen without a bright blue road

            var env = new GameObject("Environment");
            Street(env.transform);
            Buildings(env.transform);
            ParkedCars(env.transform);

            var lights = new GameObject("Streetlights").transform;
            var sl = new[]
            {
                (new Vector3(4.4f, 0f, 5f), +1f, false, false),
                (new Vector3(4.4f, 0f, 25f), +1f, false, true),
                (new Vector3(4.4f, 0f, 45f), +1f, false, true),
                (new Vector3(-4.4f, 0f, 15f), -1f, false, false),
                (PolePosition, -1f, true, false),
                (new Vector3(-4.4f, 0f, 55f), -1f, false, false),
            };
            for (int i = 0; i < sl.Length; i++)
                AddStreetlight(lights, i + 1, sl[i].Item1, sl[i].Item2, sl[i].Item3, sl[i].Item4, tuning);

            var smoke = Crash(env.transform, tuning);
            PlayerCar(env.transform);

            var markers = new GameObject("Crash Scene Markers").AddComponent<CrashSceneMarkers>();
            markers.spawn = Marker(markers.transform, "Spawn", SpawnPosition, Quaternion.LookRotation(PolePosition - SpawnPosition));
            markers.copPath = new[]
            {
                Marker(markers.transform, "Cop Path 1", new Vector3(-12f, 0f, 64f), Quaternion.identity),
                Marker(markers.transform, "Cop Path 2", new Vector3(1.5f, 0f, 63f), Quaternion.identity),
                Marker(markers.transform, "Cop Path 3", new Vector3(1.8f, 0f, 52f), Quaternion.identity),
            };
            markers.perimeterCentre = Marker(markers.transform, "Perimeter Centre", PolePosition + new Vector3(1.2f, 0f, 2f), Quaternion.identity);

            var look = new GameObject("World Look").AddComponent<WorldLook>();
            var lso = new SerializedObject(look);
            lso.FindProperty("tuning").objectReferenceValue = tuning;
            lso.FindProperty("smoke").objectReferenceValue = smoke;
            lso.ApplyModifiedPropertiesWithoutUndo();

            var cameraPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PixelRenderBuilder.CameraPrefabPath);
            var cam = (GameObject)PrefabUtility.InstantiatePrefab(cameraPrefab, scene);
            cam.transform.SetPositionAndRotation(SpawnPosition + Vector3.up * 1.7f,
                Quaternion.LookRotation(PolePosition + Vector3.up - (SpawnPosition + Vector3.up * 1.7f)));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            if (File.Exists("Assets/Scenes/SampleScene.unity")) AssetDatabase.DeleteAsset("Assets/Scenes/SampleScene.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("P1SceneBuilder: built " + ScenePath);
        }

        /// <summary>Picture proof: from the spawn point and from 25 m up, looking at the crash.</summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var controller = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = controller.GetComponent<Camera>();
            const int w = 1920, h = 1080;
            controller.ApplyNow(controller.Tuning.pixelScale, w, h);
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(6f, true, true);
            var target = PolePosition + Vector3.up;
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));

            var eye = SpawnPosition + Vector3.up * 1.7f;
            camera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye));
            var fromSpawn = RenderShot.Render(camera, w, h);
            RenderShot.Save(fromSpawn, Path.Combine(outDir, "p1-street-block-spawn.png"));

            var up = new Vector3(0f, 25f, 16f);
            camera.transform.SetPositionAndRotation(up, Quaternion.LookRotation(target - up));
            var fromAbove = RenderShot.Render(camera, w, h);
            RenderShot.Save(fromAbove, Path.Combine(outDir, "p1-street-block-above.png"));

            RenderShot.Save(RenderShot.SideBySide(new[] { fromSpawn, fromAbove }, 32, Color.black),
                Path.Combine(outDir, "p1-street-block.png"));
        }

        // ---------- layers and materials ----------

        static void SetUpLayers()
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tags.FindProperty("layers");
            for (int i = 0; i < Layers.Length; i++)
                layers.GetArrayElementAtIndex(FirstLayer + i).stringValue = Layers[i];
            tags.ApplyModifiedPropertiesWithoutUndo();
        }

        static void LoadMaterials()
        {
            grey = Load<Material>($"{RenderGen}/GreyboxGrey.mat");
            sodiumHead = Load<Material>($"{RenderGen}/EmissiveSodiumHead.mat");
            window = Load<Material>($"{RenderGen}/EmissiveLitWindow.mat");
            coneSodium = Load<Material>($"{RenderGen}/ConeSodium.mat");
            coneMesh = Load<Mesh>(PixelRenderBuilder.ConeMeshPath);

            asphalt = Lit("Asphalt", new Color(0.11f, 0.12f, 0.15f), 0.85f);   // wet look: dark and glossy
            sidewalk = Lit("Sidewalk", new Color(0.32f, 0.32f, 0.33f), 0.3f);
            paint = Lit("RoadPaint", new Color(0.7f, 0.68f, 0.6f), 0.4f);
            rust = Lit("RustCar", new Color(0.45f, 0.26f, 0.15f), 0.1f);
            sedanPaint = Lit("SedanPaint", new Color(0.3f, 0.36f, 0.42f), 0.5f);
            glass = Lit("Glass", new Color(0.7f, 0.8f, 0.85f), 0.95f);
            debris = Lit("Debris", new Color(0.18f, 0.18f, 0.19f), 0.2f);
            deadHead = Lit("DeadLampHead", new Color(0.25f, 0.24f, 0.22f), 0.3f);
        }

        static Material Lit(string name, Color colour, float smoothness)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", colour);
            m.SetFloat("_Smoothness", smoothness);
            return SaveMaterial(m, $"{Gen}/{name}.mat");
        }

        // ---------- street ----------

        static void Street(Transform parent)
        {
            var street = Group(parent, "Street");
            Box(street, "Ground", new Vector3(0f, -0.06f, 34f), new Vector3(60f, 0.1f, 90f), sidewalk);
            Box(street, "Road", new Vector3(0f, -0.005f, 34f), new Vector3(8f, 0.01f, 68f), asphalt);
            Box(street, "Cross Road", new Vector3(0f, -0.004f, 64f), new Vector3(40f, 0.01f, 8f), asphalt);
            Box(street, "Sidewalk Left", new Vector3(-5.5f, 0.075f, 30f), new Vector3(3f, 0.15f, 60f), sidewalk);
            Box(street, "Sidewalk Right", new Vector3(5.5f, 0.075f, 30f), new Vector3(3f, 0.15f, 60f), sidewalk);
            for (float z = 2f; z < 58f; z += 4f)
                Box(street, "Lane Dash", new Vector3(0f, 0.002f, z), new Vector3(0.12f, 0.01f, 2f), paint, collider: false);
        }

        static void Buildings(Transform parent)
        {
            var group = Group(parent, "Buildings");
            var rng = new System.Random(11);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = 0f;
                int n = 0;
                while (z < 58f)
                {
                    float length = 9f + (float)rng.NextDouble() * 5f;
                    if (z + length > 60f) length = 60f - z;
                    float height = 6f + (float)rng.NextDouble() * 9f;
                    float centreX = side * 13.5f;
                    var b = Box(group, $"Block {(side < 0 ? "L" : "R")}{n}", new Vector3(centreX, height / 2f, z + length / 2f),
                        new Vector3(13f, height, length), grey);
                    // Lit windows on the street-facing wall.
                    float face = side * 7f - side * 0.03f;
                    for (float wy = 2.2f; wy < height - 1f; wy += 3f)
                        for (float wz = z + 1.5f; wz < z + length - 1f; wz += 2.6f)
                            if (rng.NextDouble() < 0.35)
                                Box(b.transform.parent, "Window", new Vector3(face, wy, wz), new Vector3(0.06f, 1.1f, 1.3f), window, collider: false);
                    z += length + 1f;
                    n++;
                }
            }
            // Close the view beyond the cross street.
            Box(group, "Block Far L", new Vector3(-12f, 6f, 76f), new Vector3(16f, 12f, 8f), grey);
            Box(group, "Block Far R", new Vector3(12f, 8f, 76f), new Vector3(16f, 16f, 8f), grey);
        }

        static void ParkedCars(Transform parent)
        {
            var group = Group(parent, "Parked Cars");
            Car(group, "Parked Car 1", new Vector3(2.9f, 0f, 41f), 0f, grey); // clear of the spawn-to-crash view
            Car(group, "Parked Car 2", new Vector3(2.9f, 0f, 31f), 0f, grey);
            Car(group, "Parked Car 3", new Vector3(-2.9f, 0f, 22f), 180f, grey);
        }

        static GameObject Car(Transform parent, string name, Vector3 position, float yaw, Material body)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            root.layer = worldLayer;
            Box(root.transform, "Body", new Vector3(0f, 0.6f, 0f), new Vector3(1.8f, 0.8f, 4.3f), body, local: true);
            Box(root.transform, "Cabin", new Vector3(0f, 1.25f, -0.3f), new Vector3(1.6f, 0.55f, 2.2f), body, local: true);
            return root;
        }

        // ---------- streetlights ----------

        static void AddStreetlight(Transform parent, int index, Vector3 position, float side, bool dead, bool realSpot, WorldTuning tuning)
        {
            var root = new GameObject(dead ? "Streetlight Dead" : $"Streetlight {index}");
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            root.layer = worldLayer;
            root.AddComponent<Streetlight>().dead = dead;

            var post = new GameObject("Post").transform;
            post.SetParent(root.transform, false);
            if (dead) post.localRotation = Quaternion.Euler(0f, 0f, -side * 12f); // bent by the crash

            float headX = -side * 1.4f;
            Box(post, "Pole", new Vector3(0f, 2.75f, 0f), new Vector3(0.18f, 5.5f, 0.18f), grey, local: true);
            Box(post, "Arm", new Vector3(-side * 0.7f, 5.5f, 0f), new Vector3(1.4f, 0.1f, 0.1f), grey, local: true, collider: false);
            Box(post, "Head", new Vector3(headX, 5.45f, 0f), new Vector3(0.7f, 0.15f, 0.4f), dead ? deadHead : sodiumHead, local: true, collider: false);
            if (dead) return;

            var cone = new GameObject("Light Cone");
            cone.transform.SetParent(root.transform, false);
            cone.transform.localPosition = new Vector3(headX, 5.35f, 0f);
            cone.transform.localScale = new Vector3(2.6f, 5.35f, 2.6f);
            cone.AddComponent<MeshFilter>().sharedMesh = coneMesh;
            var r = cone.AddComponent<MeshRenderer>();
            r.sharedMaterial = coneSodium;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;

            var zone = new GameObject("Light Zone").AddComponent<LightZone>();
            zone.transform.SetParent(root.transform, false);
            zone.transform.localPosition = new Vector3(headX, 1f, 0f);
            zone.shape = LightZoneShape.Sphere;
            zone.intensity = tuning.streetlightZoneIntensity;
            zone.radius = tuning.streetlightZoneRadius;

            if (!realSpot) return;
            var spot = new GameObject("Spot Light").AddComponent<Light>();
            spot.transform.SetParent(root.transform, false);
            spot.transform.localPosition = new Vector3(headX, 5.3f, 0f);
            spot.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            spot.type = LightType.Spot;
            spot.color = new Color32(0xF0, 0x96, 0x2F, 0xFF);
            spot.intensity = tuning.spotIntensity;
            spot.range = tuning.spotRange;
            spot.spotAngle = 110f;
            spot.innerSpotAngle = 60f;
            spot.shadows = LightShadows.None;
        }

        // ---------- the crash ----------

        static ParticleSystem Crash(Transform parent, WorldTuning tuning)
        {
            var root = new GameObject("Crashed Sedan");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(PolePosition + new Vector3(0.6f, 0f, 1.5f), Quaternion.Euler(0f, 200f, 0f));
            root.layer = worldLayer;
            var t = root.transform;

            Box(t, "Rear Body", new Vector3(0f, 0.6f, -1.1f), new Vector3(1.8f, 0.8f, 2.4f), sedanPaint, local: true);
            Box(t, "Cabin", new Vector3(0f, 1.25f, -0.8f), new Vector3(1.6f, 0.55f, 1.9f), sedanPaint, local: true);
            var front = Box(t, "Crumpled Front", new Vector3(0.35f, 0.55f, 0.9f), new Vector3(1.8f, 0.7f, 1.5f), sedanPaint, local: true);
            front.transform.localRotation = Quaternion.Euler(0f, 28f, -4f);
            var bonnet = Box(t, "Bonnet Up", new Vector3(0.45f, 1.15f, 1.0f), new Vector3(1.6f, 0.05f, 1.3f), sedanPaint, local: true, collider: false);
            bonnet.transform.localRotation = Quaternion.Euler(-38f, 28f, 0f);
            var door = Box(t, "Door Open", new Vector3(1.45f, 0.75f, -0.1f), new Vector3(0.08f, 0.85f, 1.1f), sedanPaint, local: true);
            door.transform.localRotation = Quaternion.Euler(0f, 55f, 0f);
            Box(t, "Windscreen Broken", new Vector3(0.1f, 1.3f, 0.2f), new Vector3(1.5f, 0.5f, 0.05f), glass, local: true, collider: false)
                .transform.localRotation = Quaternion.Euler(-30f, 10f, 8f);

            var rng = new System.Random(7);
            var bits = Group(parent, "Glass And Debris");
            for (int i = 0; i < 26; i++)
            {
                bool isGlass = i < 18;
                var p = PolePosition + new Vector3((float)(rng.NextDouble() * 5 - 1), 0.17f, (float)(rng.NextDouble() * 6 - 1));
                if (p.x > -4f) p.y = 0.01f; // on the road, not the sidewalk
                float s = isGlass ? 0.06f + (float)rng.NextDouble() * 0.08f : 0.15f + (float)rng.NextDouble() * 0.3f;
                var bit = Box(bits, isGlass ? "Glass Bit" : "Debris Bit", p, new Vector3(s, 0.02f, s * 0.8f), isGlass ? glass : debris, collider: false);
                bit.transform.rotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);
            }

            return Smoke(t, tuning);
        }

        static ParticleSystem Smoke(Transform car, WorldTuning tuning)
        {
            var go = new GameObject("Engine Smoke");
            go.transform.SetParent(car, false);
            go.transform.localPosition = new Vector3(0.4f, 1.0f, 1.1f);
            go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.duration = 5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3.5f, 5.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.0f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new Color(0.55f, 0.56f, 0.58f, 0.45f);
            main.gravityModifier = -0.04f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = tuning.maxSmokeParticles;

            var emission = ps.emission;
            emission.rateOverTime = tuning.smokeRate;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 18f;
            shape.radius = 0.25f;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.2f));
            var colour = ps.colorOverLifetime;
            colour.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
            colour.color = fade;
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0.25f, 0.25f);
            vel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.z = new ParticleSystem.MinMaxCurve(0.1f, 0.1f);

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = SmokeMaterial();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        static Material SmokeMaterial()
        {
            var texPath = $"{Gen}/SmokePuff.png";
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(8f, 8f)) / 8f;
                    float a = Mathf.Clamp01(1f - d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
            File.WriteAllBytes(texPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(texPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "Smoke" };
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            return SaveMaterial(m, $"{Gen}/Smoke.mat");
        }

        static void PlayerCar(Transform parent)
        {
            var car = Car(parent, "Player Car Rust Bucket", new Vector3(2.9f, 0f, 8f), 0f, rust);
            Box(car.transform, "Primer Door", new Vector3(0.91f, 0.6f, 0.2f), new Vector3(0.02f, 0.6f, 1.0f), grey, local: true, collider: false);
            Box(parent, "Prop Bag", new Vector3(4.6f, 0.4f, 5.4f), new Vector3(0.8f, 0.5f, 0.5f), debris);
        }

        // ---------- helpers ----------

        static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = worldLayer;
            return go.transform;
        }

        static Transform Marker(Transform parent, string name, Vector3 position, Quaternion rotation)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation);
            return go.transform;
        }

        static GameObject Box(Transform parent, string name, Vector3 position, Vector3 size, Material material,
            bool local = false, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.layer = worldLayer;
            go.transform.SetParent(parent, false);
            if (local) go.transform.localPosition = position; else go.transform.position = position;
            go.transform.localScale = size;
            if (!collider) Object.DestroyImmediate(go.GetComponent<BoxCollider>());
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            return go;
        }

        static T Load<T>(string path) where T : Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) throw new System.Exception($"P1SceneBuilder: missing {path} (run PixelRenderBuilder.Build first)");
            return a;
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

        static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}")) AssetDatabase.CreateFolder(parent, name);
        }
    }
}
