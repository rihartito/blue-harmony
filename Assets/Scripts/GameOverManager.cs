using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manager untuk Game Over screen.
/// Script ini akan otomatis membuat UI Game Over saat runtime,
/// jadi Anda TIDAK PERLU setup manual di Unity Editor.
///
/// Cara kerja:
/// 1. Tempelkan script ini ke GameObject kosong di scene game (misal: "GameOverManager")
/// 2. Saat player mati, panggil: GameOverManager.Instance.ShowGameOver()
/// 3. UI akan muncul dengan tombol "COBA LAGI" (restart level) dan "MENU UTAMA" (kembali ke start screen)
/// </summary>
public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("Game Over Settings")]
    [Tooltip("Nama scene untuk Menu Utama (Start Screen)")]
    public string mainMenuSceneName = "StartScreen";

    [Tooltip("Delay sebelum Game Over UI muncul (dalam detik) - 0 = langsung muncul. Naikkan jika pakai animasi mati")]
    public float gameOverDelay = 0f;

    [Header("UI Text Settings")]
    [Tooltip("Teks yang ditampilkan saat Game Over")]
    public string gameOverText = "GAME OVER";

    [Tooltip("Teks tombol retry")]
    public string retryButtonText = "COBA LAGI";

    [Tooltip("Teks tombol menu utama")]
    public string menuButtonText = "MENU UTAMA";

    [Tooltip("Pesan pendamping di bawah judul")]
    public string subtitleText = "Jangan menyerah! Selamatkan lingkungan sekali lagi.";

    [Header("Visual Settings")]
    [Tooltip("Warna background Game Over (dengan alpha)")]
    public Color backgroundColor = new Color(0.02f, 0.04f, 0.07f, 0.82f);

    [Tooltip("Warna teks Game Over")]
    public Color textColor = new Color(1f, 0.43f, 0.35f, 1f);

    [Tooltip("Ukuran font teks Game Over")]
    public float gameOverFontSize = 72f;

    [Tooltip("Ukuran font tombol")]
    public float buttonFontSize = 28f;

    public Color cardColor = new Color(0.08f, 0.12f, 0.16f, 0.98f);
    public Color accentColor = new Color(1f, 0.43f, 0.35f, 1f);
    public Color retryButtonColor = new Color(0.78f, 0.24f, 0.2f, 1f);
    public Color menuButtonColor = new Color(0.15f, 0.32f, 0.36f, 1f);

    [Header("Audio")]
    [Tooltip("Mainkan sound effect saat game over (gunakan damage sound jika tidak ada death sound)")]
    public bool playGameOverSound = true;

    // UI Components (dibuat saat runtime)
    private GameObject gameOverPanel;
    private TMP_Text gameOverTextLabel;
    private TMP_Text gameOverSubtitleLabel;
    private Button retryButton;
    private Button menuButton;
    private Canvas gameOverCanvas;
    private CanvasGroup gameOverCanvasGroup;
    private RectTransform gameOverCardRect;

    // State
    private bool isGameOver = false;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            // Buat UI Game Over di Awake (bukan Start) agar langsung siap
            // saat auto-created oleh PlayerHealth.Die()
            CreateGameOverUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Tampilkan Game Over screen.
    /// Dipanggil oleh PlayerHealth saat HP mencapai 0.
    /// </summary>
    public void ShowGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // Stop semua sound effect yang sedang berjalan (running, damage, dll)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSoundEffects();
        }

        // Mainkan game over sound SETELAH stop (agar tidak ter-cut)
        // Death sound jika ada, fallback ke damage sound
        if (playGameOverSound && AudioManager.Instance != null)
        {
            // Coba mainkan death sound terlebih dahulu
            // Jika deathSound belum di-assign di AudioManager, fallback ke damage sound
            AudioManager.Instance.PlayDeathSound();
            // Note: PlayDeathSound() hanya akan play jika deathSound clip tidak null
            // Jika null, mainkan damage sound sebagai fallback
            // (PlayDeathSound sudah handle null check secara internal)
        }

        // Jika delay = 0, tampilkan langsung tanpa coroutine (instant)
        if (gameOverDelay <= 0)
        {
            ShowGameOverNow();
        }
        else
        {
            // Jika ada delay (untuk animasi mati), gunakan coroutine
            StartCoroutine(ShowGameOverWithDelay());
        }
    }

    private void ShowGameOverNow()
    {
        // Pause game
        Time.timeScale = 0f;

        // Tampilkan panel Game Over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
            StartCoroutine(AnimateGameOverIn());
        }

    }

    private IEnumerator AnimateGameOverIn()
    {
        gameOverCanvasGroup.alpha = 0f;
        gameOverCardRect.localScale = Vector3.one * 0.92f;

        const float duration = 0.35f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            gameOverCanvasGroup.alpha = easedT;
            gameOverCardRect.localScale = Vector3.Lerp(Vector3.one * 0.92f, Vector3.one, easedT);
            yield return null;
        }

        gameOverCanvasGroup.alpha = 1f;
        gameOverCardRect.localScale = Vector3.one;
    }

    private IEnumerator ShowGameOverWithDelay()
    {
        // Tunggu delay (untuk animasi mati player)
        // Gunakan WaitForSecondsRealtime agar tidak terpengaruh Time.timeScale
        yield return new WaitForSecondsRealtime(gameOverDelay);

        ShowGameOverNow();
    }

    /// <summary>
    /// Restart level saat ini.
    /// Dipanggil saat tombol "COBA LAGI" ditekan.
    /// </summary>
    public void RetryLevel()
    {
        // Unpause game
        Time.timeScale = 1f;

        // Reset game over state
        isGameOver = false;

        // Reset GameManager state (isGameOver & trash points)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.isGameOver = false;
            GameManager.Instance.ResetTrashPoints();
        }

        // Reload scene saat ini
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    /// <summary>
    /// Kembali ke Menu Utama (Start Screen).
    /// Dipanggil saat tombol "MENU UTAMA" ditekan.
    /// </summary>
    public void BackToMainMenu()
    {
        // Unpause game
        Time.timeScale = 1f;

        // Reset game over state
        isGameOver = false;

        // Reset GameManager state (isGameOver & trash points)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.isGameOver = false;
            GameManager.Instance.ResetTrashPoints();
        }

        // Load scene Menu Utama
        SceneManager.LoadScene(mainMenuSceneName);
    }

    /// <summary>
    /// Cek apakah game sedang dalam state Game Over.
    /// </summary>
    public bool IsGameOver()
    {
        return isGameOver;
    }

    /// <summary>
    /// Buat UI Game Over secara programmatically saat runtime.
    /// Tidak perlu setup manual di Unity Editor.
    /// </summary>
    private void CreateGameOverUI()
    {
        EnsureEventSystem();

        GameObject canvasObj = new GameObject("GameOverCanvas", typeof(RectTransform));
        gameOverCanvas = canvasObj.AddComponent<Canvas>();
        gameOverCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        gameOverCanvas.sortingOrder = 3000;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        gameOverPanel = new GameObject("GameOverPanel", typeof(RectTransform));
        gameOverPanel.transform.SetParent(gameOverCanvas.transform, false);

        Image panelImage = gameOverPanel.AddComponent<Image>();
        panelImage.color = backgroundColor;

        RectTransform panelRect = gameOverPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        gameOverCanvasGroup = gameOverPanel.AddComponent<CanvasGroup>();

        GameObject card = new GameObject("GameOverCard", typeof(RectTransform));
        card.transform.SetParent(gameOverPanel.transform, false);
        gameOverCardRect = card.GetComponent<RectTransform>();
        gameOverCardRect.anchorMin = new Vector2(0.5f, 0.5f);
        gameOverCardRect.anchorMax = new Vector2(0.5f, 0.5f);
        gameOverCardRect.sizeDelta = new Vector2(820f, 640f);

        Image cardImage = card.AddComponent<Image>();
        cardImage.color = cardColor;
        Shadow cardShadow = card.AddComponent<Shadow>();
        cardShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        cardShadow.effectDistance = new Vector2(0f, -12f);
        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.45f);
        cardOutline.effectDistance = new Vector2(2f, -2f);

        CreateShape(card.transform, "AccentBar", new Vector2(0f, 316f), new Vector2(820f, 8f), accentColor);
        CreateText(card.transform, "Kicker", "PERJUANGAN BELUM USAI",
            new Vector2(0f, 220f), new Vector2(700f, 40f), 20f, accentColor, FontStyles.Bold);
        gameOverTextLabel = CreateText(card.transform, "GameOverText", gameOverText,
            new Vector2(0f, 125f), new Vector2(740f, 110f), gameOverFontSize, textColor, FontStyles.Bold);
        gameOverSubtitleLabel = CreateText(card.transform, "GameOverSubtitle", subtitleText,
            new Vector2(0f, 30f), new Vector2(680f, 70f), 25f, new Color(0.83f, 0.87f, 0.9f), FontStyles.Normal);
        CreateShape(card.transform, "Divider", new Vector2(0f, -30f), new Vector2(560f, 2f),
            new Color(1f, 1f, 1f, 0.18f));

        retryButton = CreateButton(card.transform, "RetryButton", retryButtonText,
            new Vector2(0f, -120f), new Vector2(520f, 82f), retryButtonColor, RetryLevel);
        menuButton = CreateButton(card.transform, "MenuButton", menuButtonText,
            new Vector2(0f, -220f), new Vector2(520f, 74f), menuButtonColor, BackToMainMenu);

        CreateText(card.transform, "Footer", "SETIAP PERJALANAN PUNYA KESEMPATAN KEDUA",
            new Vector2(0f, -286f), new Vector2(680f, 28f), 15f, new Color(0.62f, 0.7f, 0.74f), FontStyles.Normal);

        gameOverPanel.SetActive(false);
    }

    private void EnsureEventSystem()
    {
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystem = eventSystemObj.AddComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<BaseInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        }
    }

    private TMP_Text CreateText(
        Transform parent,
        string name,
        string text,
        Vector2 position,
        Vector2 size,
        float fontSize,
        Color color,
        FontStyles style)
    {
        GameObject textObj = new GameObject(name, typeof(RectTransform));
        textObj.transform.SetParent(parent, false);

        TextMeshProUGUI label = textObj.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = style;
        label.enableWordWrapping = true;
        label.raycastTarget = false;

        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        if (style == FontStyles.Bold)
        {
            Shadow textShadow = textObj.AddComponent<Shadow>();
            textShadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            textShadow.effectDistance = new Vector2(2f, -2f);
        }

        return label;
    }

    private void CreateShape(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        GameObject shape = new GameObject(name, typeof(RectTransform));
        shape.transform.SetParent(parent, false);

        Image image = shape.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        RectTransform rect = shape.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    private Button CreateButton(
        Transform parent,
        string name,
        string buttonText,
        Vector2 position,
        Vector2 size,
        Color normalColor,
        UnityEngine.Events.UnityAction onClickAction)
    {
        GameObject buttonObj = new GameObject(name, typeof(RectTransform));
        buttonObj.transform.SetParent(parent, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = normalColor;
        Button button = buttonObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = Color.Lerp(normalColor, Color.white, 0.18f);
        colors.pressedColor = Color.Lerp(normalColor, Color.black, 0.18f);
        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        button.colors = colors;
        button.onClick.AddListener(onClickAction);

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = size;
        buttonRect.anchoredPosition = position;

        Shadow buttonShadow = buttonObj.AddComponent<Shadow>();
        buttonShadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
        buttonShadow.effectDistance = new Vector2(0f, -5f);
        Outline buttonOutline = buttonObj.AddComponent<Outline>();
        buttonOutline.effectColor = new Color(1f, 1f, 1f, 0.18f);
        buttonOutline.effectDistance = new Vector2(1f, -1f);

        GameObject textObj = new GameObject("Text", typeof(RectTransform));
        textObj.transform.SetParent(buttonObj.transform, false);

        TextMeshProUGUI buttonTextComp = textObj.AddComponent<TextMeshProUGUI>();
        buttonTextComp.text = buttonText;
        buttonTextComp.fontSize = buttonFontSize;
        buttonTextComp.color = Color.white;
        buttonTextComp.alignment = TextAlignmentOptions.Center;
        buttonTextComp.fontStyle = FontStyles.Bold;
        buttonTextComp.raycastTarget = false;

        RectTransform btnTextRect = textObj.GetComponent<RectTransform>();
        btnTextRect.anchorMin = Vector2.zero;
        btnTextRect.anchorMax = Vector2.one;
        btnTextRect.offsetMin = new Vector2(12f, 0f);
        btnTextRect.offsetMax = new Vector2(-12f, 0f);

        return button;
    }

    /// <summary>
    /// Pastikan game tidak tetap paused jika scene dimuat ulang.
    /// </summary>
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}