using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] protected ItemData itemData;
    [SerializeField] protected bool damageEnemies = true;
    [SerializeField] protected bool instantKillEnemies = true;

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        TryDamageTarget(other.gameObject);
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamageTarget(collision.gameObject);
    }

    private void TryDamageTarget(GameObject target)
    {
        if (target.CompareTag("Player"))
        {
            Health playerHealth = target.GetComponentInParent<Health>();
            if (playerHealth != null)
                OnHitPlayer(playerHealth);
            return;
        }

        if (damageEnemies)
        {
            EnemyHealth enemyHealth = target.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
                OnHitEnemy(enemyHealth);
        }
    }

    protected virtual void OnHitPlayer(Health player)
    {
        int dmg = itemData != null ? itemData.value : 1;
        player.TakeDamage(dmg);
    }

    protected virtual void OnHitEnemy(EnemyHealth enemy)
    {
        if (enemy.isBoss) return;

        int dmg = instantKillEnemies ? 9999 : (itemData != null ? itemData.value : 1);
        enemy.TakeDamage(dmg);
    }
}