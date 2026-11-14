using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public enum SpawnType { Player, Goal, Enemy }
    
    public SpawnType type;
    public GameObject enemyPrefab;
    public Transform[] patrolWaypoints;

    void OnDrawGizmos()
    {
        switch (type)
        {
            case SpawnType.Player: Gizmos.color = Color.green; break;
            case SpawnType.Goal:   Gizmos.color = Color.blue; break;
            case SpawnType.Enemy:  Gizmos.color = Color.red; break;
        }
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}