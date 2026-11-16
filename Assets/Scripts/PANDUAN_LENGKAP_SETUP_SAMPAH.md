# PANDUAN LENGKAP - Setup Sistem Koleksi Sampah
## Langkah demi Langkah dengan Gambaran di Unity Editor

---

## BAGIAN 1: MEMBUAT GAMEMANAGER

### Langkah 1.1: Buat GameObject GameManager
1. Buka Unity Editor Anda
2. Lihat **Hierarchy** (panel kiri atas, ada daftar objek di scene)
3. Klik kanan di area kosong Hierarchy
4. Pilih: **Create Empty** (membuat GameObject kosong)
5. GameObject baru akan muncul di Hierarchy dengan nama "GameObject"
6. Klik nama "GameObject" tersebut, tekan F2 untuk rename
7. Ganti nama menjadi: **GameManager**

### Langkah 1.2: Tambahkan Script GameManager
1. Dengan GameObject "GameManager" masih terpilih (yang baru dibuat)
2. Lihat panel **Inspector** (panel kanan)
3. Klik tombol **Add Component**
4. Ketik di search box: "GameManager"
5. Klik pada **GameManager** yang muncul
6. Script GameManager sekarang sudah terpasang di GameObject

**Yang Anda lihat di Inspector sekarang:**
```
GameManager (Script)
├── Trash Points: 0
└── Trash Points Text: (None) - masih kosong
```

---

## BAGIAN 2: MEMBUAT UI TEXT UNTUK MENAMPILKAN POIN

### Langkah 2.1: Buat Canvas (wadah UI)
1. Di Hierarchy, klik kanan
2. Pilih: **UI** → **Canvas**
   - Unity akan otomatis membuat:
     - **Canvas** (wadah untuk semua UI)
     - **EventSystem** (untuk input UI)

### Langkah 2.2: Buat Text Element
1. Klik kanan pada **Canvas** di Hierarchy
2. Pilih: **UI** → **Text - TextMeshPro** (jika ada) atau **UI** → **Text**
3. Sebuah Text baru akan muncul di Hierarchy di bawah Canvas
4. Klik nama Text tersebut, rename menjadi: **TrashPointsText**

### Langkah 2.3: Atur Posisi Text di Layar
1. Dengan **TrashPointsText** terpilih, lihat Inspector
2. Anda akan melihat komponen **Rect Transform**
3. Atur posisi text di pojok layar:
   - Klik ikon **Square** (anchor preset) di Rect Transform
   - Tahan **Alt** + **Shift** dan klik pojok **Kiri Atas**
   - Text akan pindah ke pojok kiri atas layar
4. Atur **Pos X** dan **Pos Y** untuk menyesuaikan (misal: X: 50, Y: -50)
5. Atur ukuran font di **Font Size** (misal: 30)
6. Atur warna di **Color** (misal: kuning atau putih agar terlihat)

### Langkah 2.4: Sambungkan Text ke GameManager
1. Klik GameObject **GameManager** di Hierarchy
2. Di Inspector, lihat komponen **GameManager (Script)**
3. Ada field **Trash Points Text** yang masih kosong (bertuliskan "None")
4. Drag **TrashPointsText** dari Hierarchy ke field **Trash Points Text** di Inspector
   - Cara drag: Klik TrashPointsText di Hierarchy, tahan, seret ke field Trash Points Text
5. Setelah di-drag, field akan menampilkan "TrashPointsText (Text)"

**Hasil akhir di Inspector GameManager:**
```
GameManager (Script)
├── Trash Points: 0
└── Trash Points Text: TrashPointsText (Text) ← SUDAH TERHUBUNG!
```

---

## BAGIAN 3: SETUP PLAYER

### Langkah 3.1: Pastikan Player Punya Tag "Player"
1. Cari objek Player di Hierarchy (biasanya sudah ada dari project Anda)
2. Klik objek Player
3. Di Inspector, lihat bagian **Tag** (di bagian atas)
4. Jika Tag sudah "Player" → Lanjut ke langkah 3.2
5. Jika Tag bukan "Player":
   - Klik dropdown Tag
   - Pilih **Add Tag...**
   - Klik tombol **+** (tambah tag baru)
   - Ketik: "Player" (huruf P besar, huruf lain kecil)
   - Klik Save
   - Kembali ke Inspector Player, pilih Tag "Player"

---

## BAGIAN 4: SETUP SAMPAH (TRASH)

### Langkah 4.1: Buat Objek Sampah
1. Klik kanan di Hierarchy
2. Pilih: **2D Object** → **Sprite** (atau sesuai jenis objek Anda)
3. Rename menjadi: **Sampah_Plastik** (atau nama lain)
4. Pilih sprite/s Gambar untuk sampah (jika ada)

### Langkah 4.2: Tambahkan Rigidbody2D
1. Klik **Sampah_Plastik** di Hierarchy
2. Di Inspector, klik **Add Component**
3. Cari dan klik: **Rigidbody 2D**
4. Di komponen Rigidbody2D yang muncul:
   - **Gravity Scale**: Ubah menjadi **0** (agar sampah tidak jatuh)
   - **Body Type**: Biarkan **Dynamic** (default)

### Langkah 4.3: Tambahkan Collider2D sebagai Trigger
1. Klik **Add Component** lagi
2. Cari dan klik: **Circle Collider 2D** (atau Box Collider 2D)
3. Di komponen Collider yang muncul:
   - Centang kotak **Is Trigger** ✓ (PENTING!)
   - Atur **Radius** sesuai ukuran sampah (misal: 0.5)

### Langkah 4.4: Tambahkan Script TrashCollectible
1. Klik **Add Component** lagi
2. Cari dan klik: **TrashCollectible**
3. Script sudah terpasang!

### Langkah 4.5: Atur Properti TrashCollectible
Di Inspector, di komponen **TrashCollectible (Script)**:
- **Trash Value**: 1 (poin yang didapat saat dikumpulkan)
- **Rotation Speed**: 2 (kecepatan putaran sampah)
- **Float Amplitude**: 0.2 (berapa tinggi sampah naik-turun)
- **Float Frequency**: 1 (seberapa cepat naik-turun)

### Langkah 4.6: Test dengan Membuat Banyak Sampah
1. Klik kanan **Sampah_Plastik** di Hierarchy
2. Pilih **Duplicate** (atau tekan Ctrl+D)
3. Pindahkan posisi sampah duplikat ke lokasi lain
4. Ulangi untuk membuat banyak sampah di scene

---

## BAGIAN 5: TESTING

### Langkah 5.1: Jalankan Game
1. Klik tombol **Play** (▶) di bagian atas Unity Editor
2. Gerakkan player mendekati salah satu sampah
3. Ketika player menyentuh sampah:
   - Sampah akan hilang (dihancurkan)
   - Poin bertambah di layar
   - Di Console akan muncul pesan: "Sampah berhasil dikumpulkan! +1 poin"

### Langkah 5.2: Cek Poin di GameManager
1. Saat game berjalan (Play Mode aktif)
2. Klik **GameManager** di Hierarchy
3. Lihat Inspector:
   - **Trash Points** akan bertambah setiap kali sampah dikumpulkan
   - **Trash Points Text** akan menampilkan "Poin Sampah: X"

---

## RINGKASAN YANG HARUS ADA DI SCENE:

```
Hierarchy:
├── GameManager (GameObject)
│   └── GameManager (Script)
│       └── Trash Points Text: [Terhubung ke Text UI]
│
├── Canvas
│   └── TrashPointsText (Text)
│
├── Player (sudah ada)
│   └── Tag: Player
│
├── Sampah_Plastik (dan sampah lainnya)
    ├── Rigidbody2D (Gravity Scale: 0)
    ├── Circle Collider 2D (Is Trigger: ✓)
    └── TrashCollectible (Script)
```

---

## TROUBLESHOOTING (Masalah Umum):

### ❌ Masalah: Sampah tidak hilang saat disentuh
**Penyebab & Solusi:**
1. Player tidak punya Tag "Player" → Set tag Player
2. Collider bukan Trigger → Centang "Is Trigger" pada Collider sampah
3. Tidak ada Rigidbody2D → Tambahkan Rigidbody2D ke sampah

### ❌ Masalah: Poin tidak bertambah
**Penyebab & Solusi:**
1. GameManager tidak ada → Buat GameObject GameManager
2. Text UI belum dihubungkan → Drag Text ke field Trash Points Text
3. Script TrashCollectible error → Cek Console untuk error message

### ❌ Masalah: Error "GameManager tidak ditemukan"
**Penyebab & Solusi:**
- GameManager belum dibuat → Buat GameObject kosong, tambahkan script GameManager

---

## TIPS TAMBAHAN:

### Membuat Berbagai Jenis Sampah dengan Poin Berbeda:
1. **Sampah Plastik**: Trash Value = 1
2. **Sampah Besi**: Trash Value = 3
3. **Sampah Elektronik**: Trash Value = 5
4. **Sampah Beracun**: Trash Value = 10

Cukup duplikat objek sampah dan ubah nilai Trash Value!

### Menambah Efek Visual (Opsional):
- Tambahkan Particle System untuk efek saat sampah dikumpulkan
- Tambahkan sound effect (Audio Source) di TrashCollectible
- Ubah warna text UI saat poin bertambah

---

## BUTUH BANTUAN?

Jika masih ada yang tidak jelas:
1. Cek Console di Unity (Window → General → Console) untuk error messages
2. Pastikan semua langkah sudah diikuti dengan benar
3. Cek kembali Tag Player, Is Trigger, dan koneksi UI Text

Selamat mencoba! 🎮