using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    bool grounded = false;
    public int coinsCollected = 0;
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
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, stats.jumpForce);
            if (jumpSound != null) AudioHelper.PlayRandomPitch(audioSource, jumpSound);
            grounded = false;
        }
    }

    public void OnFire()
    {
        if (Time.time < nextShot) return;
        nextShot = Time.time + stats.shootCooldown;

        GetComponent<Shooter>().Shoot();
        if (shootSound != null) AudioHelper.PlayRandomPitch(audioSource, shootSound);
    }

    void Update()
    {
        bool isMoving = Mathf.Abs(moveInput.x) > 0.1f;
        bool isRunning = isMoving && grounded;
        animator.SetBool("isRunning", isRunning);

        if (isMoving)
            sr.flipX = moveInput.x > 0;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * stats.moveSpeed, rb.linearVelocity.y);
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground") || other.gameObject.CompareTag("Hazard"))
        {
            grounded = true;
            if (JuiceManager.Instance != null)
                JuiceManager.Instance.PlayLandingDust(transform.position);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            CoinPickup coin = other.GetComponent<CoinPickup>();
            int amount = coin != null ? coin.GetValue() : 1;

            if (JuiceManager.Instance != null)
                JuiceManager.Instance.PlayPickupParticles(other.transform.position);
            
            coinsCollected += amount;
            UpdateCoinUI();

            if (coinSound != null && audioSource != null)
                AudioHelper.PlayRandomPitch(audioSource, coinSound);
            Destroy(other.gameObject);
        }
    }

    public void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = ": " + coinsCollected;
    }
}