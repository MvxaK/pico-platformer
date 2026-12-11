using System;
using System.IO;
using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class GameSaveData
{
    public int unlockedLevel = 1;
    public int[] bestScores = new int[11];
    public int totalCoins = 0;
    public bool bonusLevelsUnlocked = false;
    public float musicVolume = 0.5f;
    public float sfxVolume = 0.5f;
    public int languageIndex = 0;
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }
    public GameSaveData Data { get; private set; }

    [SerializeField] private AudioMixer mainMixer;

    private string saveFilePath;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
            LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ApplyAudioSettings();
    }

    public void ApplyAudioSettings()
    {
        if (mainMixer != null)
        {
            mainMixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Clamp(Data.musicVolume, 0.0001f, 1f)) * 20f);
            mainMixer.SetFloat("SFXVol", Mathf.Log10(Mathf.Clamp(Data.sfxVolume, 0.0001f, 1f)) * 20f);
        }
    }

    public void SaveGame()
    {
        try
        {
            string json = JsonUtility.ToJson(Data, true);
            File.WriteAllText(saveFilePath, json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Error with save: {e.Message}");
        }
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            Data = new GameSaveData();
            return;
        }

        try
        {
            string json = File.ReadAllText(saveFilePath);
            GameSaveData loaded = JsonUtility.FromJson<GameSaveData>(json);

            Data = loaded != null ? loaded : new GameSaveData();
            if (Data.bestScores == null || Data.bestScores.Length < 11)
                Data.bestScores = new int[11];
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Save file corrupted, default load: {e.Message}");
            Data = new GameSaveData();
        }
    }

    public void CompleteLevel(int levelIndex, int score)
    {
        int idx = levelIndex - 1;
        if (idx >= 0 && idx < Data.bestScores.Length)
        {
            if (score > Data.bestScores[idx])
                Data.bestScores[idx] = score;
        }

        if (levelIndex >= Data.unlockedLevel && levelIndex < 8)
        {
            Data.unlockedLevel = levelIndex + 1;
        }

        AddCoins(score);
        SaveGame();
    }

    public void SetMusicVolume(float volume)
    {
        Data.musicVolume = volume;
        ApplyAudioSettings();
        SaveGame();
    }

    public void SetSFXVolume(float volume)
    {
        Data.sfxVolume = volume;
        ApplyAudioSettings();
        SaveGame();
    }

    public void ResetProgress()
    {
        float savedMusic = Data.musicVolume;
        float savedSfx = Data.sfxVolume;
        int savedLanguage = Data.languageIndex;

        Data = new GameSaveData
        {
            musicVolume = savedMusic,
            sfxVolume = savedSfx,
            languageIndex = savedLanguage
        };

        ApplyAudioSettings();
        SaveGame();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
            SaveGame();
    }

    public int GetLanguageIndex()
    {
        return Data != null ? Data.languageIndex : 0;
    }

    public void SetLanguageIndex(int index)
    {
        if (Data == null) return;
        Data.languageIndex = index;
        SaveGame();
    }

    public void AddCoins(int amount)
    {
        Data.totalCoins += amount;
        SaveGame();
    }

    public bool TryBuyBonusPack(int cost = 20)
    {
        if (Data.bonusLevelsUnlocked) return true;
        if (Data.totalCoins < cost) return false;

        Data.totalCoins -= cost;
        Data.bonusLevelsUnlocked = true;
        SaveGame();
        return true;
    }
}