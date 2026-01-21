# Game - El Projecto

## Vision
- DOOM-like boomer-shooter prototype with a late 90s/early 2000s Windows OS aesthetic in a corporate environment.
- Arena survival loop with endless waves.

## Core Pillars
- Fast-paced movement and close-range aggression.
- Simple, readable combat feedback with short time-to-kill.

## Combat and Weapons
- Two weapons minimum: 1 melee, 1 ranged.
- Ranged weapon: hitscan only, full-auto, 0.3s between shots, effective range 10m, damage values TBD.
- Camera kick is cosmetic only; it must not displace aim.
- Accuracy worsens while moving fast (movement-based spread).
- Ammo is infinite for now; no reloads, no magazine sizes.
- Future phase: add max ammo per weapon and ground pickups.

## Damage Model
- Simple `TakeDamage(int amount)` interface only for now.
- Weapon raycast only hits the Enemy layer in Phase 2.
- No locational damage or weak spots yet.

## World and Map
- Circular arena with cover objects and some verticality.

## Input and Scene
- Use Input System bindings from `InputSystem_Actions.inputactions`.
- Primary scene for gameplay work is `Assets/Scenes/boomer.unity`.

## Testing and Debug
- Create a simple TargetDummy that implements `IDamageable` for weapon testing.
