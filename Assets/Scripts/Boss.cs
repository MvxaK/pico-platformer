using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Boss : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public Sprite defaultSprite;
    public Sprite attackSprite;
    public float mouthOpenTime = 0.3f;
    public float floatSpeed = 2f;
    public float floatAmplitude = 0.5f;
    public AudioClip hitSound;
    public AudioClip shootSound;

    private int currentHp;
    private float attackTimer;
    public Slider hpSlider;
    private SpriteRenderer sr;
    private Vector3 startPos;
    private AudioSource audioSource;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        currentHp = stats != null ? stats.maxHealth : 10;
        attackTimer = stats != null ? stats.cooldownTime : 4f;
        startPos = transform.position;

        if (hpSlider != null)
        {
            hpSlider.maxValue = currentHp;
            hpSlider.value = currentHp;
        }
    }

    void Update()
    {
        transform.position = startPos + new Vector3(0, Mathf.Sin(Time.time * floatSpeed) * floatAmplitude, 0);

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0)
        {
            StartCoroutine(AttackRoutine());

            float baseCooldown = stats != null ? stats.cooldownTime : 4f;
            int maxHp = stats != null ? stats.maxHealth : 10;

            attackTimer = (currentHp < maxHp / 2) ? baseCooldown / 2f : baseCooldown;
        }
    }

    IEnumerator AttackRoutine()
    {
        Vector3 originalScale = transform.localScale;
        float windUp = stats != null ? stats.windUpTime : 0.25f;

        if (shootSound != null) audioSource.PlayOneShot(shootSound);
        transform.localScale = originalScale * 1.15f;

        yield return new WaitForSeconds(windUp);

        sr.sprite = attackSprite;
        SpawnSpreadProjectiles();

        yield return new WaitForSeconds(mouthOpenTime);

        sr.sprite = defaultSprite;
        transform.localScale = originalScale;
    }

    void SpawnSpreadProjectiles()
    {
        Vector2[] dirs = new Vector2[]
        {
            Vector2.left,
            new Vector2(-1f, 0.35f).normalized,
            new Vector2(-1f, 0.15f).normalized,
            new Vector2(-1f, -0.15f).normalized,
            new Vector2(-1f, -0.35f).normalized
        };

        float projSpeed = stats != null ? stats.projectileSpeed : 5f;
        int projDamage = stats != null ? stats.damage : 1;

        foreach (Vector2 dir in dirs)
        {
            GameObject p = PoolManager.Instance.bossProjectilePool.Spawn(shootPoint.position, Quaternion.identity);
            BossProjectile projScript = p.GetComponent<BossProjectile>();
            if (projScript != null)
            {
                projScript.direction = dir;
                projScript.speed = projSpeed;
                projScript.damage = projDamage;
            }
        }
    }

    public void TakeDamage()
    {
        currentHp--;

        GetComponent<HitFlash>()?.TriggerFlash();

        if (hitSound != null)
            AudioHelper.PlayRandomPitch(audioSource, hitSound);

        if (JuiceManager.Instance != null)
        {
            JuiceManager.Instance.PlayHitParticles(transform.position);
            JuiceManager.Instance.ShakeScreen(0.35f);
        }

        UpdateUI();

        if (currentHp <= 0)
        {
            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.PlayDeathParticles(transform.position);
                JuiceManager.Instance.DoHitStop(0.05f);
            }

            if (hpSlider != null)
                hpSlider.gameObject.SetActive(false);

            LevelLoader loader = FindFirstObjectByType<LevelLoader>();
            if (loader != null)
                loader.CompleteCurrentLevel();

            Destroy(gameObject);
        }
    }

    void UpdateUI()
    {
        if (hpSlider != null)
            hpSlider.value = currentHp;
    }
}