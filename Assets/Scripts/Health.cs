using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    [Range(0f, 0.8f)] public float damageReduction = 0f;
    public int CurrentHealth { get; private set; }
    public event Action<int, int> Changed;
    public event Action Died;

    void Awake() { CurrentHealth = maxHealth; }

    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;
        int incoming = Mathf.Abs(amount);
        int reduced = Mathf.RoundToInt(incoming * (1f - damageReduction));
        CurrentHealth = Mathf.Max(0, CurrentHealth - reduced);
        Changed?.Invoke(CurrentHealth, maxHealth);
        if (CurrentHealth == 0) Died?.Invoke();
    }

    public void RestoreHealth(int amount)
    {
        CurrentHealth = Mathf.Clamp(amount, 0, maxHealth);
        Changed?.Invoke(CurrentHealth, maxHealth);
        if (CurrentHealth == 0) Died?.Invoke();
    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Abs(amount));
        Changed?.Invoke(CurrentHealth, maxHealth);
    }
}
