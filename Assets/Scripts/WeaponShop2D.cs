using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShopWeapon2D
{
    public string weaponId = "iron_sword";
    public string displayName = "Iron Sword";
    [Min(0)] public int price = 0;
    [Min(1)] public int damage = 20;
}

public class WeaponShop2D : MonoBehaviour
{
    public EnemyCombat2D playerCombat;
    public Health playerHealth;
    public List<ShopWeapon2D> weapons = new List<ShopWeapon2D>();
    [Range(0f, 0.8f)] public float armorReductionPerLevel = 0.1f;
    [Min(0)] public int armorBasePrice = 100;
    [Min(0)] public int armorPriceIncrease = 75;
    [Min(0)] public int maxArmorLevel = 5;

    const string EquippedKey = "LOW_EquippedWeapon";
    const string ArmorKey = "LOW_ArmorLevel";
    string equippedWeaponId = "iron_sword";
    readonly HashSet<string> ownedWeapons = new HashSet<string>();

    public string EquippedWeaponId { get { return equippedWeaponId; } }
    public int ArmorLevel { get; private set; }

    void Awake()
    {
        LoadOwnedWeapons();
        equippedWeaponId = PlayerPrefs.GetString(EquippedKey, "iron_sword");
        ArmorLevel = PlayerPrefs.GetInt(ArmorKey, 0);
    }

    void Start()
    {
        if (!playerCombat) playerCombat = FindObjectOfType<PlayerController2D>()?.GetComponent<EnemyCombat2D>();
        if (!playerHealth) playerHealth = FindObjectOfType<PlayerController2D>()?.GetComponent<Health>();

        LoadOwnedWeapons();
        ApplyEquipment();
    }

    public bool BuyWeapon(string weaponId)
    {
        ShopWeapon2D weapon = FindWeapon(weaponId);
        if (weapon == null || ownedWeapons.Contains(weaponId) || GoldWallet2D.Instance == null)
            return false;
        if (!GoldWallet2D.Instance.SpendGold(weapon.price)) return false;

        ownedWeapons.Add(weaponId);
        PlayerPrefs.SetInt(OwnedKey(weaponId), 1);
        PlayerPrefs.Save();
        Debug.Log("Purchased weapon: " + weapon.displayName);
        return EquipWeapon(weaponId);
    }

    public bool EquipWeapon(string weaponId)
    {
        ShopWeapon2D weapon = FindWeapon(weaponId);
        if (weapon == null || !ownedWeapons.Contains(weaponId)) return false;

        equippedWeaponId = weaponId;
        PlayerPrefs.SetString(EquippedKey, weaponId);
        PlayerPrefs.Save();
        ApplyEquipment();
        Debug.Log("Equipped: " + weapon.displayName + " | Damage: " + weapon.damage);
        return true;
    }

    public bool BuyArmorUpgrade()
    {
        if (ArmorLevel >= maxArmorLevel || GoldWallet2D.Instance == null) return false;
        int price = armorBasePrice + armorPriceIncrease * ArmorLevel;
        if (!GoldWallet2D.Instance.SpendGold(price)) return false;

        ArmorLevel++;
        PlayerPrefs.SetInt(ArmorKey, ArmorLevel);
        PlayerPrefs.Save();
        ApplyEquipment();
        Debug.Log("Armor upgraded to level " + ArmorLevel);
        return true;
    }

    public bool UnlockWeapon(string weaponId, bool equipImmediately = true)
    {
        ShopWeapon2D weapon = FindWeapon(weaponId);
        if (weapon == null || string.IsNullOrEmpty(weaponId)) return false;
        if (!ownedWeapons.Contains(weaponId))
        {
            ownedWeapons.Add(weaponId);
            PlayerPrefs.SetInt(OwnedKey(weaponId), 1);
            PlayerPrefs.Save();
        }
        Debug.Log("Legendary weapon unlocked: " + weapon.displayName);
        return !equipImmediately || EquipWeapon(weaponId);
    }

    public bool IsWeaponOwned(string weaponId) { return ownedWeapons.Contains(weaponId); }

    public ShopWeapon2D GetWeapon(string weaponId) { return FindWeapon(weaponId); }

    public int GetNextArmorPrice()
    {
        return ArmorLevel >= maxArmorLevel ? -1 : armorBasePrice + armorPriceIncrease * ArmorLevel;
    }

    void ApplyEquipment()
    {
        ShopWeapon2D weapon = FindWeapon(equippedWeaponId);
        if (weapon != null && playerCombat != null) playerCombat.damage = weapon.damage;
        if (playerHealth != null)
            playerHealth.damageReduction = Mathf.Clamp01(ArmorLevel * armorReductionPerLevel);
    }

    void LoadOwnedWeapons()
    {
        ownedWeapons.Clear();
        foreach (ShopWeapon2D weapon in weapons)
        {
            if (weapon != null && !string.IsNullOrEmpty(weapon.weaponId) &&
                (weapon.price == 0 || PlayerPrefs.GetInt(OwnedKey(weapon.weaponId), 0) == 1))
                ownedWeapons.Add(weapon.weaponId);
        }
    }

    ShopWeapon2D FindWeapon(string weaponId)
    {
        return weapons.Find(w => w != null && w.weaponId == weaponId);
    }

    string OwnedKey(string weaponId) { return "LOW_OwnedWeapon_" + weaponId; }
}
