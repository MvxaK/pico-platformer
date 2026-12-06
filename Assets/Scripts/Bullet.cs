using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float direction = 1f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        if (rb != null)
            rb.linearVelocity = new Vector2(direction * 12f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Boss boss = other.GetComponent<Boss>();
        if (boss != null)
        {
            boss.TakeDamage();
            GetComponent<PooledObject>().Release();
            return;
        }

        if (other.CompareTag("Ground"))
            GetComponent<PooledObject>().Release();
    }
}