using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{

    public float speed;
    public float attackRange = 2;
    public float attackCooldown = 2;
    private float attackCooldownTimer = 0f;

    [Header("Detection Settings")]
    public Transform detectionPoint;
    public float playerDetectionRange = 5f;
    public LayerMask playerLayer;

    [Header("Animation Parameters")]
    [Tooltip("Nama parameter Animator untuk state Idle. Biarkan kosong jika tidak digunakan.")]
    public string paramIdle = "isIdle";
    [Tooltip("Nama parameter Animator untuk state Chasing. Biarkan kosong jika tidak digunakan.")]
    public string paramChasing = "isChasing";
    [Tooltip("Nama parameter Animator untuk state Attacking. Biarkan kosong jika tidak digunakan.")]
    public string paramAttacking = "isAttacking";
    [Tooltip("Nama parameter Animator untuk state KnockBack. Biarkan kosong jika tidak digunakan.")]
    public string paramKnockback = "isKnockedback";

    // private bool isChasing;
    private int facingDirection = 1; // 1 for right, -1 for left
    public EnemyState enemyState;

    
    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;
    private Vector2 startPosition;

    // Start is called before the first frame update
    void Start()
    {
       
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").GetComponent<Transform>();
        startPosition = transform.position;
        ChangeState(EnemyState.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        if(enemyState != EnemyState.KnockBack)
        {
            CheckForPlayer();
            if(attackCooldownTimer > 0)
            {
                attackCooldownTimer -= Time.deltaTime;
            }

            if(enemyState == EnemyState.Chasing)
            {
                Chase();
            }
            else if(enemyState == EnemyState.Attacking)
            {
                rb.velocity = Vector2.zero;
                // Terus hadapkan wajah ke arah player selama menyerang
                FacePlayer();
            }
        }
        
    }

    void Chase()
    {
        if(player.position.x > transform.position.x && facingDirection == -1 ||
               player.position.x < transform.position.x && facingDirection == 1)
            {
                Flip();
            }


            Vector2 direction = (player.position - transform.position).normalized;
            rb.velocity = direction * speed;
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, playerDetectionRange, playerLayer);
        if(hits.Length > 0)
        {
            player = hits[0].transform;

            if(Vector2.Distance(transform.position, player.position) <= attackRange && attackCooldownTimer <= 0)
            {
                attackCooldownTimer = attackCooldown;
                ChangeState(EnemyState.Attacking);
                Attack();
            }
            else if(Vector2.Distance(transform.position, player.position) > attackRange && enemyState != EnemyState.Attacking)
            {
                ChangeState(EnemyState.Chasing);
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }
    }

    void Attack()
    {
        // Trigger attack animation and combat
        if (player != null)
        {
            Enemy_Combat enemyCombat = GetComponent<Enemy_Combat>();
            if (enemyCombat != null)
            {
                enemyCombat.Attack();
            }
        }
        
        Debug.Log("Enemy attacks!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if(player == null)
            {
               player = collision.transform;
            }
            ChangeState(EnemyState.Chasing);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            rb.velocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }
    }

    public void ChangeState(EnemyState newState)
    {
        // Reset all animation parameters
        ResetAnimationParameters();

        enemyState = newState;

        // Set new animation parameter
        if(enemyState == EnemyState.Idle)
            SetAnimatorBool(paramIdle, true);
        else if(enemyState == EnemyState.Chasing)
            SetAnimatorBool(paramChasing, true);
        else if(enemyState == EnemyState.Attacking)
        {
            SetAnimatorBool(paramAttacking, true);
            
            // Face the player when attacking
            FacePlayer();
        }
        else if(enemyState == EnemyState.KnockBack)
            SetAnimatorBool(paramKnockback, true);
    }

    // Flip enemy to face the player
    private void FacePlayer()
    {
        if (player == null) return;
        
        // If player is to the right and enemy facing left, flip
        if (player.position.x > transform.position.x && facingDirection == -1)
        {
            Flip();
        }
        // If player is to the left and enemy facing right, flip
        else if (player.position.x < transform.position.x && facingDirection == 1)
        {
            Flip();
        }
    }

    private void ResetAnimationParameters()
    {
        // Reset pake field yang bisa dikonfigurasi
        if (!string.IsNullOrEmpty(paramIdle))
            SetAnimatorBool(paramIdle, false);
        if (!string.IsNullOrEmpty(paramChasing))
            SetAnimatorBool(paramChasing, false);
        if (!string.IsNullOrEmpty(paramAttacking))
            SetAnimatorBool(paramAttacking, false);
        if (!string.IsNullOrEmpty(paramKnockback))
            SetAnimatorBool(paramKnockback, false);
    }

    private void SetAnimatorBool(string parameterName, bool value)
    {
        if (anim == null) return;
        
        // Check if parameter exists before setting
        if (HasParameter(parameterName))
        {
            anim.SetBool(parameterName, value);
        }
    }

    private bool HasParameter(string parameterName)
    {
        if (anim == null) return false;
        
        foreach (var param in anim.parameters)
        {
            if (param.name == parameterName)
                return true;
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if(detectionPoint == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(detectionPoint.position, playerDetectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectionPoint.position, attackRange);
    }
}

public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    KnockBack
}
