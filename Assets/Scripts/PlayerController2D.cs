using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundRadius = 0.15f;

    Rigidbody2D rb;
    float move;
    float mobileMove;
    bool mobileInputActive;
    bool jumpRequested;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Update()
    {
        if (!mobileInputActive)
            move = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump")) jumpRequested = true;
        if (move != 0) transform.localScale = new Vector3(Mathf.Sign(move), 1, 1);
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);
        bool grounded = groundCheck && Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        if (jumpRequested && grounded) rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        jumpRequested = false;
    }

    public void SetMobileMove(float value)
    {
        mobileMove = Mathf.Clamp(value, -1f, 1f);
        mobileInputActive = true;
        move = mobileMove;
    }

    public void ClearMobileMove()
    {
        mobileInputActive = false;
        mobileMove = 0f;
        move = 0f;
    }

    public void MobileJump() { jumpRequested = true; }
}