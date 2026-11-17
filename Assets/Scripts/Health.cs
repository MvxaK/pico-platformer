using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    public bool invincible;
    private Renderer[] objRenderers;
    public Image[] hearts;
    public int hp;

    public AudioClip hurtClip;
    public AudioClip healClip;
    private AudioSource audioSource;

    void Start()
    {
        hp = stats.maxHealth;
        objRenderers = GetComponentsInChildren<Renderer>();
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

        for (int i = 0; i < stats.invincibilityFlashes; i++)
        {
            foreach (Renderer r in objRenderers)
            {
                if (r != null)
                    r.enabled = !r.enabled;
            }
            yield return new WaitForSeconds(stats.invincibilityStepDelay);
        }

        foreach (Renderer r in objRenderers)
        {
            if (r != null)
                r.enabled = true;
        }
        invincible = false;
    }

    public void Heal(int amount)
    {
        if (healClip != null && audioSource != null)
            AudioHelper.PlayRandomPitch(audioSource, healClip);

        if (hp >= stats.maxHealth) return;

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

        if (hurtClip != null && audioSource != null)
            AudioHelper.PlayRandomPitch(audioSource, hurtClip);

        if (hp <= 0)
            GameOver();
        else
            StartCoroutine(Invincibility());
    }

    public void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}