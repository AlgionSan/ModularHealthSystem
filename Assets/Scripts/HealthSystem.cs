using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour, IDamageable, IHealable
{
    [Header("Stats")]
    [SerializeField] private int currentHealth = 0;
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private bool isDead = false;

    // Encapsulated Events
    private UnityEvent<int> onHealthChanged = new();
    private UnityEvent onDeath = new();

    // Public Accessors
    public UnityEvent<int> OnHealthChanged => onHealthChanged;
    public UnityEvent OnDeath => onDeath;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageValue)
    {
        if (isDead) return; // Already dead
        if (damageValue <= 0) return;   // Don't process 0 damage

        currentHealth -= damageValue;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Notify UI / Listeners
        onHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int healValue)
    {
        if (isDead) return;
        if (currentHealth >= maxHealth) return; // Already full
        if (healValue <= 0) return;             // Don't process 0 or negative healing

        currentHealth += healValue;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Notify UI / Listeners
        onHealthChanged?.Invoke(currentHealth);
    }

    public void ResetHealth()
    {
        isDead = false;
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth);
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        onDeath?.Invoke();
    }

    // DEBUG TOOLS =========================

    [ContextMenu("DebugTakeDamage")]
    private void DebugTakeDamage()
    {
        TakeDamage(1);
    }

    [ContextMenu("DebugHeal")]
    private void DebugHeal()
    {
        Heal(1);
    }

    [ContextMenu("DebugKill")]
    private void DebugKill()
    {
        TakeDamage(maxHealth);
    }


    [ContextMenu("DebugFullHeal")]
    private void DebugFullHeal()
    {
        Heal(maxHealth);
    }

    [ContextMenu("DebugResetHealth")]
    private void DebugResetHealth()
    {
        ResetHealth();
    }

}