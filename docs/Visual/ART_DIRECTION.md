# Art direction and decision record

Use this guide when a change affects the identity or readability of a scene. The project team owns the decisions below. Fill in confirmed values as they become available. Empty fields mean unknown and do not block a local fix.

## Project facts

ExoBeast · Solana, checked on 2026-12-16. Recheck the active editor, scene and quality tier for each implementation. The [district notes](../mapas/Ponte.md) provide context for the map.

| Item | Confirmed value | Evidence or scope |
| --- | --- | --- |
| Unity version, render pipeline and renderer | [6000.3.10f1](../../ProjectSettings/ProjectVersion.txt), [URP 17.0.4](../../Packages/manifest.json), [meuURP](../../Assets/ShadersGlobais/meuURP.asset) with [PC_Renderer](../../Assets/Configurações/Settings/PC_Renderer.asset) | Default renderer for the PC quality override |
| Target platform, display and quality tier | StandaloneWindows64 in the editor, [PC](../../ProjectSettings/QualitySettings.asset) | Display and performance targets remain open. See [Performance](PERFORMANCE.md). |
| Gameplay camera, projection, FOV or orthographic size | Main Camera, Cinemachine CM_Normal, perspective, roughly 60° vertical | Check CM_Aim and Build Camera separately. [Reference views](../mapas/solana/polimento/cameras.csv) include the top view. |
| Player dimensions, camera height or offset, world scale | Ayame 02b reference pose 1.65 m, test capsule 1.50 m high and 0.75 m across | [Collision study](../mapas/solana/colisoes/README.md). The earlier [Samurai Variant](../mapas/solana/polimento/README.md) test used a different capsule, 2.40 m high and 1.00 m across. Recheck the active character and rig. |
| Playable routes, landmarks and protected sightlines | Ponte and Esgoto routes, both spawn approaches, bridge deck and channel, Aqua ramp, eight tower pads and City Hall crystal | [Six boundary boxes and volumes](../mapas/solana/colisoes/volumes-em-jogo.csv). Being inside the perimeter does not establish walkability. |
| Approved scenes, references and visual boundaries | [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity) is the inspected gameplay scene. [Pacific Rev. 01](../../Assets/Experiments/Storefronts/Revisao01/Pacific_Rev01.unity) is a separate experiment. | Check the [reference index](../../ArtRef/README.md) for approvals. The experiment is pending art review. |
| Naming, asset folders and prefab conventions | [Solana](../../Assets/Mapas/Solana) and [Storefronts experiments](../../Assets/Experiments/Storefronts/Revisao01) | Check the mesh source in the [inventory](../mapas/solana/colisoes/inventario.csv) before editing generated content. |

## Read the scene before designing

For new areas and major revisions, write a short art read in Portuguese before the first visual change. Use five to eight lines in a progress note or task record. Reuse an existing approved read when it still applies. For a targeted repair, state the visual invariant to preserve.

- **Purpose and story.** Who uses the place, what happened here and what should the player notice or do?
- **Shapes and scale.** Identify silhouettes, proportions, modular rhythm, cultural or architectural influences and intentional exaggeration.
- **Values and palette.** Describe the largest light and dark masses, accent colors, depth separation and the intended mood.
- **Surfaces and light.** Establish how materials respond to light, the degree of stylization, weather and the logic of wear.
- **Density and motion.** Map busy clusters, quiet areas, movement and the information that must remain readable.
- **Key views.** Name the intended read for each relevant [camera](../../ArtRef/cameras.md). A route or a quiet composition can be the intended read.

## Give references distinct jobs

Match each reference to the decision it informs. Photograph A may establish curb height while concept B sets the palette. An approved gameplay capture can establish the contrast needed around the player. Extract principles without copying designs or importing unapproved assets.

When references conflict, check their intended roles, scope and approval status. If the conflict affects only appearance, compare two reversible studies. If it changes core gameplay or a protected commitment, ask before that change. For weak references, identify the missing evidence specifically, such as a street-level side view in overcast light.

## Explore deliberately

For a consequential unresolved choice, hold the camera, gameplay state and unrelated variables fixed. Vary one artistic premise per study. Use cheap studies first, then [compare the results](VISUAL_QA.md). Explain which option best meets the brief and what it costs. Skip variants for settled choices and mechanical repairs.

Judge every addition in context. Preserve intentional order, cleanliness, flat color, repetition, empty space and asymmetry when the design calls for them. Realism is one possible goal. Remove or reshape an impressive detail if it weakens the project's identity or obscures a gameplay cue.

## Signs and typography in Solana

Choose lettering for the people who run each building. Consider the service, date of installation, viewing distance, physical support and the tools the sign maker would use. Compare neighbouring names in silhouette with color removed. If they still look like one franchise, revisit stroke, width, spacing, case, baseline and construction. Changing only the tint or swapping similar fonts leaves the problem intact.

Keep repeated appearances of one shop recognizable from either direction. A rooftop building name can predate a tenant. Give prices, opening hours and temporary notices a legible supporting role. Reuse the civic system for bus stops, street names and public directions. Check spelling and accents, kerning, mounting, emissions in shade and the approach at player height. Compare the signs together in the street before approving individual designs. Preserve the visual priority of gameplay cues.

## Decision memory

No choices ship pre-approved. Record durable decisions here when documentation edits are in scope. Otherwise provide a proposed entry in the report. Temporary hypotheses belong in the task notes. Never promote a proposal based on silence.

| ID / date | Scope and status | Decision and reason | Evidence or approval | Revisit when |
| --- | --- | --- | --- | --- |
| SOL-01 / 2026-12-16 | Pacific, Solana · proposed | Study distinct storefronts through their use at street level. Preserve routes and local landmarks. | [Antes das sete](../mapas/solana/direcao/README.md) · [17 locations](../mapas/solana/direcao/index.html). The story and model choices await review. | Compare the three windows from both directions in gameplay before extending the approach. |
| SOL-02 / 2026-12-16 | Solana · approved principle | Select distinct lettering by building and use. Keep repeated brands and shared public signage consistent. | Direct owner feedback on repeated lettering. The [Pacific 02 designs](../mapas/solana/direcao/pacific02.md) are study variants awaiting review. | Review at every new storefront and whenever signs are seen together on a route. |

Use `proposed`, `approved`, `rejected` or `superseded`. Preserve why an alternative was rejected, successful techniques worth reusing and known limitations. Link superseded decisions to their replacements. Reuse approved decisions within their scope. If new evidence challenges one, show the discrepancy before changing direction.

**Illustrative entry only.** A civic square keeps evenly spaced columns to reinforce its ceremonial axis. Seating varies only in shaded side areas. Revisit if a new camera route obscures the entrance. This example establishes no project requirement.
