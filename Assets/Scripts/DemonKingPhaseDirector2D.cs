using UnityEngine;
using System.Collections;

/// <summary>
/// Optional phase director for DemonKingBoss2D. Add beside the boss script.
/// Phase changes are driven by the boss Health component.
/// </summary>
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(DemonKingBoss2D))]
public class DemonKingPhaseDirector2D : MonoBehaviour
{
    [Header("References")]
    public DemonKingBoss2D boss;
    public Transform target;

    [Header("Phase thresholds")]
    [Range(0.2f, 0.9f)] public float phaseTwoAt = 0.70f;
    [Range(0.05f, 0.6f)] public float phaseThreeAt = 0.35f;

    [Header("Phase 2: Flame Lord")]
    public float phaseTwoSpeed = 2.4f;
    public float phaseTwoCooldown = 1.35f;
    public int phaseTwoDamage = 25;

    [Header("Phase 3: Demon Cataclysm")]
    public float phaseThreeSpeed = 2.9f;
    public float phaseThreeCooldown = 1.05f;
    public int phaseThreeDamage = 34;
    public float slamCooldown = 5f;
    public float slamRadius = 3.2f;
    public int slamDamage = 28;

    [Header("Visual feedback")]
    public Color phaseTwoColor = new Color(1f, 0.25f, 0.05f, 1f);
    public Color phaseThreeColor = new Color(0.55f, 0.05f, 0.85f, 1f);
    public float ringDuration = 0.45f;

    Health health;
    SpriteRenderer sprite;
    int currentPhase = 1;
    float nextSlamTime;
    bool defeated;

    void Awake()
    {
        health = GetComponent<Health>();
        if (!boss) boss = GetComponent<DemonKingBoss2D>();
        sprite = GetComponent<SpriteRenderer>();
        health.Changed += OnHealthChanged;
        health.Died += OnDefeated;
    }

    void Start()
    {
        if (boss && !target) target = boss.target;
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
        if (defeated || currentPhase != 3 || !target || Time.time < nextSlamTime) return;
        if (Vector2.Distance(transform.position, target.position) <= slamRadius)
        {
            nextSlamTime = Time.time + slamCooldown;
            StartCoroutine(PerformCataclysmSlam());
        }
    }

    void OnHealthChanged(int current, int maximum)
    {
        if (maximum <= 0 || defeated) return;
        float ratio = (float)current / maximum;
        if (ratio <= phaseThreeAt && currentPhase < 3) ApplyPhase(3);
        else if (ratio <= phaseTwoAt && currentPhase < 2) ApplyPhase(2);
    }

    void ApplyPhase(int phase)
    {
        currentPhase = phase;
        if (!boss) return;

        if (phase == 1)
        {
            Debug.Log("Demon King Phase 1: The Dark Warrior");
            boss.moveSpeed = 1.8f;
            boss.attackCooldown = 1.8f;
            boss.normalDamage = 18;
            boss.enragedDamage = 30;
            if (sprite) sprite.color = Color.white;
        }
        else if (phase == 2)
        {
            Debug.Log("Demon King Phase 2: Flame Lord!");
            boss.moveSpeed = phaseTwoSpeed;
            boss.attackCooldown = phaseTwoCooldown;
            boss.normalDamage = phaseTwoDamage;
            boss.enragedDamage = phaseTwoDamage + 10;
            if (sprite) sprite.color = phaseTwoColor;
            SpawnRing(1.8f, phaseTwoColor);
        }
        else
        {
            Debug.Log("Demon King Phase 3: DEMON CATACLYSM!");
            boss.moveSpeed = phaseThreeSpeed;
            boss.attackCooldown = phaseThreeCooldown;
            boss.normalDamage = phaseThreeDamage;
            boss.enragedDamage = phaseThreeDamage + 12;
            nextSlamTime = Time.time + 1.5f;
            if (sprite) sprite.color = phaseThreeColor;
            SpawnRing(2.5f, phaseThreeColor);
        }
    }

    IEnumerator PerformCataclysmSlam()
    {
        SpawnRing(slamRadius, phaseThreeColor);
        yield return new WaitForSeconds(0.12f);
        if (defeated || !target) yield break;

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance <= slamRadius)
        {
            Health targetHealth = target.GetComponent<Health>();
            if (!targetHealth) targetHealth = target.GetComponentInParent<Health>();
            if (targetHealth) targetHealth.TakeDamage(slamDamage);
        }
        nextSlamTime = Time.time + slamCooldown;
    }

    void SpawnRing(float radius, Color color)
    {
        GameObject ring = new GameObject("BossPhaseShockwave");
        LineRenderer line = ring.AddComponent<LineRenderer>();
        const int points = 40;
        line.positionCount = points + 1;
        line.useWorldSpace = true;
        line.loop = false;
        line.startWidth = 0.10f;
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
        Destroy(ring, ringDuration);
    }

    void OnDefeated()
    {
        defeated = true;
        StopAllCoroutines();
        Debug.Log("Demon King phases complete: victory!");
    }
}