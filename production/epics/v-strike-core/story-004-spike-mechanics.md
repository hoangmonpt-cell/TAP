# Story 004: Spike Plant & Defusal Round Lifecycle

> **Epic**: v-strike-core
> **Status**: Complete
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: M
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Core Mechanics 3)
**Systems**: Spike & Round Lifecycle Manager
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [x] **AC-1 (Plant Mechanics)**: Người chơi hoặc bot thuộc phe Tấn công đứng trong phạm vi chỉ định của Site A hoặc Site B, giữ phím F trong 4.0 giây liên tục để cắm Spike thành công xuống mặt sàn.
- [x] **AC-2 (Countdown Alarm)**: Khi Spike đã đặt, đếm ngược 45.0 giây kích nổ. Tiếng bíp cảnh báo (Beep sound) phát ra với chu kỳ tăng dần theo thời gian (1.5s/beep khi còn >10s, 4.0 beep/s khi còn <10s).
- [x] **AC-3 (Defusal Mechanics)**: Người chơi hoặc bot thuộc phe Phòng thủ đứng gần Spike (< 3.5m), giữ phím F trong 7.0 giây để gỡ bom thành công. Có mốc checkpoint an toàn 50% (3.5s) lưu tiến độ nếu bị ngắt quãng.
- [x] **AC-4 (Round Win/Loss State)**:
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

## Completion Notes
- Triển khai `PlantZone.cs` với kiểm tra phạm vi bounding box hoặc bán kính `_radius` cho Site A / Site B.
- Triển khai `SpikeController.cs` kiểm soát quá trình đặt bom (4.0s), đếm ngược phát tiếng bíp (45.0s, tần số dồn dập dưới 10s), và tiến trình gỡ bom (7.0s kèm mốc lưu 3.5s).
- Triển khai `RoundManager.cs` điều phối pha mua sắm (BuyPhase), pha chiến đấu (ActionPhase), đếm số lượng người chơi hai phe và xác định phe thắng.
- Bổ sung `SpikeLifecycleTests.cs` kiểm chứng hoàn tất plant trong 4s, giữ mốc defuse 50%, và điều kiện thắng/thua.
