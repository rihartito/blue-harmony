using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelSelectScreen : MonoBehaviour
{
    [Header("UI Settings")]
    public string titleText = "PILIH LEVEL";
    [Tooltip("Font Title (kosongkan untuk font default TMP)")]
    public TMP_FontAsset titleFont;
    public float titleFontSize = 80f;
    public Color titleColor = new Color(0.15f, 0.15f, 0.2f, 1f);
    public Color titleShadowColor = new Color(1f, 0.85f, 0f, 0.8f);
    public Vector2 titlePosition = new Vector2(0, 400);
    public Vector2 titleSize = new Vector2(800, 120);

    [Header("Subtitle Settings")]
    public string subtitleText = "Selesaikan setiap level secepat mungkin!";
    [Tooltip("Font Subtitle (kosongkan untuk font default TMP)")]
    public TMP_FontAsset subtitleFont;
    public float subtitleFontSize = 40f;
    public Color subtitleColor = new Color(0.4f, 0.4f, 0.45f, 1f);
    public Vector2 subtitlePosition = new Vector2(0, 320);
    public Vector2 subtitleSize = new Vector2(1200, 50);

    [Header("Level Button Settings")]
    [Tooltip("Sprite tombol level (kosongkan untuk warna solid). Warna di bawah jadi tint di atas sprite.")]
    public Sprite levelButtonSprite;
    public float buttonSize = 200f;
    public float buttonSpacing = 50f;
    public Vector2 levelContainerPosition = new Vector2(0, 30);
    public Color buttonNormalColor = new Color(0.25f, 0.65f, 0.3f, 1f);
    public Color buttonHoverColor = new Color(0.35f, 0.75f, 0.4f, 1f);
    public Color buttonPressedColor = new Color(0.15f, 0.45f, 0.2f, 1f);
    public Color buttonLockedColor = new Color(0.55f, 0.55f, 0.55f, 1f);
    public Color textColor = Color.white;
    [Tooltip("Sprite kartu level (kosongkan untuk warna solid)")]
    public Sprite cardSprite;
    public Color panelColor = new Color(0.95f, 0.93f, 0.88f, 1f);
    public Color panelBorderColor = new Color(0.85f, 0.75f, 0.55f, 1f);

    [Header("Spacing Between Elements")]
    public float starToLabelSpacing = 10f;
    public float labelToButtonSpacing = 10f;
    public float buttonToTimeSpacing = 15f;

    [Header("Star Settings")]
    public float starFontSize = 60f;
    public Color starActiveColor = new Color(1f, 0.85f, 0f, 1f);
    public Color starInactiveColor = new Color(0.7f, 0.7f, 0.7f, 0.5f);
    public string starCharacter = "*";
    public float starSpacing = 5f;
    public Vector2 starPosition = new Vector2(0, 0);
    public Vector2 starSize = new Vector2(230, 80);

    [Header("Time Display Settings")]
    public float timeFontSize = 50f;
    public Color timeColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color timeCompletedColor = new Color(0.2f, 0.6f, 0.2f, 1f);
    public Vector2 timePosition = new Vector2(0, -28);
    public Vector2 timeSize = new Vector2(200, 30);

    [Header("Label Settings")]
    public float labelFontSize = 48f;
    public Color labelColor = new Color(0.25f, 0.25f, 0.3f, 1f);
    public Vector2 labelPosition = new Vector2(0, -39);
    public Vector2 labelSize = new Vector2(200, 35);

    [Header("Lock Text Settings")]
    public string lockText = "LOCKED";
    public float lockFontSize = 18f;
    public Color lockTextColor = new Color(0.4f, 0.4f, 0.4f, 0.9f);
    public Vector2 lockPosition = new Vector2(0, 0);
    public Vector2 lockSize = new Vector2(60, 30);

    [Header("Back Button")]
    public bool showBackButton = true;
    public string backButtonText = "KEMBALI";
    [Tooltip("Sprite tombol Kembali (kosongkan untuk warna solid)")]
    public Sprite backButtonSprite;
    public Color backbuttonColor = new Color(0.85f, 0.25f, 0.2f, 1f);
    public Color backbuttonHoverColor = new Color(0.95f, 0.35f, 0.3f, 1f);
    public Vector2 backButtonTextPosition = new Vector2(0, 100);
    public Vector2 backButtonTextSize = new Vector2(280, 70);

    [Header("Background Settings")]
    [Tooltip("Sprite background (kosongkan untuk warna solid)")]
    public Sprite backgroundSprite;
    public Color backgroundColorTop = new Color(0.95f, 0.93f, 0.88f, 1f);
    public Color backgroundColorBottom = new Color(0.88f, 0.85f, 0.78f, 1f);
    public bool showCenterPanel = true;
    [Tooltip("Sprite center panel (kosongkan untuk warna solid)")]
    public Sprite centerPanelSprite;
    public Vector2 centerPanelPosition = new Vector2(0, -20);
    public Vector2 centerPanelSize = new Vector2(1400, 550);
    public Color centerPanelColor = new Color(1f, 1f, 1f, 0.6f);

    [Header("Animation")]
    public float buttonAnimationDelay = 0.08f;
    public float animationDuration = 0.4f;

    private Canvas mainCanvas;
    private Button[] levelButtons = new Button[5];
    private TextMeshProUGUI[] starTexts = new TextMeshProUGUI[5];
    private bool[] levelCompleted = new bool[5];

    private void Start()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventObj = new GameObject("EventSystem");
            eventObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        if (transform.childCount > 0)
        {
            mainCanvas = GetComponentInChildren<Canvas>();
            if (mainCanvas != null)
            {
                BindExistingUI();
            }
            else
            {
                Debug.LogWarning("LevelSelectScreen: ada children tapi tidak ditemukan Canvas.", this);
            }
        }
        else
        {
            CreateUI();
        }

        StartCoroutine(AnimateButtonsOnStart());
    }

    private void BindExistingUI()
    {
        // Back button
        Button backBtn = mainCanvas.transform.Find("BackButton")?.GetComponent<Button>();
        if (backBtn != null)
        {
            backBtn.onClick.RemoveAllListeners();
            backBtn.onClick.AddListener(OnBackButtonClicked);
        }

        // Level buttons + refresh data progress
        for (int i = 0; i < 5; i++)
        {
            int levelIndex = i + 1;
            Transform levelTransform = mainCanvas.transform.Find($"Level_{levelIndex}");
            if (levelTransform == null) continue;

            levelCompleted[i] = GameProgress.IsLevelCompleted(levelIndex);
            int stars = GameProgress.GetStars(levelIndex);
            bool isUnlocked = GameProgress.IsLevelUnlocked(levelIndex);
            float bestTime = GameProgress.GetBestTime(levelIndex);

            // Card & border color
            Transform cardTransform = levelTransform.Find("Card");
            if (cardTransform != null)
            {
                Image cardImage = cardTransform.GetComponent<Image>();
                if (cardImage != null)
                {
                    cardImage.color = isUnlocked ? panelColor : new Color(0.85f, 0.85f, 0.85f, 1f);
                }

                Transform borderTransform = cardTransform.Find("Border");
                if (borderTransform != null)
                {
                    Image borderImage = borderTransform.GetComponent<Image>();
                    if (borderImage != null)
                    {
                        borderImage.color = isUnlocked ? panelBorderColor : new Color(0.7f, 0.7f, 0.7f, 1f);
                    }
                }
            }

            // Stars
            Transform starTransform = levelTransform.Find("Stars");
            if (starTransform != null)
            {
                starTexts[i] = starTransform.GetComponent<TextMeshProUGUI>();
            }
            UpdateStarDisplay(i, stars, isUnlocked);

            // Label color
            Transform labelTransform = levelTransform.Find("LevelLabel");
            if (labelTransform != null)
            {
                TextMeshProUGUI labelTMP = labelTransform.GetComponent<TextMeshProUGUI>();
                if (labelTMP != null)
                {
                    labelTMP.color = isUnlocked ? labelColor : new Color(0.6f, 0.6f, 0.6f, 1f);
                }
            }

            // Button
            Transform buttonTransform = levelTransform.Find("LevelButton");
            if (buttonTransform == null) continue;

            levelButtons[i] = buttonTransform.GetComponent<Button>();
            if (levelButtons[i] == null) continue;

            levelButtons[i].onClick.RemoveAllListeners();

            Image buttonImage = buttonTransform.GetComponent<Image>();
            ColorBlock colors = levelButtons[i].colors;
            colors.normalColor = isUnlocked ? buttonNormalColor : buttonLockedColor;
            colors.highlightedColor = isUnlocked ? buttonHoverColor : buttonLockedColor;
            colors.pressedColor = isUnlocked ? buttonPressedColor : buttonLockedColor;
            colors.disabledColor = buttonLockedColor;
            levelButtons[i].colors = colors;

            if (buttonImage != null)
            {
                buttonImage.color = isUnlocked ? buttonNormalColor : buttonLockedColor;
            }

            // Level number color
            Transform textTransform = buttonTransform.Find("LevelText");
            if (textTransform != null)
            {
                TextMeshProUGUI levelTMP = textTransform.GetComponent<TextMeshProUGUI>();
                if (levelTMP != null)
                {
                    levelTMP.color = isUnlocked ? textColor : new Color(0.75f, 0.75f, 0.75f, 1f);
                }
            }

            // Best time
            Transform timeTransform = levelTransform.Find("BestTime");
            if (timeTransform != null)
            {
                TextMeshProUGUI timeTMP = timeTransform.GetComponent<TextMeshProUGUI>();
                if (timeTMP != null)
                {
                    if (levelCompleted[i] && bestTime > 0)
                    {
                        timeTMP.text = GameProgress.FormatTime(bestTime);
                        timeTMP.color = timeCompletedColor;
                    }
                    else
                    {
                        timeTMP.text = "--:--";
                        timeTMP.color = timeColor;
                    }
                }
            }

            // Lock
            Transform lockTransform = buttonTransform.Find("Lock");
            if (isUnlocked)
            {
                levelButtons[i].interactable = true;

                int capturedLevel = levelIndex;
                levelButtons[i].onClick.AddListener(() => OnLevelButtonClicked(capturedLevel));

                if (lockTransform != null)
                {
                    if (Application.isPlaying) Destroy(lockTransform.gameObject);
                    else DestroyImmediate(lockTransform.gameObject);
                }
            }
            else
            {
                levelButtons[i].interactable = false;

                if (lockTransform == null)
                {
                    CreateLock(buttonTransform);
                }
            }
        }
    }

    [ContextMenu("Create UI")]
    public void CreateUI()
    {
        if (transform.childCount > 0) return;

        GameObject canvasObj = new GameObject("LevelSelectCanvas");
        canvasObj.transform.SetParent(transform, false);
        mainCanvas = canvasObj.AddComponent<Canvas>();
        mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        mainCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        CreateBackground();
        CreateTitle();
        CreateLevelButtons();

        if (showBackButton)
        {
            CreateBackButton();
        }
    }

    private void CreateBackground()
    {
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(mainCanvas.transform, false);

        Image bgImage = bgObj.AddComponent<Image>();
        if (backgroundSprite != null)
        {
            bgImage.sprite = backgroundSprite;
            bgImage.type = Image.Type.Simple;
            bgImage.color = Color.white;
        }
        else
        {
            bgImage.color = backgroundColorTop;
        }

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Decorative panel di tengah
        if (showCenterPanel)
        {
            GameObject centerPanel = new GameObject("CenterPanel");
            centerPanel.transform.SetParent(bgObj.transform, false);

            Image panelImage = centerPanel.AddComponent<Image>();
            if (centerPanelSprite != null)
            {
                panelImage.sprite = centerPanelSprite;
                panelImage.type = Image.Type.Simple;
            }
            panelImage.color = centerPanelColor;

            RectTransform panelRect = centerPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = centerPanelSize;
            panelRect.anchoredPosition = centerPanelPosition;

            // Shadow untuk panel
            Shadow panelShadow = centerPanel.AddComponent<Shadow>();
            panelShadow.effectColor = new Color(0, 0, 0, 0.2f);
            panelShadow.effectDistance = new Vector2(5, -5);
        }
    }

    private void CreateTitle()
    {
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(mainCanvas.transform, false);

        TextMeshProUGUI titleTMP = titleObj.AddComponent<TextMeshProUGUI>();
        if (titleFont != null) titleTMP.font = titleFont;
        titleTMP.text = titleText;
        titleTMP.fontSize = titleFontSize;
        titleTMP.color = titleColor;
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.fontStyle = FontStyles.Bold;

        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.sizeDelta = titleSize;
        titleRect.anchoredPosition = titlePosition;

        Shadow shadow1 = titleObj.AddComponent<Shadow>();
        shadow1.effectColor = titleShadowColor;
        shadow1.effectDistance = new Vector2(2, -2);

        Outline outline1 = titleObj.AddComponent<Outline>();
        outline1.effectColor = new Color(1f, 0.85f, 0f, 0.3f);
        outline1.effectDistance = new Vector2(1, -1);

        // Subtitle
        GameObject subtitleObj = new GameObject("Subtitle");
        subtitleObj.transform.SetParent(mainCanvas.transform, false);

        TextMeshProUGUI subtitleTMP = subtitleObj.AddComponent<TextMeshProUGUI>();
        if (subtitleFont != null) subtitleTMP.font = subtitleFont;
        subtitleTMP.text = subtitleText;
        subtitleTMP.fontSize = subtitleFontSize;
        subtitleTMP.color = subtitleColor;
        subtitleTMP.alignment = TextAlignmentOptions.Center;

        RectTransform subtitleRect = subtitleObj.GetComponent<RectTransform>();
        subtitleRect.anchorMin = new Vector2(0.5f, 0.5f);
        subtitleRect.anchorMax = new Vector2(0.5f, 0.5f);
        subtitleRect.sizeDelta = subtitleSize;
        subtitleRect.anchoredPosition = subtitlePosition;
    }

    private void CreateLevelButtons()
    {
        float totalWidth = (5 * buttonSize) + (4 * buttonSpacing);
        float startX = -totalWidth / 2f + buttonSize / 2f;

        for (int i = 0; i < 5; i++)
        {
            int levelIndex = i + 1;
            float xPos = startX + i * (buttonSize + buttonSpacing);

            levelCompleted[i] = GameProgress.IsLevelCompleted(levelIndex);
            int stars = GameProgress.GetStars(levelIndex);
            bool isUnlocked = GameProgress.IsLevelUnlocked(levelIndex);
            float bestTime = GameProgress.GetBestTime(levelIndex);

            // Container
            GameObject levelObj = new GameObject($"Level_{levelIndex}");
            levelObj.transform.SetParent(mainCanvas.transform, false);

            RectTransform levelRect = levelObj.AddComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0.5f, 0.5f);
            levelRect.anchorMax = new Vector2(0.5f, 0.5f);
            levelRect.sizeDelta = new Vector2(buttonSize + 30, buttonSize + 160);
            levelRect.anchoredPosition = new Vector2(xPos, levelContainerPosition.y);

            // Card background
            GameObject cardObj = new GameObject("Card");
            cardObj.transform.SetParent(levelObj.transform, false);

            Image cardImage = cardObj.AddComponent<Image>();
            if (cardSprite != null)
            {
                cardImage.sprite = cardSprite;
                cardImage.type = Image.Type.Simple;
            }
            cardImage.color = isUnlocked ? panelColor : new Color(0.85f, 0.85f, 0.85f, 1f);

            RectTransform cardRect = cardObj.GetComponent<RectTransform>();
            cardRect.anchorMin = Vector2.zero;
            cardRect.anchorMax = Vector2.one;
            cardRect.sizeDelta = Vector2.zero;

            Shadow cardShadow = cardObj.AddComponent<Shadow>();
            cardShadow.effectColor = new Color(0, 0, 0, 0.15f);
            cardShadow.effectDistance = new Vector2(3, -3);

            // Border
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(cardObj.transform, false);

            Image borderImage = borderObj.AddComponent<Image>();
            borderImage.color = isUnlocked ? panelBorderColor : new Color(0.7f, 0.7f, 0.7f, 1f);

            RectTransform borderRect = borderObj.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.sizeDelta = new Vector2(6, 6);

            // Stars
            GameObject starObj = new GameObject("Stars");
            starObj.transform.SetParent(levelObj.transform, false);

            starTexts[i] = starObj.AddComponent<TextMeshProUGUI>();
            starTexts[i].fontSize = starFontSize;
            starTexts[i].alignment = TextAlignmentOptions.Center;
            starTexts[i].fontStyle = FontStyles.Bold;

            UpdateStarDisplay(i, stars, isUnlocked);

            RectTransform starRect = starObj.GetComponent<RectTransform>();
            starRect.anchorMin = new Vector2(0.5f, 1f);
            starRect.anchorMax = new Vector2(0.5f, 1f);
            starRect.sizeDelta = starSize;
            starRect.anchoredPosition = starPosition;

            // Level label
            GameObject labelObj = new GameObject("LevelLabel");
            labelObj.transform.SetParent(levelObj.transform, false);

            TextMeshProUGUI labelTMP = labelObj.AddComponent<TextMeshProUGUI>();
            labelTMP.text = $"LEVEL {levelIndex}";
            labelTMP.fontSize = labelFontSize;
            labelTMP.color = isUnlocked ? labelColor : new Color(0.6f, 0.6f, 0.6f, 1f);
            labelTMP.alignment = TextAlignmentOptions.Center;
            labelTMP.fontStyle = FontStyles.Bold;

            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.5f, 1f);
            labelRect.anchorMax = new Vector2(0.5f, 1f);
            labelRect.sizeDelta = labelSize;
            labelRect.anchoredPosition = labelPosition;

            // Main button
            GameObject buttonObj = new GameObject("LevelButton");
            buttonObj.transform.SetParent(levelObj.transform, false);

            Image buttonImage = buttonObj.AddComponent<Image>();
            if (levelButtonSprite != null)
            {
                buttonImage.sprite = levelButtonSprite;
                buttonImage.type = Image.Type.Simple;
            }
            buttonImage.color = isUnlocked ? buttonNormalColor : buttonLockedColor;

            levelButtons[i] = buttonObj.AddComponent<Button>();
            levelButtons[i].transition = Selectable.Transition.ColorTint;

            ColorBlock colors = levelButtons[i].colors;
            colors.normalColor = isUnlocked ? buttonNormalColor : buttonLockedColor;
            colors.highlightedColor = isUnlocked ? buttonHoverColor : buttonLockedColor;
            colors.pressedColor = isUnlocked ? buttonPressedColor : buttonLockedColor;
            colors.disabledColor = buttonLockedColor;
            levelButtons[i].colors = colors;

            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.sizeDelta = new Vector2(buttonSize, buttonSize);
            buttonRect.anchoredPosition = new Vector2(0, -30f);

            Shadow buttonShadow = buttonObj.AddComponent<Shadow>();
            buttonShadow.effectColor = new Color(0, 0, 0, 0.25f);
            buttonShadow.effectDistance = new Vector2(3, -3);

            // Level number
            GameObject textObj = new GameObject("LevelText");
            textObj.transform.SetParent(buttonObj.transform, false);

            TextMeshProUGUI levelTMP = textObj.AddComponent<TextMeshProUGUI>();
            levelTMP.text = levelIndex.ToString();
            levelTMP.fontSize = buttonSize * 0.45f;
            levelTMP.color = isUnlocked ? textColor : new Color(0.75f, 0.75f, 0.75f, 1f);
            levelTMP.alignment = TextAlignmentOptions.Center;
            levelTMP.fontStyle = FontStyles.Bold;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            // Time display
            GameObject timeObj = new GameObject("BestTime");
            timeObj.transform.SetParent(levelObj.transform, false);

            TextMeshProUGUI timeTMP = timeObj.AddComponent<TextMeshProUGUI>();
            if (levelCompleted[i] && bestTime > 0)
            {
                timeTMP.text = GameProgress.FormatTime(bestTime);
                timeTMP.color = timeCompletedColor;
            }
            else
            {
                timeTMP.text = "--:--";
                timeTMP.color = timeColor;
            }
            timeTMP.fontSize = timeFontSize;
            timeTMP.alignment = TextAlignmentOptions.Center;
            timeTMP.fontStyle = FontStyles.Bold;

            RectTransform timeRect = timeObj.GetComponent<RectTransform>();
            timeRect.anchorMin = new Vector2(0.5f, 0f);
            timeRect.anchorMax = new Vector2(0.5f, 0f);
            timeRect.sizeDelta = timeSize;
            timeRect.anchoredPosition = timePosition;

            // Setup button
            int capturedLevel = levelIndex;
            if (isUnlocked)
            {
                levelButtons[i].onClick.AddListener(() => OnLevelButtonClicked(capturedLevel));
            }
            else
            {
                levelButtons[i].interactable = false;
                CreateLock(buttonObj.transform);
            }
        }
    }

    private void CreateLock(Transform parent)
    {
        GameObject lockObj = new GameObject("Lock");
        lockObj.transform.SetParent(parent, false);

        TextMeshProUGUI lockTMP = lockObj.AddComponent<TextMeshProUGUI>();
        lockTMP.text = lockText;
        lockTMP.fontSize = lockFontSize;
        lockTMP.color = lockTextColor;
        lockTMP.alignment = TextAlignmentOptions.Center;
        lockTMP.fontStyle = FontStyles.Bold;

        RectTransform lockRect = lockObj.GetComponent<RectTransform>();
        lockRect.anchorMin = new Vector2(0.5f, 0.5f);
        lockRect.anchorMax = new Vector2(0.5f, 0.5f);
        lockRect.sizeDelta = lockSize;
        lockRect.anchoredPosition = lockPosition;
    }

    private void UpdateStarDisplay(int index, int stars, bool isUnlocked)
    {
        if (starTexts[index] == null) return;

        string gap = "";
        int spaces = Mathf.RoundToInt(starSpacing);
        for (int i = 0; i < spaces; i++) gap += " ";

        string starDisplay = "";
        for (int s = 0; s < 3; s++)
        {
            if (s < stars && isUnlocked)
            {
                starDisplay += $"<color=#{ColorUtility.ToHtmlStringRGB(starActiveColor)}>{starCharacter}</color>";
            }
            else
            {
                starDisplay += $"<color=#{ColorUtility.ToHtmlStringRGB(starInactiveColor)}>{starCharacter}</color>";
            }

            if (s < 2) starDisplay += gap;
        }

        starTexts[index].text = starDisplay;
    }

    private void CreateBackButton()
    {
        GameObject backObj = new GameObject("BackButton");
        backObj.transform.SetParent(mainCanvas.transform, false);

        Image backImage = backObj.AddComponent<Image>();
        if (backButtonSprite != null)
        {
            backImage.sprite = backButtonSprite;
            backImage.type = Image.Type.Simple;
        }
        backImage.color = backbuttonColor;

        Button backBtn = backObj.AddComponent<Button>();
        ColorBlock colors = backBtn.colors;
        colors.normalColor = backbuttonColor;
        colors.highlightedColor = backbuttonHoverColor;
        colors.pressedColor = new Color(0.7f, 0.15f, 0.1f, 1f);
        backBtn.colors = colors;

        RectTransform backRect = backObj.GetComponent<RectTransform>();
        backRect.anchorMin = new Vector2(0.5f, 0.5f);
        backRect.anchorMax = new Vector2(0.5f, 0.5f);
        backRect.sizeDelta = backButtonTextSize;
        backRect.anchoredPosition = backButtonTextPosition;

        Shadow backShadow = backObj.AddComponent<Shadow>();
        backShadow.effectColor = new Color(0, 0, 0, 0.3f);
        backShadow.effectDistance = new Vector2(3, -3);

        GameObject backTextObj = new GameObject("Text");
        backTextObj.transform.SetParent(backObj.transform, false);

        TextMeshProUGUI backTMP = backTextObj.AddComponent<TextMeshProUGUI>();
        backTMP.text = backButtonText;
        backTMP.fontSize = 32f;
        backTMP.color = Color.white;
        backTMP.alignment = TextAlignmentOptions.Center;
        backTMP.fontStyle = FontStyles.Bold;

        RectTransform backTextRect = backTextObj.GetComponent<RectTransform>();
        backTextRect.anchorMin = Vector2.zero;
        backTextRect.anchorMax = Vector2.one;
        backTextRect.sizeDelta = Vector2.zero;

        backBtn.onClick.AddListener(OnBackButtonClicked);
    }

    public void OnLevelButtonClicked(int level)
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.PlaySFX("ButtonClick");
        }

        StartCoroutine(LoadLevelWithDelay(level));
    }

    private void OnBackButtonClicked()
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.PlaySFX("ButtonClick");
        }

        SceneManager.LoadScene("StartScreen");
    }

    private IEnumerator LoadLevelWithDelay(int level)
    {
        yield return new WaitForSeconds(0.2f);

        string sceneName = $"Level{level}";

        // Create LevelTimer di scene baru
        LevelTimer.EnsureExists(level);

        // Create Minimap di scene baru
        Minimap.EnsureExists();

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator AnimateButtonsOnStart()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] != null)
            {
                RectTransform rect = levelButtons[i].GetComponent<RectTransform>();
                Vector3 originalScale = rect.localScale;
                rect.localScale = Vector3.zero;

                float elapsed = 0f;
                while (elapsed < animationDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / animationDuration;
                    float overshoot = 1.70158f;
                    t = t - 1f;
                    float time = t * t * ((overshoot + 1f) * t + overshoot) + 1f;
                    rect.localScale = Vector3.Lerp(Vector3.zero, originalScale, time);
                    yield return null;
                }

                rect.localScale = originalScale;
            }

            yield return new WaitForSeconds(buttonAnimationDelay);
        }
    }
}
