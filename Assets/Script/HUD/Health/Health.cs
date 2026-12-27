using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Character Attribute")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private float invincibleTime = 1f;
    [SerializeField] private float invincibleUntil;
    [SerializeField] private bool isDead;

    // Action Variable
    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;
    public event Action OnDamaged;


    public bool IsInvincible => Time.time < invincibleUntil;
    public bool IsDead => isDead;
    public bool Invulnerable { get; set; }


    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool isFull => currentHealth >= maxHealth;



    private void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public bool TakeDamage(int amount) 
    {
        if (Invulnerable || isDead || IsInvincible || amount <= 0)
        {
            return false;
        }
        else
        {
            currentHealth = Mathf.Max(currentHealth - amount, 0);
            invincibleUntil = Time.time + invincibleTime;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        if (currentHealth == 0)
        {
            isDead = true;
            OnDied?.Invoke();
        }
        else
        {
            OnDamaged?.Invoke();
        }

        return true;
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
        {
            return;
        }
        else 
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }

    

}
