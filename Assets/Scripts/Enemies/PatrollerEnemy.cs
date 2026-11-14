using System.Collections;
using UnityEngine;

public class PatrollerEnemy : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }
    public State currentState = State.Patrol;

    [SerializeField] private EnemyStats stats;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private AudioClip windUpSound;
    [SerializeField] private AudioClip attackSound;

    private Vector2[] waypointPositions;
    private AudioSource audioSource;
    private int currentWaypointIndex = 0;
    private Transform player;
    private SpriteRenderer sr;
    private bool isAttacking = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (waypointPositions == null || waypointPositions.Length == 0)
        {
            waypointPositions = new Vector2[] 
            { 
                (Vector2)transform.position + Vector2.left * 2f, 
                (Vector2)transform.position + Vector2.right * 2f 
            };
        }
    }

    public void SetWaypoints(Vector2[] points)
    {
        if (points != null && points.Length > 0)
        {
            waypointPositions = points;
            currentWaypointIndex = 0;
        }
    }

    void Update()
    {
        if (isAttacking || player == null) return;

        switch (currentState)
        {
            case State.Patrol:
                PatrolLogic();
                if (CanSeePlayer()) currentState = State.Chase;
                break;

            case State.Chase:
                ChaseLogic();
                if (!CanSeePlayer()) currentState = State.Patrol;
                else if (Vector2.Distance(transform.position, player.position) <= stats.attackOrSafeRange)
                    StartCoroutine(AttackRoutine());
                break;
        }
    }

    private void PatrolLogic()
    {
        if (waypointPositions == null || waypointPositions.Length == 0) return;

        Vector2 target = waypointPositions[currentWaypointIndex];
        MoveTowards(target, stats.patrolOrRetreatSpeed);

        if (Mathf.Abs(transform.position.x - target.x) < 0.2f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypointPositions.Length;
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
            MoveTowards(player.position, stats.chaseSpeed);
        }
    }

    private void MoveTowards(Vector2 targetPos, float speed)
    {
        float diffX = targetPos.x - transform.position.x;
        if (Mathf.Abs(diffX) < 0.01f) return;

        transform.position = Vector2.MoveTowards(
            transform.position, 
            new Vector2(targetPos.x, transform.position.y), 
            speed * Time.deltaTime
        );
        
        transform.localScale = new Vector3(Mathf.Sign(diffX), 1, 1);
    }

    private bool CanSeePlayer()
    {
        if (!sr.isVisible) return false;

        Vector2 dirToPlayer = player.position - transform.position;
        float distance = dirToPlayer.magnitude;

        if (distance > stats.visionRange) return false;

        Vector2 facingDir = new Vector2(transform.localScale.x, 0);
        if (Vector2.Angle(facingDir, dirToPlayer) > stats.visionAngle) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, dirToPlayer.normalized, distance, obstacleMask);
        return hit.collider == null;
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        currentState = State.Attack;
        
        sr.color = Color.red; 
        if (windUpSound != null) audioSource.PlayOneShot(windUpSound);
        yield return new WaitForSeconds(stats.windUpTime);

        sr.color = Color.white;
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
        
        if (Vector2.Distance(transform.position, player.position) <= stats.attackOrSafeRange)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.TakeDamage(stats.damage);
        }

        yield return new WaitForSeconds(stats.cooldownTime);
        
        isAttacking = false;
        currentState = State.Patrol;
    }
}