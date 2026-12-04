using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string localizationTable = "UI_Strings";
    [SerializeField] private LevelData[] levels;

    [SerializeField] private GameObject[] menuPanels;
    [SerializeField] private GameObject defaultPanel;
    [SerializeField] private GameObject confirmResetPanel;

    [SerializeField] private Button[] levelButtons;
    [SerializeField] private TextMeshProUGUI[] levelScoreTexts;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void OnLocaleChanged(Locale locale)
    {
        RefreshMenuUI();
    }

    void Start()
    {
        if (confirmResetPanel != null)
            confirmResetPanel.SetActive(false);

        ShowPanel(defaultPanel);
    }

    public void ShowPanel(GameObject targetPanel)
    {
        foreach (GameObject panel in menuPanels)
        {
            if (panel != null)
                panel.SetActive(panel == targetPanel);
        }

        RefreshMenuUI();
    }

    public void SetPopupActive(GameObject popupPanel, bool isActive)
    {
        if (popupPanel != null)
            popupPanel.SetActive(isActive);
    }

    public void RefreshMenuUI()
    {
        if (SaveSystem.Instance == null) return;

        int unlocked = SaveSystem.Instance.Data.unlockedLevel;
        string bestFormat = LocalizationSettings.StringDatabase.GetLocalizedString(localizationTable, "best");
        string lockedText = LocalizationSettings.StringDatabase.GetLocalizedString(localizationTable, "lock");

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNum = i + 1;
            bool isUnlocked = levelNum <= unlocked;

            levelButtons[i].interactable = isUnlocked;

            if (levelScoreTexts != null && i < levelScoreTexts.Length && levelScoreTexts[i] != null)
            {
                levelScoreTexts[i].text = isUnlocked ? string.Format(bestFormat, SaveSystem.Instance.Data.bestScores[i]) : lockedText;
            }
        }

        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(SaveSystem.Instance.Data.musicVolume);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(SaveSystem.Instance.Data.sfxVolume);
    }

    public void PlayLevel(int levelArrayIndex)
    {
        if (levelArrayIndex >= 0 && levelArrayIndex < levels.Length)
        {
            LevelLoader.SelectedLevel = levels[levelArrayIndex];
            SceneManager.LoadScene(gameSceneName);
        }
    }

    public void OnMusicVolumeChanged(float value)
    {
        if (SaveSystem.Instance != null)
            SaveSystem.Instance.SetMusicVolume(value);
    }

    public void OnSFXVolumeChanged(float value)
    {
        if (SaveSystem.Instance != null)
            SaveSystem.Instance.SetSFXVolume(value);
    }

    public void OpenResetConfirm()
    {
        SetPopupActive(confirmResetPanel, true);
    }

    public void ConfirmResetProgress()
    {
        if (SaveSystem.Instance != null)
            SaveSystem.Instance.ResetProgress();

        SetPopupActive(confirmResetPanel, false);
        RefreshMenuUI();
    }

    public void CancelResetProgress()
    {
        SetPopupActive(confirmResetPanel, false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}