using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    bool grounded = false;

    public int coinsCollected = 0;
    public float cooldown = 0.3f;
    float nextShot;

    public TextMeshProUGUI coinText;
    public AudioClip coinSound;
    public AudioClip shootSound;
    public AudioClip jumpSound;

    Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 moveInput;
    private AudioSource audioSource;
    private Health health;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        health = GetComponent<Health>();

        UpdateCoinUI();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump()
    {
        if (grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            audioSource.PlayOneShot(jumpSound);
            grounded = false;
        }
    }

    public void OnFire()
    {
        if (Time.time < nextShot) return;
        nextShot = Time.time + cooldown;

        GetComponent<Shooter>().Shoot();
        audioSource.PlayOneShot(shootSound);
    }

    void Update()
    {
        bool isMoving = Mathf.Abs(moveInput.x) > 0.1f;
        bool isRunning = isMoving && grounded;
        animator.SetBool("isRunning", isRunning);

        if (isMoving)
            sr.flipX = moveInput.x > 0;

        if (transform.position.y < -15f)
            health.GameOver();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground") || other.gameObject.CompareTag("Hazard"))
            grounded = true;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            coinsCollected++;
            UpdateCoinUI();

            if (coinSound != null && audioSource != null)
                audioSource.PlayOneShot(coinSound);
            Destroy(other.gameObject);
        }
    }

    public void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = ": " + coinsCollected;
    }
}