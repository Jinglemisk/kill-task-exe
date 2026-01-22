# Learning Journey - El Projecto

## Unity Concepts Covered So Far
- Scene setup and hierarchy management (`Assets/Scenes/boomer.unity`, `Assets/Scenes/walking-prototype.unity`).
- GameObjects, components, and transforms (parent/child camera rig, weapon child objects).
- Input System setup and action reading (`InputSystem_Actions`, Move/Look/Jump/Attack).
- CharacterController-based movement, gravity, and jumping.
- Mouse look with pitch clamp and camera pivot control.
- Layer creation and usage (Player/Enemy/Environment/Projectile) plus layer masks in raycasts.
- Hitscan weapon logic: fire rate, effective range, and Enemy-only raycasts.
- Movement-based accuracy spread and cosmetic camera kick.
- Damage system basics with `IDamageable` and a `TargetDummy` test target.
- Player vitals management (health, will, sanity, ammo) with events.
- Debugging in Play Mode using Console logs and gizmo rays.
- Basic HUD placeholder layout in a prototype scene.
- NavMeshAgent vs root motion: AI movement is driven by NavMeshAgent with in-place clips; root motion moves the transform from animation and can fight NavMeshAgent.
- Prefab unpacking: a packed (nested) prefab keeps a live link to its source prefab; unpacking breaks that link so the objects become regular children you can edit/reparent directly.

## Blender and Asset Workflow
- importing and exporting assets to blender, fixing creasing and texture cropping issues by adjusting weights via brush in blender.
