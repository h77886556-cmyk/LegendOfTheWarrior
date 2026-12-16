using System;
using UnityEngine;

public class GoldWallet2D : MonoBehaviour
{
    public static GoldWallet2D Instance { get; private set; }
    public static event Action<int> GoldChanged;
    const string GoldKey = "LOW_Gold";

    public int Balance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Balance = PlayerPrefs.GetInt(GoldKey, 0);
        GoldChanged?.Invoke(Balance);
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        Balance += amount;
        Save();
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0 || Balance < amount) return false;
        Balance -= amount;
        Save();
        return true;
    }

    void Save()
    {
        PlayerPrefs.SetInt(GoldKey, Balance);
        PlayerPrefs.Save();
        GoldChanged?.Invoke(Balance);
    }
}
