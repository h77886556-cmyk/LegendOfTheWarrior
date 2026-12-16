using UnityEngine;

// Place on a trigger collider to start a quest when the player enters.
[RequireComponent(typeof(Collider2D))]
public class QuestStartTrigger2D : MonoBehaviour
{
    public string questId = "village_defense";
    bool activated;

    void Reset() { GetComponent<Collider2D>().isTrigger = true; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player")) return;
        if (QuestManager2D.Instance == null)
        {
            Debug.LogWarning("QuestStartTrigger2D: Add QuestManager2D to the scene first.");
            return;
        }

        QuestManager2D.Instance.StartQuest(questId);
        activated = true;
    }
}
