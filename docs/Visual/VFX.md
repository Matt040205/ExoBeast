# VFX placement and motion

Start with what the player should understand, when they need the information and what they must still see. Match the [art direction](ART_DIRECTION.md). Use the project's existing Particle System, VFX Graph, shader, animation or other implementation. Keep source assets editable and preserve gameplay timing.

## Plan a readable event

- **Purpose.** Identify the source, target, attachment point, spatial extent and whether the effect is a gameplay cue, response or ambient detail.
- **Timing.** Mark the trigger, anticipation if appropriate, peak, decay and end. Compare the peak with the existing animation, sound and gameplay event. Keep the visible footprint consistent with the intended area of effect.
- **Shape.** Establish the primary silhouette at normal gameplay distance. Add motion, highlights and secondary particles only where they clarify direction, energy or material.
- **Space.** Choose local or world simulation according to what should remain attached. Test a moving, rotating and abruptly stopping emitter. Check orientation, pivots and scale across parent transforms.
- **Motion.** Match gravity, drag, emission rhythm, acceleration and contact to the source or stylized intent. Use phase offsets for independent loops and preserve synchronization when it communicates information.

## Diagnose in play

| Observed issue | Check | Trial |
| --- | --- | --- |
| Detached spark or trailing impact | Spawn frame, socket motion and simulation space | Replay the emitter moving and stopping |
| Loop pulses across the whole scene | Start phase, shared time source and seeds | Compare a synchronized cue with independent ambient instances |
| Pop near a camera edge | Bounds, culling and lifetime | Pan away and return while the effect is alive |
| Hard intersection or sorting error | Depth, draw order, transparency and overlap | Check against opaque and transparent backgrounds from two angles |
| Hit disappears against a bright surface | Silhouette, value, duration and exposure | Compare bright and dark locations at gameplay scale |
| Effect masks gameplay | Screen coverage, duration, bloom and layering | Inspect the busiest plausible encounter, including the HUD |

## Example study

For a shock pulse, keep the gameplay trigger and radius fixed. Compare a thin advancing rim with a short central flash against a broader fading band. Use the same camera, trigger and background. Prefer the option that makes direction and timing readable without covering the target. This example is optional.

## Validate the complete lifetime

1. Record a baseline event and replay it under matched conditions. Use a repeatable seed for comparison, then sample natural variation if relevant.
2. Inspect first frame, peak, dissipation and cleanup at normal speed, then inspect suspect frames. Include nearby and distant views and a plausible overlap case. Check pausing, interruption, reactivation and pooling if used.
3. Confirm disabled effects stop emitting and pooled instances reset trails, state and child effects as intended. Check camera cuts, occlusion and the return to idle.
4. Inspect screen coverage, transparent overdraw, particle or instance counts, lights, distortion passes, bounds and frame cost. See [Performance](PERFORMANCE.md). Protect the gameplay cue when reducing cost.
5. Use [Visual QA](VISUAL_QA.md) for evidence. If audio or motion could not be inspected, identify the unverified timing or synchronization. Keep scripts, event timing and gameplay collision unchanged unless explicitly in scope.
