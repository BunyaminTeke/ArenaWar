using UnityEngine;
using System;

public class Health : MonoBehaviour
{

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool deactivateOnDeath = true;
    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;


    public event Action OnDeath;
    public event Action OnDamageTaken;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead)
            return;

        if (damageAmount <= 0)
            return;


        currentHealth -= damageAmount;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log(gameObject.name + " Health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
        else
        {
            OnDamageTaken?.Invoke();
        }
    }

    public void Heal(float healAmount)
    {
        if (isDead)
            return;

        if (healAmount <= 0)
            return;

        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        Debug.Log(gameObject.name + " Health: " + currentHealth);

    }

    private void Die()
    {
        isDead = true;
        OnDeath?.Invoke();

        Debug.Log(gameObject.name + " öldü!");

        if (deactivateOnDeath)
        {
            gameObject.SetActive(false);
        }
    }
}
