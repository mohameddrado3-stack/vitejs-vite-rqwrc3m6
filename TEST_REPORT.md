# THE SHADE — Verification ledger

**Last recorded verification:** 2026-12-26  
**Unity development branch:** `unity-foundation`  
**Latest automatically verified code head:** `36310fa52a75a6b06464ad8ad3ac11c74c8c12be`

## 1. Legacy browser prototype

The repository root still contains the earlier Babylon.js / Vite prototype. Its automated Node tests cover the legacy region dataset, world bounds, cardinal shadow projection and sigil-distance logic. The Vite production bundle is also built by the root npm check.

These checks are retained as regression coverage for the old prototype. They do not validate the Unity project or prove that the legacy prototype is the intended final Android game.

## 2. Unity foundation — source-level checks

The `unity-foundation` branch contains a separate Unity 6.7.0f1 / URP 17.7.0 project foundation, runtime C# systems, Editor validation tools and production documentation.

The GitHub Actions run attached to the recorded head completed successfully:
- Workflow: Quality checks
- Run ID: 51941104814
- Event: pull_request
- Conclusion: success
- Commit: `36310fa52a75a6b06464ad8ad3ac11c74c8c12be`

The completed `verify` job reported success for all steps, including dependency installation and the combined check command. The workflow runs:
1. `npm test` for the legacy browser prototype.
2. `npm run check:unity-source` for source-level structural checks, package/version pins, shadow-release hysteresis, puzzle-sequence wiring checks and required integration tokens.
3. `npm run build` for the legacy Vite web bundle.

The Unity source audit is not a C# compiler. It checks selected source invariants and balanced delimiters; it cannot detect every type, API, package, serialization, or runtime error.

## 3. Not verified — release blockers

The following checks have not been completed and must not be represented as passed:

- Opening the Unity project with Editor 6000.7.0f1 and resolving all packages.
- Unity C# compilation and Editor Console review.
- Importing and rendering the four VRM model binaries in URP.
- Importing real Humanoid animation clips and validating retargeting, IK Pass, foot contacts and deformation.
- Creating and wiring actual Boot and Drowned Observatory scenes; no authored Unity scene is currently committed.
- Downloading/importing Altar Ruins Free and checking its materials, shaders, colliders and URP 17.7 compatibility.
- Play Mode testing of movement, camera collision, mobile input, shadow puzzle transitions, save/load and chunk streaming.
- Building an ARM64 IL2CPP Android Release APK.
- Installing and testing on physical Android devices, including sustained frame pacing, heat, memory and touch controls.

## 4. Release rule

The Unity project remains a development foundation. A successful Node/CI run is useful source-level evidence, but it is not a Unity build, playable vertical slice, or publishable APK.

Do not mark the game ready for publication until the Unity Editor compile, authored scene validation, Android Release build and physical-device acceptance matrix in `UnityProject/Production/ANDROID_RENDERING_AND_BUILD.md` have all passed and the evidence is recorded here.
