using UnityEngine;

// Two temporary dragon forms. Form 1 unlocks at level 3; full form at level 7.
[RequireComponent(typeof(PlayerLevelSystem2D))]
[RequireComponent(typeof(EnemyCombat2D))]
[RequireComponent(typeof(PlayerSkills2D))]
public class HeroDragonTransformation2D : MonoBehaviour
{
    public int firstFormLevel = 3;
    public int fullFormLevel = 7;
    public float duration = 12f;
    public float cooldown = 25f;
    public float energyCost = 35f;

    public bool IsTransformed { get; private set; }
    public int ActiveForm { get; private set; }
    public float SkillDamageMultiplier { get { return ActiveForm == 2 ? 2f : (ActiveForm == 1 ? 1.5f : 1f); } }
    public float RemainingTime { get; private set; }
    public float CooldownRemaining { get { return Mathf.Max(0f, nextReadyTime - Time.time); } }

    PlayerLevelSystem2D levels;
    EnemyCombat2D combat;
    PlayerSkills2D skills;
    SpriteRenderer[] heroSprites;
    Color[] originalColors;
    Vector3 originalScale;
    int originalDamage;
    float nextReadyTime;
    float endTime;
    float pulse;

    void Awake()
    {
        levels = GetComponent<PlayerLevelSystem2D>();
        combat = GetComponent<EnemyCombat2D>();
        skills = GetComponent<PlayerSkills2D>();
        originalScale = transform.localScale;
        originalDamage = combat.damage;
    }

    void Start()
    {
        // RuntimePrototypeBuilder creates the hero's visual child sprites after adding components.
        heroSprites = GetComponentsInChildren<SpriteRenderer>(true);
        originalColors = new Color[heroSprites.Length];
        for (int i = 0; i < heroSprites.Length; i++) originalColors[i] = heroSprites[i].color;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) ActivateTransformation();
        if (!IsTransformed) return;
        RemainingTime = Mathf.Max(0f, endTime - Time.time);
        pulse += Time.deltaTime * 5f;
        float glow = 0.88f + Mathf.Sin(pulse) * 0.12f;
        for (int i = 0; i < heroSprites.Length; i++)
        {
            if (heroSprites[i] == null) continue;
            Color baseColor = ActiveForm == 1 ? new Color(0.25f, 0.85f, 1f) : new Color(1f, 0.42f, 0.12f);
            heroSprites[i].color = Color.Lerp(originalColors[i], baseColor, ActiveForm == 1 ? 0.28f : 0.48f) * glow;
        }
        if (Time.time >= endTime) EndTransformation();
    }

    public bool ActivateTransformation()
    {
        if (IsTransformed || Time.time < nextReadyTime) return false;
        int level = levels.Level;
        if (level < firstFormLevel)
        {
            Debug.Log("Dragon Form unlocks at level " + firstFormLevel);
            return false;
        }
        if (!skills.TrySpendEnergy(energyCost)) return false;

        ActiveForm = level >= fullFormLevel ? 2 : 1;
        IsTransformed = true;
        RemainingTime = duration;
        endTime = Time.time + duration;
        nextReadyTime = Time.time + cooldown;
        combat.damage = Mathf.RoundToInt(originalDamage * (ActiveForm == 1 ? 1.5f : 2f));
        transform.localScale = originalScale * (ActiveForm == 1 ? 1.08f : 1.18f);
        Debug.Log(ActiveForm == 1 ? "Dragon Form awakened!" : "Full Dragon Form awakened!");
        return true;
    }

    void EndTransformation()
    {
        IsTransformed = false;
        ActiveForm = 0;
        RemainingTime = 0f;
        combat.damage = 20 + (levels.Level - 1) * 4;
        transform.localScale = originalScale;
        for (int i = 0; i < heroSprites.Length; i++)
            if (heroSprites[i] != null) heroSprites[i].color = originalColors[i];
    }

    void OnDisable()
    {
        if (IsTransformed && combat != null) EndTransformation();
    }
}
