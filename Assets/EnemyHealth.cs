using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageables
{
    public int health;
    public event Action<int> OnHealthChanged;
    public event Action<EnemyStateManager> OnEnemyDeath;
    public EnemyStateManager enemy;
    public PlayerMovement player;
    void Start()
    {
        health = 100;
        enemy = GetComponent<EnemyStateManager>();
    }
    
    void Awake()
    {
        player.OnPlayerDeath += Reset;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        OnHealthChanged?.Invoke(health);
        if (health == 0)
        {
            OnEnemyDeath?.Invoke(enemy);
        }
    }

    void Reset()
    {
        Debug.Log("Reset is being called");
        health = 100;
        OnHealthChanged?.Invoke(health);
    }
}
