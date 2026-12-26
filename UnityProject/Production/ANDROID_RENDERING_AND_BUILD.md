# THE SHADE — Android Rendering and Build Specification

## Target baseline

- Engine: Unity 6.7 LTS, Editor 6000.7.0f1.
- Render pipeline: URP 17.7.0.
- Player architecture: ARM64.
- Scripting backend: IL2CPP.
- Colour space: Linear.
- Primary graphics API: Vulkan.
- Fallback graphics API: OpenGL ES 3.
- Minimum Android API: 26 (Android 8.0).
- Target Android API: 36 (Android 16).
- Initial build texture compression target: ASTC.
- Screen orientation: landscape.

These are the project's starting defaults, not proof of universal device compatibility. The minimum supported device must be set only after ASTC, graphics API, memory, and thermal testing on actual hardware.

## Frame-time targets

A 60 FPS frame is 16.67 ms. A 30 FPS frame is 33.33 ms. The CPU and GPU work in parallel and each can become the bottleneck; do not add their times together as if they were one serial budget.

| Profile | Target frame rate | Frame interval | Initial render scale | Shadow distance | MSAA |
|---|---:|---:|---:|---:|---:|
| Low | 30 FPS | 33.33 ms | 0.72 | 16 m | Off |
| Balanced | 45 FPS where supported | 22.22 ms | 0.88 | 28 m | 2x |
| High | 60 FPS where supported | 16.67 ms | 1.00 | 45 m | 4x |

Treat these as tunable starting profiles. The High tier is not automatically enabled by a device label; use profiling and thermal checks. A phone that reaches 60 FPS for a short test but throttles after sustained play does not pass.

## Rendering rules

1. Use one main directional light as the primary shadow source.
2. Keep additional local lights non-shadowing unless a scene proves that a shadow is essential.
3. Keep real-time shadow distance tied to camera range; bake static environment light where it does not affect the movable puzzle shadow.
4. Prefer opaque materials. Reserve transparency for glass, particles, and a small set of effects.
5. Use LOD groups on large architecture and hero props; do not let tiny props retain LOD0 at the horizon.
6. Use GPU instancing for repeated props sharing the same mesh and material.
7. Avoid unnecessary camera stacks, depth textures, opaque textures, and post-processing passes.
8. Keep bloom and fog subtle and profile each feature on the weakest target device.
9. Use the Unity Profiler and a GPU profiler to establish whether CPU, GPU, memory bandwidth, or thermal throttling is the active bottleneck.

## Texture and memory rules

- ASTC is the initial compression target for modern Android GPUs. If the minimum supported device cannot sample ASTC natively, either move the minimum device floor or provide a tested compatible build/texture strategy. Do not assume decompression fallback is free.
- Keep texture Read/Write disabled unless gameplay code genuinely needs CPU pixel access.
- Hero materials start at 2K; large landmarks at 1K–2K according to screen coverage; common architecture uses trim sheets and atlases.
- Avoid 4K textures for objects that occupy a small part of the screen.
- Use mipmaps for 3D world surfaces viewed at changing distances.
- Stream long music/ambience instead of preloading all tracks into memory.
- Build reports must be reviewed for both packaged file size and runtime memory impact. APK size is not a RAM budget.

## Physical-device test matrix

| Test | Low device | Mid device | High device |
|---|---|---|---|
| Cold start and first scene | Required | Required | Required |
| 15-minute continuous play | Required | Required | Required |
| Camera collision near corners/doorways | Required | Required | Required |
| Fast joystick direction changes | Required | Required | Required |
| Two-finger pinch while moving camera | Required | Required | Required |
| Shadow puzzle at shallow and steep light angles | Required | Required | Required |
| Memory after region load/unload cycles | Required | Required | Required |
| Heat and sustained frame pacing | Required | Required | Required |
| ASTC sampling and fallback behaviour | Required | Required | Required |

## Release evidence

Every accepted Android Release build must store:
- Git commit SHA.
- Unity Editor exact version.
- Build Profile and graphics API list.
- APK byte size and installed size.
- Unity Build Report.
- Device model, Android version and GPU for each test.
- Frame-time capture and memory notes.
- Known defects that remain open.

Do not publish an APK as a quality milestone based only on successful compilation.
