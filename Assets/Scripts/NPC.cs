using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NPC : MonoBehaviour
{
    [Header("NPC Settings")]
    public string npcName = "NPC";

    [TextArea(3, 10)]
    public string npcMessage = "Halo! Selamat datang!";

    [Header("Victory Settings")]
    public bool isFirstNPC = false;
    public bool isSecondNPC = false;

    [TextArea(3, 10)]
    public string bossDefeatedMessage = "Boss sudah kalah! Bicaralah dengan NPC kedua!";

    [TextArea(3, 10)]
    public string bossAliveMessage = "Kalahkan boss terlebih dahulu!";

    [TextArea(3, 10)]
    public string victoryMessage = "Kamu sudah menyelesaikan misi!";

    [Header("Victory Delay")]
    public float victoryDelay = 1f;

    [Header("Interaction Settings")]
    public float interactionRange = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI References (Drag dari Editor)")]
    [Tooltip("Drag InfoPanel dari Player UI")]
    public GameObject infoPanel;
    [Tooltip("Drag InfoText dari InfoPanel")]
    public TMP_Text infoText;

    [Header("Auto Hint Settings")]
    public string hintMessage = "Tekan E untuk bicara";
    public float hintFontSize = 20f;
    public Color hintColor = Color.white;

    private GameObject player;
    private bool isPlayerInRange = false;
    private bool isDialogOpen = false;
    private GameObject interactionHintCanvas;
    private GameObject interactionHint;
    private TMP_Text interactionHintText;

    private static NPC currentNPCShowingDialog = null;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning($"NPC '{npcName}': Player tidak ditemukan!");
        }

        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }

        CreateInteractionHint();
    }

    private void OnDestroy()
    {
        if (interactionHintCanvas != null)
        {
            Destroy(interactionHintCanvas);
        }
    }

    private void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
        }

        float distance = Vector2.Distance(transform.position, player.transform.position);
        isPlayerInRange = distance <= interactionRange;

        if (isDialogOpen)
        {
            if (Input.GetKeyDown(interactKey))
            {
                isDialogOpen = false;
                currentNPCShowingDialog = null;
                HideInfo();
                HideInteractionHint();
            }
            else if (!isPlayerInRange)
            {
                isDialogOpen = false;
                currentNPCShowingDialog = null;
                HideInfo();
                HideInteractionHint();
            }
            return;
        }

        if (isPlayerInRange)
        {
            if (isSecondNPC)
            {
                int remainingTrash = FindObjectsOfType<TrashCollectible>().Length;
                if (remainingTrash > 0)
                {
                    ShowInteractionHint("Kumpulkan " + remainingTrash + " sampah lagi.");
                    return;
                }
            }

            ShowInteractionHint(hintMessage);

            if (Input.GetKeyDown(interactKey))
            {
                isDialogOpen = true;
                currentNPCShowingDialog = this;
                HideInteractionHint();
                string message = GetCurrentMessage();
                ShowHint(npcName + ": " + message);
            }
        }
        else
        {
            HideInteractionHint();
            if (currentNPCShowingDialog == null)
            {
                HideInfo();
            }
        }
    }

    private void CreateInteractionHint()
    {
        interactionHintCanvas = new GameObject("NPCInteractionHintCanvas");
        Canvas canvas = interactionHintCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = interactionHintCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        interactionHint = new GameObject("InteractionHint", typeof(RectTransform), typeof(Image));
        interactionHint.transform.SetParent(interactionHintCanvas.transform, false);

        RectTransform hintRect = interactionHint.GetComponent<RectTransform>();
        hintRect.sizeDelta = new Vector2(420, 64);

        Image background = interactionHint.GetComponent<Image>();
        background.color = new Color(0.04f, 0.07f, 0.1f, 0.85f);
        background.raycastTarget = false;

        NPCInteractionHintFollower follower = interactionHint.AddComponent<NPCInteractionHintFollower>();
        follower.npcTransform = transform;
        follower.offset = new Vector3(0, 1.5f, 0);

        GameObject textObject = new GameObject("Text", typeof(RectTransform));
        textObject.transform.SetParent(interactionHint.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12, 4);
        textRect.offsetMax = new Vector2(-12, -4);

        interactionHintText = textObject.AddComponent<TextMeshProUGUI>();
        if (infoText != null)
        {
            interactionHintText.font = infoText.font;
        }
        interactionHintText.fontSize = hintFontSize;
        interactionHintText.fontStyle = FontStyles.Bold;
        interactionHintText.alignment = TextAlignmentOptions.Center;
        interactionHintText.enableWordWrapping = true;
        interactionHintText.color = hintColor;

        interactionHint.SetActive(false);
    }

    private void ShowInteractionHint(string message)
    {
        if (interactionHint == null || interactionHintText == null) return;

        interactionHintText.text = message;
        interactionHintText.color = hintColor;
        interactionHint.SetActive(true);
    }

    private void HideInteractionHint()
    {
        if (interactionHint != null)
        {
            interactionHint.SetActive(false);
        }
    }

    private string GetCurrentMessage()
    {
        if (isFirstNPC)
        {
            if (LevelState.bossDefeated)
            {
                LevelState.talkedToNPC1 = true;
                return bossDefeatedMessage;
            }
        }

        if (isSecondNPC)
        {
            if (LevelState.bossDefeated)
            {
                int remainingTrash = FindObjectsOfType<TrashCollectible>().Length;
                if (remainingTrash > 0)
                {
                    return "Boss sudah kalah! Kumpulkan " + remainingTrash + " sampah lagi untuk menyelesaikan misi.";
                }

                StartCoroutine(TriggerVictory());
                return victoryMessage;
            }

            if (!LevelState.bossDefeated)
            {
                return bossAliveMessage;
            }
        }

        return npcMessage;
    }

    private IEnumerator TriggerVictory()
    {
        yield return new WaitForSeconds(victoryDelay);

        if (VictoryManager.Instance != null)
        {
            VictoryManager.Instance.ShowVictory();
        }
    }

    private void ShowHint(string message)
    {
        if (infoPanel != null && infoText != null)
        {
            message = message != null ? message.Trim() : "";
            infoText.text = message;
            infoText.color = isDialogOpen ? Color.yellow : hintColor;
            LayoutInfoBox(message);
            infoPanel.SetActive(true);
        }
    }

    // Kotak info menyesuaikan panjang teks: huruf lebih besar, teks dibungkus,
    // dan ukuran kotak dihitung dari teksnya supaya tidak pernah meluber.
    private void LayoutInfoBox(string message)
    {
        RectTransform panelRect = infoPanel.GetComponent<RectTransform>();
        Canvas canvas = infoPanel.GetComponentInParent<Canvas>(true);
        if (panelRect == null || canvas == null)
        {
            infoText.fontSize = isDialogOpen ? hintFontSize : hintFontSize - 2;
            return;
        }

        RectTransform canvasRect = canvas.rootCanvas.GetComponent<RectTransform>();
        float canvasWidth = canvasRect.rect.width;
        float canvasHeight = canvasRect.rect.height;

        float size = Mathf.Max(hintFontSize, canvasHeight * (isDialogOpen ? 0.036f : 0.032f));
        infoText.enableAutoSizing = false;
        infoText.fontSize = size;
        infoText.enableWordWrapping = true;
        infoText.overflowMode = TextOverflowModes.Overflow;
        infoText.alignment = TextAlignmentOptions.Center;

        float padX = size * 1.1f;
        float padY = size * 0.6f;
        float maxWidth = canvasWidth * (isDialogOpen ? 0.64f : 0.4f);
        if (isDialogOpen && Minimap.Instance != null)
        {
            float minimapLeft = canvasWidth * 0.5f
                + Minimap.Instance.minimapPosition.x
                - (Minimap.Instance.minimapSize.x + 16f) * 0.5f;
            float availableWidth = (minimapLeft - canvasWidth * 0.5f - size) * 2f;
            if (availableWidth > 0f)
            {
                maxWidth = Mathf.Min(maxWidth, availableWidth);
            }
        }

        Vector2 preferred = infoText.GetPreferredValues(message, maxWidth - padX * 2f, 0f);
        float width = Mathf.Min(maxWidth, preferred.x + padX * 2f);
        float height = preferred.y + padY * 2f;

        RectTransform textRect = infoText.rectTransform;
        // Tepi atas kotak dipertahankan, jadi kotak tumbuh ke bawah dan tidak menutupi timer
        float topEdge = panelRect.anchoredPosition.y + panelRect.rect.height * (1f - panelRect.pivot.y);
        panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        Vector2 anchored = panelRect.anchoredPosition;
        anchored.y = topEdge - height * (1f - panelRect.pivot.y);
        panelRect.anchoredPosition = anchored;
        if (textRect == panelRect) return;

        if (textRect.IsChildOf(panelRect))
        {
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(padX, padY);
            textRect.offsetMax = new Vector2(-padX, -padY);
        }
        else
        {
            textRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - padX * 2f);
            textRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height - padY * 2f);
        }

        // Latar kotak dibuat persegi polos. Gambar sapuan kuas sebelumnya punya tepi
        // tak beraturan sehingga teks tampak keluar dari kotak.
        Image background = infoPanel.GetComponent<Image>();
        if (background == null) background = infoPanel.GetComponentInChildren<Image>(true);
        if (background != null)
        {
            background.sprite = null;
            background.type = Image.Type.Simple;
            background.color = new Color(0.04f, 0.07f, 0.1f, 0.9f);
        }
    }

    private void HideInfo()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
