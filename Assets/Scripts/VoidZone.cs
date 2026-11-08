using UnityEngine;

public class VoidZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(9999); 
            }
        }
        else
        {
            Destroy(other.gameObject);
        }
    }
}