using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    public SimplePool playerBulletPool;
    public SimplePool bossProjectilePool;
    public SimplePool enemyBulletPool;

    void Awake()
    {
        Instance = this;
    }
}