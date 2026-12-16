using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int CurrentHealth { get; private set; }
    public event Action<int, int> Changed;
    public event Action Died;
    void Awake() { CurrentHealth = maxHealth; }
    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.Abs(amount));
        Changed?.Invoke(CurrentHealth, maxHealth);
        if (CurrentHealth == 0) Died?.Invoke();
    }
    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Abs(amount));
        Changed?.Invoke(CurrentHealth, maxHealth);
    }
}