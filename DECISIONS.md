# DECISIONS.md

## Assignment 10
* **2026-11-08** Asked AI for 3 distinct enemy archetypes (Patroller, Shooter, Charger) using finite state machines (`Patrol`, `Chase`, `Retreat`, `Attack`). AI initially triggered instant attacks on state transition; added telegraphing wind-up phases with color/sound cues so attacks are readable and fair to dodge.
* **2026-11-08** Patroller and Shooter enemies walked off platform ledges during chase and retreat states. Added downward and forward `Physics2D.Raycast` ground and wall checks before moving so enemies stay on their platforms.
* **2026-11-08** Shooter enemy projectiles originally used hardcoded directional offsets that failed when the enemy flipped left/right. Calculated spawn offset dynamically from `transform.localScale.x` and added `Ground` tag collision checks to destroy projectiles on walls.
* **2026-11-09** Asked AI how to build VoidZone and fix with Ground tag in enemies.

## Assignment 11
* **2026-11-13** AI suggested spawning the player prefab dynamically via `Instantiate`, which broke scene Canvas UI links (`coinText`, `hearts[]`). Kept the configured `Player` in the single `GameScene` and made `LevelLoader` teleport `playerTransform` to the level's spawn marker instead.
* **2026-11-14** AI initially stored manual `Vector2` spawn coordinates inside `LevelData` assets. Replaced manual coordinates with visual `SpawnPoint` marker objects inside `Map_LevelX` prefabs so player, goal, and enemy positions are placed directly in the editor.
* **2026-11-14** Placing the Boss UI Canvas inside the Boss prefab caused the health bar to scale up when the Boss inflated during `AttackRoutine()`. So I created diffrent prefab containing boss prefab and boss canvas as diffrent objects.
* **2026-11-15** AI used `BinaryFormatter` / unguarded serialization and kept `ResetProgress()` preserving audio settings. Switched `SaveSystem` to `JsonUtility` with `try/catch` corruption fallback, `OnApplicationPause` auto-save, `AudioMixer` logarithmic volume (`MusicVol`/`SFXVol`), and full default reset.

## Assignment 12
- **2026-11-17** AI initially switched music tracks directly on a single `AudioSource`, causing cuts and music restarts on every level transition. Replaced it with dual `AudioSource` crossfading in `BackgroundMusic` using `Time.unscaledDeltaTime` and clip equality checks so level music continues seamlessly across stages.
- **2026-11-17** Lowering `MusicVol` directly during pause conflicted with the player's saved slider volume in `SaveSystem`. Added a `Lowpass` effect and `Normal` / `Paused` `AudioMixerSnapshots` in `MainMixer` so pausing muffles background music via cutoff frequency without overwriting saved volume values.
- **2026-11-21** AI suggested duplicating `PlayClickSound()` methods inside both `MainMenu` and `GameUIManager`. Extracted repeated SFX pitch randomization (`0.92–1.08`) and `PlayUIClick()` into a single `AudioHelper` component reused across all UI buttons and gameplay actions.
- **2026-11-21** Separated level completion from scene transition by adding `GameUIManager` (`VictoryPanel` and `GameOverPanel`) so `win` and `lose` SFX play cleanly before the player chooses `Continue`, `Restart`, or `Main Menu`.