using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;

    [Header("Health Bar References (Drag dari Editor)")]
    public Slider healthSlider;
    public TMP_Text healthValueText;

    [Header("Trash Points References (Drag dari Editor)")]
    public bool showTrashPoints = true;
    public Slider trashSlider;
    public TMP_Text trashValueText;
    public int maxTrashPoints = 100;

    [Header("Death Settings")]
    [SerializeField] private Animator playerAnimator;
    public string deathAnimTrigger = "Death";
    public bool useDeathAnimation = false;

    private bool isDead = false;

    [Header("Keterbacaan HUD")]
    [Tooltip("Pembesaran panel HP/Sampah supaya angkanya terbaca")]
    public float hudScale = 1.5f;

    private Coroutine hitFlashRoutine;
    private SpriteRenderer bodyRenderer;
    private bool hasInitializedTrashPointLimit;

    private void OnEnable()
    {
        TrashCollectible.TrashAdded += OnTrashAdded;
    }

    private void OnDisable()
    {
        TrashCollectible.TrashAdded -= OnTrashAdded;
    }

    public void Start()
    {
        Debug.Log("PlayerHealth: Start called!");
        Debug.Log("PlayerHealth: healthSlider = " + (healthSlider != null ? "OK" : "NULL"));
        Debug.Log("PlayerHealth: trashSlider = " + (trashSlider != null ? "OK" : "NULL"));

        if (playerAnimator == null)
        {
            playerAnimator = GetComponent<Animator>();
        }

        isDead = false;

        // Inisialisasi health
        if (maxHealth <= 0)
        {
            maxHealth = 100;
        }
        if (currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }

        InitializeTrashPointLimit();
        hasInitializedTrashPointLimit = true;
        UpdateHealthUI();
        ScaleHud();
    }

    private void OnTrashAdded(int trashValue)
    {
        if (!hasInitializedTrashPointLimit || trashValue <= 0) return;

        maxTrashPoints += trashValue;
        int currentTrashPoints = GameManager.Instance != null
            ? GameManager.Instance.GetTrashPoints()
            : 0;
        UpdateTrashPointsDisplay(currentTrashPoints);
    }

    private void InitializeTrashPointLimit()
    {
        TrashCollectible[] trashObjects = FindObjectsOfType<TrashCollectible>();
        if (trashObjects.Length == 0) return;

        int totalTrashPoints = 0;
        foreach (TrashCollectible trash in trashObjects)
        {
            totalTrashPoints += Mathf.Max(0, trash.trashValue);
        }

        if (totalTrashPoints > 0)
        {
            maxTrashPoints = totalTrashPoints;
        }
    }

    // Memperbesar HUD kiri atas (bar HP dan Sampah). Tiap elemen yang berjangkar di
    // pojok kiri atas kanvas diperbesar bersama posisinya, jadi jarak antarelemen
    // tetap proporsional dan tidak saling menimpa.
    private void ScaleHud()
    {
        if (hudScale <= 1.01f || healthSlider == null) return;

        Canvas canvas = healthSlider.GetComponentInParent<Canvas>();
        if (canvas == null) return;

        Vector2 topLeft = new Vector2(0f, 1f);
        foreach (Transform child in canvas.transform)
        {
            RectTransform rect = child as RectTransform;
            if (rect == null) continue;
            if (rect.anchorMin != topLeft || rect.anchorMax != topLeft) continue;

            rect.anchoredPosition *= hudScale;
            rect.localScale = new Vector3(rect.localScale.x * hudScale, rect.localScale.y * hudScale, 1f);
        }
    }

    // Karakter berkedip merah sebentar supaya pemain sadar sedang kena serangan
    private IEnumerator HitFlash()
    {
        if (bodyRenderer == null) bodyRenderer = GetComponentInChildren<SpriteRenderer>();
        if (bodyRenderer == null) yield break;

        for (int i = 0; i < 2; i++)
        {
            bodyRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
            yield return new WaitForSeconds(0.08f);
            bodyRenderer.color = Color.white;
            yield return new WaitForSeconds(0.06f);
        }
        hitFlashRoutine = null;
    }

    public void ChangeHealth(int amount)
    {
        if (isDead)
        {
            return;
        }

        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthUI();

        if (amount < 0 && currentHealth > 0)
        {
            if (hitFlashRoutine != null) StopCoroutine(hitFlashRoutine);
            hitFlashRoutine = StartCoroutine(HitFlash());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (amount < 0 && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDamageSound();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log("PlayerHealth: Player mati!");

        if (useDeathAnimation && playerAnimator != null)
        {
            playerAnimator.SetTrigger(deathAnimTrigger);
        }

        PlayerMovements movement = GetComponent<PlayerMovements>();
        if (movement != null)
        {
            movement.enabled = false;
        }

        player_combat combat = GetComponent<player_combat>();
        if (combat != null)
        {
            combat.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerDeath();
        }

        if (GameOverManager.Instance == null)
        {
            GameObject goManagerObj = new GameObject("GameOverManager");
            goManagerObj.AddComponent<GameOverManager>();
            Debug.Log("PlayerHealth: GameOverManager auto-created!");
        }

        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.ShowGameOver();
        }
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (healthValueText != null)
        {
            healthValueText.text = currentHealth + " / " + maxHealth;
        }

        if (showTrashPoints)
        {
            // GameManager bisa belum ada saat level dibuka langsung dari menu
            UpdateTrashPointsDisplay(GameManager.Instance != null ? GameManager.Instance.GetTrashPoints() : 0);
        }
    }

    public void UpdateTrashPointsDisplay(int trashPoints)
    {
        if (trashSlider != null)
        {
            trashSlider.maxValue = maxTrashPoints;
            trashSlider.value = trashPoints;
        }

        if (trashValueText != null)
        {
            trashValueText.text = trashPoints + " / " + maxTrashPoints;
        }
    }
}
