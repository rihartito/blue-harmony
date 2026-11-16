using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Trash Points Settings")]
    public int trashPoints = 0; // Total poin sampah yang dikumpulkan

    [Header("UI References")]
    [NonSerialized] private UnityEngine.UI.Text trashPointsText; // Referensi ke UI Text (legacy)
    [NonSerialized] private TMP_Text trashPointsTextTMP; // Referensi ke TextMeshPro UI Text

    [Header("Game State")]
    [Tooltip("Apakah game sedang dalam state Game Over")]
    public bool isGameOver = false;

    private void Awake()
    {
        // Singleton pattern - pastikan hanya ada satu GameManager
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("GameManager: Instance created and will persist");
        }
        else if (Instance != this)
        {
            // GameManager lain sudah ada, pindahkan data lalu destroy
            if (trashPoints > Instance.trashPoints)
            {
                Instance.trashPoints = trashPoints;
            }
            Debug.Log("GameManager: Duplicate destroyed, data synced");
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Reset trash points saat masuk level baru
        string sceneName = scene.name;
        if (sceneName.StartsWith("Level"))
        {
            // Simpan poin lama sebelum reset (untuk progress)
            Debug.Log("GameManager: Reset trash points for new level");
            trashPoints = 0;
        }

        // Update PlayerHealth UI setelah scene baru load
        StartCoroutine(UpdateUIAfterFrame());
    }

    private System.Collections.IEnumerator UpdateUIAfterFrame()
    {
        yield return null; // Tunggu 1 frame
        UpdatePlayerHealthUI();
    }

    private void Start()
    {
        // Reset game over state saat memulai scene baru
        isGameOver = false;

        // Update UI
        UpdatePlayerHealthUI();
    }

    // Method untuk menambah poin sampah
    public void AddTrashPoints(int points)
    {
        trashPoints += points;
        UpdateTrashPointsUI();
        Debug.Log("Total Poin Sampah: " + trashPoints);
    }
    
    // Method untuk update trash points di PlayerHealth UI
    private void UpdatePlayerHealthUI()
    {
        Debug.Log("GameManager: UpdatePlayerHealthUI called");
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth != null)
        {
            Debug.Log("GameManager: PlayerHealth found, updating trash display");
            playerHealth.UpdateTrashPointsDisplay(trashPoints);
        }
        else
        {
            Debug.LogWarning("GameManager: PlayerHealth NOT found!");
        }
    }

    // Method untuk mengurangi poin sampah (jika dibutuhkan)
    public void RemoveTrashPoints(int points)
    {
        trashPoints -= points;
        if (trashPoints < 0)
        {
            trashPoints = 0;
        }
        UpdateTrashPointsUI();
    }

    // Method untuk reset poin
    public void ResetTrashPoints()
    {
        trashPoints = 0;
        UpdateTrashPointsUI();
    }

    // Update UI dengan nilai poin terbaru
    private void UpdateTrashPointsUI()
    {
        UpdatePlayerHealthUI();
    }

    // Method untuk mendapatkan nilai poin saat ini
    public int GetTrashPoints()
    {
        return trashPoints;
    }

    /// <summary>
    /// Dipanggil saat player mati.
    /// Set game over state (UI Game Over ditangani oleh PlayerHealth → GameOverManager).
    /// </summary>
    public void OnPlayerDeath()
    {
        isGameOver = true;
        Debug.Log("GameManager: Player mati! Game Over state aktif.");
    }

    /// <summary>
    /// Cek apakah game sedang dalam state Game Over.
    /// </summary>
    public bool IsGameOver()
    {
        return isGameOver;
    }
}
