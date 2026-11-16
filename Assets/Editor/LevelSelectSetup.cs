using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Editor tool untuk setup Level Select Screen
/// Akses via menu: Tools > Setup Level Select Screen
/// </summary>
public class LevelSelectSetup : EditorWindow
{
    [MenuItem("Tools/Setup Level Select Screen")]
    public static void ShowWindow()
    {
        GetWindow<LevelSelectSetup>("Level Select Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Level Select Screen Setup", EditorStyles.boldLabel);
        GUILayout.Space(10);

        GUILayout.Label("Langkah-langkah:", EditorStyles.boldLabel);
        GUILayout.Label("1. Buat scene baru bernama 'LevelSelectScreen'");
        GUILayout.Label("2. Buka scene tersebut di Unity Editor");
        GUILayout.Label("3. Klik tombol di bawah untuk auto-setup");

        GUILayout.Space(20);

        if (GUILayout.Button("Setup Level Select Screen", GUILayout.Height(40)))
        {
            SetupLevelSelectScreen();
        }

        GUILayout.Space(20);

        GUILayout.Label("Catatan:", EditorStyles.boldLabel);
        GUILayout.Label("- Script akan membuat Canvas dan UI secara otomatis");
        GUILayout.Label("- Pastikan TextMeshPro sudah terinstall");
        GUILayout.Label("- Setelah setup, sesuaikan posisi UI di Inspector");
    }

    private static void SetupLevelSelectScreen()
    {
        // Cari atau buat Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("LevelSelectCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            canvasObj.AddComponent<GraphicRaycaster>();

            // Tambahkan EventSystem jika belum ada
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        // Tambahkan LevelSelectScreen script
        LevelSelectScreen levelSelect = FindObjectOfType<LevelSelectScreen>();
        if (levelSelect == null)
        {
            GameObject levelSelectObj = new GameObject("LevelSelectManager");
            levelSelect = levelSelectObj.AddComponent<LevelSelectScreen>();
        }

        EditorUtility.DisplayDialog("Setup Berhasil!", 
            "Level Select Screen berhasil di-setup!\n\n" +
            "Selanjutnya:\n" +
            "1. Save scene sebagai 'LevelSelectScreen'\n" +
            "2. Tambahkan scene ke Build Settings\n" +
            "3. Atur posisi UI di Inspector", 
            "OK");

        Selection.activeGameObject = levelSelect.gameObject;
    }
}
