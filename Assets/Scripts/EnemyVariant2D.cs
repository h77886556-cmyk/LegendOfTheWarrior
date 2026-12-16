using UnityEngine;

// Apply one of these presets to a regular EnemyAI2D enemy in the Inspector.
public class EnemyVariant2D : MonoBehaviour
{
    public enum Style { Samurai, Rogue, ArmoredGuard }
    public Style style = Style.Samurai;

    void Start()
    {
        EnemyAI2D ai = GetComponent<EnemyAI2D>();
        Health health = GetComponent<Health>();
        if (ai == null || health == null)
        {
            Debug.LogWarning("EnemyVariant2D needs EnemyAI2D and Health on the same object.");
            enabled = false;
            return;
        }

        switch (style)
        {
            case Style.Samurai:
                ai.speed = 2.0f;
                ai.damage = 10;
                ai.attackRange = 1.25f;
                ai.attackCooldown = 1.25f;
                health.maxHealth = 70;
                break;

            case Style.Rogue:
                ai.speed = 3.2f;
                ai.damage = 7;
                ai.attackRange = 1.0f;
                ai.attackCooldown = 0.8f;
                health.maxHealth = 45;
                break;

            case Style.ArmoredGuard:
                ai.speed = 1.25f;
                ai.damage = 16;
                ai.attackRange = 1.45f;
                ai.attackCooldown = 1.7f;
                health.maxHealth = 140;
                break;
        }

        // Ensure CurrentHealth matches the selected preset after Health.Awake has run.
        health.Heal(health.maxHealth);
    }
}
