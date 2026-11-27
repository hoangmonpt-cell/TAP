# 03. CẤU TRÚC PHÂN CẤP NHÂN VẬT (CHARACTER HIERARCHY TREE)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tài liệu tham chiếu:** Infographic Panel 5 – Cấu trúc Hierarchy (Prefab)

---

## 1. NGUYÊN TẮC THIẾT KẾ PHÂN CẤP (CORE RULES)

1. **Root Scale Quy chuẩn:** GameObject gốc `Placeholder_Character` bắt buộc phải có `localScale = (1.0, 1.0, 1.0)`.
2. **Joint Scale Quy chuẩn:** Toàn bộ các GameObject Joint/Bone trong `Rig_Root` bắt buộc phải có `localScale = (1.0, 1.0, 1.0)`. Tuyệt đối không scale Joint để tránh làm lệch biến dạng (shearing) khi áp dụng Inverse Kinematics (IK) hoặc Animation.
3. **Phân định Mesh Con:** Kích thước của từng bộ phận cơ thể chỉ được định hình thông qua `localScale` của các GameObject con (Mesh) nằm bên dưới Joint.
4. **Phân tách 5 Root chức năng:**
   - `Visual_Root`: Chứa toàn bộ hình ảnh hiển thị của nhân vật.
   - `Rig_Root`: Chứa bộ khung xương Joint/Pivot điều khiển chuyển động.
   - `Hitbox_Root`: Chứa 17 Hitbox nhận diện sát thương.
   - `Weapon_Root`: Chứa các Socket gắn vũ khí trên lưng, hông, dao.
   - `FirstPerson_Root`: Chứa cánh tay góc nhìn thứ nhất (FPS Viewmodel).

---

## 2. SƠ ĐỒ CÂY PHÂN CẤP CHI TIẾT (HIERARCHY TREE)

```text
Placeholder_Character (Root: Scale = 1,1,1)
├── Visual_Root
│   └── Placeholder_Model
│       └── Rig_Root
│           └── Pelvis_Joint (Y = 0.940m)
│               ├── Pelvis_Mesh
│               ├── Tactical_Belt
│               ├── Belt_Buckle
│               ├── Utility_Pouch_L
│               ├── Utility_Pouch_R
│               │
│               ├── Spine_Joint (Y = 0.120m)
│               │   ├── Spine_Mesh
│               │   └── Chest_Joint (Y = 0.180m)
│               │       ├── Chest_Mesh
│               │       ├── Chest_Armor_Plate
│               │       ├── Chest_Reactor_Core
│               │       │
│               │       ├── Neck_Joint (Y = 0.230m)
│               │       │   ├── Neck_Mesh
│               │       │   └── Head_Joint (Y = 0.170m)
│               │       │       ├── Head_Mesh
│               │       │       ├── Hair_Top
│               │       │       ├── Hair_Sides
│               │       │       ├── Hair_Front
│               │       │       ├── Hair_Back
│               │       │       ├── Tactical_Visor
│               │       │       └── Visor_Emission_Strip
│               │       │
│               │       ├── Shoulder_L_Joint (X = -0.25m, Y = 0.14m)
│               │       │   ├── Shoulder_L_Mesh
│               │       │   └── UpperArm_L_Joint
│               │       │       ├── UpperArm_L_Mesh
│               │       │       └── Elbow_L_Joint
│               │       │           ├── Elbow_L_Pad
│               │       │           └── Forearm_L_Joint
│               │       │               ├── Forearm_L_Mesh
│               │       │               └── Hand_L_Joint
│               │       │                   ├── Hand_L_Mesh
│               │       │                   └── LeftHandSocket
│               │       │
│               │       └── Shoulder_R_Joint (X = 0.25m, Y = 0.14m)
│               │           ├── Shoulder_R_Mesh
│               │           └── UpperArm_R_Joint
│               │               ├── UpperArm_R_Mesh
│               │               └── Elbow_R_Joint
│               │                   ├── Elbow_R_Pad
│               │                   └── Forearm_R_Joint
│               │                       ├── Forearm_R_Mesh
│               │                       └── Hand_R_Joint
│               │                           ├── Hand_R_Mesh
│               │                           └── RightHandSocket
│               │
│               ├── Hip_L_Joint (X = -0.11m, Y = -0.08m)
│               │   └── Thigh_L_Joint
│               │       ├── Thigh_L_Mesh
│               │       └── Knee_L_Joint
│               │           ├── Knee_L_Armor
│               │           └── LowerLeg_L_Joint
│               │               ├── LowerLeg_L_Mesh
│               │               └── Foot_L_Joint
│               │                   ├── Foot_L_Mesh
│               │                   └── Boot_L_Sole
│               │
│               └── Hip_R_Joint (X = 0.11m, Y = -0.08m)
│                   └── Thigh_R_Joint
│                       ├── Thigh_R_Mesh
│                       └── Knee_R_Joint
│                           ├── Knee_R_Armor
│                           └── LowerLeg_R_Joint
│                               ├── LowerLeg_R_Mesh
│                               └── Foot_R_Joint
│                                   ├── Foot_R_Mesh
│                                   └── Boot_R_Sole
│
├── Hitbox_Root (Scale = 1,1,1)
│   ├── Head_Hitbox (SphereCollider)
│   ├── Neck_Hitbox (CapsuleCollider)
│   ├── Chest_Hitbox (BoxCollider)
│   ├── Abdomen_Hitbox (BoxCollider)
│   ├── Pelvis_Hitbox (BoxCollider)
│   ├── UpperArm_L_Hitbox (CapsuleCollider)
│   ├── Forearm_L_Hitbox (CapsuleCollider)
│   ├── Hand_L_Hitbox (BoxCollider)
│   ├── UpperArm_R_Hitbox (CapsuleCollider)
│   ├── Forearm_R_Hitbox (CapsuleCollider)
│   ├── Hand_R_Hitbox (BoxCollider)
│   ├── Thigh_L_Hitbox (CapsuleCollider)
│   ├── LowerLeg_L_Hitbox (CapsuleCollider)
│   ├── Foot_L_Hitbox (BoxCollider)
│   ├── Thigh_R_Hitbox (CapsuleCollider)
│   ├── LowerLeg_R_Hitbox (CapsuleCollider)
│   └── Foot_R_Hitbox (BoxCollider)
│
├── Weapon_Root (Scale = 1,1,1)
│   ├── BackWeaponSocket (Vũ khí chính treo sau lưng)
│   ├── HipWeaponSocket (Súng lục bên hông)
│   └── KnifeSocket (Bao dao chiến thuật)
│
└── GroundCheck (Vị trí chạm đất Y = 0.00m)
```
