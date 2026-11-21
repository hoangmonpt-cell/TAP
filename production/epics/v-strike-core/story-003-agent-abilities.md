# Story 003: Agent Tactical Abilities (Smoke & Dash)

> **Epic**: v-strike-core
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic / Feel
> **Estimate**: M
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Core Mechanics 2)
**Systems**: Agent Abilities Framework
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [ ] **AC-1 (Smoke Deployment)**: Nhấn phím E phóng khối cầu khói (Smoke Sphere) đến vị trí mục tiêu hoặc cách người chơi 12m. Khối khói mở rộng đạt bán kính 4.5m trong 0.3s và duy trì tồn tại trong 12 giây trước khi tan biến.
- [ ] **AC-2 (Vision Raycast Blocking)**: Khối khói đóng vai trò vật cản quang học (Line of Sight Obstructor); bất kỳ tia quét tầm nhìn nào của Bot AI hoặc đường kiểm tra mục tiêu cắt ngang khối cầu khói đều bị ngắt kết quả (trả về false).
- [ ] **AC-3 (Tactical Dash)**: Nhấn phím Q kích hoạt gia tốc đột ngột (Dash) đẩy người chơi theo hướng di chuyển hiện tại với vận tốc 24 m/s trong thời gian 0.22s, sau đó đưa người chơi trở lại vận tốc bình thường một cách mượt mà.
- [ ] **AC-4 (Cooldowns & Charges)**: Kỹ năng Khói hồi chiêu sau 14 giây; Kỹ năng Lướt hồi chiêu sau 8 giây (hoặc nạp lại khi hạ gục 2 kẻ địch).

## Implementation Notes

- Xây dựng `AbilityManager.cs`, `SmokeSphere.cs` (có Trigger Collider gắn layer `VisionBlocker`) và `DashAbility.cs`.
- Thêm hiệu ứng âm thanh rít gió (whoosh) khi lướt và tiếng bung khói trầm (smoke expand rumble).

## Files

- `Assets/Scripts/Abilities/AbilityManager.cs`
- `Assets/Scripts/Abilities/SmokeSphere.cs`
- `Assets/Scripts/Abilities/DashAbility.cs`
- `Assets/Tests/PlayMode/AbilitiesBehaviorTests.cs`
