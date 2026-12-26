# THE SHADE — Asset register

| Asset | Source / author | Format | License | Intended use | Status |
|---|---|---|---|---|---|
| Surya #1127 anime character | Broadside; created by Matt Mason and Vector Meldrew, character design/3D by Vector Meldrew | VRM 0.x in GLB 2.0; 9,677 triangles; 54 Humanoid bones; 17 facial expressions; no embedded animation clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Primary hero visual candidate | User supplied; inspected previously; binary is not committed to this Git branch; Unity import/render/deformation/Android tests pending |
| Alloy #5450 anime character | Broadside; Vector Meldrew | VRM 0.x in GLB 2.0; 11,739 triangles; 54 Humanoid bones; 17 facial expressions; 3 materials; 4 embedded images; no animation clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC character candidate | User supplied 2026-12-26; ZIP CRC and GLB/VRM structural checks passed; drop-in package staged; binary not committed to Git branch; Unity import and animation tests pending |
| Digital #3561 anime character | Broadside; Vector Meldrew | VRM 0.x in GLB 2.0; 10,162 triangles; 54 Humanoid bones; 17 facial expressions; 2 materials; 4 embedded images; no animation clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC character candidate | User supplied 2026-12-26; ZIP CRC and GLB/VRM structural checks passed; drop-in package staged; binary not committed to Git branch; Unity import and animation tests pending |
| Altered #3170 anime character | Broadside; Vector Meldrew | VRM 0.x in GLB 2.0; 9,793 triangles; 54 Humanoid bones; 17 facial expressions; 3 materials; 4 embedded images; no animation clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC character candidate | User supplied 2026-12-26; ZIP CRC and GLB/VRM structural checks passed; drop-in package staged; binary not committed to Git branch; Unity import and animation tests pending |
| Xzander #6973 anime character | Broadside; Vector Meldrew | VRM 0.x in GLB 2.0; 10,001 triangles; 54 Humanoid bones; 17 facial expressions; 3 materials; 4 embedded images; no animation clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC character candidate | User supplied 2026-12-26; ZIP CRC and GLB/VRM structural checks passed; drop-in package staged; binary not committed to Git branch; Unity import and animation tests pending |
| Humanoid movement clips | Adobe Mixamo | FBX animation clips | Adobe FAQ states royalty-free use in video games | In-place locomotion, jump, fall, landing, interaction | Not yet downloaded/imported |
| First-region environment | Proposed free Unity Asset Store packs; see FREE_ENVIRONMENT_SHORTLIST.md | Modular 3D environment assets | Depends on selected pack | The Drowned Observatory | Research only; no pack selected, downloaded, or imported yet |

## Source records

- Surya model page: https://broadside2037.com/vrchat-avatars/anime-sweatband-surya-1127
- Alloy model page: https://broadside2037.com/vrchat-avatars/anime-cyberpunk-helmet-alloy-5450
- Digital model page: https://broadside2037.com/vrchat-avatars/anime-blonde-hair-digital-3561
- Altered model page: https://broadside2037.com/vrchat-avatars/anime-cap-altered-3170
- Xzander model page: https://broadside2037.com/vrchat-avatars/anime-sweatband-xzander-6973
- CC0 1.0: https://creativecommons.org/publicdomain/zero/1.0/
- Mixamo FAQ: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html
- UniVRM releases: https://github.com/vrm-c/UniVRM/releases

## Import notes

All supplied Broadside characters use VRM 0.x. THE SHADE uses URP; route these models through the VRM 1.0 loader with VRM 0.x migration and the URP MToon10 material generator. Do not rely on the legacy VRM 0.x MToon shader in URP.

Runtime paths in the prepared drop-in package:

- `Assets/StreamingAssets/Characters/Alloy.vrm`
- `Assets/StreamingAssets/Characters/Digital.vrm`
- `Assets/StreamingAssets/Characters/Altered.vrm`
- `Assets/StreamingAssets/Characters/Xzander.vrm`

The current `VrmHeroRuntimeLoader` exposes an Inspector enum named `Selected Character` with four bundled options: Alloy, Digital, Altered, and Xzander. It resolves the StreamingAssets path internally and loads one configured VRM per player rig. Alloy is the default. The loader now allows a VRM to appear even before an Animator Controller is assigned; in that case the model remains in its imported rest pose, with movement animation and animation-event footsteps inactive until clips and a controller are supplied.

All four new files contain 54 mapped Humanoid bones, the required core humanoid bones, and skinned mesh primitives with joint/weight attributes. Each has 17 facial expression presets. None embeds animation clips. The Animator Controller must use separately sourced and retargeted Humanoid clips.

## Verification boundary

ZIP CRC, GLB 2.0 container, VRM 0.x extension, core Humanoid mapping, skin-joint/weight attributes, triangle counts, material/image counts, embedded animation count, and file SHA-256 were checked for the four new uploads. These are structural checks only. Unity Editor import, URP material appearance, skin deformation, animation retargeting, Play Mode, and Android StreamingAssets/device loading remain unverified.

The four binaries are included in a prepared project-path drop-in ZIP for this conversation; they are **not yet committed to this Git branch**. The updated runtime loader source is committed to this branch. Never mark them fully integrated or production-approved until Unity Editor and device checks pass.

Never add a model or animation clip without recording its source, author, format, license, and import status. Re-check license terms when changing distribution or use.
