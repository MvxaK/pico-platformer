using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject languagePopup;
    private bool isChanging = false;

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        if (SaveSystem.Instance != null)
            SetLanguage(SaveSystem.Instance.GetLanguageIndex(), closePopup: false);
    }
    
    public void SetLanguage(int localeIndex)
    {
        SetLanguage(localeIndex, closePopup: true);
    }

    private void SetLanguage(int localeIndex, bool closePopup)
    {
        if (isChanging) return;
        StartCoroutine(SetLocaleRoutine(localeIndex, closePopup));
    }

    private IEnumerator SetLocaleRoutine(int localeIndex, bool closePopup)
    {
        isChanging = true;
        yield return LocalizationSettings.InitializationOperation;

        if (localeIndex >= 0 && localeIndex < LocalizationSettings.AvailableLocales.Locales.Count)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeIndex];

            if (SaveSystem.Instance != null)
                SaveSystem.Instance.SetLanguageIndex(localeIndex);
        }

        if (closePopup && languagePopup != null)
            languagePopup.SetActive(false);

        isChanging = false;
    }
}