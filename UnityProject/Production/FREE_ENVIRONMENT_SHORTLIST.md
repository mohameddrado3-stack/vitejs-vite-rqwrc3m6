# THE SHADE — First-region environment decision

**Region:** The Drowned Observatory — ruined astronomical sanctuary with a broken entry causeway, central courtyard, astronomical instrument/gnomon, side cloister, receiver plinths, and a sealed gate.

## User-selected environment — Altar Ruins Free

The user selected **Altar Ruins Free** from Underhill Labz on 2026-12-26.

Official Unity Asset Store page:
https://assetstore.unity.com/packages/3d/environments/fantasy/altar-ruins-free-109065

Verified listing details:
- Price: **FREE**.
- Store-listed file size: **1.1 GB**.
- Latest version: **2.0**.
- Latest release date: **11 November 2024**.
- Original Unity version: **2022.3.29**.
- The pack contains 37 individual models, including arches, stones, walls, and a tree stump.
- It provides three mesh variants: grouped meshes; separated individual meshes; and separated meshes with bottom faces removed.
- Demo scenes are included.
- The listing reports 6,010 polygons and 4K (4096×4096) Albedo, Specular, Normal, and Occlusion textures for the models and ground.
- License: Standard Unity Asset Store EULA. The asset is free to obtain, but it is not CC0 and must not be redistributed as a standalone source pack.

**Compatibility warning:** The official listing confirms the original editor version but does not give a definitive URP compatibility guarantee in its current asset details. Do not assume the materials work unchanged in THE SHADE's Unity 6.7 / URP 17.7 project. Treat its source materials as needing inspection and likely URP conversion after import.

## Download and integration status

**Selected, but not downloaded or imported yet.**

The package is a 1.1 GB Asset Store item and its download is account-gated. No Unity package or extracted asset files are currently present in the project workspace. Do not claim it has been installed, converted, or placed in a scene until the package itself is available and inspected.

The source pack must not be committed as a public standalone asset archive. It should be imported through the user's Unity Asset Store account into the local Unity project, then used in the compiled game under the Standard Unity Asset Store EULA. Public source control should contain integration scripts, settings, and documentation, not a redistributable copy of the licensed source pack.

## Mobile/URP integration plan after download

1. Inventory the exact contents, folder names, materials, prefabs, scenes, meshes, and textures. Confirm the actual source version and licence files.
2. Open the imported demo scene in Unity 6.7 / URP 17.7 and inspect Console errors before modifying the source.
3. Convert only materials that actually use Built-in shaders to URP/Lit. Preserve each existing base/albedo, normal, specular/metallic, occlusion, smoothness, alpha, and emission setting. Do not blindly replace all materials or assume all use Standard.
4. Keep master source textures intact. Set Android platform overrides after inspecting usage: begin with 2K for important ground/large architectural textures and 1K for smaller props, ASTC compression, mipmaps, and texture streaming where useful. Check device support and memory before finalizing.
5. Inspect mesh scale, pivots, normals, UVs, duplicate grouped/separated variants, draw calls, and whether supplied prefabs include appropriate colliders. Do not add MeshColliders indiscriminately to every decorative object.
6. Build the Drowned Observatory layout from selected arches, stones, walls and ground pieces. The pack does not supply the complete observatory, astronomical mechanism, shadow-receiver plinths, or the game's sealed puzzle gate logic; those remain game-specific work.
7. Validate walking surfaces and camera clearance, light/shadow readability, occlusion, collision, Android memory, GPU time, and sustained frame pacing on a real target device.

## Previous free alternatives — not selected

### MossgateRuins
- Official page: https://assetstore.unity.com/packages/3d/environments/mossgateruins-417884
- Store-listed size: 943.7 KB; free; Unity 6000.4.3 / URP compatible.
- Public pack overview reports 33 models/prefabs and sample scenes including Sunken Vault and Mechanisms.
- Reported art direction is strongly blocky/pixel-art, so it may not match the requested character presentation.
- Standard Unity Asset Store EULA.

### EmbersStorm Mediterranean Ruins Building Kit
- Official page: https://assetstore.unity.com/packages/3d/environments/historic/embersstorm-mediterranean-ruins-building-kit-373018
- Free; 92 MB; Unity 6000.3 / URP compatible.
- Public listing describes a modular Mediterranean architectural kit; actual import and Android performance remain unverified.
- Standard Unity Asset Store EULA.

Neither alternative should replace the user's chosen Altar Ruins pack without asking.

## Acceptance gate

The environment is not approved until the downloaded package passes archive integrity and content inspection, imports into the exact Unity/URP project without errors, has verified material and collider behavior, and can be arranged into the first region. The final mobile decision must be based on a Unity Editor build and physical Android profiling—not the store screenshots or polygon count alone.
