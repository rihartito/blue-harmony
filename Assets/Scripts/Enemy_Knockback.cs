using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Knockback : MonoBehaviour
{

    private Rigidbody2D rb;
    private Enemy_Movement enemyMovement;
    private bool isKnockedback;

    [Header("Knockback Settings")]
    public float knockBackForce = 10f;
    public float stunTime = 0.5f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMovement = GetComponent<Enemy_Movement>();
    }

    public void KnockBack(Transform playerTransform, float force, float stunTime)
    {
        if (enemyMovement == null) return;

        enemyMovement.ChangeState(EnemyState.KnockBack);
        
        Vector2 direction = (transform.position - playerTransform.position).normalized;
        rb.velocity = direction * force;
        
        StartCoroutine(StunTimer(force, stunTime));
    }

    IEnumerator StunTimer(float knockBackForce, float stunTime)
    {
        // Wait for knockback duration (using stunTime, not knockBackForce!)
        yield return new WaitForSeconds(stunTime);
        rb.velocity = Vector2.zero;
        
        // Return to idle state
        if (enemyMovement != null)
        {
            enemyMovement.ChangeState(EnemyState.Idle);
        }
    }
}
