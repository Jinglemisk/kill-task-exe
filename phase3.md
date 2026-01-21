# Phase 3 - Enemy (Implementation Tracker)

## Scope Summary
- Enemy prefab: `Assets/Prefabs/enemy.prefab` (Technician model).
- Health system: reuse `Health` component; enemy implements `IDamageable`.
- Collision: solid enemy vs player (no passthrough).
- AI states: Idle (player out of aggro range) and Chase (player in aggro range); no roam.
- Attack: melee, `Physics.OverlapSphere` for hit detection.
- Animations: use RPG pack in `Assets/DoubleL/` (attack + hit); no death clip yet.
- NavMesh: add `NavMeshSurface` and bake now; re-bake after map changes.
- Spawning: one enemy at a time; spawn 1s after scene start, respawn 3s after death.
- Spawn area: 75% of arena floor radius; min distance from player = 10m.

## Placeholder Values (can tune later)
- Aggro range: 8m
- Melee range: 1.6m
- Melee damage: 10
- Attack cooldown: 1.0s
- Death linger: 10s before sink + destroy

## Chunks and Subphases

### 3A - Enemy Core + Damage (Scripts)
- [ ] `Enemy.cs`: implements `IDamageable`, uses `Health`, owns stats, state machine (Idle/Chase/Attack).
- [ ] Hook `Health` events to trigger flinch and death flow.
- [ ] Add `NavMeshAgent` handling (speed, stopping distance).
- [ ] Add aggro check vs player (8m) and state transitions.
- [ ] Add melee attack using `Physics.OverlapSphere` + cooldown.
- [ ] Damage player via `IDamageable.TakeDamage(int amount)`.

### 3B - Enemy Prefab Wiring
- [ ] Remove `RandomWalkTest` component from `Assets/Prefabs/enemy.prefab` (do not delete script).
- [ ] Add `Enemy`, `Health`, `NavMeshAgent`, and a collider (capsule).
- [ ] Ensure Enemy layer is assigned and collides with Player.

### 3C - Animations (Animator)
- [ ] Create/extend Animator Controller for enemy (Idle/Walk/Attack/Hit/Death).
- [ ] Wire attack and hit clips from `Assets/DoubleL/Enemy Attack/` and `Assets/DoubleL/Hit/`.
- [ ] Add animation parameters (e.g., `IsMoving`, `Attack`, `Hit`, `Die`).
- [ ] Trigger flinch animation on damage; trigger death flow at 0 HP.

### 3D - NavMesh Setup
- [ ] Add `NavMeshSurface` (collects Environment layer).
- [ ] Bake NavMesh in `Assets/Scenes/boomer.unity`.
- [ ] Validate navigation around arena + platforms.

### 3E - Spawn System
- [ ] `EnemySpawner.cs`: spawn 1 enemy after 1s; respawn after 3s on death.
- [ ] Compute spawn radius from arena floor (75% of radius).
- [ ] Enforce min distance from player (10m).
- [ ] Clamp spawn points to NavMesh (sample position).

### 3F - Test + Tuning
- [ ] Verify enemy idles outside aggro range, chases at 8m, attacks at melee range.
- [ ] Verify hits reduce player health and flinch triggers.
- [ ] Verify death anim + 10s linger + sink/despawn.
- [ ] Verify respawn cadence and spawn position constraints.

## Open Questions / TBD
- Death animation clip selection (none found in `Assets/DoubleL` yet).
- Which specific attack/hit clips to standardize on for enemy?
- Arena floor object name/reference for spawn radius calculation.
