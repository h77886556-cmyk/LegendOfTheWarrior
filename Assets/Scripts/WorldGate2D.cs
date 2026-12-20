using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on a trigger at the entrance to another kingdom.
[RequireComponent(typeof(Collider2D))]
public class WorldGate2D : MonoBehaviour
{
    public string destinationScene = "DragonLand";
    [Min(0)] public int requiredSeals = 0;
    public string requiredKingdomClear = "";
    public string lockedMessage = "The gate is sealed. Complete the previous kingdom first.";

    void Reset() { GetComponent<Collider2D>().isTrigger = true; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        int seals = WorldProgress2D.SealCount;
        if (seals < requiredSeals)
        {
            Debug.Log(lockedMessage + " (" + seals + "/" + requiredSeals + ")");
            return;
        }
        if (!string.IsNullOrEmpty(requiredKingdomClear) &&
            !WorldProgress2D.IsKingdomCleared(requiredKingdomClear))
        {
            Debug.Log(lockedMessage);
            return;
        }
        if (string.IsNullOrWhiteSpace(destinationScene))
        {
            Debug.LogWarning("WorldGate2D: destinationScene is empty.");
            return;
        }
        if (!Application.CanStreamedLevelBeLoaded(destinationScene))
        {
            Debug.LogWarning("WorldGate2D: Add scene '" + destinationScene + "' to Build Settings / Build Profiles.");
            return;
        }
        SceneManager.LoadScene(destinationScene);
    }
}
