# FIX Kamera Bergoyang/Ayun di Level1

## Masalah
Kamera di scene Level1 menggunakan Cinemachine Virtual Camera yang menyebabkan efek "ayun" atau "bergoyang" saat player bergerak.

## Penyebab
Dari analisis file Level1.unity:
- Cinemachine Virtual Camera menggunakan **Framing Transposer**
- **Damping terlalu tinggi** (XDamping: 1, YDamping: 1)
- **Dead Zone terlalu kecil** (0.38) - kamera selalu berusaha menyesuaikan posisi
- **Soft Zone terlalu besar** (0.8) - membuat kamera terus-menerus bergerak

## Solusi

### Cara 1: Gunakan Cinemachine Confiner (Recommended)
1. Pilih GameObject **cm** (Cinemachine Virtual Camera) di Hierarchy
2. Di Inspector, tambahkan component **Cinemachine Confiner 2D**
3. Buat **Polygon Collider 2D** untuk membatasi area kamera
4. Drag collider ke field **Bounding Shape 2D** di Cinemachine Confiner

> **⚠️ TROUBLESHOOTING: Jika komponen "Cinemachine Confiner 2D" tidak muncul:**
> 
> **Penyebab:** Di Cinemachine versi 2.8.9 (yang terinstal di project ini), nama komponen yang benar adalah **"CinemachineConfiner"** (tanpa "2D" di belakangnya).
> 
> **Solusi:**
> 1. Pilih GameObject **cm** di Hierarchy
> 2. Klik **Add Component**
> 3. Ketik **"Confiner"** di search bar
> 4. Pilih **CinemachineConfiner** (bukan "Cinemachine Confiner 2D")
> 5. Setelah ditambahkan, di Inspector akan ada dropdown **"Mode"** — pilih **"2D"**
> 
> **Alternatif jika tetap tidak muncul:**
> - **Opsi A — Update Cinemachine:** Buka Window → Package Manager → pilih Cinemachine → klik Update ke versi 2.9.x atau 3.x (setelah update, "Cinemachine Confiner 2D" akan muncul)
> - **Opsi B — Pakai Hard Follow:** Ubah Body State menjadi "Hard Follow" (lihat Cara 2 di bawah) — paling cepat, tanpa perlu Confiner
> - **Opsi C — Pakai SimpleCameraFollow.cs:** Hapus/nonaktifkan cm, lalu pakai Main Camera dengan script SimpleCameraFollow yang sudah ada di project

### Cara 2: Ubah Body State menjadi "Hard Follow"
1. Pilih GameObject **cm** di Hierarchy
2. Di Inspector Cinemachine Virtual Camera:
   - **Body** → **Body State** → Pilih **Hard Follow** (bukan Framing Transposer)
   - Atau ubah **Damping** menjadi **0.1 - 0.3** (lebih kecil)

### Cara 3: Sesuaikan Dead Zone & Soft Zone
Pada Cinemachine Virtual Camera:
- **Dead Zone Width/Height**: Naikkan menjadi **0.5 - 0.7**
- **Soft Zone Width/Height**: Turunkan menjadi **0.3 - 0.5**
- **XDamping/YDamping**: Turunkan menjadi **0.1 - 0.2**

### Cara 4: Gunakan Script Kamera Sederhana
Ganti Cinemachine dengan script kamera sederhana:

```csharp
using UnityEngine;

public class SimpleCameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }
}
```

## Langkah-langkah Detail:

### Opsi Terbaik - Menggunakan Hard Follow:
1. Pilih GameObject **cm** di Hierarchy
2. Di Inspector, cari **CinemachineVirtualCamera**
3. Pada bagian **Body**, klik dropdown
4. Pilih **Hard Follow** atau **Framing Transposer**
5. Jika pakai Framing Transposer, ubah:
   - **XDamping**: 0.1
   - **YDamping**: 0.1
   - **Dead Zone Width**: 0.5
   - **Dead Zone Height**: 0.5
   - **Soft Zone Width**: 0.3
   - **Soft Zone Height**: 0.3

### Opsi Cepat - Nonaktifkan Cinemachine:
1. Pilih GameObject **cm** di Hierarchy
2. Di Inspector, uncheck **Cinemachine Virtual Camera** atau hapus GameObject ini
3. Gunakan Main Camera biasa dengan script follow sederhana

## Hasil yang Diharapkan
Setelah perubahan, kamera akan:
- Tidak lagi berayun/bergoyang
- Mengikuti player dengan halus
- Tidak terlalu sensitif terhadap gerakan kecil player