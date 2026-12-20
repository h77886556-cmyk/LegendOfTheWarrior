using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyExperienceReward2D : MonoBehaviour
{
    [Min(1)] public int experienceReward = 25;
    Health health;
    bool paid;

    void Awake()
    {
        health = GetComponent<Health>();
        health.Died += OnDefeated;
    }

    void OnDefeated()
    {
        if (paid) return;
        paid = true;
        PlayerLevelSystem2D player = FindObjectOfType<PlayerLevelSystem2D>();
        if (player != null) player.AddExperience(experienceReward);
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= OnDefeated;
    }
}
