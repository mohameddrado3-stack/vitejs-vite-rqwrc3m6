# THE SHADE — Unity production foundation

This is the Unity migration target. It is separate from the legacy Babylon.js browser prototype at the repository root.

## Exact editor and packages

- Unity Editor: **6000.7.0f1 (Unity 6.7 LTS)**.
- URP: **17.7.0**.
- Input System: **1.20.2**.
- uGUI: **2.7.0**.
- Android Build Support, Android SDK/NDK and OpenJDK must be installed through Unity Hub.

## First-time setup

1. Open the UnityProject folder in Unity Hub using Editor 6000.7.0f1.
2. Allow Package Manager to resolve the declared dependencies.
3. Run **THE SHADE → Setup → Apply Android Production Defaults**.
4. Open Edit → Project Settings → Player → Other Settings → Configuration. Set Active Input Handling to **Input System Package (New)** and restart Unity. The setup tool deliberately does not edit Unity's serialized PlayerSettings file directly.
5. Create a URP Asset using **Assets → Create → Rendering → URP Asset (with Universal Renderer)**.
6. Assign the URP Asset in Project Settings → Graphics and to the Android quality levels.
7. Add Boot and region scenes to the Android Build Profile / Build Settings.
8. Run **THE SHADE → Quality → Asset Import Audit** after each art import batch.
9. Run **THE SHADE → Quality → Validate Selected Player** with the character root selected.
10. Run **THE SHADE → Quality → Validate Scene Systems** before each test build.

The Android setup tool sets ARM64, IL2CPP, Vulkan with OpenGL ES 3 fallback, ASTC build compression, Linear colour space, API 26 minimum, API 36 target, and landscape orientation. These are starting defaults; test ASTC support on the minimum target GPU before deciding the final device floor.

## Included runtime systems

- Third-person movement with acceleration, braking, turn smoothing, walk/run/sprint, jump buffering and coyote-time jump.
- Touch joystick with dead-zone shaping, screen-normalized camera drag, two-finger zoom, jump/sprint/interact controls and safe-area fitting.
- Collision-aware orbit camera with immediate inward collision correction and smoothed outward recovery.
- Geometric shadow receiver with activation/release thresholds, time stability and explicit reset.
- Additive region loading by full scene path and bounded concurrent load operations.
- Low / Balanced / High URP settings and a device recommendation baseline.
- Local save service with temporary-file commit and backup recovery.
- Surface-aware footsteps intended to be triggered at animation contact frames.

## Included Editor tools

- Android production defaults.
- Android build guard for required configuration.
- Asset import audit for large textures/files, Read/Write textures, model scale/rigs and audio import settings.
- Selected player validator for CharacterController, input router, Humanoid Avatar and Animator parameter types.
- Scene validator for shadow receiver references, shadow-caster masks, EventSystem/InputSystemUIInputModule, GraphicRaycaster and chunk scenes in Build Settings.

## Production specifications

See:
- Production/ART_AND_SIZE_BUDGET.md
- Production/ANDROID_RENDERING_AND_BUILD.md
- Production/FIRST_REGION_ART_BRIEF.md
- Production/WORLD_SCALE_AND_ANIMATION.md
- Production/ASSET_IMPORT_RULES.md

## Current limitations

This is not a finished game and not a verified Unity build. No authored hero model, production rig, animation clips, environment kit, final PBR materials, sound library or playable scene assets are included yet. Runtime scripts require Inspector wiring and authored content. Editor tools have been added as source but have not been run in Unity Editor in this environment.

No Unity APK has been built or device-tested from this foundation. The root Babylon.js APK remains a legacy prototype only.
