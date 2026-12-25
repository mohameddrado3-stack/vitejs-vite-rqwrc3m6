# THE SHADE — Engine & Production Decision

**Decision date:** 2026-12-25  
**Target:** Android-first, third-person dark-fantasy action-adventure with the original light/shadow puzzle identity.  
**Reference:** MU: Dark Awakening for visual presentation, camera feel, environment density, character presentation, and production ambition. This is inspiration for quality and genre presentation, not a copy of its assets, names, maps, characters, or proprietary design.

## 1. Repository audit

The current Babylon.js code is a technical 3D proof of concept, not a MU-level game foundation:

- `CharacterController.js` constructs the player from primitive cylinders, spheres, and boxes. There is no imported production character, skeletal rig, skin weights, or authored animation set.
- `WorldBuilder.js` generates the environment from primitive geometry at runtime. There are no authored modular environment kits, detailed meshes, sculpted terrain, PBR texture sets, decals, or art-directed scene composition.
- `ShadowPuzzle.js` uses a fixed 2D ground-plane projection with a fixed reach. The visual directional-light shadow map is a separate rendering system, so the visible shadow is not yet the authoritative puzzle simulation.
- The levels are small fixed arenas, not a streamed or traversable world.
- The current CI proves that JavaScript tests and the web/Android package compile. It does not prove visual fidelity, frame rate, thermal stability, touch feel, or device compatibility on a real phone.

This is why adding more procedural primitives or increasing a JavaScript engine version would not solve the quality gap.

## 2. Engine decision

### Selected: Unity 6.7 LTS (6000.7), URP

Reasons:
- Unity 6.7 is the current LTS line on the decision date. Unity recommends LTS for production and live-service projects, and its 6.7 release has a two-year LTS support commitment.
- Universal Render Pipeline supports Android and is designed to scale rendering features to different device capabilities.
- Unity has a mature Android build pipeline, scene editor, animation/Animator workflow, physics, asset import workflow, profiling tools, and a large mobile-game asset ecosystem.
- URP offers the more practical balance between authored 3D quality, Android reach, performance tiers, iteration speed, and the available implementation workflow for this project.

The project must not rely on one fixed graphics setting for all Android hardware. It needs defined Low / Medium / High profiles and on-device profiling.

### Why not Unreal as the default

Unreal is capable of high-end 3D graphics and remains a valid alternative for high-spec targets. However, Epic documents separate mobile rendering paths, unsupported desktop post-processing features, and performance tiers whose cost varies by device. For this Android-first target and the need to scale across a broad device range, Unity URP is the more practical production choice. Reconsider Unreal only if the target becomes a narrow, high-end device segment and the required editor/build environment is available.

### Why not Godot as the default

Godot is a valid open-source 3D engine with mobile and compatibility renderers. It could build the game, but the project would require more custom work for the desired high-end mobile art/animation workflow and third-party production pipeline. It is not the best fit for the specific target when Unity's mobile ecosystem and asset pipeline are available.

### Why not keep Babylon.js

Babylon.js is a capable browser-based 3D engine, but this project needs an editor-led asset pipeline, real character rigs and animation authoring, scene composition, platform profiling, and native Android production workflows. The current web/Capacitor approach is not the right final production foundation.

## 3. Language and content pipeline

| Area | Selected technology | Role |
|---|---|---|
| Main gameplay and systems | C# | Character control, world logic, quests, puzzle state, UI orchestration, save data |
| Rendering customization | URP + Shader Graph; HLSL only when needed | Materials, lighting effects, shadow/puzzle visualization, selected VFX |
| Android-specific integration | Kotlin/Java only when required | OS-level integrations, notifications, billing or platform APIs; not the main game logic |
| 3D modeling and rigging | Blender | Characters, environment meshes, UVs, rigs, animations, export |
| Texture authoring | PBR workflow | Base color, normal, roughness/smoothness, AO and masks |
| Optional online services | Decide separately after the offline vertical slice | Accounts, persistence, matchmaking or authoritative multiplayer services |

C++ is not selected for the first implementation. It should only be introduced if profiling proves a native plugin or engine-level extension is necessary.

## 4. Target visual and gameplay pipeline

The production scene must be assembled from authored assets, not primitive stand-ins:

1. **Player character:** detailed humanoid model, proper rig, weighted skin, authored idle/walk/run/turn/jump/land/interact animation clips, Animator Controller, layered animation where needed.
2. **Camera:** third-person follow camera with damping, collision avoidance, adjustable distance, touch orbit and pinch zoom.
3. **World:** modular environment kit, terrain/ground treatment, landmark silhouettes, architecture, props, decals, fog, art-directed lighting, and authored set dressing.
4. **Materials:** physically based materials with consistent roughness/normal detail, controlled reflection response, and baked lighting for static environment elements where appropriate.
5. **Lighting and shadow puzzle:** define one authoritative light/shadow model so the visible shadow and puzzle result cannot disagree. The mechanic must be tested against real 3D geometry and occluders.
6. **VFX and audio:** authored particles, light shafts/glows, contextual ambient loops, footsteps and interaction feedback, all budgeted for mobile.
7. **Android controls:** virtual joystick, action buttons, camera drag/pinch, safe-area layout, haptics where supported, and input remapping.
8. **Performance:** LOD groups, occlusion culling, GPU instancing, texture compression, controlled shadow distance/resolution, reduced render scale on weak devices, and memory profiling.

## 5. Delivery gates

Do not publish a new APK until every relevant gate passes:

- Unity Editor opens the project without import or compile errors.
- The first authored environment and rigged player are imported and visibly verified in the Editor.
- Character movement, camera, animation transitions, collision, and the real shadow puzzle work in Play Mode.
- Android development build installs and starts on a physical target device.
- Frame pacing, thermal behavior, memory, GPU time, and touch controls are checked on the weakest agreed target device.
- The APK's commit SHA and build logs are recorded with the release.

A successful source-code build alone is not visual QA.

## 6. Honest current status

- Engine decision: **complete** — Unity 6.7 LTS + URP + C#.
- Babylon.js proof of concept: retained for reference, not the final foundation.
- Unity project migration: **not yet completed**.
- Imported production character/environment assets: **not yet present**.
- Unity Android APK: **not yet built or device-tested**.

No claim of a finished MU-level game is made at this stage.
