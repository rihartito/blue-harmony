using UnityEngine;

public static class GameProgress
{
    // Keys untuk PlayerPrefs
    private const string LEVEL_PREFIX = "Level_";
    private const string STARS_PREFIX = "Stars_";
    private const string TIME_PREFIX = "Time_";
    private const string HIGHEST_LEVEL_KEY = "HighestLevelUnlocked";

    // Time thresholds for stars (in seconds)
    public const float THREE_STARS_TIME = 60f;      // 1 menit = 3 bintang
    public const float TWO_STARS_TIME = 90f;         // 1 menit 30 detik = 2 bintang
    // Diatas 1:30 = 1 bintang

    /// <summary>
    /// Set level sebagai selesai dan simpan bintang berdasarkan waktu
    /// </summary>
    public static void CompleteLevel(int level, float completionTime)
    {
        if (level < 1 || level > 5) return;

        int stars = CalculateStars(completionTime);

        // Simpan bintang terbaik (jangan overwrite jika sudah lebih tinggi)
        int currentStars = GetStars(level);
        if (stars > currentStars)
        {
            PlayerPrefs.SetInt(STARS_PREFIX + level, stars);
        }

        // Simpan waktu terbaik (jangan overwrite jika lebih cepat)
        float currentTime = GetBestTime(level);
        if (currentTime <= 0f || completionTime < currentTime)
        {
            PlayerPrefs.SetFloat(TIME_PREFIX + level, completionTime);
        }

        // Unlock level berikutnya
        int highestUnlocked = GetHighestUnlockedLevel();
        if (level + 1 > highestUnlocked && level < 5)
        {
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, level + 1);
        }

        // Tandai level sebagai selesai
        PlayerPrefs.SetInt(LEVEL_PREFIX + level, 1);

        PlayerPrefs.Save();
        Debug.Log($"GameProgress: Level {level} selesai! Waktu: {FormatTime(completionTime)}, Bintang: {stars}");
    }

    /// <summary>
    /// Hitung bintang berdasarkan waktu penyelesaian
    /// </summary>
    public static int CalculateStars(float completionTime)
    {
        if (completionTime <= THREE_STARS_TIME) return 3;
        if (completionTime <= TWO_STARS_TIME) return 2;
        return 1;
    }

    /// <summary>
    /// Dapatkan bintang untuk level tertentu
    /// </summary>
    public static int GetStars(int level)
    {
        return PlayerPrefs.GetInt(STARS_PREFIX + level, 0);
    }

    /// <summary>
    /// Dapatkan waktu terbaik untuk level tertentu
    /// </summary>
    public static float GetBestTime(int level)
    {
        return PlayerPrefs.GetFloat(TIME_PREFIX + level, 0f);
    }

    /// <summary>
    /// Format waktu dari detik ke format MM:SS
    /// </summary>
    public static string FormatTime(float timeInSeconds)
    {
        int minutes = (int)(timeInSeconds / 60f);
        int seconds = (int)(timeInSeconds % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    /// <summary>
    /// Cek apakah level sudah selesai
    /// </summary>
    public static bool IsLevelCompleted(int level)
    {
        return PlayerPrefs.GetInt(LEVEL_PREFIX + level, 0) == 1;
    }

    /// <summary>
    /// Dapatkan level tertinggi yang ter-unlock
    /// </summary>
    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);
    }

    /// <summary>
    /// Cek apakah level ter-unlock
    /// </summary>
    public static bool IsLevelUnlocked(int level)
    {
        if (level < 1 || level > 5) return false;
        return level <= GetHighestUnlockedLevel();
    }

    /// <summary>
    /// Reset semua progress (untuk testing)
    /// </summary>
    public static void ResetAllProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("GameProgress: Semua progress di-reset!");
    }
}
