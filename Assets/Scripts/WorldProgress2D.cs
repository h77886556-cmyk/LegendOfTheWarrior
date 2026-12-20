using UnityEngine;

public static class WorldProgress2D
{
    const string SealKey = "LOW_CollectedSeals";
    const string SamuraiClearKey = "LOW_SamuraiKingdomCleared";
    const string DragonClearKey = "LOW_DragonLandCleared";
    const string DemonClearKey = "LOW_DemonKingdomCleared";

    public static int SealCount { get { return PlayerPrefs.GetInt(SealKey, 0); } }
    public static bool IsKingdomCleared(string kingdom)
    {
        if (kingdom == "SamuraiKingdom") return PlayerPrefs.GetInt(SamuraiClearKey, 0) == 1;
        if (kingdom == "DragonLand") return PlayerPrefs.GetInt(DragonClearKey, 0) == 1;
        if (kingdom == "DemonKingdom") return PlayerPrefs.GetInt(DemonClearKey, 0) == 1;
        return false;
    }

    public static void MarkKingdomCleared(string kingdom)
    {
        string key = kingdom == "SamuraiKingdom" ? SamuraiClearKey :
                     kingdom == "DragonLand" ? DragonClearKey :
                     kingdom == "DemonKingdom" ? DemonClearKey : null;
        if (string.IsNullOrEmpty(key)) return;
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        Debug.Log(kingdom + " cleared!");
    }

    public static void AddSeal(int amount = 1)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(SealKey, SealCount + amount);
        PlayerPrefs.Save();
        Debug.Log("Kingdom seals: " + SealCount);
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(SealKey);
        PlayerPrefs.DeleteKey(SamuraiClearKey);
        PlayerPrefs.DeleteKey(DragonClearKey);
        PlayerPrefs.DeleteKey(DemonClearKey);
        PlayerPrefs.Save();
    }
}
