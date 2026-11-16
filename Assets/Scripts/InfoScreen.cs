using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class InfoScreenItem
{
    public string itemName;
    [TextArea] public string description;
    public Color color = Color.white;
}

public class InfoScreen : MonoBehaviour
{
    [Header("Background Settings")]
    public Color backgroundColorTop = new Color(0.95f, 0.93f, 0.88f, 1f);

    [Header("Title Settings")]
    public string titleText = "PANDUAN GAME";
    public float titleFontSize = 64f;
    public Color titleColor = new Color(0.15f, 0.15f, 0.2f, 1f);
    public Color titleShadowColor = new Color(1f, 0.85f, 0f, 0.8f);
    public Vector2 titlePosition = new Vector2(0, 400);

    [Header("Subtitle Settings")]
    public string subtitleText = "Pelajari elemen-elemen dalam game";
    public float subtitleFontSize = 32f;
    public Color subtitleColor = new Color(0.4f, 0.4f, 0.45f, 1f);
    public Vector2 subtitlePosition = new Vector2(0, 330);

    [Header("Info Panel Settings")]
    public Vector2 infoPanelPosition = new Vector2(0, -20);
    public Vector2 infoPanelSize = new Vector2(1400, 520);
    public Color infoPanelColor = new Color(1f, 1f, 1f, 0.6f);

    [Header("Info Items")]
    public List<InfoScreenItem> infoItems = new List<InfoScreenItem>
    {
        new InfoScreenItem { itemName = "SAMPAH", description = "Kumpulkan sampah untuk mendapat poin.", color = new Color(0.3f, 0.7f, 0.3f, 1f) },
        new InfoScreenItem { itemName = "PLAYER", description = "Karakter yang kamu kendalikan.", color = new Color(0.2f, 0.6f, 1f, 1f) },
        new InfoScreenItem { itemName = "NPC", description = "Berinteraksi untuk dapat informasi.", color = new Color(1f, 0.85f, 0f, 1f) },
        new InfoScreenItem { itemName = "BOSS", description = "Musuh utama yang harus dikalahkan.", color = new Color(0.8f, 0.2f, 0.2f, 1f) },
        new InfoScreenItem { itemName = "MUSUH", description = "Hindari atau kalahkan musuh.", color = new Color(0.6f, 0.2f, 0.6f, 1f) },
        new InfoScreenItem { itemName = "TELEPORT", description = "Ambil semua sampah untuk unlock.", color = new Color(0.2f, 0.8f, 0.8f, 1f) },
        new InfoScreenItem { itemName = "HEALTH POWERUP", description = "Tambah darah saat terkumpul.", color = new Color(0.2f, 0.8f, 0.2f, 1f) },
        new InfoScreenItem { itemName = "ATTACK POWERUP", description = "Tambah daya serang.", color = new Color(1f, 0.3f, 0.1f, 1f) }
    };

    [Header("Grid Layout Settings")]
    public int gridColumns = 2;
    public float gridSpacingX = 30f;
    public float gridSpacingY = 15f;
    public Vector2 gridCellSize = new Vector2(670, 100);

    [Header("Item Layout Settings")]
    public float itemIconSize = 50f;
    public float itemSpacing = 15f;
    public Vector2 itemPadding = new Vector2(15, 10);

    [Header("Text Settings")]
    public float nameFontSize = 22f;
    public float descFontSize = 16f;
    public Color descTextColor = new Color(0.3f, 0.3f, 0.35f, 1f);

    [Header("Button Settings")]
    public string continueText = "LANJUTKAN";
    public Color continueButtonColor = new Color(0.25f, 0.65f, 0.3f, 1f);
    public Color continueButtonHoverColor = new Color(0.35f, 0.75f, 0.4f, 1f);
    public Vector2 continueButtonPosition = new Vector2(-160, -290);

    public string backText = "KEMBALI";
    public Color backButtonColor = new Color(0.85f, 0.25f, 0.2f, 1f);
    public Color backButtonHoverColor = new Color(0.95f, 0.35f, 0.3f, 1f);
    public Vector2 backButtonPosition = new Vector2(160, -290);

    [Header("Page Content")]
    public bool showControlsGuide;
    public string backSceneName = "StartScreen";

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
            if (mainCanvas != null)
            {
                mainCanvas.transform.localScale = Vector3.one;
            }
            AttachButtonListeners();
        }
        else
        {
            CreateUI();
        }

        if (!showControlsGuide)
        {
            EnsureControlGuideButton();
        }

        StartCoroutine(AnimateInfoPanel());

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBackgroundMusic();
        }
    }

    private void AttachButtonListeners()
    {
        Button continueBtn = mainCanvas.transform.Find("ContinueButton")?.GetComponent<Button>();
        if (continueBtn != null)
        {
            continueBtn.onClick.RemoveAllListeners();
            continueBtn.onClick.AddListener(OnContinueClicked);
        }

        Button backBtn = mainCanvas.transform.Find("BackButton")?.GetComponent<Button>();
        if (backBtn != null)
        {
            backBtn.onClick.RemoveAllListeners();
            backBtn.onClick.AddListener(OnBackClicked);
        }

        if (!showControlsGuide)
        {
            Button controlGuideBtn = mainCanvas.transform.Find("ControlGuideButton")?.GetComponent<Button>();
            if (controlGuideBtn == null)
            {
                foreach (Button candidate in mainCanvas.GetComponentsInChildren<Button>(true))
                {
                    TextMeshProUGUI candidateLabel = candidate.GetComponentInChildren<TextMeshProUGUI>();
                    if (candidateLabel != null && candidateLabel.text.ToUpper().Contains("KONTROL"))
                    {
                        controlGuideBtn = candidate;
                        break;
                    }
                }
            }
            if (controlGuideBtn != null)
            {
                controlGuideBtn.name = "ControlGuideButton";
                controlGuideBtn.onClick.RemoveAllListeners();
                controlGuideBtn.onClick.AddListener(OnControlGuideClicked);
            }
        }
    }

    public void CreateUI()
    {
        if (transform.childCount > 0)
        {
            return;
        }

        GameObject canvasObj = new GameObject("InfoCanvas");
        canvasObj.transform.SetParent(transform, false);
        mainCanvas = canvasObj.AddComponent<Canvas>();
        mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        mainCanvas.sortingOrder = 100;
        canvasObj.transform.localScale = Vector3.one;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        CreateBackground();
        CreateTitle();
        CreateSubtitle();
        CreateInfoPanel();
        CreateContinueButton();
        CreateBackButton();

        if (!showControlsGuide)
        {
            EnsureControlGuideButton();
        }
    }

    private void CreateBackground()
    {
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(mainCanvas.transform, false);

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = backgroundColorTop;

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
    }

    private void CreateTitle()
    {
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(mainCanvas.transform, false);

        TextMeshProUGUI titleTMP = titleObj.AddComponent<TextMeshProUGUI>();
        titleTMP.text = titleText;
        titleTMP.fontSize = titleFontSize;
        titleTMP.color = titleColor;
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.fontStyle = FontStyles.Bold;

        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.sizeDelta = new Vector2(800, 100);
        titleRect.anchoredPosition = titlePosition;

        Shadow shadow = titleObj.AddComponent<Shadow>();
        shadow.effectColor = titleShadowColor;
        shadow.effectDistance = new Vector2(2, -2);

        Outline outline = titleObj.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 0.85f, 0f, 0.3f);
        outline.effectDistance = new Vector2(1, -1);
    }

    private void CreateSubtitle()
    {
        GameObject subtitleObj = new GameObject("Subtitle");
        subtitleObj.transform.SetParent(mainCanvas.transform, false);

        TextMeshProUGUI subtitleTMP = subtitleObj.AddComponent<TextMeshProUGUI>();
        subtitleTMP.text = subtitleText;
        subtitleTMP.fontSize = subtitleFontSize;
        subtitleTMP.color = subtitleColor;
        subtitleTMP.alignment = TextAlignmentOptions.Center;

        RectTransform subtitleRect = subtitleObj.GetComponent<RectTransform>();
        subtitleRect.anchorMin = new Vector2(0.5f, 0.5f);
        subtitleRect.anchorMax = new Vector2(0.5f, 0.5f);
        subtitleRect.sizeDelta = new Vector2(1200, 50);
        subtitleRect.anchoredPosition = subtitlePosition;
    }

    private void CreateInfoPanel()
    {
        GameObject panelObj = new GameObject("InfoPanel");
        panelObj.transform.SetParent(mainCanvas.transform, false);

        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = infoPanelColor;

        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = infoPanelSize;
        panelRect.anchoredPosition = infoPanelPosition;

        Shadow panelShadow = panelObj.AddComponent<Shadow>();
        panelShadow.effectColor = new Color(0, 0, 0, 0.2f);
        panelShadow.effectDistance = new Vector2(5, -5);

        GridLayoutGroup grid = panelObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = gridCellSize;
        grid.spacing = new Vector2(gridSpacingX, gridSpacingY);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Mathf.Max(1, gridColumns);
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.padding = new RectOffset(20, 20, 20, 20);

        CreateInfoItems(panelObj.transform);
    }

    private void CreateInfoItems(Transform parent)
    {
        if (showControlsGuide)
        {
            string[] names = new string[] { "W A S D", "SPACE", "E", "ESC" };
            string[] descs = new string[]
            {
                "Bergerak ke atas, kiri, bawah, dan kanan.",
                "Menyerang musuh.",
                "Berbicara atau berinteraksi dengan NPC saat berada dekat.",
                "Pause atau lanjutkan permainan."
            };
            Color[] colors = new Color[]
            {
                new Color(0.2f, 0.6f, 1f, 1f),
                new Color(0.8f, 0.2f, 0.2f, 1f),
                new Color(1f, 0.75f, 0f, 1f),
                new Color(0.35f, 0.35f, 0.45f, 1f)
            };

            for (int i = 0; i < names.Length; i++)
            {
                CreateSingleInfoItem(parent, names[i], descs[i], colors[i]);
            }
        }
        else
        {
            foreach (InfoScreenItem item in infoItems)
            {
                if (item != null)
                {
                    CreateSingleInfoItem(parent, item.itemName, item.description, item.color);
                }
            }
        }
    }

    private void CreateSingleInfoItem(Transform parent, string name, string desc, Color color)
    {
        GameObject itemObj = new GameObject($"Info_{name}");
        itemObj.transform.SetParent(parent, false);

        RectTransform itemRect = itemObj.AddComponent<RectTransform>();
        HorizontalLayoutGroup hlg = itemObj.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = itemSpacing;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.padding = new RectOffset(
            (int)itemPadding.x, (int)itemPadding.x,
            (int)itemPadding.y, (int)itemPadding.y
        );
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        ContentSizeFitter csf = itemObj.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        LayoutElement itemLE = itemObj.AddComponent<LayoutElement>();
        itemLE.preferredWidth = gridCellSize.x;
        itemLE.preferredHeight = gridCellSize.y;

        CreateIcon(itemObj.transform, color);
        CreateTextContainer(itemObj.transform, name, desc, color);
    }

    private void CreateIcon(Transform parent, Color color)
    {
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(parent, false);

        Image iconImage = iconObj.AddComponent<Image>();
        iconImage.color = color;

        LayoutElement iconLE = iconObj.AddComponent<LayoutElement>();
        iconLE.preferredWidth = itemIconSize;
        iconLE.preferredHeight = itemIconSize;
        iconLE.minWidth = itemIconSize;
        iconLE.minHeight = itemIconSize;
    }

    private void CreateTextContainer(Transform parent, string name, string desc, Color color)
    {
        GameObject textContainer = new GameObject("TextContainer");
        textContainer.transform.SetParent(parent, false);

        RectTransform tcRect = textContainer.AddComponent<RectTransform>();
        VerticalLayoutGroup vlg = textContainer.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 5;
        vlg.childAlignment = TextAnchor.MiddleLeft;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(0, 0, 5, 5);

        LayoutElement tcLE = textContainer.AddComponent<LayoutElement>();
        tcLE.flexibleWidth = 1;

        CreateNameText(textContainer.transform, name, color);
        CreateDescText(textContainer.transform, desc);
    }

    private void CreateNameText(Transform parent, string name, Color color)
    {
        GameObject nameObj = new GameObject("Name");
        nameObj.transform.SetParent(parent, false);

        TextMeshProUGUI nameTMP = nameObj.AddComponent<TextMeshProUGUI>();
        nameTMP.text = name;
        nameTMP.fontSize = nameFontSize;
        nameTMP.color = color;
        nameTMP.alignment = TextAlignmentOptions.Left;
        nameTMP.fontStyle = FontStyles.Bold;
        nameTMP.enableWordWrapping = false;

        LayoutElement nameLE = nameObj.AddComponent<LayoutElement>();
        nameLE.flexibleWidth = 1;
        nameLE.preferredHeight = 30;
    }

    private void CreateDescText(Transform parent, string desc)
    {
        GameObject descObj = new GameObject("Desc");
        descObj.transform.SetParent(parent, false);

        TextMeshProUGUI descTMP = descObj.AddComponent<TextMeshProUGUI>();
        descTMP.text = desc;
        descTMP.fontSize = descFontSize;
        descTMP.color = descTextColor;
        descTMP.alignment = TextAlignmentOptions.Left;
        descTMP.enableWordWrapping = true;
        descTMP.overflowMode = TextOverflowModes.Ellipsis;

        LayoutElement descLE = descObj.AddComponent<LayoutElement>();
        descLE.flexibleWidth = 1;
        descLE.flexibleHeight = 1;
    }

    private void CreateContinueButton()
    {
        CreateButton(continueText, continueButtonColor, continueButtonHoverColor, continueButtonPosition, OnContinueClicked, "ContinueButton");
    }

    private void CreateBackButton()
    {
        CreateButton(backText, backButtonColor, backButtonHoverColor, backButtonPosition, OnBackClicked, "BackButton");
    }

    private void EnsureControlGuideButton()
    {
        if (mainCanvas == null)
        {
            return;
        }

        Button existing = mainCanvas.transform.Find("ControlGuideButton")?.GetComponent<Button>();
        if (existing == null)
        {
            foreach (Button candidate in mainCanvas.GetComponentsInChildren<Button>(true))
            {
                TextMeshProUGUI candidateLabel = candidate.GetComponentInChildren<TextMeshProUGUI>();
                if (candidateLabel != null && candidateLabel.text.ToUpper().Contains("KONTROL"))
                {
                    existing = candidate;
                    break;
                }
            }
        }

        if (existing != null)
        {
            existing.name = "ControlGuideButton";
            return;
        }

        CreateButton(
            "PANDUAN KONTROL",
            new Color(0.2f, 0.45f, 0.75f, 1f),
            new Color(0.3f, 0.55f, 0.85f, 1f),
            new Vector2(-350, -300),
            OnControlGuideClicked,
            "ControlGuideButton"
        );

        TextMeshProUGUI label = mainCanvas.transform
            .Find("ControlGuideButton/Text")
            ?.GetComponent<TextMeshProUGUI>();
        if (label != null) label.fontSize = 20f;
    }

    // private void ArrangeInfoScreenButtons()
    // {
    //     RectTransform continueRect = mainCanvas.transform.Find("ContinueButton")?.GetComponent<RectTransform>();
    //     RectTransform backRect = mainCanvas.transform.Find("BackButton")?.GetComponent<RectTransform>();
    //     RectTransform guideRect = mainCanvas.transform.Find("ControlGuideButton")?.GetComponent<RectTransform>();

    //     if (continueRect != null) continueRect.anchoredPosition = new Vector2(0, -300);
    //     if (backRect != null) backRect.anchoredPosition = new Vector2(350, -300);
    //     if (guideRect != null) guideRect.anchoredPosition = new Vector2(-350, -300);
    // }

    private void CreateButton(string text, Color color, Color hoverColor, Vector2 position, UnityEngine.Events.UnityAction onClick, string name)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(mainCanvas.transform, false);

        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = color;

        Button button = buttonObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = hoverColor;
        colors.pressedColor = color * 0.8f;
        button.colors = colors;
        button.onClick.AddListener(onClick);

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(260, 65);
        buttonRect.anchoredPosition = position;

        Shadow buttonShadow = buttonObj.AddComponent<Shadow>();
        buttonShadow.effectColor = new Color(0, 0, 0, 0.3f);
        buttonShadow.effectDistance = new Vector2(3, -3);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);

        TextMeshProUGUI textTMP = textObj.AddComponent<TextMeshProUGUI>();
        textTMP.text = text;
        textTMP.fontSize = 28f;
        textTMP.color = Color.white;
        textTMP.alignment = TextAlignmentOptions.Center;
        textTMP.fontStyle = FontStyles.Bold;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
    }

    private void OnContinueClicked()
    {
        PlayClickSound();
        StartCoroutine(LoadSceneWithDelay("LevelSelectScreen"));
    }

    private void OnBackClicked()
    {
        PlayClickSound();
        SceneManager.LoadScene(backSceneName);
    }

    private void OnControlGuideClicked()
    {
        PlayClickSound();
        StartCoroutine(LoadSceneWithDelay("ControlGuideScreen"));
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
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator AnimateInfoPanel()
    {
        yield return null;

        Transform panelTransform = transform.Find("InfoCanvas/InfoPanel");
        if (panelTransform == null)
        {
            Canvas canvas = GetComponentInChildren<Canvas>();
            if (canvas != null)
            {
                panelTransform = canvas.transform.Find("InfoPanel");
            }
        }

        RectTransform panel = panelTransform?.GetComponent<RectTransform>();
        if (panel != null)
        {
            Vector3 originalScale = panel.localScale;
            panel.localScale = Vector3.zero;

            float elapsed = 0f;
            float duration = 0.5f;
            float overshoot = 1.70158f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = t - 1f;
                float time = t * t * ((overshoot + 1f) * t + overshoot) + 1f;
                panel.localScale = Vector3.Lerp(Vector3.zero, originalScale, time);
                yield return null;
            }

            panel.localScale = originalScale;
        }
    }
}
