using UnityEngine;

// Enemy for the fictional Dragon Land prototype.
[RequireComponent(typeof(Health))]
public class DragonLandEnemy2D : MonoBehaviour
{
    public enum Type { EmberScout, LavaWarrior, DragonGuardian }
    public Type enemyType = Type.EmberScout;
    public Transform target;

    float speed;
    float range;
    float cooldown;
    int damage;
    Health health;
    SpriteRenderer body;
    float nextAttack;

    void Awake()
    {
        health = GetComponent<Health>();
        body = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        switch (enemyType)
        {
            case Type.EmberScout:
                health.maxHealth = 55; speed = 2.8f; range = 1.15f; cooldown = 1.0f; damage = 8;
                if (body) body.color = new Color(0.95f, 0.38f, 0.10f);
                break;
            case Type.LavaWarrior:
                health.maxHealth = 110; speed = 1.65f; range = 1.45f; cooldown = 1.5f; damage = 15;
                if (body) body.color = new Color(0.58f, 0.12f, 0.10f);
                break;
            case Type.DragonGuardian:
                health.maxHealth = 240; speed = 1.25f; range = 2.0f; cooldown = 2.0f; damage = 23;
                if (body) body.color = new Color(0.25f, 0.12f, 0.32f);
                break;
        }
        health.Heal(health.maxHealth);
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
        }
    }

    void Update()
    {
        if (!target || health.CurrentHealth <= 0) return;
        float distance = Vector2.Distance(transform.position, target.position);
        if (distance > range)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(target.position.x - transform.position.x) * Mathf.Abs(scale.x);
            transform.localScale = scale;
            return;
        }

        if (Time.time < nextAttack) return;
        Health playerHealth = target.GetComponent<Health>();
        if (playerHealth) playerHealth.TakeDamage(damage);
        nextAttack = Time.time + cooldown;
    }
}
