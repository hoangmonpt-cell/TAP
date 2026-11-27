# 02. ĐẶC TẢ THIẾT KẾ NHÂN VẬT (CHARACTER DESIGN SPECIFICATION)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tài liệu tham chiếu:** Phân tích bố cục chi tiết - Model nhân vật Placeholder (Infographic Panel 1, 2, 3, 4, 8)

---

## 1. THÔNG SỐ NHÂN TRẮC HỌC (ANTHROPOMETRY)

| Bộ phận / Chỉ số | Thông số chuẩn | Thực tế đo đạc trong Unity | Ghi chú kỹ thuật |
|---|---|---|---|
| **Tổng chiều cao đứng** | 1.80 m | **1.805 m** | Đo từ đáy đế giày (`Y = 0.000m`) đến đỉnh tóc (`Y = 1.805m`). |
| **Khoảng hở chân - mặt đất** | 0.00 m | **0.000 m** | Đáy đế giày (`Boot_L_Sole`, `Boot_R_Sole`) tiếp xúc chính xác mặt phẳng sàn. |
| **Độ cao hông (Pelvis)** | 0.94 m | **0.940 m** | Trung tâm trọng lực cơ thể người trưởng thành. |
| **Chiều rộng vai (Shoulder Span)** | ~0.44 m | **0.500 m** | Khớp vai trái sang khớp vai phải (kèm giáp vai). |
| **Chiều rộng hông** | ~0.34 m | **0.340 m** | Bề ngang xương chậu. |
| **Bề dày thân (Chest Depth)** | ~0.24 m | **0.240 m** | Chiều sâu ngực từ lưng tới giáp trước ngực. |
| **Chiều dài cánh tay** | ~0.55 m | **0.540 m** | Từ khớp vai tới hết lòng bàn tay. |
| **Chiều dài chân** | ~0.94 m | **0.940 m** | Từ khớp háng tới mặt đế giày. |
| **Kích thước đầu** | ~0.27 m | **0.270 m** | Đầu bo tròn đường kính 0.23m kèm khối tóc trên đỉnh. |
| **Bàn chân (Dài x Rộng)** | 0.26 x 0.14 m | **0.260 x 0.140 m** | Đế giày chiến thuật boots dày 0.02m. |

---

## 2. BẢNG MÀU & VẬT LIỆU TACTICAL PALETTE (PANEL 8)

Nhân vật sử dụng bộ 8 Material dùng chung (Shared Materials) lưu tại `Assets/Characters/Placeholder/Materials/`:

| Tên Material | Hex Code | Tỷ lệ RGB (0-1) | Vị trí áp dụng trên model |
|---|---|---|---|
| `MAT_Character_DarkArmor.mat` | `#293441` | (0.161, 0.204, 0.255) | Giáp ngực chính, giáp đầu gối, đai thắt lưng, thân giày boot. |
| `MAT_Character_Uniform.mat` | `#455C70` | (0.271, 0.361, 0.439) | Áo lót ngực, bắp tay, cẳng tay, đùi quần, bắp chân. |
| `MAT_Character_LightArmor.mat` | `#698A99` | (0.412, 0.541, 0.600) | Giáp vai bo tròn, tấm ốp lưng, giáp bảo hộ bụng. |
| `MAT_Character_Accent.mat` | `#40A9A3` | (0.251, 0.663, 0.639) | Lõi năng lượng ngực (Reactor Core), khóa thắt lưng chiến thuật. |
| `MAT_Character_Skin.mat` | `#D2AE97` | (0.824, 0.682, 0.592) | Vùng mặt, cằm, cổ. |
| `MAT_Character_Hair.mat` | `#20252D` | (0.125, 0.145, 0.176) | Khối tóc nam cắt ngắn, găng tay chiến thuật, đế giày cao su. |
| `MAT_Character_Visor.mat` | `#182630` | (0.094, 0.149, 0.188) | Gọng kính chiến thuật Tactical Visor. |
| `MAT_Character_VisorEmission.mat`| `#00E5FF` | (0.000, 0.898, 1.000) | Vệt sáng phát quang (Cyan Glow Emission) trên kính ngắm. |

---

## 3. CẤU TRÚC 37 PRIMITIVE MESH PARTS (PANEL 2)

Nhân vật được lắp ráp từ **37 GameObject Primitive** không trùng lặp, tối ưu hóa hình khối:
1. **Đầu & Cổ (7 meshes):**
   - `Neck_Mesh` (Cylinder: 0.12 x 0.08 x 0.12m)
   - `Head_Mesh` (Sphere: 0.23 x 0.23 x 0.23m)
   - `Hair_Top`, `Hair_Sides`, `Hair_Front`, `Hair_Back` (4 Cubes)
   - `Tactical_Visor`, `Visor_Emission_Strip` (2 Cubes)
2. **Thân trên (Torso & Accessories - 8 meshes):**
   - `Chest_Mesh` (Cube: 0.44 x 0.36 x 0.24m)
   - `Chest_Armor_Plate` (Cube: 0.40 x 0.30 x 0.06m)
   - `Chest_Reactor_Core` (Cylinder: 0.10 x 0.02 x 0.10m)
   - `Spine_Mesh` (Cube: 0.32 x 0.18 x 0.20m)
   - `Pelvis_Mesh` (Cube: 0.34 x 0.18 x 0.23m)
   - `Tactical_Belt` (Cube: 0.36 x 0.06 x 0.25m)
   - `Belt_Buckle` (Cube: 0.08 x 0.07 x 0.03m)
   - `Utility_Pouch_L`, `Utility_Pouch_R` (2 Cubes bên hông)
3. **Hai tay (12 meshes - 6 mỗi bên):**
   - Vai: `Shoulder_L_Mesh`, `Shoulder_R_Mesh` (Spheres: 0.15m)
   - Bắp tay: `UpperArm_L_Mesh`, `UpperArm_R_Mesh` (Capsules: 0.13 x 0.14 x 0.13m)
   - Khuỷu tay: `Elbow_L_Pad`, `Elbow_R_Pad` (Spheres: 0.12m)
   - Cẳng tay: `Forearm_L_Mesh`, `Forearm_R_Mesh` (Capsules: 0.11 x 0.125 x 0.11m)
   - Bàn tay: `Hand_L_Mesh`, `Hand_R_Mesh` (Cubes: 0.10 x 0.14 x 0.09m)
4. **Hai chân (10 meshes - 5 mỗi bên):**
   - Bắp đùi: `Thigh_L_Mesh`, `Thigh_R_Mesh` (Capsules: 0.17 x 0.195 x 0.17m)
   - Đầu gối: `Knee_L_Armor`, `Knee_R_Armor` (Spheres: 0.14m)
   - Bắp chân: `LowerLeg_L_Mesh`, `LowerLeg_R_Mesh` (Capsules: 0.13 x 0.18 x 0.13m)
   - Bàn chân: `Foot_L_Mesh`, `Foot_R_Mesh` (Cubes: 0.14 x 0.10 x 0.26m)
   - Đế giày: `Boot_L_Sole`, `Boot_R_Sole` (Cubes: 0.15 x 0.02 x 0.27m)
