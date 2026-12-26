# THE SHADE — Asset register

| Asset | Source / author | Format | License | Intended use | Status |
|---|---|---|---|---|---|
| Surya #1127 anime character | Broadside; created by Matt Mason and Vector Meldrew, character design/3D by Vector Meldrew | VRM 0.x in GLB 2.0; 9,677 triangles; 54 Humanoid bones; 17 facial expressions; no embedded animation clips | CC0 1.0, stated in supplied archive README and embedded VRM metadata | Primary hero visual candidate | User supplied; file integrity and static metadata inspected; drop-in package prepared; binary not yet committed to repository; Unity import/render/deformation/Android tests pending |
| Humanoid movement clips | Adobe Mixamo | FBX animation clips | Adobe FAQ states royalty-free use in video games | In-place locomotion, jump, fall, landing, interaction | Not yet downloaded/imported |

## Source records

- Surya model page: https://broadside2037.com/vrchat-avatars/anime-sweatband-surya-1127
- Surya license: https://creativecommons.org/publicdomain/zero/1.0/
- Mixamo FAQ: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html
- UniVRM releases: https://github.com/vrm-c/UniVRM/releases

## Import notes

Surya is VRM 0.x. THE SHADE uses URP; route this model through the VRM 1.0 loader with VRM 0.x migration and the URP MToon10 material generator. Do not rely on the legacy VRM 0.x MToon shader in URP.

Expected runtime path:

`Assets/StreamingAssets/Characters/Surya.vrm`

The supplied file has 3 materials and 4 embedded images. No animation clips are embedded, so the Animator Controller must use separately sourced and retargeted Humanoid clips. Inspect shoulders, hips, knees, elbows, wrists, foot contacts, MToon appearance, and Android StreamingAssets loading before acceptance.

Never add a model or animation clip without recording its source, author, format, license, and import status. Re-check license terms when changing distribution or use.
