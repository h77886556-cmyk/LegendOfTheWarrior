using UnityEngine;

public class PlayerSkills2D : MonoBehaviour
{
    public LayerMask enemyLayer;
    public float energyMax = 100f;
    public float energyRegenPerSecond = 8f;
    public float flameCost = 25f;
    public float dragonCost = 60f;
    public float flameCooldown = 4f;
    public float dragonCooldown = 10f;
    public int flameDamage = 35;
    public int dragonDamage = 90;
    public float flameRadius = 2.4f;
    public float dragonRadius = 3.8f;

    public float Energy { get; private set; }
    public float EnergyNormalized { get { return energyMax > 0 ? Energy / energyMax : 0f; } }
    float nextFlameTime;
    float nextDragonTime;
    int facing = 1;
    DragonStrikeVfx2D dragonVfx;

    void Awake()
    {
        Energy = energyMax;
        dragonVfx = GetComponent<DragonStrikeVfx2D>();
        if (enemyLayer.value == 0) enemyLayer = 1 << 8;
    }

    void Update()
    {
        Energy = Mathf.Min(energyMax, Energy + energyRegenPerSecond * Time.deltaTime);
        float horizontal = Input.GetAxisRaw("Horizontal");
        if (horizontal != 0) facing = horizontal > 0 ? 1 : -1;

        if (Input.GetKeyDown(KeyCode.Q)) CastFlameBurst();
        if (Input.GetKeyDown(KeyCode.E)) CastDragonStrike();
    }

    public void RestoreEnergy(float amount)
    {
        Energy = Mathf.Clamp(amount, 0f, energyMax);
    }

    public bool CastFlameBurst()
    {
        if (Time.time < nextFlameTime || Energy < flameCost) return false;
        Energy -= flameCost;
        nextFlameTime = Time.time + flameCooldown;
        DamageEnemies(flameDamage, flameRadius);
        Debug.Log("Flame Burst!");
        return true;
    }

    public bool CastDragonStrike()
    {
        if (Time.time < nextDragonTime || Energy < dragonCost) return false;
        Energy -= dragonCost;
        nextDragonTime = Time.time + dragonCooldown;
        DamageEnemies(dragonDamage, dragonRadius);
        if (dragonVfx) dragonVfx.Play(dragonRadius);
        Debug.Log("Dragon Strike!");
        return true;
    }

    void DamageEnemies(int damage, float radius)
    {
        Vector2 center = (Vector2)transform.position + Vector2.right * facing * (radius * 0.55f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, enemyLayer);
        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponent<Health>();
            if (health != null) health.TakeDamage(damage);
        }
    }
}
