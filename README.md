# Achievement System for Unity

A hobby project: a reusable achievement system, with an optional collectable system, that I can drop into a game of my own later.

It started a few years ago as a portfolio project to practise Unity editor scripting. Since then the focus has shifted to clean architecture: systems that work on their own and only know about each other through a bridge.

## Features

- **Four ways to complete an achievement:** no requirement, a value (integer or decimal), other achievements, or an external requirement such as collectables.
- **Custom inspectors** that only show the options relevant to the selected type.
- **Reward tiers, hidden achievements, progress bars and queued pop-ups** with sound.
- **Collectables** that are instant or hold-to-collect, single or multiple, grouped by category assets.
- **Save and load** to readable JSON, with a backup file and optional obfuscation (XOR, not real security).
- **ScriptableObject event channels** to connect everything.

## Architecture

| Assembly | What it does | Depends on |
|---|---|---|
| `Systems.Core` | Startup order and shared utilities | none |
| `Systems.Events` | Event channels, listeners and payloads | none |
| `Systems.SaveLoad` | Stores named save sections without knowing their contents | Core, Events |
| `Systems.Achievement` | Achievements and their UI | Core, Events, SaveLoad |
| `Systems.Collectable` | Collectable items and scene objects | Core, Events, SaveLoad |
| `Systems.Bridges.CollectableAchievement` | Turns collecting into achievement progress | Events, Achievement, Collectable |

The achievement and collectable systems never reference each other. Scripts in `Code/UI` belong to the demo scene.

## Requirements

- Unity 6
- [FMOD for Unity](https://www.fmod.com/unity) (achievement sounds)
- TextMesh Pro and Unity UI
- Newtonsoft Json (`com.unity.nuget.newtonsoft-json`)
- Unity Test Framework (for the tests)
- Input System (used by the demo scene)

## Try the demo

Open `Assets/_Project/Level/Scenes/Achievement Testing` and press Play.

## Using it in another project

1. Install the packages above and set up FMOD.
2. Copy `Code/Core` and `Code/Systems/Events` and `SaveLoad`, then the systems you need. Include the `.meta` files.
3. For achievements linked to collectables, copy `Achievement`, `Collectable` and `Bridges`.
4. Create the assets (event channels, achievements and, if needed, collectables) and wire them up as below.

### Startup

Add a `GameStartup` component to the scene and list the startup steps in order: `AchievementSystem` first, then `SaveLoadSystem`. 
Drag in the components themselves. Without this, nothing is set up or loaded when the game starts.

### Saving

Add a `SaveLoadSystem` to the scene and set a file name and profile name. Add each system's "update data" channel to **Save Participants**, in load order: collectables before achievements.

### Event wiring

Listeners are added with an `EventListenerGroup` component.

| Channel | Listener |
|---|---|
| NewGame / SaveGame / LoadGame | `SaveLoadSystem` `NewGame` / `SaveGame` / `LoadGame` |
| ResetGame | `AchievementSystem.ResetAllAchievements`, `AchievementUI.ClearAchievementQueue`, `CollectableSystem.ResetAllCollectables` |
| UpdateAchievementData | `AchievementSystem.UpdateData` |
| UpdateCollectableData | `CollectableSystem.UpdateData` |
| UpdateAchievement | `AchievementSystem.UpdateReceivedAchievement` |
| SetupAchievementDisplay | `AchievementUI.SetupAchievementDisplay` |
| UpdateAchievementUIStatus | `AchievementUI.UpdateAchievementStatus` |
| AchievementUnlockedUI | `AchievementUI.AchievementUnlocked` |
| SetAchievementPopUpInfo | `AchievementPopUpDisplay.SetPopUpInfo` |
| PlayPopUpDisplayStatus | `AchievementPopUpDisplay.PlayDisplayStatus` |
| AchievementPopupCooldown | `AchievementUI.StartPopupCooldown` |
| UpdateCollectable | `CollectableSystem.UpdateCollectable` |
| CheckCollectableRequest | `CollectableAchievementBridge.CheckCollectableRequest` |
| UpdateProgression | `CollectableAchievementBridge.RefreshProgressionDisplays` |

The demo UI also listens to `UpdateProgression`, `UpdateCollectableStatus` and `UpdateAchievementData` to refresh its own displays.

### Good to know

- An event payload holds **one value per type**. Wrap related values in a struct.
- Payloads are reused, so read their values straight away.
- Remove a collectable's reference before deleting its scene object. `Tools > Check Collectable References` finds any you missed.

## Tests

Open `Window > General > Test Runner`, choose **EditMode** and run all. They cover progress percentages, save sections, backup restore, save obfuscation and listener error handling.
The tests are in `Assets/_Project/UnitTests`.

## What I learned

The original goal was to configure an achievement completely from the Unity editor, using custom editor scripts. Reworking it taught me how to separate systems with events, bridges and assembly definitions, and how to protect that behaviour with tests.
