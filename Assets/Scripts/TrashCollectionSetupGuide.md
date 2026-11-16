# Panduan Setup Sistem Koleksi Sampah

## Langkah-langkah Implementasi di Unity Editor:

### 1. Setup Player Tag
- Di Unity Editor, pilih objek Player
- Di Inspector, klik pada dropdown **Tag**
- Pilih **Player** (jika belum ada, klik Add Tag dan buat tag baru bernama "Player")

### 2. Setup Objek Sampah (Trash)
Untuk setiap objek sampah yang ingin bisa dikumpulkan:

#### a. Tambahkan Komponen yang Diperlukan:
1. Pilih objek sampah di Hierarchy
2. Di Inspector, klik **Add Component**
3. Tambahkan komponen **Rigidbody2D**:
   - Set **Gravity Scale** menjadi **0** (sampah tidak jatuh)
   - Set **Body Type** menjadi **Kinematic** (opsional, untuk kontrol lebih)
4. Tambahkan komponen **Circle Collider 2D** (atau Collider 2D lain):
   - Centang **Is Trigger** ✓
   - Atur **Radius** sesuai ukuran sampah
5. Tambahkan script **TrashCollectible** (sudah dibuat)

#### b. Atur Properti TrashCollectible:
- **Trash Value**: Nilai poin yang diberikan (default: 1)
- **Rotation Speed**: Kecepatan rotasi visual (default: 2)
- **Float Amplitude**: Ketinggian animasi naik-turun (default: 0.2)
- **Float Frequency**: Kecepatan animasi naik-turun (default: 1)

#### c. Set Layer (Opsional):
- Set layer sampah ke layer yang sesuai untuk organisasi

### 3. Setup GameManager
1. Buat GameObject kosong di Hierarchy, namakan **GameManager**
2. Tambahkan script **GameManager** ke GameObject tersebut
3. Di Inspector GameManager:
   - **Trash Points Text**: Drag dan drop UI Text element yang akan menampilkan poin sampah

### 4. Setup UI untuk Menampilkan Poin
1. Di Hierarchy, klik kanan → **UI** → **Text - TextMeshPro** (jika menggunakan TextMeshPro) atau **UI** → **Text**
2. Atur posisi text di pojok layar (misal: pojok kiri atas)
3. Atur ukuran font, warna, dan style sesuai keinginan
4. Drag Text element ini ke field **Trash Points Text** di GameManager

### 5. Testing
1. Jalankan game (Play Mode)
2. Gerakkan player mendekati sampah
3. Pastikan player memiliki tag "Player"
4. Ketika player menyentuh sampah, sampah akan hilang dan poin bertambah
5. Cek Console untuk melihat log "Sampah berhasil dikumpulkan!"

## Catatan Penting:

### Pastikan:
- ✅ Player memiliki Tag "Player"
- ✅ Sampah memiliki Collider2D dengan **Is Trigger** diaktifkan
- ✅ Sampah memiliki Rigidbody2D
- ✅ GameManager ada di scene
- ✅ UI Text sudah diassign di GameManager

### Troubleshooting:
- **Sampah tidak bisa dikumpulkan**: 
  - Cek apakah player memiliki tag "Player"
  - Cek apakah Collider2D pada sampah adalah Trigger
  - Cek apakah ada Rigidbody2D pada sampah
  
- **Poin tidak bertambah**:
  - Cek apakah GameManager ada di scene
  - Cek apakah UI Text sudah diassign di GameManager
  - Lihat Console untuk error messages

- **Error "GameManager tidak ditemukan"**:
  - Pastikan GameManager ada di scene
  - Pastikan script GameManager.cs sudah ditambahkan ke GameObject

## Contoh Konfigurasi Sampah:

```
GameObject: Sampah_Plastik
├── Transform (Position: x:5, y:3, z:0)
├── Sprite Renderer (Sprite: sprite_sampah)
├── Rigidbody2D
│   ├── Gravity Scale: 0
│   └── Body Type: Kinematic
├── Circle Collider 2D
│   ├── Is Trigger: ✓
│   └── Radius: 0.5
└── TrashCollectible (Script)
    ├── Trash Value: 1
    ├── Rotation Speed: 2
    ├── Float Amplitude: 0.2
    └── Float Frequency: 1
```

## Menambah Variasi Sampah:

Untuk membuat sampah dengan nilai berbeda:
- Sampah Plastik: Trash Value = 1
- Sampah Besi: Trash Value = 3
- Sampah Elektronik: Trash Value = 5

Cukup duplikasi objek sampah dan ubah nilai Trash Value sesuai jenis sampah!