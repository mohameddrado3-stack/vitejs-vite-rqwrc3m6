# THE SHADE — Free first-region environment shortlist

**Region brief:** The Drowned Observatory — a ruined astronomical sanctuary with a broken entry causeway, central courtyard, astronomical instrument/gnomon, side cloister, shadow-receiver plinths, and a sealed gate.

**Status:** Research shortlist only. No environment pack has been downloaded, imported, modified, or approved yet. This is a developer-side source asset pack; the player should receive the environment bundled inside the game build, not download this pack separately.

## Candidate A — EmbersStorm Mediterranean Ruins Building Kit (recommended first inspection)

- Official store page: https://assetstore.unity.com/packages/3d/environments/historic/embersstorm-mediterranean-ruins-building-kit-373018
- Unity Asset Store price: Free.
- Download size: 92 MB.
- Latest release shown: 21 April 2026; version 1.0.
- Original Unity version: 6000.3.0; store lists Built-in and URP compatibility for Unity 6000.3.0f1.
- The detailed asset listing describes 90+ modular prefabs, including Mediterranean / Middle Eastern architectural parts such as domed roofs, skylight roof pieces, ornamental tile floors, plaster walls and weathered masonry.
- The listing describes 14 materials and 1K PNG PBR maps (Albedo, Normal, AO), clean non-overlapping UVs, and colliders on all prefabs. Individual pieces are reported in a small polygon range (about 20–800 triangles).
- It is described as mobile-ready / game-ready and includes a demo scene. No LODs are listed; no measured Android FPS, thermal, memory, or GPU figures are supplied.
- License: Standard Unity Asset Store EULA. It is free to obtain, but it is **not CC0** and the source package must not be redistributed as a standalone asset pack. Use the assets only under the Unity Asset Store license terms.

**Assessment:** Best first candidate for the visual direction of the Observatory: Mediterranean / North African / Middle Eastern ruined architecture, compact 92 MB download, URP support, modular prefabs, PBR maps, colliders and a demo scene. It is a building kit, not a completed Drowned Observatory level. The central astronomical mechanism, shadow receiver plinths, sealed puzzle gate and level composition still need authored integration. Our Unity 6000.7 / URP 17.7 project needs an actual import test before approval.

## Candidate B — MossgateRuins

- Official store page: https://assetstore.unity.com/packages/3d/environments/mossgateruins-417884
- Price shown by Unity Asset Store: Free.
- Download size shown by store: 943.7 KB.
- Store lists Unity 6000.4.3f1 with URP compatibility; original Unity version 6000.4.3.
- A detailed public asset overview reports 33 models/prefabs, a 2 m modular grid, one URP/Lit material, 1024×512 albedo and emission atlases, and four example scenes: Catalog, Forest Ruin, Sunken Vault, and Mechanisms. The Sunken Vault demo is reported at 9,592 triangles; the Forest Ruin at 16,045 triangles. The pieces include arches, stairs, walls, pillars, a lever, a door, a chest, rubble, vegetation, and decorative items.
- The same overview describes a very blocky/pixel-art visual style, with point-filtered atlas textures. Its stated Unity checks are 6000.4.3f1 + URP 17.4.0 and Unity 2022.3.62f3 + URP 14.0.12; it does not provide measured mobile FPS, memory, or light-baking results.
- License: Standard Unity Asset Store EULA.

**Assessment:** Best ultra-light gameplay/layout prototype for a sunken vault and interactive gate puzzle. Its pixel/blocky style may clash with the anime VRM characters and the requested higher-detail art direction. Keep it as a secondary layout/mechanics reference unless its visual style is explicitly desired. Our Unity 6000.7 / URP 17.7 project still needs an actual import test.

## Candidate C — Altar Ruins Free

- Official store page: https://assetstore.unity.com/packages/3d/environments/fantasy/altar-ruins-free-109065
- Price shown by Unity Asset Store: Free.
- Download size shown by store: 1.1 GB.
- Store description reports 37 individual models (arches, stones, walls, tree stump), a 6,010 polygon count, 4K albedo/specular/normal/occlusion textures, and demo scenes. Version 2.0; last release shown: 11 November 2024; original Unity version 2022.3.29.
- The listing did not expose a clear URP compatibility guarantee during this check.
- License: Standard Unity Asset Store EULA.

**Assessment:** Its circular altar and broken-arch composition visually suits the central puzzle area. However, 1.1 GB is unnecessarily heavy for the first mobile pass, 4K textures need downsampling and compression for Android, and URP material conversion must be tested. Better as a possible source of selected props than as the default full level.

## Recommendation

1. Start by visually reviewing **EmbersStorm Mediterranean Ruins Building Kit**. It is free, compact at 92 MB, contains 90+ modular prefabs with 14 materials and 1K PBR maps, and is explicitly listed as URP-compatible on Unity 6. The absence of LODs must be considered in the mobile optimization pass.
2. Keep **MossgateRuins** as a lightweight gameplay/layout reference because its Sunken Vault and Mechanisms scenes are directly relevant, while treating its pixel-art look as a style mismatch.
3. Keep **Altar Ruins Free** as a possible source of a few altar props only if its visual match is worth its 1.1 GB download and required texture reduction.

## Required acceptance checks after the user selects/downloads a pack

- ZIP/package integrity and complete file inventory.
- License/EULA and attribution requirements.
- Unity import with no console errors in this exact Unity/URP project.
- Materials, shader compatibility, normal maps, texture color space, and texture sizes.
- Mesh dimensions, pivots, scale, normals, UVs, draw calls, triangle counts, and overdraw.
- Colliders and walkable collision; gate/door openings must remain traversable.
- No LODs are supplied for EmbersStorm according to the listing; evaluate mesh simplification, distance culling, and batching/instancing options where appropriate.
- Mobile texture compression (ASTC), shadow budgets, and runtime memory.
- Scene composition against the Drowned Observatory layout.
- Play Mode lighting/shadow readability, puzzle receiver placement, and Android device profiling.

The environment pack is a development dependency. It should be integrated into the game's build so the player downloads the game itself, not a separate source asset pack.
