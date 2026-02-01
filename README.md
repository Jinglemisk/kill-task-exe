# MANDATORY: Read Before Any Task

**READ these files at:**
- Beginning of each session
- After context compacting

**UPDATE these files when:**
- New additions to codebase
- Structural changes
- Progress on roadmap items

| File | Purpose |
|------|---------|
| `README.md` | Guidelines, capabilities, conventions |
| `roadmap.md` | Development phases, task progress |
| `architecture.md` | Project file tree, structure |
| `game.md` | Gameplay and thematic guidance on where the prototype game should head towards. |

---

## What Claude CAN Do

- Write and edit C# scripts
- Create/modify `.unity` scene files (YAML)
- Create/modify `.prefab` files (YAML)
- Suggest architecture and design patterns
- Debug from Console error messages
- Write ScriptableObject definitions
- Create Editor scripts and custom inspectors
- Generate shader code (ShaderLab/HLSL)

## What Claude CANNOT Do (Requires User Action)

- Assign references in the Inspector (drag-and-drop)
- Press Play to test
- See visual results
- Create/position GameObjects in Scene view
- Import assets through Editor GUI
- Bake lighting, NavMesh, or Terrain

---

## Naming Conventions

| Type | Convention | Example |
|------|------------|---------|
| Scripts/Classes | PascalCase | `PlayerController.cs` |
| Public methods | PascalCase | `TakeDamage()` |
| Private fields | _camelCase | `_currentHealth` |
| Constants | UPPER_SNAKE | `MAX_HEALTH` |
| Folders | PascalCase | `Scripts/`, `Prefabs/` |

---

## Manual Task Instructions

- Always give a step-by-step breakdown of what the user (human) should do in Unity, where to click, what to select; they are a novice.

---

## AI Asset Pipeline

- You can generate 2D assets using an image API.

```bash
# Generate image with Gemini
GEMINI_API_KEY="YOUR_KEY" ~/bin/banana "prompt" -o ~/Desktop/"BANANA ASSETS" -n name

# Remove background for sprites
~/bin/remove-bg image.png
~/bin/remove-bg --replace ./folder/  # batch
```

**Workflow:**
1. Generate images → Remove backgrounds → Move to `Assets/_Project/Textures/`
2. Unity auto-imports on focus
3. Set Texture Type: Sprite (2D/UI) or Default (3D)

---

## Testing & Verification

### After Claude Makes Changes
1. Return to Unity (auto-compiles)
2. Check Console for errors
3. Press Play to test
4. Report results to Claude

### Error Reporting Format
```
ERROR: [Type, e.g., NullReferenceException]
MESSAGE: [Full error text]
SCRIPT: [Filename:LineNumber]
CONTEXT: [What you were doing]
```

## Current Status Notes

- Basic HUD placeholder exists in `Assets/Scenes/walking-prototype.unity` (portrait, stats text, weapon image only); no crosshair yet and no gameplay wiring.
- Phase 2 combat decisions: hitscan full-auto (0.3s), 10m effective range, cosmetic camera kick, movement-based accuracy penalty, Enemy-only hits.
- Phase 2 scope: infinite ammo/no reload for now, use `InputSystem_Actions.inputactions`, primary scene is `Assets/Scenes/boomer.unity`, add a TargetDummy for testing.
- Phase 2 progress: weapon framework + input plumbing (Chunk 2A); hitscan firing loop + rate/range (Chunk 2B); movement spread + camera kick (Chunk 2C); damage + TargetDummy test (Chunk 2D).
- Phase 4 replaces waves with a kills-scaled spawner (hidden spawn checks, 70/30 enemy mix) in `Assets/Scenes/boomer.unity`, powered by a shared `VisibilityChecker` on the Main Camera.
- Phase 4.5 pre-production bridges: optional spawner debug gizmos, UI hooks for alive/kills, and pause-aware spawner prep for Phase 6.
- Phase 5/6 wiring now lives in `HUDController` and `GameManager` (health/ammo/alive/kills + pause/game-over flow).
- BSOD-style GameOver overlay is handled by `BSODOverlay` on the boomer Canvas.

---

## Quick Reference

### Common Errors
| Error | Cause | Fix |
|-------|-------|-----|
| NullReferenceException | Missing reference | Assign in Inspector or null-check |
| MissingReferenceException | Destroyed object | Check existence before access |
| Can't add script | Name mismatch | Class name must match filename |

### Shortcuts
| Action | Key |
|--------|-----|
| Play/Stop | Ctrl+P |
| Save Scene | Ctrl+S |
| Duplicate | Ctrl+D |
| Focus Selected | F |
| Add Component | Ctrl+Shift+A |
