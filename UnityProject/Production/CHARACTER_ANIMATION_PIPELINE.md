# THE SHADE — Hero character and animation pipeline

## Selected character set

The user supplied four Broadside anime-style VRM 0.x characters on 2026-12-26. The runtime Inspector selector exposes these exact choices:

| Character | Triangles | Humanoid bones | Expressions | Materials | Embedded images | Animation clips |
|---|---:|---:|---:|---:|---:|---:|
| Alloy #5450 | 11,739 | 54 | 17 | 3 | 4 | 0 |
| Digital #3561 | 10,162 | 54 | 17 | 2 | 4 | 0 |
| Altered #3170 | 9,793 | 54 | 17 | 3 | 4 | 0 |
| Xzander #6973 | 10,001 | 54 | 17 | 3 | 4 | 0 |

**Default selection: Alloy.** The user may select Digital, Altered or Xzander in the `VrmHeroRuntimeLoader` Inspector dropdown. Each model archive README and embedded VRM metadata identify the files as CC0 1.0. The asset register records the source pages and inspection state.

The model binaries are staged in a prepared project-path ZIP for the conversation. They are not committed to this Git branch. Do not claim any of the characters is already present in the Unity project until the matching `.vrm` file has been copied into StreamingAssets.

## Why the import route matters

THE SHADE uses URP. UniVRM's legacy VRM 0.x MToon path is not the intended URP material route. The runtime loader therefore calls `Vrm10.LoadBytesAsync` with VRM 0.x migration enabled and supplies `UrpVrm10MaterialDescriptorGenerator`.

The current loader:
- Reads one selected model from `Assets/StreamingAssets/Characters/`.
- Supports Alloy, Digital, Altered and Xzander, with Alloy as the default.
- Measures renderer bounds and scales the visual to the configured target height (1.80 m by default).
- Grounds the visible model against the player root.
- Validates that the imported Animator has a valid Humanoid Avatar.
- Adds the VRM blink-expression driver.
- Connects grounded foot IK and animation-event footsteps only when an Animator Controller is assigned.
- Allows the model to load without a controller; without one, it remains in its imported rest pose and does not have locomotion animation.

## Required project setup

1. Resolve the pinned UniVRM v0.131.4 packages from `Packages/manifest.json`.
2. Copy the selected, licensed model to its exact runtime path:
   - `Assets/StreamingAssets/Characters/Alloy.vrm`
   - `Assets/StreamingAssets/Characters/Digital.vrm`
   - `Assets/StreamingAssets/Characters/Altered.vrm`
   - `Assets/StreamingAssets/Characters/Xzander.vrm`
3. Open the player root and set the `Selected Character` dropdown.
4. For a stationary visual verification, the model can load without an Animator Controller.
5. For playable movement, import the Humanoid animation clips listed below and use **THE SHADE → Character → Build Humanoid Hero** with a Humanoid prefab and the required clips.
6. Assign the generated Animator Controller to `VrmHeroRuntimeLoader` (or use the generated player prefab route consistently).
7. Check the player capsule, visual bounds, foot contact, head clearance, shoulder width and camera framing.
8. Run **THE SHADE → Quality → Validate Selected Player** and **Validate Scene Systems**.
9. Test import, animation retargeting, Play Mode and StreamingAssets loading in the exact Unity 6.7 / URP 17.7 project before accepting the character.

The runtime loader route and the Editor prefab-generation route are distinct workflows. The wizard does not download models or invent animation clips.

## Scale and proportions

The gameplay root and CharacterController use 1 Unity unit = 1 metre. Target height is 1.80 m, capsule radius is approximately 0.32 m, and the capsule center is 0.90 m above the root. Only the visual model is scaled from measured renderer bounds. Never scale the player root to compensate for a mismatched character.

The import log is the source of truth for measured visual bounds. Inspect the actual imported model for foot contact, head clearance, shoulder width, camera framing and collider fit.

## Motion set required for production

The supplied VRM files contain **no animation clips**. A separate, licensed Humanoid animation set is required:

- Idle
- Walk
- Run
- Sprint
- Jump start
- Fall loop
- Landing
- Optional interaction

Additional polish clips should include walk/run start and stop, left/right turn-in-place, pivot/direction change, puzzle inspection and light-control interaction.

Use consistent Humanoid rig mapping and root orientation. Keep locomotion clips in-place while `ThirdPersonMotor` owns translation. Do not add root motion unless the motor is deliberately redesigned and retested. Loop only idle, locomotion and fall clips where appropriate; jump-start and landing clips should not loop.

Add left-foot and right-foot animation events on actual contact frames:
- `AnimationEvent_LeftFootstep`
- `AnimationEvent_RightFootstep`
- `AnimationEvent_Footstep` as a generic fallback

The Animator-local `CharacterAnimationEventRelay` forwards the event to the player-root `FootstepAudio` component. The controller's IK Pass must be enabled on the Animator layer that drives the avatar, or grounded foot placement will not run.

Adobe's Mixamo FAQ is a candidate reference for sourcing Humanoid motion clips. No Mixamo clips have been selected, downloaded, imported or checked into this repository. Re-check the applicable terms and retain the source record for every acquired clip.

## Runtime performance and acceptance

The supplied triangle counts are a useful structural starting point, not proof of Android performance. Measure the actual imported model, texture memory, material count, skinning cost, draw calls, spring-bone cost and frame time on the minimum target Android device.

Do not mark a hero as complete until Unity Editor import, URP materials, deformation, animation retargeting, Play Mode, Android StreamingAssets loading and device performance have all been verified.
