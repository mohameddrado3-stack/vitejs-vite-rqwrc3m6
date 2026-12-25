# THE SHADE 2.0 — 3D Rebuild Verification

## Direction change
The flat Canvas presentation is retired as the main game presentation. Version 2.0 uses Babylon.js for a real-time 3D scene, orbit camera, directional lighting and shadow maps, glow, a procedural 3D character, touch controls and a ground-plane shadow puzzle.

## Systems
- Babylon.js scene and rendering lifecycle.
- Ruined sanctuary environment and portal.
- Procedural hooded character with idle, walk and jump motion.
- Follow/orbit camera with touch rotation and pinch zoom.
- Directional light control and real shadow maps.
- Sigil activation from projected character shadow.
- Kinematic movement with acceleration, gravity, jump and obstacle bounds.
- Mobile joystick, jump and light rotation.
- Modular audio feedback, local progress and performance mode.

## Automated verification
Node tests validate the five-region dataset, world bounds, cardinal shadow projection and sigil-distance logic. Vite production build runs in CI.

## Not claimed
Automated builds do not replace physical-device GPU testing. Android compatibility, frame rate, touch feel, visual quality and thermal behavior must be checked on real devices. This is an extensible vertical slice, not an attempt to claim AAA production equivalence with MU Dark Awakening.