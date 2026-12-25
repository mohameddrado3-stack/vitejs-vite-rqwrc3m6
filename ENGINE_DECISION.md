# THE SHADE — Engine & Production Decision

**Decision date:** 2026-12-25  
**Target:** Android-first, third-person dark-fantasy adventure with the original light/shadow puzzle identity.  
**Reference:** MU: Dark Awakening for presentation quality, camera feel, environment density, character presentation, and production ambition. This is a quality reference, not a source of copied assets, maps, characters, or proprietary content.

## 1. Repository audit

The original Babylon.js project is a technical proof of concept, not a production-quality foundation:

- The player is assembled from primitive shapes, without a production rig or authored animation set.
- The world is assembled from procedural primitive geometry, without a modular environment kit, high-detail meshes, sculpted terrain, or complete PBR material sets.
- The original puzzle logic uses a simplified fixed-plane projection, separate from the actual rendered shadow map.
- Levels are small fixed arenas rather than a larger traversable world.
- Web build success does not prove visual fidelity, Android frame rate, thermal stability, touch quality, or physical-device compatibility.

## 2. Engine decision

### Selected: Unity 6.7 LTS (6000.7) + URP

Unity 6.7 LTS is the current release line selected for the production migration. URP is the Android-focused render pipeline. Unity 6.7 includes core package delivery for Input System and uGUI, while URP 17.7.0 is the matching graphics package version used by this scaffold.

The target must have Low / Balanced / High graphics profiles. A single quality level is not appropriate for the broad Android device range.

### Why not Unreal as the default

Unreal remains capable of high-end visuals, but its mobile rendering path and hardware tiers need to be treated separately from its desktop/high-end presentation. For this Android-first project and its required broad device scaling, Unity URP is the practical default. Reconsider only if the target becomes a narrow high-end segment and an Unreal Editor/build workflow is available.

### Why not Godot or Babylon.js

Godot is capable of 3D mobile games but would require more custom pipeline work for the selected character, animation, and asset-import workflow. Babylon.js is retained as a legacy prototype, not the final authored 3D production base.

## 3. Language and content pipeline

| Area | Technology | Responsibility |
|---|---|---|
| Main gameplay | C# | Movement, camera, world, puzzle, UI orchestration, save system |
| Rendering | URP + Shader Graph; HLSL only when justified | Materials, lighting effects, shadow visualization and selected VFX |
| Android integration | Kotlin/Java only when required | OS-level integrations, not core gameplay |
| Modeling and rigging | Blender | Character, props, environment meshes, UVs, rigs and animation |
| Texture authoring | PBR workflow | Base colour, normal, metallic/smoothness, AO and packed masks |
| Online services | Deferred | Decide only after the offline vertical slice is validated |

C++ is not part of the first implementation. It should be considered only if profiling proves a native plug-in or engine-level extension is necessary.

## 4. Production quality requirements

1. Detailed original humanoid character with proper rig, skin weights and authored idle/walk/run/sprint/turn/jump/land/interact clips.
2. Third-person camera with damping, collision avoidance, adjustable distance, touch orbit and pinch-zoom support planned for UI integration.
3. Art-directed environment using modular authored architecture, terrain, set dressing, landmarks, decals, fog and controlled lighting.
4. PBR materials with consistent texture density and mobile-appropriate compression.
5. A single authoritative light/shadow model so puzzle sensing and visible shadows agree geometrically.
6. Original particles, ambient audio, footsteps and contextual feedback.
7. Android touch controls with safe-area handling and responsive layouts.
8. LODs, culling, instancing, compressed textures, controlled shadow range, render scaling and device profiling.

## 5. Delivery gates

Do not call the game finished or publish a new APK until:

- Unity Editor opens the project without import or compile errors.
- The authored character and first environment are imported and visually verified.
- Movement, animation transitions, camera collision, physics and the shadow puzzle work in Play Mode.
- An Android Release build installs and starts on a physical target device.
- Frame pacing, thermal behaviour, memory, GPU time and touch controls are checked on the weakest agreed target phone.
- APK size, commit SHA and Unity Build Report are recorded with the release.

## 6. Current status

- Engine decision: complete — Unity 6.7 LTS + URP + C#.
- Unity foundation: started in UnityProject/; it contains separate C# systems for mobile/keyboard/gamepad input, third-person movement, orbit camera, geometric shadow sensing, puzzle sequence, additive scene streaming, quality tiers, local save data and footstep audio.
- Production art assets: not yet imported.
- Authored playable scenes and Animator Controller: not yet created.
- Unity Editor compile verification: not yet performed in this runtime.
- Android Unity APK: not yet built or device-tested.

The Babylon.js prototype remains in src/ only as a reference. No claim is made that the current project already matches MU: Dark Awakening.
