# Phase 2 - Decisions and Rundown

## Questions 1-6: Weapon Behavior
- Q1 (extensible vs one-off): Build a weapon framework that supports both ranged and melee.
- Q2 (hitscan vs projectile): Hitscan only.
- Q3 (fire mode/rate): Full-auto, 0.3s between shots.
- Q4 (damage/range): Effective range 10m; damage stays a tunable constant.
- Q5 (recoil/spread): Cosmetic camera kick only; movement-based accuracy penalty.
- Q6 (Enemy vs Environment hits): Raycast only the Enemy layer.

## Questions 7-12: Ammo/UI/VFX/Audio
- Q7 (ammo model): Infinite ammo for Phase 2; future max ammo + pickups.
- Q8 (reload): No reloads, no magazine size.
- Q9 (ammo ownership): Ammo tracked in `PlayerStats.cs`.
- Q10 (UI events): Keep simple; no UI/event wiring until Phase 5.
- Q11 (VFX): Defer muzzle flash and other VFX.
- Q12 (audio hooks): Defer audio hooks.

## Questions 13-18: Damage Model, Scene, Input, Testing
- Q13 (damage interface shape): `TakeDamage(int amount)` only.
- Q14 (locational damage): Defer weak spots/headshots.
- Q15 (scene focus): Work and test in `Assets/boomer.unity`.
- Q16 (script location): Decide folder based on context (likely `Scripts/Weapons/` and `Scripts/Player/`).
- Q17 (input system): Use `InputSystem_Actions.inputactions`.
- Q18 (TargetDummy): Create a simple `TargetDummy` implementing `IDamageable`.

## Progress
- Chunk 2A complete: weapon framework + input wiring validated in `Assets/boomer.unity`.
- Chunk 2B complete: hitscan firing loop, 0.3s fire rate, 10m range, Enemy-only mask.
- Chunk 2C complete: movement-based spread and cosmetic camera kick.
