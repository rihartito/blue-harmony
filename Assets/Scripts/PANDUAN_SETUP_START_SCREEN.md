# PANDUAN SETUP START SCREEN

Panduan lengkap untuk membuat layar awal (start screen) dengan tombol MULAI sebelum masuk ke Level 1.

## 📋 Daftar Isi
1. [Buat Scene Baru](#1-buat-scene-baru)
2. [Setup Canvas dan UI](#2-setup-canvas-dan-ui)
3. [Tambahkan Background/Sprite](#3-tambahkan-backgroundsprite)
4. [Buat Tombol MULAI dengan Sprite](#4-buat-tombol-mulai-dengan-sprite)
5. [Tambahkan Deskripsi Game](#5-tambahkan-deskripsi-game)
6. [Setup StartScreen Component](#6-setup-startscreen-component)
7. [Konfigurasi Build Settings](#7-konfigurasi-build-settings)
8. [Testing](#8-testing)

---

## 1. Buat Scene Baru

### Langkah-langkah:
1. Di Unity Editor, klik **File → New Scene**
2. Simpan scene dengan nama: **StartScreen**
   - Path: `Assets/Scenes/StartScreen.unity`
3. Simpan scene ini terlebih dahulu sebelum melanjutkan

---

## 2. Setup Canvas dan UI

### Langkah-langkah:
1. Klik kanan di Hierarchy → **UI → Canvas**
   - Jika muncul prompt tentang EventSystem, klik **Yes**
2. Pilih Canvas di Hierarchy, di Inspector:
   - **Render Mode**: Ubah ke **Screen Space - Overlay**
   - **UI Scale Mode**: Scale With Screen Size
   - **Reference Resolution**: 1920 x 1080 (atau sesuai kebutuhan)
3. Klik kanan di Canvas → **UI → Panel** (untuk background)
   - Rename menjadi **BackgroundPanel**
   - Di Rect Transform, set Anchor ke **stretch-stretch** (full screen)
   - Di Image component, ubah Color menjadi hitam atau sesuai keinginan

---

## 3. Tambahkan Background/Sprite

### Opsi A: Background dengan Warna Solid
1. Pilih **BackgroundPanel**
2. Di component **Image**, atur **Color** sesuai keinginan
3. Atur **Alpha** jika ingin transparan

### Opsi B: Background dengan Sprite
1. Siapkan sprite background di folder `Assets/Sprites/`
2. Pilih **BackgroundPanel**
3. Di component **Image**:
   - **Source Image**: Pilih sprite background Anda
   - **Image Type**: Simple
   - **Preserve Aspect**: Centang jika ingin maintain aspect ratio

### Opsi C: Background dengan Tilemap (untuk game 2D)
1. Klik kanan di Hierarchy → **2D Object → Tilemap → Rectangular**
2. Buat Tilemap dan isi dengan tile sesuai desain Anda

---

## 4. Buat Tombol MULAI dengan Sprite

### Langkah-langkah:

#### A. Siapkan Sprite Tombol
1. Siapkan 2 sprite untuk tombol:
   - **Normal state** (tombol biasa)
   - **Hover/Highlight state** (tombol saat mouse di atas)
   - Simpan di `Assets/Sprites/` (misal: `Button_Mulai_Normal.png`, `Button_Mulai_Hover.png`)

#### B. Buat Tombol dengan Image

**Catatan**: Di Unity versi baru, opsi "Button - Image" mungkin tidak tersedia. Gunakan salah satu cara berikut:

**Cara 1: Button - TextMeshPro (Recommended)**
1. Klik kanan di Canvas → **UI → Button - TextMeshPro**
   - Rename menjadi **MulaiButton**
2. Di Hierarchy, expand **MulaiButton** dan hapus/hide child **Text (TMP)**
3. Pilih **MulaiButton**, di Inspector:
   - Klik **Add Component** → tambahkan **Image** component
   - **Rect Transform**:
     - Atur posisi di tengah bawah atau sesuai desain
     - Size: 300 x 100 (atau sesuai ukuran sprite)
   - **Image (Button)**:
     - **Source Image**: Pilih sprite tombol normal
     - **Preserve Aspect**: Centang
   - **Button** component:
     - **Transition**: Ubah ke **Sprite Swap**
     - **Highlighted Sprite**: Pilih sprite hover/highlight
     - **Pressed Sprite**: Pilih sprite pressed (jika ada)
     - **Navigation**: None (jika tidak pakai keyboard)

**Cara 2: Manual dari Image**
1. Klik kanan di Canvas → **UI → Image**
   - Rename menjadi **MulaiButton**
2. Pilih **MulaiButton**, klik **Add Component**
3. Cari dan tambahkan **Button** component
4. Di Inspector:
   - **Rect Transform**:
     - Atur posisi di tengah bawah atau sesuai desain
     - Size: 300 x 100 (atau sesuai ukuran sprite)
   - **Image**:
     - **Source Image**: Pilih sprite tombol normal
     - **Preserve Aspect**: Centang
   - **Button** component:
     - **Transition**: Ubah ke **Sprite Swap**
     - **Highlighted Sprite**: Pilih sprite hover/highlight
     - **Pressed Sprite**: Pilih sprite pressed (jika ada)
     - **Navigation**: None (jika tidak pakai keyboard)

#### C. Tambahkan Text pada Tombol (Opsional)
1. Klik kanan di **MulaiButton** → **UI → Text - TextMeshPro**
   - Rename menjadi **MulaiText**
2. Pilih **MulaiText**, di Inspector:
   - **Rect Transform**:
     - Anchor: Middle-Center
     - Offset: 0, 0
   - **TextMeshPro - Text**:
     - **Text**: "MULAI"
     - **Font Size**: 36 (atau sesuai kebutuhan)
     - **Color**: Putih atau sesuai desain
     - **Alignment**: Center
     - **Font Style**: Bold (jika diinginkan)

---

## 5. Tambahkan Deskripsi Game

### Langkah-langkah:
1. Klik kanan di Canvas → **UI → Text - TextMeshPro**
   - Rename menjadi **GameDescriptionText**
2. Pilih **GameDescriptionText**, di Inspector:
   - **Rect Transform**:
     - Atur posisi di tengah atas atau sesuai desain
     - Size: 800 x 300 (atau sesuai kebutuhan)
     - Anchor: Middle-Center
   - **TextMeshPro - Text**:
     - **Text**: (akan diisi otomatis oleh script)
     - **Font Size**: 24
     - **Color**: Putih atau sesuai desain
     - **Alignment**: Center
     - **Font Style**: Regular

---

## 6. Setup StartScreen Component

### Langkah-langkah:
1. Buat GameObject baru di Hierarchy:
   - Klik kanan → **Create Empty**
   - Rename menjadi **StartScreenManager**
2. Pilih **StartScreenManager**, klik **Add Component**
3. Cari dan tambahkan script **StartScreen**
4. Di component **StartScreen**, isi field-field berikut:

#### Scene Settings:
- **Scene To Load**: "Level1" (atau nama scene yang ingin dimuat)

#### UI References:
- **Mulai Button**: Drag **MulaiButton** dari Hierarchy ke field ini
- **Game Description Text**: Drag **GameDescriptionText** dari Hierarchy ke field ini

#### Game Description:
- **Game Description**: 
  ```
  Selamat datang di Eco Warrior!
  
  Kumpulkan sampah untuk melindungi lingkungan!
  Kalahkan musuh dan jadilah pejuang lingkungan yang sejati.
  
  Tekan MULAI untuk memulai petualangan!
  ```
  
  **Catatan**: Deskripsi ini akan otomatis ditampilkan di GameDescriptionText saat scene dimulai. Anda tidak perlu mengisi text manual di TextMeshPro component.

#### Optional Settings:
- **Play Click Sound**: True (jika ada AudioManager)
- **Scene Load Delay**: 0.5 (detik)

---

## 7. Konfigurasi Build Settings

### Langkah-langkah:
1. Buka **File → Build Settings**
2. Klik **Add Open Scene** untuk menambahkan:
   - **StartScreen.unity** (pastikan scene ini terbuka)
   - **Level1.unity**
   - **Level2.unity** (jika ada)
3. Urutkan scene dengan drag-and-drop:
   - **Index 0**: StartScreen.unity
   - **Index 1**: Level1.unity
   - **Index 2**: Level2.unity
4. Pastikan **StartScreen.unity** ada di posisi pertama (index 0)

---

## 8. Testing

### Langkah-langkah:
1. Klik **Play** di Unity Editor
2. Scene **StartScreen** akan dimuat pertama kali
3. Pastikan:
   - ✅ Background/sprite terlihat dengan benar
   - ✅ Tombol MULAI terlihat dengan sprite
   - ✅ Deskripsi game terlihat di layar
   - ✅ Saat hover tombol, sprite berubah (jika diatur)
   - ✅ Saat klik MULAI, scene Level1 dimuat setelah delay

### Troubleshooting:

#### Tombol tidak bisa diklik:
- Pastikan Canvas memiliki **Graphic Raycaster** component
- Pastikan tidak ada UI element yang menutupi tombol
- Cek **Sort Order** Canvas (harus lebih tinggi dari element lain)

#### Scene tidak loading:
- Pastikan nama scene di **Scene To Load** sesuai persis dengan nama file scene
- Cek Build Settings, pastikan scene ada di list
- Lihat Console untuk error message

#### Text tidak muncul:
- Pastikan TextMeshPro sudah di-import (jika muncul prompt, klik Import)
- Cek posisi Rect Transform, pastikan tidak di luar layar
- Cek warna text, pastikan tidak transparan

#### Sprite tidak muncul:
- Pastikan sprite sudah di-import ke Unity
- Cek **Sprite Mode** di Texture Import Settings (harus Single atau Multiple)
- Pastikan **Mesh Type** sesuai (Full Rect untuk UI)

---

## 🎨 Tips Desain

### Tata Letak yang Disarankan:
```
┌─────────────────────────────────────┐
│                                     │
│         [JUDUL GAME]                │
│                                     │
│    ┌─────────────────────────┐      │
│    │                         │      │
│    │   Deskripsi Game        │      │
│    │                         │      │
│    │   - Poin 1              │      │
│    │   - Poin 2              │      │
│    │   - Poin 3              │      │
│    │                         │      │
│    └─────────────────────────┘      │
│                                     │
│         [  TOMBOL MULAI  ]          │
│                                     │
│                                     │
└─────────────────────────────────────┘
```

### Warna yang Disarankan:
- **Background**: Hijau muda (#90EE90) atau gradasi alam
- **Text**: Putih atau Coklat tua (#4A3728)
- **Tombol**: Hijau tua (#228B22) dengan hover lebih terang
- **Aksen**: Kuning (#FFD700) untuk highlight

### Animasi yang Bisa Ditambahkan:
1. **Fade In**: Animasi fade in saat scene dimuat
2. **Button Hover**: Scale up sedikit saat hover
3. **Floating Text**: Deskripsi game bergerak naik-turun
4. **Particle Effect**: Efek daun/daun di background

---

## 📝 Catatan Penting

1. **Scene Build Order**: StartScreen harus di index 0 agar menjadi scene pertama
2. **GameManager**: Script GameManager akan tetap ada saat pindah scene (DontDestroyOnLoad)
3. **AudioManager**: Jika ada AudioManager, pastikan juga DontDestroyOnLoad atau ada di setiap scene
4. **Player Prefab**: Player hanya akan ada di Level1, tidak di StartScreen
5. **EventSystem**: Jangan hapus EventSystem yang otomatis dibuat saat buat Canvas

---

## 🚀 Next Steps

Setelah start screen selesai, Anda bisa menambahkan:
- Main menu dengan pilihan (New Game, Continue, Settings, Exit)
- Animasi transisi antar scene
- Background music untuk start screen
- Credits screen
- Settings menu (volume, controls, dll)

---

## ❓ Bantuan

Jika mengalami masalah:
1. Cek Console untuk error message (Window → General → Console)
2. Pastikan semua component sudah di-assign dengan benar
3. Cek Build Settings untuk memastikan scene terdaftar
4. Test dengan Play Mode di Unity Editor

**Happy Developing! 🎮**