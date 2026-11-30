using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    public bool invincible;
    public Image[] hearts;
    public int hp;
    public AudioClip hurtClip;
    public AudioClip healClip;
    private AudioSource audioSource;

    void Start()
    {
        hp = stats.maxHealth;
        audioSource = GetComponent<AudioSource>();
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = (i < hp);
        }
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        float invincibilityDuration = stats.invincibilityFlashes * stats.invincibilityStepDelay;
        yield return new WaitForSeconds(invincibilityDuration);
        invincible = false;
    }

    public void Heal(int amount)
    {
        if (healClip != null && audioSource != null)
            AudioHelper.PlayRandomPitch(audioSource, healClip);

        if (hp >= stats.maxHealth) return;

        if (JuiceManager.Instance != null)
            JuiceManager.Instance.PlayPickupParticles(transform.position);

        hp += amount;
        if (hp > stats.maxHealth)
            hp = stats.maxHealth;

        UpdateHealthUI();
    }

    public void TakeDamage(int dmg)
    {
        if (invincible)
            return;

        hp -= dmg;
        UpdateHealthUI();

        GetComponent<HitFlash>()?.TriggerFlash();

        if (hurtClip != null && audioSource != null)
            AudioHelper.PlayRandomPitch(audioSource, hurtClip);

        if (hp <= 0)
        {
            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.PlayDeathParticles(transform.position);
                JuiceManager.Instance.ShakeScreen(0.85f, 0.25f);
            }
            GameUIManager.Instance.ShowGameOver();
        }
        else
        {
            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.PlayHitParticles(transform.position);

                if (dmg >= 2)
                {
                    JuiceManager.Instance.ShakeScreen(0.85f, 0.25f);
                    JuiceManager.Instance.DoHitStop(0.06f);
                }
                else
                {
                    JuiceManager.Instance.ShakeScreen(0.15f, 0.08f);
                }
            }
            StartCoroutine(Invincibility());
        }
    }
}