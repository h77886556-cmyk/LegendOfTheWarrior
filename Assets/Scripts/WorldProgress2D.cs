using UnityEngine;

public static class WorldProgress2D
{
    const string SealKey = "LOW_CollectedSeals";

    public static int SealCount
    {
        get { return PlayerPrefs.GetInt(SealKey, 0); }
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
        PlayerPrefs.Save();
    }
}
