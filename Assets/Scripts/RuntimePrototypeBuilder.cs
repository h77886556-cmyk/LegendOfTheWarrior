using UnityEngine;

// Add this component to an empty GameObject, then press Play.
// Builds a simple arena with a clearly fictional anime-style hero and enemies.
public class RuntimePrototypeBuilder : MonoBehaviour
{
    public int enemyCount = 3;
    public float arenaWidth = 22f;
    public bool buildDragonLand = false;
    public bool buildDemonKingdom = false;

    void Start()
    {
        EnsureGoldWallet();
        CreateBlock("Background", new Vector2(0, 1), new Vector2(42, 16), new Color(0.08f, 0.10f, 0.17f), -10, false);
        if (buildDemonKingdom)
            gameObject.AddComponent<DemonKingdomBackdrop2D>();
        else if (buildDragonLand)
            gameObject.AddComponent<DragonLandBackdrop2D>();
        else
            gameObject.AddComponent<SamuraiKingdomBackdrop2D>();
        CreateBlock("Arena Floor", new Vector2(0, -3f), new Vector2(40f, 0.6f), new Color(0.22f, 0.24f, 0.30f), 0, true);

        GameObject player = CreateBlock("Hero - Original Anime Character", new Vector2(0, -2.0f), new Vector2(0.9f, 1.6f), Color.white, 2, false);
        player.tag = "Player";
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 3f;
        player.AddComponent<BoxCollider2D>();
        player.AddComponent<Health>();
        PlayerController2D controller = player.AddComponent<PlayerController2D>();
        controller.groundLayer = 1 << 0;
        GameObject check = new GameObject("Ground Check");
        check.transform.SetParent(player.transform);
        check.transform.localPosition = new Vector3(0, -0.85f, 0);
        controller.groundCheck = check.transform;
        EnemyCombat2D combat = player.AddComponent<EnemyCombat2D>();
        combat.enemyLayer = 1 << 8;
        WeaponShop2D weaponShop = player.AddComponent<WeaponShop2D>();
        weaponShop.playerCombat = combat;
        weaponShop.playerHealth = player.GetComponent<Health>();
        weaponShop.weapons.Add(new ShopWeapon2D { weaponId = "iron_sword", displayName = "Iron Sword", price = 0, damage = 20 });
        weaponShop.weapons.Add(new ShopWeapon2D { weaponId = "dragon_fang", displayName = "Dragon Fang", price = 900, damage = 42 });
        weaponShop.weapons.Add(new ShopWeapon2D { weaponId = "void_edge", displayName = "Void Edge", price = 1200, damage = 55 });
        weaponShop.weapons.Add(new ShopWeapon2D { weaponId = "crimson_tempest", displayName = "Crimson Tempest", price = 1500, damage = 68 });
        player.AddComponent<PlayerAttackInput2D>();
        player.AddComponent<LineRenderer>();
        player.AddComponent<HeroSlashEffect2D>();
        player.AddComponent<TrailRenderer>();
        player.AddComponent<HeroDash2D>();
        player.AddComponent<DragonStrikeVfx2D>();
        player.AddComponent<PlayerSkills2D>();
        player.AddComponent<PlayerProgressSave2D>();
        player.AddComponent<PlayerLevelSystem2D>();
        player.AddComponent<HeroDragonTransformation2D>();
        player.AddComponent<PlayerLevelHUD2D>();
        CreateHeroVisual(player.transform);

        Camera cam = Camera.main;
        if (!cam)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cam = cameraObject.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.transform.position = new Vector3(0, 0, -10);
        CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
        if (!follow) follow = cam.gameObject.AddComponent<CameraFollow2D>();
        follow.target = player.transform;

        for (int i = 0; i < enemyCount; i++)
        {
            float x = (i % 2 == 0 ? 1 : -1) * (3.5f + i * 1.1f);
            string enemyName = buildDemonKingdom ? "Demon Rogue " + (i + 1) : "Samurai Enemy " + (i + 1);
            Color enemyColor = buildDemonKingdom ? new Color(0.35f, 0.08f, 0.18f) : new Color(0.85f, 0.22f, 0.20f);
            GameObject enemy = CreateBlock(enemyName, new Vector2(x, -2.0f), new Vector2(0.85f, 1.5f), enemyColor, 2, false);
            enemy.layer = 8;
            enemy.AddComponent<BoxCollider2D>();
            enemy.AddComponent<Health>();
            enemy.AddComponent<EnemyExperienceReward2D>();
            EnemyAI2D ai = enemy.AddComponent<EnemyAI2D>();
            ai.target = player.transform;
            if (buildDemonKingdom)
            {
                EnemyVariant2D variant = enemy.AddComponent<EnemyVariant2D>();
                variant.style = i == 0 ? EnemyVariant2D.Style.Rogue : EnemyVariant2D.Style.ArmoredGuard;
            }
        }

        if (buildDemonKingdom)
            CreateDemonKing(player.transform);
        else if (buildDragonLand)
        {
            CreateDragonLandEnemies(player.transform);
            CreateDemonGate();
        }
        else
            CreateDragonSamuraiBoss(player.transform);
        if (!buildDragonLand && !buildDemonKingdom)
        {
            CreateDragonGate();
            CreateKingdomSeal();
        }

        Debug.Log("Prototype arena created. Move: A/D or arrows | Jump: Space | Attack: J | Dash: Left Shift | Dragon Strike: E");
    }

    void EnsureGoldWallet()
    {
        if (GoldWallet2D.Instance != null || FindObjectOfType<GoldWallet2D>() != null) return;
        GameObject walletObject = new GameObject("Gold Wallet");
        walletObject.AddComponent<GoldWallet2D>();
    }

    void CreateDemonGate()
    {
        GameObject gate = new GameObject("Gate to Demon Kingdom");
        gate.transform.position = new Vector3(-15f, -1.55f, 0f);
        CreatePart(gate.transform, "Demon Portal Frame", Vector2.zero, new Vector2(2.2f, 3.0f), new Color(0.55f, 0.05f, 0.12f), 2);
        CreatePart(gate.transform, "Demon Portal Glow", Vector2.zero, new Vector2(1.5f, 2.3f), new Color(0.9f, 0.08f, 0.12f), 3);
        CreatePart(gate.transform, "Demon Portal Core", Vector2.zero, new Vector2(1.1f, 1.9f), new Color(0.035f, 0.01f, 0.05f), 4);
        BoxCollider2D trigger = gate.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2.4f, 3.2f);
        WorldGate2D worldGate = gate.AddComponent<WorldGate2D>();
        worldGate.destinationScene = "DemonKingdom";
        worldGate.requiredKingdomClear = "DragonLand";
        worldGate.lockedMessage = "اهزم سيد التنانين أولاً لفتح بوابة مملكة الشياطين!";
    }

    void CreateDemonKing(Transform player)
    {
        GameObject boss = CreateBlock("Demon King - Final Boss", new Vector2(14f, -1.75f), new Vector2(2.0f, 2.7f), new Color(0.18f, 0.035f, 0.10f), 4, false);
        boss.layer = 8;
        boss.AddComponent<BoxCollider2D>();
        Health health = boss.AddComponent<Health>();
        boss.AddComponent<EnemyExperienceReward2D>().experienceReward = 150;
        BossTreasureReward2D demonLoot = boss.AddComponent<BossTreasureReward2D>();
        demonLoot.goldAmount = 500;
        demonLoot.legendaryWeaponId = "void_edge";
        health.maxHealth = 500;
        health.Heal(500);
        DemonKingBoss2D brain = boss.AddComponent<DemonKingBoss2D>();
        brain.target = player;
        brain.normalDamage = 22;
        brain.enragedDamage = 36;
        CreatePart(boss.transform, "Demon King Crown", new Vector2(0f, 1.15f), new Vector2(1.5f, 0.42f), new Color(0.08f, 0.025f, 0.06f), 7);
        CreatePart(boss.transform, "Demon King Left Horn", new Vector2(-0.72f, 1.42f), new Vector2(0.28f, 0.75f), new Color(0.72f, 0.08f, 0.12f), 8);
        CreatePart(boss.transform, "Demon King Right Horn", new Vector2(0.72f, 1.42f), new Vector2(0.28f, 0.75f), new Color(0.72f, 0.08f, 0.12f), 8);
        CreatePart(boss.transform, "Demon Heart", new Vector2(0f, 0.12f), new Vector2(0.52f, 0.58f), new Color(1f, 0.08f, 0.04f), 9);
        CreatePart(boss.transform, "Demon Left Wing", new Vector2(-1.08f, 0.30f), new Vector2(0.82f, 1.3f), new Color(0.07f, 0.025f, 0.08f), 3);
        CreatePart(boss.transform, "Demon Right Wing", new Vector2(1.08f, 0.30f), new Vector2(0.82f, 1.3f), new Color(0.07f, 0.025f, 0.08f), 3);
    }

    void CreateDragonOverlord(Transform player)
    {
        GameObject boss = CreateBlock("Dragon Overlord - Final Boss", new Vector2(17f, -1.85f), new Vector2(2.0f, 2.5f), new Color(0.38f, 0.12f, 0.16f), 4, false);
        boss.layer = 8;
        boss.AddComponent<BoxCollider2D>();
        boss.AddComponent<Health>();
        boss.AddComponent<EnemyExperienceReward2D>().experienceReward = 200;
        BossTreasureReward2D dragonLoot = boss.AddComponent<BossTreasureReward2D>();
        dragonLoot.goldAmount = 350;
        dragonLoot.legendaryWeaponId = "dragon_fang";
        DragonOverlordBoss2D brain = boss.AddComponent<DragonOverlordBoss2D>();
        brain.target = player;
        CreatePart(boss.transform, "Overlord Crown", new Vector2(0f, 1.0f), new Vector2(1.45f, 0.38f), new Color(0.12f, 0.06f, 0.10f), 7);
        CreatePart(boss.transform, "Left Dragon Horn", new Vector2(-0.78f, 1.30f), new Vector2(0.30f, 0.72f), new Color(1f, 0.35f, 0.04f), 8);
        CreatePart(boss.transform, "Right Dragon Horn", new Vector2(0.78f, 1.30f), new Vector2(0.30f, 0.72f), new Color(1f, 0.35f, 0.04f), 8);
        CreatePart(boss.transform, "Ancient Flame Core", new Vector2(0f, 0.12f), new Vector2(0.55f, 0.55f), new Color(1f, 0.72f, 0.08f), 9);
        CreatePart(boss.transform, "Left Wing", new Vector2(-1.05f, 0.25f), new Vector2(0.70f, 1.10f), new Color(0.20f, 0.06f, 0.12f), 3);
        CreatePart(boss.transform, "Right Wing", new Vector2(1.05f, 0.25f), new Vector2(0.70f, 1.10f), new Color(0.20f, 0.06f, 0.12f), 3);
    }

    void CreateDragonLandEnemies(Transform player)
    {
        CreateDragonLandEnemy("Ember Scout", new Vector2(5f, -2f), DragonLandEnemy2D.Type.EmberScout, player, new Vector2(0.8f, 1.45f));
        CreateDragonLandEnemy("Lava Warrior", new Vector2(9f, -2f), DragonLandEnemy2D.Type.LavaWarrior, player, new Vector2(1.0f, 1.65f));
        CreateDragonLandEnemy("Ancient Dragon Guardian", new Vector2(10f, -2f), DragonLandEnemy2D.Type.DragonGuardian, player, new Vector2(1.35f, 2.0f));
        CreateDragonOverlord(player);
    }

    void CreateDragonLandEnemy(string enemyName, Vector2 position, DragonLandEnemy2D.Type type, Transform player, Vector2 size)
    {
        GameObject enemy = CreateBlock(enemyName, position, size, Color.white, 3, false);
        enemy.layer = 8;
        enemy.AddComponent<BoxCollider2D>();
        enemy.AddComponent<Health>();
        enemy.AddComponent<EnemyExperienceReward2D>();
        DragonLandEnemy2D brain = enemy.AddComponent<DragonLandEnemy2D>();
        brain.enemyType = type;
        brain.target = player;
        CreatePart(enemy.transform, enemyName + " Helmet", new Vector2(0f, 0.62f), new Vector2(size.x * 0.8f, 0.28f), new Color(0.16f, 0.08f, 0.10f), 7);
        CreatePart(enemy.transform, enemyName + " Ember Crest", new Vector2(0f, 0.88f), new Vector2(0.18f, 0.34f), new Color(1f, 0.48f, 0.08f), 8);
    }

    void CreateDragonGate()
    {
        GameObject gate = new GameObject("Gate to Dragon Land");
        gate.transform.position = new Vector3(15f, -1.55f, 0f);
        CreatePart(gate.transform, "Portal Outer Frame", Vector2.zero, new Vector2(2.2f, 3.0f), new Color(0.18f, 0.48f, 0.62f), 2);
        CreatePart(gate.transform, "Portal Inner Glow", new Vector2(0f, 0f), new Vector2(1.55f, 2.35f), new Color(0.15f, 0.75f, 0.95f), 3);
        CreatePart(gate.transform, "Portal Core", new Vector2(0f, 0f), new Vector2(1.15f, 1.95f), new Color(0.08f, 0.14f, 0.28f), 4);
        BoxCollider2D trigger = gate.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(2.4f, 3.2f);
        WorldGate2D worldGate = gate.AddComponent<WorldGate2D>();
        worldGate.destinationScene = "DragonLand";
        worldGate.requiredSeals = 1;
        worldGate.lockedMessage = "بوابة أرض التنانين مغلقة! اجمع ختم المملكة أولاً.";
    }

    void CreateKingdomSeal()
    {
        GameObject seal = CreateBlock("Samurai Kingdom Seal", new Vector2(-7f, -1.65f), new Vector2(0.55f, 0.55f), new Color(1f, 0.78f, 0.18f), 5, false);
        CircleCollider2D trigger = seal.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        WorldSeal2D collectible = seal.AddComponent<WorldSeal2D>();
        collectible.sealValue = 1;
        CreatePart(seal.transform, "Seal Shine", Vector2.zero, new Vector2(0.18f, 0.18f), new Color(1f, 0.95f, 0.65f), 6);
    }

    void CreateDragonSamuraiBoss(Transform player)
    {
        GameObject boss = CreateBlock("Dragon Samurai Boss", new Vector2(9f, -2.0f), new Vector2(1.25f, 1.9f), new Color(0.42f, 0.12f, 0.18f), 3, false);
        boss.layer = 8;
        boss.AddComponent<BoxCollider2D>();
        boss.AddComponent<Health>();
        boss.AddComponent<EnemyExperienceReward2D>().experienceReward = 100;
        BossTreasureReward2D samuraiLoot = boss.AddComponent<BossTreasureReward2D>();
        samuraiLoot.goldAmount = 150;
        samuraiLoot.legendaryWeaponId = "crimson_tempest";
        DragonSamuraiBoss2D brain = boss.AddComponent<DragonSamuraiBoss2D>();
        brain.target = player.transform;
        CreatePart(boss.transform, "Dragon Samurai Helmet", new Vector2(0f, 0.72f), new Vector2(1.05f, 0.42f), new Color(0.12f, 0.08f, 0.13f), 7);
        CreatePart(boss.transform, "Left Dragon Horn", new Vector2(-0.48f, 0.98f), new Vector2(0.18f, 0.48f), new Color(0.92f, 0.32f, 0.08f), 8);
        CreatePart(boss.transform, "Right Dragon Horn", new Vector2(0.48f, 0.98f), new Vector2(0.18f, 0.48f), new Color(0.92f, 0.32f, 0.08f), 8);
        CreatePart(boss.transform, "Crimson Chest Armor", new Vector2(0f, 0.05f), new Vector2(0.9f, 0.78f), new Color(0.55f, 0.08f, 0.12f), 6);
    }

    void CreateHeroVisual(Transform root)
    {
        // All parts are children of the gameplay root, so its collider and scripts stay unchanged.
        CreatePart(root, "Long dark hair", new Vector2(-0.02f, 0.57f), new Vector2(0.72f, 0.50f), new Color(0.08f, 0.10f, 0.17f), 5);
        CreatePart(root, "Face", new Vector2(0.08f, 0.48f), new Vector2(0.43f, 0.42f), new Color(0.95f, 0.70f, 0.52f), 6);
        CreatePart(root, "Hair fringe", new Vector2(0.08f, 0.68f), new Vector2(0.48f, 0.20f), new Color(0.06f, 0.08f, 0.13f), 7);
        CreatePart(root, "Anime eye", new Vector2(0.20f, 0.50f), new Vector2(0.07f, 0.035f), new Color(0.10f, 0.22f, 0.34f), 8);
        CreatePart(root, "Blue tunic", new Vector2(0f, -0.02f), new Vector2(0.66f, 0.78f), new Color(0.08f, 0.30f, 0.62f), 5);
        CreatePart(root, "Shoulder armor", new Vector2(0.30f, 0.20f), new Vector2(0.34f, 0.22f), new Color(0.22f, 0.68f, 0.88f), 6);
        CreatePart(root, "Orange sash", new Vector2(-0.02f, -0.18f), new Vector2(0.70f, 0.12f), new Color(0.95f, 0.43f, 0.12f), 7);
        CreatePart(root, "Left boot", new Vector2(-0.20f, -0.66f), new Vector2(0.28f, 0.22f), new Color(0.05f, 0.07f, 0.12f), 6);
        CreatePart(root, "Right boot", new Vector2(0.20f, -0.66f), new Vector2(0.28f, 0.22f), new Color(0.05f, 0.07f, 0.12f), 6);
        CreatePart(root, "Back scarf", new Vector2(-0.38f, 0.12f), new Vector2(0.48f, 0.16f), new Color(0.80f, 0.16f, 0.16f), 3);
        CreatePart(root, "Practice blade", new Vector2(0.52f, -0.02f), new Vector2(0.12f, 0.95f), new Color(0.72f, 0.84f, 0.92f), 4);
        CreatePart(root, "Blade grip", new Vector2(0.49f, -0.45f), new Vector2(0.20f, 0.12f), new Color(0.24f, 0.12f, 0.08f), 5);
    }

    void CreatePart(Transform parent, string partName, Vector2 localPosition, Vector2 size, Color color, int sortingOrder)
    {
        GameObject part = new GameObject(partName);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        sr.color = color;
        sr.sortingOrder = sortingOrder;
    }

    GameObject CreateBlock(string objectName, Vector2 position, Vector2 size, Color color, int sortingOrder, bool collider)
    {
        GameObject obj = new GameObject(objectName);
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(size.x, size.y, 1);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        if (collider) obj.AddComponent<BoxCollider2D>();
        return obj;
    }
}