# MAKEWORK — Spatial Engineering & What If Lab

MAKEWORK is a Unity prototype for PICO VR. It lets users explore a mechanical gearbox, separate its components into an exploded view, change gear parameters, and observe the resulting speed/torque trade-off.

## Current prototype

- Procedurally generated 16-tooth and 28-tooth gear meshes.
- Exploded / assembled component layout.
- Animated gearbox rotation.
- Deterministic gear-ratio calculations:
  - Output RPM = Input RPM × (Driver teeth / Driven teeth)
  - Ideal output torque = Input torque × (Driven teeth / Driver teeth)
- World-space control panel.
- Keyboard fallback for editor testing.
- Basic XR controller shortcuts through Unity XR InputDevices.

This is an initial vertical slice, not a finished engineering simulator. The gear calculations are idealized and do not model friction, backlash, material stress, heat, or manufacturing tolerances.

## Open in Unity

1. Install Unity 2022.3 LTS (or a compatible newer LTS release).
2. Create a new **3D (Core)** project.
3. Copy the Assets/MAKEWORK folder from this repository into the new project's Assets folder.
4. Install **Unity UI (UGUI)** from Package Manager if it is not already present.
5. Open an empty scene and press Play. MakeworkBootstrap creates the demo environment at runtime.
6. For desktop testing:
   - E: explode / assemble
   - R: reassemble
   - Space: run / pause
   - Left / Right arrows: decrease / increase input gear teeth
   - Down / Up arrows: decrease / increase output gear teeth
7. For headset testing, configure the XR provider and PICO integration package for your exact headset and Unity version, then add the scene to Build Settings.

## PICO setup

This repository intentionally does not pin a PICO SDK version because the correct package depends on the target headset and supported Unity version. Import the official PICO Unity Integration SDK, enable its supported XR runtime/provider, configure Android as the build target, and test on the official PICO emulator or headset.

The prototype uses Unity XR InputDevices for basic controller shortcuts:
- Right controller primary button: explode / assemble
- Right controller secondary button: run / pause
- Left controller primary / secondary: decrease / increase input gear teeth

The current control panel is a world-space UGUI panel. Full tracked-controller ray interaction and hand tracking are planned next; they require the corresponding XR interaction/input setup for the selected PICO SDK.

## Roadmap

1. Add tracked-controller grabbing and direct component manipulation.
2. Add interactive parameter controls and side-by-side experiment comparison.
3. Add more mechanisms: pulley, lever, crank-slider, and bridge truss.
4. Add guided challenges and AI explanations grounded in each model's component metadata.
5. Add importable CAD / GLB models with authored component relationships.

## Repository layout

Assets/MAKEWORK/Scripts/
- MakeworkBootstrap.cs
- GearboxModel.cs
- GearboxSimulation.cs

## License

Prototype source is provided under the MIT License. See LICENSE.
