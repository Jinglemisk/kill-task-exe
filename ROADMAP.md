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

# El Projecto - Boomer Shooter Prototype Roadmap

> A super simplistic 3D first-person arena shooter prototype

## Project Specs

| Aspect | Choice |
|--------|--------|
| Perspective | First-person |
| Game Mode | Arena survival (endless waves) |
| Movement | WASD + Jump |
| Weapon | Single hitscan rifle/pistol |
| Enemy | 1 type - melee rusher |
| Art | Free Asset Store models |
| End Condition | Death → final score |

---

## Phase 1: Core Foundation

### 1.1 Project Setup
- [x] Confirm main Arena scene is `Assets/Scenes/boomer.unity`
- [x] Verify Input System package is installed and Active Input Handling is set
- [x] Ensure basic lighting exists in the `boomer` scene (directional light)

### 1.2 Collision & Physics Setup
- [x] Create collision layers: `Player`, `Enemy`, `Environment`, `Projectile`
- [x] Configure layer collision matrix (Edit > Project Settings > Physics)
- [x] Set up arena boundaries (walls or invisible colliders)
- [x] Floor with collider for ground detection

### 1.3 Player Controller
- [x] First-person camera rig (empty parent + Camera child)
- [x] Mouse look (X = rotate body, Y = rotate camera)
- [x] WASD movement with CharacterController
- [x] Jump with ground check (raycast or CharacterController.isGrounded)
- [x] Clamp vertical look angle (-90 to 90)
- [x] Assign Player layer to player GameObject

### 1.4 Player Stats System
- [x] `PlayerStats.cs` - manages health, will, sanity, ammo
- [x] Health: take damage → die at 0
- [x] Will: (TBD - placeholder display for now)
- [x] Sanity: (TBD - placeholder display for now)
- [x] Invincibility frames after taking damage (0.5s cooldown)

---

## Phase 2: Combat

### 2.1 Weapon System
- [x] Weapon system supports both ranged and melee (shared base structure)
- [x] `WeaponController.cs` - handles shooting input (Input System)
- [x] Hitscan raycast from camera center; Enemy-only layer mask
- [x] Full-auto fire rate limiter (0.3s between shots)
- [x] Effective range: 10m
- [x] Cosmetic camera kick only (no aim displacement)
- [x] Movement-based accuracy penalty (worse while moving fast)
- [ ] Ammo tracked in `PlayerStats.cs`, but infinite for now
- [ ] No reloads or magazine size in Phase 2
- [ ] Defer muzzle flash and audio to later phase

### 2.2 Damage System
- [x] `IDamageable` interface with `TakeDamage(int amount)` only
- [x] Player implements IDamageable
- [ ] Enemy implements IDamageable
- [x] Hit detection via raycast (Enemy-only)
- [x] No locational damage/weak spots yet

### 2.3 Testing
- [x] Create a TargetDummy that implements `IDamageable` for weapon testing

### 2.4 Phase 2 Wrapup (Scalability/Organization)
- [x] Normalize scenes into `Assets/Scenes/`
- [x] Create prefabs for Player, RangedWeapon, and TargetDummy
- [x] Extract reusable `Health` component and wire Player/TargetDummy (Enemy later)
- [x] Add `OnValidate` auto-setup to RangedWeapon (fire point + Enemy mask)

---

## Phase 3: Enemy

### 3.1 Enemy Base
- [ ] `Enemy.cs` - health, speed, damage values
- [ ] NavMeshAgent for pathfinding
- [ ] Bake NavMesh on arena floor
- [ ] Chase player (SetDestination every X seconds)
- [ ] Assign Enemy layer to enemy prefab

### 3.2 Enemy Collision
- [ ] Enemy-player physical collision (can enemies push player?)
  - Option A: Enemies pass through player (trigger collider)
  - Option B: Enemies push player (solid collider)
- [ ] Enemy-enemy avoidance (NavMeshAgent obstacle avoidance settings)
- [ ] Prevent enemy stacking (adjust NavMeshAgent radius)

### 3.3 Enemy Animations
- [ ] Animator Controller with states:
  - Idle/Walk (blend or single walk anim)
  - Hit (flinch reaction)
  - Death (ragdoll or death anim)
  - Attack (melee swing)
- [ ] Trigger hit animation on TakeDamage
- [ ] Trigger death animation at 0 HP
- [ ] Destroy/pool enemy after death anim

### 3.4 Enemy Attack
- [ ] Attack when in melee range (1-2 units)
- [ ] Deal damage to player on attack
- [ ] Attack cooldown (e.g., 1 second)
- [ ] Attack animation trigger

---

## Phase 4: Wave System

### 4.1 Wave Manager
- [ ] `WaveManager.cs` singleton
- [ ] Track current wave number
- [ ] Track enemies alive (list or counter)
- [ ] Spawn X enemies at wave start
- [ ] Next wave when all enemies dead
- [ ] Wave start announcement (event for UI)

### 4.2 Spawning
- [ ] Define spawn points (empty GameObjects around arena)
- [ ] Spawn enemies at random spawn points
- [ ] Avoid spawning in player's line of sight (optional)
- [ ] Wave scaling: `baseEnemies + (waveNumber * 2)` or similar
- [ ] Brief delay between waves (2-3 seconds)

---

## Phase 5: UI (DOOM-Style HUD)

### 5.1 HUD Layout
```
┌─────────────────────────────────────────────┐
│                    [+]                      │  <- Crosshair
│                                             │
│                 [GAMEPLAY]                  │
│                                             │
│                                             │
├────────┬───────────────────────┬────────────┤
│PORTRAIT│  HEALTH | WILL | SAN  │ WEAPON IMG │
│        │  AMMO | WAVE | KILLS  │            │
└────────┴───────────────────────┴────────────┘
```

- [x] Placeholder HUD layout built in `Assets/Scenes/walking-prototype.unity` (static portrait/stats/weapon only; no crosshair, no data wiring yet)

### 5.2 UI Elements
- [ ] Crosshair/reticle (center screen, simple sprite or UI image)
- [x] Character portrait (static image, left side, placeholder)
- [x] Health bar or number display (placeholder number)
- [x] Will display (number or bar, placeholder number)
- [x] Sanity display (number or bar, placeholder number)
- [x] Ammo counter (current / max or just current, placeholder number)
- [x] Wave counter (placeholder number)
- [x] Kill counter (placeholder number)
- [x] Weapon sprite (right side, placeholder image)

### 5.3 UI Scripts
- [ ] `HUDController.cs` - updates all UI elements
- [ ] Subscribe to player stat change events
- [ ] Subscribe to wave change events
- [ ] Subscribe to kill events

---

## Phase 6: Game Flow

### 6.1 Game Manager
- [ ] `GameManager.cs` singleton
- [ ] Game states: Playing, Paused, GameOver
- [ ] Cursor lock/unlock handling
- [ ] Time.timeScale for pause
- [ ] Kill tracking variable (increment on enemy death)
- [ ] Events: OnGameOver, OnPause, OnResume

### 6.2 Pause Menu
- [ ] Pause menu UI panel (hidden by default)
- [ ] Resume button
- [ ] Restart button
- [ ] Quit button
- [ ] Toggle with Escape key

### 6.3 Death & Restart
- [ ] Game Over screen on player death
- [ ] Show final stats (wave reached, total kills)
- [ ] Restart button → reload scene

### 6.4 Final Cleanup
- [ ] Remove debug inputs/logs and debug fire rays once gameplay is stable

---

## Post-Prototype Backlog
- [ ] Add assembly definitions (Runtime/Editor) for compile isolation
- [ ] Enemy melee refactor: trigger hitbox enabled by animation events (per-clip timing)
- [ ] Enemy attack polish: face player briefly + short windup before applying damage
- [ ] Quit button → quit application (or main menu if exists)

---

## Phase 7: Polish (Optional)

### 7.1 Audio
- [ ] Gunshot SFX
- [ ] Enemy hit/death SFX
- [ ] Player damage SFX
- [ ] Footstep sounds (optional)
- [ ] UI click sounds
- [ ] Ambient/background music

### 7.2 Juice
- [x] Camera tilt on movement (roll for strafe, pitch for forward/back)
- [ ] Hit markers (crosshair flash on hit)
- [ ] Damage vignette (red screen edge when hit)
- [ ] Enemy stagger on hit
- [ ] Screen shake on player damage

### 7.3 Main Menu
- [ ] Simple title screen
- [ ] Play button
- [ ] Quit button

---

## Feature Coverage Summary

| Phase | Features | Count |
|-------|----------|-------|
| 1. Foundation | Setup, Collision, Player, Stats | 19 items |
| 2. Combat | Weapon, Damage system | 11 items |
| 3. Enemy | Base, Collision, Animations, Attack | 17 items |
| 4. Waves | Manager, Spawning | 10 items |
| 5. UI | HUD elements, Scripts | 13 items |
| 6. Game Flow | Manager, Pause, Death | 13 items |
| 7. Polish | Audio, Juice, Menu | 14 items |
| **Total** | | **96 items** |

---

## Assets Needed (Free Asset Store)

| Asset Type | Purpose | Suggested Search |
|------------|---------|------------------|
| FPS Arms/Gun | First-person weapon visuals | "FPS arms", "low poly gun" |
| Enemy Model | Melee rusher (zombie, demon, etc.) | "zombie", "enemy character" |
| Animations | Walk, hit, death, attack for enemy | Often included with models |
| Arena/Environment | Enclosed fighting space | "arena", "dungeon", "warehouse" |
| UI Sprites | Portrait, weapon icon, crosshair | "pixel UI", "retro HUD" |
| SFX | Gunshots, impacts, footsteps | "weapon SFX", "retro sounds" |

---

## Open Questions / TBD

1. **Will mechanic** - What does it do? Affects damage? Special ability resource?
2. **Sanity mechanic** - Visual effects at low sanity? Gameplay impact?
3. **Ammo pickups** - Do enemies drop ammo? Health pickups?
4. **Reload or infinite mag?** - Does the gun need reloading?
5. **Enemy collision** - Should enemies push the player or pass through?
6. **Spawn visibility** - Prevent spawning in player's view?

---

## Implementation Order (Suggested)

1. Project setup + collision layers
2. Arena with walls/floor
3. Player movement + camera
4. Shooting (raycast, debug with cubes)
5. Enemy prefab (NavMesh, basic chase)
6. Enemy collision settings
7. Damage system (shoot enemy → enemy dies)
8. Enemy attacks player
9. Wave spawning
10. UI HUD (crosshair, stats, kills)
11. Game manager + pause
12. Game over / restart
13. Polish (audio, juice)

---

*Last updated: 2026-01-21*
