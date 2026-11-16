# CARA MENAMBAH BACKSOUND MUSIK
## Panduan Menambahkan Musik Latar di Game

---

## 🎵 TUJUAN:

Menambahkan musik latar (background music) yang berputar terus menerus saat game dimainkan.

### Fitur:
✅ Musik berputar otomatis saat game dimulai
✅ Musik loop (berulang tanpa henti)
✅ Bisa atur volume
✅ Bisa pause/resume musik

---

## 📋 YANG ANDA BUTUHKAN:

1. **File audio musik** (format: .mp3, .wav, .ogg)
   - Bisa download dari internet
   - Bisa buat sendiri
   - Bisa pakai musik bebas royalti

2. **AudioSource component** (sudah built-in Unity)

---

## 🚀 LANGKAH-LANGKAH:

### METODE 1: Cara Paling Mudah (Tanpa Script)

#### Langkah 1.1: Import Audio
```
1. Copy file musik (misal: "backsound.mp3")
2. Paste ke folder: Assets/Audio/
   (Jika belum ada folder Audio, buat folder baru)
```

#### Langkah 1.2: Atur Audio Settings
```
1. Klik file audio "backsound.mp3" di Project window
2. Lihat Inspector:
   
   AudioClip:
   ├── Load Type: Decompress on Load
   ├── Compression Format: Vorbis (untuk .mp3)
   ├── Quality: 100%
   └── [Klik Apply]
```

#### Langkah 1.3: Buat Audio Manager
```
1. Hierarchy → Klik Kanan → Create Empty
2. Nama: AudioManager
3. Add Component → Audio Source
```

#### Langkah 1.4: Atur Audio Source
```
Di komponen Audio Source:
┌──────────────────────────────────────┐
│ Audio Source                         │
│                                      │
│ Audio Clip: [Drag backsound.mp3]    │
│ Output: Mixer                        │
│ Mute: ☐                              │
│ Bypass Effects: ☐                    │
│ Bypass Listener Effects: ☐           │
│ Play On Awake: ☑ ← CENTANG!         │
│ Loop: ☑ ← CENTANG!                  │
│ Priority: 128                        │
│ Volume: 0.5 (50%)                   │
│ Pitch: 1                             │
│ Stereo Pan: 0                        │
│ Spatial Blend: 0 (2D sound)         │
│ Reverb Zone Mix: 1.0                 │
│ Doppler Level: 1                     │
│ Spread: 0                            │
│ Min Distance: 1.0                    │
│ Max Distance: 500                    │
└──────────────────────────────────────┘

PENTING:
☑ Play On Awake: Musik otomatis play saat game mulai
☑ Loop: Musik berulang terus menerus
Volume: 0.5 (50%) - atur sesuai keinginan
```

#### Langkah 1.5: Test
```
1. Klik PLAY (▶)
2. Musik akan otomatis berputar
3. Musik akan loop terus menerus
4. Klik STOP (■) untuk berhenti
```

**SELESAI!** Musik sudah berputar! ✓

---

### METODE 2: Dengan Script (Lebih Bisa Dikontrol)

#### Langkah 2.1: Buat Script AudioManager

Buat script baru: **AudioManager.cs**

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Background Music")]
    public AudioClip backgroundMusic;
    public float musicVolume = 0.5f;
    public bool playOnStart = true;
    public bool loopMusic = true;
    
    [Header("Sound Effects")]
    public AudioClip trashCollectSound;
    public AudioClip damageSound;
    public AudioClip buttonClickSound;
    
    private AudioSource audioSource;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Setup AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Atur properti
        audioSource.clip = backgroundMusic;
        audioSource.volume = musicVolume;
        audioSource.loop = loopMusic;
        
        // Play musik jika diaktifkan
        if (playOnStart && backgroundMusic != null)
        {
            PlayBackgroundMusic();
        }
    }
    
    // Method untuk play background music
    public void PlayBackgroundMusic()
    {
        if (audioSource != null && backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = loopMusic;
            audioSource.Play();
        }
    }
    
    // Method untuk pause musik
    public void PauseMusic()
    {
        if (audioSource != null)
        {
            audioSource.Pause();
        }
    }
    
    // Method untuk resume musik
    public void ResumeMusic()
    {
        if (audioSource != null)
        {
            audioSource.UnPause();
        }
    }
    
    // Method untuk stop musik
    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
    
    // Method untuk set volume
    public void SetVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume); // Clamp antara 0-1
        if (audioSource != null)
        {
            audioSource.volume = musicVolume;
        }
    }
    
    // Method untuk play sound effect
    public void PlaySoundEffect(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    
    // Method untuk play trash collect sound
    public void PlayTrashCollectSound()
    {
        PlaySoundEffect(trashCollectSound);
    }
    
    // Method untuk play damage sound
    public void PlayDamageSound()
    {
        PlaySoundEffect(damageSound);
    }
}
```

#### Langkah 2.2: Setup Audio Manager
```
1. Hierarchy → Klik Kanan → Create Empty
2. Nama: AudioManager
3. Add Component → AudioManager (Script)
4. Add Component → Audio Source (jika belum ada)

5. Atur di Inspector:
   AudioManager (Script):
   ├── Background Music: [Drag backsound.mp3]
   ├── Music Volume: 0.5
   ├── Play On Start: ☑
   ├── Loop Music: ☑
   ├── Trash Collect Sound: [Drag sound effect]
   ├── Damage Sound: [Drag sound effect]
   └── Button Click Sound: [Drag sound effect]
```

#### Langkah 2.3: Test
```
1. Klik PLAY
2. Musik akan otomatis berputar
3. Test method lain di Console:
   
   AudioManager.Instance.PauseMusic();
   AudioManager.Instance.ResumeMusic();
   AudioManager.Instance.SetVolume(0.3f);
```

---

## 🎮 MENAMBAH SOUND EFFECT:

### Sound Effect untuk Aksi Game:

#### 1. Sound Effect Kumpulkan Sampah

Edit **TrashCollectible.cs**:

```csharp
void CollectTrash()
{
    // Tambah poin ke GameManager
    if (gameManager != null)
    {
        gameManager.AddTrashPoints(trashValue);
    }
    
    // Play sound effect
    if (AudioManager.Instance != null)
    {
        AudioManager.Instance.PlayTrashCollectSound();
    }
    
    // Hancurkan objek sampah
    Destroy(gameObject);
    
    Debug.Log("Sampah berhasil dikumpulkan! +" + trashValue + " poin");
}
```

#### 2. Sound Effect Kena Damage

Edit **PlayerHealth.cs**:

```csharp
public void ChangeHealth(int amount)
{
    currentHealth += amount;
    
    // Clamp health to not go below 0
    if (currentHealth < 0)
    {
        currentHealth = 0;
    }
    
    // Play damage sound jika kena damage
    if (amount < 0 && AudioManager.Instance != null)
    {
        AudioManager.Instance.PlayDamageSound();
    }
    
    healthtextAnim.Play("TextUpdate");
    UpdateHealthUI();
    
    // Ensure health is set correctly
    if (currentHealth <= 0)
    {
        gameObject.SetActive(false);
    }
}
```

---

## 📁 STRUKTUR FOLDER AUDIO:

```
Assets/
├── Audio/
│   ├── Music/
│   │   ├── backsound_menu.mp3
│   │   ├── backsound_gameplay.mp3
│   │   └── backsound_boss.mp3
│   └── SFX/
│       ├── trash_collect.wav
│       ├── damage.wav
│       ├── button_click.wav
│       └── jump.wav
```

---

## 🎨 KONFIGURASI AUDIO:

### Audio Source Settings:

```
Play On Awake: ☑
  → Musik play otomatis saat game mulai

Loop: ☑
  → Musik berulang terus menerus

Volume: 0.0 - 1.0
  → 0.0 = diam
  → 0.5 = 50% volume
  → 1.0 = 100% volume (penuh)

Priority: 0 - 256
  → 0 = prioritas tertinggi
  → 128 = default
  → 256 = prioritas terendah

Spatial Blend: 0 - 1
  → 0 = 2D sound (tidak ada 3D effect)
  → 1 = 3D sound (ada efek jarak)
```

---

## 🔧 TROUBLESHOOTING:

### ❌ Musik Tidak Berputar

**Penyebab 1: Play On Awake tidak dicentang**
```
Solusi:
1. Klik AudioManager
2. Audio Source → Play On Awake: ☑
```

**Penyebab 2: Audio Clip belum di-assign**
```
Solusi:
1. Klik AudioManager
2. Audio Source → Audio Clip: [Drag file musik]
```

**Penyebab 3: Volume terlalu kecil**
```
Solusi:
1. Audio Source → Volume: 0.5 (atau lebih besar)
```

### ❌ Musik Terputus-Putus

**Penyebab:** Load Type salah

**Solusi:**
```
1. Klik file audio di Project window
2. Inspector → Load Type: Decompress on Load
3. Klik Apply
```

### ❌ Musik Tidak Loop

**Penyebab:** Loop tidak dicentang

**Solusi:**
```
1. Klik AudioManager
2. Audio Source → Loop: ☑
```

---

## 💡 TIPS LANJUTAN:

### 1. Multiple Music (Menu, Gameplay, Boss):

```csharp
public void PlayMenuMusic()
{
    audioSource.clip = menuMusic;
    audioSource.Play();
}

public void PlayGameplayMusic()
{
    audioSource.clip = gameplayMusic;
    audioSource.Play();
}

public void PlayBossMusic()
{
    audioSource.clip = bossMusic;
    audioSource.Play();
}
```

### 2. Fade In/Fade Out:

```csharp
public IEnumerator FadeOut(float duration)
{
    float startVolume = audioSource.volume;
    while (audioSource.volume > 0)
    {
        audioSource.volume -= startVolume * Time.deltaTime / duration;
        yield return null;
    }
    audioSource.Stop();
    audioSource.volume = startVolume;
}

public IEnumerator FadeIn(float duration)
{
    audioSource.volume = 0;
    audioSource.Play();
    float targetVolume = musicVolume;
    while (audioSource.volume < targetVolume)
    {
        audioSource.volume += targetVolume * Time.deltaTime / duration;
        yield return null;
    }
}
```

### 3. Music Settings di Menu:

```csharp
// Slider untuk volume
public void OnVolumeChanged(float volume)
{
    AudioManager.Instance.SetVolume(volume);
}

// Toggle untuk mute
public void OnMuteToggled(bool isMuted)
{
    AudioManager.Instance.SetVolume(isMuted ? 0 : previousVolume);
}
```

---

## 📝 RINGKASAN:

### Yang Perlu Diingat:

1. ✅ **Import audio** ke folder Assets/Audio/
2. ✅ **Buat AudioManager** GameObject
3. ✅ **Add Component Audio Source**
4. ✅ **Drag audio clip** ke Audio Source
5. ✅ **Centang Play On Awake** untuk auto-play
6. ✅ **Centang Loop** untuk musik berulang
7. ✅ **Atur Volume** sesuai keinginan

### Quick Setup (1 Menit):
```
1. Drag file musik ke folder Assets/Audio/Music/
2. Hierarchy → Create Empty → Nama: AudioManager
3. Add Component → Audio Source
4. Drag musik ke Audio Clip
5. Centang: Play On Awake + Loop
6. Atur Volume: 0.5
7. SELESAI!
```

---

## 🎯 CONTOH IMPLEMENTASI:

### Game dengan 3 Musik:

```
AudioManager:
├── Background Music (AudioClip)
│   ├── Menu Music: menu_background.mp3
│   ├── Gameplay Music: gameplay_background.mp3
│   └── Boss Music: boss_battle.mp3
├── Volume: 0.5
├── Play On Start: ☑
└── Loop: ☑

Cara pakai:
- Di menu: PlayMenuMusic()
- Saat gameplay: PlayGameplayMusic()
- Saat boss fight: PlayBossMusic()
```

---

## 🚀 NEXT STEPS:

Setelah menambahkan backsound:
1. **Tambah sound effect** untuk aksi (kumpul sampah, kena damage, dll)
2. **Buat audio mixer** untuk kontrol yang lebih advanced
3. **Tambah settings menu** untuk atur volume
4. **Tambah fade in/out** saat ganti musik
5. **Tambah 3D audio** untuk efek suara berdasarkan posisi

---

**SELAMAT!** Game Anda sekarang sudah ada backsound musik yang menyenangkan!

**Happy Gaming!** 🎮🎵