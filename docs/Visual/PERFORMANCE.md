# Rendering performance and budgets

Use this guide when work can change cost materially or the brief asks for optimization. Preserve the approved visual result and gameplay. Keep measured values, targets and estimates separate.

## Target and baseline

Populate confirmed budgets by platform, quality level and scenario. A dash means **unassigned**. Never infer a shipping target from the developer's workstation. When no target exists, report measured deltas without inventing a pass threshold.

| Platform / tier | Resolution / scale | Scenario or view | Target FPS | Frame budget (ms) | Source |
| --- | --- | --- | --- | --- | --- |
| — | — | — | — | — | — |

| View or run | CPU (ms) | GPU (ms) | Draw calls | Batches | Triangles | Texture memory (MiB) | Extra target memory (MiB) |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Budget | — | — | — | — | — | — | — |
| Before | — | — | — | — | — | — | — |
| After | — | — | — | — | — | — | — |

Copy rows to the task notes. State the counter, unit, tool and scope. Texture memory may reflect all loaded content. Label global or process-wide readings accordingly. Keep them separate from per-view submissions. Do not substitute batches for draw calls. For a fixed rate, the frame interval in milliseconds equals 1000 divided by the target FPS. CPU and GPU work can overlap. Avoid adding their timings as a frame estimate.

## Measure a repeatable scenario

1. Record the Unity version, pipeline and renderer, graphics API, hardware, build type, quality level, resolution, render scale, dynamic resolution behavior, VSync, frame cap and profiling options.
2. Use the [same views](../../ArtRef/cameras.md), [route](../../ArtRef/paths.md), lighting, seed, loaded content and gameplay state. Warm up shaders and streaming before sampling steady state. Measure cold-start and traversal spikes separately when relevant.
3. Prefer an available player build on the target device for shipping claims. Label Editor tests and development-build overhead. Avoid changing project settings to obtain a number without approval.
4. Use Unity Profiler for supported timing and memory counters. Use the Frame Debugger to inspect passes, targets and draws. Use live timing measurements to assess real-time cost. Mark unavailable counters as unmeasured.
5. Repeat comparable runs. Record sample length and report median frame time plus p95 or notable spikes when enough frame samples exist. Explain noise, thermal changes or other confounders. Keep an unchanged control if possible.

## Optimize the demonstrated bottleneck

| Evidence | Candidate actions within scope | Visual regression check |
| --- | --- | --- |
| Many submissions from repeated props | Check material proliferation, compatible batching or instancing and visibility | Per-instance color, lighting and culling still work |
| Geometry or shadow cost at distance | Evaluate LODs, silhouettes, shadow casters and occlusion | Approach, retreat, reflected view and shadow continuity |
| Large transparent effects | Reduce unnecessary layers, coverage or lifetime | Timing and readability in the busiest scene |
| Expensive reflection or extra camera | Check redundant updates, masks, target size and refresh policy | Motion stability, reflected detail and missing objects |
| Memory or streaming pressure | Identify dominant textures, meshes, render targets and duplicates | Native-size crops, transitions and loading behavior |

Use LODs when screen coverage, repetition and measured savings warrant them. Avoid automatic LOD generation for every prop. Inspect popping and cross-fade cost on the route. Preserve off-camera contributions to shadows, reflections and gameplay.

## Close the comparison

Change one major variable per trial. Compare the measured change with run-to-run noise and [matched captures](VISUAL_QA.md). Report before, after, delta, budget status and any trade-off. Keep unknowns explicit. If further gains require protected settings, document the smallest proposed change and its expected impact. Do not present an estimate as measured performance.
