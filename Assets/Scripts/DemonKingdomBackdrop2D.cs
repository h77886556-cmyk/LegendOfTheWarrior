using UnityEngine;

// Procedural dark-fantasy backdrop for the fictional Demon Kingdom.
public class DemonKingdomBackdrop2D : MonoBehaviour
{
    void Start()
    {
        Color stone = new Color(0.10f, 0.07f, 0.13f);
        Color glow = new Color(0.62f, 0.06f, 0.12f);
        Create("Distant dark mountain", new Vector2(0, 1.1f), new Vector2(42, 7), new Color(0.12f, 0.08f, 0.16f), -9);
        Create("Demon fortress", new Vector2(5, 2.0f), new Vector2(8, 5), stone, -7);
        Create("Left fortress tower", new Vector2(1.4f, 3.7f), new Vector2(1.5f, 5.2f), new Color(0.16f, 0.10f, 0.18f), -6);
        Create("Right fortress tower", new Vector2(8.5f, 3.8f), new Vector2(1.7f, 5.4f), new Color(0.16f, 0.10f, 0.18f), -6);
        Create("Central blood gate", new Vector2(5, 1.1f), new Vector2(3.0f, 3.3f), glow, -5);
        Create("Gate darkness", new Vector2(5, 1.1f), new Vector2(2.1f, 2.7f), new Color(0.025f, 0.015f, 0.04f), -4);
        Create("Doom moon", new Vector2(-9, 6), new Vector2(2.4f, 2.4f), new Color(0.48f, 0.12f, 0.18f), -8);
        for (int i = 0; i < 7; i++)
        {
            float x = -16f + i * 5.2f;
            Create("Crimson torch " + i, new Vector2(x, -1.8f), new Vector2(0.18f, 1.1f), stone, -1);
            Create("Torch flame " + i, new Vector2(x, -1.15f), new Vector2(0.32f, 0.42f), new Color(1f, 0.18f, 0.035f), 1);
        }
    }

    void Create(string objectName, Vector2 position, Vector2 size, Color color, int order)
    {
        GameObject item = new GameObject(objectName);
        item.transform.SetParent(transform, false);
        item.transform.localPosition = position;
        item.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        sr.color = color;
        sr.sortingOrder = order;
    }
}
