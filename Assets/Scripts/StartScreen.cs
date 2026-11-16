using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class StartScreen : MonoBehaviour
{
    [Header("Background")]
    [Tooltip("Gambar background (kosongkan untuk warna solid)")]
    public Sprite backgroundSprite;

    [Tooltip("Warna background jika tidak ada sprite")]
    public Color backgroundColor = new Color(0.15f, 0.25f, 0.15f, 1f);

    [Header("Title Settings")]
    public string gameTitle = "PEJUANG LINGKUNGAN";
    [Tooltip("Font Title (kosongkan untuk font default TMP)")]
    public TMP_FontAsset titleFont;
    public float titleFontSize = 72f;
    public Color titleColor = new Color(1f, 0.85f, 0f, 1f);
    public Vector2 titlePosition = new Vector2(0, 200);
    public bool titleAutoSizing = false;

    [Header("Subtitle Settings")]
    public string gameSubtitle = "Kumpulkan Sampah, Selamatkan Bumi!";
    [Tooltip("Font Subtitle (kosongkan untuk font default TMP)")]
    public TMP_FontAsset subtitleFont;
    public float subtitleFontSize = 28f;
    public Color subtitleColor = new Color(0.9f, 0.9f, 0.85f, 1f);
    public Vector2 subtitlePosition = new Vector2(0, 120);
    public bool subtitleAutoSizing = false;

    [Header("Mulai Button")]
    public string mulaiText = "MULAI BERMAIN";
    [Tooltip("Sprite tombol Mulai (kosongkan untuk warna solid)")]
    public Sprite mulaiButtonSprite;
    public Color mulaiButtonColor = new Color(0.2f, 0.6f, 0.25f, 1f);
    public float mulaiButtonWidth = 320f;
    public float mulaiButtonHeight = 70f;
    public Vector2 mulaiButtonPosition = new Vector2(0, -20);

    [Header("Exit Button")]
    public string exitText = "KELUAR";
    [Tooltip("Sprite tombol Exit (kosongkan untuk warna solid)")]
    public Sprite exitButtonSprite;
    public Color exitButtonColor = new Color(0.7f, 0.2f, 0.2f, 1f);
    public float exitButtonWidth = 250f;
    public float exitButtonHeight = 60f;
    public Vector2 exitButtonPosition = new Vector2(0, -120);

    [Header("Button Text")]
    [Tooltip("Font teks tombol, Mulai & Exit (kosongkan untuk font default TMP)")]
    public TMP_FontAsset buttonFont;
    public float buttonTextSizeMultiplier = 0.4f;
    public Color buttonTextColor = Color.white;
    public bool buttonFontBold = true;

    [Header("Panel Settings")]
    public bool showPanel = true;
    public Color panelColor = new Color(0, 0, 0, 0.3f);
    public Vector2 panelSize = new Vector2(700, 450);

    [Header("Animation")]
    public bool enableFadeIn = true;
    public float fadeInDuration = 0.5f;

    private Canvas mainCanvas;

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
            AttachButtonListeners();
        }
        else
        {
            CreateUI();
        }

        if (enableFadeIn) StartCoroutine(FadeIn());
    }

    private void AttachButtonListeners()
    {
        if (mainCanvas == null) return;

        Button mulaiBtn = mainCanvas.transform.Find("MulaiButton")?.GetComponent<Button>();
        if (mulaiBtn != null)
        {
            mulaiBtn.onClick.RemoveAllListeners();
            mulaiBtn.onClick.AddListener(OnMulaiClicked);
        }

        Button exitBtn = mainCanvas.transform.Find("ExitButton")?.GetComponent<Button>();
        if (exitBtn != null)
        {
            exitBtn.onClick.RemoveAllListeners();
            exitBtn.onClick.AddListener(OnExitClicked);
        }
    }

    [ContextMenu("Create UI")]
    public void CreateUI()
    {
        if (transform.childCount > 0) return;

        // Canvas
        GameObject canvasObj = new GameObject("StartCanvas");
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

        // Background
        CreateBackground(canvasObj.transform);

        // Panel
        if (showPanel) CreatePanel(canvasObj.transform);

        // Title
        CreateText(canvasObj.transform, gameTitle, titleFont, titleFontSize, titleColor, titlePosition, "Title", FontStyles.Bold, titleAutoSizing);

        // Subtitle
        CreateText(canvasObj.transform, gameSubtitle, subtitleFont, subtitleFontSize, subtitleColor, subtitlePosition, "Subtitle", FontStyles.Normal, subtitleAutoSizing);

        // Buttons
        CreateButton(canvasObj.transform, mulaiText, mulaiButtonSprite, mulaiButtonColor, mulaiButtonPosition, mulaiButtonWidth, mulaiButtonHeight, OnMulaiClicked, "MulaiButton");
        CreateButton(canvasObj.transform, exitText, exitButtonSprite, exitButtonColor, exitButtonPosition, exitButtonWidth, exitButtonHeight, OnExitClicked, "ExitButton");
    }

    private void CreateBackground(Transform parent)
    {
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(parent, false);

        Image bgImage = bgObj.AddComponent<Image>();

        if (backgroundSprite != null)
        {
            bgImage.sprite = backgroundSprite;
            bgImage.type = Image.Type.Simple;
            bgImage.preserveAspect = false;
        }
        else
        {
            bgImage.color = backgroundColor;
        }

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
    }

    private void CreatePanel(Transform parent)
    {
        GameObject panelObj = new GameObject("Panel");
        panelObj.transform.SetParent(parent, false);

        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = panelColor;

        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = panelSize;

        Shadow shadow = panelObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(8, -8);
    }

    private void CreateText(Transform parent, string text, TMP_FontAsset font, float fontSize, Color color, Vector2 position, string name, FontStyles style, bool autoSizing)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = style;
        tmp.enableAutoSizing = autoSizing;

        if (autoSizing)
        {
            tmp.fontSizeMin = fontSize * 0.5f;
            tmp.fontSizeMax = fontSize;
        }

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = new Vector2(800, 100);
        textRect.anchoredPosition = position;

        Shadow shadow = textObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(3, -3);
    }

    private Color TintColor(Color c, float multiplier)
    {
        return new Color(
            Mathf.Min(c.r * multiplier, 1f),
            Mathf.Min(c.g * multiplier, 1f),
            Mathf.Min(c.b * multiplier, 1f),
            c.a);
    }

    private void CreateButton(Transform parent, string text, Sprite sprite, Color color, Vector2 position, float width, float height, UnityEngine.Events.UnityAction onClick, string name)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        Color baseColor = color;
        if (sprite != null)
        {
            buttonImage.sprite = sprite;
            buttonImage.type = Image.Type.Simple;
            buttonImage.preserveAspect = false;
            baseColor = Color.white;
        }
        buttonImage.color = baseColor;

        Button button = buttonObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = baseColor;
        colors.highlightedColor = TintColor(baseColor, 1.2f);
        colors.pressedColor = TintColor(baseColor, 0.8f);
        button.colors = colors;
        button.onClick.AddListener(onClick);

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(width, height);
        buttonRect.anchoredPosition = position;

        Shadow shadow = buttonObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.4f);
        shadow.effectDistance = new Vector2(4, -4);

        // Teks
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);

        TextMeshProUGUI textTMP = textObj.AddComponent<TextMeshProUGUI>();
        if (buttonFont != null) textTMP.font = buttonFont;
        textTMP.text = text;
        textTMP.fontSize = height * buttonTextSizeMultiplier;
        textTMP.color = buttonTextColor;
        textTMP.alignment = TextAlignmentOptions.Center;
        textTMP.fontStyle = buttonFontBold ? FontStyles.Bold : FontStyles.Normal;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Shadow textShadow = textObj.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0, 0, 0, 0.5f);
        textShadow.effectDistance = new Vector2(2, -2);
    }

    private void OnMulaiClicked()
    {
        StartCoroutine(LoadSceneWithDelay("InfoScreen"));
    }

    private void OnExitClicked()
    {
        PlayClickSound();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void PlayClickSound()
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.PlaySFX("ButtonClick");
        }
    }

    private IEnumerator LoadSceneWithDelay(string sceneName)
    {
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeIn()
    {
        if (mainCanvas == null) yield break;
        Image bg = mainCanvas.transform.Find("Background")?.GetComponent<Image>();
        if (bg != null)
        {
            Color c = bg.color;
            c.a = 0;
            bg.color = c;

            float elapsed = 0f;
            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                c.a = Mathf.Lerp(0, 1, elapsed / fadeInDuration);
                bg.color = c;
                yield return null;
            }
        }
    }
}
