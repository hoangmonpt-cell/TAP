# Story 001: First-Person Camera & Locomotion Controller

> **Epic**: v-strike-core
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic / Feel
> **Estimate**: M
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Core Mechanics 1 & 2)
**Systems**: Input & First-Person Camera, Player Locomotion & Physics
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [ ] **AC-1 (Camera & Aiming)**: Chuột điều khiển góc nhìn thứ nhất (Pitch/Yaw), hỗ trợ khóa con trỏ chuột (Cursor Lock), mượt mà không bị gia tốc ảo (raw input), góc Pitch bị giới hạn từ -85° đến +85°.
- [ ] **AC-2 (Movement Modes)**: Người chơi di chuyển WASD với 3 trạng thái vận tốc rõ rệt: Chạy thường (Running: 7.0 m/s), Đi bộ chậm khi giữ Shift (Walking: 3.8 m/s), và Nhảy (Jump force 5.5 m/s).
- [ ] **AC-3 (Velocity State Export)**: Hệ thống cung cấp API `CurrentVelocityState` (Idle, Walking, Running, Airborne) và `CurrentHorizontalSpeed` để hệ thống vũ khí tính toán độ tán xạ đạn tức thời.
- [ ] **AC-4 (Collision & Grounding)**: Xử lý va chạm mượt mà với tường, bậc thang và địa hình (CharacterController hoặc Kinematic Rigidbody), không bị kẹt góc khi trượt dọc bề mặt.

## Implementation Notes

- Sử dụng `CharacterController` hoặc Rigidbody tùy chỉnh kết hợp Unity New Input System.
- Tách biệt logic di chuyển (`PlayerMovement.cs`) và điều khiển góc nhìn (`FPSCamera.cs`).
- Hỗ trợ hàm `AddRecoilPitch(float recoil)` để hệ thống súng có thể tác động trực tiếp độ nảy của camera.

## Files

- `Assets/Scripts/Player/FPSCamera.cs`
- `Assets/Scripts/Player/PlayerMovement.cs`
- `Assets/Scripts/Player/PlayerInputHandler.cs`
- `Assets/Scripts/Player/VelocityState.cs`
- `Assets/Tests/PlayMode/PlayerLocomotionTests.cs`
