# THE SHADE — Build Validation

Validation date: 2026-12-25  
Build: single-file HTML on the `main` branch.

## Checks performed

- HTML document boundaries: PASS
- Inline CSS and JavaScript; no external script, image, or stylesheet tags: PASS
- No runtime network APIs (`fetch`, `XMLHttpRequest`, or `WebSocket`) in the game script: PASS
- JavaScript syntax compilation: PASS
- Responsive layout rules: PRESENT
- Pointer-based touch controls: PRESENT
- Local progress persistence: PRESENT
- Undo snapshots: PRESENT
- Built-in breadth-first room validator: PRESENT

## Solvability results

The five shipped room definitions were checked with a breadth-first search using the same movement rules, wall/door collision rules, shadow offset rules, blocker checks, and permanent button activation model.

| Room | Result | Shortest solution |
|---|---:|---:|
| First Reflection | Solvable | 4 actions |
| The Obstruction | Solvable | 7 actions |
| Twin Resonance | Solvable | 5 actions |
| Broken Passage | Solvable | 8 actions |
| The Second Echo | Solvable | 8 actions |

## Verification limits

This is a source-level and state-space validation, not a claim of completed manual QA on every browser and device. A full visual pass on desktop and Android/iOS browsers remains part of the next quality pass.
