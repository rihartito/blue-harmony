using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Script untuk membuat InteractionHint text mengikuti posisi NPC di layar.
/// Dipakai oleh NPC.cs saat auto-create InteractionHint.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class NPCInteractionHintFollower : MonoBehaviour
{
    [Header("Follow Settings")]
    [Tooltip("Transform NPC yang akan diikuti")]
    public Transform npcTransform;

    [Tooltip("Offset posisi dari NPC (misal: di atas NPC)")]
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    [Tooltip("Kamera utama (auto-find jika kosong)")]
    public Camera mainCamera;

    private RectTransform rectTransform;
    private RectTransform canvasRect;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            canvasRect = canvas.rootCanvas.GetComponent<RectTransform>();
        }

        // Auto-find kamera utama jika belum di-assign
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                mainCamera = FindObjectOfType<Camera>();
            }
        }
    }

    private void LateUpdate()
    {
        // Auto-find kamera jika belum ditemukan
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                mainCamera = FindObjectOfType<Camera>();
            }
        }

        if (npcTransform == null || mainCamera == null || rectTransform == null || canvasRect == null)
            return;

        // Konversi posisi world NPC ke posisi screen
        Vector3 worldPosition = npcTransform.position + offset;
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);

        if (screenPosition.z > 0)
        {
            Camera uiCamera = canvasRect.GetComponent<Canvas>().renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : mainCamera;

            Vector2 localPosition;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenPosition, uiCamera, out localPosition))
            {
                rectTransform.anchoredPosition = localPosition;
            }
        }
    }
}