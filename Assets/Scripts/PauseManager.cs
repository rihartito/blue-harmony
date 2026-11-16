using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Sistem pause untuk scene Level 1 - Level 5.
///
/// Cara kerja:
/// 1. Tekan ESC untuk pause / resume.
/// 2. Saat pause muncul tombol "LANJUTKAN" dan "KEMBALI KE PILIH LEVEL".
/// 3. Script ini dibuat otomatis saat scene level dimuat, jadi TIDAK PERLU
///    setup manual di Unity Editor.
/// 4. SEMUA pengaturan visual (teks, tombol, warna, font, background card,
///    layout) diatur di asset PauseUIConfig (Inspector) dan tersimpan permanen.
///    Asset default: Assets/Resources/PauseUIConfig.asset
///    (bisa juga ditimpa per-scene dengan mengisi field "Config" di bawah).
/// </summary>
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    public bool IsPaused => isPaused;

    [Header("Config")]
    [Tooltip("Asset pengaturan pause. Kosongkan untuk memakai " +
             "Assets/Resources/PauseUIConfig.asset otomatis.")]
    public PauseUIConfig config;

    private bool isPaused = false;
    private bool isLevelScene = false;
    private int currentLevel = 1;

    private GameObject pauseRoot;
    private GameObject escHintObject;
    private TMP_Text subtitleLabel;

    private PlayerMovements playerMovement;
    private player_combat playerCombat;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapFirstScene()
    {
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;

        bool levelScene = IsLevelScene(scene.name);
        PauseManager manager = Instance;

        if (manager == null)
        {
            manager = FindObjectOfType<PauseManager>();
        }

        if (manager == null && levelScene)
        {
            GameObject managerObj = new GameObject("PauseManager");
            manager = managerObj.AddComponent<PauseManager>();
        }

        if (manager != null)
        {
            manager.RefreshForScene(levelScene, levelScene ? ParseLevel(scene.name) : 1);
        }
    }

    private static bool IsLevelScene(string sceneName)
    {
        if (!sceneName.StartsWith("Level")) return false;
        return ParseLevel(sceneName) > 0;
    }

    private static int ParseLevel(string sceneName)
    {
        string suffix = sceneName.Substring("Level".Length);
        int level;
        if (int.TryParse(suffix, out level) && level >= 1 && level <= 5)
        {
            return level;
        }
        return 0;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureConfig();
        CreatePauseUI();
    }

    private void EnsureConfig()
    {
        if (config != null) return;

        config = Resources.Load<PauseUIConfig>("PauseUIConfig");

        if (config == null)
        {
            config = ScriptableObject.CreateInstance<PauseUIConfig>();
            config.name = "PauseUIConfig (Runtime Default)";
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (!isLevelScene || pauseRoot == null || config == null) return;

        if (Input.GetKeyDown(config.pauseKey))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else if (CanPause())
            {
                PauseGame();
            }
        }
    }

    private void RefreshForScene(bool levelScene, int level)
    {
        isLevelScene = levelScene;
        currentLevel = level;

        EnsureConfig();
        ForceResume();

        if (subtitleLabel != null)
        {
            subtitleLabel.text = $"LEVEL {currentLevel}";
        }

        RefreshEscHint(levelScene && config.showEscHint);

        if (levelScene)
        {
            EnsureEventSystem();
        }
    }

    private void RefreshEscHint(bool show)
    {
        if (!show)
        {
            if (escHintObject != null)
            {
                escHintObject.SetActive(false);
            }
            return;
        }

        if (escHintObject == null)
        {
            CreateEscHint();
        }
        else
        {
            escHintObject.SetActive(true);
        }
    }

    private void CreateEscHint()
    {
        Canvas hudCanvas = FindObjectOfType<Canvas>();
        if (hudCanvas == null) return;

        escHintObject = new GameObject("EscHint", typeof(RectTransform));
        escHintObject.transform.SetParent(hudCanvas.transform, false);

        Image escHintBg = escHintObject.AddComponent<Image>();
        ApplySprite(escHintBg, config.escHintBackground);
        escHintBg.color = config.escHintBackgroundColor;
        escHintBg.raycastTarget = false;

        RectTransform escHintRect = escHintObject.GetComponent<RectTransform>();
        escHintRect.anchorMin = new Vector2(1f, 0f);
        escHintRect.anchorMax = new Vector2(1f, 0f);
        escHintRect.sizeDelta = config.escHintSize;
        escHintRect.anchoredPosition = config.escHintPosition;

        GameObject escHintTextObj = new GameObject("Text", typeof(RectTransform));
        escHintTextObj.transform.SetParent(escHintObject.transform, false);

        TextMeshProUGUI escHintLabel = escHintTextObj.AddComponent<TextMeshProUGUI>();
        escHintLabel.text = config.escHintText;
        escHintLabel.fontSize = config.escHintFontSize;
        escHintLabel.color = config.escHintColor;
        escHintLabel.alignment = TextAlignmentOptions.Center;
        escHintLabel.raycastTarget = false;
        ApplyFont(escHintLabel);

        RectTransform escHintTextRect = escHintTextObj.GetComponent<RectTransform>();
        escHintTextRect.anchorMin = Vector2.zero;
        escHintTextRect.anchorMax = Vector2.one;
        escHintTextRect.sizeDelta = Vector2.zero;
        escHintTextRect.offsetMin = new Vector2(8f, 0f);
        escHintTextRect.offsetMax = new Vector2(-8f, 0f);
    }

    private bool CanPause()
    {
        if (isPaused || !isLevelScene) return false;
        if (LevelCompleteScreen.Instance != null && LevelCompleteScreen.Instance.IsShowing) return false;
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return false;
        if (GameOverManager.Instance != null && GameOverManager.Instance.IsGameOver()) return false;
        if (VictoryManager.Instance != null && VictoryManager.Instance.IsVictory()) return false;
        return true;
    }

    public void PauseGame()
    {
        if (isPaused || pauseRoot == null) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (config.stopSfxOnPause && AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSoundEffects();
        }

        DisablePlayerControls();
        pauseRoot.SetActive(true);

        if (escHintObject != null)
        {
            escHintObject.SetActive(false);
        }

        PlayClickSound();
    }

    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        ForceResume();
        PlayClickSound();
    }

    public void GoToLevelSelect()
    {
        PlayClickSound();

        ForceResume();

        LevelState.Reset();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.isGameOver = false;
            GameManager.Instance.ResetTrashPoints();
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSoundEffects();
            AudioManager.Instance.PlayBackgroundMusic();
        }

        SceneManager.LoadScene(config.levelSelectSceneName);
    }

    private void ForceResume()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseRoot != null)
        {
            pauseRoot.SetActive(false);
        }

        if (escHintObject != null)
        {
            escHintObject.SetActive(isLevelScene && config.showEscHint);
        }

        EnablePlayerControls();
    }

    private void DisablePlayerControls()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        playerMovement = player.GetComponent<PlayerMovements>();
        playerCombat = player.GetComponent<player_combat>();

        if (playerMovement != null) playerMovement.enabled = false;
        if (playerCombat != null) playerCombat.enabled = false;
    }

    private void EnablePlayerControls()
    {
        if (playerMovement != null) playerMovement.enabled = true;
        if (playerCombat != null) playerCombat.enabled = true;

        playerMovement = null;
        playerCombat = null;
    }

    private void PlayClickSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("ButtonClick");
        }
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() != null) return;

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<StandaloneInputModule>();
    }

    private void CreatePauseUI()
    {
        GameObject canvasObj = new GameObject("PauseCanvas", typeof(RectTransform));
        canvasObj.transform.SetParent(transform, false);
        pauseRoot = canvasObj;
        canvasObj.SetActive(false);

        Canvas pauseCanvas = canvasObj.AddComponent<Canvas>();
        pauseCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        pauseCanvas.sortingOrder = config.canvasSortingOrder;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = config.referenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject pausePanel = new GameObject("PausePanel", typeof(RectTransform));
        pausePanel.transform.SetParent(canvasObj.transform, false);

        Image overlayImage = pausePanel.AddComponent<Image>();
        ApplySprite(overlayImage, config.overlayBackground);
        overlayImage.color = config.overlayColor;

        RectTransform overlayRect = pausePanel.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        GameObject cardObj = new GameObject("Card", typeof(RectTransform));
        cardObj.transform.SetParent(pausePanel.transform, false);

        Image cardImage = cardObj.AddComponent<Image>();
        ApplySprite(cardImage, config.cardBackground);
        cardImage.color = config.cardColor;

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = config.cardSize;
        cardRect.anchoredPosition = Vector2.zero;

        Shadow cardShadow = cardObj.AddComponent<Shadow>();
        cardShadow.effectColor = config.cardShadowColor;
        cardShadow.effectDistance = config.cardShadowDistance;

        TMP_Text titleLabel = CreateText(cardObj.transform, "Title", config.titleText,
            config.titlePosition, config.titleSize, config.titleFontSize, config.titleColor, FontStyles.Bold);

        subtitleLabel = CreateText(cardObj.transform, "Subtitle", $"LEVEL {currentLevel}",
            config.subtitlePosition, config.subtitleSize, config.subtitleFontSize, config.subtitleColor, FontStyles.Bold);

        CreateText(cardObj.transform, "Hint", config.hintText,
            config.hintPosition, config.hintSize, config.hintFontSize, config.hintColor, FontStyles.Normal);

        CreateButton(cardObj.transform, "ResumeButton", config.resumeButtonText, config.resumeButtonPosition,
            config.buttonSize, config.resumeColor, config.resumeHoverColor, config.resumePressedColor, ResumeGame);

        CreateButton(cardObj.transform, "LevelSelectButton", config.levelSelectButtonText, config.levelSelectButtonPosition,
            config.buttonSize, config.levelSelectColor, config.levelSelectHoverColor, config.levelSelectPressedColor, GoToLevelSelect);

        EnsureEventSystem();
    }

    private TMP_Text CreateText(Transform parent, string name, string text, Vector2 position,
        Vector2 size, float fontSize, Color color, FontStyles style)
    {
        GameObject textObj = new GameObject(name, typeof(RectTransform));
        textObj.transform.SetParent(parent, false);

        TextMeshProUGUI label = textObj.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = style;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Overflow;
        ApplyFont(label);

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = size;
        textRect.anchoredPosition = position;

        return label;
    }

    private Button CreateButton(Transform parent, string name, string label, Vector2 position,
        Vector2 size, Color normalColor, Color hoverColor, Color pressedColor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObj = new GameObject(name, typeof(RectTransform));
        buttonObj.transform.SetParent(parent, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        ApplySprite(buttonImage, config.buttonBackground);
        buttonImage.color = normalColor;

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = size;
        buttonRect.anchoredPosition = position;

        Shadow buttonShadow = buttonObj.AddComponent<Shadow>();
        buttonShadow.effectColor = config.buttonShadowColor;
        buttonShadow.effectDistance = config.buttonShadowDistance;

        Button button = buttonObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = hoverColor;
        colors.pressedColor = pressedColor;
        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
        button.colors = colors;
        button.onClick.AddListener(onClick);

        GameObject textObj = new GameObject("Text", typeof(RectTransform));
        textObj.transform.SetParent(buttonObj.transform, false);

        TextMeshProUGUI buttonLabel = textObj.AddComponent<TextMeshProUGUI>();
        buttonLabel.text = label;
        buttonLabel.fontSize = config.buttonFontSize;
        buttonLabel.color = config.buttonTextColor;
        buttonLabel.alignment = TextAlignmentOptions.Center;
        buttonLabel.fontStyle = FontStyles.Bold;
        buttonLabel.enableWordWrapping = false;
        buttonLabel.overflowMode = TextOverflowModes.Overflow;
        ApplyFont(buttonLabel);

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.offsetMin = new Vector2(10f, 0f);
        textRect.offsetMax = new Vector2(-10f, 0f);

        return button;
    }

    private void ApplySprite(Image image, Sprite sprite)
    {
        if (sprite == null) return;

        image.sprite = sprite;
        image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
    }

    private void ApplyFont(TMP_Text label)
    {
        if (config.fontAsset != null)
        {
            label.font = config.fontAsset;
        }
    }
}
