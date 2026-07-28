using UnityEngine;

public class DustEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem runDust;
    [SerializeField] private ParticleSystem jumpDust;
    [SerializeField] private ParticleSystem landDust;

    private Rigidbody2D rb2d;
    private bool wasInAir = false;
    private bool isGrounded;

    [SerializeField] private LayerMask groundMask;
    private BoxCollider2D boxCollider2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        boxCollider2d = GetComponent<BoxCollider2D>();    
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.BoxCast(boxCollider2d.bounds.center, boxCollider2d.bounds.size, 0f, Vector2.down, .1f, groundMask);
        float dirX = Input.GetAxisRaw("Horizontal");

        if(isGrounded && Mathf.Abs(dirX) > .1f)
        {
            if (!runDust.isPlaying)
            {
                runDust.Play();
            }
        }
        else
        {
            if (runDust.isPlaying)
            {
                runDust.Stop();
            }
        }

        if(isGrounded && wasInAir)
        {
            landDust.Play();
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpDust.Play();   
        }

        wasInAir = !isGrounded;
    }
}
