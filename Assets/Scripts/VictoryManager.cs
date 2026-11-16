using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manager untuk Victory/Completion screen.
/// Script ini akan otomatis membuat UI Victory saat runtime.
///
/// Cara kerja:
/// 1. Tempelkan script ini ke GameObject kosong di scene game (misal: "VictoryManager")
/// 2. Saat player menyelesaikan misi (boss mati + bicara dengan NPC), panggil: VictoryManager.Instance.ShowVictory()
/// 3. UI akan muncul dengan tombol "SELESAI" (kembali ke menu utama)
/// </summary>
public class VictoryManager : MonoBehaviour
{
    public static VictoryManager Instance { get; private set; }

    [Header("Victory Settings")]
    [Tooltip("Nama scene untuk Menu Utama (Start Screen)")]
    public string mainMenuSceneName = "StartScreen";

    [Tooltip("Level saat ini (untuk save progress)")]
    public int currentLevel = 3;

    [Tooltip("Nomor level terakhir dalam game")]
    public int finalLevelNumber = 5;

    [Tooltip("Delay sebelum Victory UI muncul (dalam detik)")]
    public float victoryDelay = 0.5f;

    [Header("UI Text Settings")]
    [Tooltip("Teks yang ditampilkan saat Victory")]
    public string victoryText = "SELAMAT!";

    [Tooltip("Subteks yang ditampilkan (misal: 'Misi Selesai!')")]
    public string victorySubText = "Misi Selesai!";

    [Tooltip("Teks tombol selesai")]
    public string finishButtonText = "SELESAI";

    [Header("Finale Text Settings")]
    public string finalVictoryText = "GAME TAMAT!";
    [TextArea] public string finalVictorySubText =
        "Kamu berhasil menuntaskan seluruh petualangan dan menyelamatkan lingkungan!";
    public string finalFinishButtonText = "KEMBALI KE MENU";

    [Header("Visual Settings")]
    [Tooltip("Warna background Victory (dengan alpha)")]
    public Color backgroundColor = new Color(0.015f, 0.06f, 0.045f, 0.84f);

    [Tooltip("Warna teks Victory")]
    public Color textColor = Color.white;

    [Tooltip("Ukuran font teks Victory")]
    public float victoryFontSize = 72f;

    [Tooltip("Ukuran font subteks")]
    public float subTextFontSize = 36f;

    [Tooltip("Ukuran font tombol")]
    public float buttonFontSize = 28f;

    public Color cardColor = new Color(0.07f, 0.16f, 0.12f, 0.99f);
    public Color accentColor = new Color(1f, 0.78f, 0.28f, 1f);
    public Color finishButtonColor = new Color(0.22f, 0.52f, 0.31f, 1f);

    [Header("Audio")]
    [Tooltip("Mainkan sound effect saat victory")]
    public bool playVictorySound = true;

    // UI Components (dibuat saat runtime)
    private GameObject victoryPanel;
    private RectTransform victoryCardRect;
    private CanvasGroup victoryCanvasGroup;
    private TMP_Text victoryKickerLabel;
    private TMP_Text victoryTextLabel;
    private TMP_Text victorySubTextLabel;
    private TMP_Text finalTimeCaptionLabel;
    private TMP_Text finalTimeValueLabel;
    private Button finishButton;
    private Canvas victoryCanvas;

    // State
    private bool isVictory = false;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            // Buat UI Victory di Awake (bukan Start) agar langsung siap
            // saat auto-created oleh NPC.OpenDialog()
            CreateVictoryUI();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Tampilkan Victory screen.
    /// Dipanggil oleh NPC saat player menyelesaikan misi boss.
    /// </summary>
    public void ShowVictory()
    {
        if (isVictory) return;

        isVictory = true;

        int completedLevel = LevelTimer.Instance != null
            ? LevelTimer.Instance.currentLevel
            : currentLevel;
        bool isFinalLevel = completedLevel >= finalLevelNumber;
        victoryKickerLabel.text = isFinalLevel
            ? "SELURUH PETUALANGAN SELESAI"
            : $"LEVEL {completedLevel} SELESAI";
        victoryTextLabel.text = isFinalLevel ? finalVictoryText : victoryText;
        victorySubTextLabel.text = isFinalLevel ? finalVictorySubText : victorySubText;

        TMP_Text finishButtonLabel = finishButton.GetComponentInChildren<TMP_Text>();
        if (finishButtonLabel != null)
        {
            finishButtonLabel.text = isFinalLevel ? finalFinishButtonText : finishButtonText;
        }

        float? completionTime = SaveLevelProgress();
        finalTimeCaptionLabel.gameObject.SetActive(isFinalLevel);
        finalTimeValueLabel.gameObject.SetActive(isFinalLevel);
        if (isFinalLevel)
        {
            finalTimeCaptionLabel.text = $"WAKTU LEVEL {completedLevel}";
            finalTimeValueLabel.text = completionTime.HasValue
                ? GameProgress.FormatTime(completionTime.Value)
                : "TIDAK TERSEDIA";
        }

        // Mainkan victory sound
        if (playVictorySound && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDeathSound(); // Fallback ke death sound
        }

        // Stop semua sound effect yang sedang berjalan
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSoundEffects();
        }

        // Mulai coroutine untuk show victory dengan delay
        StartCoroutine(ShowVictoryWithDelay());
    }

    // Simpan progress level ke PlayerPrefs
    private float? SaveLevelProgress()
    {
        if (LevelTimer.Instance != null)
        {
            return LevelTimer.Instance.CompleteLevel();
        }

        GameProgress.CompleteLevel(currentLevel, 999f);
        return null;
    }

    private IEnumerator ShowVictoryWithDelay()
    {
        // Tunggu delay
        if (victoryDelay > 0)
        {
            yield return new WaitForSecondsRealtime(victoryDelay);
        }

        // Pause game
        Time.timeScale = 0f;

        // Tampilkan panel Victory
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            victoryPanel.transform.SetAsLastSibling();
            StartCoroutine(AnimateVictoryIn());
        }
    }

    private IEnumerator AnimateVictoryIn()
    {
        victoryCanvasGroup.alpha = 0f;
        victoryCardRect.localScale = Vector3.one * 0.9f;

        const float duration = 0.45f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            victoryCanvasGroup.alpha = easedT;
            victoryCardRect.localScale = Vector3.Lerp(Vector3.one * 0.9f, Vector3.one, easedT);
            yield return null;
        }

        victoryCanvasGroup.alpha = 1f;
        victoryCardRect.localScale = Vector3.one;
    }

    /// <summary>
    /// Kembali ke Menu Utama (Start Screen).
    /// Dipanggil saat tombol "SELESAI" ditekan.
    /// </summary>
    public void FinishGame()
    {
        Time.timeScale = 1f;

        // Reset victory state
        isVictory = false;

        // Reset trash points via GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.isGameOver = false;
            GameManager.Instance.ResetTrashPoints();
        }

        // Load scene Menu Utama
        SceneManager.LoadScene(mainMenuSceneName);
    }

    /// <summary>
    /// Cek apakah game sedang dalam state Victory.
    /// </summary>
    public bool IsVictory()
    {
        return isVictory;
    }

    /// <summary>
    /// Buat UI Victory secara programmatically saat runtime.
    /// Tidak perlu setup manual di Unity Editor.
    /// </summary>
    private void CreateVictoryUI()
    {
        // Cari Canvas yang sudah ada di scene, atau buat baru
        Canvas existingCanvas = FindObjectOfType<Canvas>();
        if (existingCanvas != null)
        {
            // Gunakan canvas yang sudah ada, buat panel sebagai child
            victoryCanvas = existingCanvas;
        }
        else
        {
            // Buat Canvas baru jika tidak ada
            GameObject canvasObj = new GameObject("VictoryCanvas");
            victoryCanvas = canvasObj.AddComponent<Canvas>();
            victoryCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Set CanvasScaler untuk responsive UI
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
        }

        victoryPanel = new GameObject("VictoryPanel", typeof(RectTransform));
        victoryPanel.transform.SetParent(victoryCanvas.transform, false);

        Image panelImage = victoryPanel.AddComponent<Image>();
        panelImage.color = backgroundColor;

        RectTransform panelRect = victoryPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        victoryCanvasGroup = victoryPanel.AddComponent<CanvasGroup>();

        GameObject card = new GameObject("VictoryCard", typeof(RectTransform));
        card.transform.SetParent(victoryPanel.transform, false);
        victoryCardRect = card.GetComponent<RectTransform>();
        victoryCardRect.anchorMin = new Vector2(0.5f, 0.5f);
        victoryCardRect.anchorMax = new Vector2(0.5f, 0.5f);
        victoryCardRect.sizeDelta = new Vector2(860f, 680f);

        Image cardImage = card.AddComponent<Image>();
        cardImage.color = cardColor;
        Shadow cardShadow = card.AddComponent<Shadow>();
        cardShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        cardShadow.effectDistance = new Vector2(0f, -12f);
        Outline cardOutline = card.AddComponent<Outline>();
        cardOutline.effectColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.55f);
        cardOutline.effectDistance = new Vector2(2f, -2f);

        CreateShape(card.transform, "AccentBar", new Vector2(0f, 336f), new Vector2(860f, 8f), accentColor);
        victoryKickerLabel = CreateText(card.transform, "Kicker", "SELURUH PETUALANGAN SELESAI",
            new Vector2(0f, 245f), new Vector2(720f, 38f), 20f, accentColor, FontStyles.Bold);
        victoryTextLabel = CreateText(card.transform, "VictoryText", victoryText,
            new Vector2(0f, 145f), new Vector2(760f, 105f), victoryFontSize, textColor, FontStyles.Bold);
        victorySubTextLabel = CreateText(card.transform, "VictorySubText", victorySubText,
            new Vector2(0f, 40f), new Vector2(700f, 90f), subTextFontSize,
            new Color(0.84f, 0.91f, 0.85f), FontStyles.Normal);

        CreateShape(card.transform, "Divider", new Vector2(0f, -42f), new Vector2(590f, 2f),
            new Color(1f, 1f, 1f, 0.18f));
        CreateShape(card.transform, "MedalLeft", new Vector2(-34f, -96f), new Vector2(16f, 16f), accentColor, 45f);
        CreateShape(card.transform, "MedalCenter", new Vector2(0f, -96f), new Vector2(22f, 22f), accentColor, 45f);
        CreateShape(card.transform, "MedalRight", new Vector2(34f, -96f), new Vector2(16f, 16f), accentColor, 45f);

        finalTimeCaptionLabel = CreateText(card.transform, "FinalTimeCaption", "WAKTU LEVEL 5",
            new Vector2(0f, -137f), new Vector2(500f, 28f), 18f, accentColor, FontStyles.Bold);
        finalTimeValueLabel = CreateText(card.transform, "FinalTimeValue", "--:--",
            new Vector2(0f, -177f), new Vector2(500f, 48f), 36f, textColor, FontStyles.Bold);
        finishButton = CreateButton(card.transform, "FinishButton", finishButtonText,
            new Vector2(0f, -250f), new Vector2(520f, 76f), finishButtonColor, FinishGame);
        CreateText(card.transform, "Footer", "TERIMA KASIH SUDAH MENJAGA LINGKUNGAN",
            new Vector2(0f, -318f), new Vector2(720f, 24f), 15f,
            new Color(0.66f, 0.77f, 0.69f), FontStyles.Normal);

        victoryPanel.SetActive(false);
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

    private void CreateShape(
        Transform parent,
        string name,
        Vector2 position,
        Vector2 size,
        Color color,
        float rotation = 0f)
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
        rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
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