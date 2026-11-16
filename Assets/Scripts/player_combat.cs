using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_combat : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform attackPoint;
    public float weaponRange = 2;
    public float knockBackForce = 10;
    public float knockbackTime=.15f;
    public float stunTime = .3f;
    public LayerMask enemyLayers;
    public int damage = 5;

    [NonSerialized] private Animator anim;
    public float cooldown = 2;
    [Tooltip("Waktu maksimum sebelum state serang di-reset jika event animasi tidak terpanggil.")]
    public float attackAnimationFailsafe = 1f;
    private float timer;
    private bool isAttacking;
    private Coroutine attackFailsafeRoutine;
    private int baseDamage;
    private Coroutine damageBoostRoutine;
    
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }

    public bool ApplyTemporaryDamageBoost(int amount, int maxDamage, float duration)
    {
        if (damage >= maxDamage)
        {
            return false;
        }

        if (damageBoostRoutine == null)
        {
            baseDamage = damage;
        }

        damage = Mathf.Min(damage + amount, maxDamage);
        if (damageBoostRoutine != null)
        {
            StopCoroutine(damageBoostRoutine);
        }

        damageBoostRoutine = StartCoroutine(RestoreDamageAfter(duration));
        return true;
    }

    private IEnumerator RestoreDamageAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        damage = baseDamage;
        damageBoostRoutine = null;
    }

    public void Attack()
    {
        if (timer <= 0 && !isAttacking)
        {
            isAttacking = true;
            if (anim != null)
            {
                anim.SetBool("isAttacking", true);
            }

            attackFailsafeRoutine = StartCoroutine(ResetAttackStateAfterFailsafe());
            
            // Play attack sound saat attack dimulai (tidak peduli ada musuh atau tidak)
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayAttackSound();
            }
            
            timer = cooldown;
        }
    }

    private IEnumerator ResetAttackStateAfterFailsafe()
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, attackAnimationFailsafe));

        isAttacking = false;
        if (anim != null)
        {
            anim.SetBool("isAttacking", false);
        }
        attackFailsafeRoutine = null;
    }

    public void DealDamage()
    {
        

        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, enemyLayers);

        if(enemies.Length > 0 && enemies[0] != null)
        {
            Enemy_Health enemyHealth = enemies[0].GetComponentInParent<Enemy_Health>();
            Enemy_Knockback enemyKnockback = enemies[0].GetComponentInParent<Enemy_Knockback>();
            
            if (enemyHealth != null)
            {
                enemyHealth.ChangeHealth(-damage);
                
                // Sound sudah diputar di Attack(), tidak perlu play lagi di sini
            }
            
            if (enemyKnockback != null)
            {
                enemyKnockback.KnockBack(transform, knockBackForce, stunTime);
            }
        }
    }

    public void FinishAttacking()
    {
        isAttacking = false;
        if (attackFailsafeRoutine != null)
        {
            StopCoroutine(attackFailsafeRoutine);
            attackFailsafeRoutine = null;
        }

        if (anim != null)
        {
            anim.SetBool("isAttacking", false);
        }
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
