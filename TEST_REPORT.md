# THE SHADE — Verification ledger

**Last verified:** 2026-12-26  
**Unity development branch:** `unity-foundation`  
**Latest CI-verified Unity source head:** `b4d514d807ac917fa83a716e07de0d0f59086ed5`

## 1. Legacy browser prototype

The repository root still contains the earlier Babylon.js / Vite prototype. Its automated Node tests validate the legacy region dataset, world bounds, cardinal shadow projection and sigil-distance logic. The Vite production bundle is also built by the root npm check.

These checks are retained as regression coverage for the old prototype. They do not validate Unity or establish that the legacy browser prototype is the final Android game.

## 2. Unity runtime foundation added

The `unity-foundation` branch now contains source for an automatically generated first playable-region scene:

- An Editor installer is designed to create `Assets/Scenes/DrownedObservatory.unity`, create/assign a URP asset, enable the Input System backend for the active Unity 6 Build Profile, add the generated scene to Build Settings, and repair missing EventSystem/Canvas input components.
- The runtime builder creates a procedural Drowned Observatory fallback, a third-person player, camera, multitouch HUD, light-alignment console, geometric shadow receiver, puzzle sequence and animated gate.
- The runtime player attempts to load the selected Broadside VRM (Alloy by default). The temporary player visual remains visible if the optional VRM file is absent and is hidden only after successful model loading.
- An Editor menu command scans imported Altar Ruins prefabs/models and binds matching arches, columns, walls and stone assets into the generated region. Built-in Standard materials are converted to URP-compatible runtime materials, with converted material caching.
- The environment is still a procedural fallback until the user's selected Altar Ruins Free package is actually imported into the Unity project. The package binaries are not in this repository.

The generated `.unity` scene is created by the Editor installer when Unity opens the project; the scene file has not been materialized or committed by this working environment.

## 3. Automated CI verification

The latest completed GitHub Actions run:
- Workflow: Quality checks
- Run ID: **51955906754**
- Conclusion: **success**
- Commit: `b4d514d807ac917fa83a716e07de0d0f59086ed5`
- Result: https://github.com/mohameddrado3-stack/vitejs-vite-rqwrc3m6/actions/runs/51955906754

The completed job passed dependency installation and the combined quality command:
1. `npm test` — four legacy Node tests passed.
2. `npm run check:unity-source` — package/version pins, delimiters and selected source invariants for the shadow puzzle, runtime region builder, touch HUD, Editor scene installer, Build Profile input backend and VRM fallback path passed.
3. `npm run build` — legacy Vite production bundle passed.

The Unity source audit is a source-level check, not a C# compiler. It cannot catch every Unity API/type error, package-resolution issue, serialized-scene problem or runtime defect.

## 4. Not verified — release blockers

The following checks have **not** been performed and must not be represented as passed:

- Opening the project in Unity Editor 6000.7.0f1 and resolving all packages.
- Running the Editor installer to create the URP asset and actual `.unity` scene.
- Unity C# compilation and Editor Console review.
- Play Mode testing of movement, camera collision, multitouch input, light alignment, shadow activation and gate opening.
- Downloading/importing Altar Ruins Free and checking its actual shaders, materials, colliders, textures and URP 17.7 compatibility.
- Copying the supplied VRM binaries into StreamingAssets and checking rendering, deformation and Android loading.
- Importing real Humanoid animation clips and validating retargeting, IK Pass, foot contacts and deformation.
- Building an ARM64 IL2CPP Android Release APK.
- Installing on physical Android devices and testing frame pacing, sustained heat, memory and touch controls.

The working environment used for this repository work has no Unity Editor executable, so an actual Unity compile, Play Mode run or Android build could not be carried out here.

## 5. Release rule

This branch is an expanded Unity development foundation with a first-region runtime scene generator. It is **not yet a verified Unity build, final environment integration, or publishable APK**.

Do not mark the game ready for publication until Unity Editor compilation, actual asset import, Play Mode acceptance, Android Release build and physical-device tests have all passed and their evidence is recorded here.


## 6. Latest additions after the recorded passing CI snapshot

The following systems have since been added or expanded on `unity-foundation`:

- The mission HUD is now a responsive Unity Canvas UI with safe-area-aware touch controls, live joystick handle movement, camera drag/pinch, jump, sprint, interact and light rotation buttons, plus a shadow-alignment progress bar.
- The shadow receiver now samples a regular grid along the actual Directional Light vector, computes blocked-ray coverage, and applies separate activation/release thresholds with a stability interval.
- The receiver's inlay emission and accent point light respond to measured shadow coverage; the seal glows gold when activated.
- The shadow progress indicator in the Canvas mission panel displays measured coverage as a percentage and changes to a gold charged state after the receiver activates.
- The player and story NPCs receive a subtle procedural Humanoid fallback pose when no real Animator Controller is assigned. The fallback stops applying as soon as a controller is present.
- The Canvas HUD handles safe-area-aware control placement, live joystick feedback and finger promotion when a pinch gesture loses one finger.
- The fallback region uses generated tiled stone albedo/normal maps, a small warm torch-light set with no cast shadows, a bounded dust field (maximum 90 particles), and a restrained URP color grade, bloom and vignette.
- Alloy receives a procedural idle/locomotion pose only when no real Animator Controller is assigned; the three story NPCs receive a subtle idle fallback. The procedural component yields immediately to a real Animator Controller.
- A development-only diagnostics overlay reports FPS, frame time, allocated memory, GPU name and resolution.
- An Android Release readiness gate blocks non-Development Android builds if the scene, URP, ARM64/IL2CPP, landscape settings, four VRM files, an Animator Controller, or the selected Altar Ruins environment is missing. Development builds remain available for early performance tests with the procedural fallback.
- NPC colliders and interaction prompts remain disabled until their VRM asset loads successfully, preventing invisible blockers.

**Verification status for these latest additions:** source changes are present on the branch, but a completed CI result for the current latest head has not been confirmed in this work session. These changes have not been compiled or run inside Unity Editor. They must be treated as unverified until the GitHub Actions run completes and then Unity Editor/Play Mode checks pass.

## 7. First two test passes — planned acceptance sequence

To keep Android device testing to two controlled passes:

1. **Development pass:** open the project in Unity 6.7.0f1, wait for package import, confirm zero Console errors, open the generated Drowned Observatory scene, run the scene validators, build one ARM64 Development APK, then complete the full first mission while recording the development overlay (FPS/frame time/memory/GPU). Verify movement in all directions, jump/landing, camera collision, safe-area controls, light adjustment, shadow charging/release, gate opening and exit trigger.
2. **Release-candidate pass:** only after fixing every error from pass 1, import the actual Altar Ruins package, bind its models, verify the four VRMs and real Humanoid animation clips, run the Release readiness gate, build ARM64 IL2CPP Release, install on the target device, and complete one full mission again. Record Build Report size, sustained frame rate, memory and thermal behavior.

A passing web/Node/source audit is not a substitute for either Android pass.


## 8. Character ZIP installation and integrity checks

A Unity Editor utility, `CharacterPackInstaller.cs`, now provides a controlled path for installing the four user-supplied VRM archives without manually extracting archive contents:

- Imports one or more GLB-based VRM files from a ZIP archive into the exact `Assets/StreamingAssets/Characters` destination.
- Detects Alloy, Digital, Altered and Xzander by archive entry name or their Broadside IDs (5450, 3561, 3170 and 6973). A one-file archive with a generic filename can be assigned explicitly in the Editor window.
- Reads only `.vrm` archive entries and rejects missing/oversized files, duplicate destination slots, invalid GLB magic/version/length, malformed first JSON chunk, and archives with no VRM entries.
- Backs up replaced models under `Library/THE_SHADE/CharacterBackups` and writes a `CharacterCatalog.json` containing installed state, byte length and SHA-256 hash.
- The Android Release readiness gate now checks the four installed files for valid GLB-based VRM structure, not just file existence.

**Asset status remains unchanged:** the four VRM binaries are not committed in this branch because the original ZIP attachments are not available in the current development workspace. The Editor installer is committed as tooling; it does not create or substitute character models. The four original archives must still be imported, then visually checked in Unity.


**Character ZIP installer verification:** the Unity source audit and full repository quality workflow passed after the installer/release-gate patch on commit `b4d514d807ac917fa83a716e07de0d0f59086ed5` (run `51955906754`). This is still source-level CI, not a Unity Editor compile or VRM rendering test.


## 9. Fifth character runtime wiring

- Surya (Broadside #1127) is loaded from `Characters/Optional/Surya.vrm` as **The Stargazer**, an optional lore NPC placed in the western gallery of the Drowned Observatory.
- The existing sequential VRM load queue is reused, so Surya loads after the hero and other story NPCs rather than starting another large conversion concurrently.
- Her NPC interaction/collider is enabled only after the VRM has loaded successfully, matching the existing safe behavior for the other story NPCs.
- The source audit now requires the Surya NPC name, StreamingAssets path and dialogue identity.
- The four primary characters remain unchanged: Alloy (player), Digital (Archivist), Altered (Cartographer), Xzander (Sentinel).

Surya's VRM binary is included in the prepared Unity project download bundle, not committed to GitHub. Import the matching `Optional/Surya.vrm` with the project bundle for this role to appear. All five source VRMs passed structural validation, but still require Unity rendering and Play Mode checks.
