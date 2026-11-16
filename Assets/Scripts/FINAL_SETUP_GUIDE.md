# FINAL SETUP GUIDE - Sistem Koleksi Sampah
## Integrasi dengan Health UI yang Sudah Ada

---

## 🎯 KONSEP UTAMA:

Sistem ini **TIDAK MEMBUAT UI BARU**. Sebaliknya, sistem ini **menggunakan Health UI yang sudah ada** di PlayerHealth untuk menampilkan poin sampah.

### Format Output (2 Baris, Rata Kiri):
```
HP: 100/100
SAMPAH: 5
```

### Yang Anda Butuhkan:
1. ✅ **PlayerHealth** (sudah ada di project Anda)
2. ✅ **Health Text** (sudah ada, menggunakan TMP_Text)
3. ✅ **GameManager** (baru dibuat, hanya untuk menyimpan poin)
4. ✅ **Sampah** (objek yang bisa dikumpulkan)

---

## 📋 YANG TIDAK PERLU ANDA LAKUKAN:

❌ **TIDAK PERLU** buat Canvas baru
❌ **TIDAK PERLU** buat Text baru untuk poin sampah
❌ **TIDAK PERLU** hubungkan Text ke GameManager
❌ **TIDAK PERLU** setup UI terpisah untuk poin

---

## ✅ YANG PERLU ANDA LAKUKAN:

### 1. Buat GameManager (HANYA INI YANG BARU)
```
Hierarchy → Klik Kanan → Create Empty
Nama: GameManager
Add Component → GameManager (Script)
```

**SELESAI!** GameManager tidak perlu di-setup apapun lagi.

### 2. Pastikan PlayerHealth Sudah Benar
```
1. Klik Player di Hierarchy
2. Cek PlayerHealth component:
   - Health Text: [Terisi dengan TMP_Text]
   - Show Trash Points: ☑ (centang)
3. Pastikan Current Health: 100
4. Pastikan Max Health: 100
```

### 3. Setup Player Tag
```
Klik Player → Tag → "Player"
```

### 4. Setup Sampah
```
1. Hierarchy → Klik Kanan → 2D Object → Sprite
2. Nama: Sampah
3. Add Component:
   - Rigidbody 2D (Gravity Scale: 0)
   - Circle Collider 2D (Is Trigger: ☑)
   - TrashCollectible (Script)
4. Duplikasi untuk membuat banyak sampah
```

### 5. Test
```
1. Klik PLAY (▶)
2. Lihat Health UI:
   - Harus menampilkan: "HP: 100/100 | Sampah: 0"
3. Gerakkan player ke sampah
4. Saat kumpulkan sampah:
   - Health UI update: "HP: 100/100 | Sampah: 1"
```

---

## 🎮 CARA KERJA SISTEM (SIMPLE):

```
┌──────────────────────────────────────────┐
│ 1. Player menyentuh Sampah               │
└───────────────┬──────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────┐
│ 2. TrashCollectible.AddTrashPoints(1)    │
└───────────────┬──────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────┐
│ 3. GameManager simpan poin: trashPoints=1 │
└───────────────┬──────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────┐
│ 4. GameManager panggil PlayerHealth      │
│    .UpdateTrashPointsDisplay(1)          │
└───────────────┬──────────────────────────┘
                │
                ▼
┌──────────────────────────────────────────┐
│ 5. PlayerHealth update text:             │
│    "HP: 100/100 | Sampah: 1"            │
└──────────────────────────────────────────┘
```

---

## 📊 CONTOH OUTPUT:

### Saat Game Dimulai:
```
HP: 100/100
SAMPAH: 0
```

### Setelah Kumpulkan 5 Sampah:
```
HP: 100/100
SAMPAH: 5
```

### Setelah Kena Damage 20:
```
HP: 80/100
SAMPAH: 5
```

### Setelah Kumpulkan 3 Sampah Lagi:
```
HP: 80/100
SAMPAH: 8
```

---

## 🔧 KONFIGURASI:

### Di PlayerHealth (Inspector):
```
PlayerHealth (Script)
├── Current Health: 100
├── Max Health: 100
├── Health Text: [TMP_Text component]
├── Healthtext Anim: [Animator component]
└── Show Trash Points: ☑ ← PENTING! Harus dicentang
```

### Di GameManager (Inspector):
```
GameManager (Script)
├── Trash Points: 0 (otomatis)
├── Trash Points Text: None (TIDAK PERLU DIISI)
└── Trash Points Text TMP: None (TIDAK PERLU DIISI)
```

**Catatan:** GameManager TIDAK memerlukan referensi UI Text karena menggunakan PlayerHealth UI.

---

## ✅ CHECKLIST:

### Setup:
- [ ] GameManager GameObject dibuat
- [ ] Script GameManager ditambahkan
- [ ] PlayerHealth ada dengan healthText
- [ ] PlayerHealth → Show Trash Points: ☑
- [ ] Player → Tag: "Player"
- [ ] Sampah dibuat dengan Rigidbody2D, Collider2D (Trigger), dan TrashCollectible

### Testing:
- [ ] Klik PLAY
- [ ] Health UI menampilkan 2 baris:
  - Baris 1: "HP: 100/100"
  - Baris 2: "SAMPAH: 0"
- [ ] Player bisa bergerak
- [ ] Dekati sampah
- [ ] Sampah hilang saat disentuh
- [ ] Health UI update: "SAMPAH: X"
- [ ] Tidak ada error di Console

---

## 🐛 TROUBLESHOOTING:

### ❌ Poin Sampah Tidak Muncul di Health UI

**Penyebab 1: showTrashPoints = false**
```
Solusi:
1. Klik Player
2. PlayerHealth → Show Trash Points: ☑ (centang)
```

**Penyebab 2: healthText belum diassign**
```
Solusi:
1. Klik Player
2. PlayerHealth → Health Text: [Drag TMP_Text ke sini]
```

**Penyebab 3: GameManager tidak ada**
```
Solusi:
1. Buat GameManager:
   - Hierarchy → Klik Kanan → Create Empty
   - Nama: GameManager
   - Add Component → GameManager
```

### ❌ Health UI Menampilkan "HP: 0/0"

**Penyebab:** currentHealth dan maxHealth belum diatur

**Solusi:**
```
1. Klik Player
2. PlayerHealth:
   - Current Health: 100
   - Max Health: 100
```

### ❌ Sampah Tidak Hilang

**Penyebab:** Player tidak punya Tag "Player"

**Solusi:**
```
1. Klik Player
2. Tag → "Player"
```

---

## 🎨 CUSTOMISASI:

### Ubah Format Text:

Di **PlayerHealth.cs**, method `UpdateTrashPointsDisplay()`:

```csharp
// Format default:
healthText.text = "HP: " + currentHealth + "/" + maxHealth + 
                  " | Sampah: " + trashPoints;

// Format dengan icon:
healthText.text = "❤️ HP: " + currentHealth + "/" + maxHealth + 
                  " | 🗑️ " + trashPoints;

// Format baris terpisah:
healthText.text = "HP: " + currentHealth + "/" + maxHealth + 
                  "\nSampah: " + trashPoints;

// Format pendek:
healthText.text = currentHealth + "/" + maxHealth + 
                  " | S: " + trashPoints;
```

### Matikan Integrasi:

Di **PlayerHealth** component:
```
Show Trash Points: ☐ (uncheck)
```

Health UI akan kembali menampilkan hanya HP saja.

---

## 📝 RINGKASAN SISTEM:

### Script yang Digunakan:
1. **TrashCollectible.cs** - Deteksi pengambilan sampah
2. **GameManager.cs** - Menyimpan poin sampah
3. **PlayerHealth.cs** - Menampilkan HP + Poin Sampah

### Alur Data:
```
TrashCollectible → GameManager → PlayerHealth → UI Text
     (deteksi)      (simpan poin)  (tampilkan)
```

### UI yang Digunakan:
- **HANYA** Health UI yang sudah ada di PlayerHealth
- **TIDAK** ada UI baru yang dibuat
- **TIDAK** ada tumpang tindih UI

---

## 🚀 FITUR YANG TERSEDIA:

✅ Player bisa mengumpulkan sampah
✅ Poin sampah tersimpan di GameManager
✅ Poin ditampilkan di Health UI (HP + Sampah)
✅ Poin tetap ada saat pindah scene (DontDestroyOnLoad)
✅ Bisa menambah/mengurangi/reset poin
✅ Animasi sampah (rotasi + naik-turun)
✅ Bisa membuat berbagai jenis sampah dengan poin berbeda

---

## 💡 TIPS:

1. **GameManager HANYA untuk menyimpan poin** - tidak untuk UI
2. **PlayerHealth yang menangani UI** - karena sudah ada Health UI
3. **Show Trash Points harus dicentang** - agar poin muncul di Health UI
4. **Tidak perlu setup UI di GameManager** - biarkan kosong

---

## 🎉 SELESAI!

Sistem koleksi sampah sudah terintegrasi dengan Health UI yang sudah ada. Tidak ada tumpang tindih UI karena GameManager tidak membuat UI baru, melainkan menggunakan PlayerHealth UI yang sudah ada.

**Happy Gaming!** 🎮