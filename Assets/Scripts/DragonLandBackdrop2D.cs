using UnityEngine;

// Procedural placeholder scenery for the fictional Dragon Land realm.
public class DragonLandBackdrop2D : MonoBehaviour
{
    void Start()
    {
        Make("Volcanic Mountain Left", new Vector2(-9f, 1.0f), new Vector2(13f, 7f), new Color(0.20f, 0.10f, 0.16f), -8);
        Make("Volcanic Mountain Right", new Vector2(8f, 1.5f), new Vector2(15f, 8f), new Color(0.25f, 0.11f, 0.13f), -8);
        Make("Volcano Peak", new Vector2(1.5f, 3.0f), new Vector2(7f, 8f), new Color(0.30f, 0.12f, 0.12f), -7);
        Make("Lava Crater Glow", new Vector2(1.5f, 6.1f), new Vector2(2.2f, 0.28f), new Color(1f, 0.30f, 0.05f), -6);
        Make("Distant Dragon Spire", new Vector2(-5.8f, 0.4f), new Vector2(1.1f, 4.8f), new Color(0.18f, 0.20f, 0.27f), -5);
        Make("Ancient Dragon Tower", new Vector2(10f, 0.2f), new Vector2(1.8f, 5.2f), new Color(0.16f, 0.18f, 0.24f), -5);
        Make("Lava River", new Vector2(0f, -2.45f), new Vector2(38f, 0.22f), new Color(1f, 0.25f, 0.04f), -3);
        Make("Lava Reflection", new Vector2(0f, -2.62f), new Vector2(38f, 0.08f), new Color(1f, 0.62f, 0.12f), -2);
        Make("Dragon Banner Pole", new Vector2(-11f, 0.2f), new Vector2(0.10f, 3.5f), new Color(0.45f, 0.38f, 0.30f), -1);
        Make("Dragon Banner", new Vector2(-10.5f, 1.0f), new Vector2(1.0f, 1.25f), new Color(0.70f, 0.12f, 0.08f), 0);
        Make("Ember Moon", new Vector2(9f, 5.3f), new Vector2(1.3f, 1.3f), new Color(0.95f, 0.38f, 0.18f), -6);
    }

    void Make(string objectName, Vector2 position, Vector2 size, Color color, int order)
    {
        GameObject obj = new GameObject(objectName);
        obj.transform.SetParent(transform, false);
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        sr.color = color;
        sr.sortingOrder = order;
    }
}
