using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerMovements : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5;
    public int facingDirection = 1; // 1 = right, -1 = left
    
    [Header("Component References")]
    [NonSerialized] private Rigidbody2D rb;
    [NonSerialized] private Animator anim;
    
    [Header("Combat Settings")]
    public float stunTime;
    
    [Header("Combat Reference")]
    [Tooltip("Referensi ke player_combat (akan diisi otomatis jika kosong)")]
    [NonSerialized] private player_combat player_combat;

    private bool isKnockedback;
    private bool wasMovingLastFrame = false;
    private bool isRunningSoundPlaying = false;
    private float baseSpeed;
    private Coroutine speedBoostRoutine;
    
    private void Start()
    {
        // Find components at runtime
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
        if (player_combat == null)
        {
            player_combat = GetComponent<player_combat>();
            if (player_combat == null)
                Debug.LogWarning("PlayerMovements: player_combat component tidak ditemukan!", this);
        }
    }
    
    private void Update()
    {
        if(Input.GetButtonDown("Slash"))
        {
            // Stop semua sound effect (running, damage, dll) saat attack
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopAllSoundEffects();
            }
            
            if (player_combat != null)
            {
                player_combat.Attack();
            }
        }
    }

    public bool ApplyTemporarySpeedBoost(int amount, float maxSpeed, float duration)
    {
        if (speed >= maxSpeed)
        {
            return false;
        }

        if (speedBoostRoutine == null)
        {
            baseSpeed = speed;
        }

        speed = Mathf.Min(speed + amount, maxSpeed);
        if (speedBoostRoutine != null)
        {
            StopCoroutine(speedBoostRoutine);
        }

        speedBoostRoutine = StartCoroutine(RestoreSpeedAfter(duration));
        return true;
    }

    private IEnumerator RestoreSpeedAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        speed = baseSpeed;
        speedBoostRoutine = null;
    }

    // FixedUpdate is called once per physics frame
    void FixedUpdate()
    {
        if (isKnockedback == false)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");
            bool isMoving = Mathf.Abs(horizontalInput) > 0.1f || Mathf.Abs(verticalInput) > 0.1f;
            
            // Play footstep sound looping saat bergerak, stop saat berhenti
            if (isMoving && !isKnockedback)
            {
                if (!isRunningSoundPlaying && AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayRunningSoundLoop();
                    isRunningSoundPlaying = true;
                }
            }
            else
            {
                if (isRunningSoundPlaying && AudioManager.Instance != null)
                {
                    AudioManager.Instance.StopRunningSound();
                    isRunningSoundPlaying = false;
                }
            }
            
            wasMovingLastFrame = isMoving;
            
            if((horizontalInput > 0 && transform.localScale.x < 0) || (horizontalInput < 0 && transform.localScale.x > 0))
            {
                flip();
            }

            anim.SetFloat("horizontal", Mathf.Abs(horizontalInput));
            anim.SetFloat("vertical", Mathf.Abs(verticalInput));

            rb.velocity = new Vector2(horizontalInput * speed, verticalInput * speed);
        }
        else
        {
            // Pastikan running sound mati saat knockback
            if (isRunningSoundPlaying && AudioManager.Instance != null)
            {
                AudioManager.Instance.StopRunningSound();
                isRunningSoundPlaying = false;
            }
            wasMovingLastFrame = false;
        }
    }


    void flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }


    public void KnockBack(Transform enemy, float force, float stunTime)
    {
        isKnockedback = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.velocity = direction * force;
        StartCoroutine(KnockbackCooldown(stunTime));
    }

    IEnumerator KnockbackCooldown(float stunDuration)
    {
        yield return new WaitForSeconds(stunDuration);
        rb.velocity = Vector2.zero;
        isKnockedback = false;
    }
}
