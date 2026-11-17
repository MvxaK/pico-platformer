[ ScriptableObjects (Data) ]
  ├── PlayerStats.asset  ───────────────────┐
  ├── EnemyStats.asset   ───────────────────┼──► [ Gameplay Entities ]
  ├── ItemData.asset     ───────────────────┘     (Player, Patroller, Shooter, Charger, Boss, Hearts, Coins)
  └── LevelData_1..4.asset
         │
         ▼
[ MainMenu ] ──(SelectedLevel)──► [ LevelLoader (GameScene) ]
                                         │
                    ┌────────────────────┼────────────────────┐
                    ▼                    ▼                    ▼
           [ Map_LevelX Prefab ]   [ SpawnPoint ]      [ LevelExit / Boss ]
           (Grid, Coins, Hazards)  (Player, Enemy, Goal)      │
                                                              ▼
                                                      CompleteCurrentLevel()
                                                              │
                                                              ▼
                                                       [ SaveSystem ]
                                                       ├──► savegame.json (PersistentDataPath)
                                                       └──► MainMixer (MusicVol / SFXVol)