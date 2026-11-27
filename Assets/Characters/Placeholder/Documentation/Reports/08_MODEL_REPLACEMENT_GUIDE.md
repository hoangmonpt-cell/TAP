# 08. HƯỚNG DẪN THAY THẾ MODEL FBX CHÍNH THỨC (MODEL REPLACEMENT GUIDE)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tài liệu tham chiếu:** Infographic Panel 11 – Quy trình & Khả năng thay thế (Model Replacement Pipeline)

---

## 1. NGUYÊN TẮC THIẾT KẾ DECOUPLED

Model tạm thời (Placeholder Character) được thiết kế theo kiến trúc phân tách hoàn toàn (Clean Decoupled Architecture). Khi dự án nhập model 3D nghệ thuật chính thức (Official 3D Character FBX như Jett, Phoenix, Sage, Reyna):
- **GIỮ NGUYÊN:** Toàn bộ Gameplay logic (`PlayerMovement`, `WeaponController`, `Damageable`, `ModularHitboxSystem`, `TacticalWeaponSockets`).
- **GIỮ NGUYÊN:** Toàn bộ 17 Hitbox và Socket vũ khí.
- **CHỈ THAY THẾ:** Đối tượng nằm bên trong `Visual_Root` (`Placeholder_Model`).

---

## 2. QUY TRÌNH 4 BƯỚC THAY THẾ MODEL FBX

### Bước 1: Import Model FBX & Cấu hình Humanoid Rig
1. Kéo thả file `Character_Name.fbx` vào thư mục `Assets/Characters/Official/`.
2. Trong cửa sổ Inspector của model FBX:
   - Tab **Model**: Thiết lập `Scale Factor = 1.0`, tích chọn `Convert Units`.
   - Tab **Rig**: Chọn `Animation Type = Humanoid`. Bấm **Configure...** để kiểm tra ánh xạ xương (Bone Mapping) của Unity.
   - Tab **Materials**: Gán vật liệu texture tương ứng của nhân vật.

### Bước 2: Đưa Model vào Visual_Root
1. Mở Prefab `Placeholder_Character.prefab` trong Prefab Editing Mode.
2. Tìm đến GameObject `Visual_Root`.
3. Kéo Prefab FBX vừa import vào làm con của `Visual_Root`.
4. Đặt tên GameObject là `Official_Character_Model`.
5. Tắt (deactivate) hoặc xóa GameObject `Placeholder_Model` cũ.

### Bước 3: Tái liên kết Xương & Socket (Rebind Sockets)
Mở component `CharacterModelBinding` trên GameObject gốc `Placeholder_Character` và gán lại các khớp xương tương ứng từ bộ khung xương Humanoid mới:
- `PelvisJoint` <- Hips
- `SpineJoint` <- Spine
- `ChestJoint` <- Chest
- `NeckJoint` <- Neck
- `HeadJoint` <- Head
- `UpperArmL/R` <- LeftUpperArm / RightUpperArm
- `HandL/R` <- LeftHand / RightHand
- `FootL/R` <- LeftFoot / RightFoot

*Lưu ý:* `CharacterModelBinding` có phương thức runtime `RebindModel(CharacterModelBinding newRig)` hỗ trợ tự động rebind qua code nếu đổi skin/nhân vật trong trận đấu!

### Bước 4: Kiểm tra lại Hitbox & Socket
1. Chạy NUnit EditMode Unit Tests (`VStrike.Tests.TacticalCharacterTests`).
2. Kiểm tra xem 17 Hitbox có tiếp tục bám dính theo các khớp xương của model mới khi chạy animation chạy, nhảy, cúi người hay không.
3. Bấm Play Mode để xác nhận góc nhìn First-Person và Third-Person không bị lỗi.
