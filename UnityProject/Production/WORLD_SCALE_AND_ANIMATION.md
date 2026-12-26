# THE SHADE — World scale, camera and animation standards

## World measurement

Use 1 Unity unit = 1 metre consistently. Model, rig, collider, camera, light, and puzzle measurements must share this scale.

| Element | Target measurement |
|---|---:|
| Hero height | 1.80 m |
| CharacterController radius | 0.32 m |
| CharacterController centre | 0.90 m above root |
| Typical doorway | 2.35–2.50 m high |
| Main corridor width | 2.8–3.6 m |
| Stair riser / tread | 0.16–0.18 m / 0.28–0.32 m |
| Modular architecture | 2 m / 4 m / 8 m modules |
| Third-person camera distance | 4.7 m baseline |
| Camera target height | 1.45 m |
| Default camera pitch | 13 degrees |

Do not scale the hero to fit a doorway after the fact. Match the environment to the agreed human scale and verify navigation clearances with the actual rig and controller.

## Movement envelope

The initial controller values are tuning starting points:

| Movement | Target speed |
|---|---:|
| Careful walk | 2.35 m/s |
| Run | 4.40 m/s |
| Sprint | 6.00 m/s |
| Jump height | 1.10 m |
| Gravity | -24 m/s² |
| Turning | Up to 720 degrees/second |

Tune these against animation stride length and actual collision tests. A high numerical speed with a slow walk cycle looks wrong. Use in-place animation clips and let the controller own horizontal movement until root motion is deliberately reviewed.

## Animation graph contract

The imported Animator Controller should expose these parameters:
- MoveSpeed — normalized locomotion blend.
- MoveAmount — input magnitude for directional blend.
- Grounded — ground contact state.
- VerticalSpeed — vertical velocity for jump/fall transitions.
- Sprint — sprint state.
- Jump — one-shot jump trigger.
- Land — landing trigger.

Required graph: idle, walk, run, sprint, jump start, jump loop/fall, landing, turn-in-place, interaction, and locomotion recovery. Use blend trees and short transition times; avoid hard cuts between idle, start, stop and directional changes.

Add footstep animation events to the actual foot-contact frames. Do not time footsteps from a fixed Update loop: cadence must follow the authored animation speed.

## Camera and Android touch

- Camera orbit is independent from the movement joystick.
- Left side of the touch HUD owns movement; a separate right-side drag region owns camera look.
- Jump and interact buttons must not consume camera drag input.
- Keep the hero inside a readable third-person frame and preserve enough view ahead to read platform edges and shadow puzzle shapes.
- Camera collision must prevent clipping through walls and pillars. Test narrow doorways, corners, stairs, and low ceilings.
- The UI must respect Android safe areas and adapt only to the final game orientation decision.

## Shadow puzzle scale and validation

Shadow receivers use a BoxCollider as a sample surface. The top face is evaluated on a grid; each sample casts a physics ray toward the same light that renders the visible shadow. The raycast layer mask must include intended shadow casters and exclude the receiver surface itself.

Before tuning puzzle thresholds:
1. Match the receiver surface, light angle, caster layers, and shadow settings.
2. Test a clear-light baseline, partial overlap, full overlap, and a caster behind the receiver.
3. Check directional and point-light behaviour separately.
4. Tune sample grid and coverage threshold on a physical Android device.
5. Compare sensor state against the visible shadow around geometry edges and at grazing angles.

The sensor is a geometric gameplay approximation, not a pixel-perfect GPU shadow-map readback. Transparent or alpha-cutout casters need a separate verification pass.
