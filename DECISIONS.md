# DECISIONS.md

## Enemies
* **2026-11-08** Asked AI for 3 distinct enemy archetypes (Patroller, Shooter, Charger) using finite state machines (`Patrol`, `Chase`, `Retreat`, `Attack`). AI initially triggered instant attacks on state transition; added telegraphing wind-up phases with color/sound cues so attacks are readable and fair to dodge.
* **2026-11-08** Patroller and Shooter enemies walked off platform ledges during chase and retreat states. Added downward and forward `Physics2D.Raycast` ground and wall checks before moving so enemies stay on their platforms.
* **2026-11-08** Shooter enemy projectiles originally used hardcoded directional offsets that failed when the enemy flipped left/right. Calculated spawn offset dynamically from `transform.localScale.x` and added `Ground` tag collision checks to destroy projectiles on walls.
* **2026-11-09** Asked AI how to build VoidZone and fix with Ground tag in enemies.

## Data and levels
* **2026-11-13** AI suggested spawning the player prefab dynamically via `Instantiate`, which broke scene Canvas UI links (`coinText`, `hearts[]`). Kept the configured `Player` in the single `GameScene` and made `LevelLoader` teleport `playerTransform` to the level's spawn marker instead.
* **2026-11-14** AI initially stored manual `Vector2` spawn coordinates inside `LevelData` assets. Replaced manual coordinates with visual `SpawnPoint` marker objects inside `Map_LevelX` prefabs so player, goal, and enemy positions are placed directly in the editor.
* **2026-11-14** Placing the Boss UI Canvas inside the Boss prefab caused the health bar to scale up when the Boss inflated during `AttackRoutine()`. So I created diffrent prefab containing boss prefab and boss canvas as diffrent objects.
* **2026-11-15** AI used `BinaryFormatter` / unguarded serialization and kept `ResetProgress()` preserving audio settings. Switched `SaveSystem` to `JsonUtility` with `try/catch` corruption fallback, `OnApplicationPause` auto-save, `AudioMixer` logarithmic volume (`MusicVol`/`SFXVol`), and full default reset.

## Sounds 
- **2026-11-17** AI initially switched music tracks directly on a single `AudioSource`, causing cuts and music restarts on every level transition. Replaced it with dual `AudioSource` crossfading in `BackgroundMusic` using `Time.unscaledDeltaTime` and clip equality checks so level music continues seamlessly across stages.
- **2026-11-17** Lowering `MusicVol` directly during pause conflicted with the player's saved slider volume in `SaveSystem`. Added a `Lowpass` effect and `Normal` / `Paused` `AudioMixerSnapshots` in `MainMixer` so pausing muffles background music via cutoff frequency without overwriting saved volume values.
- **2026-11-21** AI suggested duplicating `PlayClickSound()` methods inside both `MainMenu` and `GameUIManager`. Extracted repeated SFX pitch randomization (`0.92–1.08`) and `PlayUIClick()` into a single `AudioHelper` component reused across all UI buttons and gameplay actions.
- **2026-11-21** Separated level completion from scene transition by adding `GameUIManager` (`VictoryPanel` and `GameOverPanel`) so `win` and `lose` SFX play cleanly before the player chooses `Continue`, `Restart`, or `Main Menu`.

## Game Juice 
- **2026-11-28** Built a custom `SG_HitFlash` Shader Graph (`HitFlash.cs`) for white damage flashes and removed the old red tinting on `Boss` and renderer blinking on `Health` so all characters use one clean hit effect while keeping invincibility frames.
- **2026-11-29** Found a bug where taking lethal heavy damage (`hp <= 0` from `2+` damage) caused `HitStopRoutine` to reset `Time.timeScale` back to `1` over the Game Over screen, letting the player keep moving. Fixed it by skipping `DoHitStop` on lethal hits and checking `Time.timeScale > 0f` before restoring time.
- **2026-11-29** Added 5 short-burst particle effects (`hit`, `pickup`, `death`, `landingDust`, `win`) that fade out over lifetime and render above platforms without covering enemies or HUD buttons.
- **2026-11-30** Added a URP `Global Volume` (`Bloom` without high-quality filtering, `Color Adjustments`, `Vignette`) for 30+ FPS on mobile, tuned weak vs strong screen shake durations, and cleared `CinemachineImpulseManager` on restart so camera shake never carries over after dying

## Localization, performance and ads
- **2026-12-03** Added `Unity Localization` (`UI_Strings` table for English, Russian, and Kazakh) with a Cyrillic pixel font (`XYZKonpyuta ALT`), `Auto Size` + `No Wrap` on long labels, and a language popup in `MainMenu` saved via `SaveSystem`.
- **2026-12-05** Added a persistent `totalCoins` wallet and `bonusLevelsUnlocked` flag in `SaveSystem` without breaking per-level `bestScores`, letting players unlock bonus levels 9 and 10 via gameplay coins or faster via Rewarded ads.
- **2026-12-06** Integrated Google AdMob (`AdsManager.cs`) using official test IDs: banner only in menus, interstitials only between levels with a 3-minute cooldown, and `+2` coin rewards granted strictly inside the reward callback, plus a public Privacy Policy page on GitHub Pages.
- **2026-12-06** Replaced bullet `Instantiate`/`Destroy` calls with `SimplePool` and `PooledObject` (`PoolManager`) to eliminate runtime `GC Alloc` spikes.

## Final updates
- **2026-12-09** Caught an Android `UnityException: get_isActiveAndEnabled can only be called from the main thread` crash after watching a Rewarded ad because the initial `AdsManager` invoked UI refresh callbacks directly from AdMob's background thread; fixed it by deferring `pendingReward` and `pendingInterstitialClosed` flags into `Update()`.
- **2026-12-10** Noticed level progression skipped levels and triggered the `Win` scene early due to mixing 1-based `levelIndex` with 0-based array indices and auto-unlocking past level 8; resolved levels by matching `CurrentLevel` in `allLevels`, capped auto-unlock at level 8, and routed level 8 and bonus stages directly to `Win`.
- **2026-12-11** Found that the `Boss` shot from off-screen at level start, stood still when `patrolOrRetreatSpeed` was `0`, and allowed camping behind arena ledges; added a `visionRange` check, fallback movement speed, and wall-piercing (`ignoreGround`) burst projectiles tinted red-orange.