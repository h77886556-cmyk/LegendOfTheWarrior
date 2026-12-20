using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BossTreasureChest2D : MonoBehaviour
{
    [Min(1)] public int goldAmount = 150;
    public string legendaryWeaponId;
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
        if (!string.IsNullOrEmpty(legendaryWeaponId))
        {
            WeaponShop2D shop = FindObjectOfType<WeaponShop2D>();
            if (shop != null && !shop.UnlockWeapon(legendaryWeaponId))
                Debug.LogWarning("Treasure weapon is not configured in WeaponShop2D: " + legendaryWeaponId);
        }
        Debug.Log("Boss treasure collected: +" + goldAmount + " gold!");
        Destroy(gameObject);
    }
}
