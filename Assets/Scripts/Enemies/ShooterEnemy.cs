using System.Collections;
using UnityEngine;

public class ShooterEnemy : MonoBehaviour
{
    public enum State { Idle, Aim, Cooldown }
    public State currentState = State.Idle;

    [SerializeField] private float triggerRange = 8f;
    [SerializeField] private float aimTime = 0.6f;
    [SerializeField] private float cooldownTime = 1.5f;
    [SerializeField] private GameObject projectilePrefab;

    [SerializeField] private float safeDistance = 3f;
    [SerializeField] private float retreatSpeed = 2.5f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private AudioClip windUpSound;
    [SerializeField] private AudioClip attackSound;
    private AudioSource audioSource;

    private Transform player;
    private SpriteRenderer sr;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (currentState == State.Idle)
        {
            LookAtPlayer();

            if (sr.isVisible)
            {
                float distance = Vector2.Distance(transform.position, player.position);

                if (distance < safeDistance)
                    Retreat();
                
                else if (distance <= triggerRange)
                    StartCoroutine(ShootSequence());
                
            }
        }
    }

    private IEnumerator ShootSequence()
    {
        currentState = State.Aim;

        sr.color = Color.yellow;
        if (windUpSound != null) audioSource.PlayOneShot(windUpSound);

        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        transform.localScale = new Vector3(Mathf.Sign(dirToPlayer.x), 1, 1);
        
        LookAtPlayer();
        yield return new WaitForSeconds(aimTime);

        sr.color = Color.white;
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
        if (projectilePrefab != null)
        {
            GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            bullet.GetComponent<Rigidbody2D>().linearVelocity = dirToPlayer * 5f; 
            bullet.transform.up = dirToPlayer;
        }

        currentState = State.Cooldown;
        yield return new WaitForSeconds(cooldownTime);
        
        currentState = State.Idle;
    }

    private void LookAtPlayer()
    {
        float dirX = player.position.x - transform.position.x;
        float faceDirection = -Mathf.Sign(dirX);
        transform.localScale = new Vector3(faceDirection, 1, 1);
    }

    private void Retreat()
    {
        float dirX = Mathf.Sign(transform.position.x - player.position.x);

        Vector2 groundCheckPos = new Vector2(transform.position.x + (dirX * 1f), transform.position.y);
        RaycastHit2D groundHit = Physics2D.Raycast(groundCheckPos, Vector2.down, 2f, groundMask);

        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, new Vector2(dirX, 0), 1f, groundMask);

        if (groundHit.collider != null && wallHit.collider == null)
            transform.Translate(new Vector3(dirX * retreatSpeed * Time.deltaTime, 0, 0));
        
    }
}