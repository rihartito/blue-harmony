# PANDUAN SETUP FITUR GAME OVER (PLAYER MATI)

## Daftar File yang Dimodifikasi/Dibuat

### File Baru:
- `GameOverManager.cs` — Script utama untuk Game Over screen (auto-create UI)

### File Dimodifikasi:
- `PlayerHealth.cs` — Handle kematian player, panggil GameOverManager
- `GameManager.cs` — Tambah game over state
- `AudioManager.cs` — Tambah death sound support

---

## CARA SETUP (ZERO SETUP! Tidak perlu apa-apa)

### ✅ TANPA SETUP MANUAL!
Fitur Game Over sekarang **otomatis bekerja** tanpa perlu menambahkan apa pun ke scene.
Saat player HP = 0, `GameOverManager` akan **auto-create** sendiri dan UI Game Over langsung muncul.

### Opsional: Kustomisasi via Inspector
Jika ingin kustomisasi, Anda bisa menambahkan `GameOverManager` ke scene manually:

1. Buka scene game → **Create Empty** → rename `GameOverManager`
2. **Add Component** → cari `GameOverManager` → tambahkan
3. Atur setting di Inspector (teks, warna, delay, dll)

### Langkah 2: Setup di Inspector (Opsional)

Di GameObject `GameOverManager`, Anda bisa atur:

| Field | Default | Keterangan |
|-------|---------|------------|
| `Main Menu Scene Name` | `StartScreen` | Nama scene menu utama |
| `Game Over Delay` | `0` detik | Delay sebelum UI muncul (0 = langsung) |
| `Game Over Text` | `GAME OVER` | Teks yang ditampilkan |
| `Retry Button Text` | `COBA LAGI` | Teks tombol retry |
| `Menu Button Text` | `MENU UTAMA` | Teks tombol menu |
| `Background Color` | Hitam (80% alpha) | Warna background |
| `Text Color` | Putih | Warna teks |
| `Game Over Font Size` | `72` | Ukuran font teks |
| `Button Font Size` | `36` | Ukuran font tombol |
| `Play Game Over Sound` | `true` | Mainkan sound saat game over |

### Langkah 3: Setup Death Sound (Opsional)

1. Buka GameObject dengan `AudioManager`
2. Di Inspector, cari field **Death Sound**
3. Drag audio clip (suara mati/game over) ke field tersebut
4. Jika tidak diisi, akan fallback ke damage sound

### Langkah 4: Setup Animasi Mati (Opsional)

Jika player Anda punya animasi mati:

1. Buka GameObject Player
2. Di `PlayerHealth` component, centang **Use Death Animation**
3. Pastikan Animator player punya trigger parameter bernama `Death`
4. Buat transisi di Animator Controller: Any State → Death animation (trigger: `Death`)

> Jika tidak ada animasi mati, biarkan **Use Death Animation** = false. Player hanya akan berhenti bergerak.

### Langkah 5: Test!

1. Play game
2. Biarkan musuh menyerang player sampai HP = 0
3. Game Over screen akan muncul otomatis
4. Klik **COBA LAGI** untuk restart level
5. Klik **MENU UTAMA** untuk kembali ke start screen

---

## CARA KERJA SISTEM

```
Player HP = 0
    ↓
PlayerHealth.ChangeHealth() → Die()
    ↓
    ├── Disable PlayerMovements (player tidak bisa gerak)
    ├── Disable player_combat (player tidak bisa serang)
    ├── Stop Rigidbody (player berhenti fisik)
    ├── Mainkan animasi mati (jika ada)
    ├── GameManager.OnPlayerDeath() → set isGameOver = true
    └── GameOverManager.ShowGameOver()
            ↓
            ├── Mainkan death sound
            ├── Stop semua SFX
            ├── (Delay 0 detik = langsung, atau tunggu jika diatur)
            ├── Pause game (Time.timeScale = 0)
            └── Tampilkan UI Game Over
                    ↓
                    ├── Tombol "COBA LAGI" → Reload scene + reset trash points
                    └── Tombol "MENU UTAMA" → Load StartScreen + reset trash points
```

---

## FITUR YANG DITAMBAHKAN

1. ✅ **Deteksi kematian** — Saat HP player = 0, player mati
2. ✅ **Disable kontrol player** — Player tidak bisa gerak/serang saat mati
3. ✅ **Game Over UI otomatis** — Tidak perlu setup manual di Editor
4. ✅ **Tombol COBA LAGI** — Restart level saat ini
5. ✅ **Tombol MENU UTAMA** — Kembali ke Start Screen
6. ✅ **Pause game** — Game ter-pause saat Game Over (Time.timeScale = 0)
7. ✅ **Death sound** — Sound effect saat player mati (opsional)
8. ✅ **Animasi mati** — Trigger animasi mati di Animator (opsional)
9. ✅ **Reset trash points** — Poin sampah di-reset saat retry/menu
10. ✅ **Anti double-trigger** — Mencegah Die() dipanggil berkali-kali

---

## TROUBLESHOOTING

### Problem: Game Over UI tidak muncul
**Solusi:** Pastikan ada GameObject dengan `GameOverManager` script di scene!

### Problem: Teks UI tidak terlihat
**Solusi:** Pastikan ada Canvas di scene. Jika tidak ada, GameOverManager akan membuat Canvas baru otomatis.

### Problem: Tombol tidak bisa diklik
**Solusi:** Game Over membuat Canvas overlay dan `GraphicRaycaster` sendiri. Pastikan scene memiliki `EventSystem`; jika belum ada, GameOverManager akan membuatnya otomatis.

### Problem: Game tetap paused setelah retry
**Solusi:** `Time.timeScale` di-reset ke 1 di `RetryLevel()` dan `BackToMainMenu()`. Jika masih bermasalah, cek console untuk error.

### Problem: Player masih bisa gerak setelah mati
**Solusi:** `PlayerMovements` dan `player_combat` di-disable saat mati. Pastikan tidak ada script lain yang meng-enable kembali.

---

## TIPS

- **Custom teks:** Ubah `Game Over Text` di Inspector (misal: "YAH KALAH!" atau "GAME SELESAI")
- **Custom warna:** Ubah `Background Color` dan `Text Color` untuk tema berbeda
- **Delay lebih lama:** Jika animasi mati panjang, naikkan `Game Over Delay` (misal: 2-3 detik)
- **Tanpa delay:** Set `Game Over Delay` = 0 untuk UI muncul langsung saat mati