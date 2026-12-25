# THE SHADE — Art quality and 100 MB size target

## Size is a content budget, not a file-inflation target

The target is an approximately **100 MB ARM64 Release APK** after Unity compression and IL2CPP. This is a distribution target for authored content, not a promise or a file-inflation exercise. Unity runtime version, stripping, ABI, texture formats, compression, included scenes and imported media all change the final number. Do not add duplicate files or uncompressed filler.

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

These are provisional allocation bands, not measured build results. Rebalance them after the first Unity Release build and inspect the Unity Build Report before changing asset quality. Do not assume APK size equals installed size or RAM usage.

## Hero character

- One original detailed humanoid hero with deformation-ready topology.
- Full skeletal rig, weighted skin, layered cloth and armour materials, and authored in-place animation clips.
- Required clips: idle variations, walk, run, sprint, start/stop, 90-degree turns, jump start/loop/land, interact and puzzle reaction.
- Begin with 2K texture sets for the hero; add separate material sets only where silhouette and material differences justify them.
- Inspect deformation at shoulders, hips, knees, elbows and wrists before accepting the rig.

## First environment

- A coherent ancient dark-fantasy region built from authored modular walls, arches, columns, stairs, bridges, gates, rocks, ground pieces and landmark silhouettes.
- Unique hero pieces for the entrance, central puzzle landmark and exit; reuse modular pieces for secondary structures.
- Real material breakup: stone roughness variation, chipped edges, wet patches, moss/dust, metal response and authored decals.
- Use shared atlases and trim sheets for repeated architecture instead of duplicating large textures.
- Keep mesh pivots, scale, collision and texel density consistent across modules.

## PBR and import standards

- Base colour, normal, metallic/smoothness, AO and packed masks only where they add useful information.
- Hero: start at 2K. Large landmarks: 1K–2K depending on screen coverage. Small repeated props should share atlases.
- Avoid 4K textures on objects that occupy little screen space.
- Disable Read/Write unless runtime CPU pixel access is genuinely required.
- Use mipmaps for 3D surfaces viewed at changing distances.
- Test ASTC natively on the minimum target GPU. If unsupported, set a higher minimum device floor or prepare a separately tested compatible build; runtime decompression can affect memory and performance.
- Never use a high-resolution texture to hide poor geometry or material design.

## Lighting and effects

- Art-directed key light, controlled fill, local accent lights, fog, restrained bloom, selected emissive runes, dust and a limited number of high-quality particles.
- Bake static environment lighting where it improves mobile frame time and does not undermine the moving-shadow puzzle.
- The gameplay shadow receiver and visible shadow must use the same light, caster layers and scene geometry.
- Keep important puzzle casters inside the real-time shadow distance.

## Audio

- Original ambient bed, regional ambience, footsteps, movement foley, puzzle response, gates and menu/interaction feedback.
- Stream long music/ambience tracks. Compress short effects for size and memory.
- Do not import audio until its source and license are verified.
- Place footstep animation events on actual contact frames.

## Android rendering tiers and frame-time

| Tier | Target behaviour | Visual budget |
|---|---|---|
| Low | Stable 30 FPS target | Reduced render scale, shorter shadow distance, fewer local lights and particles, longer LOD range |
| Balanced | 45 FPS where supported | Medium render scale, medium shadow distance, moderate particles |
| High | 60 FPS where supported | Full render scale, longer shadow distance, more detailed LODs and effects |

A 60 FPS frame is 16.67 ms; a 30 FPS frame is 33.33 ms. CPU and GPU run in parallel and either can become the bottleneck. These are total frame interval ceilings, not budgets to assign to one subsystem. Leave margin for operating-system activity and device thermal changes.

The actual supported frame rate depends on device capability and thermal state. Profile the weakest target phone and at least one stronger phone. Editor performance is not a substitute for Android profiling.

## Performance rules

- Keep one primary directional shadow light.
- Disable additional light shadows unless a scene proves they are essential.
- Prefer opaque materials; reserve transparency for glass, particles and limited effects.
- Use LOD groups on landmarks and architecture, GPU instancing for repeated meshes/materials, and occlusion where supported.
- Avoid unnecessary camera stacks, depth textures, opaque textures and post-processing passes.
- Profile main-thread time, render-thread time, GPU frame time, texture memory, audio memory and thermal throttling.
- Do not increase global visual settings until a real Android capture supports the change.

## Build measurement checklist

1. Build ARM64 Release with IL2CPP and final graphics settings.
2. Record APK byte size, installed size and Unity Build Report.
3. Inspect the largest included assets and remove duplicates or unused content.
4. Verify texture import overrides and Android compression on target devices.
5. Compare visual quality and frame pacing at Low, Balanced and High.
6. Run a sustained 15-minute session on the minimum target device and capture thermal/frame-time behaviour.
7. Re-run the build report after every large asset batch.

The goal is a dense, intentionally authored game around the 100 MB target—not a 100 MB download made of low-value data.
