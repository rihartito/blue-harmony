using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Panah kecil di sekitar pemain yang menunjuk tujuan berikutnya:
/// - sampah terdekat bila tersisa sedikit (kuning),
/// - teleport setelah semua sampah terkumpul (biru muda),
/// - di level boss: boss (merah), lalu NPC kedua setelah boss kalah.
/// Dibuat otomatis di setiap scene level, tidak perlu dipasang di editor.
/// </summary>
public class ObjectiveArrow : MonoBehaviour
{
    public int showTrashWhenRemaining = 3;
    public float ringRadius = 230f;      // jarak panah dari pemain (satuan kanvas 1920x1080)
    public float hideDistance = 3.5f;    // panah hilang bila tujuan sudah dekat

    private RectTransform canvasRect;
    private RectTransform arrow;
    private Image arrowImage;
    private Transform player;
    private Vector3 targetPosition;
    private bool hasTarget;
    private float refreshTimer;
    private bool announcedAllCollected;
    private int lastTrashCount = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        SceneManager.sceneLoaded += (scene, mode) => TryCreate(scene.name);
        TryCreate(SceneManager.GetActiveScene().name);
    }

    private static void TryCreate(string sceneName)
    {
        if (!sceneName.StartsWith("Level") || sceneName == "LevelSelectScreen") return;
        if (FindObjectOfType<ObjectiveArrow>() != null) return;
        new GameObject("ObjectiveArrow").AddComponent<ObjectiveArrow>();
    }

    private void Awake()
    {
        GameObject canvasObj = new GameObject("ObjectiveArrowCanvas");
        canvasObj.transform.SetParent(transform, false);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasRect = canvasObj.GetComponent<RectTransform>();

        GameObject arrowObj = new GameObject("Arrow");
        arrowObj.transform.SetParent(canvasObj.transform, false);
        arrowImage = arrowObj.AddComponent<Image>();
        arrowImage.sprite = CreateArrowSprite();
        arrowImage.raycastTarget = false;
        arrow = arrowObj.GetComponent<RectTransform>();
        arrow.sizeDelta = new Vector2(72, 72);
        arrowObj.SetActive(false);
    }

    private void Update()
    {
        refreshTimer -= Time.unscaledDeltaTime;
        if (refreshTimer <= 0f)
        {
            refreshTimer = 0.2f;
            RefreshTarget();
        }

        Camera cam = Camera.main;
        if (!hasTarget || player == null || cam == null || Time.timeScale == 0f)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        Vector2 toTarget = targetPosition - player.position;
        if (toTarget.magnitude < hideDistance)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        Vector2 playerLocal;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, cam.WorldToScreenPoint(player.position), null, out playerLocal);

        Vector2 direction = toTarget.normalized;
        arrow.anchoredPosition = playerLocal + direction * ringRadius;
        arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.08f;
        arrow.localScale = new Vector3(pulse, pulse, 1f);
        arrow.gameObject.SetActive(true);
    }

    private void RefreshTarget()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj == null) { hasTarget = false; return; }
            player = playerObj.transform;
        }

        hasTarget = false;
        TrashCollectible[] trash = FindObjectsOfType<TrashCollectible>();
        Teleport teleport = FindObjectOfType<Teleport>();

        if (trash.Length == 0 && lastTrashCount > 0 && !announcedAllCollected)
        {
            announcedAllCollected = true;
            if (LevelTimer.Instance != null)
            {
                LevelTimer.Instance.ShowInfoMessage(teleport != null
                    ? "Semua sampah terkumpul! Ikuti panah ke teleport."
                    : "Semua sampah terkumpul!");
            }
        }
        lastTrashCount = trash.Length;

        if (trash.Length > 0)
        {
            if (trash.Length > showTrashWhenRemaining) return;

            float best = float.MaxValue;
            foreach (TrashCollectible t in trash)
            {
                float d = Vector2.Distance(t.transform.position, player.position);
                if (d < best) { best = d; targetPosition = t.transform.position; }
            }
            SetTarget(new Color(1f, 0.85f, 0.1f, 1f));
            return;
        }

        if (teleport != null)
        {
            Collider2D col = teleport.GetComponent<Collider2D>();
            targetPosition = col != null ? col.bounds.center : teleport.transform.position;
            SetTarget(new Color(0.45f, 0.95f, 1f, 1f));
            return;
        }

        // Level boss: tunjuk boss dulu, lalu NPC kedua setelah boss kalah
        if (!LevelState.bossDefeated)
        {
            foreach (Enemy_Health enemy in FindObjectsOfType<Enemy_Health>())
            {
                if (!enemy.isBoss) continue;
                targetPosition = enemy.transform.position;
                SetTarget(new Color(1f, 0.35f, 0.3f, 1f));
                return;
            }
        }
        else
        {
            foreach (NPC npc in FindObjectsOfType<NPC>())
            {
                if (!npc.isSecondNPC) continue;
                targetPosition = npc.transform.position;
                SetTarget(new Color(0.45f, 0.95f, 1f, 1f));
                return;
            }
        }
    }

    private void SetTarget(Color color)
    {
        hasTarget = true;
        arrowImage.color = color;
    }

    // Segitiga putih bertepi gelap yang menghadap ke kanan, digambar lewat kode
    private static Sprite CreateArrowSprite()
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color32 clear = new Color32(0, 0, 0, 0);
        Color32 edge = new Color32(25, 25, 30, 255);
        Color32 fill = new Color32(255, 255, 255, 255);

        Vector2 a = new Vector2(6, 6), b = new Vector2(6, 58), c = new Vector2(60, 32);
        Vector2 a2 = new Vector2(13, 18), b2 = new Vector2(13, 46), c2 = new Vector2(47, 32);

        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                pixels[y * size + x] = InTriangle(p, a2, b2, c2) ? fill : InTriangle(p, a, b, c) ? edge : clear;
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    private static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Cross(p, a, b), d2 = Cross(p, b, c), d3 = Cross(p, c, a);
        bool hasNeg = d1 < 0 || d2 < 0 || d3 < 0;
        bool hasPos = d1 > 0 || d2 > 0 || d3 > 0;
        return !(hasNeg && hasPos);
    }

    private static float Cross(Vector2 p, Vector2 a, Vector2 b)
    {
        return (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
    }
}
