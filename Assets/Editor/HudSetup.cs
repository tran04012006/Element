using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tao Canvas HUD: 2 thanh mau lon (Monk ben trai, Water ben phai), ten va dong ho o giua.
// HUD da co thi khong tao lai, de giu chinh sua tay. Muon tao lai tu dau thi xoa object HUD roi chay menu.
public static class HudSetup
{
    private const string ObjectName = "HUD";
    private const string FontPath = "Assets/Fonts/PressStart2P-Regular.ttf";

    private static readonly Color Dark = new Color32(20, 20, 42, 255);
    private static readonly Color Frame = new Color32(240, 236, 240, 255);
    private static readonly Color Empty = new Color32(46, 34, 50, 255);

    [MenuItem("Tools/Setup HUD")]
    public static void Setup()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("Hay thoat Play Mode truoc, neu khong scene se khong duoc luu");
            return;
        }

        PlayerHealth player = Object.FindAnyObjectByType<PlayerHealth>();
        EnemyHealth enemy = Object.FindAnyObjectByType<EnemyHealth>();
        if (player == null || enemy == null)
        {
            Debug.LogError("Scene phai co san mot PlayerHealth va mot EnemyHealth");
            return;
        }

        Font font = LoadFont();
        if (font == null)
        {
            Debug.LogError($"Khong tim thay font: {FontPath}");
            return;
        }

        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name != ObjectName) continue;

            Selection.activeGameObject = root;
            Debug.LogWarning("HUD da co trong scene, khong tao lai. Xoa no truoc neu muon tao moi", root);
            return;
        }

        GameObject hud = CreateCanvas();
        Transform parent = hud.transform;

        CreateBar(parent, "MonkBar", player.gameObject, true, 0.013f, 0.43f,
            new Color32(255, 153, 51, 255), new Color32(200, 72, 28, 255));
        CreateBar(parent, "WaterBar", enemy.gameObject, false, 0.57f, 0.987f,
            new Color32(98, 217, 255, 255), new Color32(31, 91, 219, 255));

        CreateLabel(parent, "MonkName", "MONK", font, 32, 4f, TextAnchor.UpperLeft, 0.013f, -80f);
        CreateLabel(parent, "WaterName", "WATER", font, 32, 4f, TextAnchor.UpperRight, 0.987f, -80f);

        Text timerLabel = CreateLabel(parent, "Timer", "99", font, 56, 6f, TextAnchor.UpperCenter, 0.5f, -16f);
        HudTimer timer = timerLabel.gameObject.AddComponent<HudTimer>();
        timer.label = timerLabel;
        timer.fighters = new[] { player.gameObject, enemy.gameObject };

        Undo.RegisterCreatedObjectUndo(hud, "Setup HUD");
        DisableWorldBar(player.gameObject);
        DisableWorldBar(enemy.gameObject);

        Selection.activeGameObject = hud;
        EditorSceneManager.MarkSceneDirty(hud.scene);
        Debug.Log("Da tao HUD. Nho luu scene (Ctrl+S)", hud);
    }

    private static Font LoadFont()
    {
        // tat khu rang cua de chu pixel sac net
        if (AssetImporter.GetAtPath(FontPath) is TrueTypeFontImporter importer
            && importer.fontRenderingMode != FontRenderingMode.HintedRaster)
        {
            importer.fontRenderingMode = FontRenderingMode.HintedRaster;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Font>(FontPath);
    }

    private static GameObject CreateCanvas()
    {
        var hud = new GameObject(ObjectName, typeof(Canvas), typeof(CanvasScaler));
        hud.layer = LayerMask.NameToLayer("UI");

        Canvas canvas = hud.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = hud.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return hud;
    }

    // Vien toi > vien trang > nen > vet trang > mau (2 dai)
    private static void CreateBar(Transform parent, string name, GameObject target, bool anchorRight,
        float left, float right, Color top, Color bottom)
    {
        RectTransform root = CreateImage(parent, name, Dark).rectTransform;
        root.anchorMin = new Vector2(left, 1f);
        root.anchorMax = new Vector2(right, 1f);
        root.pivot = new Vector2(0.5f, 1f);
        root.sizeDelta = new Vector2(0f, 56f);
        root.anchoredPosition = new Vector2(0f, -16f);

        Image frame = CreateImage(root, "Frame", Frame);
        Stretch(frame.rectTransform, 0f, 1f, 4f);
        Image empty = CreateImage(frame.transform, "Empty", Empty);
        Stretch(empty.rectTransform, 0f, 1f, 4f);
        Image trail = CreateImage(empty.transform, "Trail", Color.white);
        Stretch(trail.rectTransform, 0f, 1f, 0f);

        RectTransform fill = CreateRect(empty.transform, "Fill");
        Stretch(fill, 0f, 1f, 0f);
        Image bottomStrip = CreateImage(fill, "Bottom", bottom);
        Stretch(bottomStrip.rectTransform, 0f, 0.4f, 0f);
        Image topStrip = CreateImage(fill, "Top", top);
        Stretch(topStrip.rectTransform, 0.4f, 1f, 0f);

        HudHealthBar bar = root.gameObject.AddComponent<HudHealthBar>();
        bar.target = target;
        bar.anchorRight = anchorRight;
        bar.fill = fill;
        bar.trail = trail.rectTransform;
        bar.topStrip = topStrip;
        bar.normalColor = top;
    }

    private static Text CreateLabel(Transform parent, string name, string content, Font font, int size,
        float outlineSize, TextAnchor alignment, float anchorX, float y)
    {
        RectTransform rect = CreateRect(parent, name);
        float pivotX = alignment == TextAnchor.UpperLeft ? 0f : alignment == TextAnchor.UpperRight ? 1f : 0.5f;
        rect.anchorMin = rect.anchorMax = new Vector2(anchorX, 1f);
        rect.pivot = new Vector2(pivotX, 1f);
        rect.sizeDelta = new Vector2(400f, size + 8f);
        rect.anchoredPosition = new Vector2(0f, y);

        Text text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.text = content;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;

        Outline outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = Dark;
        outline.effectDistance = new Vector2(outlineSize, -outlineSize);
        return text;
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        Image image = CreateRect(parent, name).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform CreateRect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static void Stretch(RectTransform rect, float minY, float maxY, float padding)
    {
        rect.anchorMin = new Vector2(0f, minY);
        rect.anchorMax = new Vector2(1f, maxY);
        rect.offsetMin = new Vector2(padding, padding);
        rect.offsetMax = new Vector2(-padding, -padding);
    }

    private static void DisableWorldBar(GameObject character)
    {
        if (!character.TryGetComponent(out WorldHealthBar bar)) return;

        Undo.RecordObject(bar, "Setup HUD");
        bar.enabled = false;
        PrefabUtility.RecordPrefabInstancePropertyModifications(bar);
    }
}
