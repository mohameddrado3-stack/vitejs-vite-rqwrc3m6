# THE SHADE — Free first-region environment shortlist

**Region brief:** The Drowned Observatory — a ruined astronomical sanctuary with a broken entry causeway, central courtyard, astronomical instrument/gnomon, side cloister, shadow-receiver plinths, and a sealed gate.

**Status:** Research shortlist only. No environment pack has been downloaded, imported, modified, or approved yet. The user should choose after reviewing the visual references. Do not claim a selected environment is integrated.

## Candidate A — MossgateRuins

- Official store page: https://assetstore.unity.com/packages/3d/environments/mossgateruins-417884
- Price shown by Unity Asset Store: Free.
- Download size shown by store: 943.7 KB.
- Store lists Unity 6000.4.3f1 with URP compatibility; original Unity version 6000.4.3.
- A detailed public asset overview reports 33 models/prefabs, a 2 m modular grid, one URP/Lit material, 1024×512 albedo and emission atlases, and four example scenes: Catalog, Forest Ruin, Sunken Vault, and Mechanisms. The Sunken Vault demo is reported at 9,592 triangles; the Forest Ruin at 16,045 triangles. The pieces include arches, stairs, walls, pillars, a lever, a door, a chest, rubble, vegetation, and decorative items.
- The same overview describes a very blocky/pixel-art visual style, with point-filtered atlas textures. Its stated Unity checks are 6000.4.3f1 + URP 17.4.0 and Unity 2022.3.62f3 + URP 14.0.12; it does not provide measured mobile FPS, memory, or light-baking results.

**Assessment:** Best lightweight gameplay/layout prototype for a sunken vault and interactive gate puzzle. It is not automatically the final art choice: its pixel/blocky style may clash with the anime VRM characters and the requested higher-detail art direction. Our Unity 6000.7 / URP 17.7 project still needs an actual import test.

## Candidate B — EmbersStorm Mediterranean Ruins Building Kit

- Official store page: https://assetstore.unity.com/packages/3d/environments/historic/embersstorm-mediterranean-ruins-building-kit-373018
- Price shown by Unity Asset Store: Free.
- Download size shown by store: 92 MB.
- Store lists Unity 6000.3.0f1 and URP compatibility; release date shown: 21 April 2026.
- The store listing categorizes it around modular architecture, Mediterranean/desert ruins, Arabic architecture, destroyed buildings, and optimized game-ready assets. The listing page available during this research did not expose a reliable model/prefab count or a full texture/LOD breakdown.

**Assessment:** Most promising visual candidate to inspect for the observatory's Mediterranean/ancient-ruin architecture without a very large download. Do not assume it contains a complete ready-to-play level; inspect its actual prefabs, materials, colliders, and demo scenes after download. Unity 6.7 / URP 17.7 import and Android performance remain unverified.

## Candidate C — Altar Ruins Free

- Official store page: https://assetstore.unity.com/packages/3d/environments/fantasy/altar-ruins-free-109065
- Price shown by Unity Asset Store: Free.
- Download size shown by store: 1.1 GB.
- Store description reports 37 individual models (arches, stones, walls, tree stump), a 6,010 polygon count, 4K albedo/specular/normal/occlusion textures, and demo scenes. Version 2.0; last release shown: 11 November 2024; original Unity version 2022.3.29.
- The listing did not expose a clear URP compatibility guarantee during this check.

**Assessment:** Its circular altar and broken-arch composition visually suits the central puzzle area. However, 1.1 GB is unnecessarily heavy for the first mobile pass, 4K textures must be reduced for Android, and URP material conversion must be tested. Better as a possible source of selected props than a default full level.

## Recommendation

1. Inspect **EmbersStorm Mediterranean Ruins** first as the likely main visual kit: free, 92 MB, and explicitly listed as URP-compatible on a recent Unity 6 release.
2. Keep **MossgateRuins** as the lightweight gameplay/layout reference because its Sunken Vault and Mechanisms scenes are directly relevant, while treating its pixel-art look as a style mismatch to resolve.
3. Do not download the 1.1 GB Altar Ruins package unless the visual match is worth the storage and mobile texture optimization work.

## Required acceptance checks after the user selects/downloads a pack

- ZIP/package integrity and complete file inventory.
- License/EULA and attribution requirements.
- Unity import with no console errors in this exact Unity/URP project.
- Materials, shader compatibility, normal maps, texture color space, and texture sizes.
- Mesh dimensions, pivots, scale, normals, UVs, draw calls, and triangle counts.
- Colliders and walkable collision; gate/door openings must remain traversable.
- LODs/culling and mobile texture compression.
- Scene composition against the Drowned Observatory layout.
- Play Mode lighting/shadow readability, puzzle receiver placement, and Android device profiling.

The environment pack is a development dependency. It should be integrated into the game's build so the player downloads the game itself, not a separate source asset pack.
