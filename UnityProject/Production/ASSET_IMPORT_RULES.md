# THE SHADE — Asset import and quality rules

## Source and ownership
- Use original assets or assets whose license explicitly permits commercial game distribution and modification.
- Keep each downloaded asset's source URL, license, author, and import date in the asset register.
- Never include ripped game files, extracted MU assets, unlicensed music, or models with unclear redistribution rights.
- Keep editable source files outside the runtime build when possible; ship only optimized runtime assets.

## Models
- Apply real-world scale before export: 1 Blender unit = 1 metre.
- Use clean topology and named material slots. Separate moving parts only when they need independent animation.
- Use meaningful collision meshes rather than the render mesh for complex static props.
- Set humanoid characters to Humanoid rig only after checking bone mapping and deformation at shoulders, hips, elbows, knees, and wrists.
- Set LOD0/LOD1/LOD2 for hero props and environment objects according to screen size; do not duplicate full-detail meshes at every distance.

## Textures and materials
- Prefer packed ORM masks where the material workflow supports it.
- Use consistent PBR maps: base colour, normal, metallic/smoothness or packed masks, and ambient occlusion only when it adds value.
- Hero character: begin with 2K maps. Large landmarks: 1K–2K depending on screen coverage. Repeated small props should share atlases or trim sheets.
- Set texture max size per asset role. Avoid 4K textures on tiny screen-space objects.
- Test Android texture compression with the real device GPU; retain a compatible fallback for the minimum supported devices.
- Do not use expensive transparent materials for ordinary stone, metal, cloth, or opaque environmental surfaces.

## Animation
- Keep locomotion clips in-place for the first controller integration.
- Use consistent frame rates and root orientation across clips.
- Include transition poses and foot contact timing; remove foot sliding before calling the set production-ready.
- Animation events must be placed on actual contact frames for footsteps and contextual interactions.

## Scene and performance
- Use baked lighting for static environment geometry where practical; preserve the key dynamic shadow casters required by puzzles.
- Use LOD groups, occlusion culling where supported, GPU instancing for repeated materials/meshes, and sensible draw-call batching.
- Keep collision meshes and puzzle raycast layers separate from decorative render-only objects.
- Avoid per-frame allocations in gameplay and shadow sampling code.
- Every new asset batch must be checked on the weakest target Android device before raising global quality settings.
