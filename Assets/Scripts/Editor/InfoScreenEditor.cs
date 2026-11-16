using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

[CustomEditor(typeof(InfoScreen))]
public class InfoScreenEditor : Editor
{
    private bool showItemPositioning = true;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        InfoScreen infoScreen = (InfoScreen)target;

        DrawInfoItemPositioning(infoScreen);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField("UI Generator", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Pilih objek InfoScreen lalu geser handle InfoPanel di Scene View, " +
            "atau atur posisi/ukuran lalu klik Apply Panel Settings. " +
            "Atur, tambah, atau hapus Info Items lalu klik Generate UI untuk memperbarui isi panel.",
            MessageType.Info
        );

        EditorGUILayout.Space(5);

        GUIStyle generateStyle = new GUIStyle(GUI.skin.button);
        generateStyle.fontStyle = FontStyle.Bold;
        generateStyle.fontSize = 14;
        generateStyle.fixedHeight = 40;

        if (GUILayout.Button("Generate UI", generateStyle))
        {
            GenerateUI(infoScreen);
        }

        if (GUILayout.Button("Apply Panel Settings"))
        {
            ApplyPanelSettings(infoScreen);
        }

        EditorGUILayout.Space(3);

        GUIStyle clearStyle = new GUIStyle(GUI.skin.button);
        clearStyle.fontSize = 12;
        clearStyle.fixedHeight = 30;

        GUI.backgroundColor = new Color(1f, 0.6f, 0.6f);
        if (GUILayout.Button("Clear UI", clearStyle))
        {
            if (EditorUtility.DisplayDialog(
                "Clear UI",
                "Hapus semua UI children?",
                "Ya, Hapus",
                "Batal"))
            {
                ClearUI(infoScreen);
            }
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(5);

        int childCount = infoScreen.transform.childCount;
        EditorGUILayout.HelpBox(
            $"Children di InfoScreen: {childCount}",
            childCount > 0 ? MessageType.Info : MessageType.Warning
        );
    }

    private void DrawInfoItemPositioning(InfoScreen infoScreen)
    {
        Canvas canvas = infoScreen.GetComponentInChildren<Canvas>(true);
        Transform panel = canvas != null ? canvas.transform.Find("InfoPanel") : null;
        if (panel == null)
        {
            return;
        }

        showItemPositioning = EditorGUILayout.Foldout(
            showItemPositioning,
            "Info Item Positioning",
            true);
        if (!showItemPositioning)
        {
            return;
        }

        EditorGUILayout.HelpBox(
            "Berlaku untuk InfoScreen dan ControlGuideScreen. Centang item, pilih di Hierarchy, lalu geser. " +
            "Matikan centang untuk mengembalikannya ke Grid Layout.",
            MessageType.Info);

        EditorGUI.indentLevel++;
        foreach (Transform item in panel)
        {
            if (!item.name.StartsWith("Info_"))
            {
                continue;
            }

            LayoutElement layoutElement = item.GetComponent<LayoutElement>();
            RectTransform itemRect = item as RectTransform;
            if (layoutElement == null || itemRect == null)
            {
                continue;
            }

            bool freePosition = EditorGUILayout.ToggleLeft(
                item.name + " - bebas digeser",
                layoutElement.ignoreLayout);
            if (freePosition != layoutElement.ignoreLayout)
            {
                SetItemFreePosition(panel as RectTransform, itemRect, layoutElement, freePosition);
            }
        }
        EditorGUI.indentLevel--;
    }

    private void SetItemFreePosition(
        RectTransform panelRect,
        RectTransform itemRect,
        LayoutElement layoutElement,
        bool freePosition)
    {
        Canvas.ForceUpdateCanvases();
        if (panelRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);
        }

        Vector3 worldPosition = itemRect.position;
        Undo.RecordObjects(
            new Object[] { itemRect, layoutElement },
            "Toggle Info Item Layout");

        layoutElement.ignoreLayout = freePosition;
        if (freePosition)
        {
            itemRect.position = worldPosition;
        }
        else if (panelRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);
        }

        EditorUtility.SetDirty(itemRect);
        EditorUtility.SetDirty(layoutElement);
    }

    private void OnSceneGUI()
    {
        InfoScreen infoScreen = (InfoScreen)target;
        Canvas canvas = infoScreen.GetComponentInChildren<Canvas>(true);
        Transform panelTransform = canvas != null ? canvas.transform.Find("InfoPanel") : null;
        RectTransform panelRect = panelTransform != null
            ? panelTransform.GetComponent<RectTransform>()
            : null;

        if (panelRect == null)
        {
            return;
        }

        EditorGUI.BeginChangeCheck();
        Vector3 newPosition = Handles.PositionHandle(panelRect.position, panelRect.rotation);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObjects(
                new Object[] { panelRect, infoScreen },
                "Move Info Panel"
            );
            panelRect.position = newPosition;
            infoScreen.infoPanelPosition = panelRect.anchoredPosition;
            EditorUtility.SetDirty(panelRect);
            EditorUtility.SetDirty(infoScreen);
        }
    }

    private void GenerateUI(InfoScreen infoScreen)
    {
        ClearUI(infoScreen);

        infoScreen.CreateUI();

        EditorUtility.SetDirty(infoScreen);
    }

    private void ApplyPanelSettings(InfoScreen infoScreen)
    {
        Canvas canvas = infoScreen.GetComponentInChildren<Canvas>(true);
        Transform panelTransform = canvas != null ? canvas.transform.Find("InfoPanel") : null;
        if (panelTransform == null)
        {
            EditorUtility.DisplayDialog(
                "Info Panel Not Found",
                "Generate UI terlebih dahulu untuk membuat InfoPanel.",
                "OK");
            return;
        }

        RectTransform panelRect = panelTransform.GetComponent<RectTransform>();
        GridLayoutGroup grid = panelTransform.GetComponent<GridLayoutGroup>();

        Undo.RecordObject(canvas.transform, "Apply Info Panel Settings");
        canvas.transform.localScale = Vector3.one;

        if (panelRect != null)
        {
            Undo.RecordObject(panelRect, "Apply Info Panel Settings");
            panelRect.anchoredPosition = infoScreen.infoPanelPosition;
            panelRect.sizeDelta = infoScreen.infoPanelSize;
            EditorUtility.SetDirty(panelRect);
        }

        if (grid != null)
        {
            Undo.RecordObject(grid, "Apply Info Panel Settings");
            grid.cellSize = infoScreen.gridCellSize;
            grid.spacing = new Vector2(infoScreen.gridSpacingX, infoScreen.gridSpacingY);
            grid.constraintCount = Mathf.Max(1, infoScreen.gridColumns);
            EditorUtility.SetDirty(grid);
        }

        EditorUtility.SetDirty(canvas.transform);
    }

    private void ClearUI(InfoScreen infoScreen)
    {
        int childCount = infoScreen.transform.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(infoScreen.transform.GetChild(i).gameObject);
        }

        EditorUtility.SetDirty(infoScreen);
    }
}
