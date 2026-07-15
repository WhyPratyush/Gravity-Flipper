using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; 

public class GravityController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isDead = false;
    
    [Header("Original Settings")]
    public float deathLimit = 6f;

    [Header("Input Caching")]
    public float inputBufferLength = 0.15f; 
    private float inputBufferTimer = 0f;   

    [Header("Mechanics")]
    public bool isGrounded = false;         

    [Header("Dash Failsafe")]
    public float dashDuration = 0.5f; 
    private bool canDash = true;       
    private bool isDashing = false;  

    [Header("Visual Effects")]
    public GameObject deathExplosionPrefab; 

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        if (isDead) return;
        if (isDashing) return;

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && !isGrounded)
        {
            StartCoroutine(AirDashRoutine());
        }

        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            inputBufferTimer = inputBufferLength;
        }
        else 
        {
            inputBufferTimer -= Time.deltaTime;
        }

        if (inputBufferTimer > 0f && isGrounded)
        {
            FlipGravity();
            inputBufferTimer = 0f; 
        }

        if (Mathf.Abs(transform.position.y) > deathLimit) 
        {
            RestartGame();
        }
    }

    private IEnumerator AirDashRoutine()
    {
        isDashing = true;
        canDash = false; 

        float originalGravity = rb.gravityScale;
        
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero; 

        GameManager.Instance.StartDashSpeed();

        yield return new WaitForSeconds(dashDuration);
        GameManager.Instance.StopDashSpeed();

        rb.gravityScale = originalGravity;
        isDashing = false;
    }

    private void FlipGravity() {
        rb.gravityScale *= -1;
        Vector3 currentScale = transform.localScale;
        currentScale.y *= -1;
        transform.localScale = currentScale;
        
        isGrounded = false; 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            canDash = true; 
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Spike"))
        {
            RestartGame();
        }
        else if (collision.gameObject.CompareTag("Bouncer"))
        {
            FlipGravity();
        }
        else if (collision.gameObject.CompareTag("SpeedGate"))
        {
            GameManager.Instance.ActivateSpeedBoost();
        }
        else if (collision.gameObject.CompareTag("Coin"))
        {
            GameManager.Instance.CollectCoin();
            collision.gameObject.SetActive(false); 
        }
    }

    private void RestartGame() 
    {
        if (isDead) return; 
        StartCoroutine(DeathSequenceRoutine());
    }

    private IEnumerator DeathSequenceRoutine()
    {
        isDead = true;
        GameManager.Instance.StopGame();
        if (deathExplosionPrefab != null)
        {
            Instantiate(deathExplosionPrefab, transform.position, Quaternion.identity);
        }
        gameObject.GetComponent<SpriteRenderer>().enabled = false;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero; 

        yield return new WaitForSeconds(1f);
        FindAnyObjectByType<GameManager>().TriggerGameOver();
    }
}