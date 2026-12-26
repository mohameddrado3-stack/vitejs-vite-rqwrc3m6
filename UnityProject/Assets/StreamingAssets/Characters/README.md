# THE SHADE character files

This folder is the runtime location for the VRM character assets. The loader selects one character per player rig from an Inspector dropdown.

## Prepared character files

The user supplied four Broadside character archives on 2026-12-26. A project-path drop-in archive has been prepared with these exact runtime filenames:

- `Alloy.vrm` — Alloy #5450
- `Digital.vrm` — Digital #3561
- `Altered.vrm` — Altered #3170
- `Xzander.vrm` — Xzander #6973

The prepared archive places them under:

`Assets/StreamingAssets/Characters/`

The `VrmHeroRuntimeLoader` component now defaults to **Alloy** because that is the first of the four supplied models included in this bundle. Choose `Surya`, `Alloy`, `Digital`, `Altered`, or `Xzander` from the `Selected Character` dropdown. Surya remains an option in code but its VRM file is not included in this four-model bundle. The loader resolves the exact StreamingAssets file path internally, so the filename does not need to be typed manually.

## Structural inspection — 2026-12-26

All four supplied ZIP archives passed CRC integrity checks. Each extracted VRM was inspected as a GLB 2.0 container carrying the VRM 0.x extension.

| Character | File bytes | Triangles | Humanoid bones | Facial expressions | Materials | Embedded images | Animation clips |
|---|---:|---:|---:|---:|---:|---:|---:|
| Alloy #5450 | 6,322,696 | 11,739 | 54 | 17 | 3 | 4 | 0 |
| Digital #3561 | 5,205,944 | 10,162 | 54 | 17 | 2 | 4 | 0 |
| Altered #3170 | 5,458,228 | 9,793 | 54 | 17 | 3 | 4 | 0 |
| Xzander #6973 | 5,613,532 | 10,001 | 54 | 17 | 3 | 4 | 0 |

All four have the required core Humanoid mappings, and every mesh primitive inspected has joint and weight attributes for skinning. Exact SHA-256 hashes and source pages are recorded in `CharacterCatalog.json` inside the prepared drop-in archive.

## Unity setup

THE SHADE uses UniVRM v0.131.4 and URP. These VRM 0.x files use the runtime loader's VRM 0.x migration path and `UrpVrm10MaterialDescriptorGenerator` so MToon materials are handled through the URP-compatible path.

The current `VrmHeroRuntimeLoader` has an Inspector enum for the selected file. It loads one configured character per player rig, normalizes visible bounds to the configured target height, and connects the generated Humanoid Animator Controller, foot IK bridge, blink driver, and animation-event relay after import.

To have multiple visible characters in one scene, each character needs its own correctly configured character rig/instance; do not attach multiple VRM files to one player root.

## Important limitations

- None of the four VRMs contains animation clips. Idle, walk, run, sprint, jump, fall, landing, and interaction clips must be imported and retargeted separately.
- This archive does not create a Unity Scene, prefab, or Animator Controller.
- The four files are staged in a project-path drop-in ZIP for this conversation; their binary contents are **not committed to this Git branch**.
- Unity Editor import, URP material appearance, skin deformation, retargeted movement, Play Mode, and Android device loading have **not been tested here**.

Do not mark a character fully integrated or production-approved until those tests pass.

## Sources and license

The supplied archive READMEs and embedded VRM metadata identify all four files as CC0 1.0:

- Alloy: https://broadside2037.com/vrchat-avatars/anime-cyberpunk-helmet-alloy-5450
- Digital: https://broadside2037.com/vrchat-avatars/anime-blonde-hair-digital-3561
- Altered: https://broadside2037.com/vrchat-avatars/anime-cap-altered-3170
- Xzander: https://broadside2037.com/vrchat-avatars/anime-sweatband-xzander-6973
- CC0 1.0: https://creativecommons.org/publicdomain/zero/1.0/

Credit is appreciated by Broadside but is not required under CC0. Preserve the source and license records when redistributing the project.
