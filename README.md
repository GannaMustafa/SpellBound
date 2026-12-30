# SpellBound

<p align="center">
  <strong>A 3D fantasy action-adventure game built with Unity and C#.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.5.2f1-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6"/>
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C Sharp"/>
  <img src="https://img.shields.io/badge/Genre-Fantasy%20Action-7557D9?style=for-the-badge" alt="Fantasy action"/>
</p>

## Overview

**SpellBound** is a 3D fantasy game project developed in Unity using C#. The project features fantasy environments, player movement and combat, collectible resources, and enemies driven by a state-based AI system.

The repository contains the Unity project, gameplay scripts, scenes, prefabs, UI assets, and environment resources.

## Gameplay Features

### Player Movement
- Camera-relative movement.
- Walking and sprinting.
- Jumping with ground detection.
- Mouse-controlled camera rotation.
- Character actions including punch, kick, and dance animations.

### Combat System
- Projectile-based fire shooting.
- Ammunition per clip and reserve inventory.
- Reloading and fire-rate control.
- Hit detection and enemy damage.
- Health management and damage feedback.
- Hit effects and audio feedback.

### Enemy AI

Enemies use a finite-state machine:

| State | Behaviour |
|---|---|
| Idle | Waits and checks for the player |
| Patrol | Moves between configured patrol points |
| Chase | Uses NavMesh navigation to follow the player |
| Attack | Stops to attack when the player is within range |
| Dead | Stops behaviour, plays a death animation, and is removed |

The enemy controller includes player-detection raycasts, configurable detection and attack ranges, health, attack cooldowns, and patrol waiting time.

### Collectibles & Inventory
- Raycast-based interaction with collectible objects.
- Press-to-collect interaction prompt.
- Collected resources are added to the player's inventory.
- Inventory values are displayed in the UI.

### Game Flow & Audio
- Main menu and gameplay scene transitions.
- Pause and resume functionality.
- Save and load of inventory and score using Unity PlayerPrefs.
- Centralized audio manager for shooting, collecting, enemy hits, and enemy death.
- Health and ammunition UI.

## Scenes

The project's Unity build settings currently include these enabled scenes:

| Scene | Purpose |
|---|---|
| `MainMenu` | Main menu and game entry point |
| `Astronaut` | Main gameplay scene |

The repository also contains `Witchcraft` and `SampleScene` scene assets. They are present in the project but are not enabled in the current build settings.

## Technology & Tools

- **Unity 6.5.2f1** — game engine.
- **C#** — gameplay scripting.
- **Unity NavMesh / AI Navigation** — enemy pathfinding.
- **Unity Physics** — collisions, raycasts, and projectile interactions.
- **TextMesh Pro** — in-game UI text.
- **Animator** — player and enemy animation triggers and parameters.
- **Unity UI** — health bars and interface elements.
- **Universal Render Pipeline (URP)** — rendering package included in the project.

## Project Structure

```text
SpellBound/
├── Assets/
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   ├── Astronaut.unity
│   │   ├── Witchcraft.unity
│   │   └── SampleScene.unity
│   ├── scripts/
│   │   ├── PlayerMovement .cs
│   │   ├── PlayerCamera.cs
│   │   ├── FirstPersonCamera.cs
│   │   ├── PlayerJump.cs
│   │   ├── PlayerDamage.cs
│   │   ├── PlayerRayCast.cs
│   │   ├── FireShooting.cs
│   │   ├── Enemy.cs
│   │   ├── Bullet.cs
│   │   ├── GameManager.cs
│   │   ├── PauseMenu.cs
│   │   └── AudioManager.cs
│   ├── Prefabs/
│   ├── UI/
│   ├── materials/
│   ├── enviroment/
│   └── ...
├── Packages/
│   └── manifest.json
└── ProjectSettings/
    ├── EditorBuildSettings.asset
    └── ProjectVersion.txt
```

## Getting Started

### Requirements

- Unity Hub.
- Unity Editor **6000.5.2f1** (the version recorded in this repository).
- A compatible IDE such as Visual Studio or Visual Studio Code.

### Open the Project

1. Clone the repository:

   ```bash
   git clone https://github.com/GannaMustafa/SpellBound.git
   ```

2. Open Unity Hub.
3. Select **Add / Open Project** and choose the cloned `SpellBound` folder.
4. Open the project with Unity `6000.5.2f1`.
5. In the Project window, navigate to `Assets/Scenes/`.
6. Open `MainMenu.unity` and press **Play**.

The enabled build scenes are listed in `ProjectSettings/EditorBuildSettings.asset`.

## Controls

The following keyboard controls are defined in the current gameplay scripts:

| Key | Action |
|---|---|
| `W A S D` / Arrow keys | Move (Unity Horizontal / Vertical input axes) |
| `Left Shift` / `Right Shift` | Sprint |
| `Space` | Jump (when grounded) |
| Mouse | Look / rotate camera |
| `X` | Shoot |
| `R` | Reload |
| `E` | Collect an item when prompted |
| `Esc` | Pause / resume |
| `K` | Kick animation |
| `P` | Punch animation |
| `F` | Dance animation |

> Controls are based on the current C# scripts. Some actions also depend on correctly configured Unity Input Manager axes, scene objects, colliders, and Inspector references.

## Core Scripts

| Script | Responsibility |
|---|---|
| `PlayerMovement .cs` | Camera-relative movement, sprinting, and action animations |
| `PlayerJump.cs` / `GroundCheck.cs` | Jumping and grounded-state detection |
| `PlayerCamera.cs` / `FirstPersonCamera.cs` | Camera orbit and first-person mouse look |
| `FireShooting.cs` | Firing, ammunition, and reloading |
| `Bullet.cs` | Projectile collision and enemy damage |
| `Enemy.cs` | Enemy state machine, patrol, chase, attack, and health |
| `PlayerRayCast.cs` | Collectible detection and interaction |
| `GameManager.cs` | Scene changes, inventory, score, and save/load |
| `PauseMenu.cs` | Pause, resume, and return-to-menu flow |
| `AudioManager.cs` | Shared gameplay sound effects |

## Assets & Credits

The repository includes third-party environment, visual-effect, UI, and game asset folders. The `assets links.txt` file records some source links used during development:

- [Kenney — Fantasy UI Borders](https://kenney.nl/assets/fantasy-ui-borders)
- [Kenney — Retro Fantasy Kit](https://kenney.nl/assets/retro-fantasy-kit)
- [Quaternius](https://quaternius.com/)
- [Sketchfab — Character Collection](https://sketchfab.com/dani-zzz/collections/characters-ec5c40ae696c497787a9e01a1aa95b08)

Please check each asset's license and attribution requirements before redistributing the project or its assets.

## Screenshots & Demo

Add screenshots or a gameplay video to the repository so visitors can see the actual game. Suggested captures:

- Main menu.
- Gameplay environment.
- Player combat and fire projectile.
- Enemy patrol / chase behaviour.
- Collectible interaction and inventory UI.

Once uploaded, embed them using repository-relative paths, for example:

```markdown
![SpellBound main menu](Screenshots/main-menu.png)
![SpellBound gameplay](Screenshots/gameplay.png)
![SpellBound combat](Screenshots/combat.png)
```

Only add screenshots that match the current game build.

## Development Notes

- The repository is a Unity project, not a standalone executable release. No prebuilt release binary was identified in the repository structure inspected.
- The current build settings enable `MainMenu` and `Astronaut`; other scene files should not be described as part of the playable build unless they are added to Build Settings.
- Several gameplay behaviours depend on Inspector references, Animator parameters, tags, colliders, NavMesh baking, and configured audio assets.
- Some gameplay code contains areas marked as TODO or placeholder logic. For example, the enemy attack routine currently triggers its animation and logs an attack, while the actual player damage call is commented out.
- The project should be opened and tested in the specified Unity version before creating a release build.

## Future Improvements

- Complete and validate enemy-to-player attack damage.
- Add a documented win / lose loop and objective progression.
- Add a complete in-game settings menu.
- Add gameplay screenshots and a downloadable build when ready.
- Document asset licenses and original contributions.
- Add a short gameplay trailer or walkthrough.

---

<p align="center">
  <strong>SpellBound</strong> — a fantasy game development project built with Unity and C#. ✨
</p>
