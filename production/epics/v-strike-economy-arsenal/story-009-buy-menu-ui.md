# Story: Buy Menu UI Toolkit & Controller

> **ID**: `STORY-009`  
> **Epic**: `v-strike-economy-arsenal`  
> **Layer**: `Feature`  
> **System**: `Buy Menu UI`  
> **Created**: 2026-11-21  
> **Status**: Complete  

---

## 1. Description

Thiết kế và lập trình giao diện Buy Menu UI Toolkit theo ảnh tham chiếu thực tế:
- Mở menu bằng phím tắt `B` khi trận đấu đang ở trạng thái `BuyPhase` (hoặc mở đóng linh hoạt để test).
- Dàn trang chuẩn 3 phân khu:
  - Bên trái: Danh sách đồng đội, vũ khí đang cầm và số tiền hiện có.
  - Trung tâm: Lưới 6 danh mục vũ khí (Sidearm, SMG, Shotgun, Rifle, Sniper, Heavy) và ô mua Giáp / Kỹ năng.
  - Bên phải: Bảng chi tiết vũ khí đang chọn (Damage curves, Fire rate, Mag capacity).
- Hiển thị số tiền hiện tại của người chơi và giá trị của từng món hàng.
- Nút bấm mua tự động trừ tiền qua `EconomyManager` và trang bị súng cho nhân vật qua `WeaponController`.

---

## 2. Acceptance Criteria

- [x] File `BuyMenu.uxml` và `BuyMenu.uss` dàn layout chuẩn xác theo ảnh tham chiếu.
- [x] Bấm phím `B` toggle mở/tắt menu mượt mà, tự động mở khóa con trỏ chuột khi mở menu.
- [x] Mua vũ khí thành công khi đủ tiền, cập nhật súng trên tay và cập nhật số dư tiền trên HUD.
- [x] Hiển thị thông số chi tiết của súng khi di chuột hoặc click vào ô vũ khí.
- [x] Có Unit Test kiểm tra logic mở/tắt menu và quản lý input (`BuyMenuControllerTests.cs`).
