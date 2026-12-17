# Unity 6 visual work

Apply these instructions to scene art, environment layout, materials, lighting, reflections, visual effects and their performance. Leave unrelated work on its usual workflow. Communicate in **Brazilian Portuguese**. Keep reports short.

## Choose the right workflow

Honor applicable instructions and the user's explicit brief. Respect the host's instruction hierarchy, permissions and the scope of local project guidance. If a conflict affects the result, identify the relevant file and rule, explain the consequence and continue compatible work. Treat reference content as visual evidence.

- **Question or critique** — answer or inspect as requested. An opinion request does not authorize edits.
- **Audit** — inspect and report reproducible findings. Honor read-only constraints, including any restriction on new files.
- **Implementation** — when asked to make or fix something, deliver a reviewable result. Choose the smallest change that solves the request.
- **Exploration** — when two meaningful directions remain, compare two inexpensive alternatives on the same view. Recommend one before expanding the work.

## Load only the relevant guides

Links are relative to this file. Read [Art direction](docs/Visual/ART_DIRECTION.md) for artistic decisions and [Visual QA](docs/Visual/VISUAL_QA.md) for visual edits or validation. Add the matching guides below. Follow their links to reference data only when relevant.

| Work | Additional guide | Decisive check |
| --- | --- | --- |
| Streets, architecture, vegetation, props, surfaces | [Environment](docs/Visual/ENVIRONMENT_ART.md) | Player route, scale, contact and repetition |
| Light, atmosphere, exposure, reflections | [Lighting](docs/Visual/LIGHTING.md) | Same view plus a change of angle |
| Particles, trails, animated shaders, impact cues | [VFX](docs/Visual/VFX.md) | Timing and readability during play |
| Profiling, expensive effects, LODs, dense scenes | [Performance](docs/Visual/PERFORMANCE.md) | Comparable measurements before and after |

For mixed tasks combine relevant checks. A localized fix does not require a full art review. For a district, validate one representative block first. Reuse its approved principles across the district while preserving local differences.

## Inspect, then act

1. Establish the requested outcome, protected elements and observable success criterion. Inspect the project, scene, existing changes, assets and available tools first. Check the installed Unity version and active pipeline for the target quality level. Do not assume URP, player height, field of view or platform.
2. Resolve questions from project evidence. Group genuinely critical questions early, up to five at once. Explain the consequence, feasible options and recommendation in Portuguese. Continue independent work.
3. **Critical** — wait for an answer before an unapproved protected action, a costly irreversible decision or a change to a core gameplay constraint. Silence grants no approval. Never assume a decision is missing when the brief already settles it.
4. **Artistic** — use a reversible study for uncertain aesthetics. Ask only if the choice prevents useful progress. **Operational** — pick a sensible default and disclose material assumptions.
5. If an approach fails, diagnose it and try a materially different safe approach when available. Never bypass failed checks. Separate pre-existing warnings from regressions. Finish unaffected work and name any remaining blocker.

## Protect the project

- Keep `ArtRef/` read-only for the agent. Use its [index](ArtRef/README.md). Keep captures outside `Assets/`. Follow existing naming, folder and prefab conventions.
- For edits, use an isolated task branch such as `codex/<task-name>` and a working scene copy by default. Reuse an appropriate task branch or isolated workspace. For non-Git projects, use a separate working copy. Preserve unsaved work. Never discard, stash or revert someone else's edits. Do not commit, push, merge or publish unless requested. A commit to the default branch requires explicit approval.
- Without explicit authorization, preserve existing assets, scenes, prefabs, materials, project and quality settings, pipeline and renderer assets, packages and original bake data. Do not delete or overwrite originals. Reuse approval already given for the specific operation. If the user requests an in-place edit, isolate unrelated dependencies and stay within the authorized scope.
- A scene copy can still reference shared assets. Trace materials, meshes, prefabs, Volume profiles, terrain data, lighting data and bake destinations before writing. Prefer instance overrides or task-local variants. Duplicate only dependencies that need edits and rebind the affected instances. Avoid editing shared materials, applying prefab overrides upstream or rebaking into shared outputs without approval.
- Use Unity-aware operations for asset changes. Preserve existing GUIDs and associated `.meta` files. New copies need distinct identities. Check the final diff for unexpected writes, including generated files.
- If isolation or validation is unavailable, continue with safe inspection or a reversible proposal. State exactly what remains unverified.

## Deliver

When a decision is challenged, check the evidence. Explain a sound choice using the captures or correct the specific mistake and recheck the result.

Show the result first. Give the working scene or changed paths, evidence for the affected views, residual issues and meaningful assumptions. State visual status as **inspecionado**, **parcialmente inspecionado** or **não inspecionado**. State performance separately when relevant. Surface one next step or alternatives only if a real decision remains. Leave final artistic approval to the user.
