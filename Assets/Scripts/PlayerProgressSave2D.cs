using UnityEngine;

// Saves the hero's health and skill energy locally across app sessions and scene changes.
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PlayerSkills2D))]
public class PlayerProgressSave2D : MonoBehaviour
{
    const string HealthKey = "LOW_PlayerHealth";
    const string EnergyKey = "LOW_PlayerEnergy";
    const string HasSaveKey = "LOW_HasPlayerVitalsSave";

    Health health;
    PlayerSkills2D skills;
    float nextSaveTime;

    void Awake()
    {
        health = GetComponent<Health>();
        skills = GetComponent<PlayerSkills2D>();
        health.Changed += OnHealthChanged;
    }

    void Start()
    {
        if (PlayerPrefs.GetInt(HasSaveKey, 0) == 1)
        {
            health.RestoreHealth(PlayerPrefs.GetInt(HealthKey, health.maxHealth));
            skills.RestoreEnergy(PlayerPrefs.GetFloat(EnergyKey, skills.energyMax));
        }
        SaveNow();
    }

    void Update()
    {
        if (Time.time >= nextSaveTime)
        {
            SaveNow();
            nextSaveTime = Time.time + 2f;
        }
    }

    void OnHealthChanged(int current, int maximum) { SaveNow(); }

    public void SaveNow()
    {
        if (health == null || skills == null) return;
        PlayerPrefs.SetInt(HealthKey, health.CurrentHealth);
        PlayerPrefs.SetFloat(EnergyKey, skills.Energy);
        PlayerPrefs.SetInt(HasSaveKey, 1);
        PlayerPrefs.Save();
    }

    void OnApplicationPause(bool paused) { if (paused) SaveNow(); }
    void OnApplicationQuit() { SaveNow(); }

    void OnDestroy()
    {
        if (health != null) health.Changed -= OnHealthChanged;
    }
}
