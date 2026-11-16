# PANDUAN SETUP TELEPORT DI LEVEL1

Panduan untuk membuat teleport yang hanya aktif setelah semua sampah diambil.

## 📋 Daftar Isi
1. [Buat Teleport GameObject](#1-buat-teleport-gameobject)
2. [Setup Teleport Component](#2-setup-teleport-component)
3. [Setup Visual](#3-setup-visual)
4. [Testing](#4-testing)
5. [Cara Kerja](#5-cara-kerja)

---

## 1. Buat Teleport GameObject

### Langkah-langkah:
1. Di Hierarchy, klik kanan → **Create Empty**
2. Rename menjadi **Teleport**
3. Pilih **Teleport**, di Inspector:
   - **Position**: Atur di lokasi yang diinginkan (misal: di ujung map)
   - **Scale**: Sesuaikan dengan ukuran yang diinginkan (misal: 2, 2, 1)

---

## 2. Setup Teleport Component

### Langkah-langkah:
1. Pilih **Teleport** GameObject
2. Klik **Add Component**
3. Cari dan tambahkan **Teleport** script
4. Di component **Teleport**, isi field-field:

#### Teleport Settings:
- **Scene To Load**: "Level2" (atau scene yang ingin dimuat)
- **Use Build Index**: Uncheck (gunakan nama scene)
- **Scene Build Index**: 2 (jika menggunakan build index)
- **Load Delay**: 0.5 (detik delay sebelum teleport)

#### Visual Feedback:
- **Show Active State**: ☑ (centang untuk menampilkan visual)
- **Active Color**: Hijau (0, 1, 0, 1) - warna saat teleport aktif
- **Inactive Color**: Merah (1, 0, 0, 1) - warna saat teleport belum aktif
- **Pulse Speed**: 2 (kecepatan pulse effect)

---

## 3. Setup Visual

### Opsi A: Dengan Sprite (Recommended)
1. Klik kanan di **Teleport** → **UI → Image** (atau 2D Object → Sprite)
2. Pilih sprite untuk teleport (misal: portal, door, dll)
3. Di component **Sprite Renderer**:
   - **Sprite**: [Drag sprite teleport]
   - **Color**: Akan diatur otomatis oleh script (hijau/merah)
4. Tambahkan **Collider2D**:
   - Klik **Add Component** → **Collider2D** → **Box Collider 2D** (atau Circle Collider 2D)
   - **Centang Is Trigger**: ☑
   - Atur ukuran collider sesuai sprite

### Opsi B: Tanpa Sprite (Hanya Trigger)
1. Tambahkan **Collider2D**:
   - Klik **Add Component** → **Collider2D** → **Box Collider 2D**
   - **Centang Is Trigger**: ☑
   - Atur ukuran collider sesuai area teleport
2. **Opsional**: Tambahkan **Sprite Renderer** untuk visual

### Opsi C: Setup Notification Text (Pesan di Layar)
1. Klik kanan di **Canvas** → **UI → Text - TextMeshPro**
   - Rename menjadi **TeleportNotification**
2. Pilih **TeleportNotification**, di Inspector:
   - **Rect Transform**:
     - Anchor: Middle-Center
     - Position: Atur di bagian bawah layar (misal: Y: -200)
     - Size: 600 x 100
   - **TextMeshPro - Text**:
     - **Font Size**: 36
     - **Color**: Kuning atau Putih
     - **Alignment**: Center
     - **Font Style**: Bold
3. **Aktifkan/Nonaktifkan** text:
   - Saat ini **DISABLE** (centang hilang) - akan diaktifkan otomatis oleh script
4. **Assign ke Teleport script**:
   - Pilih **Teleport** GameObject
   - Di component **Teleport**:
     - **Notification Text**: Drag **TeleportNotification** ke field ini
     - **Show Notification**: ☑
     - **Notification Duration**: 2 (detik)

---

## 4. Testing

### Langkah-langkah:
1. **Pastikan ada TrashCollectible di scene Level1**
2. **Test saat masih ada sampah:**
   - Klik Play
   - Masuk ke area teleport
   - Console akan menampilkan: "Teleport: Masih ada X sampah yang belum diambil!"
   - Player tidak bisa teleport
   - Teleport berwarna MERAH

3. **Test setelah semua sampah diambil:**
   - Kumpulkan semua sampah
   - Masuk ke area teleport
   - Console akan menampilkan: "Teleport: Teleport aktif! Memuat scene dalam 0.5 detik..."
   - Teleport berwarna HIJAU dan ber-pulse
   - Scene Level2 dimuat setelah delay

---

## 5. Cara Kerja

### Logic Teleport:

**Saat Player Masuk Area Teleport:**
```
OnTriggerEnter2D(other)
→ Cek apakah yang masuk adalah Player
→ Cek apakah teleport aktif (IsTeleportActive)
  → Hitung jumlah TrashCollectible di scene
  → Jika 0 = Aktif
  → Jika > 0 = Belum aktif
```

**Jika Teleport Belum Aktif:**
```
→ Tampilkan pesan: "Masih ada X sampah yang belum diambil!"
→ Player tidak bisa teleport
→ Teleport berwarna MERAH
```

**Jika Teleport Aktif:**
```
→ StartCoroutine(TeleportWithDelay)
→ Tunggu loadDelay detik
→ Load scene tujuan
→ Teleport berwarna HIJAU dan ber-pulse
```

### Visual Feedback:

**Teleport Belum Aktif:**
- Warna: MERAH
- Tidak ada pulse effect
- Player tidak bisa teleport

**Teleport Aktif:**
- Warna: HIJAU
- Ada pulse effect (alpha berubah-ubah)
- Player bisa teleport

---

## 🎨 Tips Desain

### Tata Letak:
```
Level1 Scene:
┌─────────────────────────────────────┐
│                                     │
│  [Player]                           │
│      ↓                              │
│   🗑️  🗑️  🗑️                        │
│                                     │
│   🗑️       🗑️       🗑️              │
│                                     │
│                              [🚪]   │
│                           TELEPORT   │
└─────────────────────────────────────┘
```

### Warna yang Disarankan:
- **Active (Hijau)**: #00FF00 (hijau terang)
- **Inactive (Merah)**: #FF0000 (merah)
- **Pulse Speed**: 2-3 (tidak terlalu cepat)

### Efek Visual Tambahan:
1. **Particle Effect**: Tambahkan particle di teleport saat aktif
2. **Light**: Tambahkan Point Light untuk efek glow
3. **Animation**: Animasi rotate/scale untuk portal

---

## ⚙️ Konfigurasi Lanjutan

### Multiple Teleport:
Jika ingin ada multiple teleport ke scene berbeda:
1. Buat beberapa Teleport GameObject
2. Set **Scene To Load** masing-masing
3. Set kondisi aktivasi masing-masing

### Teleport dengan Kunci:
Jika ingin teleport membutuhkan kunci (bukan cuma sampah):
```csharp
// Tambahkan di Teleport.cs
public bool requiresKey = false;
public string keyItemName = "Key";

private bool HasKey()
{
    // Cek apakah player punya key
    // Implementasi sesuai sistem inventory Anda
    return true; // atau false
}

private bool IsTeleportActive()
{
    int remainingTrash = CountRemainingTrash();
    bool allTrashCollected = remainingTrash == 0;
    bool hasKey = !requiresKey || HasKey();
    
    return allTrashCollected && hasKey;
}
```

### Teleport dengan Animasi:
```csharp
// Tambahkan di Teleport.cs
public Animator teleportAnimator;
public string activateTrigger = "Activate";

private void UpdateTeleportVisual()
{
    if (spriteRenderer != null && showActiveState)
    {
        if (IsTeleportActive())
        {
            spriteRenderer.color = activeColor;
            // Trigger animasi aktif
            if (teleportAnimator != null)
            {
                teleportAnimator.SetTrigger(activateTrigger);
            }
        }
        else
        {
            spriteRenderer.color = inactiveColor;
        }
    }
}
```

---

## 🐛 Troubleshooting

### ❌ Teleport tidak aktif meskipun semua sampah sudah diambil:
- Cek Console untuk error
- Pastikan semua TrashCollectible sudah dihancurkan (bukan cuma disembunyikan)
- Cek tag Player sudah benar

### ❌ Teleport langsung aktif di awal:
- Cek apakah ada TrashCollectible di scene
- Cek script TrashCollectible sudah ada `Destroy(gameObject)` saat dikumpul

### ❌ Visual tidak berubah:
- Pastikan **Show Active State** dicentang
- Pastikan Sprite Renderer ada di Teleport GameObject
- Cek warna active/inactive sudah diatur

### ❌ Player tidak bisa teleport:
- Pastikan Collider2D ada dan **Is Trigger** dicentang
- Pastikan Player punya tag "Player"
- Cek Console untuk pesan error

---

## 📝 Catatan Penting

1. **TrashCollectible harus dihancurkan** saat dikumpul (bukan cuma disembunyikan)
2. **Player harus punya tag "Player"** untuk bisa trigger teleport
3. **Teleport harus punya Collider2D** dengan Is Trigger dicentang
4. **Scene tujuan harus ada di Build Settings**

---

## 🚀 Next Steps

Setelah teleport bekerja:
1. Tambahkan **animasi transisi** saat teleport
2. Tambahkan **sound effect** saat teleport aktif
3. Tambahkan **particle effect** untuk portal
4. Tambahkan **UI prompt** "Press E to teleport"
5. Tambahkan **save system** untuk menyimpan progress

---

**Happy Developing! 🎮✨