# Technical Preferences

<!-- project.yaml at the repo root is the machine-readable source of truth for
     engine, specialists, naming, performance, platform, and testing.framework.
     This file is the human-readable LEGACY FALLBACK: agents and skills resolve
     each key from project.yaml first and fall back here only when the
     project.yaml key is absent. /setup-engine dual-writes both.
     Forbidden patterns and allowed libraries are NOT migrated — they live only
     in this file. Populated by /setup-engine; updated as decisions are made. -->

## Engine & Language

- **Engine**: Unity 6000.6.4f1 (Unity 6.0 LTS)
- **Language**: C# (.NET Standard 2.1 / .NET 8)
- **Rendering**: URP (Universal Render Pipeline)
- **Physics**: PhysX 3D

## Input & Platform

<!-- Written by /setup-engine. Read by /ux-design, /ux-review, /test-setup, /team-ui, and /dev-story -->
<!-- to scope interaction specs, test helpers, and implementation to the correct input methods. -->

- **Target Platforms**: PC (Windows 64-bit)
- **Input Methods**: Keyboard/Mouse
- **Primary Input**: Keyboard/Mouse
- **Gamepad Support**: Partial
- **Touch Support**: None
- **Platform Notes**: Standard PC tactical shooter with raw mouse input, Pointer Lock, high-precision crosshair aiming

## Naming Conventions

- **Classes**: PascalCase (e.g., `PlayerController`, `WeaponModel`)
- **Public fields/properties**: PascalCase (e.g., `MoveSpeed`, `CurrentHealth`)
- **Private fields**: _camelCase (e.g., `_moveSpeed`, `_recoilPitch`)
- **Methods**: PascalCase (e.g., `TakeDamage()`, `DeploySmoke()`)
- **Signals/Events**: PascalCase `On<Event>` (e.g., `OnSpikePlanted`, `OnRoundEnded`)
- **Files**: PascalCase matching class (e.g., `PlayerController.cs`)
- **Scenes/Prefabs**: PascalCase (e.g., `MainArena.unity`, `Spike.prefab`)
- **Constants**: SCREAMING_SNAKE

## Performance Budgets

- **Target Framerate**: 60 FPS
- **Frame Budget**: 16.6ms
- **Draw Calls**: < 500 batches
- **Memory Ceiling**: 2 GB

## Testing

- **Framework**: Unity Test Framework (UTF / NUnit)
- **Minimum Coverage**: 75%
- **Required Tests**: Gunplay spread math, movement controller, spike plant/defuse timers, bot sight raycasting

## Forbidden Patterns

<!-- Add patterns that should never appear in this project's codebase -->
- No `FindObjectsOfType` in `Update()` loops.
- No direct string literals for scene/layer names; use type-safe enums or static constants.
- No unhandled null references or missing collider checks.

## Allowed Libraries / Addons

<!-- Add approved third-party dependencies here -->
- Unity Universal Render Pipeline (URP)
- Unity Input System (com.unity.inputsystem)
- Unity AI Navigation (com.unity.ai.navigation)
- Unity Test Framework (com.unity.test-framework)
- TextMeshPro (com.unity.textmeshpro)
