using UnityEngine;
using System.Collections;

public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private float shakeDelay = 0.5f;   
    [SerializeField] private float fallSpeed = 8f;        
    [SerializeField] private float respawnDelay = 3f;     
    [SerializeField] private float destroyDistance = 10f;  

    private Vector3 initialPosition;
    private bool isFalling = false;
    private bool isTriggered = false;
    private bool isShaking = false;
    private Animator animator;
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private float floatSpeed = 3f; 

    [SerializeField] private float shakeIntensity = 0.05f;

    void Start()
    {
        initialPosition = transform.position;
        animator = GetComponent<Animator>();
        col = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isFalling)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;

            if (Vector3.Distance(transform.position, initialPosition) > destroyDistance)
            {
                Destroy(gameObject);
            }
        }

        if (!isFalling)
        {
            float floatOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            transform.position = initialPosition + new Vector3(0f, floatOffset, 0f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isTriggered)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.7f)
                {
                    isTriggered = true;
                    StartCoroutine(ShakeAndFall());
                    return;
                }
            }
        }
    }

    private IEnumerator ShakeAndFall()
    {
        isShaking = true;
        if (animator != null)
        {
            animator.SetTrigger("shake");
        }
        
        Vector3 shakeOrigin = transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDelay)
        {
            float offsetX = Random.Range(-shakeIntensity, shakeIntensity);
            transform.position = shakeOrigin + new Vector3(offsetX, 0f, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        isShaking = false;
        isFalling = true;
    }
}
