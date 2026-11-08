using System.Collections;
using UnityEngine;

public class PatrollerEnemy : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }
    public State currentState = State.Patrol;

    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4f;

    [SerializeField] private float visionRange = 6f;
    [SerializeField] private float visionAngle = 45f;
    [SerializeField] private LayerMask obstacleMask;
    
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float windUpTime = 0.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private AudioClip windUpSound;
    [SerializeField] private AudioClip attackSound;
    private AudioSource audioSource;

    private int currentWaypointIndex = 0;
    private Transform player;
    private SpriteRenderer sr;
    private bool isAttacking = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isAttacking)
            return;

        switch (currentState)
        {
            case State.Patrol:
                PatrolLogic();
                if (CanSeePlayer()) currentState = State.Chase;
                break;

            case State.Chase:
                ChaseLogic();
                if (!CanSeePlayer()) currentState = State.Patrol;
                else if (Vector2.Distance(transform.position, player.position) <= attackRange)
                    StartCoroutine(AttackRoutine());
                break;
        }
    }

    private void PatrolLogic()
    {
        Transform target = waypoints[currentWaypointIndex];
        MoveTowards(target.position, patrolSpeed);

        if (Mathf.Abs(transform.position.x - target.position.x) < 0.2f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    private void ChaseLogic()
    {
        float dirX = Mathf.Sign(player.position.x - transform.position.x);
        
        Vector2 groundCheckPos = new Vector2(transform.position.x + (dirX * 1f), transform.position.y);
        RaycastHit2D groundHit = Physics2D.Raycast(groundCheckPos, Vector2.down, 2f, obstacleMask);
        
        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, new Vector2(dirX, 0), 1f, obstacleMask);

        if (groundHit.collider != null && wallHit.collider == null)
        {
            MoveTowards(player.position, chaseSpeed);
        }
    }

    private void MoveTowards(Vector2 targetPos, float speed)
    {
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(targetPos.x, transform.position.y), speed * Time.deltaTime);
        
        if (direction.x != 0)
            transform.localScale = new Vector3(Mathf.Sign(direction.x), 1, 1);
    }

    private bool CanSeePlayer()
    {
        if (!sr.isVisible) 
            return false;

        Vector2 dirToPlayer = player.position - transform.position;
        float distance = dirToPlayer.magnitude;

        if (distance > visionRange) 
            return false;

        Vector2 facingDir = new Vector2(transform.localScale.x, 0);
        if (Vector2.Angle(facingDir, dirToPlayer) > visionAngle) 
            return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, dirToPlayer.normalized, distance, obstacleMask);
        return hit.collider == null;
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        currentState = State.Attack;
        
        sr.color = Color.red; 
        if (windUpSound != null) audioSource.PlayOneShot(windUpSound);
        yield return new WaitForSeconds(windUpTime);

        sr.color = Color.white;
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
        
        if (Vector2.Distance(transform.position, player.position) <= attackRange)
            player.GetComponent<Health>().TakeDamage(1);
        

        yield return new WaitForSeconds(attackCooldown);
        
        isAttacking = false;
        currentState = State.Patrol;
    }
}