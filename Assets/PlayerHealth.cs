using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageables
{
    [SerializeField] private int health;
    public PlayerMovement player;
    public event Action<int> OnHealthChanged;
    void Start()
    {
        health = 100;
    }

    void Awake()
    {
        player.OnPlayerDeath += ResetHealth;
    }

    public void TakeDamage(int damage)
    {
        if (!player.dead)
        {
            health -= damage;
            OnHealthChanged?.Invoke(health);
            if (health == 0)
            {
                player.KillPlayer();
            }
        }
    }

    void ResetHealth()
    {
        health = 100;
        OnHealthChanged?.Invoke(health);
    }
}
