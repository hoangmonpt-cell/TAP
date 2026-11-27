# 06. RÀNG BUỘC CHUYỂN ĐỘNG & TÍCH HỢP IK (ANIMATION AND IK BINDING)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tài liệu tham chiếu:** Infographic Panel 10 – Tư thế cầm vũ khí & Góc nhìn (Pose Configurations)

---

## 1. NGUYÊN TẮC RÀNG BUỘC KHỚP (JOINT CONSTRAINTS)

Để phục vụ triển khai Animation và Inverse Kinematics (IK) mượt mà, bộ khung xương được chuẩn hóa:
- **Khớp háng & Đùi (`Hip_Joint` -> `Thigh_Joint`):** 3 bậc tự do (Degrees of Freedom - DOF), giới hạn góc xoay trước/sau từ -30° đến 90°.
- **Khớp gối (`Knee_Joint`):** 1 DOF bản lề (Hinge Joint), chỉ uốn cong theo trục X từ 0° đến 135°, triệt tiêu xoay vặn trục Y/Z.
- **Khớp vai (`Shoulder_Joint` -> `UpperArm_Joint`):** 3 DOF khớp cầu, cho phép giơ tay, dang tay và xoay tay.
- **Khớp khuỷu tay (`Elbow_Joint`):** 1 DOF bản lề, gập từ 0° đến 145°.
- **Khớp cổ tay (`Hand_Joint`):** 2 DOF điều chỉnh góc chúc và xoay của lòng bàn tay bám vào báng súng.

---

## 2. CẤU HÌNH CÁC TƯ THẾ PROCEDURAL POSES (`CharacterPoseController.cs`)

Hệ thống cung cấp 5 tư thế chiến thuật mặc định, có thể kích hoạt tại runtime hoặc test trong editor:

### 1. Tư thế Idle (Mặc định đứng thẳng)
- **Mô tả:** Đứng nghỉ sẵn sàng chiến đấu, hai chân song song cách nhau 0.22m, hai tay buông thõng tự nhiên dọc theo thân người với góc mở 5° để không đâm xuyên vào giáp hông.
- **Chest:** `(0°, 0°, 0°)`
- **UpperArm L / R:** `(0°, 0°, 5°)` / `(0°, 0°, -5°)`
- **Elbow L / R:** `(5°, 0°, 0°)`

### 2. Tư thế Rifle Ready (Cầm súng trường sẵn sàng)
- **Mô tả:** Dáng đứng chuẩn Tactical FPS của Valorant. Ngực xoay nhẹ 15° sang phải. Tay phải giữ báng súng sát ngực, khuỷu tay gập 80°. Tay trái vươn ra trước đỡ ốp tay cầm, gập khuỷu 60°. Chân hơi bước lệch tạo thế vững chãi.
- **Chest:** `(0°, -15°, 0°)`
- **UpperArm R / Elbow R / Hand R:** `(25°, -10°, 5°)` / `(80°, 0°, 0°)` / `(0°, 10°, 0°)`
- **UpperArm L / Elbow L / Hand L:** `(35°, 20°, -5°)` / `(60°, 20°, 0°)` / `(15°, -15°, 20°)`
- **Hip L / Knee L:** `(-6°, -8°, 0°)` / `(8°, 0°, 0°)`

### 3. Tư thế Aim ADS (Ngắm bắn qua đầu ruồi / kính ngắm)
- **Mô tả:** Thân súng được nâng cao ngang tầm mắt. Cổ và ngực xoay hướng thẳng về tâm camera. Khuỷu tay phải nâng cao tạo góc tì báng súng vào vai.
- **Chest:** `(0°, -20°, 0°)`
- **UpperArm R / Elbow R:** `(45°, -10°, 5°)` / `(95°, 0°, 0°)`
- **UpperArm L / Elbow L:** `(50°, 15°, -5°)` / `(75°, 15°, 0°)`

### 4. Tư thế Pistol (Hai tay cầm súng lục)
- **Mô tả:** Hai cánh tay vươn thẳng về phía trước ở tầm ngang ngực, hai bàn tay chụm lại cùng giữ báng súng lục.
- **Chest:** `(0°, 0°, 0°)`
- **UpperArm R / Elbow R:** `(60°, -5°, 0°)` / `(25°, 0°, 0°)`
- **UpperArm L / Elbow L:** `(60°, 5°, 0°)` / `(25°, 0°, 0°)`

### 5. Tư thế Knife (Cầm dao cận chiến)
- **Mô tả:** Tay phải cầm dao hạ thấp ngang thắt lưng, mũi dao chĩa về phía trước. Tay trái giơ cao phòng thủ che chắn trước ngực.
- **Chest:** `(0°, 10°, 0°)`
- **UpperArm R / Elbow R / Hand R:** `(20°, -10°, 5°)` / `(85°, 0°, 0°)` / `(30°, 0°, 0°)`
- **UpperArm L / Elbow L:** `(30°, 15°, -5°)` / `(60°, 0°, 0°)`

---

## 3. CƠ CHẾ BÁM ĐÍCH TWO-BONE IK

Khi gắn súng có chiều dài khác nhau (Vandal, Phantom, Classic, Operator), `LeftHandIKTarget` nằm cố định trên nòng súng. Script Unity Animation Rigging (`TwoBoneIKConstraint`) hoặc script IK tự chế chỉ cần gán:
- **Root:** `Shoulder_L_Joint`
- **Mid:** `Elbow_L_Joint`
- **Tip:** `Hand_L_Joint`
- **Target:** `LeftHandIKTarget` (con của `RightHandSocket`)
-> Đảm bảo bàn tay trái luôn tự động bám dính chính xác vào ốp lót tay của mọi loại súng mà không cần tạo thêm animation riêng.
