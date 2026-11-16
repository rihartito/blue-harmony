# Riwayat Perubahan

Dokumen ini mencatat perubahan yang dibuat pada proyek Blue Harmony pada 16 November 2026.

## Perbaikan layar Game Over

**File:** [GameOverManager.cs](./Assets/Scripts/GameOverManager.cs)  
**Dokumentasi terkait:** [PANDUAN_SETUP_GAME_OVER.md](./Assets/Scripts/PANDUAN_SETUP_GAME_OVER.md)

Masalah: tombol pada layar Game Over tidak merespons klik.

Perubahan:

- Game Over menggunakan Canvas `Screen Space - Overlay` tersendiri, dengan prioritas sorting 3000 agar berada di atas UI lain.
- Canvas dilengkapi `GraphicRaycaster`.
- Manager memastikan scene memiliki `EventSystem` dan modul input.
- Petunjuk troubleshooting pada panduan Game Over diperbarui.

## Perbaikan state serangan pemain

**File:** [player_combat.cs](./Assets/Scripts/player_combat.cs)

Masalah: setelah serangan berulang atau terkena serangan musuh, state animasi serang berpotensi tertinggal aktif jika event animasi `FinishAttacking` tidak terpanggil. Gerakan pemain tetap berjalan karena ditangani oleh script terpisah.

Perubahan:

- `Animator` diambil saat `Awake`.
- Serangan yang sedang berlangsung tidak ditumpuk.
- Pengaman satu detik mereset state serang jika event animasi terlewat.
- Event `FinishAttacking` tetap mereset state lebih cepat dan menghentikan pengaman.

## Pengaturan repository

**File:** [.gitignore](./.gitignore)

- Mengabaikan folder Unity hasil generate seperti `Library`, `Temp`, `Logs`, `obj`, dan `UserSettings`.
- Mengabaikan build WebGL di `BuildWeb` serta arsip `BuildWeb.zip` dan `ujigame1_source.zip`, sesuai pilihan untuk mengunggah source saja.

Repository private: [rihartito/blue-harmony](https://github.com/rihartito/blue-harmony), branch `main`.

## Verifikasi

- Build melalui `dotnet build` belum berhasil dijalankan karena referensi .NET Framework 4.7.1 tidak tersedia di lingkungan kerja.
- Pengujian langsung di Unity setelah perubahan belum dilakukan.

## Catatan riwayat Git

Commit awal `b663691` berisi seluruh proyek setelah perbaikan di atas, bukan snapshot sebelum perbaikan. Karena itu, commit tersebut tidak menyediakan diff historis per fitur; dokumen ini menjadi catatan perubahan yang dapat dirujuk.
