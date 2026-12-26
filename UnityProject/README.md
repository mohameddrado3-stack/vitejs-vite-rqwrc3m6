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

1. Open the `UnityProject` folder in Unity Hub using Editor 6000.7.0f1 and allow Package Manager to resolve the pinned dependencies.
2. On the first Editor load, the installer creates the URP asset, enables the Input System backend, generates `Assets/Scenes/DrownedObservatory.unity`, creates the EventSystem/UI canvas, and adds the scene to Build Settings. Restart Unity if it requests one after the input-backend change.
3. Press Play. The generated first region includes third-person movement, camera collision, multitouch movement/look/zoom, jump/sprint/interact controls, a shadow receiver, a light-alignment console, and a gate that opens when the puzzle is solved.
4. The scene starts with a procedural architecture fallback so there is a playable starting space without third-party files.
5. After the user's selected Altar Ruins Free package is imported, run **THE SHADE → Environment → Bind Imported Altar Ruins Prefabs**. The binder assigns matching arches, columns, walls, and stone models to the generated region. Built-in Standard materials on imported instances are converted to URP/Lit at runtime.
6. Run **THE SHADE → Setup → Apply Android Production Defaults** before an Android build.
7. Run **THE SHADE → Quality → Asset Import Audit** after importing art, then **THE SHADE → Quality → Validate Scene Systems** before each test build.
8. Place one supplied character file at its corresponding runtime path under `Assets/StreamingAssets/Characters/`:
   - `Alloy.vrm`
   - `Digital.vrm`
   - `Altered.vrm`
   - `Xzander.vrm`
9. Review `Production/CHARACTER_ANIMATION_PIPELINE.md` before importing animation clips and generating the final Humanoid controller.

The Android setup targets ARM64, IL2CPP, Vulkan with OpenGL ES 3 fallback, ASTC, Linear colour, API 26 minimum, API 36 target, and landscape orientation. These are starting defaults; ASTC support, frame pacing, memory, and thermal behaviour still require physical-device tests.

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
- VRM anime character runtime import with VRM 0.x migration, URP MToon10 materials, measured visual scaling, Humanoid validation, Android StreamingAssets URI handling and runtime Animator binding.
- Natural VRM blinking through the model's blink expression.

## Included Editor tools

- Android production defaults.
- Android build guard for required configuration.
- Asset import audit for large textures/files, Read/Write textures, model scale/rigs and audio import settings.
- Selected player validator for CharacterController, input router, Humanoid Avatar and Animator parameter types.
- Scene validator for shadow receiver references, shadow-caster masks, EventSystem/InputSystemUIInputModule, GraphicRaycaster and additive chunk scenes in Build Settings.

## Hero character import

The current character selection contains four supplied CC0 candidates: Alloy, Digital, Altered and Xzander. Alloy is the default. Their archive CRC, GLB/VRM structure, Humanoid mappings and skin weights were structurally checked, but the model binaries are not committed to this branch and have not been imported/rendered in Unity Editor.

The loader uses the VRM 0.x migration path through the VRM 1.0 importer and the URP MToon10 material descriptor generator. Without a Runtime Animator Controller, the selected model remains visible in rest pose; locomotion, foot IK and animation-event footsteps require the separate Humanoid clip/controller setup.

Use **THE SHADE → Character → Build Humanoid Hero** to generate a controller and a player prefab from a Humanoid prefab plus real animation clips. The wizard does not supply models or clips.

## Environment integration

The user selected **Altar Ruins Free** for the first region, The Drowned Observatory. The Asset Store item is not downloaded or imported. Its materials, URP compatibility, collision setup and mobile texture settings remain unverified. Do not treat the selection as a completed environment integration.

## Production specifications

See:
- Production/ART_AND_SIZE_BUDGET.md
- Production/ANDROID_RENDERING_AND_BUILD.md
- Production/FIRST_REGION_ART_BRIEF.md
- Production/WORLD_SCALE_AND_ANIMATION.md
- Production/ASSET_IMPORT_RULES.md
- Production/FREE_ENVIRONMENT_SHORTLIST.md
- Production/ASSET_REGISTER.md

## Current limitations

This is a development foundation, not a finished game or verified Unity build. The repository includes an Editor installer that generates the Boot/playable-region scene on first project load. It currently uses a procedural fallback environment until the Altar Ruins pack is imported and bound. It does not include a final hero prefab, Animator Controller, animation clips, production PBR library, or production audio library. Runtime scripts still require Inspector wiring and authored content.

The Unity Editor has not been run in this execution environment: the generated scene and URP assets have not yet been created by Unity itself, and no actual C# compilation, Play Mode test, Android Release build, APK, or physical-device performance run is available. The root Babylon.js app is a legacy prototype only.
