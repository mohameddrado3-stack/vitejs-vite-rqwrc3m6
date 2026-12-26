# THE SHADE — Game vision and first playable mission

## Game identity

**Genre:** single-player, third-person dark-fantasy exploration and environmental puzzle adventure.

**Visual direction:** a high-detail, stylized dark-fantasy world with anime-inspired humanoid characters, large ancient architecture, moody atmospheric lighting, and physically legible light/shadow puzzles. MU: Dark Awakening is a visual-quality reference only; THE SHADE keeps its own characters, world, camera feel, puzzle system and story.

## The world and the player's purpose

A phenomenon known as **The Silent Eclipse** has swallowed the daylight. The Dawn Core—the source that once kept the ancient sanctuaries alive—was locked behind four Sun-Seals. Each seal is hidden in a different ruined sanctuary, and each can only be restored by shaping light and shadow through the architecture.

The player is **the Warden**, who awakens in the Drowned Observatory with a fractured light compass. The Warden's task is to restore the four Sun-Seals, reopen the route between the sanctuaries, and reach the Dawn Core to end the Silent Eclipse.

The game's central mechanic is not a decorative shadow effect: the player changes the light direction, moves through the environment, and uses the resulting shadow geometry to reveal or activate the world's mechanisms.

## Core gameplay loop

1. Explore a readable 3D environment and discover a light-control mechanism.
2. Observe the environment: identify the shadow caster, receiver surface, blockers and the target sigil.
3. Move into position and operate the light console.
4. Rotate the light in deliberate steps; the shadow moves across the receiver.
5. Hold the required shadow coverage long enough to activate the seal.
6. Watch the architecture respond, cross the opened route and recover the seal relic.
7. Reach the next sanctuary, where a new environmental rule is introduced.

Movement is exploration-focused in the first region: walk, run, sprint, jump, look, interact and adjust light. The first playable mission contains no combat system.

## Character roster in the first region

The four user-supplied Broadside VRM models are assigned distinct story functions:

| Model | In-game role | Placement | State in current build |
|---|---|---|---|
| Alloy #5450 | The Warden (playable hero) | Player spawn at the broken entry causeway | Runtime hero loader; Alloy is the default. Requires Alloy.vrm in StreamingAssets. |
| Digital #3561 | The Archivist | West side of the courtyard | Runtime NPC loader; optional dialogue about observing the seal and controlling the console. Requires Digital.vrm. |
| Altered #3170 | The Cartographer | East cloister | Runtime NPC loader; optional dialogue explaining the obelisk and receiver plate. Requires Altered.vrm. |
| Xzander #6973 | The Sentinel | Northwest ruins | Runtime NPC loader; optional dialogue about the First Seal and the route beyond the gate. Requires Xzander.vrm. |

All four supplied VRM files contain Humanoid rigs and facial expressions, but none contains animation clips. The NPCs can load and blink in their imported rest pose; natural idle, conversational gestures and locomotion require separately imported Humanoid clips. The player can move using the CharacterController even while the visual is in rest pose.

## Mission 01 — The Drowned Observatory

**Mission goal:** restore the First Sun-Seal, open the observatory gate, and recover the relic beyond it.

### Mission steps

1. **Awakening:** the Warden enters the courtyard and receives the objective from the HUD.
2. **Read the ruin:** the player can speak to the Archivist, Cartographer and Sentinel using the Interact control while close to them.
3. **Reach the light console:** approach the bronze console beside the astronomical instrument and press USE (keyboard F).
4. **Align the shadow:** use Q / E or the touch buttons −10° / +10°. The bronze needle and astronomical ring visibly track the selected direction.
5. **Restore the First Seal:** the obelisk must cast enough shadow over the receiver plate for the required stability interval. The current generated test geometry is designed so one 10-degree adjustment from the starting angle should cross the activation threshold; this is a design calculation, not a Play Mode test result.
6. **Open the gate:** the gate raises with a short procedural sound cue.
7. **Recover the relic:** cross the gate and enter the Sun-Seal recovery area. The player movement is locked and the mission completion message appears.

### Controls

- Move: WASD or arrow keys; mobile left-side virtual joystick.
- Look: right mouse drag or mobile right-side drag.
- Zoom: mobile two-finger pinch.
- Jump: Space / mobile JUMP.
- Sprint: Left Shift / mobile RUN.
- Interact: F / mobile USE.
- Rotate light: Q and E / mobile −10° and +10°.

## Next regions (design targets, not yet implemented)

- **02 — The Ashen Citadel:** introduce multiple occluding walls and a second receiver that requires repositioning the Warden rather than only rotating the light.
- **03 — The Veiled Grove:** introduce moving environmental elements and chained receiver activations.
- **04 — The Hollow Spire:** combine multiple shadow casters, narrow receiver regions and timed mechanisms.
- **Final — The Dawn Core:** combine the rules learned across the four sanctuaries and restore daylight.

These are level-design targets only. They are not present as playable scenes in the current repository.

## Visual and technical pillars

- Character identity: preserve the supplied models' proportions, facial expressions and materials; do not replace them with capsule-only gameplay placeholders once the VRM loads successfully.
- Motion: use Humanoid locomotion clips with in-place translation so the CharacterController remains the single owner of player movement. Add actual foot-contact events or use the distance-based footstep fallback.
- Camera: maintain collision-aware orbiting, smooth follow, touch drag, pinch zoom and clear framing of the light console and receiver.
- Light: expose discrete and deliberate direction controls; provide visible mechanical feedback through the console needle and astronomical ring.
- Environment: use the user-selected Altar Ruins Free kit when it is imported. The temporary fallback now uses tiled stone albedo/normal surfaces, warm flickering torch points, restrained volumetric-feeling dust particles, and a cool URP color grade with subtle bloom/vignette. Keep procedural architecture as an explicit fallback, not the final art environment.
- UI: use the responsive Canvas mission panel and safe-area-aware touch controls; development builds additionally expose FPS, frame time, memory and GPU diagnostics.
- Readability: the player must always be able to identify the current objective, the light console, the receiver, the gate state and the exit relic.
- Performance: use Android-specific texture limits, ASTC, streamed mipmaps, tiered URP settings and real-device profiling.

## Release acceptance checks

- The generated Unity scene opens and compiles with no Console errors.
- All four VRM files load on Android; Humanoid avatars, materials, bounds and facial expressions are checked.
- Player locomotion blends cleanly across idle, walk, run and sprint; jump, fall and landing transitions do not pop or stick.
- NPCs load in their assigned positions and their dialogue does not conflict with console interaction.
- Touch controls work simultaneously (movement plus camera), pinch zoom does not leave stuck pointers, and the light controls rotate only while near the console.
- The receiver activates at the expected angle, releases correctly when the shadow moves away, and cannot be triggered by the player/NPC models accidentally.
- The gate's visual and collider motion stays synchronized; the relic trigger works only after the seal is restored.
- Altar Ruins imports cleanly, its materials are URP-compatible, collision is walkable and Android texture overrides are verified.
- Android release build installs and completes the first mission on the minimum target device.
- FPS, memory, thermal behavior and touch responsiveness are measured over a sustained session.

A GitHub source audit passing is not a substitute for these Unity Editor and Android acceptance tests.
