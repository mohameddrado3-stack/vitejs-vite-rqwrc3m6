# THE SHADE — Unity production foundation

This is the Unity migration target. It is separate from the legacy Babylon.js browser prototype at the repository root.

## Exact editor and packages

- Unity Editor: **6000.7.0f1 (Unity 6.7 LTS)**.
- URP: **17.7.0**.
- Input System: **1.20.2**.
- uGUI: **2.7.0**.
- UniGLTF / UniVRM 0.x / UniVRM 1.0: **v0.131.4**.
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
11. Put the licensed hero file at `Assets/StreamingAssets/Characters/Surya.vrm`, then assign the generated Animator Controller to `VrmHeroRuntimeLoader` on the player root.
12. Review `Production/CHARACTER_ANIMATION_PIPELINE.md` and `Production/ASSET_REGISTER.md` before importing character or animation assets.

The Android setup tool sets ARM64, IL2CPP, Vulkan with OpenGL ES 3 fallback, ASTC build compression, Linear colour space, API 26 minimum, API 36 target, and landscape orientation. These are starting defaults; test ASTC support on the minimum target GPU before deciding the final device floor.

## Included runtime systems

- Third-person movement with acceleration, braking, turn smoothing, walk/run/sprint, jump buffering and coyote-time jump.
- Touch joystick with dead-zone shaping, screen-normalized camera drag, two-finger zoom, jump/sprint/interact controls and safe-area fitting.
- Collision-aware orbit camera with immediate inward correction, smoothed recovery and a swept transition path to prevent orbit interpolation through walls.
- Geometric shadow receiver with activation/release thresholds, time stability and explicit reset.
- Additive region loading by full scene path and bounded concurrent load operations.
- Low / Balanced / High URP settings and a device recommendation baseline.
- Local save service with temporary-file commit and backup recovery.
- Surface-aware left/right footsteps triggered at animation contact frames through an Animator-local event relay.
- Grounded foot-placement IK with smoothed weight blending and player-only self-collider filtering.
- Runtime landscape lock applied before the first scene loads, in addition to Android PlayerSettings and build-time portrait rejection.
- VRM anime character runtime import with VRM 0.x migration, URP MToon10 materials, measured 1.80 m visual scaling, humanoid validation, desktop/Android StreamingAssets URI handling and runtime Animator binding.
- Natural VRM blinking through the model's blink expression.

## Included Editor tools

- Android production defaults.
- Android build guard for required configuration.
- Asset import audit for large textures/files, Read/Write textures, model scale/rigs and audio import settings.
- Selected player validator for CharacterController, input router, Humanoid Avatar and Animator parameter types.
- Scene validator for shadow receiver references, shadow-caster masks, EventSystem/InputSystemUIInputModule, GraphicRaycaster and chunk scenes in Build Settings.

## Hero character import

The current anime character is only a licensed CC0 candidate, not a checked-in asset. The source page lists Surya as a VRM 0.x model with 9,677 triangles and 17 facial expressions. The VRM binary must be added to StreamingAssets by the project owner before the runtime loader can display it.

THE SHADE uses URP. UniVRM documents that VRM 0.x MToon is not supported directly by URP; the runtime loader therefore loads VRM 0.x through the VRM 1.0 importer with migration enabled and uses the URP MToon10 material generator.

Use **THE SHADE → Character → Build Humanoid Hero** to generate a controller and a 1.80 m player prefab from a Humanoid prefab plus real animation clips. The runtime loader is the direct StreamingAssets route; do not assume the prefab wizard itself supplies art or animation clips.

Default Android orientation is Landscape Left, and the Android build guard rejects Portrait configuration.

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
