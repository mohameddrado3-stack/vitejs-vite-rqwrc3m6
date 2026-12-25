# THE SHADE — الظل

**Every light casts a shadow.**

A self-contained, single-file dark-fantasy puzzle game built with HTML, CSS, Canvas 2D, vanilla JavaScript, and Web Audio API.

## Run
Open [index.html](./index.html) in a modern browser. No build step, external libraries, remote assets, or internet connection are required.

## Controls
- Move: Arrow keys or WASD
- Rotate light counter-clockwise: Q
- Rotate light clockwise: E
- Undo: Z or Backspace
- Restart room: R
- Pause: Escape

On touch screens, use the on-screen directional pad and the two light-rotation buttons.

## Core rules
The light has four directions. The shadow is always computed two cells opposite the light. Walls block the character only; violet blockers stop the shadow only; doors block the character until every sigil button has been activated by the shadow. Activated buttons stay active for the current room.

## Current build
- Five handcrafted rooms.
- Canvas-rendered environments and entities.
- Keyboard and touch controls.
- Undo, restart, hints, level selection, pause, and settings.
- Procedural sound effects and ambient tones.
- Local progress and best-move persistence.
- Built-in breadth-first solvability validation for the shipped room definitions.

The project intentionally uses no external dependencies or external art assets.
