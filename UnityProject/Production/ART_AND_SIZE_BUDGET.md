# THE SHADE — Art quality and 100 MB size target

## Size is a content budget, not a file-inflation target

The target is an approximately 100 MB ARM64 Release APK after Unity compression and IL2CPP. This is a measured delivery target, not a promise: engine runtime, stripping, ABI, texture formats, compression, included scenes, and imported media all change the final number. Do not add duplicate files or uncompressed filler just to reach a size.

A first-pass planning envelope:

| Packaged area | Planning range |
|---|---:|
| Unity player runtime, native libraries and managed code | 40–55 MB |
| Hero character, rig, animation clips and character materials | 8–12 MB |
| First region, architecture, props and terrain meshes | 10–14 MB |
| PBR texture sets, lightmaps and decals | 12–18 MB |
| Music, ambience, footsteps and interaction sounds | 5–8 MB |
| VFX, UI, shaders and remaining scene data | 3–6 MB |
| **Planning total** | **78–113 MB** |

These are provisional allocation bands, not measured build results. Rebalance them after the first Unity Release build and inspect the Unity Build Report before changing asset quality.

## Visual content target

### Hero character
- One original, detailed humanoid hero with clean deformation-ready topology.
- Full skeletal rig, weighted skin, layered cloth and armor materials, and authored in-place animation clips.
- Required clips: idle variations, walk, run, sprint, start/stop, 90-degree turns, jump start/loop/land, interact, and puzzle reaction.
- Start with 2K texture sets for the hero; add separate material sets only where the silhouette and material differences justify them.

### First environment
- A coherent ancient dark-fantasy region built from authored modular walls, arches, columns, stairs, bridges, gates, rocks, ground pieces, and landmark silhouettes.
- Unique hero pieces for the entrance, central puzzle landmark, and exit; reuse modular pieces for secondary structures.
- Real material breakup: stone roughness variation, chipped edges, wet patches, moss/dust, metal response, and authored decals.
- Use shared atlases and trim sheets for repeated architecture instead of duplicating large textures.

### Lighting and effects
- Art-directed key light, controlled fill, local accent lights, fog, restrained bloom, selected emissive runes, dust, and a limited number of high-quality particles.
- Bake static environment lighting where it improves mobile frame time and does not undermine the moving-shadow puzzle.
- The gameplay shadow receiver and visible shadow must use the same light, caster layers, and scene geometry.

### Audio
- Original ambient bed, regional ambience, footsteps, movement foley, puzzle response, gates, and menu/interaction feedback.
- Stream long music/ambience tracks. Compress short effects for size and memory.
- Do not import audio until its source and license are verified.

## Android rendering tiers

| Tier | Target behaviour | Visual budget |
|---|---|---|
| Low | Stable 30 FPS target | Reduced render scale, shorter shadow distance, fewer local lights and particles, longer LOD range |
| Balanced | 45 FPS target where supported | Medium render scale, medium shadow distance, moderate particles |
| High | 60 FPS target where supported | Full render scale, longer shadow distance, more detailed LODs and effects |

The actual supported frame rate depends on device capability and thermal state. Profile the weakest target phone and at least one stronger phone. Editor performance is not a substitute for Android profiling.

## Build measurement checklist

1. Build ARM64 Release with IL2CPP and final graphics settings.
2. Record APK size, installed size, and the Unity Build Report.
3. Inspect the largest included assets and remove duplicates or unused content.
4. Verify texture import overrides and Android compression on the target devices.
5. Compare visual quality and frame pacing at Low, Balanced, and High.
6. Re-run the build report after every large asset batch.

The goal is a dense, intentionally authored game around the 100 MB target—not a 100 MB download made of low-value data.
