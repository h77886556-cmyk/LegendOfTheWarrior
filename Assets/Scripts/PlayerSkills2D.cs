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
    PlayerLevelSystem2D levelSystem;
    HeroDragonTransformation2D transformation;

    void Awake()
    {
        Energy = energyMax;
        dragonVfx = GetComponent<DragonStrikeVfx2D>();
        if (enemyLayer.value == 0) enemyLayer = 1 << 8;
    }

    void Start()
    {
        levelSystem = GetComponent<PlayerLevelSystem2D>();
        transformation = GetComponent<HeroDragonTransformation2D>();
        energyMax = GetEnergyCapacityForLevel();
        Energy = Mathf.Min(Energy, energyMax);
    }

    int CurrentHeroLevel
    {
        get
        {
            if (levelSystem == null) levelSystem = GetComponent<PlayerLevelSystem2D>();
            return levelSystem != null ? levelSystem.Level : 1;
        }
    }

    int GetFlameDamageForLevel()
    {
        int value = flameDamage + (CurrentHeroLevel - 1) * 5;
        return transformation != null && transformation.IsTransformed
            ? Mathf.RoundToInt(value * transformation.SkillDamageMultiplier) : value;
    }

    int GetDragonDamageForLevel()
    {
        int value = dragonDamage + (CurrentHeroLevel - 1) * 12;
        return transformation != null && transformation.IsTransformed
            ? Mathf.RoundToInt(value * transformation.SkillDamageMultiplier) : value;
    }

    public bool TrySpendEnergy(float amount)
    {
        if (amount < 0f || Energy < amount) return false;
        Energy -= amount;
        return true;
    }
    float GetEnergyCapacityForLevel() { return 100f + Mathf.Max(0, (CurrentHeroLevel - 1) / 3) * 10f; }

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

    public int GetCurrentFlameDamage() { return GetFlameDamageForLevel(); }
    public int GetCurrentDragonDamage() { return GetDragonDamageForLevel(); }

    public bool CastFlameBurst()
    {
        if (Time.time < nextFlameTime || Energy < flameCost) return false;
        Energy -= flameCost;
        nextFlameTime = Time.time + flameCooldown;
        DamageEnemies(GetFlameDamageForLevel(), flameRadius);
        Debug.Log("Flame Burst!");
        return true;
    }

    public bool CastDragonStrike()
    {
        if (Time.time < nextDragonTime || Energy < dragonCost) return false;
        Energy -= dragonCost;
        nextDragonTime = Time.time + dragonCooldown;
        DamageEnemies(GetDragonDamageForLevel(), dragonRadius);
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
