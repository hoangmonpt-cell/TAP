# 04. BẢNG ÁNH XẠ HITBOX & VÙNG SÁT THƯƠNG (HITBOX MAPPING)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tài liệu tham chiếu:** Infographic Panel 6 & 7 – Hệ thống Hitbox chi tiết (17 vùng) và Damage Zone

---

## 1. NGUYÊN TẮC HOẠT ĐỘNG CỦA HỆ THỐNG 17 HITBOX

Hệ thống `ModularHitboxSystem.cs` quản lý 17 Collider độc lập bám theo các Joint tương ứng trên cơ thể. Mỗi Hitbox mang thành phần `HitboxComponent` và được phân loại vào 1 trong 3 Vùng Sát Thương (Damage Zones):
1. **Head Zone (Hệ số sát thương x4.0):** Vùng đầu, bảo đảm tính năng One-Tap Headshot của game Tactical FPS.
2. **Body Zone (Hệ số sát thương x1.0):** Vùng cổ, ngực, bụng, hông, bắp tay, cẳng tay và đặc biệt là **bàn tay**.
3. **Leg Zone (Hệ số sát thương x0.75):** Bắp đùi, cẳng chân và đặc biệt là **bàn chân**.

### Cơ chế chống sát thương trùng lặp (Anti-Double Hit Mechanism):
- Khi đạn bắn xuyên qua hai bàn tay hoặc chân, hệ thống `Damageable` ghi nhận sát thương một lần cho mỗi viên đạn (`bulletInstanceId` / raycast shot hit point).
- Hitbox colliders được cấu hình bám sát khối hình học, ngăn ngừa hiện tượng bắn trúng khoảng không (ghost hitbox).

---

## 2. BẢNG ÁNH XẠ CHI TIẾT 17 HITBOX

| STT | Tên Hitbox GameObject | Joint Bám Theo | Vùng Sát Thương | Hệ Số | Dạng Collider | Kích Thước (X, Y, Z) |
|---|---|---|---|---|---|---|
| **01** | `Head_Hitbox` | `Head_Joint` | **Head Zone** | **x 4.0** | SphereCollider | Bán kính: 0.14m (đường kính 0.28m) |
| **02** | `Neck_Hitbox` | `Neck_Joint` | **Body Zone** | **x 1.0** | CapsuleCollider | D: 0.16m, H: 0.16m |
| **03** | `Chest_Hitbox` | `Chest_Joint` | **Body Zone** | **x 1.0** | BoxCollider | 0.48 x 0.40 x 0.28 m |
| **04** | `Abdomen_Hitbox` | `Spine_Joint` | **Body Zone** | **x 1.0** | BoxCollider | 0.36 x 0.22 x 0.24 m |
| **05** | `Pelvis_Hitbox` | `Pelvis_Joint` | **Body Zone** | **x 1.0** | BoxCollider | 0.38 x 0.22 x 0.26 m |
| **06** | `UpperArm_L_Hitbox` | `UpperArm_L_Joint` | **Body Zone** | **x 1.0** | CapsuleCollider | D: 0.16m, H: 0.32m |
| **07** | `Forearm_L_Hitbox` | `Forearm_L_Joint` | **Body Zone** | **x 1.0** | CapsuleCollider | D: 0.14m, H: 0.28m |
| **08** | `Hand_L_Hitbox` | `Hand_L_Joint` | **Body Zone** | **x 1.0** | BoxCollider | 0.13 x 0.16 x 0.11 m |
| **09** | `UpperArm_R_Hitbox` | `UpperArm_R_Joint` | **Body Zone** | **x 1.0** | CapsuleCollider | D: 0.16m, H: 0.32m |
| **10** | `Forearm_R_Hitbox` | `Forearm_R_Joint` | **Body Zone** | **x 1.0** | CapsuleCollider | D: 0.14m, H: 0.28m |
| **11** | `Hand_R_Hitbox` | `Hand_R_Joint` | **Body Zone** | **x 1.0** | BoxCollider | 0.13 x 0.16 x 0.11 m |
| **12** | `Thigh_L_Hitbox` | `Thigh_L_Joint` | **Leg Zone** | **x 0.75** | CapsuleCollider | D: 0.20m, H: 0.42m |
| **13** | `LowerLeg_L_Hitbox` | `LowerLeg_L_Joint` | **Leg Zone** | **x 0.75** | CapsuleCollider | D: 0.16m, H: 0.40m |
| **14** | `Foot_L_Hitbox` | `Foot_L_Joint` | **Leg Zone** | **x 0.75** | BoxCollider | 0.16 x 0.12 x 0.28 m |
| **15** | `Thigh_R_Hitbox` | `Thigh_R_Joint` | **Leg Zone** | **x 0.75** | CapsuleCollider | D: 0.20m, H: 0.42m |
| **16** | `LowerLeg_R_Hitbox` | `LowerLeg_R_Joint` | **Leg Zone** | **x 0.75** | CapsuleCollider | D: 0.16m, H: 0.40m |
| **17** | `Foot_R_Hitbox` | `Foot_R_Joint` | **Leg Zone** | **x 0.75** | BoxCollider | 0.16 x 0.12 x 0.28 m |

---

## 3. ĐIỀU CHỈNH ĐẶC BIỆT THEO YÊU CẦU DỰ ÁN

- **Hand Hitboxes (Bàn tay):** Đã kiểm thử đăng ký trúng đích độc lập. Khi kẻ địch giơ tay cầm súng che trước ngực, viên đạn bắn trúng bàn tay gây sát thương Body tiêu chuẩn (x1.0).
- **Foot Hitboxes (Bàn chân):** Bám sát mặt đất tại `Y = 0.00m - 0.12m`, đảm bảo khi người chơi nấp sau thùng gỗ hoặc rào chắn thấp và lộ gót chân, đối phương bắn tỉa trúng chân vẫn nhận sát thương hợp lệ (x0.75).
