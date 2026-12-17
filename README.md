# Milo's Hospital

A 2D wave-based hospital survival game currently in development by two collaborators. Manage incoming waves of animal patients using handmade sprites, heal them before their health runs out, and survive the ones who die and come back to chase you.

## Architecture & Project Structure

The project (`Milos-Hospital/`) is organized into the following directories:

```text
Milos-Hospital/
├── Assets/
│   ├── Prefab/           # Reusable game object prefabs
│   ├── Scenes/           # Hospital scene and menu
│   ├── Script/           # C# gameplay scripts and game logic
│   ├── Settings/         # Rendering and project asset settings
│   ├── Sprites/          # Handmade sprites and character/environment art
│   ├── TextMesh Pro/     # TextMesh Pro assets and fonts
│   ├── UI Toolkit/       # UI documents, stylesheets, and HUD assets
│   ├── Welcome/          # Welcome screen / template assets
│   ├── _Recovery/        # Scene recovery files
│   └── Patient0.prefab   # Base patient prefab
├── Packages/             # Unity package dependencies and manifest
└── ProjectSettings/      # Unity engine and project configuration

```

### Gameplay Highlights

* **Wave-Based Triage**: Animal patients arrive in escalating waves, each requiring care before time expires.
* **Hostile Consequences**: When a patient dies on your watch, they turn hostile and actively chase you around the hospital while you continue treating the remaining patients.
* **Handmade Sprites**: All characters, animations, and environment tiles are drawn by hand from scratch.
* **Healing**: Healing patients require completing a quick mini-game.

## Tech Stack

* **Game Engine / Framework**: Unity 6
* **Language**: C#
* **Art & Animation**: Aseprite


## Getting Started

1. Clone the repository:

```bash
git clone https://github.com/LR63/Milos-Hospital.git

```

2. Open the project in Unity.
3. Load the main scene (`scenes/Menu.unity`) and run the game.

## Controls

| Action | Input |
| --- | --- |
| Move | `Z` `Q` `S` `D` / Arrow Keys |
| Interact / Heal | `E` |

## Development Status

This project is currently a **Work in Progress (WIP)**.

* [x] Core movement and hospital layout
* [x] Wave-based patient spawning
* [x] Healing mechanics
* [x] Dead patient chase
* [x] Menus (on launch and on death) 
* [ ] Full set of handmade sprites and animations
* [ ] Sound effects and background music
* [ ] UI polish and game-over flow

## Authors

* Aurélie Bariller
* Lucie Rolland
