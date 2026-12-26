# THE SHADE — Hero character and animation pipeline

## Chosen character candidate

Surya is a CC0 anime-style VRM 0.x character published by Broadside. The publisher lists 9,677 triangles and 17 facial expressions and explicitly states commercial reuse is permitted. This is a candidate asset, not yet a checked-in game asset.

Source: https://broadside2037.com/vrchat-avatars/anime-sweatband-surya-1127

The model's license and original source must remain in the asset register. Do not include an entire avatar collection or unrelated model pack in the game.

## Why the import route matters

THE SHADE uses URP. UniVRM documents that VRM 0.x MToon is not supported directly in URP. The recommended path for a VRM 0.x file is to load it through the VRM 1.0 loader with VRM 0.x migration enabled, and provide the URP MToon10 material descriptor generator.

The runtime loader in Scripts/Player/VrmHeroRuntimeLoader.cs follows that path:
- Reads one VRM file from StreamingAssets/Characters.
- Loads it using Vrm10.LoadBytesAsync with canLoadVrm0X enabled.
- Uses UrpVrm10MaterialDescriptorGenerator for URP-compatible toon materials.
- Measures renderer bounds and scales the model to 1.80 metres.
- Grounds the visual mesh to the player's world-space ground plane.
- Requires and validates a Humanoid Avatar.
- Connects the imported Animator to the generated controller, CharacterAnimatorBridge, and footstep event system.
- Logs final model height, applied scale, and triangle count.
- Adds a lightweight VRM expression driver for randomized, smoothly timed natural blinking; it resets the blink weight when disabled.

Do not drag a VRM 0.x file into the regular VRM 0.x importer and assume its MToon materials will render correctly in URP.

## Required project setup

1. Install the pinned UniVRM UPM packages from Packages/manifest.json.
2. Put the licensed character file at Assets/StreamingAssets/Characters/Surya.vrm.
3. In Unity, select the imported Humanoid animation clips and run THE SHADE → Character → Build Humanoid Hero.
4. Assign the generated Animator Controller to VrmHeroRuntimeLoader on the player root.
5. Keep the character root as the CharacterController owner; the loaded visual model is a child and must not own player movement.
6. Run THE SHADE → Quality → Validate Selected Player and Validate Scene Systems.
7. Test on a physical Android device at the target landscape resolution.

## Scale and proportion rules

The gameplay root and CharacterController remain 1 Unity unit = 1 metre, 1.80 m tall, 0.32 m radius, centred at 0.90 m. Only the visual model is scaled from its measured renderer bounds. Never scale the player root to fix a mismatched model.

The import log is the source of truth for the measured visual bounds. Check foot contact, head clearance, shoulder width, camera framing and collider fit after import.

## Motion set required for production

The generated controller expects real, in-place Humanoid clips for:
- Idle
- Walk
- Run
- Sprint
- Jump start
- Fall loop
- Landing
- Optional interaction

Place separate left-foot and right-foot animation events on actual contact frames. Because Unity dispatches clip events to the GameObject that owns the Animator, use the relay methods on CharacterAnimationEventRelay:
- AnimationEvent_LeftFootstep
- AnimationEvent_RightFootstep
- AnimationEvent_Footstep (generic fallback)

The relay forwards the event to the player-root FootstepAudio component. Configure clips for Loop Time only where appropriate. Do not loop a jump-start or landing clip.

For higher polish, author or obtain additional clips for:
- Walk/run start and stop
- Turn-in-place left and right
- Pivot and direction change
- Gentle slope movement
- Crouch or careful movement, only if designed into gameplay
- Puzzle interaction, pushing/pulling and inspecting
- Idle breathing and small secondary motion

Animation clips must use a consistent humanoid rig and root orientation. Import locomotion clips as in-place; ThirdPersonMotor controls translation. Avoid root-motion clips unless the motor is deliberately redesigned and retested.

Adobe's Mixamo FAQ states its characters and animations may be used royalty-free in personal, commercial and non-profit work, including video games. Keep content embedded in the game and retain the original download/source records; do not distribute raw asset files as standalone downloads.

Source: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html

## Runtime performance

Surya's published triangle count is a reasonable initial mobile budget, not proof of performance. Measure the actual imported mesh, texture memory, material count, skinning cost, draw calls and frame time on the minimum target Android device.

Do not raise the global texture or render scale just because the model is lightweight. Keep MToon outlines, transparent materials, spring bones and facial updates under device profiling. The final model should use only the required textures and expressions.

## Status

The project currently contains import/runtime integration code and the candidate's source and license notes. The VRM binary itself has not been added to the repository, the model has not been imported in Unity Editor, and the generated controller/runtime loader have not been tested on Android. Do not mark the hero character as complete until those checks pass.
