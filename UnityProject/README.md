# THE SHADE — Unity production foundation

This is the Unity migration target. It is separate from the legacy Babylon.js browser prototype at the repository root.

## Editor and package baseline

- Unity Editor: 6000.7.0f1 (Unity 6.7 LTS)
- URP: 17.7.0
- Input System: 1.20.2
- uGUI: 2.7.0
- UniGLTF / UniVRM: v0.131.4
- Android Build Support, SDK/NDK and OpenJDK installed through Unity Hub

## First-time setup

1. Open the UnityProject folder in Unity Hub with Editor 6000.7.0f1 and allow packages to resolve.
2. The Editor installer creates a URP asset, enables the Input System backend, creates Assets/Scenes/DrownedObservatory.unity additively (without replacing your open scene), repairs its EventSystem/Canvas and registers the scene for builds.
3. Open DrownedObservatory.unity and press Play. The runtime builder creates the third-person player, camera, mobile HUD, light console, geometric shadow receiver, gate and First Seal recovery trigger.
4. Until Altar Ruins Free is imported, the region uses procedural architecture as a temporary fallback.
5. After importing Altar Ruins Free, run **THE SHADE → Environment → Bind Imported Altar Ruins Prefabs**. The binder assigns matching arches, columns, walls and stones. Standard Built-in materials are converted to URP/Lit at runtime.
6. The AltarRuinsTexturePostprocessor applies Android-only ASTC 6x6/8x8 overrides, capped texture sizes and streamed mipmaps for matching package paths. Desktop source-resolution settings are preserved. Inspect its results after import.
7. Run **THE SHADE → Setup → Apply Android Production Defaults**, then run the asset and scene validators before a test build.
8. Use **THE SHADE → Character → Install VRM Character ZIP** to install the original character archives. Install each one-file archive into its named slot, or select a combined archive whose VRM entry paths identify the four characters. Then run **THE SHADE → Character → Validate Installed VRM Pack**.
9. Alloy is the playable Warden. Digital, Altered and Xzander are loaded as story NPCs with proximity dialogue. Surya joins them as the optional Stargazer NPC from `Characters/Optional/Surya.vrm`. Without real animation clips, VRM models remain in their imported rest pose with blinking.
10. Import licensed Humanoid movement clips, then use **THE SHADE → Character → Build Runtime VRM Animator Controller**. The generated controller is assigned to the open Drowned Observatory builder and used by the runtime VRM hero loader.

## First mission and story

The game's purpose and first mission are documented in Production/GAMEPLAY_VISION_AND_LEVEL_01.md.

The world is under the Silent Eclipse. The Warden must restore four Sun-Seals and reach the Dawn Core. Mission 01, The Drowned Observatory, teaches the light/shadow system: reach the bronze console, press USE, rotate the light with Q/E (or the touch −10°/+10° buttons), cast the obelisk shadow onto the receiver, open the gate and recover the First Seal relic.

The first-region NPCs:
- Digital — the Archivist
- Altered — the Cartographer
- Xzander — the Sentinel
- Surya — the Stargazer (optional lore NPC)

Use the mobile HUD to move, look, zoom, jump, sprint, interact and rotate light. Desktop controls are shown in-game for Editor testing.

## Included runtime systems

- Third-person movement with acceleration, braking, walk/run/sprint, buffered jump and coyote time.
- Collision-aware orbit camera with touch drag and two-finger zoom.
- Mobile multitouch HUD with joystick, jump, sprint, USE and discrete light rotation.
- Q/E desktop light rotation and F interaction.
- Geometric shadow receiver with activation/release thresholds and stable activation time.
- Puzzle sequence and animated gate; recovery trigger completes the first mission only after the seal is solved.
- Separate runtime VRM loaders for the hero and three NPCs, bounds-based 1.8 m scaling, URP MToon10 conversion, blinking and missing-file fallback.
- NPC proximity dialogue and smooth look-at behavior.
- Runtime Animator Controller generator for real Humanoid clips; base layer IK Pass is enabled.
- Foot IK with self-collider filtering.
- Distance-based footstep fallback plus animation-event footstep support.
- Procedural PBR stone albedo/normal textures, low-cost warm torch flicker, bounded ambient dust, and a restrained URP color grade/bloom/vignette.
- Procedural SFX for stone steps, light-console clicks, seal activation and gate movement.
- Development-only performance overlay for FPS, frame time, allocated memory, GPU name and render resolution (F3 toggles it in Editor/Development builds).
- Low / Balanced / High device graphics recommendations; shared-memory GPUs reporting 0 dedicated memory are not automatically forced to Low.
- Android landscape-only orientation and active Build Profile input backend.
- Altar Ruins prefab binding and Android-only ASTC texture import policy.

## Included Editor tools

- Android defaults and active Build Profile input configuration.
- Android build guard.
- Asset import audit and scene quality validator.
- Drowned Observatory scene creation/repair without replacing open scenes.
- Altar Ruins prefab binding and texture postprocessing.
- Humanoid hero prefab/controller setup and runtime VRM Animator Controller generator.

## Asset and release state

- The four VRM files are staged in a prepared project-path bundle for this conversation; binary files are not committed to this branch.
- Altar Ruins Free is selected by the user but not downloaded or imported. Its materials, URP 17.7 behavior, colliders and Android performance are unverified.
- Basic Character Animations FREE is a free movement-clip candidate, but it has not been downloaded/imported. The generated Animator Controller tool is ready for real clips.
- The generated Unity scene is created by the Editor installer; it has not been generated or opened by Unity in this working environment.
- No Unity C# compilation, Play Mode run, Android Release APK or physical-device test has been performed here.

This is an expanded Unity development foundation, not a verified publishable release. See the verification ledger and release acceptance rules in TEST_REPORT.md.
