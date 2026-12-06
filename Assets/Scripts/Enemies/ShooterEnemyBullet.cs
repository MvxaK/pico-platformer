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
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
            
            GetComponent<PooledObject>().Release();
        }
        
        if (other.CompareTag("Ground"))
            GetComponent<PooledObject>().Release();
    }
}