using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string privacyPolicyUrl = "https://mvxak.github.io/pico-platformer/privacy.html";
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string localizationTable = "UI_Strings";
    [SerializeField] private LevelData[] levels;

    [SerializeField] private GameObject[] menuPanels;
    [SerializeField] private GameObject defaultPanel;
    [SerializeField] private GameObject confirmResetPanel;
    [SerializeField] private GameObject confirmUnlockPanel;
    [SerializeField] private GameObject languagePopupPanel;

    [SerializeField] private TextMeshProUGUI totalCoinsText;
    [SerializeField] private Button confirmPurchaseButton;
    [SerializeField] private int bonusLevelsCost = 20;

    [SerializeField] private Button[] levelButtons;
    [SerializeField] private TextMeshProUGUI[] levelScoreTexts;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private SaveSystem Save => SaveSystem.Instance;

    void OnEnable() => LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    private void OnLocaleChanged(Locale locale) => RefreshMenuUI();

    void Start()
    {
        ClosePopup(confirmResetPanel);
        ClosePopup(confirmUnlockPanel);
        ClosePopup(languagePopupPanel);
        ShowPanel(defaultPanel);
        AdsManager.Instance?.ShowMenuBanner();
    }

    public void ShowPanel(GameObject targetPanel)
    {
        foreach (GameObject panel in menuPanels)
            if (panel != null) panel.SetActive(panel == targetPanel);

        RefreshMenuUI();
    }

    public void OpenPopup(GameObject popup)
    {
        RefreshMenuUI();
        if (popup != null) popup.SetActive(true);
    }

    public void ClosePopup(GameObject popup)
    {
        if (popup != null) popup.SetActive(false);
    }

    public void OnWatchRewardedAdButton()
    {
        AdsManager.Instance?.ShowRewardedForCoins(RefreshMenuUI);
    }

    public void RefreshMenuUI()
    {
        if (Save == null) return;

        int unlocked = Save.Data.unlockedLevel;
        int coins = Save.Data.totalCoins;
        bool bonusUnlocked = Save.Data.bonusLevelsUnlocked;

        if (totalCoinsText != null)
            totalCoinsText.text = $": {coins}";

        if (confirmPurchaseButton != null)
            confirmPurchaseButton.interactable = (coins >= bonusLevelsCost);

        string bestFormat = LocalizationSettings.StringDatabase.GetLocalizedString(localizationTable, "best");
        string lockedText = LocalizationSettings.StringDatabase.GetLocalizedString(localizationTable, "lock");

        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool isBonus = IsBonusLevel(i);
            bool isUnlocked = isBonus ? bonusUnlocked : (i + 1 <= unlocked);

            levelButtons[i].interactable = isUnlocked || isBonus;

            if (levelScoreTexts != null && i < levelScoreTexts.Length && levelScoreTexts[i] != null)
            {
                levelScoreTexts[i].text = isUnlocked
                    ? string.Format(bestFormat, Save.Data.bestScores[i])
                    : lockedText;
            }
        }

        if (musicSlider != null) musicSlider.SetValueWithoutNotify(Save.Data.musicVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(Save.Data.sfxVolume);
    }

    private bool IsBonusLevel(int index) => index == 8 || index == 9;

    public void PlayLevel(int levelArrayIndex)
    {
        if (levelArrayIndex < 0 || levelArrayIndex >= levels.Length) return;

        if (IsBonusLevel(levelArrayIndex) && Save != null && !Save.Data.bonusLevelsUnlocked)
        {
            OpenPopup(confirmUnlockPanel);
            return;
        }

        LevelLoader.SelectedLevel = levels[levelArrayIndex];
        SceneManager.LoadScene(gameSceneName);
    }

    public void ConfirmUnlockBonusLevels()
    {
        if (Save != null && !Save.Data.bonusLevelsUnlocked && Save.Data.totalCoins >= bonusLevelsCost)
        {
            Save.Data.totalCoins -= bonusLevelsCost;
            Save.Data.bonusLevelsUnlocked = true;
            Save.SaveGame();
        }

        ClosePopup(confirmUnlockPanel);
        RefreshMenuUI();
    }

    public void ConfirmResetProgress()
    {
        Save?.ResetProgress();
        ClosePopup(confirmResetPanel);
        RefreshMenuUI();
    }

    public void OnMusicVolumeChanged(float value) => Save?.SetMusicVolume(value);
    public void OnSFXVolumeChanged(float value) => Save?.SetSFXVolume(value);
    public void QuitGame() => Application.Quit();

    public void OpenPrivacyPolicy()
    {
        Application.OpenURL(privacyPolicyUrl);
    }
}