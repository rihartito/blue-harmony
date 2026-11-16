using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCollectible : MonoBehaviour
{
    public static event Action<int> TrashAdded;

    public int trashValue = 1; // Nilai poin yang diberikan saat dikumpulkan
    public float rotationSpeed = 2f; // Kecepatan rotasi visual
    public float floatAmplitude = 0.2f; // Amplitudo animasi naik-turun
    public float floatFrequency = 1f; // Frekuensi animasi naik-turun

    private Vector3 startPosition;

    private void OnEnable()
    {
        TrashAdded?.Invoke(trashValue);
    }

    void Start()
    {
        // Simpan posisi awal untuk animasi
        startPosition = transform.position;
    }

    void Update()
    {
        // Animasi rotasi dan naik-turun untuk visual yang menarik
        transform.Rotate(0, 0, rotationSpeed);
        transform.position = startPosition + new Vector3(0, Mathf.Sin(Time.time * floatFrequency) * floatAmplitude, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Cek apakah yang menyentuh adalah player
        if (other.CompareTag("Player"))
        {
            CollectTrash();
        }
    }

    void CollectTrash()
    {
        Debug.Log("TrashCollectible: CollectTrash called!");
        
        // Auto-create GameManager jika belum ada
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("TrashCollectible: GameManager not found, creating one...");
            GameObject gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();
        }
        
        // Tambah poin ke GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddTrashPoints(trashValue);
            Debug.Log("TrashCollectible: Added " + trashValue + " points");
        }
        else
        {
            Debug.LogWarning("TrashCollectible: GameManager.Instance is still NULL!");
        }
        
        // Play sound effect
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayTrashCollectSound();
        }

        // Hancurkan objek sampah
        Destroy(gameObject);
    }

    // Visualisasi trigger area di editor (opsional)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}