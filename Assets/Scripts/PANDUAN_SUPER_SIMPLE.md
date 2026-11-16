# PANDUAN SUPER SIMPLE - Setup Sistem Sampah
## Untuk Pemula yang Belum Paham Unity

---

## BAGIAN 1: GAMEMANAGER - APA ITU?

### Penjelasan Super Sederhana:
**GameManager** = "Bos yang mengingat poin sampah Anda"

Bayangkan:
- Anda mengumpulkan sampah → poin bertambah
- GameManager = orang yang mencatat poin tersebut
- GameManager juga = orang yang menampilkan poin di layar

### Cara Membuat (Langkah demi Langkah):

#### STEP 1: Buat "Kotak Kosong" di Game
```
Di Unity, lihat panel kiri atas (HIERARCHY):

┌─────────────────────────┐
│ HIERARCHY               │
├─────────────────────────┤
│ ☐ Main Camera           │
│ ☐ Player                │
│ ☐ Enemy                 │
│                         │
│ [KOSONG] ← KLIK KANAN  │
│ DI AREA INI             │
└─────────────────────────┘

1. Klik KANAN di area kosong (di bawah "Enemy")
2. Muncul menu, pilih: "Create Empty"
3. Muncul objek baru: "GameObject"
```

#### STEP 2: Ganti Nama
```
Hierarchy sekarang:
├── Main Camera
├── Player
├── Enemy
└── GameObject ← KLIK NAMA INI

1. Klik nama "GameObject" (sekali klik)
2. Nama jadi biru (bisa di-edit)
3. Ketik: GameManager
4. Tekan ENTER

Hasil:
├── Main Camera
├── Player
├── Enemy
└── GameManager ← SUDAH BERUBAH NAMA
```

#### STEP 3: Tambahkan "Kemampuan" ke GameManager
```
1. Klik GameManager (agar terpilih)
2. Lihat panel KANAN (INSPECTOR):

┌──────────────────────────────┐
│ GameManager                  │
│ Transform:                   │
│   Position: X:0 Y:0 Z:0     │
└──────────────────────────────┘

3. Klik tombol "Add Component" (di bagian bawah)
4. Muncul kotak pencarian, ketik: "GameManager"
5. Muncul hasil: "GameManager (Script)"
6. KLIK "GameManager (Script)"

Hasil:
┌──────────────────────────────┐
│ GameManager                  │
│ GameManager (Script)         │
│                              │
│ Trash Points: 0              │
│ Trash Points Text: None      │
└──────────────────────────────┘

SELESAI! GameManager sudah punya script ✓
```

---

## BAGIAN 2: UI TEXT - APA ITU?

### Penjelasan Super Sederhana:
**UI Text** = "Tulisan yang muncul di layar game"

Contoh:
- "Poin Sampah: 5"
- "Health: 100"
- "Score: 1000"

### Cara Membuat (Langkah demi Langkah):

#### STEP 1: Buat "Layar" untuk Tulisan
```
1. Klik kanan di HIERARCHY
2. Pilih: UI → Canvas

Hasil:
├── Main Camera
├── Player
├── Enemy
├── GameManager
└── Canvas ← YANG BARU

Canvas = "Layar kaca" tempat menaruh tulisan
```

#### STEP 2: Buat Tulisan
```
1. Klik kanan pada "Canvas" (bukan di Hierarchy utama)
2. Pilih: UI → Text - TextMeshPro

Muncul dialog, klik: "Import TMP Essential Resources"
Tunggu loading selesai...

Hasil:
├── Main Camera
├── Player
├── Enemy
├── GameManager
└── Canvas
    └── Text (TMP) ← YANG BARU

3. Ganti nama "Text (TMP)":
   - Klik nama "Text (TMP)"
   - Tekan F2
   - Ketik: PoinSampah
   - Tekan ENTER
```

#### STEP 3: Pindahkan Tulisan ke Pojok Layar
```
1. Klik "PoinSampah" (yang baru di-rename)
2. Lihat panel KANAN (INSPECTOR):

┌──────────────────────────────┐
│ Rect Transform               │
│ Pos X: 0                     │
│ Pos Y: 0                     │
│ [■] ← IKON KOTAK             │
└──────────────────────────────┘

3. Klik ikon kotak [■] (Anchor Preset)

Muncul grid 3x3:
┌───┬───┬───┐
│   │   │   │
├───┼───┼───┤
│   │ ■ │   │
├───┼───┼───┤
│   │   │   │
└───┴───┴───┘

4. TAHAN tombol ALT + SHIFT di keyboard
5. KLIK pojok KIRI ATAS (kotak kiri atas)

Tulisan akan lompat ke pojok kiri atas layar ✓

6. Atur properti:
   - Pos X: 50 (jarak dari kiri)
   - Pos Y: -50 (jarak dari atas)
   - Font Size: 30 (ukuran tulisan)
   - Color: Kuning (pilih warna yang terlihat)
```

#### STEP 4: HUBUNGKAN Tulisan ke GameManager
```
INI LANGKAH PENTING! (Drag & Drop)

1. Klik "GameManager" di Hierarchy

2. Lihat panel KANAN, komponen GameManager:
┌──────────────────────────────┐
│ GameManager (Script)         │
│ Trash Points: 0              │
│ Trash Points Text: None      │ ← KOSONG, PERLU DIISI
└──────────────────────────────┘

3. CARA MENGISI:

   a) Di Hierarchy, cari "PoinSampah" (di bawah Canvas)
   
   b) Klik "PoinSampah", TAHAN tombol mouse
   
   c) SERET (drag) ke atas, ke panel INSPECTOR
   
   d) Lepaskan di field "Trash Points Text"

Visualnya:

HIERARCHY          →          INSPECTOR
    │                            │
┌───┴───┐                        │
│Poin   │ ←── DRAG & DROP ──────┤
│Sampah │                        │
└───────┘                        │
                                 │
Setelah di-drop:                 │
┌────────────────────────────────┴──┐
│ Trash Points Text:                 │
│ PoinSampah (Text) ← SUDAH TERHUBUNG│
└────────────────────────────────────┘

SELESAI! Tulisan sudah terhubung ✓
```

---

## BAGIAN 3: SETUP PLAYER

### Langkah Sederhana:

```
1. Cari "Player" di Hierarchy
2. Klik "Player" (agar terpilih)
3. Lihat panel ATAS di Inspector:

┌──────────────────────────────┐
│ Player                       │
│ Tag: Untagged ▼              │ ← KLIK DROPDOWN
└──────────────────────────────┘

4. Klik dropdown "Tag"
5. Pilih: "Player"
6. SELESAI! ✓
```

---

## BAGIAN 4: SETUP SAMPAH

### Langkah demi Langkah:

#### STEP 1: Buat Objek Sampah
```
1. Klik kanan di Hierarchy
2. Pilih: 2D Object → Sprite
3. Muncul objek baru: "Sprite"
4. Ganti nama: "Sampah"
5. Pilih gambar sampah (jika ada):
   - Klik "Sprite Renderer" di Inspector
   - Klik circle icon di field "Sprite"
   - Pilih gambar sampah Anda
```

#### STEP 2: Tambahkan "Fisika" ke Sampah
```
1. Klik "Sampah" di Hierarchy
2. Klik "Add Component"
3. Cari: "Rigidbody 2D"
4. Klik "Rigidbody 2D"

5. Atur properti:
   ┌──────────────────────────────┐
   │ Rigidbody 2D                 │
   │ Gravity Scale: 0             │ ← UBAH JADI 0
   └──────────────────────────────┘
```

#### STEP 3: Tambahkan "Area Sentuh" ke Sampah
```
1. Klik "Add Component" lagi
2. Cari: "Circle Collider 2D"
3. Klik "Circle Collider 2D"

4. Atur properti:
   ┌──────────────────────────────┐
   │ Circle Collider 2D           │
   │ ☑ Is Trigger ← CENTANG!     │
   │ Radius: 0.5                  │
   └──────────────────────────────┘

PENTING: Centang "Is Trigger"!
```

#### STEP 4: Tambahkan Script ke Sampah
```
1. Klik "Add Component" lagi
2. Cari: "TrashCollectible"
3. Klik "TrashCollectible"

SELESAI! Sampah sudah bisa dikumpulkan ✓
```

#### STEP 5: Buat Banyak Sampah
```
1. Klik kanan "Sampah" di Hierarchy
2. Pilih: "Duplicate" (atau tekan Ctrl+D)
3. Muncul: "Sampah (1)"
4. Pindahkan posisi di Scene view
5. Ulangi untuk membuat banyak sampah

Hasil:
├── Sampah (posisi kiri)
├── Sampah (1) (posisi kanan)
├── Sampah (2) (posisi atas)
└── Sampah (3) (posisi bawah)
```

---

## BAGIAN 5: TESTING

### Cara Test:

```
1. Klik tombol PLAY (▶) di bagian ATAS Unity

2. Gerakkan player (WASD atau Arrow Keys)

3. Dekati sampah

4. Yang terjadi:
   ✓ Sampah HILANG saat disentuh
   ✓ Tulisan "Poin Sampah: 1" muncul di layar
   ✓ Poin bertambah terus saat kumpulkan sampah

5. Klik STOP (■) untuk keluar dari Play Mode
```

---

## RINGKASAN - APA YANG HARUS ADA:

```
DI HIERARCHY (Panel Kiri):
├── Main Camera
├── Player (Tag: Player)
├── Enemy
├── GameManager (ada script GameManager)
│   └── Trash Points Text: [Terhubung ke PoinSampah]
├── Canvas
│   └── PoinSampah (Text)
├── Sampah
│   ├── Rigidbody2D (Gravity: 0)
│   ├── Circle Collider 2D (Is Trigger: ✓)
│   └── TrashCollectible (Script)
├── Sampah (1)
├── Sampah (2)
└── Sampah (3)
```

---

## TROUBLESHOOTING - JIKA MASALAH:

### ❌ Sampah tidak hilang saat disentuh
**Cek ini:**
1. Player punya Tag "Player"? → Lihat BAGIAN 3
2. Sampah ada "Circle Collider 2D"? → Lihat BAGIAN 4 STEP 3
3. "Is Trigger" dicentang? → Lihat BAGIAN 4 STEP 3
4. Sampah ada "Rigidbody2D"? → Lihat BAGIAN 4 STEP 2

### ❌ Poin tidak bertambah
**Cek ini:**
1. GameManager ada? → Lihat BAGIAN 1
2. PoinSampah (Text) ada? → Lihat BAGIAN 2
3. Text sudah dihubungkan ke GameManager? → Lihat BAGIAN 2 STEP 4

### ❌ Error di Console
**Cara cek error:**
1. Lihat panel bawah (CONSOLE)
2. Ada pesan merah? Itu error
3. Error bilang apa? Ikutin petunjuknya

---

## DAFTAR SHORTCUT (PINTASAN):

```
F2     = Ganti nama objek
Ctrl+D = Duplikat (copy)
F      = Fokus ke objek yang dipilih
▶      = Play (jalankan game)
■      = Stop (berhenti)
```

---

## CONTOH NILAI POIN SAMPAH:

Buka TrashCollectible script di sampah, ubah:

```
Sampah Plastik  → Trash Value: 1
Sampah Besi     → Trash Value: 3
Sampah Elektro  → Trash Value: 5
Sampah Langka   → Trash Value: 10
```

---

## YANG PERLU DIINGAT:

1. ✅ **Player** harus punya Tag "Player"
2. ✅ **Sampah** harus punya:
   - Rigidbody2D (Gravity Scale: 0)
   - Circle Collider 2D (Is Trigger: ✓)
   - TrashCollectible script
3. ✅ **GameManager** harus ada dan punya script
4. ✅ **Text** harus dihubungkan ke GameManager

---

## LANGKAH TERAKHIR - COBA SEKARANG:

1. Klik PLAY (▶)
2. Gerakkan player ke sampah
3. Lihat apakah sampah hilang
4. Lihat apakah poin bertambah
5. Lihat Console (panel bawah) untuk pesan

Jika berhasil → SELAMAT! 🎉
Jika gagal → Cek troubleshooting di atas

---

## BUTUH BANTUAN?

Cek file panduan lainnya:
- `PANDUAN_LENGKAP_SETUP_SAMPAH.md` - Panduan detail
- `CONTOH_SCENE_SETUP.md` - Dengan contoh visual
- `TrashCollectionSetupGuide.md` - Panduan bahasa Inggris

Atau tanya di Console Unity (ada error message)

SELAMAT MENCoba! 🎮