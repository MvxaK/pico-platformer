using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Localization.Settings;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryScoreText;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    private bool isLevelEnded = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    public void SetPaused(bool paused)
    {
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;

        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.SetPausedSnapshot(paused);

        if (paused && SaveSystem.Instance != null)
            SaveSystem.Instance.SaveGame();
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void ShowGameOver()
    {
        if (isLevelEnded) return;
        isLevelEnded = true;

        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.SetPausedSnapshot(true);

        if (sfxSource != null && loseSound != null)
            sfxSource.PlayOneShot(loseSound);
    }

    public void ShowVictory(int coinsCollected)
    {
        if (isLevelEnded) return;
        isLevelEnded = true;

        Time.timeScale = 0f;
        if (victoryPanel != null) victoryPanel.SetActive(true);

        if (victoryScoreText != null)
        {
            string localizedCoins = LocalizationSettings.StringDatabase.GetLocalizedString("UI_Strings", "coins");
            victoryScoreText.text = string.Format(localizedCoins, coinsCollected);
        }

        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.SetPausedSnapshot(true);

        if (sfxSource != null && winSound != null)
            sfxSource.PlayOneShot(winSound);
    }

    public void OnNextLevelButton()
    {
        Time.timeScale = 1f;

        LevelLoader loader = FindFirstObjectByType<LevelLoader>();

        if (AdsManager.Instance != null)
        {
            AdsManager.Instance.TryShowInterstitialBetweenLevels(() =>
            {
                if (loader != null)
                    loader.LoadNextLevelOrWin();
            });
        }
        else
        {
            if (loader != null)
                loader.LoadNextLevelOrWin();
        }
    }

    public void OnRestartButton()
    {
        if (JuiceManager.Instance != null)
            JuiceManager.Instance.StopAllEffects();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenuButton()
    {
        if (JuiceManager.Instance != null)
            JuiceManager.Instance.StopAllEffects();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}