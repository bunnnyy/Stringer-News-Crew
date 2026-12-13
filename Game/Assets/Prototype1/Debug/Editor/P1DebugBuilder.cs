using Stringer.Debugging;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Stringer.EditorTools
{
    /// <summary>Adds the perf probe (F3 overlay + CSV log, spec p1-perf-probe) to P1_Crash. Runs in BuildAll.P1.</summary>
    public static class P1DebugBuilder
    {
        const string ScenePath = "Assets/Scenes/P1_Crash.unity";
        const string FontPath = "Assets/Prototype1/UI/Fonts/VT323-Regular.ttf";

        public static void Build()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var old = GameObject.Find("Perf Probe");
            if (old != null) Object.DestroyImmediate(old);

            var go = new GameObject("Perf Probe", typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var textGo = new GameObject("Overlay", typeof(RectTransform)) { layer = go.layer };
            textGo.transform.SetParent(go.transform, false);
            var rt = (RectTransform)textGo.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-20f, 20f);
            rt.sizeDelta = new Vector2(420f, 120f);
            var text = textGo.AddComponent<Text>();
            text.font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            text.fontSize = 28;
            text.alignment = TextAnchor.LowerRight;
            text.color = new Color32(0x8F, 0xBF, 0x5A, 0xFF);
            text.raycastTarget = false;
            var shadow = textGo.AddComponent<Shadow>();
            shadow.effectColor = Color.black;
            shadow.effectDistance = new Vector2(2f, -2f);

            var probe = go.AddComponent<PerfProbe>();
            var so = new SerializedObject(probe);
            so.FindProperty("overlay").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene);
            Debug.Log("P1DebugBuilder: built.");
        }
    }
}
