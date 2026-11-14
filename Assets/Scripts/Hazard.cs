using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] protected ItemData itemData;

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
                OnHitPlayer(playerHealth);
        }
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
                OnHitPlayer(playerHealth);
        }
    }

    protected virtual void OnHitPlayer(Health player)
    {
        int dmg = itemData != null ? itemData.value : 1;
        player.TakeDamage(dmg);
    }
}