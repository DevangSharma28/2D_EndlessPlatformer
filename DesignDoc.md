# Meadow Run design

## Run rules

- The player starts at **6 m/s** and uses Jump or Slide to clear obstacles. Slide shrinks the physical collider and lasts **0.85 seconds**.
- Pits are **2 metres** wide. The run ends below the fall line. Ground and hanging spikes end the run unless Shield is active.
- Players can land on top of a hanging platform. Contact with a side or underside ends the run. A shield protects against spikes, while pits and unsafe platform contact remain fatal.
- Boost triples movement speed for **3 seconds** and costs **15 coins**. Shield lasts **5 seconds** and costs **10 coins**. The player starts with one of each, and only one can be active at a time.
- A safe stretch follows each challenge. Each challenge uses one of the authored chunk prefabs, so a jump or slide can be checked visually in the editor. Coin placement suggests the route through the challenge.

## Project layout

| Folder | What to edit |
| --- | --- |
| `Scripts` | Small components for gameplay, UI, and progress |
| `Prefabs` | Player, obstacles, coins, and level chunks |
| `UI` | Shared button prefab |
| `Audio` | Music loop and short sound effects |
| `Art` | Sprites, background, and particle art |
| `Data` | Tuning asset and contact material |

| Component | Role |
| --- | --- |
| `GameManager` | Moves between menu, run, pause, and results. Tracks the current run and calls the other systems. |
| `PlayerController` | Auto-run, jump, slide, and 2D collision handling. |
| `LevelGenerator` and `ObjectPooling` | Place authored chunks ahead of the player and reuse chunks behind the camera. |
| `PowerSystem` | Selects and times Boost or Shield. |
| `Progress` | Saves the wallet, power count, settings, and aggregate run records in local PlayerPrefs. |
| `GameUI` and `GameFeedback` | Update screens, sound, particles, and mobile hit vibration. |

## Wallet and records

Gameplay coins enter the earned wallet when the run ends. Ending a paused run also banks its progress. Shop purchases spend earned coins first, then purchased coins. The sandbox bundles act as successful test purchases and fill only the purchased wallet. The leaderboard shows total and best distance, along with total and best earned coins.

## Android performance

The game targets 30 FPS. It reuses level chunks and a capped particle system, disables chunks that leave the play area, and refreshes HUD text when its values change. The Android targets are a build below 50 MB and runtime memory below 500 MB on a 3–4 GB device. Device frame timing and peak memory need measurement on that hardware.
