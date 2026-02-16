# Driving Battery Charger (MVP)

Unity MVP for a kiosk-friendly driving simulator loop:
- Endless 3-lane road driving
- Traffic + obstacle spawning
- Battery growth from distance + steering activity
- Collision penalties with integrity/lives
- Keyboard/gamepad fallback, plus wheel axis support

## Project structure

```text
/Scripts
  /Input
  /Vehicle
  /Spawner
  /Battery
  /UI
  /GameState
/Prefabs
  PlayerCar
  ObstacleCar
  Cone or Barrier
/Scenes
  Menu
  Calibration
  Game
  Results
```

## How to run

1. Open the repository as a Unity project (2021 LTS+ recommended).
2. Create scenes listed in `Scenes/README.md` and add them to Build Settings in this order:
   - Menu
   - Calibration
   - Game
   - Results
3. Create prefabs listed in `Prefabs/README.md` and assign them to `RoadObjectSpawner`.
4. In `Game` scene:
   - Add a player car GameObject with:
     - `PlayerInputReader`
     - `PlayerVehicleController`
     - `BatterySystem`
   - Add a `RaceGameState` object referencing player + battery components.
   - Add `RoadObjectSpawner` and wire traffic/obstacle prefabs + player transform.
   - Add HUD canvas with `HUDController` references.
5. Press Play.

## Input mapping (wheel + fallback)

`PlayerInputReader` uses legacy Input Manager axis names:
- `Wheel` (preferred steering wheel axis)
- `Horizontal` (fallback steer for keyboard/gamepad left stick)
- `Vertical` (throttle: keyboard/gamepad)
- `Brake` (optional separate brake axis / trigger)

Fallback controls always work:
- Keyboard: `A/D` steer, `W` accelerate, `S` brake
- Gamepad: left stick steer through `Horizontal`, triggers through `Vertical`/`Brake` mappings

### Wheel mapping notes

1. In **Edit > Project Settings > Input Manager**, add or map a `Wheel` axis.
2. Set gravity/sensitivity to match your wheel driver output.
3. Use `Calibration` scene sliders to tune deadzone and steer sensitivity.

## Battery math and anti-exploit

Per frame in `BatterySystem`:

```text
distanceDelta_m = speed_mps * dt
wheelDelta_deg = abs(currentWheelAngleDeg - previousWheelAngleDeg)

battery += kDist * distanceDelta_m + kWheel * wheelDelta_deg
```

Anti-exploit safeguards:
- Wheel gain only counts when `speed > minSpeed`
- Wheel contribution is capped each second by `wheelGainCap` (`maxWheelGainPerSec` behavior)

Collision behavior:
- On hazard trigger, integrity (`3` lives default) decreases by 1
- Battery gets a penalty (`batteryPenaltyOnHit`)
- Run ends when integrity reaches 0

## Tuning (Calibration scene)

`CalibrationMenuController` exposes sliders for:
- steer sensitivity
- deadzone
- `kDist`
- `kWheel`
- `minSpeed`
- `wheelGainCap`

All values + best score persist via `PlayerPrefs`.

## Results / persistence

`Results` scene shows:
- Run distance
- Battery %
- Best distance (stored locally in PlayerPrefs)

Best score updates automatically when a run ends and beats previous best.
