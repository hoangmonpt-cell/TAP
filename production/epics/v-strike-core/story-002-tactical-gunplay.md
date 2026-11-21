# Story 002: Tactical Gunplay & Dynamic Spread Simulation

> **Epic**: v-strike-core
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic / Feel
> **Estimate**: M
> **Last Updated**: 2026-11-21

## Context

**GDD**: `design/gdd/game-concept.md` (Pillar 1: Gunplay is King)
**Systems**: Tactical Gunplay & Weapon Simulation, Health, Armor & Damage Dispatcher
**Engine**: Unity 6000.6.4f1 (C#)

## Acceptance Criteria

- [x] **AC-1 (Dynamic Spread Math)**: Tính toán vòng nón tán xạ đạn (Spread Cone Angle) phụ thuộc trực tiếp vào trạng thái vận tốc người chơi:
  - Đứng yên (Idle): Bán kính góc lệch cực nhỏ (0.003 rad - laser accurate)
  - Đi bộ (Walking Shift): 0.006 rad
  - Chạy thường (Running): 0.065 rad (phạt nặng, đạn lệch tâm rõ rệt)
  - Nhảy trên không (Airborne): 0.12 rad
- [x] **AC-2 (Hitscan & Damage Routing)**: Phát đạn sử dụng Raycast tức thời, phân định chính xác vùng trúng đạn:
  - Vùng Đầu (Head Collider): 150 damage (Instant kill kể cả có giáp)
  - Vùng Thân (Body Collider): 36 damage (Giáp hấp thụ 66% cho đến khi cạn)
  - Vùng Chân (Legs Collider): 28 damage
- [x] **AC-3 (Recoil & Recovery)**: Mỗi phát bắn gây độ nảy tâm (Recoil kick) nâng góc ngắm camera lên trên và lệch nhẹ sang 2 bên, tự động hồi phục về vị trí ban đầu sau 0.2s khi ngừng bắn.
- [x] **AC-4 (Magazine & Reload)**: Băng đạn chứa 25 viên, dự trữ 75 viên. Hết đạn có âm thanh click khô khốc; phím R kích hoạt nạp đạn (Reload duration 2.2s).

## Completion Notes

- **Implementation**:
  - `WeaponData.cs`: ScriptableObject định nghĩa toàn bộ thông số vũ khí (tán xạ động, sát thương từng vùng, độ nảy giật, cơ số đạn).
  - `Damageable.cs`: Quản lý 100 máu + 50 giáp, cơ chế giáp hấp thụ 66% sát thương và kích hoạt sự kiện tử trận.
  - `HitboxComponent.cs`: Định tuyến va chạm raycast thành các vùng Head, Body, Legs tương ứng.
  - `WeaponController.cs`: Thực hiện bắn đạn raycast, tính nón tán xạ theo `VelocityState`, giật camera trên `FPSCamera` và nạp đạn.
- **Verification**: Đã xây dựng bộ unit test `GunplaySpreadMathTests.cs` kiểm chứng mức độ tán xạ tăng dần theo vận tốc, độ hấp thụ giáp 66% và headshot 1-hit kill.

## Implementation Notes

- Xây dựng `WeaponController.cs`, `WeaponData.cs` (ScriptableObject) và `Damageable.cs`.
- Trực quan hóa đường đạn bằng `LineRenderer` (Tracer) mờ dần sau 0.08s và hiệu ứng Muzzle Flash tại nòng súng.
- Phát sự kiện `OnHitConfirmed(bool isHeadshot, Vector3 hitPoint)` để HUD hiển thị hit-marker và audio phát tiếng chuông.

## Files

- `Assets/Scripts/Weapons/WeaponData.cs`
- `Assets/Scripts/Weapons/WeaponController.cs`
- `Assets/Scripts/Combat/Damageable.cs`
- `Assets/Scripts/Combat/HitboxComponent.cs`
- `Assets/Tests/EditMode/GunplaySpreadMathTests.cs`
