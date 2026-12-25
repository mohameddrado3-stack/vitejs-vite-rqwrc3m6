# THE SHADE 2.0 — عالم الظل

A mobile-first 3D dark-fantasy puzzle adventure built with Babylon.js, Vite and Capacitor.

## Run
```bash
npm install
npm run dev
```
Production verification:
```bash
npm run check
```

## Android
```bash
npm run build
npx cap sync android
```
The Android CI workflow generates the native Capacitor project, builds a debug APK and publishes the downloadable release.

## Controls
- Desktop: WASD / arrows to move, Q and E to rotate the light, Space to jump.
- Touch: left virtual joystick, jump control and two light-rotation buttons.
- Drag the world to orbit the camera; pinch to zoom.
- Activate each region's sigils with the projected shadow, then approach the portal.

## Architecture
```text
src/
  main.js
  platform/pwa.js
  ui/shell.js
  ui/HUD.js
  styles/base.css
  styles/game.css
  styles/mobile.css
  game/core/Game.js
  game/levels/levels.js
  game/world/WorldBuilder.js
  game/character/CharacterController.js
  game/camera/CameraRig.js
  game/lighting/LightingSystem.js
  game/shadow/ShadowMath.js
  game/shadow/ShadowPuzzle.js
  game/input/InputSystem.js
  game/audio/AudioSystem.js
tests/world.test.js
```
Babylon.js manages the 3D scene, meshes, lights, shadows, camera and rendering. Game logic, movement, levels, input, audio, UI and styles remain separate.

The rebuild is a playable vertical-slice foundation. Physical Android performance, touch feel, graphics quality and thermal behavior still require real-device QA before a production claim.