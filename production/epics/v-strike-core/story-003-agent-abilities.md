# Story-003: Agent Tactical Abilities (Smoke & Dash)

**Epic**: V-Strike Core (`production/epics/v-strike-core/EPIC.md`)  
**Status**: Complete  
**Estimate**: 3 points  
**Dependencies**: STORY-001 (Locomotion)  

---

## User Story
**As a** player controlling a tactical agent,  
**I want** signature tactical abilities (LOS-blocking Smoke Sphere and quick directional Dash),  
**So that** I can manipulate map sightlines and reposition reactively during gunfights.

---

## Acceptance Criteria
- [x] **AC-1 (Smoke Deployment & Sphere)**: Deployable smoke sphere with exact 4.5m radius that expands smoothly and persists for 12.0 seconds.
- [x] **AC-2 (Vision Obscuration)**: Mathematical raycast LOS query `SmokeSphere.IsLineOfSightBlocked(start, end)` returns `true` when passing through the active smoke perimeter.
- [x] **AC-3 (Dash Burst Locomotion)**: Dash ability triggers a horizontal impulse burst of 24 m/s over 0.22 seconds in current movement vector.
- [x] **AC-4 (Cooldown & Recharge)**: Dash cooldown of 8.0s or instant recharge on scoring 2 kills.
- [x] **AC-5 (Unit Tests)**: EditMode tests verify LOS ray intersection math and 2-kill cooldown reset logic.

---

## Technical Notes & Implementation Files
- `Assets/Scripts/Abilities/SmokeSphere.cs`: Manages 4.5m sphere lifetime (12s duration), expansion animation, and segment-sphere intersection LOS queries.
- `Assets/Scripts/Abilities/DashAbility.cs`: Applies directional impulse burst to `PlayerMovement`, tracks 8s cooldown and 2-kill reset counter.
- `Assets/Scripts/Abilities/AbilityManager.cs`: Handles player inputs (E for smoke, Q for dash) and dispatches ability events.
- `Assets/Tests/EditMode/AbilitiesBehaviorTests.cs`: Validates LOS obstruction math and recharge mechanics.

---

## Completion Notes
- Implemented `SmokeSphere.cs`, `DashAbility.cs`, and `AbilityManager.cs` under `VStrike.Abilities` namespace.
- Added EditMode tests in `AbilitiesBehaviorTests.cs` covering sphere LOS interception and two-kill reset logic.
- Fully wired into assembly definitions `VStrike.Core.asmdef` and `VStrike.Tests.asmdef`.
