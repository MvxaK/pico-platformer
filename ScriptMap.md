# Script Map

```text
[ ScriptableObjects (Data) ]
  ├── PlayerStats.asset  ───────────────────┐
  ├── EnemyStats.asset   ───────────────────┼──► [ Gameplay Entities ] ───────────┐
  ├── ItemData.asset     ───────────────────┘     (Player, Enemies, Boss, Health)  │
  └── LevelData_1..4.asset                                 │                       │
         │                                                 ▼                       ▼
         ▼                                          [ HitFlash.cs ]         [ AudioHelper ]
[ MainMenu ] ──(SelectedLevel)──► [ LevelLoader ]   (SG_HitFlash Shader)    (Random Pitch SFX)
   │                                (GameScene)                                    │
   │          ┌──────────────────────────┼──────────────────────┐                  ▼
   │          ▼                          ▼                      ▼           [ MainMixer ]
   │  [ Map_LevelX Prefab ]       [ SpawnPoint ]        [ LevelExit / Boss ] ├── Master
   │  (Grid, Coins, Hazards)      (Player, Enemy, Goal)         │            ├── Music (Lowpass / Snapshots)
   │                                                            ▼            └── SFX   (All Gameplay & UI)
   │                                                    CompleteCurrentLevel()     ▲
   │                                                            │                  │
   │          ┌─────────────────────────────────────────────────┤                  │
   │          ▼                                                 ▼                  │
   │   [ JuiceManager ] ◄──(Hit, Pickup, Death, Land)    [ GameUIManager ] ────────┤
   │   ├── ParticleSystems (5 Short Bursts)              (Victory / GameOver)      │
   │   ├── CinemachineImpulseSource (Screen Shake)              │                  │
   │   └── DoHitStop() (Realtime Freeze)                        │                  │
   │                                                            ▼                  │
   └───────────────────────────► [ SaveSystem ] ◄───────────────┘                  │
                                  ├──► savegame.json (PersistentDataPath)          │
                                  └──► ApplyAudioSettings() ───────────────────────┘
                                                                                   ▲
[ BackgroundMusic ] ──(SceneManager.sceneLoaded / Crossfade / Pause Snapshots)─────┘

[ Post-Processing (GameScene) ]
  └── Global Volume (URP) ──► Bloom (Mobile) + Color Adjustments + Vignette