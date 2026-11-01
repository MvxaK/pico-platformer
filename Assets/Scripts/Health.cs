using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public bool invincible;
    private Renderer[] objRenderers;
    public Image[] hearts;
    public int hp = 3;
    public int maxHp = 3;

    public AudioClip hurtClip;
    public AudioClip healClip;
    private AudioSource src;

    void Start()
    {
        objRenderers = GetComponentsInChildren<Renderer>();
        src = GetComponent<AudioSource>();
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

        for (int i = 0; i < 10; i++)
        {
            foreach (Renderer r in objRenderers)
            {
                if (r != null)
                    r.enabled = !r.enabled;
            }
            yield return new WaitForSeconds(0.15f);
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
        if (healClip != null && src != null)
            src.PlayOneShot(healClip);

        if (hp >= maxHp) return;

        hp += amount;
        if (hp > maxHp)
            hp = maxHp;

        UpdateHealthUI();
    }

    public void TakeDamage(int dmg)
    {
        if (invincible)
            return;

        hp -= dmg;
        UpdateHealthUI();

        if (hurtClip != null && src != null)
            src.PlayOneShot(hurtClip);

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