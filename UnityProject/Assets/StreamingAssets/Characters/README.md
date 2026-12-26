# THE SHADE — Character assets

Place the four validated GLB-based VRM files in this folder:

- `Alloy.vrm` — playable Warden.
- `Digital.vrm` — Archivist NPC.
- `Altered.vrm` — Cartographer NPC.
- `Xzander.vrm` — Sentinel NPC.

## Install from the original ZIP archives

1. Open the `UnityProject` folder in Unity Editor 6000.7.0f1.
2. From the Unity menu, choose **THE SHADE → Character → Install VRM Character ZIP**.
3. Select one original character ZIP at a time. If its VRM path contains the character name or Broadside ID (5450, 3561, 3170, 6973), the installer identifies the destination automatically.
4. If the ZIP contains a single generic file such as `model.vrm`, select its correct target in **Target for a single VRM** before importing.
5. Repeat until all four files are installed.
6. Choose **THE SHADE → Character → Validate Installed VRM Pack**. The validator checks the GLB 2.0 header, declared byte length, JSON chunk and VRM extension, and writes SHA-256 values to `CharacterCatalog.json`.

The installer reads only VRM entries. It does not extract arbitrary paths from the archive. Existing models are backed up under `Library/THE_SHADE/CharacterBackups` before replacement.

## Character and animation notes

The supplied models contain Humanoid skeletons and facial expressions, but no movement animation clips. They can load and blink without a locomotion Animator Controller; real walk/run/jump animation still requires licensed Humanoid clips and the Animator workflow documented in `Production/CHARACTER_ANIMATION_PIPELINE.md`.

Surya's additional VRM is stored at `Optional/Surya.vrm` and is loaded as **The Stargazer**, an optional lore NPC in the western observatory gallery. It uses the same sequential runtime loader and only becomes interactive after the VRM loads successfully.

The four primary model binaries are intentionally not committed to this branch yet. Import them from the original archives using the Editor installer above. Surya is supplied as a separate optional model in the prepared project bundle. The Android Release gate rejects missing or malformed primary character files.
