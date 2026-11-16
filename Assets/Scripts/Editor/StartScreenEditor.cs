using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(StartScreen))]
public class StartScreenEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        StartScreen startScreen = (StartScreen)target;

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
            GenerateUI(startScreen);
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
                ClearUI(startScreen);
            }
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(5);

        int childCount = startScreen.transform.childCount;
        EditorGUILayout.HelpBox(
            $"Children di StartScreen: {childCount}",
            childCount > 0 ? MessageType.Info : MessageType.Warning
        );
    }

    private void GenerateUI(StartScreen startScreen)
    {
        ClearUI(startScreen);

        startScreen.CreateUI();

        EditorUtility.SetDirty(startScreen);
    }

    private void ClearUI(StartScreen startScreen)
    {
        int childCount = startScreen.transform.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(startScreen.transform.GetChild(i).gameObject);
        }

        EditorUtility.SetDirty(startScreen);
    }
}
