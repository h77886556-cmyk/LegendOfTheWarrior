using UnityEngine;

public class DragonStrikeVfx2D : MonoBehaviour
{
    public float duration = 0.42f;
    LineRenderer[] rings;
    float timer;
    float radius;

    void Awake()
    {
        rings = new LineRenderer[3];
        for (int i = 0; i < rings.Length; i++)
        {
            GameObject obj = new GameObject("Dragon Energy Ring " + i);
            obj.transform.SetParent(transform, false);
            LineRenderer line = obj.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 49;
            line.widthMultiplier = 0.07f - i * 0.012f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            Color color = i == 0 ? new Color(1f, 0.55f, 0.12f, 0.95f) :
                i == 1 ? new Color(0.2f, 0.85f, 1f, 0.9f) : new Color(1f, 0.9f, 0.35f, 0.8f);
            line.startColor = color;
            line.endColor = color;
            line.sortingOrder = 20 + i;
            rings[i] = line;
            line.enabled = false;
        }
    }

    public void Play(float effectRadius)
    {
        radius = effectRadius;
        timer = duration;
        foreach (LineRenderer ring in rings) ring.enabled = true;
        Draw(0f);
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        float progress = 1f - Mathf.Clamp01(timer / duration);
        Draw(progress);
        if (timer <= 0f)
            foreach (LineRenderer ring in rings) ring.enabled = false;
    }

    void Draw(float progress)
    {
        for (int r = 0; r < rings.Length; r++)
        {
            float scale = radius * (0.35f + progress * 0.65f) * (1f - r * 0.13f);
            float rotation = progress * 220f * (r % 2 == 0 ? 1f : -1f) + r * 35f;
            for (int i = 0; i <= 48; i++)
            {
                float angle = i / 48f * Mathf.PI * 2f + rotation * Mathf.Deg2Rad;
                rings[r].SetPosition(i, new Vector3(Mathf.Cos(angle) * scale, Mathf.Sin(angle) * scale * 0.72f, 0f));
            }
            Color c = rings[r].startColor;
            c.a = 1f - progress;
            rings[r].startColor = c;
            rings[r].endColor = c;
        }
    }
}