# Valley of Slimes — 3D Action RPG

![Godot 4](https://img.shields.io/badge/Godot%204.3-.NET%20%2F%20C%23-478CBF) ![License](https://img.shields.io/badge/License-MIT-green)

A complete 3D Action/Role-Playing Game built with **Godot Engine 4 (.NET / C#)** — featuring a modular combat system, data-driven quests, an NPC dialogue system, procedural sound effects synthesized entirely in code, and a full English UI suite. Every system is built as a reusable component with zero external game assets.

## Gameplay Loop

**Main Menu → Explore Arena → Talk to Village Elder → Accept Quest → Fight Forest Slimes → Level Up & Use Potions → Claim Rewards**

Talk to the Village Elder to accept the "Slime Threat in the Valley" quest, hunt down the three Forest Slimes roaming the arena, watch your floating damage numbers fly, drink Health Potions to stay alive, and return to the Elder to claim 150 EXP and two Health Potions. Chain EXP into level-ups that permanently boost your HP, Attack, and Defense.

## Screenshots

| Main Menu | NPC Dialogue & Quest System |
| :---: | :---: |
| ![Main Menu](docs/screenshots/01_main_menu.png) | ![NPC Dialogue](docs/screenshots/02_dialogue_quest.png) |

| Real-Time Combat & Floating Damage | Inventory & Character Stats |
| :---: | :---: |
| ![Combat Gameplay](docs/screenshots/03_combat_slimes.png) | ![Inventory UI](docs/screenshots/04_inventory_stats.png) |

## Key Features Implemented

- **Third-Person Character Controller & SpringArm Camera** — physics-based `CharacterBody3D` movement (walk, sprint, jump, gravity), mouse-look camera with pitch clamping and wall-safe `SpringArm3D` (`PlayerController`, `CameraRig`).
- **Modular Combat System** — reusable `HitboxComponent` / `HurtboxComponent` pairs with damage mitigation, knockback, brief invulnerability frames, and 3D floating damage numbers (`Label3D` billboards) spawned on every hit.
- **Enemy AI State Machine** — Forest Slimes with `Idle → Chase → Attack → Dead` states, detection/attack ranges with escape hysteresis, lunge attacks, hit-flash feedback, and shrink-fade death animations (`EnemyAI`).
- **Data-Driven RPG Systems** — all content defined as Godot Custom Resources (`.tres`): `StatsData` (level scaling & EXP curves), `ItemData` (stacking, effects, gold value), `QuestData` (objectives & rewards), `DialogueData` (quest-state-aware NPC lines).
- **Decoupled Event Architecture** — an `EventBus` signal hub connects Combat, Inventory, Quest, Dialogue, Audio, and UI without direct node references; `GameManager` (game states & mouse capture), `QuestManager`, `DialogueManager`, and `AudioManager` operate as clean singletons.
- **Zero-Asset Procedural Audio** — the `AudioManager` synthesizes every sound effect at runtime as 16-bit PCM WAV buffers (sword whoosh, hit impact, level-up arpeggio, heal shimmer, UI clicks). No `.wav`/`.ogg` files exist in this repository.
- **Complete English HUD & Menu Suite** — HP/EXP HUD with quest tracker and toast notifications, dialogue box, grid-based inventory with consumable use, quest log, pause menu, game-over screen, and a styled main menu.

## Project Architecture

```text
RPG-Role-Playing-Game-3D/
├── addons/                       # Third-party plugins (reserved)
├── assets/                       # Raw files (models, textures, audio, fonts)
├── scenes/
│   ├── characters/               # Player.tscn, SlimeEnemy.tscn, VillageElder.tscn
│   ├── levels/                   # TestArena.tscn (greybox arena with obstacles)
│   └── ui/                       # GameUI.tscn (HUD suite), MainMenu.tscn
├── scripts/
│   ├── autoloads/                # EventBus, GameManager, QuestManager,
│   │                             # DialogueManager, AudioManager (singletons)
│   ├── components/               # HealthStatsComponent, InventoryComponent,
│   │                             # HitboxComponent, HurtboxComponent,
│   │                             # InteractableComponent
│   ├── player/                   # PlayerController, CameraRig
│   ├── enemies/                  # EnemyAI (state machine)
│   ├── npcs/                     # NpcController
│   ├── resources/                # StatsData, ItemData, QuestData, DialogueData
│   └── ui/                       # HudController, DialogueBoxUI, InventoryUI,
│                                 # QuestLogUI, PauseAndGameOverUI, MainMenuUI,
│                                 # FloatingDamageNumber
├── data/                         # .tres game data (stats, items, quest, dialogue)
├── icon.svg                      # Project icon (shield & crossed swords emblem)
├── export_presets.cfg            # Windows Desktop export preset
└── RPG3D.csproj                  # Godot.NET.Sdk 4.3 / .NET 8.0 project
```

## Controls

| Key / Mouse | Action |
| --- | --- |
| `W`, `A`, `S`, `D` | Move |
| `Shift` | Sprint |
| `Space` | Jump |
| `Mouse` | Camera |
| `Left Click` | Attack |
| `E` | Interact / Continue Dialogue |
| `I` or `Tab` | Open / Close Inventory |
| `J` | Open Quest Log |
| `ESC` | Pause |

## How to Run

1. Install **Godot Engine 4.x (.NET version)** — the standard build will not run C# scripts.
2. Install the **.NET SDK 8.0** (or the SDK version supported by your Godot 4 release).
3. Clone this repository and open the project folder in Godot.
4. Let the editor build the C# solution (first launch imports assets and compiles `RPG3D.csproj`), then press **F5** (Run Project). The game starts at the Main Menu.

## How to Build (Windows .exe)

1. Open the project in Godot 4 (.NET) and go to **Project → Export**.
2. The included **"Windows Desktop"** preset targets `builds/ValleyOfSlimes_3DRPG.exe` (x86_64, embedded PCK, .NET assembly embedded).
3. Click **Export Project** and choose the output location.
4. Attach the resulting `.exe` to a **GitHub Release**: create a release under *Releases → Draft a new release*, then drag the exported build into the release attachments.

> Note: exporting requires the Godot export templates for your editor version (Editor → Manage Export Templates → Download and Install).

## License

This project is licensed under the [MIT License](LICENSE).
