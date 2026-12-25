using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Gravity Settings")]
    public float gravityFlipCooldown = 0.3f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool canFlip = true;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        MovePlayer();
        Jump();
        HandleGravityFlip();
        CheckGround();
    }

    void MovePlayer()
    {
        float move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce * Mathf.Sign(rb.gravityScale));
        }
    }

    void HandleGravityFlip()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canFlip)
        {
            StartCoroutine(GravityFlipRoutine());
        }
    }

    System.Collections.IEnumerator GravityFlipRoutine()
    {
        canFlip = false;

        rb.gravityScale *= -1;
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * -1, 1);

        yield return new WaitForSeconds(gravityFlipCooldown);
        canFlip = true;
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
}
