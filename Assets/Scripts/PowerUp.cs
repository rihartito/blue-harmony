using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Health, Attack, Speed }

    [Header("PowerUp Settings")]
    public PowerUpType type = PowerUpType.Health;
    public int amount = 10;
    public int maxAttack = 50;
    public float maxSpeed = 10f;

    [Header("Duration")]
    [Min(0.1f)]
    [Tooltip("Durasi efek Attack atau Speed dalam detik. Health tetap instan.")]
    public float duration = 10f;

    [Header("Animation Settings")]
    public float rotationSpeed = 2f;
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 1f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed);
        transform.position = startPosition + new Vector3(0, Mathf.Sin(Time.time * floatFrequency) * floatAmplitude, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CollectPowerUp(other.gameObject);
        }
    }

    void CollectPowerUp(GameObject player)
    {
        if (type == PowerUpType.Health)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                if (health.currentHealth >= health.maxHealth)
                {
                    return;
                }
                health.ChangeHealth(amount);
            }
        }
        else if (type == PowerUpType.Attack)
        {
            player_combat combat = player.GetComponent<player_combat>();
            if (combat != null && !combat.ApplyTemporaryDamageBoost(amount, maxAttack, duration))
            {
                return;
            }
        }
        else if (type == PowerUpType.Speed)
        {
            PlayerMovements movement = player.GetComponent<PlayerMovements>();
            if (movement != null && !movement.ApplyTemporarySpeedBoost(amount, maxSpeed, duration))
            {
                return;
            }
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayTrashCollectSound();
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        switch (type)
        {
            case PowerUpType.Health:
                Gizmos.color = Color.green;
                break;
            case PowerUpType.Attack:
                Gizmos.color = Color.red;
                break;
            case PowerUpType.Speed:
                Gizmos.color = Color.cyan;
                break;
        }
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
