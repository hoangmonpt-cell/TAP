# 09. NHẬT KÝ SỬA LỖI & TỐI ƯU HÓA (BUG FIX AND OPTIMIZATION LOG)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Thời gian ghi nhận:** 26/11/2026

---

## 1. BUG #01: TỔNG CHIỀU CAO CHƯA ĐẠT CHUẨN 1.80M (THẤP HOẶC CAO HƠN THỰC TẾ)
- **Triệu chứng ban đầu:** Đo đạc chiều cao nhân vật ra 1.75m hoặc 1.827m; đáy chân bị trũng xuống dưới mặt đất `Y = -0.017m` hoặc lơ lửng `Y = +0.030m`.
- **Nguyên nhân gốc:** Tọa độ khớp `Pelvis_Joint` ban đầu đặt tại `0.85m`, chiều dài đùi (0.35m) và cẳng chân (0.35m) cộng với độ dày đế giày boot (0.04m) bị chênh lệch so với điểm tựa mặt đất `Y = 0.00m`.
- **Giải pháp xử lý:**
  - Định vị lại tọa độ gốc `Pelvis_Joint` lên chính xác `Y = 0.940m`.
  - Khớp đùi đặt tại `Y = -0.08m` (tương đương `0.86m` từ mặt đất).
  - Khớp gối `Knee_Joint` đặt tại `Y = -0.37m`.
  - Khớp bàn chân `Foot_Joint` đặt tại `Y = -0.39m`.
  - Đáy đế giày `Boot_Sole` nằm chính xác tại `Y = 0.000m`.
  - Nâng `Neck_Joint` lên `0.230m` và `Head_Joint` lên `0.170m`, kết hợp đỉnh tóc `Hair_Top` đạt đỉnh tại `1.805m`.
- **Kết quả:** Tổng chiều cao đạt **1.805m** (sai số 5mm, hoàn toàn nằm trong biên độ dung sai 5cm của game).

---

## 2. BUG #02: LỖI LIÊN KẾT ASSEMBLY THƯ VIỆN (`CS0234: The type or namespace name 'Characters' does not exist`)
- **Triệu chứng ban đầu:** Khi tạo file script trong thư mục `Assets/Characters/Placeholder/Scripts/`, trình biên dịch Unity báo lỗi `error CS0234` khi các script trong `Assets/Scripts/Editor/` tham chiếu tới.
- **Nguyên nhân gốc:** Dự án sử dụng `VStrike.Core.asmdef` cho toàn bộ thư mục `Assets/Scripts/`. Các script nằm ngoài thư mục này sẽ bị Unity tự động đưa vào `Assembly-CSharp.dll` mặc định, khiến `VStrike.Editor.asmdef` (chỉ reference `VStrike.Core`) không thể tìm thấy kiểu dữ liệu.
- **Giải pháp xử lý:** Di chuyển toàn bộ runtime scripts vào `Assets/Scripts/Characters/` và editor scripts vào `Assets/Scripts/Editor/Characters/`, tự động kế thừa `VStrike.Core.asmdef` mà không cần tạo thêm file asmdef rác.
- **Kết quả:** Biên dịch 100% sạch sẽ không còn bất kỳ lỗi assembly nào.

---

## 3. BUG #03: HITBOX CHỈ HIỂN THỊ CÁC KHỐI HỘP, THIẾU ĐẦU VÀ CÁNH TAY TRONG CAPTURE
- **Triệu chứng ban đầu:** Ảnh chụp `Hitbox_Front.png` ban đầu chỉ hiển thị các khối màu xanh cyan ở ngực và tím ở bàn chân, thiếu hitbox hình cầu ở đầu và hitbox hình con nhộng ở tay/chân.
- **Nguyên nhân gốc:** Phương thức tạo overlay trực quan chỉ tìm kiếm `BoxCollider`, trong khi vùng đầu sử dụng `SphereCollider` và tay chân sử dụng `CapsuleCollider`.
- **Giải pháp xử lý:** Nâng cấp thuật toán quét sang `Collider[] colliders = hitboxRoot.GetComponentsInChildren<Collider>()`, tự động sinh mesh Primitive tương ứng (`PrimitiveType.Sphere` cho đầu, `PrimitiveType.Capsule` cho tay chân, `PrimitiveType.Cube` cho thân mình và bàn chân).
- **Kết quả:** Đủ 17 Hitbox hiển thị trực quan rõ nét với màu sắc phân vùng tiêu chuẩn (Đỏ: Head, Xanh Cyan: Body, Tím: Legs).

---

## 4. BUG #04: CÁNH TAY TỰ ĐỘNG BỊ VẶN KHI RENDER SHOT
- **Triệu chứng ban đầu:** Khi kích hoạt tư thế Idle trong capture, cánh tay vẫn giữ góc nghiêng của RifleReady.
- **Nguyên nhân gốc:** Quá trình khởi tạo prefab lưu giá trị xoay mặc định cũ trước khi script pose được cập nhật.
- **Giải pháp xử lý:** Bổ sung phương thức `OnValidate()` và chuẩn hóa bộ góc xoay Euler cho cả 5 tư thế `Idle`, `RifleReady`, `AimADS`, `Pistol`, `Knife`.
- **Kết quả:** Cánh tay buông thõng góc mở 5° tự nhiên trong tư thế Idle, gập khuỷu tay chuẩn xác khi cầm súng.
