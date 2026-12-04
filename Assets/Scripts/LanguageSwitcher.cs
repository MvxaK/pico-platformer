using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageSwitcher : MonoBehaviour
{
    private bool isChanging = false;

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        if (SaveSystem.Instance != null)
            SetLanguage(SaveSystem.Instance.GetLanguageIndex());
    }

    public void SetLanguage(int localeIndex)
    {
        if (isChanging) return;
        StartCoroutine(SetLocaleRoutine(localeIndex));
    }

    private IEnumerator SetLocaleRoutine(int localeIndex)
    {
        isChanging = true;
        yield return LocalizationSettings.InitializationOperation;

        if (localeIndex >= 0 && localeIndex < LocalizationSettings.AvailableLocales.Locales.Count)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeIndex];

            if (SaveSystem.Instance != null)
                SaveSystem.Instance.SetLanguageIndex(localeIndex);
        }

        isChanging = false;
    }
}