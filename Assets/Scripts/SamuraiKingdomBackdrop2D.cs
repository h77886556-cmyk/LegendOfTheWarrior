using UnityEngine;

// Lightweight procedural scenery for the Samurai Kingdom prototype.
public class SamuraiKingdomBackdrop2D : MonoBehaviour
{
    void Start()
    {
        Make("Distant Mountain Left", new Vector2(-8f, 1.5f), new Vector2(10f, 5f), new Color(0.12f, 0.16f, 0.25f), -8);
        Make("Distant Mountain Right", new Vector2(8f, 1.8f), new Vector2(12f, 6f), new Color(0.15f, 0.18f, 0.28f), -8);
        Make("Castle Main Keep", new Vector2(7.8f, 1.0f), new Vector2(3.2f, 5.5f), new Color(0.27f, 0.29f, 0.36f), -5);
        Make("Castle Roof Lower", new Vector2(7.8f, 3.0f), new Vector2(4.2f, 0.45f), new Color(0.10f, 0.12f, 0.19f), -4);
        Make("Castle Roof Upper", new Vector2(7.8f, 4.3f), new Vector2(3.4f, 0.4f), new Color(0.10f, 0.12f, 0.19f), -4);
        Make("Castle Tower Left", new Vector2(5.1f, 1.2f), new Vector2(1.2f, 3.6f), new Color(0.22f, 0.24f, 0.31f), -6);
        Make("Castle Tower Right", new Vector2(10.5f, 1.2f), new Vector2(1.2f, 3.6f), new Color(0.22f, 0.24f, 0.31f), -6);

        for (int i = 0; i < 5; i++)
        {
            float x = -9f + i * 4.2f;
            Make("Samurai Kingdom House " + i, new Vector2(x, -1.2f), new Vector2(2.1f, 2.0f), new Color(0.25f, 0.18f, 0.16f), -2);
            Make("House Roof " + i, new Vector2(x, -0.05f), new Vector2(2.5f, 0.38f), new Color(0.12f, 0.08f, 0.10f), -1);
            Make("House Lantern " + i, new Vector2(x + 0.75f, -1.0f), new Vector2(0.22f, 0.35f), new Color(1f, 0.62f, 0.18f), 1);
        }

        Make("Kingdom Banner Pole", new Vector2(-5.8f, 0.2f), new Vector2(0.09f, 3.5f), new Color(0.45f, 0.42f, 0.38f), -1);
        Make("Kingdom Crimson Banner", new Vector2(-5.35f, 1.0f), new Vector2(0.9f, 1.3f), new Color(0.65f, 0.10f, 0.14f), 0);
        Make("Moon", new Vector2(-8.5f, 5.3f), new Vector2(1.2f, 1.2f), new Color(0.82f, 0.86f, 0.92f), -7);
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