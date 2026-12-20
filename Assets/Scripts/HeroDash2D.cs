using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HeroDash2D : MonoBehaviour
{
    public float dashSpeed = 12f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 1.1f;
    public KeyCode dashKey = KeyCode.LeftShift;

    Rigidbody2D body;
    TrailRenderer trail;
    float dashTimer;
    float nextDashTime;
    float direction = 1f;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        trail = GetComponent<TrailRenderer>();
        if (trail)
        {
            trail.enabled = false;
            trail.time = 0.18f;
            trail.startWidth = 0.55f;
            trail.endWidth = 0f;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = new Color(0.25f, 0.85f, 1f, 0.75f);
            trail.endColor = new Color(0.25f, 0.85f, 1f, 0f);
            trail.sortingOrder = 10;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(dashKey)) TryDash();
        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f && trail) trail.enabled = false;
        }
    }

    void FixedUpdate()
    {
        if (dashTimer > 0f)
            body.velocity = new Vector2(direction * dashSpeed, 0f);
    }

    public void TryDash()
    {
        if (Time.time < nextDashTime || dashTimer > 0f) return;
        direction = Mathf.Sign(transform.localScale.x);
        if (Mathf.Approximately(direction, 0f)) direction = 1f;
        dashTimer = dashDuration;
        nextDashTime = Time.time + dashCooldown;
        if (trail) trail.enabled = true;
    }
}