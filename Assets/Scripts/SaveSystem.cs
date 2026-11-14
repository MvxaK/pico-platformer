using System;
using System.IO;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    public int unlockedLevel = 1;
    public int[] bestScores = new int[11];
    public float musicVolume = 1f;
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }
    public GameSaveData Data { get; private set; }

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
        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.ChangeVolume(Data.musicVolume);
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
            if (Data.bestScores == null || Data.bestScores.Length < 3)
                Data.bestScores = new int[3];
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

        if (levelIndex >= Data.unlockedLevel && levelIndex < 3)
        {
            Data.unlockedLevel = levelIndex + 1;
        }

        SaveGame();
    }

    public void SetMusicVolume(float volume)
    {
        Data.musicVolume = volume;
        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.ChangeVolume(volume);

        SaveGame();
    }

    public void ResetProgress()
    {
        Data = new GameSaveData();
        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.ChangeVolume(Data.musicVolume);

        SaveGame();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
            SaveGame();
    }
}