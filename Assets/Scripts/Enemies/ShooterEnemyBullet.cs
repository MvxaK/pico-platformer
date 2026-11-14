using UnityEngine;

public class ShooterEnemyBullet : MonoBehaviour
{
    private int damage = 1;
    public void SetDamage(int dmg)
    {
        damage = dmg;
    }

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
            
            Destroy(gameObject);
        }
        
        if (other.CompareTag("Ground"))
            Destroy(gameObject);
    }
}