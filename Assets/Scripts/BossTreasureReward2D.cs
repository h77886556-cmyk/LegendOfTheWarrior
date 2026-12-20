using UnityEngine;

[RequireComponent(typeof(Health))]
public class BossTreasureReward2D : MonoBehaviour
{
    [Min(1)] public int goldAmount = 150;
    public string legendaryWeaponId;
    public Vector2 spawnOffset = new Vector2(0f, 0.45f);
    Health health;
    bool spawned;

    void Awake()
    {
        health = GetComponent<Health>();
        health.Died += SpawnTreasure;
    }

    void OnDestroy()
    {
        if (health != null) health.Died -= SpawnTreasure;
    }

    void SpawnTreasure()
    {
        if (spawned) return;
        spawned = true;

        GameObject chest = new GameObject("Boss Treasure Chest");
        chest.transform.position = (Vector2)transform.position + spawnOffset;
        chest.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

        SpriteRenderer renderer = chest.AddComponent<SpriteRenderer>();
        renderer.sprite = Sprite.Create(Texture2D.whiteTexture,
            new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        renderer.color = new Color(1f, 0.72f, 0.12f);
        renderer.sortingOrder = 12;

        BoxCollider2D trigger = chest.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1.2f, 1.0f);

        BossTreasureChest2D loot = chest.AddComponent<BossTreasureChest2D>();
        loot.goldAmount = goldAmount;
        loot.legendaryWeaponId = legendaryWeaponId;
    }
}
