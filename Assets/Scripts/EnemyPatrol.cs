using UnityEngine;

public class EnemyPatrol : Hazard
{
    public float speed = 2f;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int direction = -1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);

        if (other.CompareTag("TurnPoint"))
        {
            direction *= -1;
            sr.flipX = direction > 0;
        }
    }
}