# City Car Driving: force feedback parameters

The force feedback values of City Car Driving are not officially documented. This page collects what we found out
by testing with a **Logitech G29** and game version **1.5.12**.

Each entry is marked:

- ✅ **tested**: observed while driving
- ❓ **assumption**: derived from the name, the original values or DirectInput, not confirmed

Corrections and results from other wheels are welcome. Please open an
[issue](https://github.com/bismosa/CCD-FFB-Tuner/issues).

## Where the values are

```
City Car Driving\data\gamedata\cars\<car>\CarProperty.ini
```

- Every car has its own file. The values are in the sections `[Force Feedback.*]`.
- Of the 51 car folders we looked at, 30 have these sections. The others are probably traffic cars only.
- ✅ The game reads the file when a drive is loaded. **Restart the drive after every change.**
- Make a backup first. The files contain Cyrillic comments that are not stored as UTF-8. An editor that converts the
  file changes these comments.
- Always use a point as decimal separator: `0.04`, not `0,04`.

## First: the strength in the game

✅ The force feedback strength in the game settings scales **all** effects. Values that feel good at 25 % (slider at the
far left) can make the wheel shake violently at 100 %. Always mention this setting when you share values.

## Self-centering: `[Force Feedback.SideForce]`

The self-centering is not a spring. The game calculates a force from speed and steering angle.

| Parameter | Original | Effect |
|---|---|---|
| `ff_SideForce_enabled` | `true` | Turns the force on or off. |
| `ff_SideForce_SteeringFactorLimit` | 0.1 | ✅ **The most important value.** Steering angle at which the full force is reached. **Smaller = stronger.** See below. |
| `ff_SideForce_MaxSpeed` | 30 or 60 | ✅ Speed at which the full force is reached. Smaller = the wheel returns at lower speed. The unit is unknown. |
| `ff_SideForce_AngleFactor`, `ff_SideForce_SpeedFactor` | 0.5 / 0.5 or 0.7 / 0.3 | Lowering both together with the steering resistance made the wheel clearly weaker ✅. Probably shares of the overall force, since they always add up to 1 in the original files ❓. At 5.0 the wheel returns during emergency braking, with little change to normal self-centering ✅. |
| `ff_SideForce_GasFactor` | 0.2 | ✅ No noticeable effect. |
| `ff_SideForce_SteeringFactorDeadZone` | 0.0 | ❓ Range around the center without force. |
| `ff_SideForce_Transformation` | `DeadZone=0.01` (some cars 0.00), `Curvature=1`, `ReflectCurve=true` | ❓ Shape of the force curve. |

Observations for `SteeringFactorLimit`:

| Value | Result |
|---|---|
| 1.0 | no self-centering |
| 0.1 (original) | hardly any force up to about 45° to the left and right |
| 0.02 to 0.05 | feels good |
| 0.01 | feels good at 25 % strength in the game, shakes at 100 % |
| 0.0 | strong force, the wheel oscillates |

## Steering resistance: `[Force Feedback.SteeringResistance]`

Slows down every movement of the wheel. ❓ This should also dampen oscillation.

| Parameter | Original | Effect |
|---|---|---|
| `ff_SteeringResistance_enabled` | `true` | ✅ `false` makes the steering light, but does not improve self-centering. |
| `ff_SteeringResistanceAdd` | 0.2 or 0.3 | Strength. ✅ At standstill the amount made no difference, only 0 turned the resistance off. |
| `ff_SteeringResistancePoint` | `Speed=5, Resistance=0.3` | ❓ Resistance at a certain speed. Missing in some cars. |
| `ff_SteeringResistanceMax` | 8000 or 10000 | ❓ Upper limit. Missing in some cars. |

## Crash: `[Force Feedback.Crash]`

✅ With the original values the wheel only twitches for a moment. This was much better:

```ini
ff_Crash_periodic = (type=0, Magnitude=10000, Period=120000, Phase=0, Offset=0)
ff_Crash_duration = 400000
ff_Crash_envelope = (AttackLevel=10000, AttackTime=20000, FadeLevel=0, FadeTime=250000)
```

| Parameter | Original | Effect |
|---|---|---|
| `type` | 1 (sine) | Waveform: 0 square, 1 sine, 2 triangle, 3 sawtooth up, 4 sawtooth down. The names 0 to 3 come from a comment in the game files. |
| `Magnitude` | 1000 | Strength. ❓ The maximum is probably 10000. |
| `Period` | 10000 | ❓ Length of one wave in microseconds. 10000 = 100 Hz, which a G29 can hardly reproduce. |
| `Offset` | 0 | ❓ Constant pressure in one direction during the effect. |
| `ff_Crash_duration` | -1 | ❓ Duration in microseconds, -1 = endless. |
| `ff_Crash_envelope` | `AttackLevel=2000, AttackTime=10000, FadeLevel=0, FadeTime=50000` | ❓ Strength at the beginning and end, and the time to get there and to fade out, in microseconds. |

## Vibration

| Section | Original | Effect |
|---|---|---|
| `SuspensionTrembling` | on, `magnitude_factor=50000`, `delta=0.01` | ✅ Effect on curbs and grass. ❓ `delta` is probably the threshold: smaller = reacts to smaller bumps. |
| `StartEngine` | on, `Magnitude=2000`, `Period=50000` | ✅ Vibration when the engine starts. 20000 was noticeably stronger than 2000. |
| `GroundTrembling` | **off**, `Period=1000` | ❓ Vibration caused by the ground. 1000 = 1000 Hz, probably too fast for a G29. Try 25000 to 50000 (40 to 20 Hz). |
| `LowSpeedTrembling` | **off**, `Period=1000`, `EndOfLowSpeed=50`, `StartDelay=5500000` | ❓ Vibration at low speed, up to `EndOfLowSpeed`, after a delay. |

## Example values for Car01 (Logitech G29)

| Parameter | Original | Strength 25 % | Strength 100 % |
|---|---|---|---|
| `SteeringFactorLimit` | 0.1 | 0.01 | 0.04 |
| `MaxSpeed` | 60 | 3 | 6 |
| `AngleFactor` / `SpeedFactor` | 0.5 / 0.5 | 0.5 / 0.5 | 0.1 / 0.1 |
| `SteeringResistanceAdd` and `Resistance` | 0.3 | 0.03 | 0.03 |

The values for 25 % are the better tested ones. The values for 100 % are a starting point.

> **Caution:** The wheel can move suddenly and with force. Change one value at a time, in small steps.

## Things that did not work

- `game.ini`, section `[simulator]`, `sim_ff_*`: belongs to professional simulator hardware, no effect.
- `p_player_setup.ini`, `WheelForceFeedbackMultiplier`: no effect in our test.
- The centering spring in G HUB: works against the force feedback of the game and causes strong humming. Leave it off.

## Open questions

- How can steering become lighter at standstill without turning the resistance off?
- After a crash, the wheel sometimes turns to the center and then slowly on to the opposite stop. Why?
- Which frequencies are useful for `GroundTrembling` and `LowSpeedTrembling`?
- Good values for other wheels and other cars
