
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    public AudioClip runningSound;
    public AudioClip attackSound;
    public AudioClip deathSound; // Sound effect saat player mati (game over)
    
    private AudioSource audioSource;
    private AudioSource sfxSource;
    private AudioSource runningSource;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoadedPlayMusic;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Setup AudioSource untuk music
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Setup AudioSource khusus untuk SFX (biar tidak terpengaruh StopMusic dll)
        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length > 1)
        {
            sfxSource = sources[1];
        }
        else
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        sfxSource.playOnAwake = false;
        
        // Setup AudioSource khusus untuk running sound (looping)
        if (sources.Length > 2)
        {
            runningSource = sources[2];
        }
        else
        {
            runningSource = gameObject.AddComponent<AudioSource>();
        }
        runningSource.playOnAwake = false;
        runningSource.loop = true;
        
        // Atur properti
        audioSource.clip = backgroundMusic;
        audioSource.volume = musicVolume;
        audioSource.loop = loopMusic;
        
        // Play musik jika diaktifkan (berjalan di scene manapun, looping terus antar scene)
        if (playOnStart && backgroundMusic != null)
        {
            PlayBackgroundMusic();
        }
    }
    
    // Method untuk play background music
    // Musik latar ikut diputar di dalam level (sebelumnya level berjalan tanpa musik)
    private void OnSceneLoadedPlayMusic(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (Instance != this) return;
        if (scene.name.StartsWith("Level")) PlayBackgroundMusic();
    }

    private void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoadedPlayMusic;
    }

    public void PlayBackgroundMusic()
    {
        if (audioSource != null && backgroundMusic != null)
        {
            // Jangan restart jika sudah play (biar looping terus antar scene)
            if (audioSource.isPlaying) return;
            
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
    
    // Method untuk play sound effect (tidak looping) - menggunakan SFX source terpisah
    public void PlaySoundEffect(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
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
    
    // Method untuk play running sound (one-shot, sekali panggil)
    public void PlayRunningSound()
    {
        PlaySoundEffect(runningSound);
    }
    
    // Method untuk play running sound secara looping (terus-menerus)
    public void PlayRunningSoundLoop()
    {
        if (runningSound != null && runningSource != null && !runningSource.isPlaying)
        {
            runningSource.clip = runningSound;
            runningSource.volume = 0.5f;
            runningSource.Play();
        }
    }
    
    // Method untuk stop running sound looping
    public void StopRunningSound()
    {
        if (runningSource != null && runningSource.isPlaying)
        {
            runningSource.Stop();
        }
    }
    
    // Cek apakah running sound sedang diputar
    public bool IsRunningSoundPlaying()
    {
        return runningSource != null && runningSource.isPlaying;
    }
    
    // Method untuk play attack sound
    public void PlayAttackSound()
    {
        PlaySoundEffect(attackSound);
    }
    
    // Method untuk play death sound (saat player mati / game over)
    // Jika deathSound belum di-assign, fallback ke damage sound
    public void PlayDeathSound()
    {
        if (deathSound != null)
        {
            PlaySoundEffect(deathSound);
        }
        else
        {
            // Fallback ke damage sound jika death sound belum di-set
            PlaySoundEffect(damageSound);
        }
    }
    
    // Method untuk stop semua sound effect
    public void StopAllSoundEffects()
    {
        if (sfxSource != null)
        {
            sfxSource.Stop();
        }
        if (runningSource != null)
        {
            runningSource.Stop();
        }
    }
    
    // Method untuk play sound effect by name (dipanggil dari StartScreen)
    public void PlaySFX(string soundName)
    {
        switch (soundName)
        {
            case "ButtonClick":
                PlaySoundEffect(buttonClickSound);
                break;
            case "TrashCollect":
                PlayTrashCollectSound();
                break;
            case "Damage":
                PlayDamageSound();
                break;
            case "Death":
                PlayDeathSound();
                break;
            default:
                Debug.LogWarning($"AudioManager: Sound effect '{soundName}' tidak ditemukan!");
                break;
        }
    }

}
