using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBar : MonoBehaviour
{
    [Header("Boss Health Reference")]
    [Tooltip("Drag object Boss di Hierarchy")]
    public Enemy_Health bossHealth;

    [Header("Encounter Settings")]
    [Tooltip("Jarak pemain dari boss saat health bar mulai ditampilkan")]
    public float showDistance = 15f;

    [Header("UI Settings")]
    public Vector2 bossBarPosition = new Vector2(0, -55);
    public Vector2 bossBarSize = new Vector2(250, 25);
    public Vector2 backgroundSize = new Vector2(0, 0);
    public Color bossBarBackground = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color bossBarFill = new Color(0.8f, 0.2f, 0.2f, 1f);
    public Color bossBarBorder = new Color(0.4f, 0.4f, 0.4f, 1f);
    public Color bossTextColor = Color.white;
    public float labelFontSize = 16f;
    public Vector2 labelPosition = new Vector2(0, 0);
    public Vector2 valueTextPosition = new Vector2(0, 0);

    private Slider healthSlider;
    private TMP_Text bossValueText;
    private GameObject bossBarObj;
    private Transform player;
    private bool bossEncountered;

    private static BossHealthBar instance;

    void Awake()
    {
        instance = this;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void HideBar()
    {
        if (instance != null && instance.bossBarObj != null)
        {
            instance.bossBarObj.SetActive(false);
        }
    }

    void Start()
    {
        // Prefer boss di object yang sama, lalu cari komponen yang ditandai sebagai boss.
        if (bossHealth == null)
        {
            bossHealth = GetComponent<Enemy_Health>();
            if (bossHealth == null)
            {
                Enemy_Health[] enemies = FindObjectsOfType<Enemy_Health>();
                foreach (Enemy_Health enemy in enemies)
                {
                    if (enemy.isBoss)
                    {
                        bossHealth = enemy;
                        break;
                    }
                }
            }
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        // Auto-create UI jika slider belum ada
        if (healthSlider == null)
        {
            CreateBossBar();
        }

        if (bossBarObj != null)
        {
            bossBarObj.SetActive(false);
        }
    }

    void LateUpdate()
    {
        if (bossHealth == null)
        {
            if (bossBarObj != null && bossBarObj.activeSelf)
            {
                bossBarObj.SetActive(false);
            }
            return;
        }

        if (healthSlider == null) return;

        float ratio = bossHealth.maxHealth > 0
            ? (float)bossHealth.currentHealth / bossHealth.maxHealth
            : 0f;
        healthSlider.value = ratio;

        if (bossValueText != null)
        {
            bossValueText.text = bossHealth.currentHealth + " / " + bossHealth.maxHealth;
        }

        if (!bossEncountered)
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                {
                    player = playerObject.transform;
                }
            }

            if (player != null &&
                Vector2.Distance(player.position, bossHealth.transform.position) <= showDistance)
            {
                bossEncountered = true;
                bossBarObj.SetActive(true);
            }
        }

        if (bossHealth.currentHealth <= 0)
        {
            bossBarObj.SetActive(false);
        }
    }

    private void CreateBossBar()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        // Container
        bossBarObj = new GameObject("BossHealthBar");
        bossBarObj.transform.SetParent(canvas.transform, false);

        RectTransform containerRect = bossBarObj.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.5f, 1f);
        containerRect.anchorMax = new Vector2(0.5f, 1f);
        containerRect.sizeDelta = bossBarSize + new Vector2(20, 30);
        containerRect.anchoredPosition = bossBarPosition;

        // Background bar
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(bossBarObj.transform, false);

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = bossBarBackground;

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0);
        bgRect.anchorMax = new Vector2(1, 0);
        bgRect.sizeDelta = backgroundSize;
        bgRect.anchoredPosition = Vector2.zero;

        // Border
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(bgObj.transform, false);

        Image borderImage = borderObj.AddComponent<Image>();
        borderImage.color = bossBarBorder;

        RectTransform borderRect = borderObj.GetComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(4, 4);

        // Fill bar
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(bgObj.transform, false);

        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.color = bossBarFill;

        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        // Slider di Background
        healthSlider = bgObj.AddComponent<Slider>();
        healthSlider.targetGraphic = fillImage;
        healthSlider.fillRect = fillRect;
        healthSlider.minValue = 0;
        healthSlider.maxValue = 1;
        healthSlider.value = 1;

        // Boss text (angka HP di tengah bar)
        GameObject textObj = new GameObject("ValueText");
        textObj.transform.SetParent(bossBarObj.transform, false);

        bossValueText = textObj.AddComponent<TextMeshProUGUI>();
        bossValueText.fontSize = labelFontSize;
        bossValueText.color = bossTextColor;
        bossValueText.alignment = TextAlignmentOptions.Center;
        bossValueText.fontStyle = FontStyles.Bold;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 0);
        textRect.sizeDelta = new Vector2(0, bossBarSize.y);
        textRect.anchoredPosition = valueTextPosition;

        // Label "BOSS" (di atas bar)
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(bossBarObj.transform, false);

        TMP_Text labelTMP = labelObj.AddComponent<TextMeshProUGUI>();
        labelTMP.text = "BOSS";
        labelTMP.fontSize = labelFontSize;
        labelTMP.color = bossTextColor;
        labelTMP.alignment = TextAlignmentOptions.Left;
        labelTMP.fontStyle = FontStyles.Bold;

        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 1);
        labelRect.anchorMax = new Vector2(1, 1);
        labelRect.sizeDelta = new Vector2(0, 20);
        labelRect.anchoredPosition = labelPosition;

        // Shadow
        Shadow shadow = bossBarObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(2, -2);

    }
}
