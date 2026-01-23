# Quake-Style Movement Implementation Guide

> Reference guide for implementing classic Doom/Quake movement feel.
> Ordered for incremental implementation — each stage is testable before moving on.

---

## Current State

`PlayerController.cs` uses position-based movement:
- Input directly maps to velocity (no momentum)
- Movement stops instantly when input stops
- No air control while jumping
- Simple gravity + jump

---

## Implementation Stages

### Stage 1: Velocity Persistence (Foundation)

**Goal:** Movement has momentum — you slide when releasing input.

**Changes:**
- Add `Vector3 _velocity` field that persists between frames
- Accumulate velocity instead of setting it directly
- Apply velocity to `CharacterController.Move()`

**Test:** Release WASD while running — player should slide briefly before stopping.

**Code concept:**
```csharp
Vector3 _velocity;  // Persists between frames

void Update()
{
    // Instead of: moveWorld * _moveSpeed
    // Accumulate velocity, then apply
    _controller.Move(_velocity * Time.deltaTime);
}
```

---

### Stage 2: Ground Friction

**Goal:** Player slides on ground but eventually stops.

**Changes:**
- When grounded, apply friction to horizontal velocity each frame
- Friction reduces velocity over time: `velocity *= (1 - friction * deltaTime)`
- Vertical velocity (gravity/jump) handled separately

**Parameters:**
```csharp
[SerializeField] float _groundFriction = 6f;
```

**Test:**
- Run and release input — player slides then stops
- Higher friction = quicker stop, lower = more slippery
- Try values 4-8 to find the feel you want

---

### Stage 3: Ground Acceleration

**Goal:** Player accelerates toward input direction instead of instant max speed.

**Changes:**
- Calculate "wish direction" from input
- Accelerate velocity toward wish direction
- Cap speed at max ground speed

**Parameters:**
```csharp
[SerializeField] float _groundAcceleration = 10f;
[SerializeField] float _maxGroundSpeed = 7f;
```

**Test:**
- Tap forward briefly — player moves slower than holding forward
- Movement feels "weighty" but responsive

**Code concept:**
```csharp
void GroundMove(Vector3 wishDir)
{
    ApplyFriction();

    float currentSpeed = Vector3.Dot(_velocity, wishDir);
    float addSpeed = Mathf.Clamp(_maxGroundSpeed - currentSpeed, 0, _groundAcceleration * Time.deltaTime);
    _velocity += wishDir * addSpeed;
}
```

---

### Stage 4: Air Acceleration (Basic Air Control)

**Goal:** Player can influence direction mid-air, but with less control than on ground.

**Changes:**
- Detect if grounded or airborne
- Use different acceleration when airborne
- No friction in air (velocity preserved)

**Parameters:**
```csharp
[SerializeField] float _airAcceleration = 2f;
```

**Test:**
- Jump and try to turn — you can curve your trajectory slightly
- Much less responsive than ground movement
- Releasing input mid-air doesn't slow you down

---

### Stage 5: Air Control (Quake 3 Style)

**Goal:** Holding strafe + turning mouse allows tighter air curves.

**Changes:**
- Add "air control" factor that increases turn responsiveness in air
- Only applies when strafing without forward input
- Allows skilled players to curve around corners mid-jump

**Parameters:**
```csharp
[SerializeField] float _airControl = 0.3f;  // 0-1 range
```

**Test:**
- Jump, hold A or D (strafe only, no W), turn mouse
- Player curves in that direction more than with just air accel
- Feels like "steering" through the air

**Code concept:**
```csharp
void AirControl(Vector3 wishDir, float wishSpeed)
{
    // Only apply when moving forward in air
    if (Mathf.Abs(_forwardMove) < 0.001f || wishSpeed < 0.001f)
        return;

    float zSpeed = _velocity.y;
    _velocity.y = 0;

    float speed = _velocity.magnitude;
    _velocity.Normalize();

    float dot = Vector3.Dot(_velocity, wishDir);
    float k = 32f * _airControl * dot * dot * Time.deltaTime;

    _velocity = _velocity * speed + wishDir * k;
    _velocity.Normalize();
    _velocity *= speed;
    _velocity.y = zSpeed;
}
```

---

### Stage 6: Bunny Hopping (Optional/Advanced)

**Goal:** Jumping on the exact frame you land preserves momentum.

**Changes:**
- Track "just landed" state
- Skip friction on landing frame if jump is pressed
- Optionally add small speed bonus for well-timed hops

**Parameters:**
```csharp
[SerializeField] bool _allowBunnyHop = true;
[SerializeField] float _bunnyHopSpeedCap = 1.2f;  // 120% of max speed cap
```

**Test:**
- Run, jump, hold jump — if timed right, maintain or gain speed
- Mistimed hops lose speed to friction

**Note:** This is the mechanic that can feel "broken" if uncapped. Consider a soft cap.

---

### Stage 7: Strafe Jumping (Optional/Advanced)

**Goal:** Diagonal input + mouse turn while jumping gains speed beyond normal max.

**Changes:**
- Use the Quake projection-based acceleration formula
- Speed limit applies to acceleration direction, not total velocity
- Combined with bunny hopping, allows skilled speed gains

**Test:**
- Jump, hold W+A, smoothly turn mouse left
- Each jump gains a bit of speed
- Requires practice to execute

**Note:** This is the "exploit" that defined Quake competitive movement. Implement only if you want a high skill ceiling.

---

## Suggested Parameter Values

| Parameter | Quake 3 Default | Recommended Start | Notes |
|-----------|-----------------|-------------------|-------|
| `_groundFriction` | 6 | 6 | Lower = slipperier |
| `_groundAcceleration` | 10 | 10 | Higher = snappier |
| `_maxGroundSpeed` | 320 units | 7 | Scale to your world |
| `_airAcceleration` | 1 | 2 | Higher = more air control |
| `_airControl` | 0.3 | 0.3 | 0-1, affects strafe turning |
| `_jumpForce` | 270 units | 8 | Scale to your world |
| `_gravity` | 800 units | 20 | Quake gravity feels heavy |

---

## Reference Implementations

- [WiggleWizard/quake3-movement-unity3d](https://github.com/WiggleWizard/quake3-movement-unity3d) — Full Q3/CPM physics
- [IsaiahKelly/quake3-movement-for-unity](https://github.com/IsaiahKelly/quake3-movement-for-unity) — Clean Q3 port
- [fixin0/Quake-Like-Movement](https://github.com/fixin0/Quake-Like-Movement) — Modern Unity Input System compatible
- [Bunnyhopping from the Programmer's Perspective](https://adrianb.io/2015/02/14/bunnyhop.html) — Excellent technical breakdown

---

## Implementation Checklist

| Stage | Feature | Status | Notes |
|-------|---------|--------|-------|
| 1 | Velocity persistence | [ ] | Foundation — do this first |
| 2 | Ground friction | [ ] | Makes movement feel physical |
| 3 | Ground acceleration | [ ] | Weighty, responsive feel |
| 4 | Air acceleration | [ ] | Basic air influence |
| 5 | Air control | [ ] | Strafe + turn curves |
| 6 | Bunny hopping | [ ] | Optional — high skill ceiling |
| 7 | Strafe jumping | [ ] | Optional — competitive mechanic |

---

## Decision Point: After Stage 4

After implementing Stages 1-4, evaluate the feel:

- **If it feels good:** Stop here. You have momentum, friction, and basic air control.
- **If you want more skill expression:** Continue to Stage 5 (air control).
- **If you want competitive/speedrun potential:** Add Stages 6-7.

Stages 5-7 increase the skill ceiling significantly but can alienate casual players.

---

*Created: 2026-01-21*
