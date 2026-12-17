# Environment art and set dressing

Use the [art direction](ART_DIRECTION.md) and actual gameplay camera. Establish a readable route and believable construction before increasing prop count. Apply these checks as diagnostic prompts. Intentional symmetry, sparse space and standard dimensions can be essential.

## Shape the space

1. Identify the playable boundary, approach directions, interactions, landmarks and views from elevated or reverse angles. Preserve collision, navigation, cover, sightlines, spawn clearances and mission cues unless changes are in scope.
2. For a new layout, block out the major masses in neutral materials on a working copy. Walk the route at gameplay speed. Check where players can move, where they should look and where the scene should pause visually.
3. Compose a few dominant forms, then secondary supports, then small detail. Place landmarks deliberately. Use framing, light, leading edges and quiet spaces. Avoid making every object compete for the same attention.
4. Write one sentence about who uses each important space. Use it to select clusters and placement. A bus stop needs a path to the curb and room to queue. Add only details supported by the location.

## Build the ground and its edges

For streets, map terrain, drainage and land use. Define roadway, curb, sidewalk, crossings, entrances, parking and planted areas as connected surfaces. Check changes of level, ramps, driveways, paving joints, runoff and transitions between soil and hard surfaces. Choose the mesh or terrain approach that fits the project.

Inspect intersections from above and at player height. Check whether parked cars could reach their spaces and pedestrians could reach destinations. Verify surface transitions in shadow and sunlight. Preserve intentional paving in plazas and courtyards.

## Choose variation by object class

| Class | Preserve | Vary when justified |
| --- | --- | --- |
| Modular architecture, curbs, stairs and doors | Dimensions, joints, rhythm, grid, access and clearance | Module choice, repairs, occupied units |
| Standard poles, hydrants, markings and signs | Size, mounting, orientation and service access | Condition, model family, placement by function |
| Vehicles of the same model | Body scale, wheel contact and proportions | Parking angle, paint, load and condition |
| Trees, shrubs and rocks | Species, climate, growth pattern and believable proportions | Age, silhouette, spacing, tilt and size within observed ranges |
| Personal props and clutter | Gravity, use, attachment and access | Clusters, orientation and traces of recent activity |

No global scale jitter. Regular avenues may need aligned trees. For organic placement, use clusters or Poisson-disk sampling where suitable. Preserve exclusion zones around doors, paths, infrastructure and gameplay. Save the seed and parameters. Inspect each affected key view and adjust the result by hand where needed.

## Check contact and surface response

- Check support points, pivots and attachments up close. Correct the geometry or transform before adding contact shadows or decals. Look for floating edges, buried feet, overlap and flickering coplanar faces.
- Compare material response at the intended viewing distance. Check texture scale, visible repeats, stretched UVs, normal strength, bevel highlights and unwanted roughness uniformity. Vary broad color or detail only where the material warrants it.
- Place wear along traffic, water flow, handling, sun exposure and maintenance patterns. Preserve clean, ceremonial, new or stylized surfaces when justified.
- Check silhouettes from the playable route before optimizing hidden geometry. Consider reflections, shadows, alternate cameras and gameplay dependencies. Avoid deleting originals to reduce draw cost. See [Performance](PERFORMANCE.md).

## Pilot a district

Choose a block containing a representative entrance, crossing, facade and open area. Validate the approach, a close contact and the reverse view with [Visual QA](VISUAL_QA.md). Preserve the working version. Carry approved construction rules to other blocks while adapting their stories and landmarks. Keep existing buildings untouched when the brief covers only the public space.
