# Meadow Run design

## Run rules

- The player starts at **6 m/s** and uses Jump or Slide to clear obstacles. Slide shrinks the physical collider and lasts **0.85 seconds**.
- Pits are **2 metres** wide. The run ends below the fall line. Ground and hanging spikes end the run unless Shield is active.
- Players can land on top of a hanging platform. Contact with a side or underside ends the run. A shield protects against spikes, while pits and unsafe platform contact remain fatal.
- Boost triples movement speed for **3 seconds** and costs **15 coins**. Shield lasts **5 seconds** and costs **10 coins**. The player starts with one of each, and only one can be active at a time.
- The trail opens at the Trailhead and loops through Creek Crossing, Bluebell Bank, Ridge Spikes, Fern Hollow, Thorn Arch, Red Orchard, Old Watchpost, and Home Trail. A quiet stretch follows each challenge. Signs and coin paths give players time to read the terrain.

## Editing the trail

Open a section prefab in `Assets/Prefabs/Map`. **Ground**, **Scenery**, and **Details** are editable Tilemaps painted with the original tilesheet. Move the objects under **Collision**, **Obstacles**, or **Coins** when you change the playable route. Each section covers 16 metres and meets its neighbours at ground level. Reorder the route on **Endless Level** in `MainScene`.

## Project layout

| Folder | What to edit |
| --- | --- |
| `Scripts` | Small components for gameplay, UI, and progress |
| `Prefabs` | Player, obstacles, coins, and the handcrafted map sections |
| `UI` | Shared button prefab |
| `Audio` | Music loop and short sound effects |
| `Art` | Sprites, background, and particle art |
| `Data` | Tuning asset and contact material |

| Component | Role |
| --- | --- |
| `GameManager` | Moves between menu, run, pause, and results. Tracks the current run and calls the other systems. |
| `PlayerController` | Auto-run, jump, slide, and 2D collision handling. |
| `LevelGenerator` and `ObjectPooling` | Follow the route in Inspector order and reuse sections once they leave the camera. |
| `PowerSystem` | Selects and times Boost or Shield. |
| `Progress` | Saves the wallet, power count, settings, and aggregate run records in local PlayerPrefs. |
| `GameUI` and `GameFeedback` | Update screens, sound, particles, and mobile hit vibration. |

## Wallet and records

Gameplay coins enter the earned wallet when the run ends. Ending a paused run also banks its progress. Shop purchases spend earned coins first, then purchased coins. The sandbox bundles act as successful test purchases and fill only the purchased wallet. The leaderboard shows total and best distance, along with total and best earned coins.

## Android performance

The game targets 30 FPS. It reuses map sections and a capped particle system, and refreshes HUD text when its values change. The Android targets are a build below 50 MB and runtime memory below 500 MB on a 3–4 GB device. Device frame timing and peak memory need measurement on that hardware.
