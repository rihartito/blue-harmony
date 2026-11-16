using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Enemy_Health : MonoBehaviour
{
    [Header("Health Settings")]
    public int currentHealth;
    public int maxHealth = 20;

    [Header("Boss Settings")]
    public bool isBoss = false;

    private void Start()
    {
        // Ensure health is set correctly
        if (currentHealth <= 0)
        {
            currentHealth = maxHealth; 
        }
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        
        // Play damage sound when enemy is hit
        if (amount < 0 && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayDamageSound();
        }
        
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            if (isBoss)
            {
                LevelState.bossDefeated = true;
                BossHealthBar.HideBar();
            }
            Destroy(gameObject);
        }
    }

}
