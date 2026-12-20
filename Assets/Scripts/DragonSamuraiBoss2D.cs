using UnityEngine;

[RequireComponent(typeof(Health))]
public class DragonSamuraiBoss2D : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 1.65f;
    public float attackRange = 1.65f;
    public float attackCooldown = 1.8f;
    public int slashDamage = 18;
    public int flameDamage = 28;
    public float flameRange = 3.2f;
    public float phaseTwoHealth = 0.5f;

    Health health;
    SpriteRenderer bodyRenderer;
    float nextAttack;
    bool enraged;

    void Awake()
    {
        health = GetComponent<Health>();
        bodyRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        health.maxHealth = 320;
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
        float healthRatio = health.maxHealth > 0 ? (float)health.CurrentHealth / health.maxHealth : 1f;
        if (!enraged && healthRatio <= phaseTwoHealth)
        {
            enraged = true;
            moveSpeed *= 1.35f;
            attackCooldown *= 0.72f;
            slashDamage += 8;
            flameDamage += 12;
            if (bodyRenderer) bodyRenderer.color = new Color(0.95f, 0.22f, 0.12f);
            Debug.Log("Dragon Samurai entered enraged phase!");
        }

        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(target.position.x - transform.position.x) * Mathf.Abs(scale.x);
            transform.localScale = scale;
            return;
        }

        if (Time.time < nextAttack) return;
        Health playerHealth = target.GetComponent<Health>();
        if (!playerHealth) return;

        // Alternate between a close sword slash and a wider dragon-flame burst.
        bool flame = enraged || Random.value > 0.5f;
        float allowedRange = flame ? flameRange : attackRange;
        if (distance <= allowedRange)
            playerHealth.TakeDamage(flame ? flameDamage : slashDamage);
        nextAttack = Time.time + attackCooldown;
    }
}