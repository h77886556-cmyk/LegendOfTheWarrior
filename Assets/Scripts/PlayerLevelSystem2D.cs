using UnityEngine;
using System;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(EnemyCombat2D))]
public class PlayerLevelSystem2D : MonoBehaviour
{
    const string LevelKey = "LOW_HeroLevel";
    const string XPKey = "LOW_HeroXP";
    public int Level { get; private set; } = 1;
    public int Experience { get; private set; }
    public int ExperienceToNextLevel { get { return 100 + (Level - 1) * 50; } }
    public event Action<int, int, int> ProgressChanged;

    Health health;
    EnemyCombat2D combat;

    void Awake()
    {
        health = GetComponent<Health>();
        combat = GetComponent<EnemyCombat2D>();
        Level = Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));
        Experience = Mathf.Max(0, PlayerPrefs.GetInt(XPKey, 0));
        ApplyLevelStats();
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0) return;
        Experience += amount;
        while (Experience >= ExperienceToNextLevel)
        {
            Experience -= ExperienceToNextLevel;
            Level++;
            ApplyLevelStats();
            health.Heal(health.maxHealth);
            Debug.Log("Hero level up! Level " + Level);
        }
        Save();
        ProgressChanged?.Invoke(Level, Experience, ExperienceToNextLevel);
    }

    void ApplyLevelStats()
    {
        if (health != null) health.maxHealth = 100 + (Level - 1) * 20;
        if (combat != null) combat.damage = 20 + (Level - 1) * 4;
    }

    void Save()
    {
        PlayerPrefs.SetInt(LevelKey, Level);
        PlayerPrefs.SetInt(XPKey, Experience);
        PlayerPrefs.Save();
    }

    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() { Save(); }
}
