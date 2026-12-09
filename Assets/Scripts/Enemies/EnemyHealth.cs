using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private bool isBoss = false;

    private int currentHp;
    private AudioSource audioSource;
    private HitFlash hitFlash;

    public event Action OnDied;
    public bool IsHalfHp => currentHp <= (stats != null ? stats.maxHealth / 2 : 5);

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        hitFlash = GetComponent<HitFlash>();
        currentHp = stats != null ? stats.maxHealth : 3;

        if (hpSlider != null)
        {
            hpSlider.maxValue = currentHp;
            hpSlider.value = currentHp;
        }
    }

    public void TakeDamage(int damage = 1)
    {
        if (currentHp <= 0) return;

        currentHp -= damage;
        hitFlash?.TriggerFlash();

        if (JuiceManager.Instance != null)
        {
            JuiceManager.Instance.PlayHitParticles(transform.position);
            JuiceManager.Instance.ShakeScreen(isBoss ? 0.35f : 0.15f);
        }

        if (hpSlider != null)
            hpSlider.value = currentHp;

        if (currentHp <= 0)
        {
            Die();
            return;
        }

        if (hitSound != null && audioSource != null)
            AudioHelper.PlayRandomPitch(audioSource, hitSound);
    }

    private void Die()
    {
        if (JuiceManager.Instance != null)
        {
            JuiceManager.Instance.PlayDeathParticles(transform.position);
            if (isBoss)
                JuiceManager.Instance.DoHitStop(0.05f);
        }

        if (hpSlider != null)
            hpSlider.gameObject.SetActive(false);

        OnDied?.Invoke();
        Destroy(gameObject);
    }
}