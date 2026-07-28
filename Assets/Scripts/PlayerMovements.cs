using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    [SerializeField] private float speed = 500f;
    [SerializeField] private float jumpForce = 18f;
    private int maxJumpCount = 2;
    private float directionX;
    Rigidbody2D rb2d;
    BoxCollider2D boxCollider2d;
    [SerializeField] private LayerMask groundMask;
    SpriteRenderer spriteRenderer;
    Animator animator;
    private enum MovementState {idle, run, jump, fall, double_jump}
    private int jumpCount = 0;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        boxCollider2d = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        directionX = Input.GetAxisRaw("Horizontal");

        if (isGrounded() && rb2d.linearVelocity.y <= 0.01f)
        {
            jumpCount = 0; // Reset jump count when grounded
        }

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount)
        {
            rb2d.linearVelocity = new Vector3(rb2d.linearVelocity.x, jumpForce, 0f);
            jumpCount++;
        }

        HandleAnimation();
    }

    private void FixedUpdate()
    {
        rb2d.linearVelocity = new Vector3(directionX * speed * Time.fixedDeltaTime, rb2d.linearVelocity.y, 0f);
    }

    bool isGrounded()
    {
        return Physics2D.BoxCast(boxCollider2d.bounds.center, boxCollider2d.bounds.size, 0f, Vector2.down, .1f, groundMask);
    }

    void HandleAnimation()
    {
        MovementState state;
        if (directionX > 0)
        {
            spriteRenderer.flipX = false;
            state = MovementState.run;
        }
        else if (directionX < 0)
        {
            spriteRenderer.flipX = true;
            state = MovementState.run;
        }
        else
        {
            state = MovementState.idle;
        }

        if(rb2d.linearVelocity.y > .1f)
        {
            state = MovementState.jump;
        }
        else if(rb2d.linearVelocity.y < -.1f)
        {
            state = MovementState.fall;
        }

        if (rb2d.linearVelocity.y > .1f)
        {
            if (jumpCount >= 2)
            {
                state = MovementState.double_jump;   
            }
            else
            {
                state = MovementState.jump; 
            }
        }
        else if (rb2d.linearVelocity.y < -.1f)
        {
            state = MovementState.fall;              
        }

        animator.SetInteger("state", (int)state);
    }
}
