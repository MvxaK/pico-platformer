using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class Boss : MonoBehaviour
{
    public int maxHp = 10;
    private int currentHp;
    public Slider hpSlider;
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public float attackCooldown = 4f;
    private float attackTimer;
    private SpriteRenderer sr;
    public Sprite defaultSprite;
    public Sprite attackSprite;
    public float mouthOpenTime = 0.3f;
    public float floatSpeed = 2f;
    public float floatAmplitude = 0.5f;
    private Vector3 startPos;
    public AudioClip hitSound;
    public AudioClip shootSound;
    private AudioSource audioSource;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        currentHp = maxHp;

        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHp;
            hpSlider.value = currentHp;
        }

        attackTimer = attackCooldown;

        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + new Vector3(0, Mathf.Sin(Time.time * floatSpeed) * floatAmplitude, 0);

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0)
        {
            StartCoroutine(AttackRoutine());

            if (currentHp < maxHp / 2)
                attackTimer = attackCooldown / 2f;
            else
                attackTimer = attackCooldown;
        }
    }

    IEnumerator AttackRoutine()
    {
        Vector3 originalScale = transform.localScale;

        audioSource.PlayOneShot(shootSound);

        transform.localScale = originalScale * 1.15f;

        yield return new WaitForSeconds(0.25f);

        sr.sprite = attackSprite;
        SpawnSpreadProjectiles();

        yield return new WaitForSeconds(mouthOpenTime);

        sr.sprite = defaultSprite;
        transform.localScale = originalScale;
    }

    void SpawnSpreadProjectiles()
    {
        GameObject p1 = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        p1.GetComponent<Projectile>().direction = Vector2.left;

        GameObject p2 = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        p2.GetComponent<Projectile>().direction = new Vector2(-1f, 0.35f).normalized;

        GameObject p3 = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        p3.GetComponent<Projectile>().direction = new Vector2(-1f, 0.15f).normalized;

        GameObject p4 = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        p4.GetComponent<Projectile>().direction = new Vector2(-1f, -0.15f).normalized;

        GameObject p5 = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
        p5.GetComponent<Projectile>().direction = new Vector2(-1f, -0.35f).normalized;
    }

    IEnumerator FlashRoutine()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    public void TakeDamage()
    {
        currentHp--;
        audioSource.PlayOneShot(hitSound);

        UpdateUI();

        if (currentHp <= 0)
        {
            SceneManager.LoadScene("Win");
        }
        else
        {
            StartCoroutine(FlashRoutine());
        }
    }

    void UpdateUI()
    {
        if (hpSlider != null)
            hpSlider.value = currentHp;
    }
}