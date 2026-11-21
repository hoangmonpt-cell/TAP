# Story 006: Tactical HUD, Reticle & Hit-Marker Feedback

> **Epic**: v-strike-core
> **Status**: Complete
> **Layer**: Presentation
> **Type**: UI
> **Estimate**: S
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Pillar 2: Crystal Clarity)
**Systems**: Tactical HUD & Hit-Feedback UI, Match Scoreboard & Result Screen
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [x] **AC-1 (Dynamic Crosshair)**: Tâm ngắm 4 cạnh tự động co hẹp khi đứng yên (pinpoint precision) và giãn rộng ra tương ứng với độ phân tán đạn khi người chơi di chuyển hoặc bắn liên tục.
- [x] **AC-2 (Hit-Marker & Headshot Chime)**: Khi bắn trúng mục tiêu, hiển thị chữ thập 'X' tức thì trong 0.15s:
  - Màu Đỏ/Trắng: Trúng thân/chân (kèm tiếng tick đanh gọn).
  - Màu Vàng kim: Trúng đầu Headshot (kèm tiếng chuông ding trong trẻo).
- [x] **AC-3 (Vital Status Display)**: Hiển thị thanh máu (Health: 0 - 100), thanh giáp (Armor: 0 - 50), số lượng đạn (Mag/Reserve: 25/75) và thanh tiến trình thay đạn.
- [x] **AC-4 (Ability & Objective HUD)**: Hiển thị biểu tượng chiêu [E] Smoke và [Q] Dash kèm đồng hồ đếm ngược hồi chiêu; hiển thị thanh tiến trình Giữ [F] khi đặt hoặc gỡ Spike; thanh đồng hồ thời gian hiệp đấu và bảng thông báo hạ gục (Killfeed).

## Implementation Notes

- Xây dựng UI bằng Unity uGUI Canvas / TextMeshPro.
- Đảm bảo độ tương phản cao, phông chữ rõ ràng đạt chuẩn dễ đọc trên độ phân giải 1080p.

## Files

- `Assets/Scripts/UI/TacticalHUDController.cs`
- `Assets/Scripts/UI/CrosshairDynamic.cs`
- `Assets/Scripts/UI/HitMarkerUI.cs`
- `Assets/Tests/EditMode/TacticalHUDTests.cs`

## Completion Notes
- Triển khai `CrosshairDynamic.cs` co giãn động dựa theo độ lệch góc tán xạ của súng.
- Triển khai `HitMarkerUI.cs` hiển thị phản hồi X trong 0.15s với màu trắng/đỏ cho bắn thân và màu vàng kim (Gold) cùng âm thanh chime cho Headshot.
- Triển khai `TacticalHUDController.cs` kết nối thanh máu, giáp, số đạn trong băng, tiến trình nạp đạn, biểu tượng kỹ năng và đếm ngược đặt/gỡ Spike.
- Bổ sung `TacticalHUDTests.cs` kiểm chứng khoảng cách tâm ngắm và màu sắc chỉ báo Headshot.
