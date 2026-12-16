using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class QuestData2D
{
    public string questId = "village_defense";
    public string title = "Defend the Village";
    [TextArea] public string description = "Defeat the enemies threatening the village.";
    public string objectiveId = "samurai_defeated";
    [Min(1)] public int requiredAmount = 3;
    [NonSerialized] public int currentAmount;
    [NonSerialized] public bool started;
    [NonSerialized] public bool completed;
}

public class QuestManager2D : MonoBehaviour
{
    public static QuestManager2D Instance { get; private set; }
    public List<QuestData2D> quests = new List<QuestData2D>();

    public event Action<QuestData2D> QuestUpdated;
    public event Action<QuestData2D> QuestCompleted;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void StartQuest(string questId)
    {
        QuestData2D quest = FindQuest(questId);
        if (quest == null || quest.completed) return;
        quest.started = true;
        QuestUpdated?.Invoke(quest);
        Debug.Log("Quest started: " + quest.title);
    }

    public void AddProgress(string objectiveId, int amount = 1)
    {
        if (amount <= 0) return;

        foreach (QuestData2D quest in quests)
        {
            if (quest == null || !quest.started || quest.completed) continue;
            if (!string.Equals(quest.objectiveId, objectiveId, StringComparison.Ordinal)) continue;

            quest.currentAmount = Mathf.Min(quest.requiredAmount, quest.currentAmount + amount);
            QuestUpdated?.Invoke(quest);
            Debug.Log(quest.title + ": " + quest.currentAmount + "/" + quest.requiredAmount);

            if (quest.currentAmount >= quest.requiredAmount)
            {
                quest.completed = true;
                QuestCompleted?.Invoke(quest);
                Debug.Log("Quest completed: " + quest.title);
            }
        }
    }

    public QuestData2D FindQuest(string questId)
    {
        return quests.Find(q => q != null && q.questId == questId);
    }
}
