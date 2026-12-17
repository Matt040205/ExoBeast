# Lighting, atmosphere and reflections

Begin with the [approved intent](ART_DIRECTION.md) and the active rendering path. Check the installed pipeline, renderer, camera stack, quality tier, Volume layers, local overrides and available diagnostic tools. Use settings appropriate to that project. A package listed in the manifest alone does not establish the active renderer.

## Establish the light

For a new setup, use the sequence below. For repairs, first reproduce the issue in the unmodified look and isolate the smallest relevant stage. Use task-local copies for diagnostics. Preserve shared profiles, global settings and existing bake outputs.

1. Inspect large shapes in neutral materials with grading and decorative effects temporarily isolated. Keep a normal render for comparison.
2. Identify the main source, its direction, apparent size, shadow softness and intended time of day. Check the value hierarchy in grayscale. Preserve intentional graphic or stylized lighting.
3. Balance sky, ambient, bounce and local sources. Examine deep shade, silhouettes, surfaces facing away from the key and transitions between interior and exterior.
4. Check static and moving objects under the same conditions. Inspect lightmaps, probe data, shadow distance, bias, seams, leaks and contact as relevant. Check bake destinations before creating new lighting data.
5. Add or adjust exposure, tone mapping, grading, fog, emissive accents and bloom individually. State the purpose of each significant change. Check highlight detail, dark readability and the response during camera movement.
6. Compare the player view and adjacent angles against the appropriate references. Restore temporary diagnostics. Confirm the intended state in the actual game camera.

## Diagnose reflections by tracing the signal

Identify the receiver, the object expected in the reflection and the mechanism actually producing it. Possibilities include a sky fallback, baked or realtime cubemap, planar capture, screen-space technique or custom shader pass. Multiple sources can be combined. Follow the installed implementation.

| Symptom | Isolate first | Discriminating check |
| --- | --- | --- |
| Soft or pixelated detail | Source resolution, target scale, filtering, mip selection, roughness and compression | Compare the source texture to the final surface at native resolution. Use a temporary smooth receiver to isolate material response |
| Missing object or shader effect | Capture timing, layer masks, camera filtering, passes, transparency and updates | Determine whether the object is absent from the capture itself or lost during shading. Compare an opaque control in the same position |
| Sudden swap along a street | Probe volumes, overlap, blending, priority and sky fallback | Cross the same boundary in both directions while observing the same receiver |
| Sliding, offset or distorted reflection | Projection, probe origin, proxy volume, plane orientation, normals and scale | Move laterally past a straight landmark. Compare near and far edges |
| Shimmer or disappearance at the screen edge | Source visibility, temporal history, depth and sampling | Repeat a fixed turn and inspect the source when the reflected object leaves the frame |
| Stale moving object | Baked content, refresh policy and synchronization | Compare the source and receiver before and after a known movement |

For URP, check the project's actual renderer and package version before relying on blending or box projection. Inspect probe bounds and blend distances in context. A cubemap approximates the surroundings from a capture point. A screen-space source can lack off-screen information. Explain an inherent limit before proposing a different technique.

Use the Frame Debugger or available render diagnostics to inspect the relevant draw or target when possible. Keep hypotheses separate from observations. Change one cause at a time and compare the same angle, then repeat the route. Raising resolution cannot restore a missing draw.

## Acceptance

A corrected reflection should honor the intended material, stay coherent on the player route and preserve unrelated surfaces. Include a close crop, an oblique view and a short motion sample when available. Check additional camera passes, shadow work, refresh cost and render texture memory with [Performance](PERFORMANCE.md). If a global change is needed, report the finding, scope and safest reversible test before seeking approval. Follow [Visual QA](VISUAL_QA.md).
