using UnityEngine;

// Add this component to an empty GameObject, then press Play.
// It creates a simple placeholder arena and combatants at runtime.
public class RuntimePrototypeBuilder : MonoBehaviour
{
    public int enemyCount = 3;
    public float arenaWidth = 22f;

    void Start()
    {
        CreateBlock("Background", new Vector2(0, 1), new Vector2(26, 16), new Color(0.08f, 0.10f, 0.17f), -10, false);
        CreateBlock("Arena Floor", new Vector2(0, -3f), new Vector2(arenaWidth, 0.6f), new Color(0.22f, 0.24f, 0.30f), 0, true);

        GameObject player = CreateBlock("Hero Placeholder", new Vector2(0, -2.0f), new Vector2(0.9f, 1.6f), new Color(0.15f, 0.65f, 0.95f), 2, false);
        player.tag = "Player";
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 3f;
        player.AddComponent<BoxCollider2D>();
        Health playerHealth = player.AddComponent<Health>();
        PlayerController2D controller = player.AddComponent<PlayerController2D>();
        controller.groundLayer = 1 << 0;
        GameObject check = new GameObject("Ground Check");
        check.transform.SetParent(player.transform);
        check.transform.localPosition = new Vector3(0, -0.85f, 0);
        controller.groundCheck = check.transform;
        EnemyCombat2D combat = player.AddComponent<EnemyCombat2D>();
        combat.enemyLayer = 1 << 8;
        player.AddComponent<PlayerAttackInput2D>();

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
            GameObject enemy = CreateBlock("Samurai Enemy " + (i + 1), new Vector2(x, -2.0f), new Vector2(0.85f, 1.5f), new Color(0.85f, 0.22f, 0.20f), 2, false);
            enemy.layer = 8;
            enemy.AddComponent<BoxCollider2D>();
            enemy.AddComponent<Health>();
            EnemyAI2D ai = enemy.AddComponent<EnemyAI2D>();
            ai.target = player.transform;
        }

        Debug.Log("Prototype arena created. Move: A/D or arrows | Jump: Space | Attack: J");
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
