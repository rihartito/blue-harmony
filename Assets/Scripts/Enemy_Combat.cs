using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    public int damage = 5;
    public Transform attackPoint;
    public float weaponRange = 1f;
    public float knockbackForce = 5f;
    public float stunTime = 0.5f;
    public LayerMask playerLayer;
 
  

    public void Attack()
    {
        if (attackPoint == null)
        {
            Debug.LogWarning("Attack point not assigned!");
            return;
        }

        // Validate layer mask
        if (playerLayer.value == 0)
        {
            Debug.LogWarning("Enemy_Combat: Player Layer tidak di-set! Silakan set Player Layer di Inspector.");
            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);
        
        foreach (Collider2D hit in hits)
        {
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
            PlayerMovements playerMovements = hit.GetComponent<PlayerMovements>();
            
            if (playerHealth != null)
            {
                playerHealth.ChangeHealth(-damage);
            }
            
            if (playerMovements != null)
            {
                playerMovements.KnockBack(transform, knockbackForce, stunTime);
            }
        }
        
        // Play attack sound (optional, jika ada)
        // if (AudioManager.Instance != null)
        // {
        //     AudioManager.Instance.PlaySoundEffect(enemyAttackSound);
        // }
    }
}
