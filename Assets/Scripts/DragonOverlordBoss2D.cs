using UnityEngine;
using System.Collections;

// Three-phase final boss for the fictional Dragon Land prototype.
[RequireComponent(typeof(Health))]
public class DragonOverlordBoss2D : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 1.25f;
    public float attackRange = 2.0f;
    public float fireRange = 5.0f;
    public float attackCooldown = 2.0f;
    public int clawDamage = 24;
    public int flameDamage = 32;
    public int meteorDamage = 42;
    public float meteorRadius = 3.0f;

    Health health;
    SpriteRenderer body;
    int phase = 1;
    float nextAttack;
    bool defeated;

    void Awake()
    {
        health = GetComponent<Health>();
        body = GetComponent<SpriteRenderer>();
        health.Changed += OnHealthChanged;
        health.Died += OnDefeated;
    }

    void Start()
    {
        health.maxHealth = 600;
        health.Heal(health.maxHealth);
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
        }
        ApplyPhase(1);
    }

    void OnDestroy()
    {
        if (health != null)
        {
            health.Changed -= OnHealthChanged;
            health.Died -= OnDefeated;
        }
    }

    void Update()
    {
        if (defeated || !target || health.CurrentHealth <= 0) return;
        float distance = Vector2.Distance(transform.position, target.position);
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        }
        else if (Time.time >= nextAttack)
        {
            StartCoroutine(Attack());
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Sign(target.position.x - transform.position.x) * Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    void OnHealthChanged(int current, int maximum)
    {
        if (maximum <= 0 || defeated) return;
        float ratio = (float)current / maximum;
        if (ratio <= 0.35f && phase < 3) ApplyPhase(3);
        else if (ratio <= 0.70f && phase < 2) ApplyPhase(2);
    }

    void ApplyPhase(int nextPhase)
    {
        phase = nextPhase;
        if (phase == 1)
        {
            moveSpeed = 1.25f; attackCooldown = 2.0f;
            if (body) body.color = new Color(0.38f, 0.12f, 0.16f);
            Debug.Log("Dragon Overlord: Ancient Flame phase!");
        }
        else if (phase == 2)
        {
            moveSpeed = 1.65f; attackCooldown = 1.55f;
            if (body) body.color = new Color(0.85f, 0.25f, 0.06f);
            SpawnShockwave(2.4f, new Color(1f, 0.35f, 0.05f));
            Debug.Log("Dragon Overlord: Inferno Awakening!");
        }
        else
        {
            moveSpeed = 2.0f; attackCooldown = 1.2f;
            if (body) body.color = new Color(0.55f, 0.08f, 0.72f);
            SpawnShockwave(3.2f, new Color(0.75f, 0.15f, 1f));
            Debug.Log("Dragon Overlord: Cataclysm form!");
        }
    }

    IEnumerator Attack()
    {
        nextAttack = Time.time + attackCooldown;
        float distance = Vector2.Distance(transform.position, target.position);
        if (phase == 3 && distance <= meteorRadius)
        {
            SpawnShockwave(meteorRadius, new Color(0.75f, 0.15f, 1f));
            yield return new WaitForSeconds(0.22f);
            if (!defeated && target && Vector2.Distance(transform.position, target.position) <= meteorRadius)
                DamageTarget(meteorDamage);
        }
        else if (distance <= attackRange)
        {
            DamageTarget(clawDamage + (phase - 1) * 5);
            SpawnShockwave(attackRange, new Color(1f, 0.38f, 0.08f));
        }
        else if (distance <= fireRange)
        {
            DamageTarget(flameDamage + (phase - 1) * 6);
            SpawnShockwave(1.6f, new Color(1f, 0.25f, 0.02f));
        }
    }

    void DamageTarget(int amount)
    {
        if (!target) return;
        Health playerHealth = target.GetComponent<Health>();
        if (!playerHealth) playerHealth = target.GetComponentInParent<Health>();
        if (playerHealth) playerHealth.TakeDamage(amount);
    }

    void SpawnShockwave(float radius, Color color)
    {
        GameObject ring = new GameObject("Dragon Overlord Shockwave");
        LineRenderer line = ring.AddComponent<LineRenderer>();
        const int points = 36;
        line.positionCount = points + 1;
        line.useWorldSpace = true;
        line.loop = false;
        line.startWidth = 0.12f;
        line.endWidth = 0.025f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = color;
        line.endColor = new Color(color.r, color.g, color.b, 0f);
        Vector3 origin = transform.position;
        for (int i = 0; i <= points; i++)
        {
            float angle = i * Mathf.PI * 2f / points;
            line.SetPosition(i, origin + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
        }
        Destroy(ring, 0.4f);
    }

    void OnDefeated()
    {
        defeated = true;
        StopAllCoroutines();
        WorldProgress2D.MarkKingdomCleared("DragonLand");
        Debug.Log("Dragon Overlord defeated! Dragon Land is liberated.");
        enabled = false;
    }
}
