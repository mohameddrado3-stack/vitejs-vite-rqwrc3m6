# THE SHADE character StreamingAssets

Copy these four supplied VRM files into this directory:

- Alloy.vrm — Alloy #5450, the Warden (player)
- Digital.vrm — Digital #3561, the Archivist (NPC)
- Altered.vrm — Altered #3170, the Cartographer (NPC)
- Xzander.vrm — Xzander #6973, the Sentinel (NPC)

The Drowned Observatory builder expects all four at these exact relative paths. It loads Alloy as the player and creates three separate NPC anchors for the other models. Missing optional NPC files produce warnings and do not block the player or region from running.

All four supplied ZIP archives passed CRC integrity checks. Their extracted VRM files passed GLB 2.0 / VRM 0.x structure checks, core Humanoid mappings and skin-joint/weight checks. Each has 54 Humanoid bones and 17 facial expression presets. None includes animation clips.

The user-provided archive READMEs and embedded VRM metadata identify these models as CC0 1.0. Source pages and exact SHA-256 values are recorded in CharacterCatalog.json in the prepared project-path bundle.

THE SHADE uses UniVRM v0.131.4 and URP. Runtime loading migrates VRM 0.x through the VRM 1.0 path and uses UrpVrm10MaterialDescriptorGenerator. The models should be imported and tested in Unity 6.7 before production acceptance.

Without a Humanoid Animator Controller, the player model remains in its imported rest pose, but CharacterController movement and distance-based footstep feedback still work. NPCs remain in their rest poses with blink expressions and proximity dialogue. For full animation, import real Humanoid clips and run **THE SHADE → Character → Build Runtime VRM Animator Controller**.

Important verification boundary: these binaries are prepared in a project-path ZIP for this conversation and are not committed to this Git branch. Unity Editor import, URP material appearance, deformation, retargeted motion, Play Mode and Android device loading have not been verified.
