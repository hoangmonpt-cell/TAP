# Story 004: Spike Plant & Defusal Round Lifecycle

> **Epic**: v-strike-core
> **Status**: Ready
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Core Mechanics 3)
**Systems**: Spike & Round Lifecycle Manager
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [ ] **AC-1 (Plant Mechanics)**: Người chơi hoặc bot thuộc phe Tấn công đứng trong phạm vi chỉ định của Site A hoặc Site B, giữ phím F trong 4.0 giây liên tục để cắm Spike thành công xuống mặt sàn.
- [ ] **AC-2 (Countdown Alarm)**: Khi Spike đã đặt, đếm ngược 45.0 giây kích nổ. Tiếng bíp cảnh báo (Beep sound) phát ra với chu kỳ tăng dần theo thời gian (1.5s/beep khi còn >10s, 4.0 beep/s khi còn <10s).
- [ ] **AC-3 (Defusal Mechanics)**: Người chơi hoặc bot thuộc phe Phòng thủ đứng gần Spike (< 3.5m), giữ phím F trong 7.0 giây để gỡ bom thành công. Có mốc checkpoint an toàn 50% (3.5s) lưu tiến độ nếu bị ngắt quãng.
- [ ] **AC-4 (Round Win/Loss State)**:
  - Phe Phòng thủ thắng: Diệt sạch kẻ địch trước khi bom đặt HOẶC gỡ thành công Spike.
  - Phe Tấn công thắng: Diệt sạch phe phòng thủ HOẶC bảo vệ Spike nổ thành công.

## Implementation Notes

- Xây dựng `SpikeController.cs`, `PlantZone.cs` và `RoundManager.cs`.
- Hỗ trợ sự kiện `OnRoundStarted`, `OnSpikePlanted(Site site)`, `OnSpikeDefused`, `OnRoundEnded(Team winner)`.

## Files

- `Assets/Scripts/Round/SpikeController.cs`
- `Assets/Scripts/Round/PlantZone.cs`
- `Assets/Scripts/Round/RoundManager.cs`
- `Assets/Tests/EditMode/SpikeLifecycleTests.cs`
