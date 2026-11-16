# PANDUAN LENGKAP MEMBUAT GAMEMANAGER

## 🎯 Apa itu GameManager?

GameManager adalah script khusus yang bertugas mengatur data **global** game yang perlu diakses dari berbagai tempat, seperti:

- **Poin sampah** (trashPoints) — total sampah yang dikumpulkan pemain
- **Data pemain** — health, level, dll.
- **State game** — apakah game sedang berjalan, pause, game over, dll.

GameManager menggunakan **Singleton Pattern** agar hanya ada **SATU** instance di seluruh game, dan bisa diakses dari script mana pun melalui `GameManager.Instance`.

---

## 📝 Langkah 1: Membuat Script GameManager.cs

### A. Di Unity Editor

1. Klik kanan di folder `Assets/Scripts/` → **Create → C# Script**
2. Rename menjadi **GameManager**
3. Double click untuk membuka di code editor

### B. Atau buat langsung dari file

Buat file baru: `Assets/Scripts/GameManager.cs`

---

## 🧩 Langkah 2: Memahami Struktur Dasar Script

Ini adalah **kerangka minimal** GameManager:

```csharp
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Part 1: Singleton Instance
    public static GameManager Instance { get; private set; }

    // Part 2: Data global
    public int trashPoints = 0;

    // Part 3: Setup (method Awake)
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
```

### Penjelasan tiap bagian:

| Bagian | Kode | Fungsi |
|---|---|---|
| **Singleton Instance** | `public static GameManager Instance` | Membuat "pintu akses global" — script lain bisa akses lewat `GameManager.Instance` |
| **Data global** | `public int trashPoints` | Menyimpan data yang perlu diakses banyak script |
| **Awake()** | `Instance = this` | Menyimpan referensi dirinya sendiri ke variabel static `Instance` |
| **DontDestroyOnLoad** | `DontDestroyOnLoad(gameObject)` | Mencegah GameManager dihapus saat pindah scene |
| **Destroy duplikat** | `Destroy(gameObject)` | Jika sudah ada GameManager lain, hapus yang baru (cegah duplikasi) |

---

## 🧠 Langkah 3: Kenapa Pakai Singleton Pattern?

Tanpa Singleton:
```csharp
// ❌ Ribet — harus cari GameManager dulu setiap kali mau pakai
GameManager gm = FindObjectOfType<GameManager>();
gm.AddTrashPoints(10);
```

Dengan Singleton:
```csharp
// ✅ Simple — langsung akses dari mana saja
GameManager.Instance.AddTrashPoints(10);
```

### Cara kerjanya:

```
Scene Awal:
  [GameManager 1] dibuat → Instance = GameManager 1

Pindah Scene (DontDestroyOnLoad):
  [GameManager 1] tetap ada (tidak dihapus)
  [GameManager 2] muncul dari scene baru
    → Awake() cek: Instance sudah ada? → YA
    → Maka GameManager 2 dihapus (Destroy)
```

---

## ➕ Langkah 4: Menambahkan Method & Fitur

Setelah punya kerangka dasar, kita bisa tambahkan method untuk:

### Menambah poin:
```csharp
public void AddTrashPoints(int points)
{
    trashPoints += points;
    Debug.Log("Total Poin: " + trashPoints);
}
```

### Mengurangi poin:
```csharp
public void RemoveTrashPoints(int points)
{
    trashPoints -= points;
    if (trashPoints < 0) trashPoints = 0;
}
```

### Reset poin:
```csharp
public void ResetTrashPoints()
{
    trashPoints = 0;
}
```

### Mengambil poin:
```csharp
public int GetTrashPoints()
{
    return trashPoints;
}
```

---

## 🎮 Langkah 5: Setup di Unity Scene

### Cara 1: Di scene Level1 (Recommended)

1. Buka scene **Level1.unity**
2. Di Hierarchy, klik kanan → **Create Empty**
3. Rename menjadi **GameManager**
4. Pilih GameManager, klik **Add Component**
5. Cari dan tambahkan script **GameManager.cs**

![Setup GameManager di Hierarchy]

### Cara 2: Di scene StartScreen (Opsional)

1. Buka scene **StartScreen.unity**
2. Create Empty → rename **GameManager**
3. Attach script **GameManager.cs**
4. Keuntungan: GameManager sudah ada dari awal sebelum masuk game

---

## 📋 Langkah 6: Build Settings

Buka **File → Build Settings**:

| Index | Scene | Fungsi |
|---|---|---|
| **0** | **StartScreen.unity** | Scene pertama — harus di index 0 |
| 1 | Level1.unity | Game dimulai di sini |
| 2 | Level2.unity | Level berikutnya |
| 3 | Level3.unity | Level terakhir |

Pastikan **StartScreen ada di index 0** agar game mulai dari start screen.

---

## 🔧 Langkah 7: Cara Pakai GameManager di Script Lain

### Contoh 1: TrashCollectible.cs (Saat ambil sampah)

```csharp
public class TrashCollectible : MonoBehaviour
{
    public int pointValue = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ✅ Akses GameManager lewat Singleton
            GameManager.Instance.AddTrashPoints(pointValue);
            Destroy(gameObject);
        }
    }
}
```

### Contoh 2: StartScreen.cs (Reset poin saat mulai game baru)

```csharp
public class StartScreen : MonoBehaviour
{
    public void OnMulaiButtonClicked()
    {
        // ✅ Reset poin sebelum mulai game baru
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetTrashPoints();
        }

        SceneManager.LoadScene("Level1");
    }
}
```

### Contoh 3: PlayerHealth.cs (Tampilkan poin di UI)

```csharp
public class PlayerHealth : MonoBehaviour
{
    public TMP_Text trashPointsText;

    private void Start()
    {
        // ✅ Ambil poin dari GameManager
        if (GameManager.Instance != null)
        {
            trashPointsText.text = "Poin: " + GameManager.Instance.GetTrashPoints();
        }
    }

    public void UpdateTrashPointsDisplay(int points)
    {
        trashPointsText.text = "Poin: " + points;
    }
}
```

---

## 🚨 Troubleshooting

### ❌ "NullReferenceException: Object reference not set to an instance of an object"
**Penyebab:** GameManager.Instance == null karena GameManager belum ada di scene.
**Solusi:**
- Pastikan GameManager ada di scene Level1 (atau StartScreen)
- Atau tambahkan pengecekan `if (GameManager.Instance != null)` sebelum akses

### ❌ "GameManager ada 2 di scene"
**Penyebab:** GameManager di StartScreen + GameManager di Level1 tidak dihapus otomatis.
**Solusi:**
- Pastikan `Awake()` punya logic singleton (Instance == null cek)
- Atau hanya taruh GameManager di SATU scene saja

### ❌ "Data ilang saat pindah scene"
**Penyebab:** Lupa pakai `DontDestroyOnLoad()`.
**Solusi:** Pastikan ada `DontDestroyOnLoad(gameObject)` di method `Awake()`.

---

## 📐 Diagram Alur Lengkap

```
┌─────────────────────────────────────────────────────┐
│                    START GAME                        │
└────────────────────┬────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────┐
│              StartScreen.unity                       │
│  [StartScreen.cs]                                    │
│  - Tampilkan UI (tombol MULAI, deskripsi)            │
│  - Reset game state via GameManager.Instance         │
│  - Load scene Level1                                 │
└────────────────────┬────────────────────────────────┘
                     │ SceneManager.LoadScene("Level1")
                     ▼
┌─────────────────────────────────────────────────────┐
│               Level1.unity                           │
│  [GameManager.cs] ← pertama kali dibuat di sini      │
│  - trashPoints = 0                                   │
│  - DontDestroyOnLoad → persist ke scene berikutnya   │
│                                                      │
│  [PlayerHealth.cs]                                   │
│  - Tampilkan poin dari GameManager                   │
│                                                      │
│  [TrashCollectible.cs]                               │
│  - Saat ambil sampah → GameManager.AddTrashPoints()  │
└────────────────────┬────────────────────────────────┘
                     │ Pindah Scene
                     ▼
┌─────────────────────────────────────────────────────┐
│               Level2.unity                           │
│  [GameManager.cs] ← masih ada (DontDestroyOnLoad)    │
│  - trashPoints = nilai dari Level1 (tidak hilang)    │
│                                                      │
│  [PlayerHealth.cs]                                   │
│  - Tampilkan poin (masih dari GameManager yg sama)   │
└─────────────────────────────────────────────────────┘
```

---

## ✅ Checklist Setup

- [ ] Buat file `GameManager.cs` di folder `Assets/Scripts/`
- [ ] Tulis kode dengan Singleton pattern + DontDestroyOnLoad
- [ ] Taruh GameManager di scene Level1 (atau StartScreen)
- [ ] Pastikan Build Settings: StartScreen di index 0
- [ ] Tes klik Play → StartScreen muncul → klik MULAI → Level1 terbuka
- [ ] Tes ambil sampah → poin bertambah
- [ ] Tes pindah scene → poin tetap ada (tidak hilang)
- [ ] Tes kembali ke StartScreen → klik MULAI lagi → poin di-reset ke 0

---

**Happy Developing!** 🎮