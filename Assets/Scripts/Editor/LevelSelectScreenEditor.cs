using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelSelectScreen))]
public class LevelSelectScreenEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        LevelSelectScreen levelSelect = (LevelSelectScreen)target;

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField("UI Generator", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Klik Generate UI untuk membuat struktur UI di Edit mode.\n" +
            "Setelah generate, atur posisi, warna, dan text langsung di Hierarchy/Inspector.",
            MessageType.Info
        );

        EditorGUILayout.Space(5);

        GUIStyle generateStyle = new GUIStyle(GUI.skin.button);
        generateStyle.fontStyle = FontStyle.Bold;
        generateStyle.fontSize = 14;
        generateStyle.fixedHeight = 40;

        if (GUILayout.Button("Generate UI", generateStyle))
        {
            GenerateUI(levelSelect);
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
                ClearUI(levelSelect);
            }
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(5);

        int childCount = levelSelect.transform.childCount;
        EditorGUILayout.HelpBox(
            $"Children di LevelSelectScreen: {childCount}",
            childCount > 0 ? MessageType.Info : MessageType.Warning
        );
    }

    private void GenerateUI(LevelSelectScreen levelSelect)
    {
        ClearUI(levelSelect);

        levelSelect.CreateUI();

        EditorUtility.SetDirty(levelSelect);
    }

    private void ClearUI(LevelSelectScreen levelSelect)
    {
        int childCount = levelSelect.transform.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(levelSelect.transform.GetChild(i).gameObject);
        }

        EditorUtility.SetDirty(levelSelect);
    }
}
