using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneToLoad = "Level2"; // Nama scene yang akan dimuat
    public bool useBuildIndex = false; // Jika true, gunakan build index instead of nama
    public int sceneBuildIndex = 1; // Build index scene (jika useBuildIndex = true)

    [Header("Optional Settings")]
    public bool requirePlayerTag = true; // Hanya trigger jika yang menyentuh adalah Player
    public float loadDelay = 0f; // Delay sebelum load scene (dalam detik)

    private bool hasTriggered = false; // Mencegah trigger multiple kali

    private void Start()
    {
        // Validasi: Pastikan object punya collider trigger
        Collider2D collider = GetComponent<Collider2D>();
        if (collider == null)
        {
            Debug.LogWarning("SceneChange: Tidak ada Collider2D di object ini! Tambahkan Collider2D dan centang 'Is Trigger'.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Cek apakah sudah pernah trigger (mencegah multiple trigger)
        if (hasTriggered)
        {
            return;
        }

        // Cek apakah yang menyentuh adalah Player (jika diaktifkan)
        if (requirePlayerTag && !other.CompareTag("Player"))
        {
            return;
        }

        // Trigger scene change
        hasTriggered = true;
        StartCoroutine(LoadSceneWithDelay());
    }

    private IEnumerator LoadSceneWithDelay()
    {
        // Tunggu sesuai delay yang diatur
        if (loadDelay > 0)
        {
            Debug.Log($"SceneChange: Scene akan dimuat dalam {loadDelay} detik...");
            yield return new WaitForSeconds(loadDelay);
        }

        // Load scene
        LoadTargetScene();
    }

    private void LoadTargetScene()
    {
        Debug.Log($"SceneChange: Memuat scene '{sceneToLoad}'...");

        // Pastikan LevelTimer ada di scene baru
        LevelTimer.EnsureExists();

        if (useBuildIndex)
        {
            // Load scene menggunakan build index
            SceneManager.LoadScene(sceneBuildIndex);
        }
        else
        {
            // Load scene menggunakan nama
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    // Visualisasi trigger area di editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            Gizmos.DrawWireSphere(transform.position, 1f);
        }
    }
}
