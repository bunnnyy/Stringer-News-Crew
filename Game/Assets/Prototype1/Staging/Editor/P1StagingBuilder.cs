using Stringer.Staging;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Grab and tape (spec p1-grab-tape): tuning, tape material, and the Grabber + "TAPE n" label on the Player
    /// prefab. Runs after P1PlayerBuilder (BuildAll.P1).
    /// </summary>
    public static class P1StagingBuilder
    {
        const string Dir = "Assets/Prototype1/Staging";
        const string Gen = Dir + "/Generated";
        const string TuningPath = Dir + "/Tuning/StagingTuning.asset";

        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(Gen)) AssetDatabase.CreateFolder(Dir, "Generated");
            if (!AssetDatabase.IsValidFolder(Dir + "/Tuning")) AssetDatabase.CreateFolder(Dir, "Tuning");
            var tuning = AssetDatabase.LoadAssetAtPath<StagingTuning>(TuningPath);
            if (tuning == null)
            {
                tuning = ScriptableObject.CreateInstance<StagingTuning>();
                AssetDatabase.CreateAsset(tuning, TuningPath);
            }
            var tape = TapeMaterial();

            var root = PrefabUtility.LoadPrefabContents(P1PlayerBuilder.PrefabPath);
            try
            {
                var grabber = root.GetComponent<Grabber>();
                if (grabber == null) grabber = root.AddComponent<Grabber>();
                var label = TapeLabel(root.transform.Find("Centre Dot"));
                var so = new SerializedObject(grabber);
                so.FindProperty("tuning").objectReferenceValue = tuning;
                so.FindProperty("tapeMaterial").objectReferenceValue = tape;
                so.FindProperty("tapeLabel").objectReferenceValue = label;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, P1PlayerBuilder.PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("P1StagingBuilder: built.");
        }

        static TapeCounterLabel TapeLabel(Transform canvas)
        {
            var old = canvas.Find("Tape Count");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject("Tape Count", typeof(RectTransform));
            go.layer = canvas.gameObject.layer;
            go.transform.SetParent(canvas, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -10f);
            rt.sizeDelta = new Vector2(160f, 24f);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 16;
            text.alignment = TextAnchor.UpperCenter;
            text.color = new Color32(0xE6, 0xE0, 0xD2, 0xCC);
            text.raycastTarget = false;
            text.text = "TAPE 10";
            var label = go.AddComponent<TapeCounterLabel>();
            var so = new SerializedObject(label);
            so.FindProperty("text").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
            return label;
        }

        static Material TapeMaterial()
        {
            var path = $"{Gen}/GafferTape.mat";
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "GafferTape", enableInstancing = true };
            m.SetColor("_BaseColor", new Color(0.42f, 0.43f, 0.45f));
            m.SetFloat("_Smoothness", 0.45f);
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing == null) { AssetDatabase.CreateAsset(m, path); return m; }
            existing.CopyPropertiesFromMaterial(m);
            EditorUtility.SetDirty(existing);
            return existing;
        }
    }
}
