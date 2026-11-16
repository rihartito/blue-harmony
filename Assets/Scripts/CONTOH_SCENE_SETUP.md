# CONTOH LENGKAP - Setup Scene untuk Sistem Sampah
## Dengan Penjelasan Visual dan Contoh

---

## PENJELASAN DASAR:

### Apa itu GameObject?
**GameObject** = Objek di dalam game Anda (seperti Player, musuh, sampah, dll)
- Di Unity, SEMUA hal di game adalah GameObject
- GameObject bisa kosong (tanpa gambar) atau punya Sprite/Model

### Apa itu Component?
**Component** = "Kemampuan" atau "Properti" yang dimiliki GameObject
- Contoh: Rigidbody2D (fisika), Collider (tabrakan), Script (perilaku kustom)

### Analogi Sederhana:
```
GameObject = Mobil
Component   = Mesin, Roda, Body Mobil, STNK
Script      = "Cara mengemudi" (instruksi khusus)
```

---

## LANGKAH 1: MEMBUAT GAMEMANAGER (PENJELASAN DETAIL)

### Di Unity Editor, Anda akan melihat:

```
┌─────────────────────────────────────────────────────────┐
│  UNITY EDITOR                                           │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  ┌──────────────┐                    ┌──────────────┐  │
│  │              │                    │              │  │
│  │  HIERARCHY   │                    │  INSPECTOR   │  │
│  │  (Panel Kiri)│                    │  (Panel Kanan)│  │
│  │              │                    │              │  │
│  │  - Main      │                    │  (Kosong     │  │
│  │    Camera    │                    │   saat ini)  │  │
│  │  - Player    │                    │              │  │
│  │  - Enemy     │                    │              │  │
│  │              │                    │              │  │
│  └──────────────┘                    └──────────────┘  │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

### Langkah demi Langkah dengan Gambar Mental:

**LANGKAH 1.1: Buat GameObject Kosong**
```
1. Klik kanan di HIERARCHY (area kosong di panel kiri)
   ↓
   Muncul menu:
   ┌─────────────────────┐
   │ Create Empty        │ ← KLIK INI
   │ Create Empty Child  │
   │ 2D Object           │
   │ 3D Object           │
   │ ...                 │
   └─────────────────────┘

2. Setelah diklik, di Hierarchy muncul:
   Hierarchy:
   ├── Main Camera
   ├── Player
   ├── Enemy
   └── GameObject  ← YANG BARU DIBUAT (terpilih/highlight)

3. GameObject terpilih = ada outline biru/hijau di sekitar nama
```

**LANGKAH 1.2: Rename GameObject**
```
4. Klik nama "GameObject" (yang baru dibuat)
5. Tekan F2 (atau klik lagi pelan-pelan)
6. Nama menjadi editable (terlihat warna biru/terang)
7. Ketik: GameManager
8. Tekan Enter

Hasil:
   Hierarchy:
   ├── Main Camera
   ├── Player
   ├── Enemy
   └── GameManager  ← SUDAH DI-RENAME
```

**LANGKAH 1.3: Lihat Inspector (Panel Kanan)**
```
9. Dengan GameManager terpilih, lihat panel INSPECTOR (kanan):

   ┌──────────────────────────────────────┐
   │  GameManager                          │  ← Nama GameObject
   │  (Tidak ada script)                   │
   │                                       │
   │  Transform:                           │
   │    Position: X:0 Y:0 Z:0             │
   │    Rotation: X:0 Y:0 Z:0             │
   │    Scale: X:1 Y:1 Z:1                │
   └──────────────────────────────────────┘

   Ini adalah GameObject kosong (hanya ada Transform)
```

**LANGKAH 1.4: Tambahkan Script GameManager**
```
10. Di Inspector, klik tombol "Add Component"
    ↓
    Muncul jendela pencarian:

    ┌──────────────────────────────────────┐
    │  Add Component                        │
    │  ┌────────────────────────────────┐  │
    │  │ Ketik: GameManager             │  │
    │  └────────────────────────────────┘  │
    │                                       │
    │  Hasil pencarian:                     │
    │  ┌───────────────────────────────┐   │
    │  │ 🎮 GameManager (Script)       │   │ ← KLIK INI
    │  └───────────────────────────────┘   │
    └──────────────────────────────────────┘

11. Setelah diklik, Inspector berubah:

    ┌──────────────────────────────────────┐
    │  GameManager                          │
    │  GameManager (Script)                 │  ← Script sudah terpasang!
    │                                       │
    │  Trash Points: 0                      │  ← Poin sampah (masih 0)
    │  Trash Points Text: None              │  ← Belum dihubungkan
    └──────────────────────────────────────┘

SELESAI! GameManager sudah dibuat ✓
```

---

## LANGKAH 2: MEMBUAT UI TEXT (PENJELASAN DETAIL)

### Langkah demi Langkah:

**LANGKAH 2.1: Buat Canvas**
```
1. Klik kanan di HIERARCHY
   ↓
   Pilih: UI → Canvas

   Hasil di Hierarchy:
   Hierarchy:
   ├── Main Camera
   ├── Player
   ├── Enemy
   ├── GameManager
   └── Canvas  ← YANG BARU DIBUAT
       └── EventSystem  ← Juga otomatis dibuat

2. Lihat Hierarchy, Canvas punya anak:
   Canvas
   └── (kosong, belum ada UI element)
```

**LANGKAH 2.2: Buat Text Element**
```
3. Klik kanan pada Canvas di Hierarchy
   ↓
   Pilih: UI → Text - TextMeshPro
   (Atau: UI → Text jika TextMeshPro tidak ada)

   Muncul dialog "TMP Importer":
   ┌──────────────────────────────────────┐
   │ TextMeshPro                            │
   │ "TextMeshPro requires..."             │
   │ [Import TMP Essential Resources]      │
   └──────────────────────────────────────┘
   
   Klik: "Import TMP Essential Resources"
   Tunggu sampai selesai import

4. Hasil di Hierarchy:
   Hierarchy:
   ├── Main Camera
   ├── Player
   ├── Enemy
   ├── GameManager
   └── Canvas
       └── Text (TMP)  ← YANG BARU DIBUAT

5. Rename "Text (TMP)" menjadi "TrashPointsText":
   - Klik nama "Text (TMP)"
   - Tekan F2
   - Ketik: TrashPointsText
   - Tekan Enter
```

**LANGKAH 2.3: Atur Posisi Text di Layar**
```
6. Klik TrashPointsText di Hierarchy (agar terpilih)
7. Lihat Inspector, cari komponen "Rect Transform":

   ┌──────────────────────────────────────┐
   │  Rect Transform                        │
   │  Pos X: 0                              │
   │  Pos Y: 0                              │
   │  Width: 385                            │
   │  Height: 80                            │
   │  [Anchor Preset: ■] ← IKON INI        │
   └──────────────────────────────────────┘

8. Klik ikon Anchor Preset (kotak kecil dengan garis)

   Muncul grid anchor:
   ┌───┬───┬───┐
   │   │   │   │
   ├───┼───┼───┤
   │   │ ■ │   │  ← Klik pojok KIRI ATAS
   ├───┼───┼───┤
   │   │   │   │
   └───┴───┴───┘

9. Tahan ALT + SHIFT, lalu klik pojok KIRI ATAS
   ↓
   Text akan pindah ke pojok kiri atas layar

10. Atur properti text:
    - Pos X: 50 (jarak dari kiri)
    - Pos Y: -50 (jarak dari atas)
    - Font Size: 30 (ukuran teks)
    - Color: Kuning (atau warna yang terlihat)

11. Di komponen "TextMeshPro - Text":
    - Text Input: "Poin Sampah: 0" (teks awal)
```

**LANGKAH 2.4: Hubungkan Text ke GameManager**
```
12. Klik GameManager di Hierarchy

13. Lihat Inspector, komponen GameManager (Script):
    ┌──────────────────────────────────────┐
    │  GameManager (Script)                  │
    │                                       │
    │  Trash Points: 0                      │
    │  Trash Points Text: None  ← KOSONG    │
    └──────────────────────────────────────┘

14. CARA MENGHUBUNGKAN (DRAG & DROP):
    
    a) Di Hierarchy, cari "TrashPointsText" (di bawah Canvas)
    
    b) Klik TrashPointsText, TAHAN tombol mouse
    
    c) SERET (drag) ke arah panel Inspector GameManager
    
    d) Lepaskan (drop) di field "Trash Points Text"
    
    Visualnya:
    
    Hierarchy          Inspector
       │                  │
    ┌──┴──┐               │
    │Text │ ←──DRAG───────┤
    │(TMP)│               │
    └─────┘               │
                          │
    Setelah di-drop:       │
    ┌──────────────────────┴──┐
    │ Trash Points Text:       │
    │ TrashPointsText (Text)   │ ← SUDAH TERHUBUNG!
    └──────────────────────────┘

15. SELESAI! Text sudah terhubungkan ke GameManager ✓
```

---

## LANGKAH 3: SETUP PLAYER

### Langkah 3.1: Set Tag Player
```
1. Cari objek Player di Hierarchy
   ↓
   Klik Player (agar terpilih)

2. Lihat Inspector, bagian ATAS (sebelah nama "Player"):
   
   ┌──────────────────────────────────────┐
   │  Player                                │
   │  Tag: Untagged ▼  ← KLIK DROPDOWN    │
   │  Layer: Default                        │
   └──────────────────────────────────────┘

3. Klik dropdown "Tag"
   ↓
   Muncul list tag:
   ┌──────────────────────┐
   │ Untagged             │
   │ Player                │ ← PILIH INI
   │ Enemy                 │
   │ ...                   │
   └──────────────────────┘

4. Klik "Player"
   ↓
   Tag berubah menjadi "Player" ✓

   Jika "Player" belum ada:
   - Pilih "Add Tag..."
   - Klik tombol "+"
   - Ketik: Player
   - Klik Save
   - Pilih tag "Player"
```

---

## LANGKAH 4: SETUP SAMPAH

### Langkah 4.1: Buat Objek Sampah
```
1. Klik kanan di Hierarchy
   ↓
   Pilih: 2D Object → Sprite

2. Objek baru muncul:
   Hierarchy:
   └── Sprite ← Rename menjadi "Sampah_Plastik"

3. Klik "Sprite", tekan F2, ketik: Sampah_Plastik

4. Pilih gambar/sprite untuk sampah:
   - Klik Sampah_Plastik
   - Di Inspector, komponen "Sprite Renderer"
   - Field "Sprite": Klik circle icon, pilih sprite sampah
```

### Langkah 4.2: Tambahkan Rigidbody2D
```
5. Klik Sampah_Plastik di Hierarchy
6. Klik "Add Component" di Inspector
7. Cari: "Rigidbody 2D"
8. Klik Rigidbody 2D

9. Atur properti Rigidbody2D:
   ┌──────────────────────────────────────┐
   │  Rigidbody 2D                         │
   │  Body Type: Dynamic                   │
   │  Gravity Scale: 0  ← UBAH MENJADI 0  │
   │  Mass: 1                              │
   │  ...                                  │
   └──────────────────────────────────────┘
```

### Langkah 4.3: Tambahkan Collider2D
```
10. Klik "Add Component" lagi
11. Cari: "Circle Collider 2D"
12. Klik Circle Collider 2D

13. Atur properti:
    ┌──────────────────────────────────────┐
    │  Circle Collider 2D                   │
    │  Is Trigger: ☑  ← CENTANG KOTAK INI! │
    │  Radius: 0.5                          │
    └──────────────────────────────────────┘
    
    PENTING: Is Trigger harus dicentang!
```

### Langkah 4.4: Tambahkan Script TrashCollectible
```
14. Klik "Add Component" lagi
15. Cari: "TrashCollectible"
16. Klik TrashCollectible

17. Script sudah terpasang! Atur properti:
    ┌──────────────────────────────────────┐
    │  TrashCollectible (Script)            │
    │  Trash Value: 1                       │
    │  Rotation Speed: 2                    │
    │  Float Amplitude: 0.2                 │
    │  Float Frequency: 1                   │
    └──────────────────────────────────────┘
```

### Langkah 4.5: Duplikasi untuk Banyak Sampah
```
18. Klik kanan Sampah_Plastik di Hierarchy
19. Pilih: Duplicate (atau tekan Ctrl+D)

20. Objek duplikat muncul: "Sampah_Plastik (1)"
21. Pindahkan posisi ke lokasi lain di Scene view

22. Ulangi langkah 18-21 untuk membuat banyak sampah

Hasil Hierarchy:
├── GameManager
├── Canvas
│   └── TrashPointsText
├── Player
├── Sampah_Plastik (posisi: x:2, y:3)
├── Sampah_Plastik (1) (posisi: x:-4, y:1)
├── Sampah_Plastik (2) (posisi: x:5, y:-2)
└── ...
```

---

## LANGKAH 5: TESTING

### Jalankan Game:
```
1. Klik tombol PLAY (▶) di bagian atas Unity
   ↓
   Unity masuk ke Play Mode

2. Gerakkan player (gunakan WASD atau Arrow Keys)

3. Dekati salah satu sampah

4. Hasil yang diharapkan:
   ✓ Sampah menghilang saat disentuh
   ✓ Poin bertambah di layar
   ✓ Muncul pesan di Console: "Sampah berhasil dikumpulkan! +1 poin"

5. Cek GameManager di Hierarchy saat game berjalan:
   - Trash Points akan bertambah (misal: 0 → 1 → 2 → 3)
```

---

## RINGKASAN VISUAL STRUCTURE:

```
┌─────────────────────────────────────────────────────────┐
│  UNITY HIERARCHY                                         │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  📷 Main Camera                                          │
│  🧑 Player                                               │
│      └── Tag: Player ✓                                   │
│  👾 Enemy                                               │
│  ⚙️ GameManager                                          │
│      └── GameManager (Script)                            │
│          └── Trash Points Text: [Terhubung]             │
│  🖼️ Canvas                                               │
│      └── 📝 TrashPointsText                              │
│          └── TextMeshPro - Text                          │
│  🗑️ Sampah_Plastik                                       │
│      ├── Sprite Renderer                                 │
│      ├── Rigidbody2D (Gravity: 0)                        │
│      ├── Circle Collider 2D (Is Trigger: ✓)             │
│      └── TrashCollectible (Script)                       │
│  🗑️ Sampah_Plastik (1)                                   │
│  🗑️ Sampah_Plastik (2)                                   │
│  ...                                                     │
│                                                         │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│  GAMEPLAY                                                │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  ┌──────────────────────────────────────┐               │
│  │  Poin Sampah: 3                      │  ← UI Text     │
│  └──────────────────────────────────────┘               │
│                                                         │
│         🧑                                                │
│          ▲                                               │
│         / \                                              │
│        /   \  ← Player                                   │
│                                                         │
│    🗑️    🗑️    🗑️                                        │
│                                                         │
│  Ketika player menyentuh 🗑️:                            │
│  → 🗑️ hilang                                           │
│  → Poin bertambah (3 → 4)                               │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## CHECKLIST FINAL:

Pastikan semua ini sudah done:

- [ ] GameManager GameObject dibuat
- [ ] Script GameManager ditambahkan ke GameManager
- [ ] Canvas dibuat
- [ ] Text (TrashPointsText) dibuat di bawah Canvas
- [ ] Text dihubungkan ke GameManager (drag & drop)
- [ ] Player memiliki Tag "Player"
- [ ] Sampah punya Rigidbody2D (Gravity Scale: 0)
- [ ] Sampah punya Collider2D (Is Trigger: ✓)
- [ ] Sampah punya script TrashCollectible
- [ ] Sampah sudah diduplikasi di berbagai posisi

Jika semua checklist diatas sudah ✓, maka sistem siap digunakan!

---

## TOMBOL PENTING DI UNITY:

```
┌─────────────────────────────────────────┐
│  ▶ Play    ⏸ Pause    ⏹ Stop           │  ← Di bagian atas
├─────────────────────────────────────────┤
│                                         │
│  Scene View (tampilan editor)           │
│  Game View (tampilan saat play)         │
│                                         │
└─────────────────────────────────────────┘

Shortcut:
- F: Focus pada objek yang dipilih
- Ctrl+D: Duplicate
- F2: Rename
- Play: ▶ (untuk test game)
```

---

SELAMAT! Anda sekarang sudah paham cara setup sistem koleksi sampah! 🎮