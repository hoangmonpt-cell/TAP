# 01. BÁO CÁO AUDIT DỰ ÁN (PROJECT AUDIT)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tác giả:** Technical Lead & Senior Unity Architecture Specialist  
**Ngày thực hiện:** 26/11/2026  
**Mục tiêu:** Đánh giá toàn diện kiến trúc hiện tại của dự án trước khi triển khai hệ thống Modular Tactical Character.

---

## 1. TỔNG QUAN HỆ THỐNG HIỆN TẠI

Trước khi triển khai Master Prompt V3.0, dự án V-Strike sở hữu các thành phần gameplay cốt lõi:
- **Render Pipeline:** Built-in / Universal Render Pipeline tương thích, sử dụng standard shaders.
- **Physics Engine:** Unity PhysX 3D.
- **Player Controller:** `PlayerMovement.cs` tích hợp `CharacterController` (height 1.8m, radius 0.45m).
- **Camera System:** First-Person Dual-Camera architecture:
  - World Camera + Cinemachine (`CinemachineCamera`, FOV 60°/103° horizontal).
  - Viewmodel Overlay Camera (FOV 50°) hiển thị vũ khí và cánh tay không bị clipping xuyên tường.
- **Combat & Damage Pipeline:**
  - `Damageable.cs`: Quản lý 100 HP, 50 Shield, xử lý sự kiện `OnDamaged`, `OnDied`.
  - `HitboxComponent.cs`: Nhận diện va chạm theo vùng (`Head`, `Body`, `Legs`) và chuyển tiếp sát thương về `Damageable`.
  - `WeaponController.cs`: Raycast shooting với độ giật và độ tản đạn (recoil & spread math).
- **Hạn chế trước khi triển khai:**
  - Visual nhân vật người chơi và AI bot chỉ là một Capsule primitive đơn điệu (`CapsuleCollider` 1.8m x 0.9m).
  - Thiếu hệ thống Hitbox chi tiết (chỉ có hitbox capsule thô, không phân biệt được cẳng tay, bàn tay, bắp đùi, bàn chân).
  - Không có socket gắn súng trên tay (vũ khí gắn thô vào Transform camera).
  - Không có cấu trúc Joint/Bone sẵn sàng cho IK hoặc Animation.

---

## 2. QUY CHUẨN ĐẶT TÊN & KIẾN TRÚC ASSEMBLY

Dự án tuân thủ nghiêm ngặt mô hình phân tách Module bằng Unity Assembly Definitions (`asmdef`):
1. **`VStrike.Core.asmdef` (`Assets/Scripts/`):**
   - Chứa runtime logic: `Player`, `Weapons`, `Combat`, `Round`, `AI`, `UI`, `Economy`, `Abilities`.
   - **Tất cả runtime script của Character** (`CharacterModelBinding`, `ModularHitboxSystem`, `TacticalWeaponSockets`, `CharacterPoseController`) được đặt trong `Assets/Scripts/Characters/` và namespace `VStrike.Characters` để liên kết trực tiếp với Core assembly mà không sinh lỗi cyclic dependency.
2. **`VStrike.Editor.asmdef` (`Assets/Scripts/Editor/`):**
   - Chứa các công cụ tự động hóa Editor: `AscentMapGenerator.cs`, `TacticalCharacterBuilder.cs`, `TacticalDocumentationCapturer.cs`.
3. **`VStrike.Tests.EditMode` (`Assets/Tests/EditMode/`):**
   - Chứa NUnit edit-mode unit tests kiểm thử độc lập mọi logic game.

---

## 3. PHÂN TÍCH YÊU CẦU MASTER PROMPT V3.0

Dựa trên tài liệu tham chiếu chi tiết (`media_1795687413685_eb30bf97.jpg`), hệ thống nhân vật tạm thời (Placeholder Character) cần đáp ứng:
1. **100% Primitive Unity:** Xây dựng hoàn toàn từ Cube, Sphere, Capsule, Cylinder (37 visual primitive meshes).
2. **Kích thước chuẩn Tactical FPS:**
   - Chiều cao đứng: **1.80m** (đế giày chạm đất tại `Y = 0.00m`, đỉnh tóc tại `Y = 1.805m`).
   - Chiều rộng vai: ~0.44m, Chiều rộng hông: ~0.34m, Bề dày thân: ~0.24m.
3. **17 Hitbox riêng biệt:**
   - Head Zone (x4.0): Head.
   - Body Zone (x1.0): Neck, Chest, Abdomen, Pelvis, UpperArm L/R, Forearm L/R, Hand L/R.
   - Leg Zone (x0.75): Thigh L/R, LowerLeg L/R, Foot L/R.
4. **Hệ thống Weapon Socket:**
   - Gắn chính xác tại lòng bàn tay phải (`RightHandSocket`), tay trái (`LeftHandSocket`, `LeftHandIKTarget`), nòng súng (`MuzzlePoint`), điểm ngắm (`AimPoint`), băng đạn (`MagazineSocket`), khe vỏ đạn (`ShellEjectPoint`), lưng (`BackWeaponSocket`), hông (`HipWeaponSocket`), bao dao (`KnifeSocket`).
5. **Procedural Poses:** `Idle`, `RifleReady`, `AimADS`, `Pistol`, `Knife`.
6. **Kiến trúc Decoupled:** Tách rời `Visual_Root`, `Rig_Root`, `Hitbox_Root`, `Weapon_Root`, cho phép thay thế bằng model FBX chính thức trong tương lai chỉ bằng 1 thao tác rebind.
