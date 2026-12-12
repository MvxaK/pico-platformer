using UnityEngine;

public class BossProjectile : Hazard
{
    public float rotationSpeed = -360f;
    public Vector2 direction = Vector2.left;
    [SerializeField] private Color piercingColor = new Color(1f, 0.35f, 0.2f, 1f);

    private float speed = 6f;
    private int damage = 1;
    private float lifeTime = 4f;
    private float timer;
    private bool ignoreGround = false;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Init(Vector2 dir, EnemyStats stats, float speedMultiplier = 1f, bool piercing = false)
    {
        direction = dir.normalized;
        speed = (stats != null ? stats.projectileSpeed : 6f) * speedMultiplier;
        damage = stats != null ? stats.damage : 1;
        ignoreGround = piercing;
        timer = lifeTime;

        if (sr != null)
            sr.color = piercing ? piercingColor : Color.white;
    }

    void OnEnable()
    {
        timer = lifeTime;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        timer -= Time.deltaTime;
        if (timer <= 0f)
            GetComponent<PooledObject>()?.Release();
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponentInParent<Health>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);

            GetComponent<PooledObject>()?.Release();
            return;
        }

        if (ignoreGround || lifeTime - timer < 0.25f) return;

        if (other.CompareTag("Ground"))
            GetComponent<PooledObject>()?.Release();
    }
}