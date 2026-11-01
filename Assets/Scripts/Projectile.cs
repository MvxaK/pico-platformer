using UnityEngine;

public class Projectile : Hazard
{
    public float speed = 5f;
    public float rotationSpeed = -360f;
    public Vector2 direction = Vector2.left;

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    protected override void OnHitPlayer(Health player)
    {
        player.TakeDamage(1);
        Destroy(gameObject);
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);

        if (other.CompareTag("Ground"))
            Destroy(gameObject);
        
    }
}