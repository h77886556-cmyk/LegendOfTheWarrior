using UnityEngine;

public class EnemyAI2D : MonoBehaviour
{
    public Transform target;
    public float speed = 2f;
    public float attackRange = 1.2f;
    public int damage = 10;
    public float attackCooldown = 1.2f;
    float nextAttack;
    void Awake()
    {
        if (GetComponent<EnemyExperienceReward2D>() == null)
            gameObject.AddComponent<EnemyExperienceReward2D>();
    }

    void Update()
    {
        if (!target) return;
        float distance = Vector2.Distance(transform.position, target.position);
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            Vector3 s = transform.localScale; s.x = Mathf.Sign(target.position.x - transform.position.x) * Mathf.Abs(s.x); transform.localScale = s;
        }
        else if (Time.time >= nextAttack)
        {
            var h = target.GetComponent<Health>();
            if (h) h.TakeDamage(damage);
            nextAttack = Time.time + attackCooldown;
        }
    }
}