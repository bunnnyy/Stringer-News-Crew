using System.Collections.Generic;
using System.IO;
using Stringer.Render;
using Stringer.Shared;
using Stringer.Staging;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Stringer.EditorTools
{
    /// <summary>
    /// The adult crash victim (ragdoll), the stain, the prop bag's contents and the scene's shot subjects
    /// (spec p1-victim-props). Runs after P1StagingBuilder (BuildAll.P1). No children, ever: the victim is an adult.
    /// </summary>
    public static class P1PropsBuilder
    {
        const string Dir = "Assets/Prototype1/Staging";
        const string Gen = Dir + "/Generated";
        const string CatalogPath = Dir + "/Tuning/PropCatalog.asset";
        const string StagingTuningPath = Dir + "/Tuning/StagingTuning.asset";
        const string RenderGen = "Assets/Prototype1/Render/Generated";
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";

        static readonly Vector3 VictimPosition = new Vector3(-1.4f, 0f, 35.2f);
        static readonly Vector3 PropsOrigin = new Vector3(5.6f, 0.15f, 3.6f); // sidewalk beside the prop bag
        static readonly Vector3 VictimShotEye = new Vector3(0.6f, 2.6f, 32.3f);
        static readonly Vector3 PropsShotEye = new Vector3(4.6f, 2.0f, 2.2f);

        static int propsLayer, victimLayer;

        public static void Build()
        {
            propsLayer = LayerMask.NameToLayer("Props");
            victimLayer = LayerMask.NameToLayer("Victim");
            if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Dir, "Generated");
            var catalog = Catalog();
            var tuning = AssetDatabase.LoadAssetAtPath<StagingTuning>(StagingTuningPath);

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            catalog = AssetDatabase.LoadAssetAtPath<PropCatalog>(CatalogPath); // opening a scene can drop the loaded copy
            tuning = AssetDatabase.LoadAssetAtPath<StagingTuning>(StagingTuningPath);
            foreach (var name in new[] { "Victim", "Victim Stain", "Props", "Flare Light" })
            {
                var old = GameObject.Find(name);
                if (old != null) Object.DestroyImmediate(old);
            }

            Victim(catalog, tuning);
            Props(catalog);
            SceneSubjects(catalog);
            FlareLightObject(tuning);

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("P1PropsBuilder: built.");
        }

        /// <summary>Picture proof: the victim by the wreck, and the props laid out by the car.</summary>
        public static void Shots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var controller = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = controller.GetComponent<Camera>();
            const int w = 1920, h = 1080;
            controller.ApplyNow(controller.Tuning.pixelScale, w, h);
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(6f, true, true);
            // Light the flares for the picture, as a first grab would.
            foreach (var f in Object.FindObjectsByType<RoadFlare>(FindObjectsSortMode.None))
            {
                if (f.name == "Road Flare 2") f.transform.position = VictimPosition + new Vector3(0.9f, 0.05f, -0.9f); // staged for the picture only
                else if (f.name != "Road Flare 1") continue;
                var so = new SerializedObject(f);
                var glow = (Transform)so.FindProperty("glow").objectReferenceValue;
                ((Renderer)so.FindProperty("tip").objectReferenceValue).sharedMaterial = (Material)so.FindProperty("litMaterial").objectReferenceValue;
                glow.gameObject.SetActive(true);
                glow.SetPositionAndRotation(f.transform.position + Vector3.up * 0.15f, Quaternion.identity);
            }

            camera.transform.SetPositionAndRotation(VictimShotEye, Quaternion.LookRotation(VictimPosition + Vector3.up * 0.2f - VictimShotEye));
            var victim = RenderShot.Render(camera, w, h);
            var props = PropsOrigin + new Vector3(0.5f, 0f, 1.6f);
            camera.transform.SetPositionAndRotation(PropsShotEye, Quaternion.LookRotation(props - PropsShotEye));
            var propShot = RenderShot.Render(camera, w, h);

            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));
            RenderShot.Save(victim, Path.Combine(outDir, "p1-victim-props-victim.png"));
            RenderShot.Save(propShot, Path.Combine(outDir, "p1-victim-props-props.png"));
            RenderShot.Save(RenderShot.SideBySide(new[] { victim, propShot }, 32, Color.black), Path.Combine(outDir, "p1-victim-props.png"));
        }

        // ---------- catalog ----------

        static PropCatalog Catalog()
        {
            var c = AssetDatabase.LoadAssetAtPath<PropCatalog>(CatalogPath);
            if (c != null) return c;
            c = ScriptableObject.CreateInstance<PropCatalog>();
            c.props = new List<PropEntry>
            {
                Entry(PropId.TeddyBear, "Teddy Bear", ShotCategory.Tragedy, 3, 0.4f, ShotFlags.FamilyProp),
                Entry(PropId.SmallShoe, "Small Shoe", ShotCategory.Tragedy, 3, 0.3f, ShotFlags.FamilyProp),
                Entry(PropId.JuiceBox, "Juice Box", ShotCategory.Tragedy, 1, 0.2f, ShotFlags.FamilyProp),
                Entry(PropId.CarSeat, "Car Seat", ShotCategory.Tragedy, 4, 6f, ShotFlags.FamilyAnchor),
                Entry(PropId.RoadFlare, "Road Flare", ShotCategory.Spectacle, 3, 1f, ShotFlags.None, 3),
                Entry(PropId.ClampLight, "Clamp Light", ShotCategory.Spectacle, 0, 2f, ShotFlags.None, 1, false),
                Entry(PropId.GasCan, "Gas Can", ShotCategory.Spectacle, 2, 5f, ShotFlags.None),
                Entry(PropId.SpilledHandbag, "Spilled Handbag", ShotCategory.Crime, 2, 1.5f, ShotFlags.None),
            };
            AssetDatabase.CreateAsset(c, CatalogPath);
            return c;
        }

        static PropEntry Entry(PropId id, string name, ShotCategory cat, float value, float mass, ShotFlags flags,
            int count = 1, bool subject = true) =>
            new PropEntry { id = id, displayName = name, category = cat, baseValue = value, massKg = mass, flags = flags, count = count, isSubject = subject };

        // ---------- victim ----------

        static void Victim(PropCatalog catalog, StagingTuning tuning)
        {
            var clothes = Lit("VictimClothes", new Color(0.62f, 0.64f, 0.68f)); // pale shirt reads at night
            var trousers = Lit("VictimTrousers", new Color(0.2f, 0.2f, 0.22f));
            var skin = Lit("VictimSkin", new Color(0.6f, 0.5f, 0.44f));

            var root = new GameObject("Victim") { layer = victimLayer };
            root.transform.SetPositionAndRotation(VictimPosition, Quaternion.Euler(0f, 25f, 0f));

            // Lying on the back along local +X (head end). Masses are shares of the catalog's 75 kg.
            float m = catalog.victimMassKg / 75f;
            var pelvis = Bone(root, "Pelvis", PrimitiveType.Cube, new Vector3(0f, 0.12f, 0f), new Vector3(0.26f, 0.2f, 0.34f), false, 12f * m, trousers);
            var chest = Bone(root, "Chest", PrimitiveType.Cube, new Vector3(0.4f, 0.13f, 0f), new Vector3(0.48f, 0.22f, 0.4f), false, 26f * m, clothes);
            var head = Bone(root, "Head", PrimitiveType.Sphere, new Vector3(0.78f, 0.12f, 0f), new Vector3(0.23f, 0.23f, 0.23f), false, 5f * m, skin);
            var upperArmL = Bone(root, "Upper Arm L", PrimitiveType.Capsule, new Vector3(0.45f, 0.07f, 0.27f), new Vector3(0.1f, 0.15f, 0.1f), true, 2.5f * m, clothes);
            var upperArmR = Bone(root, "Upper Arm R", PrimitiveType.Capsule, new Vector3(0.45f, 0.07f, -0.27f), new Vector3(0.1f, 0.15f, 0.1f), true, 2.5f * m, clothes);
            var forearmL = Bone(root, "Forearm L", PrimitiveType.Capsule, new Vector3(0.15f, 0.06f, 0.31f), new Vector3(0.09f, 0.14f, 0.09f), true, 1.5f * m, skin);
            var forearmR = Bone(root, "Forearm R", PrimitiveType.Capsule, new Vector3(0.15f, 0.06f, -0.31f), new Vector3(0.09f, 0.14f, 0.09f), true, 1.5f * m, skin);
            var thighL = Bone(root, "Thigh L", PrimitiveType.Capsule, new Vector3(-0.36f, 0.09f, 0.11f), new Vector3(0.15f, 0.23f, 0.15f), true, 7.5f * m, trousers);
            var thighR = Bone(root, "Thigh R", PrimitiveType.Capsule, new Vector3(-0.36f, 0.09f, -0.11f), new Vector3(0.15f, 0.23f, 0.15f), true, 7.5f * m, trousers);
            var shinL = Bone(root, "Shin L", PrimitiveType.Capsule, new Vector3(-0.82f, 0.07f, 0.12f), new Vector3(0.12f, 0.22f, 0.12f), true, 4.5f * m, trousers);
            var shinR = Bone(root, "Shin R", PrimitiveType.Capsule, new Vector3(-0.82f, 0.07f, -0.12f), new Vector3(0.12f, 0.22f, 0.12f), true, 4.5f * m, trousers);

            Joint(chest, pelvis, new Vector3(0.14f, 0.12f, 0f));
            Joint(head, chest, new Vector3(0.65f, 0.12f, 0f));
            Joint(upperArmL, chest, new Vector3(0.6f, 0.08f, 0.25f));
            Joint(upperArmR, chest, new Vector3(0.6f, 0.08f, -0.25f));
            Joint(forearmL, upperArmL, new Vector3(0.3f, 0.07f, 0.29f));
            Joint(forearmR, upperArmR, new Vector3(0.3f, 0.07f, -0.29f));
            Joint(thighL, pelvis, new Vector3(-0.12f, 0.1f, 0.11f));
            Joint(thighR, pelvis, new Vector3(-0.12f, 0.1f, -0.11f));
            Joint(shinL, thighL, new Vector3(-0.59f, 0.08f, 0.12f));
            Joint(shinR, thighR, new Vector3(-0.59f, 0.08f, -0.12f));

            var bones = new[] { pelvis, chest, head, upperArmL, upperArmR, forearmL, forearmR, thighL, thighR, shinL, shinR };
            var limbs = new Grabbable[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                limbs[i] = bones[i].gameObject.AddComponent<Grabbable>();
                limbs[i].isBody = true;
                limbs[i].massGroup = root.transform;
            }

            var ragdoll = root.AddComponent<Ragdoll>();
            var so = new SerializedObject(ragdoll);
            so.FindProperty("tuning").objectReferenceValue = tuning;
            SetArray(so.FindProperty("bodies"), bones);
            SetArray(so.FindProperty("limbs"), limbs);
            so.ApplyModifiedPropertiesWithoutUndo();

            var subject = root.AddComponent<ShotSubject>();
            subject.category = ShotCategory.Tragedy;
            subject.baseValue = catalog.victimValue;
            subject.aimPoint = chest.transform;

            // Dark stain (not red) under the torso: a flat quad, no decal projector.
            var stain = GameObject.CreatePrimitive(PrimitiveType.Quad);
            stain.name = "Victim Stain";
            Object.DestroyImmediate(stain.GetComponent<Collider>());
            stain.transform.SetPositionAndRotation(VictimPosition + new Vector3(0.1f, 0.004f, 0f), Quaternion.Euler(90f, 25f, 0f));
            stain.transform.localScale = new Vector3(1.5f, 0.95f, 1f);
            var sr = stain.GetComponent<MeshRenderer>();
            sr.sharedMaterial = Unlit("VictimStain", new Color(0.05f, 0.045f, 0.045f));
            sr.shadowCastingMode = ShadowCastingMode.Off;
        }

        static Rigidbody Bone(GameObject root, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, bool alongX,
            float mass, Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.layer = victimLayer;
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPos;
            if (alongX) go.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = mass;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.isKinematic = true;
            return rb;
        }

        static void Joint(Rigidbody child, Rigidbody parent, Vector3 rootLocalAnchor)
        {
            var j = child.gameObject.AddComponent<CharacterJoint>();
            j.connectedBody = parent;
            j.anchor = child.transform.InverseTransformPoint(child.transform.parent.TransformPoint(rootLocalAnchor));
            j.autoConfigureConnectedAnchor = true;
            j.lowTwistLimit = new SoftJointLimit { limit = -25f };
            j.highTwistLimit = new SoftJointLimit { limit = 35f };
            j.swing1Limit = new SoftJointLimit { limit = 45f };
            j.swing2Limit = new SoftJointLimit { limit = 35f };
            j.enableProjection = true;
        }

        // ---------- props ----------

        static void Props(PropCatalog catalog)
        {
            var root = new GameObject("Props");
            var set = root.AddComponent<PropSet>();
            var tags = new List<PropTag>();
            var coneMesh = AssetDatabase.LoadAssetAtPath<Mesh>(PixelRenderBuilder.ConeMeshPath);

            var fur = Lit("PropTeddyFur", new Color(0.45f, 0.33f, 0.22f));
            var shoe = Lit("PropShoe", new Color(0.5f, 0.2f, 0.2f));
            var juice = Lit("PropJuice", new Color(0.75f, 0.62f, 0.25f));
            var seat = Lit("PropCarSeat", new Color(0.18f, 0.2f, 0.26f));
            var flareBody = Lit("PropFlareBody", new Color(0.55f, 0.12f, 0.1f));
            var flareOut = Lit("PropFlareOut", new Color(0.15f, 0.12f, 0.12f));
            var metal = Lit("PropMetal", new Color(0.35f, 0.35f, 0.37f));
            var gas = Lit("PropGasCan", new Color(0.55f, 0.15f, 0.12f));
            var bag = Lit("PropHandbag", new Color(0.32f, 0.22f, 0.16f));
            var flareLit = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/EmissiveFlareRed.mat");
            var coneFlare = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/ConeFlareRed.mat");
            var coneClamp = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/ConeClampWhite.mat");
            var lens = AssetDatabase.LoadAssetAtPath<Material>($"{RenderGen}/EmissiveLitWindow.mat");

            Vector3 Slot(float x, float z) => PropsOrigin + new Vector3(x, 0f, z);

            var teddy = Prop(root, catalog, PropId.TeddyBear, Slot(0f, 0f), tags);
            Shape(teddy, PrimitiveType.Sphere, new Vector3(0f, 0.11f, 0f), new Vector3(0.2f, 0.22f, 0.16f), fur);
            Shape(teddy, PrimitiveType.Sphere, new Vector3(0f, 0.28f, 0f), new Vector3(0.15f, 0.14f, 0.14f), fur);
            Shape(teddy, PrimitiveType.Sphere, new Vector3(0.06f, 0.35f, 0f), new Vector3(0.05f, 0.05f, 0.04f), fur, false);
            Shape(teddy, PrimitiveType.Sphere, new Vector3(-0.06f, 0.35f, 0f), new Vector3(0.05f, 0.05f, 0.04f), fur, false);

            var smallShoe = Prop(root, catalog, PropId.SmallShoe, Slot(0.5f, 0.1f), tags);
            Shape(smallShoe, PrimitiveType.Cube, new Vector3(0f, 0.025f, 0f), new Vector3(0.07f, 0.05f, 0.15f), shoe);
            Shape(smallShoe, PrimitiveType.Cube, new Vector3(0f, 0.06f, -0.04f), new Vector3(0.065f, 0.05f, 0.07f), shoe);

            var juiceBox = Prop(root, catalog, PropId.JuiceBox, Slot(0.9f, 0f), tags);
            Shape(juiceBox, PrimitiveType.Cube, new Vector3(0f, 0.05f, 0f), new Vector3(0.06f, 0.1f, 0.04f), juice);

            var carSeat = Prop(root, catalog, PropId.CarSeat, Slot(0.1f, 0.8f), tags);
            Shape(carSeat, PrimitiveType.Cube, new Vector3(0f, 0.08f, 0f), new Vector3(0.42f, 0.16f, 0.46f), seat);
            Shape(carSeat, PrimitiveType.Cube, new Vector3(0f, 0.36f, -0.2f), new Vector3(0.42f, 0.48f, 0.08f), seat)
                .transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            Shape(carSeat, PrimitiveType.Cube, new Vector3(0.2f, 0.26f, 0f), new Vector3(0.04f, 0.2f, 0.4f), seat, false);
            Shape(carSeat, PrimitiveType.Cube, new Vector3(-0.2f, 0.26f, 0f), new Vector3(0.04f, 0.2f, 0.4f), seat, false);

            for (int i = 0; i < 3; i++)
            {
                var flare = Prop(root, catalog, PropId.RoadFlare, Slot(0.7f + i * 0.14f, 1.0f), tags, $" {i + 1}");
                Shape(flare, PrimitiveType.Cylinder, new Vector3(0f, 0.025f, 0f), new Vector3(0.045f, 0.13f, 0.045f), flareBody)
                    .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                var tip = Shape(flare, PrimitiveType.Cylinder, new Vector3(0f, 0.025f, 0.14f), new Vector3(0.047f, 0.012f, 0.047f), flareOut, false);
                tip.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                var glow = new GameObject("Flare Glow " + (i + 1));
                glow.transform.SetParent(root.transform, false);
                glow.AddComponent<MeshFilter>().sharedMesh = coneMesh;
                var gr = glow.AddComponent<MeshRenderer>();
                gr.sharedMaterial = coneFlare;
                gr.shadowCastingMode = ShadowCastingMode.Off;
                glow.transform.localScale = new Vector3(1.8f, 0.15f, 1.8f); // flat: a red pool of light on the ground
                glow.SetActive(false);

                var zone = new GameObject("Flare Light Zone").AddComponent<LightZone>();
                zone.transform.SetParent(flare.transform, false);
                zone.shape = LightZoneShape.Sphere;

                var f = flare.AddComponent<RoadFlare>();
                var so = new SerializedObject(f);
                so.FindProperty("catalog").objectReferenceValue = catalog;
                so.FindProperty("tip").objectReferenceValue = tip.GetComponent<Renderer>();
                so.FindProperty("litMaterial").objectReferenceValue = flareLit;
                so.FindProperty("outMaterial").objectReferenceValue = flareOut;
                so.FindProperty("glow").objectReferenceValue = glow.transform;
                so.FindProperty("zone").objectReferenceValue = zone;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var clamp = Prop(root, catalog, PropId.ClampLight, Slot(1.3f, 0.5f), tags);
            clamp.transform.rotation = Quaternion.Euler(0f, 0f, 0f); // aimed along the laid-out props
            Shape(clamp, PrimitiveType.Cube, new Vector3(0f, 0.08f, 0f), new Vector3(0.14f, 0.16f, 0.18f), metal);
            Shape(clamp, PrimitiveType.Cylinder, new Vector3(0f, 0.1f, 0.1f), new Vector3(0.13f, 0.02f, 0.13f), lens, false)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var beam = new GameObject("Clamp Light Cone");
            beam.transform.SetParent(clamp.transform, false);
            beam.transform.localPosition = new Vector3(0f, 0.1f, 0.12f);
            beam.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // cone axis -Y onto +Z
            beam.transform.localScale = new Vector3(1.6f, 4f, 1.6f);
            beam.AddComponent<MeshFilter>().sharedMesh = coneMesh;
            var br = beam.AddComponent<MeshRenderer>();
            br.sharedMaterial = coneClamp;
            br.shadowCastingMode = ShadowCastingMode.Off;
            var spot = new GameObject("Clamp Spot Light").AddComponent<Light>();
            spot.transform.SetParent(clamp.transform, false);
            spot.transform.localPosition = new Vector3(0f, 0.1f, 0.12f);
            spot.type = LightType.Spot;
            spot.color = new Color(0.9f, 0.92f, 1f);
            spot.intensity = catalog.clampSpotIntensity;
            spot.range = catalog.clampRange;
            spot.spotAngle = 50f;
            spot.shadows = LightShadows.None;
            var clampZone = new GameObject("Clamp Light Zone").AddComponent<LightZone>();
            clampZone.transform.SetParent(clamp.transform, false);
            clampZone.transform.localPosition = new Vector3(0f, 0.1f, 0.12f);
            clampZone.shape = LightZoneShape.Cone;
            clampZone.radius = catalog.clampRange;
            clampZone.intensity = catalog.clampZoneIntensity;
            clampZone.coneAngle = 25f;

            var gasCan = Prop(root, catalog, PropId.GasCan, Slot(-0.4f, 1.5f), tags);
            Shape(gasCan, PrimitiveType.Cube, new Vector3(0f, 0.15f, 0f), new Vector3(0.18f, 0.3f, 0.3f), gas);
            Shape(gasCan, PrimitiveType.Cube, new Vector3(0f, 0.33f, 0f), new Vector3(0.03f, 0.05f, 0.2f), gas, false);

            var handbag = Prop(root, catalog, PropId.SpilledHandbag, Slot(0.5f, 1.7f), tags);
            handbag.transform.rotation = Quaternion.Euler(0f, 0f, 80f); // tipped over
            Shape(handbag, PrimitiveType.Cube, new Vector3(0f, 0.1f, 0f), new Vector3(0.3f, 0.2f, 0.1f), bag);
            Shape(handbag, PrimitiveType.Cube, new Vector3(0f, 0.23f, 0f), new Vector3(0.2f, 0.03f, 0.02f), bag, false);

            var so2 = new SerializedObject(set);
            so2.FindProperty("catalog").objectReferenceValue = catalog;
            SetArray(so2.FindProperty("props"), tags.ToArray());
            so2.ApplyModifiedPropertiesWithoutUndo();
        }

        static GameObject Prop(GameObject parent, PropCatalog catalog, PropId id, Vector3 position, List<PropTag> tags, string suffix = "")
        {
            var entry = catalog.Find(id);
            var go = new GameObject(entry.displayName + suffix) { layer = propsLayer };
            go.transform.SetParent(parent.transform, false);
            go.transform.position = position;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = entry.massKg;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            go.AddComponent<Grabbable>();
            var tag = go.AddComponent<PropTag>();
            tag.id = id;
            tags.Add(tag);
            if (entry.isSubject)
            {
                var s = go.AddComponent<ShotSubject>();
                s.category = entry.category;
                s.baseValue = entry.baseValue;
                s.flags = entry.flags;
            }
            return go;
        }

        static GameObject Shape(GameObject prop, PrimitiveType type, Vector3 localPos, Vector3 scale, Material m, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = type.ToString();
            go.layer = propsLayer;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            else if (type == PrimitiveType.Cylinder) // mesh-free collider for the dynamic body
            {
                Object.DestroyImmediate(go.GetComponent<Collider>());
                go.AddComponent<CapsuleCollider>();
            }
            go.transform.SetParent(prop.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        /// <summary>The scene's one real flare light (spec p1-flare-light), off until a flare burns.</summary>
        static void FlareLightObject(StagingTuning tuning)
        {
            var go = new GameObject("Flare Light");
            var lamp = go.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color32(0xE0, 0x31, 0x2B, 0xFF);
            lamp.range = tuning.flareLightRange;
            lamp.intensity = tuning.flareLightIntensity;
            lamp.shadows = LightShadows.None;
            lamp.enabled = false;
            var f = go.AddComponent<FlareLight>();
            var so = new SerializedObject(f);
            so.FindProperty("tuning").objectReferenceValue = tuning;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Picture proof for p1-flare-light: the victim corner with one lit flare, light off then on.</summary>
        public static void FlareShots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var controller = Object.FindFirstObjectByType<PixelRenderController>();
            var camera = controller.GetComponent<Camera>();
            const int w = 1920, h = 1080;
            controller.ApplyNow(controller.Tuning.pixelScale, w, h);
            var tuning = AssetDatabase.LoadAssetAtPath<StagingTuning>(StagingTuningPath);
            RoadFlare flare = null;
            foreach (var f in Object.FindObjectsByType<RoadFlare>(FindObjectsSortMode.None)) if (f.name == "Road Flare 1") flare = f;
            flare.transform.position = VictimPosition + new Vector3(0.9f, 0.05f, -0.9f);
            var fso = new SerializedObject(flare);
            ((Renderer)fso.FindProperty("tip").objectReferenceValue).sharedMaterial = (Material)fso.FindProperty("litMaterial").objectReferenceValue;
            var glow = (Transform)fso.FindProperty("glow").objectReferenceValue;
            glow.gameObject.SetActive(true);
            glow.SetPositionAndRotation(flare.transform.position + Vector3.up * 0.15f, Quaternion.identity);
            camera.transform.SetPositionAndRotation(VictimShotEye, Quaternion.LookRotation(VictimPosition + Vector3.up * 0.2f - VictimShotEye));

            var lamp = GameObject.Find("Flare Light").GetComponent<Light>();
            lamp.enabled = false;
            var off = RenderShot.Render(camera, w, h);
            lamp.transform.position = flare.transform.position + Vector3.up * tuning.flareLightHeight;
            lamp.intensity = tuning.flareLightIntensity;
            lamp.range = tuning.flareLightRange;
            lamp.enabled = true;
            var on = RenderShot.Render(camera, w, h);
            var outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../tools/_state/proof"));
            RenderShot.Save(RenderShot.SideBySide(new[] { off, on }, 32, Color.black), Path.Combine(outDir, "p1-flare-light.png"));
        }

        // ---------- scene subjects ----------

        static void SceneSubjects(PropCatalog catalog)
        {
            var wreck = GameObject.Find("Crashed Sedan");
            if (wreck != null)
            {
                var s = wreck.GetComponent<ShotSubject>();
                if (s == null) s = wreck.AddComponent<ShotSubject>();
                s.category = ShotCategory.Spectacle;
                s.baseValue = catalog.wreckValue;
                s.flags = ShotFlags.Wreck;
            }
            var smoke = GameObject.Find("Engine Smoke");
            if (smoke != null)
            {
                var s = smoke.GetComponent<ShotSubject>();
                if (s == null) s = smoke.AddComponent<ShotSubject>();
                s.category = ShotCategory.Spectacle;
                s.baseValue = catalog.smokeValue;
            }
        }

        // ---------- helpers ----------

        static void SetArray(SerializedProperty array, Object[] values)
        {
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        static Material Lit(string name, Color colour) =>
            Save(new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true }, colour, 0.2f);

        static Material Unlit(string name, Color colour) =>
            Save(new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name, enableInstancing = true }, colour, -1f);

        static Material Save(Material m, Color colour, float smoothness)
        {
            m.SetColor("_BaseColor", colour);
            if (smoothness >= 0f) m.SetFloat("_Smoothness", smoothness);
            var path = $"{Gen}/{m.name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) { AssetDatabase.CreateAsset(m, path); return m; }
            existing.shader = m.shader;
            existing.CopyPropertiesFromMaterial(m);
            EditorUtility.SetDirty(existing);
            return existing;
        }
    }
}
