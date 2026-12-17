# Visual QA and refinement

A successful compilation or a saved screenshot alone cannot establish visual quality. Inspect the rendered result and state what you actually observed. Preserve the [project safeguards](../../UNITY_VISUAL.md).

For reversible art edits, use matched visual evidence and relevant existing project checks. For reusable tools, capture scripts or procedural generators, add focused tests for the behavior introduced, such as repeatability, exclusion zones or restoring the original state. Do not install test infrastructure for a one-off visual adjustment.

## Choose coverage

| Task | Minimum useful comparison | Expand when |
| --- | --- | --- |
| Local correction | Affected player view before and after, plus the angle or close-up that exposes the fault | A shared dependency or adjacent view may regress |
| New area or redesign | All named views in scope, including approach, player height and close contact | A landmark, route or adjacent area changes |
| Motion, VFX, LODs or view-dependent artifacts | Repeat the same route or event with matched timing | A transition fails or frame timing changes |
| New scene without a baseline | Preserve the first reviewable blockout and compare later versions to it | Label it explicitly as a blockout |

Use the [camera register](../../ArtRef/cameras.md) and [route register](../../ArtRef/paths.md) where available. For missing entries, use repeatable temporary views based on the actual camera and record them with the evidence. Do not write into the reference folder.

## Capture an honest comparison

1. Before changes, identify the symptom, success condition and protected features. Capture the baseline if possible. When only prior images exist, record their provenance and limits.
2. Match camera transform, projection, FOV, aspect, resolution, render scale, quality, lighting state, time, weather, exposure behavior, post stack, seed and gameplay state where relevant. Allow temporal effects and exposure to settle. Document intentional differences.
3. Use the Game view or a player build for gameplay claims. Keep gizmos out of the comparison. Label Scene view, offline renders and debug views as diagnostic. Low-resolution previews help exploration. Recheck at the target resolution before claiming a detail or aliasing issue is resolved.
4. For A/B studies, isolate branches of the scene with separate copies or mutually exclusive roots. Keep one active camera rig and intended lighting state. Check for shared bake data, duplicate effects or scripts, and inactive variants influencing the comparison.
5. Compare matched images side by side and with the relevant reference. If the change under test is the camera itself, also preserve a fixed world-space comparison.

## Inspect with a purpose

Use the checks that can expose the requested issue. For a broad composition review, run the still-image checks on each key view.

| Check | Look for |
| --- | --- |
| Full-color view at gameplay size | Direction, emphasis, color separation, visual noise and obstruction of interaction cues |
| Grayscale preview | Value hierarchy, silhouettes and depth. Check the original color image before judging a color-led design |
| Thumbnail near 10% | Whether the landmark, route or threat still reads |
| Native-resolution crop | Tiling, seams, aliasing, roughness, texel density, contact and reflected detail |
| Adjacent angle or reverse route | Floating objects, broken facades, clipping, repetition and unstable reflections |
| Continuous motion | Sliding, pops, shimmer, disappearing effects, timing and distracting loops |

When motion matters, record the same path or event with timestamps. Inspect playback and revisit questionable segments. If video inspection is unavailable, inspect ordered frames at recorded times. State what the sampling cannot establish, especially pacing, smoothness and single-frame artifacts.

## Decide what to change

- Record only supported findings. A view may have zero defects. Separate confirmed defects, unverified hypotheses, artistic preferences and optional refinements.
- For each important finding record view or timestamp, visible symptom, likely cause, confidence and the test that would distinguish competing causes. A screenshot may establish a symptom without establishing its cause.
- Prioritize gameplay regressions and broken assets, then visible deviations from the brief, then polish. Investigate the cause before masking a symptom. Keep unrelated issues out of the edit.
- Keep the best validated working version. Compare each iteration to it and to the baseline. Undo only your own regressive edits. If the premise fails, try a different composition or mechanism.
- Stop once the acceptance criteria are met. If gains become marginal or the available budget ends first, retain the best safe version and disclose any unmet criteria. Never force a defect count or an extra iteration.

## Evidence and reporting

For authorized captures, make a fresh run directory under `Captures/<task-name>/<run-id>/` at the project root. Use `before/`, `after/`, `variantA/` and `variantB/` as needed. Keep earlier runs intact. Example paths follow.

```text
Captures/plaza/001/before/approach.png
Captures/plaza/001/after/approach.png
Captures/plaza/001/after/crossing_t03.20.png
Captures/plaza/001/notes.md
```

Record view settings, route timing, version, comparison limits and measurements in the notes when useful. Keep diagnostic derivatives separate from source captures. For read-only work, refer to existing evidence and use the response for notes.

- **Inspecionado** — directly examined rendered evidence covering the relevant acceptance criteria.
- **Parcialmente inspecionado** — examined some evidence. Name missing angles, motion, baseline or target conditions.
- **Não inspecionado** — no rendered evidence examined. Say what was checked instead.

Inspection status describes coverage. Report failed criteria even after full inspection. Performance and artistic approval are separate judgments.

Use the following short report in Portuguese. Omit empty optional lines. Do not repeat the entire art read.

```text
Resultado — mudança ou conclusão e cena de trabalho.
Evidência — caminhos ou capturas, vista e instante relevante.
Qualidade — defeitos corrigidos, pendências e impacto observado.
Validação — cobertura visual e limites. Desempenho medido ou não medido.
Decisão — hipótese relevante ou pergunta pendente, recomendação e custo.
Próximo passo — só quando houver trabalho útil ou escolha em aberto.
```
