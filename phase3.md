# Phase 3 - Enemy (Implementation Tracker)

## Scope Summary
- Enemy prefab: `Assets/Prefabs/enemy.prefab` (Technician model).
- Health system: reuse `Health` component; enemy implements `IDamageable`.
- Collision: solid enemy vs player (no passthrough).
- AI states: Idle (player out of aggro range) and Chase (player in aggro range); no roam.
- Attack: melee, `Physics.OverlapSphere` for hit detection.
- Animations: use Blink PunchLeft/PunchRight for attacks, Blink Death, and DoubleL `Hit_F_1_InPlace` for hit.
- NavMesh: add `NavMeshSurface` and bake now; re-bake after map changes.
- Spawning: one enemy at a time; spawn 1s after scene start, respawn 3s after death.
- Spawn area: `Arena/ArenaFloor` bounds (MeshRenderer/MeshCollider), 75% radius; min distance from player = 10m.

## Placeholder Values (can tune later)
- Aggro range: 8m
- Melee range: 1.6m
- Melee damage: 10
- Attack cooldown: 1.0s
- Death linger: 10s before sink + destroy

## Chunks and Subphases

### 3A - Enemy Core + Damage (Scripts)
- [x] `Enemy.cs`: implements `IDamageable`, uses `Health`, owns stats, state machine (Idle/Chase/Attack).
- [x] Hook `Health` events to trigger flinch and death flow.
- [x] Add `NavMeshAgent` handling (speed, stopping distance).
- [x] Add aggro check vs player (8m) and state transitions.
- [x] Add melee attack using `Physics.OverlapSphere` + cooldown.
- [x] Damage player via `IDamageable.TakeDamage(int amount)`.

### 3B - Enemy Prefab Wiring
- [ ] Remove `RandomWalkTest` component from `Assets/Prefabs/enemy.prefab` (do not delete script).
- [x] Add `Enemy`, `Health`, `NavMeshAgent`, and a collider (capsule).
- [ ] Ensure Enemy layer is assigned and collides with Player.

### 3C - Animations (Animator)
- [x] Create/extend Animator Controller for enemy (Idle/Walk/Attack/Hit/Death).
- [x] Replace walk-in-place idle with a real idle clip (check Blink/DoubleL/Kevin Iglesias).
- [x] Wire PunchLeft/PunchRight attacks from `Assets/Blink/Art/Animations/Animations_Starter_Pack/Combat/PunchLeft.fbx` and `PunchRight.fbx`.
- [x] Wire hit clip from `Assets/DoubleL/Hit/Hit_F_1_InPlace.fbx`.
- [x] Wire death clip from `Assets/Blink/Art/Animations/Animations_Starter_Pack/Combat/Death.fbx`.
- [x] Add animation parameters (e.g., `IsMoving`, `Attack`, `Hit`, `Die`).
- [x] Randomize between two attack animations for variety.
- [x] Trigger flinch animation on damage; trigger death flow at 0 HP.

### 3D - NavMesh Setup
- [x] Add `NavMeshSurface` (collects Environment layer).
- [x] Bake NavMesh in `Assets/Scenes/boomer.unity`.
- [x] Validate navigation around arena + platforms.

### 3E - Spawn System
- [x] `EnemySpawner.cs`: spawn 1 enemy after 1s; respawn after 3s on death.
- [x] Compute spawn radius from arena floor (75% of radius).
- [x] Enforce min distance from player (10m).
- [x] Clamp spawn points to NavMesh (sample position).

### 3F - Test + Tuning
- [x] Verify enemy idles outside aggro range, chases at 8m, attacks at melee range.
- [x] Verify hits reduce player health.
- [x] Verify flinch triggers on hit.
- [x] Verify death anim + 10s linger + sink/despawn.
- [x] Verify respawn cadence and spawn position constraints.


## Open Questions / TBD
- None.
