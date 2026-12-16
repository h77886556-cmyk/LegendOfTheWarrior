using UnityEngine;
using System.Collections;

/// <summary>
/// Three-step melee combo. Attach to the player alongside Health/PlayerController2D.
/// Press J or call Attack() from a mobile UI button.
/// </summary>
public class ComboCombat2D : MonoBehaviour
{
    [Header("Combo")]
    public KeyCode attackKey = KeyCode.J;
    public int[] comboDamage = { 18, 26, 40 };
    public float comboStepWindow = 0.85f;
    public float attackCooldown = 0.22f;
    [Header("Hit Detection")]
    public float hitRadius = 1.35f;
    public Vector2 hitOffset = new Vector2(0.9f, 0.15f);
    public LayerMask enemyLayers = ~0;
    [Header("Visual")]
    public float slashDuration = 0.16f;
    public Color slashColor = new Color(1f, 0.8f, 0.25f, 1f);

    int comboIndex;
    float lastAttackTime = -10f;
    float lastComboTime = -10f;
    bool attacking;
    int facing = 1;

    void Update()
    {
        if (Input.GetKeyDown(attackKey)) Attack();
        if (Time.time - lastComboTime > comboStepWindow) comboIndex = 0;
        float direction = transform.localScale.x;
        if (Mathf.Abs(direction) > 0.01f) facing = direction < 0 ? -1 : 1;
    }

    public void Attack()
    {
        if (attacking || Time.time - lastAttackTime < attackCooldown) return;
        if (Time.time - lastComboTime > comboStepWindow) comboIndex = 0;

        int damage = comboDamage[Mathf.Clamp(comboIndex, 0, comboDamage.Length - 1)];
        Vector2 center = (Vector2)transform.position +
            new Vector2(hitOffset.x * facing, hitOffset.y);
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, hitRadius, enemyLayers);
        foreach (Collider2D hit in hits)
        {
            if (!hit || hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            Health health = hit.GetComponent<Health>();
            if (!health) health = hit.GetComponentInParent<Health>();
            if (health && health.gameObject != gameObject) health.TakeDamage(damage);
        }

        lastAttackTime = Time.time;
        lastComboTime = Time.time;
        comboIndex = (comboIndex + 1) % Mathf.Max(1, comboDamage.Length);
        StartCoroutine(ShowSlash(center, facing));
    }

    IEnumerator ShowSlash(Vector2 center, int direction)
    {
        attacking = true;
        GameObject slash = new GameObject("TemporarySwordSlash");
        LineRenderer line = slash.AddComponent<LineRenderer>();
        line.positionCount = 3;
        line.useWorldSpace = true;
        line.startWidth = 0.12f;
        line.endWidth = 0.025f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = slashColor;
        line.endColor = new Color(slashColor.r, slashColor.g, slashColor.b, 0f);
        Vector3 a = center + new Vector2(-0.45f * direction, -0.35f);
        Vector3 b = center + new Vector2(0.25f * direction, 0.55f);
        Vector3 c = center + new Vector2(0.75f * direction, -0.15f);
        line.SetPositions(new Vector3[] { a, b, c });
        yield return new WaitForSeconds(slashDuration);
        if (slash) Destroy(slash);
        attacking = false;
    }

    void OnDrawGizmosSelected()
    {
        int dir = transform.localScale.x < 0 ? -1 : 1;
        Vector2 center = (Vector2)transform.position + new Vector2(hitOffset.x * dir, hitOffset.y);
        Gizmos.color = new Color(1f, 0.65f, 0.1f, 0.5f);
        Gizmos.DrawWireSphere(center, hitRadius);
    }
}