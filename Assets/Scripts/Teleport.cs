using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Teleport : MonoBehaviour
{
    [Header("Teleport Settings")]
    public string sceneToLoad = "Level2"; // Scene yang akan dimuat
    public bool useBuildIndex = false; // Jika true, gunakan build index
    public int sceneBuildIndex = 2; // Build index scene
    public float loadDelay = 0.5f; // Delay sebelum teleport
    public int currentLevel = 1; // Fallback level (field inspector, dipakai kalau deteksi otomatis gagal)
    
    [Header("Visual Feedback")]
    public bool showActiveState = true; // Tampilkan visual saat teleport aktif
    public Color activeColor = Color.green; // Warna saat teleport aktif
    public Color inactiveColor = Color.red; // Warna saat teleport belum aktif
    public float pulseSpeed = 2f; // Kecepatan pulse effect
    
    [Header("Notification Text")]
    public bool showNotification = true; // Tampilkan notifikasi di layar
    public TMP_Text notificationText; // Referensi ke TextMeshPro untuk notifikasi (drag dari Inspector!)
    public float notificationDuration = 2f; // Durasi notifikasi tampil (detik)
    
    private bool hasTriggered = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D teleportCollider;
    private float notificationTimer = 0f;

    // Level yang sedang dimainkan: utamakan LevelTimer (deteksi dari nama scene),
    // fallback ke deteksi nama scene, terakhir field inspector
    private int ActiveLevel
    {
        get
        {
            if (LevelTimer.Instance != null) return LevelTimer.Instance.currentLevel;

            string sceneName = SceneManager.GetActiveScene().name;
            for (int i = 1; i <= 5; i++)
            {
                if (sceneName.Contains(i.ToString())) return i;
            }
            return currentLevel;
        }
    }
    
    private void Start()
    {
        // Ambil component yang dibutuhkan
        spriteRenderer = GetComponent<SpriteRenderer>();
        teleportCollider = GetComponent<Collider2D>();
        
        // Validasi
        if (teleportCollider == null)
        {
            Debug.LogWarning("Teleport: Tidak ada Collider2D! Tambahkan Collider2D dan centang Is Trigger.");
        }
        
        // Auto-find notification text jika belum di-set di Inspector
        if (notificationText == null && showNotification)
        {
            // Cari TMP_Text yang visible di scene (biasanya di Canvas)
            TMP_Text[] allTexts = FindObjectsOfType<TMP_Text>(true);
            foreach (TMP_Text txt in allTexts)
            {
                // Cari yang namanya mengandung "Notification" atau "Notif"
                if (txt.gameObject.name.ToLower().Contains("notif"))
                {
                    notificationText = txt;
                    Debug.Log($"Teleport: Auto-found notification text: {txt.gameObject.name}");
                    break;
                }
            }
            
            // Fallback: ambil TMP_Text pertama yang aktif
            if (notificationText == null)
            {
                TMP_Text firstActive = FindObjectOfType<TMP_Text>();
                if (firstActive != null)
                {
                    notificationText = firstActive;
                    Debug.Log("Teleport: No dedicated notification text found, using first available TMP_Text.");
                }
            }
        }
        
        // Cek apakah ada SceneChange script yang konflik
        SceneChange sceneChange = GetComponent<SceneChange>();
        if (sceneChange != null)
        {
            Debug.LogError("Teleport: Ditemukan SceneChange script! Hapus SceneChange script karena akan konflik dengan Teleport script.");
        }
        
        // Update visual state saat start
        UpdateTeleportVisual();
    }
    
    private void Update()
    {
        // Update visual effect (pulse) jika aktif
        if (showActiveState && spriteRenderer != null && IsTeleportActive())
        {
            // Pulse effect
            float alpha = Mathf.PingPong(Time.time * pulseSpeed, 0.5f) + 0.5f;
            Color currentColor = spriteRenderer.color;
            currentColor.a = alpha;
            spriteRenderer.color = currentColor;
        }
        
        // Update notification timer
        if (notificationTimer > 0)
        {
            notificationTimer -= Time.deltaTime;
            if (notificationTimer <= 0)
            {
                HideNotification();
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Cek apakah yang masuk adalah player
        if (other.CompareTag("Player"))
        {
            // Cek apakah teleport sudah aktif (semua sampah sudah diambil)
            if (IsTeleportActive() && !hasTriggered)
            {
                hasTriggered = true;
                StartCoroutine(TeleportWithDelay());
            }
            else
            {
                // Tampilkan pesan jika teleport belum aktif
                int remainingTrash = CountRemainingTrash();
                if (remainingTrash > 0)
                {
                    Debug.Log($"Teleport: Masih ada {remainingTrash} sampah yang belum diambil!");
                    ShowNotification($"Kumpulkan {remainingTrash} sampah lagi untuk teleport!");
                }
            }
        }
    }
    
    // Cek apakah teleport aktif (semua sampah sudah diambil)
    private bool IsTeleportActive()
    {
        // Cek apakah masih ada TrashCollectible di scene
        int remainingTrash = CountRemainingTrash();
        
        // Debug log untuk troubleshooting
        Debug.Log($"Teleport: Sampah tersisa = {remainingTrash}");
        
        return remainingTrash == 0;
    }
    
    // Hitung jumlah sampah yang masih ada di scene
    private int CountRemainingTrash()
    {
        TrashCollectible[] allTrash = FindObjectsOfType<TrashCollectible>();
        return allTrash.Length;
    }
    
    // Update visual teleport (warna)
    private void UpdateTeleportVisual()
    {
        if (spriteRenderer != null && showActiveState)
        {
            if (IsTeleportActive())
            {
                // Teleport aktif - warna hijau
                spriteRenderer.color = activeColor;
            }
            else
            {
                // Teleport belum aktif - warna merah
                spriteRenderer.color = inactiveColor;
            }
        }
    }
    
    // Teleport dengan delay
    private IEnumerator TeleportWithDelay()
    {
        Debug.Log($"Teleport: Teleport aktif! Memuat scene dalam {loadDelay} detik...");
        
        // Tunggu delay
        if (loadDelay > 0)
        {
            yield return new WaitForSeconds(loadDelay);
        }
        
        // Tampilkan info selesai (waktu + bintang) sebelum pindah level
        ShowLevelCompleteScreen();
    }

    // Tampilkan panel info penyelesaian level, lalu lanjut ke scene tujuan
    private void ShowLevelCompleteScreen()
    {
        int level = ActiveLevel;

        // Simpan progress level dan ambil waktu tempuh
        float completionTime = SaveLevelProgress();
        int stars = GameProgress.CalculateStars(completionTime);

        Debug.Log($"Teleport: Level {level} selesai. Waktu: {GameProgress.FormatTime(completionTime)}, Bintang: {stars}");

        LevelCompleteScreen screen = LevelCompleteScreen.EnsureExists();
        if (screen != null)
        {
            screen.Show(level, completionTime, stars, LoadTargetScene);
        }
        else
        {
            LoadTargetScene();
        }
    }

    // Load scene tujuan
    private void LoadTargetScene()
    {
        Debug.Log($"Teleport: Memuat scene '{sceneToLoad}'...");

        // Create LevelTimer dan Minimap di scene baru
        LevelTimer.EnsureExists(ActiveLevel + 1);
        Minimap.EnsureExists();

        if (useBuildIndex)
        {
            SceneManager.LoadScene(sceneBuildIndex);
        }
        else
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    // Simpan progress level ke PlayerPrefs, kembalikan waktu tempuh
    private float SaveLevelProgress()
    {
        float completionTime;

        // Gunakan LevelTimer yang sudah ada
        if (LevelTimer.Instance != null)
        {
            completionTime = LevelTimer.Instance.CompleteLevel();
        }
        else
        {
            // Fallback
            completionTime = 999f;
            GameProgress.CompleteLevel(ActiveLevel, completionTime);
        }

        Debug.Log($"Teleport: Progress Level {ActiveLevel} disimpan!");
        return completionTime;
    }
    
    // Visualisasi trigger area di editor
    private void OnDrawGizmosSelected()
    {
        if (teleportCollider != null)
        {
            Gizmos.color = IsTeleportActive() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(transform.position, 1f);
        }
    }
    
    // Update visual setiap frame untuk menampilkan perubahan status
    private void LateUpdate()
    {
        // Update visual jika status berubah
        if (showActiveState && spriteRenderer != null)
        {
            UpdateTeleportVisual();
        }
    }
    
    // Tampilkan notifikasi di layar
    private void ShowNotification(string message)
    {
        if (showNotification && notificationText != null)
        {
            notificationText.text = message;
            notificationText.gameObject.SetActive(true);
            notificationTimer = notificationDuration;
        }
    }
    
    // Sembunyikan notifikasi
    private void HideNotification()
    {
        if (notificationText != null)
        {
            notificationText.gameObject.SetActive(false);
        }
    }
}
