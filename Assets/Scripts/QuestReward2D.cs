using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class QuestGoldReward2D
{
    public string questId;
    [Min(0)] public int gold = 25;
}

public class QuestReward2D : MonoBehaviour
{
    public List<QuestGoldReward2D> rewards = new List<QuestGoldReward2D>();
    QuestManager2D manager;

    void OnEnable()
    {
        manager = QuestManager2D.Instance;
        if (manager != null) manager.QuestCompleted += GiveReward;
    }

    void Start()
    {
        // Also support this component starting before the QuestManager.
        if (manager == null) manager = QuestManager2D.Instance;
        if (manager != null) manager.QuestCompleted += GiveReward;
    }

    void OnDisable()
    {
        if (manager != null) manager.QuestCompleted -= GiveReward;
    }

    void GiveReward(QuestData2D quest)
    {
        if (quest == null || GoldWallet2D.Instance == null) return;
        QuestGoldReward2D reward = rewards.Find(r => r != null && r.questId == quest.questId);
        if (reward == null || reward.gold <= 0) return;
        GoldWallet2D.Instance.AddGold(reward.gold);
        Debug.Log("Quest reward: +" + reward.gold + " gold");
    }
}
