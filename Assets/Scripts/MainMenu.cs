using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private LevelData[] levels;

    [SerializeField] private Button[] levelButtons;
    [SerializeField] private TextMeshProUGUI[] levelScoreTexts;

    [SerializeField] private Slider volumeSlider;
    [SerializeField] private GameObject confirmResetPanel;

    void Start()
    {
        if (confirmResetPanel != null)
            confirmResetPanel.SetActive(false);

        RefreshMenuUI();
    }

    public void RefreshMenuUI()
    {
        if (SaveSystem.Instance == null) return;

        int unlocked = SaveSystem.Instance.Data.unlockedLevel;

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNum = i + 1;
            bool isUnlocked = levelNum <= unlocked;

            levelButtons[i].interactable = isUnlocked;

            if (levelScoreTexts != null && i < levelScoreTexts.Length && levelScoreTexts[i] != null)
            {
                levelScoreTexts[i].text = isUnlocked ? $"Best: {SaveSystem.Instance.Data.bestScores[i]}" : "Locked";
            }
        }

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(SaveSystem.Instance.Data.musicVolume);
        }
    }

    public void PlayLevel(int levelArrayIndex)
    {
        if (levelArrayIndex >= 0 && levelArrayIndex < levels.Length)
        {
            LevelLoader.SelectedLevel = levels[levelArrayIndex];
            SceneManager.LoadScene(gameSceneName);
        }
    }

    public void OnVolumeChanged(float value)
    {
        if (SaveSystem.Instance != null)
            SaveSystem.Instance.SetMusicVolume(value);
    }

    public void OpenResetConfirm()
    {
        if (confirmResetPanel != null)
            confirmResetPanel.SetActive(true);
    }

    public void ConfirmResetProgress()
    {
        if (SaveSystem.Instance != null)
            SaveSystem.Instance.ResetProgress();

        if (confirmResetPanel != null)
            confirmResetPanel.SetActive(false);

        RefreshMenuUI();
    }

    public void CancelResetProgress()
    {
        if (confirmResetPanel != null)
            confirmResetPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}