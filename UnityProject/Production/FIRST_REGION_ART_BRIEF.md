# THE SHADE — First Region Art Brief

## Goal

Create one compact but visually rich first region that proves the complete art and gameplay pipeline. The target is third-person dark-fantasy presentation: strong silhouette, readable navigation, authored stonework, high-quality materials, controlled fog, and a light/shadow puzzle that only works when the actual world geometry casts the correct shadow.

This is a visual-quality reference to large mobile action RPGs. Do not copy MU: Dark Awakening characters, meshes, maps, icons, interface, music, or textures.

## Environment identity

**Working region name:** The Drowned Observatory.

A ruined astronomical sanctuary built around a tall central gnomon and an ancient circular instrument. The player enters through a broken causeway, explores an open courtyard, manipulates a controllable light source, aligns cast shadows over several marked receiving surfaces, then opens the sealed observatory gate.

The region must read as one designed place, not a collection of unrelated props.

## Blockout dimensions

Use metres consistently.

| Area | Approximate footprint | Purpose |
|---|---:|---|
| Entry causeway | 8 × 22 m | Establish horizon, scale and first view |
| Main courtyard | 32 × 28 m | Main exploration and shadow puzzle space |
| Observatory platform | 12 × 10 m | Main puzzle landmark |
| Side cloister | 7 × 18 m | Optional route and environmental story |
| Exit gate apron | 10 × 8 m | Puzzle completion and reward view |

The blockout may change after traversal tests. Keep the central landmark visible from the entrance and make the exit readable without placing the two gates in the same flat plane.

## Hero assets

1. Original player character with full Humanoid rig.
2. One detailed central gnomon/astronomical mechanism with independently movable parts.
3. One sealed observatory gate with opening animation.
4. One movable light-control object with clear interaction feedback.
5. Three receiving plinths with distinct engraved shadow patterns.
6. One large broken arch that frames the first camera composition.

## Modular environment kit

Create named, grid-aligned modules:
- Straight wall: 2 m and 4 m lengths.
- Wall corner: 90 degrees, inner and outer.
- Arch opening: 2.5 m and 3.0 m clear heights.
- Column shaft, capital, base and damaged variants.
- Stair flights with 0.16–0.18 m risers and 0.28–0.32 m treads.
- Floor slabs, edge pieces, bridge pieces and parapets.
- Gate frame, lintel and decorative trims.
- Rock clusters and broken masonry.
- Secondary observatory machinery and non-interactive environmental props.

Do not model every wall as one giant mesh. Modular pieces need consistent pivots, dimensions, texel density and collision strategy.

## Material library

Create a small shared PBR material family:
- Weathered dark limestone.
- Wet stone with controlled roughness variation.
- Oxidized bronze.
- Aged iron.
- Pale engraved inlay.
- Dark glass/crystal for the light-control object.
- Dust, moss and mineral deposits as decals or masked material layers.

Base colour should remain readable under both the cool ambient fill and the warm puzzle light. Avoid using emissive colour as a substitute for actual lighting.

## Camera composition

- Entry view: show the courtyard depth, central landmark and gate silhouette.
- Exploration view: keep the horizon and path edges readable while the player occupies roughly the lower central third.
- Puzzle view: allow the player to inspect receiver surfaces and caster silhouettes without forcing the camera into the ceiling.
- Interaction view: briefly tighten framing on the light-control mechanism, then return smoothly to the exploration distance.
- Keep the camera collision-tested around arch pillars, stair edges and low ceilings.

## Lighting direction

- One primary directional key light that drives both visible shadows and puzzle sensing.
- Cool, low-intensity ambient fill to preserve form in shadowed areas.
- Warm accent lights near the receivers and gate.
- Light fog that increases depth separation but does not hide the puzzle silhouette.
- Keep the gnomon and required casters inside the effective real-time shadow distance.
- Do not bake the movable puzzle caster's shadow into the lightmap.

## Required animation and event hooks

- Player idle variations, walk, run, sprint, start, stop and turn-in-place.
- Jump start, airborne loop and landing.
- Light-control interaction start, hold, release and recovery.
- Gnomon rotation with a short ease-in/ease-out motion.
- Receiver activation: restrained light response and a short sound cue.
- Gate opening with anticipation, movement, settle and final lock.

## Quality acceptance criteria

The first region is not accepted until:
- Character deformation is checked at shoulders, hips, knees, elbows and wrists.
- Footsteps land on animation contact frames without visible sliding.
- No major prop floats, intersects the floor, or has inconsistent scale.
- Camera never clips through the key architecture in the normal play route.
- The visible shadow and shadow sensor agree on clear, partial and full coverage tests.
- The environment remains legible at Low, Balanced and High profiles.
- All texture, model and audio imports are included in the asset audit and have a recorded source/license.
