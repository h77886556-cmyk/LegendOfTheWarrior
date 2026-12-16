using UnityEngine;

// Add this to enemies. When their Health reaches zero, report one objective event.
[RequireComponent(typeof(Health))]
public class QuestKillReporter2D : MonoBehaviour
{
    public string objectiveId = "samurai_defeated";
    bool reported;

    Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        health.Died += ReportDefeat;
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= ReportDefeat;
    }

    void ReportDefeat()
    {
        if (reported) return;
        reported = true;

        if (QuestManager2D.Instance != null)
            QuestManager2D.Instance.AddProgress(objectiveId, 1);
    }
}
