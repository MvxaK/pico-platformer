using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelData SelectedLevel;

    [SerializeField] private LevelData fallbackLevel;
    [SerializeField] private LevelData[] allLevels;
    [SerializeField] private string victorySceneName = "Win";

    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject goalPrefab;

    public LevelData CurrentLevel { get; private set; }

    void Start()
    {
        if (AdsManager.Instance != null)
            AdsManager.Instance.HideBanner();

        CurrentLevel = SelectedLevel != null ? SelectedLevel : fallbackLevel;
        LoadLevel(CurrentLevel);
    }

    public void LoadLevel(LevelData data)
    {
        if (data == null || data.levelMapPrefab == null) return;

        GameObject mapInstance = Instantiate(data.levelMapPrefab, Vector3.zero, Quaternion.identity);
        SpawnPoint[] spawnPoints = mapInstance.GetComponentsInChildren<SpawnPoint>();

        foreach (SpawnPoint sp in spawnPoints)
        {
            switch (sp.type)
            {
                case SpawnPoint.SpawnType.Player:
                    if (playerTransform != null)
                        playerTransform.position = sp.transform.position;
                    break;

                case SpawnPoint.SpawnType.Goal:
                    if (goalPrefab != null)
                        Instantiate(goalPrefab, sp.transform.position, Quaternion.identity);
                    break;

                case SpawnPoint.SpawnType.Enemy:
                    if (sp.enemyPrefab != null)
                    {
                        GameObject enemy = Instantiate(sp.enemyPrefab, sp.transform.position, Quaternion.identity);
                        PatrollerEnemy patroller = enemy.GetComponent<PatrollerEnemy>();
                        if (patroller != null && sp.patrolWaypoints != null && sp.patrolWaypoints.Length > 0)
                        {
                            Vector2[] points = new Vector2[sp.patrolWaypoints.Length];
                            for (int i = 0; i < sp.patrolWaypoints.Length; i++)
                                points[i] = sp.patrolWaypoints[i].position;
                            
                            patroller.SetWaypoints(points);
                        }
                    }
                    break;
            }
        }
    }

private int GetCurrentArrayIndex()
    {
        if (allLevels == null || CurrentLevel == null) return -1;
        for (int i = 0; i < allLevels.Length; i++)
        {
            if (allLevels[i] == CurrentLevel)
                return i;
        }
        return -1;
    }

    public void CompleteCurrentLevel()
    {
        if (CurrentLevel == null) return;

        Player player = playerTransform != null ? playerTransform.GetComponent<Player>() : null;
        int arrayIdx = GetCurrentArrayIndex();
        int levelNumber = arrayIdx >= 0 ? arrayIdx + 1 : CurrentLevel.levelIndex;
        int score = player != null ? player.coinsCollected : 0;

        if (JuiceManager.Instance != null && playerTransform != null)
            JuiceManager.Instance.PlayWinParticles(playerTransform.position + Vector3.up);

        if (SaveSystem.Instance != null)
            SaveSystem.Instance.CompleteLevel(levelNumber, score);

        if (GameUIManager.Instance != null)
            GameUIManager.Instance.ShowVictory(score);
        else
            LoadNextLevelOrWin();
    }

    public void LoadNextLevelOrWin()
    {
        int currentArrayIdx = GetCurrentArrayIndex();
        if (currentArrayIdx < 0)
            currentArrayIdx = Mathf.Max(0, CurrentLevel.levelIndex - 1);

        int nextArrayIdx = currentArrayIdx + 1;

        bool isCampaignEndOrBonus = currentArrayIdx >= 7;

        if (isCampaignEndOrBonus || nextArrayIdx >= allLevels.Length)
        {
            SceneManager.LoadScene(victorySceneName);
            return;
        }

        SelectedLevel = allLevels[nextArrayIdx];
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}