using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class HeroSlashEffect2D : MonoBehaviour
{
    public float duration = 0.16f;
    public float radius = 1.15f;
    public int segments = 18;
    public Color slashColor = new Color(0.55f, 0.9f, 1f, 1f);

    LineRenderer line;
    float timer;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = false;
        line.positionCount = Mathf.Max(segments, 4);
        line.startWidth = 0.10f;
        line.endWidth = 0.015f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = slashColor;
        line.endColor = new Color(slashColor.r, slashColor.g, slashColor.b, 0f);
        line.sortingOrder = 20;
        line.enabled = false;
    }

    public void PlaySlash()
    {
        timer = duration;
        line.enabled = true;
        DrawArc(0f);
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        float progress = 1f - Mathf.Clamp01(timer / duration);
        DrawArc(progress);
        if (timer <= 0f) line.enabled = false;
    }

    void DrawArc(float progress)
    {
        int count = Mathf.Max(segments, 4);
        line.positionCount = count;
        float startAngle = Mathf.Lerp(-115f, -35f, progress);
        float endAngle = Mathf.Lerp(65f, 145f, progress);
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            float angle = Mathf.Lerp(startAngle, endAngle, t) * Mathf.Deg2Rad;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius + 0.05f, 0f));
        }
    }
}