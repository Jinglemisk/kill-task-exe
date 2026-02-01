# UI Revamp Plan (boomer.unity)

## Goals
- Replace the current text-only HUD with a Doom/retro OS-taskbar-inspired UI, matching the provided reference image.
- Keep all existing gameplay data bindings (health, sanity, ammo, enemy count, kills) but present them as stylized HUD elements.
- Add a bottom “taskbar” strip with malicious AI process tiles and interactive icons, including a settings modal.

## Current UI Audit (boomer.unity)
- `Canvas` (Screen Space Overlay, reference 1920x1080).
- `HUD_Bar` at bottom with:
  - `Portrait` (Image) left, size 160x160.
  - `Stats` container with VerticalLayoutGroup:
    - `StatsLineTop` TextMeshProUGUI: "HEALTH 100 | WILL 50 | SANITY CRITICAL".
    - `StatsLineBottom` TextMeshProUGUI: "AMMO 30 | WAVE 1 | KILLS 0".
  - `Weapon` (Image) right, very large sprite with scale 0.09 to fit.
- `HUDController` only updates two TMP text fields; all values are simple strings.
- No frame sprites, no iconography, no bitmap/retro font, no visual hierarchy.

## High-Level Layout Target (match reference image)
- Bottom HUD strip made of 5 main blocks:
  1) **Portrait box** (left, square, same height as weapon box).
  2) **Health** rectangle.
  3) **Sanity** rectangle.
  4) **Ammo** rectangle.
  5) **Weapon box** (right, square, same height as portrait box).
- Beneath that: a Windows-like taskbar strip with:
  - Left “Start” replacement (bespoke icon + label; no specific concept yet).
  - Three “process tiles” (Wave counter tile, then rotating .exe processes).
  - Right-side system icons (including Settings and two creative icons).
- Use consistent borders, bevels, and pixel-ish typography.
  - Bitmap font for all HUD numerals and labels.

## Proposed UI Structure (GameObjects)
```
Canvas
  HUD_Root
    HUD_Bar
      PortraitBox
        PortraitImage
      Stat_Health
        StatLabel
        StatValue
      Stat_Sanity
        StatLabel
        StatValue
      Stat_Ammo
        StatLabel
        StatValue
      WeaponBox
        WeaponImage
  Taskbar
    StartButton
    ProcessTile_1 (WAVE counter)
    ProcessTile_2 (rotating exe)
    ProcessTile_3 (rotating exe)
    SystemIcons
      Icon_Settings
      Icon_<creative>
      Icon_<creative>
  SettingsModal (inactive by default)
  TopRightWidget
    EnemyCount
    KillCount
```

## Visual Specs (initial targets, tweak in editor)
- Reference resolution: 1920x1080.
- HUD strip height: ~180px (current HUD_Bar height can be reused).
- Portrait/Weapon boxes: 160x160 (square), aligned to bottom edge with 10–20px padding.
- Stat rectangles: same height as portrait/weapon; width ~220–260 each.
- Taskbar strip height: 48–60px, anchored to screen bottom; HUD strip sits just above.
- Top-right widget: small framed box (two lines) for ENEMIES + KILLS.
- Use 9-sliced sprites for frames and buttons to keep crisp corners while scaling.

## Data Bindings (existing → new)
- Health: PlayerStats.Health / MaxHealth.
- Sanity: PlayerStats.Sanity / MaxSanity.
- Ammo: PlayerStats.Ammo / MaxAmmo.
- Enemy count + kills: move to top-right widget (small framed box).
- Will: removed from the HUD layout; replace with sanity.

## Settings Modal (new)
- Opened by Settings icon in Taskbar.
- Modal contains runtime sliders/toggles (audio, FOV, sensitivity, brightness, CRT effect).
- Use a simple panel prefab with TMP labels and Unity UI sliders.
- All settings should be connected to a central Settings scriptable object or manager.

## “Process Tiles” Behavior (taskbar)
- Tile 1: fixed tile showing WAVE counter (e.g., “WAVE 2”), with folder icon optional.
- Tiles 2–3: list of malicious .exe names (e.g., INFECT_MIND.exe, OBEY_SERVE.exe).
- Rotate through list with:
  - Fade out → swap text/icon → fade in.
  - Optional glitch/flicker effect for takeover vibe.

## Icon Suggestions (right side of taskbar)
- Settings (required).
- “Neural Link” icon: looks like a brain chip, opens diagnostics modal.
- “Signal Jammer” icon: antenna with interference lines, toggles CRT/scanline overlay.

## Weapon Sprite Plan (2D FPS View)
- Use provided sprites for the player weapon viewmodel:
  - Idle: `shotgun-normal.png` (source file was `shotun-normal.png` in `/Users/jinglemisk/Desktop/BANANA ASSETS/office-weapons/`)
  - Fire frame: `shotgun-shoot.png` (from `/Users/jinglemisk/Desktop/BANANA ASSETS/office-weapons/`)
- Stored in project at `Assets/Resources/UI/Weapons/` for runtime loading.
- Weapon image is a camera-overlay layer anchored to the bottom center, above the HUD bar.
- Add hooks so the HUD can react to weapon fire:
  - Emit a fire event from `WeaponController` or `RangedWeapon`.
  - UI script listens and briefly swaps to fire sprite, then returns to idle (e.g., 0.08–0.12s).
  - Optional: add a 2–3 frame animation later if more frames are added.

## How Modern FPS HUDs Are Built (applied here)
- **Modular blocks**: each stat in its own container with separate label/value.
- **Readable at a glance**: large numbers, high contrast, minimal words.
- **Consistent asset system**: sprite atlas for frames, icons, and digits (bitmap font + pixel UI).
- **Scalable layout**: Canvas Scaler with 9-slice frames and anchored groups, not raw text strings.
- **Separation of data + view**: stats use events (already present), UI components update only their own fields.

## Implementation Steps (proposed)
1) Replace HUD_Bar children with the new block layout (portrait, 3 stats, weapon).
2) Create reusable “StatTile” prefab (frame + label + value + optional icon).
3) Update HUDController to reference individual TMP fields instead of string format.
4) Add Taskbar UI with button/icon prefabs.
5) Add SettingsModal prefab and simple SettingsManager.
6) Add process tile rotation script (list of strings + timer + animation).

## Open Questions
- Do you want numeric-only readouts (e.g., “100” + label) or include “/MAX” text?
- Any preference for the “Start” replacement label/icon? (If none, I’ll propose a few on the next pass.)
