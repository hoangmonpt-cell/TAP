# Story 005: Tactical AI Bot Navigation & Perception

> **Epic**: v-strike-core
> **Status**: Ready
> **Layer**: Feature
> **Type**: Logic
> **Estimate**: L
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Core Mechanics 4)
**Systems**: Behavior Tree AI Navigation & Perception
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [ ] **AC-1 (NavMesh Locomotion)**: Bot sử dụng `NavMeshAgent` di chuyển tuần tra qua các điểm chốt (Waypoints), di chuyển về Site A hoặc Site B để đặt bom (khi tấn công) hoặc kiểm soát cứ điểm (khi phòng thủ).
- [ ] **AC-2 (Vision Cone & Smoke Raycast)**: Bot sở hữu nón quan sát 110° với tầm xa 35m. Khi mục tiêu lọt vào nón quan sát, bot bắn tia Raycast kiểm tra vật cản. Nếu tia quét chạm tường hoặc khối cầu khói (Smoke layer), bot không nhìn thấy mục tiêu.
- [ ] **AC-3 (Humanized Reaction & Gunplay)**: Khi phát hiện mục tiêu, bot dừng bước (không vừa chạy vừa bắn), có độ trễ phản xạ ngắm (Reaction delay: 0.30 - 0.45s ngẫu nhiên), nhấp bắn từng loạt (burst fire) với độ chính xác khoảng 75%.
- [ ] **AC-4 (Spike Objective Awareness)**: Khi Spike đã được đặt, bot tự động chuyển mục tiêu: Bot phe phòng thủ di chuyển đến Spike để tiêu diệt đối thủ và gỡ bom; Bot phe tấn công chọn góc kê nấp bảo vệ Spike.

## Implementation Notes

- Xây dựng `AIAgentController.cs`, `AIPerception.cs` và `AIBotBrain.cs`.
- Tách biệt 3 vai trò: Duelist (hướng nội xông xáo), Sentinel (kê góc cố định) và Controller (hỗ trợ site).

## Files

- `Assets/Scripts/AI/AIAgentController.cs`
- `Assets/Scripts/AI/AIPerception.cs`
- `Assets/Scripts/AI/AIBotBrain.cs`
- `Assets/Tests/PlayMode/AIPerceptionTests.cs`
