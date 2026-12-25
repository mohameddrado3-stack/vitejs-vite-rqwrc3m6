# THE SHADE — Asset register

| Asset | Source / author | Format | License | Intended use | Status |
|---|---|---|---|---|---|
| Surya anime character | Broadside; created by Vector Meldrew and Matt Mason | VRM 0.x; 9,677 triangles; 17 facial expressions (publisher's figures) | CC0, per publisher | Primary hero visual candidate | Candidate only; binary not yet included or tested |
| Humanoid movement clips | Adobe Mixamo | FBX animation clips | Adobe FAQ states royalty-free use in video games | In-place locomotion, jump, fall, landing, interaction | Not yet downloaded/imported |

## Source records

- Surya model page: https://broadside2037.com/vrchat-avatars/anime-sweatband-surya-1127
- Mixamo FAQ: https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html
- UniVRM releases: https://github.com/vrm-c/UniVRM/releases

## Import notes

Surya is VRM 0.x. THE SHADE uses URP; route this model through the VRM 1.0 loader with VRM 0.x migration and the URP MToon10 material generator. Do not rely on the legacy VRM 0.x MToon shader in URP.

Expected runtime path:
Assets/StreamingAssets/Characters/Surya.vrm

Never add a model or animation clip without recording its source, author, format, license and import date. Re-check license terms when changing distribution or use.
