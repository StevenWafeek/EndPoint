using System.Collections;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Flip Settings")]
    public float flipForce = 8f;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rollTorque = 5f;
    public float jumpForce = 5f;


    private Rigidbody2D rb;
    private bool isUp = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1.5f; // start normal
    }

    void Update()
    {
        HandleFlipInput();
        HandleMovement();
        HandleJump();
    }

    void HandleFlipInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isUp = !isUp;

            rb.velocity = new Vector2(rb.velocity.x, 0);

            rb.gravityScale = isUp ? -1.5f : 1.5f;
        }
    }

    void HandleMovement()
    {
        float move = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        rb.AddTorque(-move * rollTorque);
    }


    void HandleJump()
    {
        if (rb.gravityScale > 0 && Input.GetKeyDown(KeyCode.W))
        {
            rb.velocity = new Vector2(rb.velocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        if (rb.gravityScale < 0 && Input.GetKeyDown(KeyCode.S))
        {
            rb.velocity = new Vector2(rb.velocity.x, 0);
            rb.AddForce(Vector2.down * jumpForce, ForceMode2D.Impulse);
        }
    }
}
