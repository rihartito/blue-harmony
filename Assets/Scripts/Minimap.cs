using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Minimap : MonoBehaviour
{
    public static Minimap Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("Ukuran minimap dalam pixel (width x height)")]
    public Vector2 minimapSize = new Vector2(400, 400);
    public Vector2 minimapPosition = new Vector2(800, 380);
    public Vector2 minimapMargin = new Vector2(30, 30);

    [Tooltip("Zoom kamera minimap (makin kecil = makin jauh / lihat area lebih luas)")]
    public float zoomSize = 15f;

    private static bool spawnedByScript;

    /// <summary>
    /// Dipanggil script lain (LevelSelectScreen, Teleport) untuk memastikan minimap ada.
    /// Jika scene sudah punya objek Minimap, tidak dibuat duplikat.
    /// </summary>
    public static void EnsureExists()
    {
        if (Instance != null) return;

        spawnedByScript = true;
        new GameObject("Minimap").AddComponent<Minimap>();
        spawnedByScript = false;
    }

    private bool isScriptSpawned;

    private Camera minimapCamera;
    private RenderTexture renderTexture;
    private GameObject minimapUI;
    private Transform player;

    private void Awake()
    {
        isScriptSpawned = spawnedByScript;
        spawnedByScript = false;

        if (Instance != null && Instance != this)
        {
            // Objek Minimap yang ditempatkan di scene selalu menang
            // atas instance buatan script, supaya nilai di Inspector terpakai.
            if (!isScriptSpawned)
            {
                Minimap previous = Instance;
                Instance = this;
                previous.enabled = false;
                if (previous.minimapUI != null) Destroy(previous.minimapUI);
                Destroy(previous.gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private static bool IsGameplayScene(string sceneName)
    {
        if (!sceneName.StartsWith("Level")) return false;
        return int.TryParse(sceneName.Substring("Level".Length), out int level) && level >= 1;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Cari player baru
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        // Update kamera posisi
        if (minimapCamera != null && player != null)
        {
            Vector3 camPos = player.position;
            camPos.z = -50f;
            minimapCamera.transform.position = camPos;
        }

        // Hapus UI lama
        if (minimapUI != null)
        {
            Destroy(minimapUI);
            minimapUI = null;
        }

        // Buat UI baru hanya di scene level gameplay
        if (IsGameplayScene(scene.name))
        {
            // Tunggu 1 frame agar Canvas ready
            StartCoroutine(RecreateMinimapUI());
        }

        Debug.Log($"Minimap: Scene '{scene.name}' loaded");
    }

    private System.Collections.IEnumerator RecreateMinimapUI()
    {
        yield return null;
        CreateMinimapUI();
    }

    private void Start()
    {
        CreateMinimapCamera();
        StartCoroutine(CreateMinimapUIDelayed());
    }

    private System.Collections.IEnumerator CreateMinimapUIDelayed()
    {
        yield return new WaitForSeconds(0.1f);
        CreateMinimapUI();
    }

    private void LateUpdate()
    {
        if (minimapCamera != null && player != null)
        {
            Vector3 camPos = minimapCamera.transform.position;
            camPos.x = player.position.x;
            camPos.y = player.position.y;
            camPos.z = -50f;
            minimapCamera.transform.position = camPos;
        }
    }

    private void CreateMinimapCamera()
    {
        if (minimapCamera != null) return;

        renderTexture = new RenderTexture((int)minimapSize.x, (int)minimapSize.y, 16);
        renderTexture.Create();

        GameObject camObj = new GameObject("MinimapCamera");
        minimapCamera = camObj.AddComponent<Camera>();
        minimapCamera.orthographic = true;
        minimapCamera.orthographicSize = zoomSize;
        minimapCamera.clearFlags = CameraClearFlags.SolidColor;
        minimapCamera.backgroundColor = new Color(0.1f, 0.15f, 0.1f, 1f);
        minimapCamera.cullingMask = (1 << 0) | (1 << 3) | (1 << 6) | (1 << 7);
        minimapCamera.targetTexture = renderTexture;
        minimapCamera.depth = 10;

        // Set posisi awal
        Vector3 camPos = Vector3.zero;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            camPos = player.position;
        }
        camPos.z = -50f;
        minimapCamera.transform.position = camPos;

        DontDestroyOnLoad(camObj);

        Debug.Log("Minimap: Camera dibuat");
    }

    private void CreateMinimapUI()
    {
        if (minimapUI != null) return;

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("Minimap: Canvas tidak ditemukan!");
            return;
        }

        Debug.Log("Minimap: Membuat UI...");

        // Container
        minimapUI = new GameObject("MinimapUI");
        minimapUI.transform.SetParent(canvas.transform, false);

        RectTransform containerRect = minimapUI.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 0.5f);
        containerRect.anchorMax = new Vector2(0.5f, 0.5f);
        containerRect.sizeDelta = minimapSize + new Vector2(16, 16);
        containerRect.anchoredPosition = minimapPosition;

        // Border
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(minimapUI.transform, false);
        Image borderImage = borderObj.AddComponent<Image>();
        borderImage.color = new Color(0.85f, 0.75f, 0.55f, 1f);

        RectTransform borderRect = borderObj.GetComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = Vector2.zero;

        Shadow borderShadow = borderObj.AddComponent<Shadow>();
        borderShadow.effectColor = new Color(0, 0, 0, 0.3f);
        borderShadow.effectDistance = new Vector2(3, -3);

        // Minimap image
        GameObject imageObj = new GameObject("Image");
        imageObj.transform.SetParent(borderObj.transform, false);

        Image minimapImage = imageObj.AddComponent<Image>();
        Shader unlit = Shader.Find("UI/Default");
        if (unlit != null)
        {
            Material mat = new Material(unlit);
            mat.mainTexture = renderTexture;
            minimapImage.material = mat;
        }

        RectTransform imageRect = imageObj.GetComponent<RectTransform>();
        imageRect.anchorMin = Vector2.zero;
        imageRect.anchorMax = Vector2.one;
        imageRect.offsetMin = new Vector2(6, 6);
        imageRect.offsetMax = new Vector2(-6, -6);

        // Player indicator (dot hijau besar)
        GameObject indicatorObj = new GameObject("PlayerIndicator");
        indicatorObj.transform.SetParent(imageObj.transform, false);

        Image indicatorImage = indicatorObj.AddComponent<Image>();
        indicatorImage.color = new Color(0f, 1f, 0.3f, 1f);

        RectTransform indicatorRect = indicatorObj.GetComponent<RectTransform>();
        indicatorRect.anchorMin = new Vector2(0.5f, 0.5f);
        indicatorRect.anchorMax = new Vector2(0.5f, 0.5f);
        indicatorRect.sizeDelta = new Vector2(18, 18);
        indicatorRect.anchoredPosition = Vector2.zero;

        Shadow indicatorShadow = indicatorObj.AddComponent<Shadow>();
        indicatorShadow.effectColor = new Color(0, 0, 0, 0.6f);
        indicatorShadow.effectDistance = new Vector2(2, -2);

        Outline indicatorOutline = indicatorObj.AddComponent<Outline>();
        indicatorOutline.effectColor = new Color(0.5f, 1f, 0.5f, 1f);
        indicatorOutline.effectDistance = new Vector2(2, -2);

        // Label MAP di bawah
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(minimapUI.transform, false);
        TextMeshProUGUI labelTMP = labelObj.AddComponent<TextMeshProUGUI>();
        labelTMP.text = "MAP";
        labelTMP.fontSize = 14f;
        labelTMP.color = Color.white;
        labelTMP.alignment = TextAlignmentOptions.Center;
        labelTMP.fontStyle = FontStyles.Bold;

        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0f);
        labelRect.anchorMax = new Vector2(0.5f, 0f);
        labelRect.sizeDelta = new Vector2(60, 20);
        labelRect.anchoredPosition = new Vector2(0, -18);

        Shadow labelShadow = labelObj.AddComponent<Shadow>();
        labelShadow.effectColor = new Color(0, 0, 0, 0.5f);
        labelShadow.effectDistance = new Vector2(1, -1);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (minimapCamera != null) Destroy(minimapCamera.gameObject);
        if (renderTexture != null) renderTexture.Release();
    }
}
