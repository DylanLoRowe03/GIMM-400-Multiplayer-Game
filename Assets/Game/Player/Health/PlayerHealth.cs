
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public bool IsDowned => currentHealth <= 0;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || PauseManager.IsPaused)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log(
            $"{gameObject.name} took {amount} damage. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        if (IsDead)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead || PauseManager.IsPaused)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        Debug.Log(
            $"{gameObject.name} healed {amount}. " +
            $"Health: {currentHealth}/{maxHealth}"
        );
    }

    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
    }

    public void Revive()
    {
        // Reviving is no longer supported.
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} has DIED!");

        if (PauseManager.Instance != null)
        {
            PauseManager.Instance.TriggerGameOver();
        }
        else
        {
            Debug.LogError("PauseManager is missing!");
        }
    }
}
