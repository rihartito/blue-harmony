using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Boss Phase Settings")]
    public int currentPhase = 1;
    
    [Header("Component References")]
    [Tooltip("Referensi ke Enemy_Health (akan diisi otomatis jika kosong)")]
    [SerializeField] private Enemy_Health health;
    
    [Tooltip("Referensi ke Enemy_Movement (akan diisi otomatis jika kosong)")]
    [SerializeField] private Enemy_Movement movement;
    
    [Tooltip("Referensi ke Enemy_Combat (akan diisi otomatis jika kosong)")]
    [SerializeField] private Enemy_Combat combat;

    void Start()
    {
        // Validasi references otomatis - gunakan GetComponent untuk menghindari circular serialization
        if (health == null) 
        {
            health = GetComponent<Enemy_Health>();
            if (health == null)
                Debug.LogWarning("BossAI: Enemy_Health component tidak ditemukan!", this);
        }
        
        if (movement == null) 
        {
            movement = GetComponent<Enemy_Movement>();
            if (movement == null)
                Debug.LogWarning("BossAI: Enemy_Movement component tidak ditemukan!", this);
        }
        
        if (combat == null) 
        {
            combat = GetComponent<Enemy_Combat>();
            if (combat == null)
                Debug.LogWarning("BossAI: Enemy_Combat component tidak ditemukan!", this);
        }
    }

    void Update()
    {
        CheckPhase();
    }

    void CheckPhase()
    {
        if (health == null) return;

        float healthPercent = (float)health.currentHealth / health.maxHealth;

        if (healthPercent <= 0.25f && currentPhase != 3)
        {
            EnterPhase3();
        }
        else if (healthPercent <= 0.5f && currentPhase != 2)
        {
            EnterPhase2();
        }
    }

    void EnterPhase2()
    {
        currentPhase = 2;
        movement.speed = 2.5f;       // Lebih cepat
        movement.attackCooldown = 1f; // Serang lebih cepat
        Debug.Log("Boss entered Phase 2!");
    }

    void EnterPhase3()
    {
        currentPhase = 3;
        movement.speed = 3f;          // Paling cepat
        combat.damage = 5;            // Damage x2
        movement.attackCooldown = 0.8f; // Serangan sangat cepat
        Debug.Log("Boss ENRAGED! Phase 3!");
    }
}