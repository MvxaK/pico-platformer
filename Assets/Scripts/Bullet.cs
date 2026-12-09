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
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(1);
            GetComponent<PooledObject>().Release();
            return;
        }

        if (other.CompareTag("Ground"))
            GetComponent<PooledObject>().Release();
    }
}