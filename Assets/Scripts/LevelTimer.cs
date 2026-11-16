using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    public static LevelTimer Instance { get; private set; }

    [Header("Settings")]
    public int currentLevel = 1;
    public float timerFontSize = 36f;
    public Vector2 timerPosition = new Vector2(0, -60);
    public Vector2 timerSize = new Vector2(260, 55);

    [Header("Info Panel Settings")]
    public Vector2 infoPanelPosition = new Vector2(0, -130);
    public Vector2 infoPanelSize = new Vector2(400, 50);
    public float infoFontSize = 18f;
    public Color infoTextColor = Color.white;
    public Color infoPanelColor = new Color(0, 0, 0, 0.7f);
    public float infoDisplayDuration = 3f;

    private float elapsedTime = 0f;
    private bool isRunning = false;
    private TMP_Text timerText;
    private GameObject timerObject;
    private GameObject infoPanel;
    private TMP_Text infoText;
    private float infoTimer = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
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
        // Deteksi level baru
        DetectLevel();

        // Reset timer
        elapsedTime = 0f;
        bool isGameplay = IsGameplayScene(scene.name);
        isRunning = isGameplay;

        // Hapus UI lama
        if (timerObject != null)
        {
            Destroy(timerObject);
            timerObject = null;
        }

        // Buat UI baru hanya di scene level gameplay
        if (isGameplay)
        {
            StartCoroutine(CreateTimerUIWithDelay());
        }

        Debug.Log($"LevelTimer: Scene '{scene.name}' loaded, Level {currentLevel}");
    }

    private System.Collections.IEnumerator CreateTimerUIWithDelay()
    {
        // Tunggu beberapa frame agar Canvas ready
        for (int i = 0; i < 5; i++)
        {
            yield return null;
            
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                CreateTimerUI();
                yield break;
            }
        }
        
        Debug.LogWarning("LevelTimer: Canvas not found after waiting!");
    }

    private void Start()
    {
        DetectLevel();
        StartTimer();
        CreateTimerUI();
    }

    private void Update()
    {
        if (isRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }

        // Update info panel timer
        if (infoTimer > 0)
        {
            infoTimer -= Time.deltaTime;
            if (infoTimer <= 0 && infoPanel != null)
            {
                infoPanel.SetActive(false);
            }
        }
    }

    private void DetectLevel()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        for (int i = 1; i <= 5; i++)
        {
            if (sceneName.Contains(i.ToString()))
            {
                currentLevel = i;
                return;
            }
        }
        currentLevel = 1;
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isRunning = true;
    }

    public float StopTimer()
    {
        isRunning = false;
        return elapsedTime;
    }

    public float CompleteLevel()
    {
        float finalTime = StopTimer();
        GameProgress.CompleteLevel(currentLevel, finalTime);
        int stars = GameProgress.CalculateStars(finalTime);
        Debug.Log($"LevelTimer: Level {currentLevel} selesai! Waktu: {GameProgress.FormatTime(finalTime)}, Bintang: {stars}");
        return finalTime;
    }

    public static void EnsureExists(int level = 0)
    {
        if (Instance == null)
        {
            GameObject timerObj = new GameObject("LevelTimer");
            LevelTimer timer = timerObj.AddComponent<LevelTimer>();
            if (level > 0) timer.currentLevel = level;
        }
    }

    private void CreateTimerUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("LevelTimer: Canvas not found!");
            return;
        }

        // Pastikan tidak ada timer UI lama
        if (timerObject != null)
        {
            Destroy(timerObject);
        }

        timerObject = new GameObject("TimerDisplay");
        timerObject.transform.SetParent(canvas.transform, false);

        Image bg = timerObject.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.7f);

        RectTransform bgRect = timerObject.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.5f, 1f);
        bgRect.anchorMax = new Vector2(0.5f, 1f);
        bgRect.sizeDelta = timerSize;
        bgRect.anchoredPosition = timerPosition;

        // Teks angka
        GameObject textObj = new GameObject("TimerText");
        textObj.transform.SetParent(timerObject.transform, false);
        timerText = textObj.AddComponent<TextMeshProUGUI>();
        timerText.text = "00:00";
        timerText.fontSize = timerFontSize;
        timerText.color = Color.white;
        timerText.alignment = TextAlignmentOptions.Center;
        timerText.fontStyle = FontStyles.Bold;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Debug.Log("LevelTimer: Timer UI created!");
    }

    private void CreateInfoPanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        // Info Panel
        infoPanel = new GameObject("InfoPanel");
        infoPanel.transform.SetParent(canvas.transform, false);

        Image bg = infoPanel.AddComponent<Image>();
        bg.color = infoPanelColor;

        RectTransform bgRect = infoPanel.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.5f, 1f);
        bgRect.anchorMax = new Vector2(0.5f, 1f);
        bgRect.sizeDelta = infoPanelSize;
        bgRect.anchoredPosition = infoPanelPosition;

        Shadow shadow = infoPanel.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(2, -2);

        // Info Text
        GameObject textObj = new GameObject("InfoText");
        textObj.transform.SetParent(infoPanel.transform, false);

        infoText = textObj.AddComponent<TextMeshProUGUI>();
        infoText.text = "";
        infoText.fontSize = infoFontSize;
        infoText.color = infoTextColor;
        infoText.alignment = TextAlignmentOptions.Center;
        infoText.fontStyle = FontStyles.Bold;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10, 0);
        textRect.offsetMax = new Vector2(-10, 0);

        infoPanel.SetActive(false);
        Debug.Log("LevelTimer: Info panel created!");
    }

    public void ShowInfoMessage(string message)
    {
        if (infoPanel == null)
        {
            CreateInfoPanel();
        }

        if (infoPanel != null && infoText != null)
        {
            infoText.text = message;
            infoPanel.SetActive(true);
            infoTimer = infoDisplayDuration;
            Debug.Log("LevelTimer: Info - " + message);
        }
    }

    public void HideInfoMessage()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            timerText.text = GameProgress.FormatTime(elapsedTime);

            if (elapsedTime > GameProgress.TWO_STARS_TIME)
                timerText.color = new Color(1f, 0.5f, 0.5f);
            else if (elapsedTime > GameProgress.THREE_STARS_TIME)
                timerText.color = new Color(1f, 1f, 0.5f);
            else
                timerText.color = new Color(0.5f, 1f, 0.5f);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
