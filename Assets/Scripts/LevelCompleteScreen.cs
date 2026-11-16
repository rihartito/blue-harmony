using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Panel info penyelesaian level (waktu tempuh + bintang) yang muncul saat player
/// mengaktifkan portal teleportasi, sebelum pindah ke level berikutnya.
///
/// Cara kerja:
/// 1. Teleport memanggil LevelCompleteScreen.EnsureExists() lalu Show(...).
/// 2. Game di-pause, panel muncul berisi waktu dan bintang.
/// 3. Tombol "LANJUT" memanggil callback dari Teleport untuk memuat scene berikutnya.
/// 4. Object ini tidak DontDestroyOnLoad, jadi ikut hancur saat pindah scene
///    (canvas-nya tidak mengganggu FindObjectOfType&lt;Canvas&gt; di scene lain).
/// </summary>
public class LevelCompleteScreen : MonoBehaviour
{
    public static LevelCompleteScreen Instance { get; private set; }

    public bool IsShowing => isShowing;

    [Header("Text Settings")]
    public string titleText = "LEVEL SELESAI!";
    public string timeLabelText = "WAKTU TEMPUH";
    public string starLabelText = "BINTANG";
    public string continueButtonText = "LANJUT";

    [Header("Font Size")]
    public float titleFontSize = 54f;
    public float subtitleFontSize = 26f;
    public float labelFontSize = 24f;
    public float valueFontSize = 54f;
    public float buttonFontSize = 36f;

    [Header("Colors")]
    public Color overlayColor = new Color(0f, 0f, 0f, 0.85f);
    public Color cardColor = new Color(0.12f, 0.13f, 0.18f, 0.97f);
    public Color titleColor = Color.white;
    public Color subtitleColor = new Color(0.8f, 0.8f, 0.85f, 1f);
    public Color labelColor = new Color(0.65f, 0.65f, 0.72f, 1f);
    public Color timeThreeStarsColor = new Color(0.35f, 0.85f, 0.4f, 1f);
    public Color timeTwoStarsColor = new Color(1f, 0.85f, 0f, 1f);
    public Color timeOneStarColor = new Color(1f, 0.5f, 0.35f, 1f);
    public Color starActiveColor = new Color(1f, 0.85f, 0f, 1f);
    public Color starInactiveColor = new Color(0.45f, 0.45f, 0.5f, 1f);

    public Color continueColor = new Color(0.2f, 0.6f, 0.25f, 1f);
    public Color continueHoverColor = new Color(0.3f, 0.72f, 0.35f, 1f);
    public Color continuePressedColor = new Color(0.12f, 0.48f, 0.16f, 1f);

    [Header("Star Settings")]
    public string starCharacter = "*";
    public float starSpacing = 6f;

    [Header("Layout")]
    public Vector2 cardSize = new Vector2(900, 840);
    public Vector2 continueButtonSize = new Vector2(520, 90);
    public int canvasSortingOrder = 2000;

    private bool isShowing = false;
    private GameObject canvasRoot;
    private GameObject panel;
    private TMP_Text subtitleLabel;
    private TMP_Text timeValueLabel;
    private TMP_Text starValueLabel;
    private UnityAction onContinue;

    private PlayerMovements playerMovement;
    private player_combat playerCombat;

    public static LevelCompleteScreen EnsureExists()
    {
        if (Instance == null)
        {
            GameObject screenObj = new GameObject("LevelCompleteScreen");
            screenObj.AddComponent<LevelCompleteScreen>();
        }
        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CreateUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        Time.timeScale = 1f;
    }

    public void Show(int level, float completionTime, int stars, UnityAction continueAction)
    {
        if (isShowing) return;

        isShowing = true;
        onContinue = continueAction;

        subtitleLabel.text = $"LEVEL {level}";
        timeValueLabel.text = GameProgress.FormatTime(completionTime);
        timeValueLabel.color = GetTimeColor(stars);
        starValueLabel.text = BuildStarDisplay(stars);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSoundEffects();
        }

        DisablePlayerControls();

        Time.timeScale = 0f;
        canvasRoot.SetActive(true);
    }

    private void OnContinueClicked()
    {
        if (!isShowing) return;

        isShowing = false;
        Time.timeScale = 1f;
        canvasRoot.SetActive(false);

        EnablePlayerControls();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("ButtonClick");
        }

        UnityAction callback = onContinue;
        onContinue = null;

        if (callback != null)
        {
            callback.Invoke();
        }
    }

    private Color GetTimeColor(int stars)
    {
        if (stars >= 3) return timeThreeStarsColor;
        if (stars == 2) return timeTwoStarsColor;
        return timeOneStarColor;
    }

    private string BuildStarDisplay(int stars)
    {
        string gap = "";
        int spaces = Mathf.RoundToInt(starSpacing);
        for (int i = 0; i < spaces; i++) gap += " ";

        string display = "";
        for (int s = 0; s < 3; s++)
        {
            Color color = s < stars ? starActiveColor : starInactiveColor;
            display += $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{starCharacter}</color>";

            if (s < 2) display += gap;
        }

        return display;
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

    private void CreateUI()
    {
        canvasRoot = new GameObject("LevelCompleteCanvas", typeof(RectTransform));
        canvasRoot.transform.SetParent(transform, false);
        canvasRoot.SetActive(false);

        Canvas canvas = canvasRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = canvasSortingOrder;

        CanvasScaler scaler = canvasRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasRoot.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Overlay", typeof(RectTransform));
        panel.transform.SetParent(canvasRoot.transform, false);

        Image overlayImage = panel.AddComponent<Image>();
        overlayImage.color = overlayColor;

        RectTransform overlayRect = panel.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        GameObject cardObj = new GameObject("Card", typeof(RectTransform));
        cardObj.transform.SetParent(panel.transform, false);

        Image cardImage = cardObj.AddComponent<Image>();
        cardImage.color = cardColor;

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = cardSize;
        cardRect.anchoredPosition = Vector2.zero;

        Shadow cardShadow = cardObj.AddComponent<Shadow>();
        cardShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        cardShadow.effectDistance = new Vector2(6f, -6f);

        CreateText(cardObj.transform, "Title", titleText,
            new Vector2(0f, 150f), new Vector2(760f, 90f), titleFontSize, titleColor, FontStyles.Bold);

        subtitleLabel = CreateText(cardObj.transform, "Subtitle", "LEVEL 1",
            new Vector2(0f, 80f), new Vector2(500f, 45f), subtitleFontSize, subtitleColor, FontStyles.Bold);

        CreateText(cardObj.transform, "TimeLabel", timeLabelText,
            new Vector2(-215f, 10f), new Vector2(390f, 40f), labelFontSize, labelColor, FontStyles.Bold);

        timeValueLabel = CreateText(cardObj.transform, "TimeValue", "00:00",
            new Vector2(-215f, -60f), new Vector2(390f, 85f), valueFontSize, timeThreeStarsColor, FontStyles.Bold);

        CreateText(cardObj.transform, "StarLabel", starLabelText,
            new Vector2(215f, 10f), new Vector2(390f, 40f), labelFontSize, labelColor, FontStyles.Bold);

        starValueLabel = CreateText(cardObj.transform, "StarValue", "",
            new Vector2(215f, -60f), new Vector2(390f, 85f), valueFontSize, starActiveColor, FontStyles.Bold);

        CreateButton(cardObj.transform, "ContinueButton", continueButtonText,
            new Vector2(0f, -155f), continueButtonSize, continueColor, continueHoverColor,
            continuePressedColor, OnContinueClicked);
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
        label.raycastTarget = false;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = size;
        textRect.anchoredPosition = position;

        return label;
    }

    private Button CreateButton(Transform parent, string name, string label, Vector2 position,
        Vector2 size, Color normalColor, Color hoverColor, Color pressedColor,
        UnityAction onClick)
    {
        GameObject buttonObj = new GameObject(name, typeof(RectTransform));
        buttonObj.transform.SetParent(parent, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = normalColor;

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = size;
        buttonRect.anchoredPosition = position;

        Shadow buttonShadow = buttonObj.AddComponent<Shadow>();
        buttonShadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
        buttonShadow.effectDistance = new Vector2(3f, -3f);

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
        buttonLabel.fontSize = buttonFontSize;
        buttonLabel.color = Color.white;
        buttonLabel.alignment = TextAlignmentOptions.Center;
        buttonLabel.fontStyle = FontStyles.Bold;
        buttonLabel.enableWordWrapping = false;
        buttonLabel.overflowMode = TextOverflowModes.Overflow;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.offsetMin = new Vector2(10f, 0f);
        textRect.offsetMax = new Vector2(-10f, 0f);

        return button;
    }
}
