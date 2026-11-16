using UnityEngine;
using TMPro;

/// <summary>
/// Konfigurasi visual & teks untuk PausePanel (Level 1 - Level 5).
///
/// Semua perubahan (teks, warna, ukuran font, sprite background card,
/// layout/posisi) diubah langsung di Inspector asset ini dan TERSIMPAN
/// permanen. Satu asset dipakai oleh semua scene level.
///
/// Asset default ada di Assets/Resources/PauseUIConfig.asset
/// (otomatis dimuat PauseManager). Untuk membuat versi lain:
/// Klik kanan di Project > Create > RPG > Pause UI Config.
/// </summary>
[CreateAssetMenu(fileName = "PauseUIConfig", menuName = "RPG/Pause UI Config")]
public class PauseUIConfig : ScriptableObject
{
    [Header("Pause Settings")]
    [Tooltip("Tombol keyboard untuk pause / resume")]
    public KeyCode pauseKey = KeyCode.Escape;

    [Tooltip("Nama scene halaman pemilihan level")]
    public string levelSelectSceneName = "LevelSelectScreen";

    [Tooltip("Tampilkan teks petunjuk ESC di pojok kanan bawah")]
    public bool showEscHint = true;

    [Tooltip("Stop sound effect (langkah, dll) saat pause")]
    public bool stopSfxOnPause = true;

    [Header("Text")]
    public string titleText = "JEDA";
    public string resumeButtonText = "LANJUTKAN";
    public string levelSelectButtonText = "KEMBALI KE PILIH LEVEL";
    public string hintText = "Tekan ESC untuk melanjutkan bermain";
    public string escHintText = "Tekan ESC untuk jeda";

    [Header("Font")]
    [Tooltip("Font TMP (kosongkan = font default)")]
    public TMP_FontAsset fontAsset;
    public float titleFontSize = 64f;
    public float subtitleFontSize = 30f;
    public float buttonFontSize = 32f;
    public float hintFontSize = 22f;
    public float escHintFontSize = 20f;

    [Header("Background Sprites")]
    [Tooltip("Gambar latar Card (kosongkan = warna solid cardColor)")]
    public Sprite cardBackground;
    [Tooltip("Gambar latar PausePanel / overlay (kosongkan = warna solid overlayColor)")]
    public Sprite overlayBackground;
    [Tooltip("Gambar latar tombol (kosongkan = warna solid tombol)")]
    public Sprite buttonBackground;
    [Tooltip("Gambar latar hint ESC (kosongkan = warna solid)")]
    public Sprite escHintBackground;

    [Header("Colors")]
    public Color overlayColor = new Color(0f, 0f, 0f, 0.75f);
    public Color cardColor = new Color(0.12f, 0.13f, 0.18f, 0.97f);
    public Color titleColor = Color.white;
    public Color subtitleColor = new Color(0.8f, 0.8f, 0.85f, 1f);
    public Color hintColor = new Color(0.72f, 0.72f, 0.78f, 1f);
    public Color buttonTextColor = Color.white;
    public Color escHintColor = new Color(1f, 1f, 1f, 0.55f);
    public Color escHintBackgroundColor = new Color(0f, 0f, 0f, 0.45f);

    public Color resumeColor = new Color(0.2f, 0.6f, 0.25f, 1f);
    public Color resumeHoverColor = new Color(0.3f, 0.72f, 0.35f, 1f);
    public Color resumePressedColor = new Color(0.12f, 0.48f, 0.16f, 1f);

    public Color levelSelectColor = new Color(0.85f, 0.32f, 0.18f, 1f);
    public Color levelSelectHoverColor = new Color(0.95f, 0.42f, 0.26f, 1f);
    public Color levelSelectPressedColor = new Color(0.68f, 0.22f, 0.1f, 1f);

    public Color cardShadowColor = new Color(0f, 0f, 0f, 0.5f);
    public Color buttonShadowColor = new Color(0f, 0f, 0f, 0.35f);

    [Header("Card Layout")]
    public Vector2 cardSize = new Vector2(760, 560);
    public Vector2 cardShadowDistance = new Vector2(6f, -6f);

    [Header("Element Position (relatif terhadap Card)")]
    public Vector2 titlePosition = new Vector2(0f, -50f);
    public Vector2 titleSize = new Vector2(640f, 100f);
    public Vector2 subtitlePosition = new Vector2(0f, -125f);
    public Vector2 subtitleSize = new Vector2(400f, 50f);
    public Vector2 hintPosition = new Vector2(0f, -215f);
    public Vector2 hintSize = new Vector2(640f, 40f);
    public Vector2 resumeButtonPosition = new Vector2(0f, -10f);
    public Vector2 levelSelectButtonPosition = new Vector2(0f, -120f);

    [Header("Button Layout")]
    public Vector2 buttonSize = new Vector2(500, 90);
    public Vector2 buttonShadowDistance = new Vector2(3f, -3f);

    [Header("ESC Hint Layout")]
    public Vector2 escHintSize = new Vector2(240f, 38f);
    public Vector2 escHintPosition = new Vector2(-24f, 24f);

    [Header("Canvas")]
    public int canvasSortingOrder = 1000;
    public Vector2 referenceResolution = new Vector2(1920, 1080);
}
