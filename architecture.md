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
│   │   └── SampleScene.unity
│   │
│   ├── Scripts/
│   │   ├── Player/
│   │   │   ├── PlayerController.cs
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
│   ├── boomer.unity             # Main game scene
│   ├── InputSystem_Actions.cs
│   ├── InputSystem_Actions.inputactions
│   ├── walking-prototype.unity  # Prototype scene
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
| `Assets/Editor/` | Editor-only utilities (not included in builds) |
| `Assets/Scenes/` | Unity scene files |
| `Assets/Materials/` | Material assets |
| `Assets/Models/` | 3D model files and textures |
| `Assets/Animations/` | Animator controllers |
| `Assets/Kevin Iglesias/` | Third-party Human Animations pack |

---

## Key Files

| File | Purpose |
|------|---------|
| `boomer.unity` | Main game scene |
| `InputSystem_Actions.inputactions` | Player input bindings |
| `Scripts/Player/PlayerController.cs` | Player movement + mouse look |
| `Scripts/Player/PlayerStats.cs` | Player vitals + ammo + i-frames |
| `Scripts/Weapons/WeaponController.cs` | Input-driven weapon handling and equip logic |
| `Scripts/Weapons/RangedWeapon.cs` | Hitscan ranged weapon behavior |
| `Scripts/Weapons/MeleeWeapon.cs` | Melee weapon placeholder |
| `walking-prototype.unity` | Animation/movement testing; basic HUD placeholder (portrait/stats/weapon only) |
| `Scripts/LoopAnimation.cs` | Animation looping logic |
| `Scripts/RandomWalkTest.cs` | Random walk behavior testing |

---

*Last updated: 2026-01-20*
