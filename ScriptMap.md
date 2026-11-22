[ ScriptableObjects (Data) ]
  ├── PlayerStats.asset  ───────────────────┐
  ├── EnemyStats.asset   ───────────────────┼──► [ Gameplay Entities ] ──► [ AudioHelper ]
  ├── ItemData.asset     ───────────────────┘     (Player, Enemies, Boss)     (Random Pitch SFX)
  └── LevelData_1..4.asset                                                         │
         │                                                                         ▼
         ▼                                                                  [ MainMixer ]
[ MainMenu ] ──(SelectedLevel)──► [ LevelLoader (GameScene) ]                ├── Master
   │                                     │                                   ├── Music (Lowpass / Snapshots)
   │                ┌────────────────────┼────────────────────┐              └── SFX   (All Gameplay & UI)
   │                ▼                    ▼                    ▼                    ▲
   │       [ Map_LevelX Prefab ]   [ SpawnPoint ]      [ LevelExit / Boss ]        │
   │       (Grid, Coins, Hazards)  (Player, Enemy, Goal)      │                    │
   │                                                          ▼                    │
   │                                                  CompleteCurrentLevel()       │
   │                                                          │                    │
   │                                                          ▼                    │
   │                                                   [ GameUIManager ] ──────────┤
   │                                                   (Victory / GameOver)        │
   │                                                          │                    │
   │                                                          │                    │
   └─────────────────────────► [ SaveSystem ] ◄───────────────┘                    │
                                 ├──► savegame.json (PersistentDataPath)           │
                                 └──► ApplyAudioSettings() ────────────────────────┘
                                                                                   ▲
[ BackgroundMusic ] ──(SceneManager.sceneLoaded / Crossfade / Pause Snapshots)─────┘