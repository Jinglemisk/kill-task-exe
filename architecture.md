# Architecture - El Projecto

## When to Read & Update

**READ this file:**
- At the beginning of each session
- After context compacting

**UPDATE this file when:**
- New files or folders are added
- Files are renamed, moved, or deleted
- Structural changes occur

---

## Project File Tree

```
el projecto/
├── README.md                    # Project guidelines & Claude capabilities
├── ROADMAP.md                   # Development phases & task tracking
├── architecture.md              # This file - project structure
├── phase3.md                    # Phase 3 tracking and chunk list
├── learning.md                  # Unity learning log
│
├── Assets/
│   ├── Animations/
│   │   ├── AtaturkController.controller
│   │   └── TechnicianController.controller
│   │
│   ├── Editor/                  # Editor-only scripts
│   │   ├── AutoSetupTechnician.cs
│   │   ├── ExtractAndSetup.cs
│   │   ├── SetupAnimation.cs
│   │   ├── SetupTechnician.cs
│   │   └── TechnicianSetup.cs
│   │   └── SetupEnemyAnimatorController.cs
│   │
│   ├── Materials/
│   │   ├── BlueMat.mat
│   │   ├── CyanMat.mat
│   │   ├── GroundMat.mat
│   │   ├── PurpleMat.mat
│   │   ├── RedMat.mat
│   │   └── YellowMat.mat
│   │
│   ├── Models/
│   │   ├── Materials/
│   │   │   └── texture_20250901.mat
│   │   ├── Textures/
│   │   └── technician-getting-hit.fbm/
│   │
│   ├── Scenes/
│   │   ├── boomer.unity          # Main game scene
│   │   ├── walking-prototype.unity # Prototype scene
│   │   └── SampleScene.unity
│   │
│   ├── Scripts/
│   │   ├── Combat/
│   │   │   ├── IDamageable.cs
│   │   │   ├── Health.cs
│   │   │   └── TargetDummy.cs
│   │   ├── Enemies/
│   │   │   ├── Enemy.cs
│   │   │   ├── EnemyEventEmitter.cs
│   │   │   └── EnemySpawner.cs
│   │   ├── Systems/
│   │   │   ├── GameManager.cs
│   │   │   └── VisibilityChecker.cs
│   │   ├── UI/
│   │   │   ├── BSODOverlay.cs
│   │   │   ├── BlinkCursor.cs
│   │   │   └── HUDController.cs
│   │   ├── Player/
│   │   │   ├── PlayerController.cs
│   │   │   ├── PlayerSpawnPoint.cs
│   │   │   └── PlayerStats.cs
│   │   ├── Weapons/
│   │   │   ├── MeleeWeapon.cs
│   │   │   ├── RangedWeapon.cs
│   │   │   ├── WeaponBase.cs
│   │   │   └── WeaponController.cs
│   │   ├── LoopAnimation.cs
│   │   └── RandomWalkTest.cs
│   │
│   ├── Screenshots/
│   ├── Prefabs/
│   │   ├── Player.prefab
│   │   ├── Ranged Weapon.prefab
│   │   ├── TargetDummy.prefab
│   │   └── enemy.prefab
│   │
│   ├── Settings/
│   │   └── Scenes/
│   │       └── URP2DSceneTemplate.unity
│   │
│   ├── MCPForUnity/             # MCP integration
│   │
│   ├── Kevin Iglesias/          # Third-party asset pack
│   │   └── Human Animations/    # Animation library
│   │
│   ├── InputSystem_Actions.cs
│   ├── InputSystem_Actions.inputactions
│   └── Animation Controller.controller
│
├── Packages/
├── ProjectSettings/
├── UserSettings/
├── Library/                     # Auto-generated (do not edit)
├── Logs/
└── Temp/
```

---

## Key Directories

| Directory | Purpose |
|-----------|---------|
| `Assets/Scripts/` | Game logic scripts |
| `Assets/Scripts/Combat/` | Combat interfaces and test targets |
| `Assets/Editor/` | Editor-only utilities (not included in builds) |
| `Assets/Scenes/` | Unity scene files |
| `Assets/Materials/` | Material assets |
| `Assets/Models/` | 3D model files and textures |
| `Assets/Animations/` | Animator controllers |
| `Assets/Prefabs/` | Reusable prefab assets |
| `Assets/Kevin Iglesias/` | Third-party Human Animations pack |

---

## Key Files

| File | Purpose |
|------|---------|
| `Assets/Scenes/boomer.unity` | Main game scene |
| `learning.md` | Unity learning log |
| `InputSystem_Actions.inputactions` | Player input bindings |
| `Scripts/Player/PlayerController.cs` | Player movement + mouse look + camera tilt |
| `Scripts/Player/PlayerSpawnPoint.cs` | Teleports Player to a spawn point on scene start |
| `Scripts/Player/PlayerStats.cs` | Player vitals + ammo (health handled by `Health`) |
| `Scripts/Combat/IDamageable.cs` | Damageable interface for combat targets |
| `Scripts/Combat/Health.cs` | Reusable health and damage handling |
| `Scripts/Combat/TargetDummy.cs` | Simple damageable test target |
| `Scripts/Enemies/Enemy.cs` | Enemy AI, damage handling, and animation triggers |
| `Scripts/Enemies/EnemySpawner.cs` | Kills-based scaling spawner with hidden spawn checks and spawn events |
| `Scripts/Enemies/EnemyEventEmitter.cs` | Global enemy death event bridge for UI/audio systems |
| `Scripts/Systems/GameManager.cs` | Game state, pause handling, and kill tracking |
| `Scripts/Systems/VisibilityChecker.cs` | Shared frustum+occlusion visibility utility (Main Camera) |
| `Scripts/UI/HUDController.cs` | HUD wiring for health/ammo/alive/kills |
| `Scripts/UI/BSODOverlay.cs` | BSOD-style overlay shown on GameOver |
| `Scripts/UI/BlinkCursor.cs` | Blinking rectangle cursor for retro UI prompts |
| `Scripts/Weapons/WeaponController.cs` | Input-driven weapon handling and equip logic |
| `Scripts/Weapons/RangedWeapon.cs` | Hitscan ranged weapon behavior |
| `Scripts/Weapons/MeleeWeapon.cs` | Melee weapon placeholder |
| `Assets/Scenes/walking-prototype.unity` | Animation/movement testing; basic HUD placeholder (portrait/stats/weapon only) |
| `Scripts/LoopAnimation.cs` | Animation looping logic |
| `Scripts/RandomWalkTest.cs` | Random walk behavior testing |
| `Assets/Prefabs/Player.prefab` | Player prefab (core components + child hierarchy) |
| `Assets/Prefabs/Ranged Weapon.prefab` | Ranged weapon prefab |
| `Assets/Prefabs/TargetDummy.prefab` | Damageable target prefab |
| `Assets/Prefabs/enemy.prefab` | Enemy prefab based on Technician-X model |

---

*Last updated: 2026-01-27*
