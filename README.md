# THE SHADE — الظل

An Arabic-first cinematic light-and-shadow puzzle game. The project uses Vite and native ES modules instead of a single embedded HTML file.

## Run locally

Requirements: Node.js 20.19+ or 22.12+.

```bash
npm install
npm run dev
```

Production build and preview:

```bash
npm run build
npm run preview
```

Run gameplay logic tests:

```bash
npm test
npm run check
```

## Source layout

```text
index.html
vite.config.js
src/
  main.js
  styles/
    base.css
    world.css
    panels.css
    responsive.css
  ui/
    shell.js
  game/
    config.js
    data/levels.js
    engine.js
    input/controls.js
    logic/raycast.js
    logic/solver.js
    render/renderer.js
    systems/audio.js
    systems/particles.js
    systems/progress.js
    ui/ui.js
tests/
  raycast.test.js
  solver.test.js
```

## Gameplay

- Move: WASD or arrow keys.
- Rotate light: Q and E.
- Undo: Z or Backspace. Restart: R. Pause: Escape.
- Touch devices use the on-screen directional pad and light controls.
- Walls stop the character; violet blockers stop the beam.
- Mirrors redirect the beam; lenses extend it by one cell.
- Every sigil must be activated before the exit completes the chamber.
- Progress and settings are stored locally in the browser.

## Architecture

The engine coordinates state and gameplay. Ray calculations and the breadth-first puzzle solver are in logic modules. Canvas drawing and static-scene caching are in the renderer. Audio, particles, persistence, input, UI markup, and styles are separate modules for independent testing and future expansion.

Vite writes production output to dist/. Relative asset paths are configured for static hosting.
