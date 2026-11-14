using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyStats", menuName = "Game Data/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [Header("Common stats")]
    public int maxHealth = 3;
    public int damage = 1;
    public float visionRange = 6f;
    public float windUpTime = 0.5f;
    public float cooldownTime = 1.5f;

    [Header("Speed")]
    public float patrolOrRetreatSpeed = 2f;
    public float chaseSpeed = 6f;
    public float dashSpeed = 15f;

    [Header("Archetype stats")]
    public float visionAngle = 45f;
    public float attackOrSafeRange = 1.5f;
    public float dashDuration = 0.5f;
    public float projectileSpeed = 5f;

}