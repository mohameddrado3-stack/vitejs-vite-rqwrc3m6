# THE SHADE — Asset register

This register tracks the source, license, intended use, and actual integration state of project assets. A researched or selected asset is not considered imported, integrated, or approved until its files have been inspected in Unity.

| Asset | Source / author | Format | License | Intended use | Status |
|---|---|---|---|---|---|
| Alloy #5450 | Broadside; Vector Meldrew | VRM 0.x / GLB 2.0; 11,739 triangles; 54 Humanoid bones; 17 expressions; 3 materials; 4 images; no clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Default hero candidate | Supplied 2026-12-26; archive CRC and structural checks passed; binary is staged in a prepared drop-in ZIP, not committed to this branch; Unity import/render tests pending |
| Digital #3561 | Broadside; Vector Meldrew | VRM 0.x / GLB 2.0; 10,162 triangles; 54 Humanoid bones; 17 expressions; 2 materials; 4 images; no clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC candidate | Supplied 2026-12-26; archive CRC and structural checks passed; binary is staged in a prepared drop-in ZIP, not committed to this branch; Unity import/render tests pending |
| Altered #3170 | Broadside; Vector Meldrew | VRM 0.x / GLB 2.0; 9,793 triangles; 54 Humanoid bones; 17 expressions; 3 materials; 4 images; no clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC candidate | Supplied 2026-12-26; archive CRC and structural checks passed; binary is staged in a prepared drop-in ZIP, not committed to this branch; Unity import/render tests pending |
| Xzander #6973 | Broadside; Vector Meldrew | VRM 0.x / GLB 2.0; 10,001 triangles; 54 Humanoid bones; 17 expressions; 3 materials; 4 images; no clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Alternate playable/NPC candidate | Supplied 2026-12-26; archive CRC and structural checks passed; binary is staged in a prepared drop-in ZIP, not committed to this branch; Unity import/render tests pending |
| Humanoid movement clips | Candidate source: Adobe Mixamo | Humanoid FBX animation clips | Must be checked against current Adobe terms for each acquired asset | Idle, walk, run, sprint, jump, fall, landing, interaction | Not downloaded or imported; no animation clips are currently committed |
| First-region environment: Altar Ruins Free | Underhill Labz via Unity Asset Store | Unity asset package; store listing describes 37 models and demo scenes | Standard Unity Asset Store EULA; not CC0; do not redistribute as a standalone source pack | Architectural base for The Drowned Observatory | Selected by the user 2026-12-26; 1.1 GB store listing; not downloaded/imported; URP 17.7 compatibility must be verified from the actual package |
| Game-specific observatory mechanism, receivers, gate and set dressing | To be authored for THE SHADE | Unity meshes, prefabs, materials, animation and scripts | Project-owned or individually licensed assets | Complete the Drowned Observatory puzzle region | Design brief exists; no authored scene or final art assets are committed |
| Audio library | To be sourced/created | Compressed game audio | To be recorded per asset | Ambience, music, movement and puzzle feedback | Not integrated; no production audio library committed |

## Source records

- Alloy: https://broadside2037.com/vrchat-avatars/anime-cyberpunk-helmet-alloy-5450
- Digital: https://broadside2037.com/vrchat-avatars/anime-blonde-hair-digital-3561
- Altered: https://broadside2037.com/vrchat-avatars/anime-cap-altered-3170
- Xzander: https://broadside2037.com/vrchat-avatars/anime-sweatband-xzander-6973
- CC0 1.0: https://creativecommons.org/publicdomain/zero/1.0/
- Adobe Mixamo FAQ: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html
- UniVRM releases: https://github.com/vrm-c/UniVRM/releases
- User-selected Altar Ruins Free: https://assetstore.unity.com/packages/3d/environments/fantasy/altar-ruins-free-109065

## Character import notes

All four supplied Broadside characters use VRM 0.x. THE SHADE uses URP; the runtime loader migrates VRM 0.x through the VRM 1.0 loading path and uses `UrpVrm10MaterialDescriptorGenerator`. Do not rely on the legacy VRM 0.x MToon shader in URP.

Runtime StreamingAssets paths expected by `VrmHeroRuntimeLoader`:

- `Assets/StreamingAssets/Characters/Alloy.vrm`
- `Assets/StreamingAssets/Characters/Digital.vrm`
- `Assets/StreamingAssets/Characters/Altered.vrm`
- `Assets/StreamingAssets/Characters/Xzander.vrm`

The Inspector dropdown contains exactly these four options and defaults to Alloy. None contains animation clips. The controller and clips must be imported separately.

## Environment import notes

Altar Ruins Free is the user's selected pack. The Unity Asset Store listing describes a 1.1 GB package, version 2.0, 37 models, three mesh variants, demo scenes, and 4K material maps. It uses the Standard Unity Asset Store EULA and must not be redistributed as a standalone archive.

The package is not present in this branch or workspace. Import and URP compatibility are therefore unverified. See `FREE_ENVIRONMENT_SHORTLIST.md` for the inspection and optimization gate. Do not replace this selection with another environment without the user's approval.

## Verification boundary

The four character ZIP CRCs, GLB 2.0 / VRM 0.x structure, core Humanoid mappings, skin-joint/weight attributes, triangle counts, material/image counts, and absence of animation clips were structurally checked. These checks do not prove Unity Editor import, URP material appearance, skin deformation, Animator retargeting, Play Mode behavior, or Android device loading.

Never mark an asset integrated or production-approved until the actual files have passed the appropriate Unity and device checks.
