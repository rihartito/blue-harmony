# 📚 BUKU PINTAR - Mengumpulkan Sampah di Game
## Panduan Visual untuk Pemula Total

---

## 🎯 TUJUAN AKHIR YANG INGIN KITA CAPAI:

```
Ketika game dijalankan:
┌─────────────────────────────────────┐
│  Poin Sampah: 5          ← Tulisan  │
├─────────────────────────────────────┤
│                                     │
│         🧑                          │
│                                     │
│    🗑️    🗑️    🗑️                   │
│                                     │
│  Player menyentuh 🗑️ → 🗑️ HILANG   │
│  Poin bertambah: 5 → 6              │
└─────────────────────────────────────┘
```

---

## 📖 BAGIAN 1: KONSEP DASAR (Bacaan 5 Menit)

### Apa itu Unity?
**Unity** = "Kotak perakitan game" (seperti Lego)
- Anda menyusun objek-objek untuk membuat game
- Setiap objek punya properti yang bisa diatur

### Istilah Dasar yang Harus Diketahui:

| Istilah | Arti | Analogi |
|---------|------|---------|
| **GameObject** | Objek di game | Mobil, orang, rumah |
| **Component** | Kemampuan objek | Mesin, roda, cat |
| **Script** | Instruksi khusus | "Cara mengemudi" |
| **Tag** | Label/kategori | Stiker "PLAYER" |
| **Inspector** | Panel pengaturan | Dashboard mobil |
| **Hierarchy** | Daftar objek | Daftar isi lemari |

### Visual Konsep:

```
GAMEOBJECT = "MOBIL"
├── Component: Mesin (Rigidbody2D)
├── Component: Roda (Collider2D)
├── Component: Body (Sprite Renderer)
└── Component: "Cara Mengemudi" (Script)

GameManager = "BOS YANG MENCATAT"
- Tidak punya gambar
- Tidak punya fisika
- Hanya punya: "Daftar Poin Sampah"
- Tugas: Menambah poin, menampilkan poin
```

---

## 🛠️ BAGIAN 2: LANGKAH DEMI LANGKAH (Praktik 15 Menit)

### PERSIAPAN:
- Buka Unity Editor
- Lihat panel HIERARCHY (kiri atas)
- Lihat panel INSPECTOR (kanan)

---

### LANGKAH 1: BUAT GAMEMANAGER (3 Menit)

#### 1.1 Buat GameObject Kosong
```
DI PANEL KIRI (HIERARCHY):

┌─────────────────────────────┐
│ ☐ Main Camera               │
│ ☐ Player                    │
│ ☐ Enemy                     │
│                             │
│ [AREA KOSONG INI]           │
│ ↓ KLIK KANAN DI SINI        │
└─────────────────────────────┘

Aksi: KLIK KANAN → Create Empty
Hasil: Muncul "GameObject"
```

#### 1.2 Ganti Nama
```
Hierarchy sekarang:
├── Main Camera
├── Player
├── Enemy
└── GameObject ← KLIK NAMA INI

Aksi: 
1. Klik "GameObject" (sekali)
2. Nama jadi BIRU
3. Ketik: GameManager
4. Tekan ENTER

Hasil:
└── GameManager ✓
```

#### 1.3 Tambahkan Script
```
1. Klik "GameManager" (agar terpilih)
2. Lihat PANEL KANAN (INSPECTOR):

┌──────────────────────────────┐
│ GameManager                  │
│ Transform:                   │
│   Position: X:0 Y:0 Z:0     │
└──────────────────────────────┘

3. Klik "Add Component" (tombol di bawah)
4. Muncul kotak, ketik: "GameManager"
5. Muncul: "GameManager (Script)"
6. KLIK ITU!

Hasil:
┌──────────────────────────────┐
│ GameManager                  │
│ GameManager (Script)         │
│                              │
│ Trash Points: 0              │
│ Trash Points Text: None      │
└──────────────────────────────┘

✓ GameManager siap!
```

---

### LANGKAH 2: BUAT TULISAN POIN (5 Menit)

#### 2.1 Buat Canvas (Layar untuk Tulisan)
```
Aksi: Klik kanan di Hierarchy → UI → Canvas

Hasil:
├── Main Camera
├── Player
├── Enemy
├── GameManager
└── Canvas ← YANG BARU
    └── EventSystem (otomatis)

Canvas = "Layar kaca" untuk menaruh tulisan
```

#### 2.2 Buat Tulisan
```
1. Klik kanan pada "Canvas" (di Hierarchy)
2. Pilih: UI → Text - TextMeshPro

Muncul dialog, klik: "Import TMP Essential Resources"
Tunggu loading...

Hasil:
└── Canvas
    └── Text (TMP) ← YANG BARU

3. Ganti nama:
   - Klik "Text (TMP)"
   - Tekan F2
   - Ketik: PoinSampah
   - Tekan ENTER
```

#### 2.3 Pindahkan Tulisan ke Pojok Layar
```
1. Klik "PoinSampah" (yang baru)
2. Lihat PANEL KANAN, cari "Rect Transform":

┌──────────────────────────────┐
│ Rect Transform               │
│ Pos X: 0                     │
│ Pos Y: 0                     │
│ [■] ← IKON KOTAK INI!       │
└──────────────────────────────┘

3. Klik ikon kotak [■]

Muncul grid:
┌───┬───┬───┐
│   │   │   │
├───┼───┼───┤
│   │ ■ │   │
├───┼───┼───┤
│   │   │   │
└───┴───┴───┘

4. TAHAN ALT + SHIFT di keyboard
5. KLIK pojok KIRI ATAS

Tulisan lompat ke pojok kiri atas! ✓

6. Atur:
   - Pos X: 50
   - Pos Y: -50
   - Font Size: 30
   - Color: Kuning
```

#### 2.4 HUBUNGKAN Tulisan ke GameManager (PENTING!)
```
INI BAGIAN YANG PALING MUDANG BINGUNG!

CARA DRAG & DROP:

1. Klik "GameManager" di Hierarchy

2. Lihat PANEL KANAN:
┌──────────────────────────────┐
│ GameManager (Script)         │
│ Trash Points: 0              │
│ Trash Points Text: None      │ ← KOSONG!
└──────────────────────────────┘

3. SEKARANG DRAG & DROP:

   LANGKAH A:
   - Di Hierarchy, cari "PoinSampah" (di bawah Canvas)
   - Klik "PoinSampah"
   - TAHAN tombol mouse (jangan lepas!)

   LANGKAH B:
   - SERET (drag) ke ATAS, ke panel INSPECTOR
   - Lepaskan di field "Trash Points Text"

Visual:

HIERARCHY          PANEL KANAN
    │                    │
┌───┴───┐                │
│Poin   │ ← DRAG ───────┤
│Sampah │                │
└───────┘                │
                         │
Setelah di-drop:         │
┌────────────────────────┴──┐
│ Trash Points Text:         │
│ PoinSampah (Text) ✓        │
└────────────────────────────┘

✓ Tulisan sudah terhubung!
```

---

### LANGKAH 3: SETUP PLAYER (1 Menit)

```
1. Cari "Player" di Hierarchy
2. Klik "Player"
3. Lihat PANEL ATAS di Inspector:

┌──────────────────────────────┐
│ Player                       │
│ Tag: Untagged ▼              │ ← KLIK INI
└──────────────────────────────┘

4. Klik dropdown "Tag"
5. Pilih: "Player"
6. SELESAI! ✓
```

---

### LANGKAH 4: BUAT SAMPAH (5 Menit)

#### 4.1 Buat Objek Sampah
```
1. Klik kanan di Hierarchy
2. Pilih: 2D Object → Sprite
3. Muncul: "Sprite"
4. Ganti nama: "Sampah"
5. Pilih gambar (jika ada):
   - Klik "Sprite Renderer" di Inspector
   - Klik circle icon di "Sprite"
   - Pilih gambar sampah
```

#### 4.2 Tambahkan Fisika
```
1. Klik "Sampah"
2. Klik "Add Component"
3. Cari: "Rigidbody 2D"
4. Klik itu

5. Atur:
   ┌──────────────────────────────┐
   │ Rigidbody 2D                 │
   │ Gravity Scale: 0             │ ← UBAH KE 0
   └──────────────────────────────┘
```

#### 4.3 Tambahkan Area Sentuh
```
1. Klik "Add Component" lagi
2. Cari: "Circle Collider 2D"
3. Klik itu

4. Atur:
   ┌──────────────────────────────┐
   │ Circle Collider 2D           │
   │ ☑ Is Trigger ← CENTANG!     │
   │ Radius: 0.5                  │
   └──────────────────────────────┘

PENTING: Centang "Is Trigger"!
```

#### 4.4 Tambahkan Script
```
1. Klik "Add Component" lagi
2. Cari: "TrashCollectible"
3. Klik itu

✓ Sampah sudah bisa dikumpulkan!
```

#### 4.5 Buat Banyak Sampah
```
1. Klik kanan "Sampah" di Hierarchy
2. Pilih: "Duplicate" (atau Ctrl+D)
3. Muncul: "Sampah (1)"
4. Pindahkan posisi di Scene view
5. Ulangi untuk banyak sampah

Hasil:
├── Sampah (kiri)
├── Sampah (1) (kanan)
├── Sampah (2) (atas)
└── Sampah (3) (bawah)
```

---

### LANGKAH 5: TESTING (1 Menit)

```
1. Klik tombol PLAY (▶) di ATAS Unity

2. Gerakkan player (WASD)

3. Dekati sampah

4. Yang terjadi:
   ✓ Sampah HILANG
   ✓ Poin bertambah
   ✓ Muncul tulisan "Poin Sampah: X"

5. Klik STOP (■) untuk berhenti
```

---

## 🎮 BAGIAN 3: CARA KERJA SISTEM

### Alur Kerja (Flowchart):

```
┌─────────────┐
│ Player      │
│ bergerak    │
└──────┬──────┘
       │
       ▼
┌─────────────────────┐
│ Player menyentuh    │
│ Sampah              │
└──────┬──────────────┘
       │
       ▼
┌─────────────────────┐
│ TrashCollectible    │
│ mendeteksi:         │
│ "Oh, yang menyentuh │
│  adalah Player!"    │
└──────┬──────────────┘
       │
       ▼
┌─────────────────────┐
│ TrashCollectible    │
│ minta GameManager   │
│ "Tambah 1 poin!"    │
└──────┬──────────────┘
       │
       ▼
┌─────────────────────┐
│ GameManager         │
│ tambah poin:        │
│ 0 → 1               │
└──────┬──────────────┘
       │
       ▼
┌─────────────────────┐
│ GameManager         │
│ update tulisan:     │
│ "Poin Sampah: 1"    │
└──────┬──────────────┘
       │
       ▼
┌─────────────────────┐
│ TrashCollectible    │
│ hancurkan sampah    │
│ (Destroy)           │
└─────────────────────┘
```

### Penjelasan Setiap Script:

#### 1. TrashCollectible.cs (Script Sampah)
```
Tugas: "Aku adalah sampah, aku bisa dikumpulkan"

Yang dilakukan:
- Aku punya nilai poin (Trash Value)
- Aku berputar-putar (animasi)
- Aku naik-turun (animasi)
- Jika Player menyentuh aku:
  → Minta GameManager tambah poin
  → Aku hilang (Destroy)
```

#### 2. GameManager.cs (Script Manager)
```
Tugas: "Aku bos yang mengingat segalanya"

Yang dilakukan:
- Aku simpan total poin sampah
- Aku punya tulisan untuk menampilkan poin
- Jika ada yang minta tambah poin:
  → Aku tambah poin
  → Aku update tulisan
```

---

## ✅ BAGIAN 4: CHECKLIST FINAL

### Ceklist Setup:

```
□ GameManager
  □ GameObject dibuat
  □ Nama: "GameManager"
  □ Script GameManager ditambahkan
  □ Trash Points Text: [Terhubung]

□ UI Text
  □ Canvas dibuat
  □ Text dibuat (nama: PoinSampah)
  □ Posisi: Pojok kiri atas
  □ Sudah dihubungkan ke GameManager

□ Player
  □ Tag: "Player"

□ Sampah (minimal 1)
  □ Rigidbody2D (Gravity Scale: 0)
  □ Circle Collider 2D (Is Trigger: ✓)
  □ TrashCollectible script
  □ Sudah diduplikasi (minimal 3-5 sampah)
```

### Ceklist Testing:

```
□ Klik PLAY
□ Player bisa bergerak
□ Dekati sampah
□ Sampah hilang saat disentuh
□ Poin bertambah
□ Tulisan update otomatis
□ Tidak ada error di Console
```

---

## 🐛 BAGIAN 5: TROUBLESHOOTING (Masalah & Solusi)

### Masalah 1: Sampah Tidak Hilang

**Penyebab:**
- Player tidak punya Tag "Player"
- Collider bukan Trigger
- Tidak ada Rigidbody2D

**Solusi:**
```
1. Cek Player → Tag harus "Player"
2. Cek Sampah → Circle Collider 2D → Is Trigger: ☑
3. Cek Sampah → Ada Rigidbody2D?
```

### Masalah 2: Poin Tidak Bertambah

**Penyebab:**
- GameManager tidak ada
- Text belum dihubungkan
- Script error

**Solusi:**
```
1. Cek Hierarchy → Ada "GameManager"?
2. Cek GameManager → Trash Points Text: [Terhubung]
3. Cek Console (panel bawah) → Ada error?
```

### Masalah 3: Error "GameManager tidak ditemukan"

**Penyebab:**
- GameManager belum dibuat

**Solusi:**
```
Buat GameObject kosong, nama: GameManager
Tambah script: GameManager
```

---

## 🎓 BAGIAN 6: TIPS LANJUTAN

### Membuat Berbagai Jenis Sampah:

```
Sampah Plastik:
├── Trash Value: 1
└── Warna: Biru

Sampah Besi:
├── Trash Value: 3
└── Warna: Abu-abu

Sampah Elektronik:
├── Trash Value: 5
└── Warna: Hitam

Sampah Langka:
├── Trash Value: 10
└── Warna: Emas
```

### Menambah Efek Visual:

```
1. Tambahkan Particle System di sampah:
   - Efek saat sampah dikumpulkan
   - Partikel meledak/berkumpul

2. Tambahkan Sound Effect:
   - Suara "pling" saat poin bertambah
   - Suara "pop" saat sampah hilang

3. Animasi UI:
   - Tulisan berkedip saat poin bertambah
   - Warna berubah
```

---

## 📞 BAGIAN 7: BUTUH BANTUAN?

### Jika Masih Bingung:

1. **Baca ulang panduan** - Pelan-pelan, langkah demi langkah
2. **Cek Console** - Ada error? Baca pesan errornya
3. **Cek Checklist** - Pastikan semua sudah ✓
4. **Tanya komunitas** - Forum Unity, Discord, dll

### File Panduan Lainnya:

- `PANDUAN_SUPER_SIMPLE.md` - Versi lebih singkat
- `PANDUAN_LENGKAP_SETUP_SAMPAH.md` - Panduan detail
- `CONTOH_SCENE_SETUP.md` - Dengan contoh visual
- `TrashCollectionSetupGuide.md` - Bahasa Inggris

---

## 🎉 BAGIAN 8: SELAMAT!

### Anda Telah Menyelesaikan:

- [x] Membuat sistem koleksi sampah
- [x] Membuat sistem poin
- [x] Membuat UI untuk menampilkan poin
- [x] Memahami cara kerja Unity dasar

### Langkah Selanjutnya:

1. **Eksperimen!**
   - Ubah nilai poin sampah
   - Buat jenis sampah baru
   - Tambah efek visual

2. **Pelajari Lebih Lanjut:**
   - Unity Tutorial resmi
   - YouTube tutorial
   - Dokumentasi Unity

3. **Buat Game Lebih Keren:**
   - Tambah musuh
   - Tambah level
   - Tambah power-up

---

## 📝 CATATAN PENTING:

```
┌─────────────────────────────────────┐
│  INGAT INI!                         │
├─────────────────────────────────────┤
│                                     │
│  1. Player = Tag "Player"           │
│  2. Sampah = Trigger + Rigidbody    │
│  3. GameManager = Ada script        │
│  4. Text = Terhubung ke Manager     │
│                                     │
│  Jika 4 poin ini benar,            │
│  sistem akan bekerja!               │
└─────────────────────────────────────┘
```

---

## 🚀 MULAI SEKARANG:

1. Buka Unity
2. Ikuti langkah di BAGIAN 2
3. Test di BAGIAN 5
4. Jika error, cek BAGIAN 5

**SELAMAT MENGUMPULKAN SAMPAH!** 🗑️♻️

---

*Panduan ini dibuat untuk pemula. Jika ada yang tidak jelas, baca ulang atau tanya komunitas Unity.*

**Happy Gaming!** 🎮