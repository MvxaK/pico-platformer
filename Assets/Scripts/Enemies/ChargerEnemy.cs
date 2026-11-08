using System.Collections;
using UnityEngine;

public class ChargerEnemy : MonoBehaviour
{
    public enum State { Idle, WindUp, Dash, Stunned }
    public State currentState = State.Idle;

    [SerializeField] private float triggerRange = 6f;
    [SerializeField] private float windUpTime = 0.7f;
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.5f;
    [SerializeField] private float stunTime = 1f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private AudioClip windUpSound;
    [SerializeField] private AudioClip attackSound;
    private AudioSource audioSource;

    private Transform player;
    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (currentState == State.Idle)
        {
            LookAtPlayer();

            if (sr.isVisible && Vector2.Distance(transform.position, player.position) <= triggerRange)
            {
                if (Mathf.Abs(player.position.y - transform.position.y) < 1.5f)
                {
                    StartCoroutine(DashSequence());
                }
            }
        }
    }

    private IEnumerator DashSequence()
    {
        currentState = State.WindUp;
        
        float dirX = Mathf.Sign(player.position.x - transform.position.x);
        transform.localScale = new Vector3(-dirX, 1, 1);

        sr.color = new Color(1f, 0.5f, 0f);
        if (windUpSound != null) audioSource.PlayOneShot(windUpSound);
        yield return new WaitForSeconds(windUpTime);

        currentState = State.Dash;
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
        sr.color = Color.red;
        rb.linearVelocity = new Vector2(dirX * dashSpeed, rb.linearVelocity.y);
        
        yield return new WaitForSeconds(dashDuration);

        currentState = State.Stunned;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        sr.color = Color.gray;
        
        yield return new WaitForSeconds(stunTime);
        
        sr.color = Color.white;
        currentState = State.Idle;
    }

    private void LookAtPlayer()
    {
        float dirX = player.position.x - transform.position.x;
        float faceDirection = -Mathf.Sign(dirX);
        transform.localScale = new Vector3(faceDirection, 1, 1);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && currentState == State.Dash)
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }
}