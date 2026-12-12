using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    [SerializeField] private bool completeLevelOnDeath = true;

    public Transform shootPoint;
    public Sprite defaultSprite;
    public Sprite attackSprite;
    public float mouthOpenTime = 0.3f;
    public float floatSpeed = 2f;
    public float floatAmplitude = 0.4f;
    public float patrolRangeX = 5f;
    public AudioClip shootSound;

    private float attackTimer;
    private SpriteRenderer sr;
    private Vector3 startPos;
    private AudioSource audioSource;
    private EnemyHealth health;
    private Transform player;
    private int attackCounter;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        health = GetComponent<EnemyHealth>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        if (health != null)
            health.OnDied += HandleBossDied;

        attackTimer = stats != null ? stats.cooldownTime * 0.5f : 1.5f;
        startPos = transform.position;
    }

    void OnDestroy()
    {
        if (health != null)
            health.OnDied -= HandleBossDied;
    }

    private void HandleBossDied()
    {
        if (completeLevelOnDeath)
            FindFirstObjectByType<LevelLoader>()?.CompleteCurrentLevel();
    }

    void Update()
    {
        bool enraged = health != null && health.IsHalfHp;
        float speedMultiplier = enraged ? 1.5f : 1f;
        float moveSpeed = (stats != null && stats.patrolOrRetreatSpeed > 0f) ? stats.patrolOrRetreatSpeed : 2.2f;

        float offsetX = Mathf.Sin(Time.time * moveSpeed * 0.5f * speedMultiplier) * patrolRangeX;
        float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = startPos + new Vector3(offsetX, offsetY, 0f);

        if (player == null) return;

        if (sr != null)
            sr.flipX = player.position.x > transform.position.x;

        float range = stats != null ? stats.visionRange : 12f;
        if (Vector2.Distance(transform.position, player.position) > range)
            return;

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            attackCounter++;
            if (enraged && attackCounter % 2 == 0)
                StartCoroutine(BurstAttackRoutine());
            else
                StartCoroutine(SpreadAttackRoutine());

            float baseCooldown = stats != null ? stats.cooldownTime : 3.2f;
            attackTimer = enraged ? baseCooldown * 0.65f : baseCooldown;
        }
    }

    IEnumerator SpreadAttackRoutine()
    {
        Vector3 originalScale = transform.localScale;
        float windUp = stats != null ? stats.windUpTime : 0.25f;

        if (shootSound != null && audioSource != null)
            audioSource.PlayOneShot(shootSound);

        transform.localScale = originalScale * 1.15f;
        yield return new WaitForSeconds(windUp);

        if (sr != null && attackSprite != null) sr.sprite = attackSprite;
        SpawnAimedSpread(health != null && health.IsHalfHp ? 5 : 3, 18f);

        yield return new WaitForSeconds(mouthOpenTime);

        if (sr != null && defaultSprite != null) sr.sprite = defaultSprite;
        transform.localScale = originalScale;
    }

    IEnumerator BurstAttackRoutine()
    {
        Vector3 originalScale = transform.localScale;
        transform.localScale = originalScale * 1.12f;

        for (int i = 0; i < 3; i++)
        {
            if (shootSound != null && audioSource != null)
                audioSource.PlayOneShot(shootSound);

            if (sr != null && attackSprite != null) sr.sprite = attackSprite;
            SpawnSingleAimedProjectile(1.25f, true);

            yield return new WaitForSeconds(0.18f);
            if (sr != null && defaultSprite != null) sr.sprite = defaultSprite;
            yield return new WaitForSeconds(0.12f);
        }

        transform.localScale = originalScale;
    }

    private Vector2 GetDirectionToPlayer()
    {
        if (player == null) return Vector2.left;
        Vector2 dir = (player.position - shootPoint.position).normalized;
        return dir.sqrMagnitude > 0.001f ? dir : Vector2.left;
    }

    private void SpawnAimedSpread(int count, float stepAngleDegrees)
    {
        Vector2 baseDir = GetDirectionToPlayer();
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - stepAngleDegrees * (count - 1) * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float angleRad = (startAngle + stepAngleDegrees * i) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            SpawnProjectile(dir, 1f, false);
        }
    }

    private void SpawnSingleAimedProjectile(float speedMultiplier, bool piercing)
    {
        SpawnProjectile(GetDirectionToPlayer(), speedMultiplier, piercing);
    }

    private void SpawnProjectile(Vector2 dir, float speedMultiplier, bool piercing)
    {
        GameObject p = PoolManager.Instance.bossProjectilePool.Spawn(shootPoint.position, Quaternion.identity);
        BossProjectile projScript = p.GetComponent<BossProjectile>();
        if (projScript != null)
            projScript.Init(dir, stats, speedMultiplier, piercing);
    }
}