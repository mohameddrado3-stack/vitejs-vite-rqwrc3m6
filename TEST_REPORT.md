# THE SHADE — Verification ledger

**Last verified:** 2026-12-26  
**Unity development branch:** `unity-foundation`  
**Latest CI-verified source head:** `0588497503a2df70b4d8649716188a5583ed1a8c`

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
- Run ID: **51943303416**
- Conclusion: **success**
- Commit: `0588497503a2df70b4d8649716188a5583ed1a8c`
- Result: https://github.com/mohameddrado3-stack/vitejs-vite-rqwrc3m6/actions/runs/51943303416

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
