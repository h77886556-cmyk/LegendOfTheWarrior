using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BossTreasureChest2D : MonoBehaviour
{
    [Min(1)] public int goldAmount = 150;
    bool collected;

    void Awake()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        GoldWallet2D wallet = GoldWallet2D.Instance;
        if (wallet == null) wallet = FindObjectOfType<GoldWallet2D>();
        if (wallet == null)
        {
            Debug.LogWarning("Treasure chest could not find GoldWallet2D.");
            return;
        }

        collected = true;
        wallet.AddGold(goldAmount);
        Debug.Log("Boss treasure collected: +" + goldAmount + " gold!");
        Destroy(gameObject);
    }
}
