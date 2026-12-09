# Script Map

```text
[ ScriptableObjects (Data) ]
  ├── PlayerStats.asset  ───────────────────┐
  ├── EnemyStats.asset   ───────────────────┼──► [ Gameplay Entities ] ────────────┐
  ├── ItemData.asset     ───────────────────┘     (Player, Enemies, Boss)          │
  └── LevelData_1..4.asset (in progress)               │         │                 │
         │                                             ▼         ▼                 ▼
         │                                      [ EnemyHealth ] [ HitFlash.cs ]  [ AudioHelper ]
         │                                      (HP, OnDied,    (SG_HitFlash)    (Random Pitch)
         │                                       Boss Half-HP)       │             │
         ▼                                             │             │             ▼
[ MainMenu ] ──(SelectedLevel)──► [ LevelLoader ]      │             │      [ MainMixer ]
   │  ├── Privacy Policy URL       (GameScene)         │             │      ├── Master
   │  └── Bonus Unlock Popup (8,9)      │              │             │      ├── Music (Lowpass/Snapshots)
   │               ┌────────────────────┼──────────────┤             │      └── SFX
   │               ▼                    ▼              ▼             │          └── PlayerSFX (-8 dB)
   │       [ Map_LevelX Prefab ]  [ SpawnPoint ]  [ LevelExit / Boss ]             ▲
   │       (Grid, Coins, Hazards) (Player, Enemy)      │                           │
   │                                                   ▼                           │
   │                                           CompleteCurrentLevel()              │
   │                                                   │                           │
   │               ┌───────────────────────────────────┤                           │
   │               ▼                                   ▼                           │
   │        [ JuiceManager ] ◄──(Hit, Pickup, Death) [ GameUIManager ] ────────────┤
   │        ├── ParticleSystems (5 Short Bursts)     (Victory / GameOver)          │
   │        ├── CinemachineImpulseSource (Shake)           │                       │
   │        └── DoHitStop() (Realtime Freeze)              │                       │
   │                                                       │                       │
   ├──► [ AdsManager (DontDestroyOnLoad) ] ◄───────────────┘                       │
   │    ├── Banner (MainMenu only)                                                 │
   │    ├── Interstitial (Between levels, 3-min cooldown)                          │
   │    └── Rewarded (+2 totalCoins reward)                                        │
   │               │                                                               │
   │               ▼                                                               │
   ├──────────► [ SaveSystem ] ◄───────────────────────────────────────────────────┤
   │             ├──► savegame.json (unlockedLevel, bestScores, totalCoins,        │
   │             │                   bonusLevelsUnlocked, languageIndex)           │
   │             └──► ApplyAudioSettings() ────────────────────────────────────────┘
   │                                                                               ▲
   └──► [ LanguageSwitcher ] ──► [ Unity Localization (UI_Strings: EN / RU / KZ) ] │
                                 └── XYZKonpyuta ALT SDF                           │
                                                                                   │
[ PoolManager (GameScene) ]                                                        │
  └── [ SimplePool x3 ] ──► [ PooledObject ] (PlayerBullet, EnemyBullet, BossProj) │
                                                                                   │
[ BackgroundMusic ] ──(SceneManager.sceneLoaded / Crossfade / Pause Snapshots)─────┘

[ Post-Processing (GameScene) ]
  └── Global Volume (URP) ──► Bloom (Mobile) + Color Adjustments + Vignette