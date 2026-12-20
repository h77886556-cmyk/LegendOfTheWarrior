using UnityEngine;

// A reusable 2D boss controller. Add Health and a Collider2D to the boss object.
[RequireComponent(typeof(Health))]
public class DemonKingBoss2D : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 1.8f;
    public float attackRange = 1.7f;
    public float attackCooldown = 1.8f;
    public int normalDamage = 18;
    public int enragedDamage = 30;
    [Range(0.1f, 0.9f)] public float enrageAtHealthPercent = 0.5f;

    Health health;
    float nextAttack;
    bool enraged;
    bool defeated;

    void Awake()
    {
        health = GetComponent<Health>();
        health.Died += OnDefeated;
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= OnDefeated;
    }

    void Update()
    {
        if (defeated || !target) return;

        float healthRatio = health.maxHealth > 0
            ? (float)health.CurrentHealth / health.maxHealth
            : 0f;

        if (!enraged && healthRatio <= enrageAtHealthPercent)
        {
            enraged = true;
            Debug.Log("Demon King enraged! His attacks are stronger.");
        }

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance > attackRange)
        {
            float speed = enraged ? moveSpeed * 1.35f : moveSpeed;
            transform.position = Vector2.MoveTowards(
                transform.position, target.position, speed * Time.deltaTime);
        }
        else if (Time.time >= nextAttack)
        {
            AttackTarget();
            nextAttack = Time.time + (enraged ? attackCooldown * 0.72f : attackCooldown);
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Sign(target.position.x - transform.position.x) * Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    void AttackTarget()
    {
        Health targetHealth = target.GetComponent<Health>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(enraged ? enragedDamage : normalDamage);
            Debug.Log(enraged ? "Demon King: enraged strike!" : "Demon King: heavy strike!");
        }
    }

    void OnDefeated()
    {
        defeated = true;
        WorldProgress2D.MarkKingdomCleared("DemonKingdom");
        Debug.Log("Demon King defeated!");
        enabled = false;
    }
}
