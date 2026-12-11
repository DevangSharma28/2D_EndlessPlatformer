# Meadow Run

A 2D endless platformer for Android. Your runner moves forward on its own. Jump over pits and spikes, slide under hanging spikes, and use powers to keep the run going.

## Run the project

Open this folder in Unity Hub with Unity **6000.5.0f1**, then open `Assets/Scenes/MainScene.unity` and press Play. Start a run from the main menu.

For Android, install Unity's **Android Build Support**, including its SDK, NDK, and OpenJDK. In **File → Build Profiles**, select Android, switch platforms if needed, and build an APK with `MainScene` enabled. The project uses landscape orientation, Android 8.0 (API 26) or later, and ARM64.

## Controls

| Action | Touch | Keyboard in the editor |
| --- | --- | --- |
| Jump | Jump | Space or Up |
| Slide | Slide | Down or Left Ctrl |
| Use selected power | Power name | E |
| Choose Boost or Shield | Switch power | Q |
| Pause or resume | Pause or Resume | Esc |

## What is included

- A hand-built trail through a creek, a ridge, a fern hollow, and an orchard. Follow the coins and look for Jump and Slide signs.
- Coin collection, a shop, Boost and Shield, and separate earned and purchased balances.
- Free sandbox coin bundles with no billing. Local leaderboards count gameplay coins only.
- A pause screen, run results, and saved music, sound, and haptics settings.

Open `Assets/Prefabs/Map` to paint a stretch of the trail. The route order is on **Endless Level** in `MainScene`. Open `Assets/Data/Runner Tuning.asset` to adjust movement and powers. See [DesignDoc.md](DesignDoc.md) for the game structure and [AssetsUsed.md](AssetsUsed.md) for credits.
