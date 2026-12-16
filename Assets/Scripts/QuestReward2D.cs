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
    bool subscribed;

    void OnEnable()
    {
        TrySubscribe();
    }

    void Start()
    {
        // Handles scenes where QuestManager2D.Awake runs after this component's OnEnable.
        TrySubscribe();
    }

    void OnDisable()
    {
        if (subscribed && manager != null) manager.QuestCompleted -= GiveReward;
        subscribed = false;
    }

    void TrySubscribe()
    {
        if (subscribed) return;
        manager = QuestManager2D.Instance;
        if (manager == null) return;
        manager.QuestCompleted += GiveReward;
        subscribed = true;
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
