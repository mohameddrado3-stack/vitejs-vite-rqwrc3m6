# THE SHADE — Engine & Production Decision

**Decision date:** 2026-12-25  
**Target:** Android-first third-person dark-fantasy puzzle adventure.  
**Reference:** MU: Dark Awakening for camera feel, environment density, character presentation and visual ambition. This is a quality reference, not a source of copied assets, maps, characters or proprietary content.

## 1. Repository audit

The original Babylon.js project is a technical proof of concept, not a production-quality foundation:

- The player is assembled from primitive shapes, without a production rig or authored animation set.
- The world is assembled from procedural primitive geometry, without modular authored environment kits, detailed meshes, sculpted terrain or complete PBR material sets.
- The original puzzle logic uses a simplified fixed-plane projection, separate from the actual rendered shadow map.
- Levels are small fixed arenas rather than a designed, traversable region.
- Web build success does not prove visual fidelity, Android frame rate, thermal stability, touch quality or physical-device compatibility.

## 2. Engine decision

### Selected: Unity 6.7 LTS (6000.7) + URP 17.7.0

Unity is the production target for the Android-first authored 3D workflow. URP provides the mobile-focused rendering path. Current project dependencies are declared in UnityProject/Packages/manifest.json.

The project uses:
- Unity 6.7 LTS / Editor 6000.7.0f1.
- URP 17.7.0.
- Input System 1.20.2.
- uGUI 2.7.0.
- C# for gameplay and runtime systems.
- Blender and a PBR workflow for authored 3D content.

The target has Low / Balanced / High graphics profiles. A single quality level is not appropriate for the broad Android device range.

### Why not Unreal as the default

Unreal remains capable of high-end visuals, but its mobile rendering path and hardware tiers need to be treated separately from its desktop/high-end presentation. For this Android-first project and required broad device scaling, Unity URP is the practical default. Reconsider only if the target becomes a narrow high-end segment and a full Unreal Editor/build workflow is available.

### Why not Godot or Babylon.js

Godot can build 3D mobile games but would require more custom pipeline work for the selected character, animation and asset-import workflow. Babylon.js remains a legacy browser prototype, not the final authored 3D production base.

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

## 4. Runtime foundation currently added

- Third-person motor with acceleration, braking, turn smoothing, walk/run/sprint, buffered jump and coyote-time jump.
- Mobile joystick with a radial dead zone, screen-normalized camera drag, pinch zoom, sprint/jump/interact actions and safe-area fitting.
- Orbit camera with collision checks, smoothed LateUpdate follow and adjustable distance.
- Geometric shadow receiver with activation/release thresholds and time stability.
- Additive world-region streaming by full scene path with bounded concurrent operations.
- Low / Balanced / High URP profiles and a conservative device recommendation baseline.
- Local save service with a temporary file and backup recovery.
- Surface-aware footsteps intended to be triggered by animation events.
- Editor Android setup, Android build guard, asset-import audit and scene/player validation tools.

## 5. Production content requirements

1. Original detailed humanoid character with proper rig, skin weights and authored idle/walk/run/sprint/turn/jump/land/interact clips.
2. Third-person camera with collision avoidance, damping, adjustable distance, touch orbit and pinch zoom.
3. One cohesive first region built from authored modular architecture, terrain, landmarks, set dressing, decals, fog and controlled lighting.
4. PBR materials with consistent texture density and mobile-appropriate compression.
5. One authoritative light/shadow model so puzzle sensing and visible shadows agree geometrically.
6. Original particles, ambient audio, footsteps and contextual feedback.
7. Android touch controls that respect safe areas.
8. LODs, culling, instancing, compressed textures, controlled shadow range, render scaling and device profiling.

## 6. Delivery gates

Do not call the game finished or publish a new APK until:
- Unity Editor opens the project without import or compile errors.
- The authored character and first environment are imported and visually verified.
- Movement, animation transitions, camera collision, physics and the shadow puzzle work in Play Mode.
- An Android Release build installs and starts on a physical target device.
- Frame pacing, thermal behaviour, memory, GPU time and touch controls are checked on the weakest agreed target phone.
- APK size, commit SHA and Unity Build Report are recorded with the release.

## 7. Current status

- Engine decision: complete — Unity 6.7 LTS + URP + C#.
- Unity foundation: started and expanded in UnityProject/.
- Runtime systems and production/editor tools: source added, not compiled in Unity Editor here.
- Production art assets: not yet imported.
- Authored playable scenes and Animator Controller: not yet created.
- Unity Editor compile verification: not yet performed in this runtime.
- Android Unity APK: not yet built or device-tested.

The Babylon.js prototype remains in src/ only as a reference. No claim is made that the current project already matches MU: Dark Awakening.
