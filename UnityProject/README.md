# THE SHADE — Unity production foundation

This is the beginning of the Unity migration. It is deliberately separate from the legacy Babylon.js prototype at the repository root.

## Editor

Unity **6000.7.0f1 (6.7 LTS)** with **URP 17.7.0**. Android Build Support, Android SDK/NDK and OpenJDK must be installed through Unity Hub.

## Included in this foundation

- Third-person movement with acceleration, deceleration, turn smoothing, walk/run/sprint, jump, and Animator parameter bridge.
- Touch joystick, touch camera-look surface, jump/interact buttons, keyboard and gamepad input routing.
- Orbit camera with collision handling, smoothing, adjustable distance, and camera-relative movement.
- Geometry-based shadow sensing on real colliders, plus a sequence controller for puzzle receivers.
- Additive scene chunk streaming for a larger traversable world.
- Low / Balanced / High URP quality profiles.
- Local save data with guarded file operations.
- Animation-event footstep audio hook.

## Not included yet

This is not a finished game or a verified Unity build. There is no authored character model, rig, animation set, environment kit, final materials, sound library, scene composition, or Android APK in this commit. The scripts require Inspector wiring and authored assets inside Unity Editor before a playable scene exists.

Do not use generated primitives as a substitute for final art. The first playable slice must use a properly rigged character and a designed environment kit. See the Production documents for scale and content budgeting.
