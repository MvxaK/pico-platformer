using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Shoot()
    {
        Quaternion bulletRotation = Quaternion.Euler(0, 0, -45f);
        GameObject bullet = Instantiate(bulletPrefab, transform.position, bulletRotation);

        float direction = sr.flipX ? 1f : -1f;

        bullet.GetComponent<Bullet>().direction = direction;
    }
}