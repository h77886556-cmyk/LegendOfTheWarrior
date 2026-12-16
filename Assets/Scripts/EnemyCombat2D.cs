using UnityEngine;

public class EnemyCombat2D : MonoBehaviour
{
    public int damage = 20;
    public float range = 1.5f;
    public LayerMask enemyLayer;
    public void Attack()
    {
        var hits = Physics2D.OverlapCircleAll(transform.position + Vector3.right * transform.localScale.x * 0.8f, range, enemyLayer);
        foreach (var hit in hits) { var health = hit.GetComponent<Health>(); if (health) health.TakeDamage(damage); }
    }
}