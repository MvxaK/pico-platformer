using UnityEngine;

[CreateAssetMenu(fileName = "Level_1", menuName = "Game Data/Level Data")]
public class LevelData : ScriptableObject
{
    public int levelIndex = 1;
    public string levelTitle = "Level 1";
    public GameObject levelMapPrefab;
}