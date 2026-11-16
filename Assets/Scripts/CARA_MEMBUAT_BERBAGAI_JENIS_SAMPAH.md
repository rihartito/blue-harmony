# CARA MEMBUAT BERBAGAI JENIS SAMPAH
## Dengan Gambar/Sprite yang Berbeda-beda

---

## 🎯 TUJUAN:

Membuat berbagai jenis sampah dengan:
- **Gambar yang berbeda** (Sprite berbeda)
- **Poin yang berbeda** (nilai yang berbeda)
- **Warna yang berbeda** (opsional)

### Contoh:
```
🗑️ Sampah Plastik  → Poin: 1   (Warna: Biru)
🗑️ Sampah Besi     → Poin: 3   (Warna: Abu-abu)
🗑️ Sampah Elektro  → Poin: 5   (Warna: Hitam)
🗑️ Sampah Langka   → Poin: 10  (Warna: Emas)
```

---

## 📋 YANG ANDA BUTUHKAN:

1. **Beberapa gambar sampah** (Sprite) yang berbeda
   - Bisa pakai gambar yang sudah ada
   - Bisa buat sendiri di image editor
   - Bisa download dari internet (pastikan bebas royalti)

2. **Script TrashCollectible** (sudah ada)

---

## 🚀 LANGKAH-LANGKAH:

### METODE 1: Copy-Paste Sampah yang Sudah Ada (PALING MUDAH)

#### Langkah 1.1: Buat Sampah Pertama
```
1. Hierarchy → Klik Kanan → 2D Object → Sprite
2. Nama: Sampah_Plastik
3. Pilih sprite gambar plastik
4. Add Component:
   - Rigidbody 2D (Gravity Scale: 0)
   - Circle Collider 2D (Is Trigger: ☑)
   - TrashCollectible (Script)
5. Atur TrashCollectible:
   - Trash Value: 1
   - Rotation Speed: 2
   - Float Amplitude: 0.2
   - Float Frequency: 1
```

#### Langkah 1.2: Duplikasi untuk Jenis Lain
```
1. Klik kanan "Sampah_Plastik" di Hierarchy
2. Pilih: Duplicate (atau Ctrl+D)
3. Muncul: "Sampah_Plastik (1)"
4. Ganti nama: "Sampah_Besi"
5. Ganti sprite:
   - Klik Sampah_Besi
   - Sprite Renderer → Sprite: [Pilih sprite besi]
6. Atur Trash Value: 3
7. Pindahkan posisi di Scene view
```

#### Langkah 1.3: Ulangi untuk Jenis Lain
```
Ulangi langkah 1.2 untuk:
- Sampah_Elektronik (Trash Value: 5)
- Sampah_Langka (Trash Value: 10)
- Sampah_Kertas (Trash Value: 1)
- Sampah_Kaca (Trash Value: 2)
```

#### Hasil di Hierarchy:
```
├── Sampah_Plastik (sprite biru, poin: 1)
├── Sampah_Besi (sprite abu-abu, poin: 3)
├── Sampah_Elektronik (sprite hitam, poin: 5)
├── Sampah_Langka (sprite emas, poin: 10)
└── Sampah_Kertas (sprite coklat, poin: 1)
```

---

### METODE 2: Buat Prefab (UNTUK PEMULA)

#### Langkah 2.1: Buat Folder untuk Prefab
```
1. Klik kanan di Project window (bawah)
2. Pilih: Create → Folder
3. Nama: Prefabs
```

#### Langkah 2.2: Buat Prefab Sampah Plastik
```
1. Buat Sampah_Plastik seperti Metode 1
2. Drag "Sampah_Plastik" dari Hierarchy ke folder "Prefabs"
3. Muncul prefab berwarna biru di folder Prefabs
4. Hapus Sampah_Plastik dari Hierarchy (karena sudah jadi prefab)
```

#### Langkah 2.3: Buat Prefab untuk Jenis Lain
```
1. Klik kanan folder Prefabs → Create → Prefab
   ATAU
   Drag Sampah_Besi dari Hierarchy ke folder Prefabs

2. Ulangi untuk setiap jenis sampah

Hasil di folder Prefabs:
├── Sampah_Plastik.prefab
├── Sampah_Besi.prefab
├── Sampah_Elektronik.prefab
└── Sampah_Langka.prefab
```

#### Langkah 2.4: Gunakan Prefab di Scene
```
Cara 1: Drag dari Project ke Scene
- Buka folder Prefabs
- Drag Sampah_Plastik ke Scene
- Pindahkan posisi

Cara 2: Duplicate di Scene
- Drag Sampah_Plastik ke Scene
- Klik kanan → Duplicate untuk membuat banyak
```

**Keuntungan Prefab:**
✅ Bisa digunakan di banyak scene
✅ Jika edit prefab, semua yang di-scene ikut berubah
✅ Lebih rapi dan terorganisir

---

### METODE 3: Manual Setup (LEBIH RAPI)

#### Langkah 3.1: Siapkan Semua Sprite
```
1. Import semua gambar sampah ke project:
   - Drag gambar ke folder Assets/Sprites
   
2. Atur sprite import settings:
   - Klik gambar sprite
   - Inspector → Texture Type: Sprite (2D and UI)
   - Pixels Per Unit: 100 (atau sesuai kebutuhan)
   - Klik Apply
```

#### Langkah 3.2: Buat Setiap Jenis Sampah
```
ULANGI untuk setiap jenis sampah:

1. Hierarchy → Klik Kanan → 2D Object → Sprite
2. Nama: [Jenis_Sampah]
3. Pilih sprite yang sesuai
4. Add Component:
   - Rigidbody 2D (Gravity Scale: 0)
   - Circle Collider 2D (Is Trigger: ☑, Radius: sesuai ukuran)
   - TrashCollectible (Script)
5. Atur TrashCollectible:
   - Trash Value: [sesuai jenis]
   - Rotation Speed: 2
   - Float Amplitude: 0.2
   - Float Frequency: 1
6. Pindahkan posisi di Scene
```

---

## 🎨 KONFIGURASI UNTUK SETIAP JENIS:

### Tabel Konfigurasi:

| Jenis Sampah | Trash Value | Warna | Ukuran Collider | Posisi |
|--------------|-------------|-------|-----------------|--------|
| Plastik | 1 | Biru | Radius: 0.3 | Random |
| Kertas | 1 | Coklat | Radius: 0.4 | Random |
| Kaca | 2 | Transparan | Radius: 0.3 | Random |
| Besi | 3 | Abu-abu | Radius: 0.5 | Random |
| Elektronik | 5 | Hitam | Radius: 0.4 | Random |
| Langka | 10 | Emas | Radius: 0.6 | Random |

### Cara Mengatur:

#### Di Inspector untuk setiap sampah:
```
Sampah_Besi (GameObject)
├── Transform
│   └── Position: x:5, y:3, z:0
├── Sprite Renderer
│   └── Sprite: [Sprite_Besi]
├── Rigidbody2D
│   └── Gravity Scale: 0
├── Circle Collider 2D
│   ├── Is Trigger: ☑
│   └── Radius: 0.5
└── TrashCollectible (Script)
    ├── Trash Value: 3
    ├── Rotation Speed: 2
    ├── Float Amplitude: 0.2
    └── Float Frequency: 1
```

---

## 🎲 MEMBUAT SAMPAH DI POSISI RANDOM:

### Script untuk Spawn Random (Opsional):

Buat script baru: **SpawnTrashRandom.cs**

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTrashRandom : MonoBehaviour
{
    public GameObject[] trashPrefabs; // Array prefab sampah
    public int numberOfTrash = 20; // Jumlah sampah yang di-spawn
    public float spawnRadius = 10f; // Radius spawn dari posisi ini
    
    void Start()
    {
        SpawnMultipleTrash();
    }
    
    void SpawnMultipleTrash()
    {
        for (int i = 0; i < numberOfTrash; i++)
        {
            // Pilih prefab random
            int randomIndex = Random.Range(0, trashPrefabs.Length);
            GameObject trashPrefab = trashPrefabs[randomIndex];
            
            // Pilih posisi random dalam radius
            Vector2 randomPosition = Random.insideUnitCircle * spawnRadius;
            
            // Spawn sampah
            Instantiate(trashPrefab, randomPosition, Quaternion.identity);
        }
    }
    
    // Visualisasi radius di editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
```

#### Cara Menggunakan:
```
1. Buat GameObject kosong, nama: "TrashSpawner"
2. Add Component → SpawnTrashRandom
3. Setup:
   - Number of Trash: 20
   - Spawn Radius: 10
4. Drag prefab sampah ke array "Trash Prefabs":
   - Element 0: Sampah_Plastik
   - Element 1: Sampah_Besi
   - Element 2: Sampah_Elektronik
   - Element 3: Sampah_Langka
5. Klik PLAY
   - 20 sampah akan spawn di posisi random
   - Campuran semua jenis sampah
```

---

## 📊 CONTOH LENGKAP:

### Scenario: Membuat 4 Jenis Sampah

#### Langkah 1: Siapkan Sprite
```
Assets/Sprites/
├── sampah_plastik.png
├── sampah_besi.png
├── sampah_elektronik.png
└── sampah_langka.png
```

#### Langkah 2: Buat Prefab untuk Setiap Jenis
```
1. Sampah_Plastik:
   - Sprite: sampah_plastik.png
   - Trash Value: 1
   - Prefab: Sampah_Plastik.prefab

2. Sampah_Besi:
   - Sprite: sampah_besi.png
   - Trash Value: 3
   - Prefab: Sampah_Besi.prefab

3. Sampah_Elektronik:
   - Sprite: sampah_elektronik.png
   - Trash Value: 5
   - Prefab: Sampah_Elektronik.prefab

4. Sampah_Langka:
   - Sprite: sampah_langka.png
   - Trash Value: 10
   - Prefab: Sampah_Langka.prefab
```

#### Langkah 3: Place di Scene
```
1. Drag Sampah_Plastik.prefab ke Scene (5 buah, di berbagai posisi)
2. Drag Sampah_Besi.prefab ke Scene (3 buah, di berbagai posisi)
3. Drag Sampah_Elektronik.prefab ke Scene (2 buah, di berbagai posisi)
4. Drag Sampah_Langka.prefab ke Scene (1 buah, di posisi tersembunyi)

Total: 11 sampah dengan berbagai jenis
```

#### Langkah 4: Test
```
1. Klik PLAY
2. Lihat berbagai sampah dengan gambar berbeda
3. Kumpulkan sampah plastik → Poin +1
4. Kumpulkan sampah besi → Poin +3
5. Kumpulkan sampah langka → Poin +10
6. Health UI update sesuai poin yang dikumpulkan
```

---

## 🎨 TIPS MEMBUAT SPRITE:

### Opsi 1: Download dari Internet
```
Situs gratis sprite:
- itch.io (gratis, bebas royalti)
- OpenGameArt.org
- Kenney.nl (Asset packs gratis)

Cari: "trash sprite", "garbage sprite", "recycle sprite"
```

### Opsi 2: Buat Sendiri di Image Editor
```
Software gratis:
- GIMP (gratis, open source)
- Krita (gratis, untuk digital art)
- Canva (online, mudah)

Ukuran sprite: 64x64 pixel atau 128x128 pixel
Format: PNG dengan transparansi
```

### Opsi 3: Pakai Emoji/Icon
```
Cara mudah untuk pemula:
1. Buat Canvas
2. Add Component → TextMeshPro - Text
3. Font: Segoe UI Emoji (atau font emoji lain)
4. Text: 🗑️
5. Convert ke sprite:
   - Klik kanan Text → Create → Sprite (Advanced)
   - Atau screenshot dan crop
```

---

## 🔧 TROUBLESHOOTING:

### ❌ Sprite Tidak Muncul

**Penyebab:** Sprite belum di-assign

**Solusi:**
```
1. Klik objek sampah
2. Sprite Renderer → Sprite: [Klik circle icon]
3. Pilih sprite yang benar
```

### ❌ Semua Sampah Terlihat Sama

**Penyebab:** Semua menggunakan sprite yang sama

**Solusi:**
```
1. Klik setiap sampah
2. Ganti sprite di Sprite Renderer
3. Atau buat prefab terpisah untuk setiap jenis
```

### ❌ Collider Tidak Sesuai Ukuran

**Penyebab:** Radius collider terlalu besar/kecil

**Solusi:**
```
1. Klik sampah
2. Circle Collider 2D → Radius: [Atur sesuai ukuran sprite]
3. Lihat di Scene view, pastikan collider sesuai dengan gambar
```

---

## 💡 TIPS LANJUTAN:

### 1. Tambah Variasi Warna:
```
Untuk sampah yang sama tapi warna berbeda:
- Duplikasi sprite di image editor
- Atur hue/saturation berbeda
- Buat prefab terpisah
```

### 2. Tambah Efek Visual:
```
- Sampah langka: Efek glowing (material emissive)
- Sampah beracun: Efek particle beracun
- Sampah elektro: Efek listrik (particle)
```

### 3. Sistem Drop Rate:
```
Di TrashCollectible, tambah:
- Drop rate untuk setiap jenis
- Sampah langka: 10% chance spawn
- Sampah biasa: 90% chance spawn
```

### 4. Inventory System:
```
- Simpan jumlah setiap jenis sampah
- Tampilkan di UI inventory
- "Plastik: 5 | Besi: 3 | Elektro: 1"
```

---

## 📝 RINGKASAN:

### Yang Perlu Diingat:

1. ✅ **Setiap jenis sampah butuh sprite yang berbeda**
2. ✅ **Setiap jenis bisa punya poin yang berbeda** (Trash Value)
3. ✅ **Bisa buat prefab** untuk mudah digunakan
4. ✅ **Bisa spawn random** dengan script
5. ✅ **Collider harus sesuai ukuran** setiap sprite

### Workflow yang Disarankan:

```
1. Siapkan semua sprite (gambar sampah)
2. Buat prefab untuk setiap jenis
3. Drag prefab ke scene untuk place
4. Atur posisi dan Trash Value
5. Test gameplay
```

---

## 🎯 CONTOH KASUS LENGKAP:

### Game dengan 5 Jenis Sampah:

```
Sampah Plastik (Biru):
├── Sprite: plastik_biru.png
├── Trash Value: 1
├── Spawn: 10 buah di area awal
└── Drop Rate: 40%

Sampah Kertas (Coklat):
├── Sprite: kertas_coklat.png
├── Trash Value: 1
├── Spawn: 8 buah di area awal
└── Drop Rate: 30%

Sampah Kaca (Hijau):
├── Sprite: kaca_hijau.png
├── Trash Value: 2
├── Spawn: 5 buah di area tengah
└── Drop Rate: 15%

Sampah Besi (Abu-abu):
├── Sprite: besi_abu.png
├── Trash Value: 3
├── Spawn: 4 buah di area tengah
└── Drop Rate: 10%

Sampah Langka (Emas):
├── Sprite: langka_emas.png
├── Trash Value: 10
├── Spawn: 2 buah di area tersembunyi
└── Drop Rate: 5%
```

**Total:** 29 sampah dengan berbagai jenis dan poin

---

## 🚀 NEXT STEPS:

Setelah membuat berbagai jenis sampah:
1. **Buat sistem inventory** untuk menyimpan setiap jenis
2. **Tambah crafting system** (gabung sampah untuk item baru)
3. **Tambah shop** (jual sampah untuk coin)
4. **Tambah achievement** (kumpulkan 100 plastik, dll)
5. **Tambah leaderboard** (siapa yang paling banyak kumpulkan)

---

**SELAMAT!** Sekarang Anda bisa membuat berbagai jenis sampah dengan gambar dan poin yang berbeda-beda!

**Happy Gaming!** 🎮🗑️