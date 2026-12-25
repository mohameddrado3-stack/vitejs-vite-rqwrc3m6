# THE SHADE — الظل

An Arabic-first cinematic light-and-shadow puzzle game, built with Vite and native JavaScript modules.

## Run locally

Requirements: Node.js 22.12+.

```bash
npm install
npm run dev
```

Production checks:

```bash
npm run check
```

## Android app

The project is packaged for Android with Capacitor 8.7.2. The Android wrapper is generated from the same web game during the Android workflow.

```bash
npm install
npm run build
npm run cap:add:android
npx capacitor-assets generate --android --assetPath assets --iconBackgroundColor '#070B12' --splashBackgroundColor '#070B12'
npx cap sync android
cd android
./gradlew assembleDebug
```

The APK is created at `android/app/build/outputs/apk/debug/app-debug.apk`.

Every push to `main` also runs the Android build workflow and publishes a debug APK release. Direct download:

[Download the latest Android APK](https://github.com/mohameddrado3-stack/vitejs-vite-rqwrc3m6/releases/latest/download/the-shade-android.apk)

The downloadable APK is debug-signed for direct testing and installation. It is not a production signing key or a Play Store release.

## Mobile support

- Responsive interface for phone and tablet layouts.
- Touch D-pad and dedicated light-rotation buttons.
- Safe-area spacing for edge-to-edge screens.
- Reduced-motion and performance settings.
- Installable web app manifest and offline cache for supported browsers.
- The native Android build bundles the game locally and does not depend on a hosted game server.

## Source layout

```text
index.html
capacitor.config.json
package.json
assets/
  logo.svg
public/
  cover.svg
  icon.svg
  manifest.webmanifest
  sw.js
src/
  main.js
  platform/pwa.js
  styles/
  ui/
  game/
tests/
.github/workflows/
  quality.yml
  android.yml
```

## Gameplay

- Move: WASD or arrow keys.
- Rotate light: Q and E.
- Undo: Z or Backspace. Restart: R. Pause: Escape.
- Touch devices use the on-screen directional pad and light controls.
- Walls stop the character; violet blockers stop the beam.
- Mirrors redirect the beam; lenses extend it by one cell.
- Every sigil must be activated before the exit completes the chamber.
- Progress and settings are stored locally.

## Verification

Automated tests cover ray projection, blockers, mirrors, lenses, board edges, and chamber solvability. GitHub Actions runs tests and a production Vite build, then packages Android in a separate workflow.

Manual visual testing and performance measurements on physical Android devices are still required before calling the app production-ready.
