using UnityEngine;

public class BossProjectile : Hazard
{
    [HideInInspector] public float speed = 5f;
    [HideInInspector] public int damage = 1;
    public float rotationSpeed = -360f;
    public Vector2 direction = Vector2.left;

    void Start()
    {
        
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    protected override void OnHitPlayer(Health player)
    {
        player.TakeDamage(damage);
        GetComponent<PooledObject>().Release();
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);

        if (other.CompareTag("Ground"))
            GetComponent<PooledObject>().Release();
    }
}