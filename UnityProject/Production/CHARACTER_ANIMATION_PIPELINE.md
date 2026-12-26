# THE SHADE — Hero character, NPC and animation pipeline

## Character set and roles

The user supplied four Broadside anime-style VRM 0.x characters. The first region uses them as follows:

| Model | Role | Spawn |
|---|---|---|
| Alloy #5450 | The Warden, player | Broken entry causeway |
| Digital #3561 | The Archivist, NPC | West courtyard |
| Altered #3170 | The Cartographer, NPC | East cloister |
| Xzander #6973 | The Sentinel, NPC | Northwest ruins |

The supplied archive READMEs and embedded VRM metadata identify all four models as CC0 1.0. Their archive CRCs, GLB 2.0 / VRM 0.x structures, core Humanoid mappings and skin-joint/weight attributes passed structural inspection.

The model binaries are staged in a prepared project-path bundle for this conversation. They are not committed to this Git branch. Copy all four files to Assets/StreamingAssets/Characters before testing the generated scene.

## Runtime import

THE SHADE uses URP. The runtime hero and NPC loaders call Vrm10.LoadBytesAsync with VRM 0.x migration enabled and UrpVrm10MaterialDescriptorGenerator.

The player loader:
- Loads one selected model (Alloy is default).
- Measures renderer bounds and scales the visual to 1.80 m by default.
- Grounds the visual against the player root.
- Validates the imported Humanoid Avatar.
- Adds the VRM blink-expression driver.
- Hides the temporary visual only after successful VRM loading.
- Keeps a distance-based footstep fallback available even when no Animator Controller is assigned.
- Accepts a RuntimeAnimatorController assigned by the Drowned Observatory scene builder.

The NPC loader:
- Loads a separate VRM file per NPC.
- Uses a separate anchor/transform for each NPC.
- Measures and normalizes the model to 1.80 m.
- Adds the blink-expression driver.
- Logs a warning (not a startup error) if an optional NPC file is absent.
- Does not block player movement if an NPC file is missing.

StoryNpcInteraction subscribes to the player Interact event, turns the NPC toward the player at close range and displays its line in the HUD. The Builder creates the Archivist, Cartographer and Sentinel anchors at fixed first-region positions.

## Supplied model structure

| Character | Triangles | Humanoid bones | Expressions | Materials | Embedded images | Animation clips |
|---|---:|---:|---:|---:|---:|---:|
| Alloy #5450 | 11,739 | 54 | 17 | 3 | 4 | 0 |
| Digital #3561 | 10,162 | 54 | 17 | 2 | 4 | 0 |
| Altered #3170 | 9,793 | 54 | 17 | 3 | 4 | 0 |
| Xzander #6973 | 10,001 | 54 | 17 | 3 | 4 | 0 |

The supplied models have no animation clips. Until real Humanoid motion clips are imported, the models appear in their source rest pose with facial blinking. This is an asset limitation, not a missing code path.

## Motion asset candidate

The official Unity Asset Store listing for **Basic Character Animations FREE** (BU Burak Uzun) reports:
- Free, 5.2 MB, version 1.0, released 12 October 2026.
- Unity 6000.3.6f1 compatibility for Built-in, URP and HDRP.
- Humanoid/in-place and root-motion variants.
- 8-way walk and run, idle, jump start/loop/end, crouch, swim, climb and emote clips.

Only the movement, jump, landing, climb and interaction clips needed by THE SHADE should be selected. The package is a candidate only; it has not been downloaded or imported. It is under the Standard Unity Asset Store EULA, not CC0.

## Runtime Animator Controller generator

Use **THE SHADE → Character → Build Runtime VRM Animator Controller** after importing real Humanoid clips.

Required clips:
- Idle
- Walk
- Run
- Sprint
- Jump Start
- Fall Loop
- Landing
- Optional interaction

The generator:
- Creates a 1D MoveSpeed blend tree at Idle / Walk / Run / Sprint thresholds.
- Adds Jump Start, Fall Loop and Landing transitions.
- Adds an optional Interaction state.
- Creates the parameter names expected by CharacterAnimatorBridge.
- Enables IK Pass on the base Animator layer.
- Saves the controller in Assets/THE_SHADE/Animation/Generated.
- Assigns it to the open Drowned Observatory builder when possible.

Use in-place locomotion clips so ThirdPersonMotor remains the single owner of horizontal movement. Do not enable root motion unless the movement motor is redesigned and re-tested.

## IK and footstep behavior

CharacterAnimatorBridge uses a grounded foot-placement IK pass with smoothed weight blending and player-hierarchy filtering. The generated runtime controller enables IK Pass; this is required for OnAnimatorIK to run.

FootstepAudio supports:
- Left/right Animation Events from imported clips.
- A distance-based fallback driven by grounded player movement.
- Runtime-generated stone footstep audio if no licensed footstep clips are assigned.
- Surface-specific clip sets when real ground PhysicMaterials and audio are imported.

If Animation Events are present, their playback resets the distance fallback accumulator to reduce double-triggering.

## Scale and proportions

The gameplay root uses 1 Unity unit = 1 metre. The intended visual height is 1.80 m, capsule radius approximately 0.32 m, and capsule center 0.90 m above the root. Only the visible model is scaled from measured renderer bounds; never scale the player root to compensate for a model mismatch.

Inspect foot contact, head clearance, shoulder width, camera framing, and the capsule fit after import.

## Required acceptance checks

- Import all four VRMs into StreamingAssets and verify URP MToon appearance.
- Verify each Avatar is valid Humanoid and all four models face their intended direction.
- Assign real Humanoid clips and generate the runtime Animator Controller.
- Test walk/run/sprint transitions, jump take-off, fall, landing, turn response, IK and interaction without foot sliding or stuck states.
- Verify NPC dialogue, face-to-player turning and no input conflicts with the light console.
- Test StreamingAssets loading on Android; check memory and skinning cost.
- Do not claim character motion is production-ready until Unity Play Mode and Android device tests pass.
