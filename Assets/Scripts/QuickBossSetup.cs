using UnityEngine;

public class QuickBossSetup : MonoBehaviour
{
    [ContextMenu("Quick Setup Boss")]
    public void SetupBoss()
    {
        // Add Enemy_Health
        Enemy_Health health = GetComponent<Enemy_Health>();
        if (health == null) health = gameObject.AddComponent<Enemy_Health>();
        health.maxHealth = 500;
        health.currentHealth = 500;
        
        // Add Enemy_Knockback
        Enemy_Knockback knockback = GetComponent<Enemy_Knockback>();
        if (knockback == null) knockback = gameObject.AddComponent<Enemy_Knockback>();
        knockback.knockBackForce = 10;
        knockback.stunTime = 1;
        
        // Add BossAI
        BossAI bossAI = GetComponent<BossAI>();
        if (bossAI == null) bossAI = gameObject.AddComponent<BossAI>();
        
        Debug.Log("✅ Boss setup complete!");
    }
}
