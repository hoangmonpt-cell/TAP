# 05. BẢNG ÁNH XẠ SOCKET & ĐIỂM GẮN VŨ KHÍ (WEAPON SOCKET MAPPING)
**Dự án:** V-Strike (Tactical FPS - Valorant Style)  
**Tài liệu tham chiếu:** Infographic Panel 9 – Vị trí Socket & Điểm gắn vũ khí chi tiết

---

## 1. NGUYÊN TẮC QUẢN LÝ SOCKET (`TacticalWeaponSockets.cs`)

Hệ thống vũ khí trong game Tactical FPS yêu cầu sự phối hợp chính xác giữa tay nhân vật, thân súng, điểm bắn tia đạn, điểm thoát tia lửa nòng (Muzzle Flash), và vỏ đạn văng ra (Shell Ejection).

Mọi Socket được quản lý tập trung bởi script `TacticalWeaponSockets.cs`, cho phép:
1. Gắn vũ khí vào lòng bàn tay phải của model nhân vật bên ngoài (Third-Person / World View).
2. Đồng bộ hóa với cánh tay Viewmodel góc nhìn thứ nhất (First-Person View).
3. Hỗ trợ 2 tay: Tay phải giữ cò súng (`RightHandSocket`), tay trái bám ốp lót tay (`LeftHandSocket` / `LeftHandIKTarget`).

---

## 2. DANH SÁCH 10 SOCKET CHI TIẾT

| STT | Tên Socket | GameObject Cha (Parent) | Vị trí Tương đối (Local Pos) | Chức năng kỹ thuật |
|---|---|---|---|---|
| **01** | `RightHandSocket` | `Hand_R_Joint` | `(0.00, -0.05, 0.02)` | **Điểm gắn tay cầm súng chính (Primary Grip):** Lòng bàn tay phải nắm báng súng. |
| **02** | `LeftHandSocket` | `Hand_L_Joint` | `(0.00, -0.05, 0.02)` | **Điểm gắn tay trái hỗ trợ:** Khi nhân vật cầm súng ngắn 2 tay hoặc cầm dao. |
| **03** | `LeftHandIKTarget` | `RightHandSocket` | `(0.00, 0.06, 0.28)` | **Điểm đích Two-Bone IK cho tay trái:** Di chuyển đồng bộ theo thân súng để tay trái luôn bám chắc ốp lót súng dài. |
| **04** | `MuzzlePoint` | `RightHandSocket` | `(0.00, 0.04, 0.58)` | **Đầu nòng súng:** Điểm xuất phát đạn Raycast, Muzzle Flash particle, Tracer beam. |
| **05** | `AimPoint` | `RightHandSocket` | `(0.00, 0.10, 0.18)` | **Điểm ngắm ADS:** Trục ngắm thẳng hàng với đường ngắm của camera khi bấm chuột phải (Aim Down Sights). |
| **06** | `MagazineSocket` | `RightHandSocket` | `(0.00, -0.12, 0.12)` | **Hộc tiếp đạn:** Điểm gắn băng đạn tháo rời khi nạp đạn (Reloading animation). |
| **07** | `ShellEjectPoint` | `RightHandSocket` | `(0.03, 0.05, 0.10)` | **Khe tống vỏ đạn:** Điểm sinh hạt Particle vỏ đạn đồng văng sang bên phải khi bắn. |
| **08** | `BackWeaponSocket` | `Weapon_Root` | `(0.12, 1.25, -0.16)` | **Điểm treo súng sau lưng:** Khi nhân vật đổi sang dùng súng lục hoặc dao, súng trường được gắn chéo sau lưng giáp. |
| **09** | `HipWeaponSocket` | `Weapon_Root` | `(0.24, 0.88, 0.00)` | **Bao súng lục bên hông:** Gắn súng lục bên hông phải khi chưa rút súng. |
| **10** | `KnifeSocket` | `Weapon_Root` | `(-0.18, 0.88, 0.06)` | **Bao dao chiến thuật:** Gắn dao găm ở thắt lưng chiến thuật phía trước bên trái. |

---

## 3. THIẾT LẬP GÓC NHÌN THỨ NHẤT (FIRST-PERSON VIEWMODEL LINK)

Để đảm bảo góc nhìn thứ nhất giống 100% tài liệu tham khảo:
- Súng và cánh tay FPS được gắn vào `FPSCamera/Viewmodel_Holder`.
- `CharacterModelBinding` liên kết sẵn `_fpsArms` và `_fpsWeaponSocket` với hệ thống Viewmodel procedural của dự án.
- Model nhân vật thế giới (`Placeholder_Character`) được kích hoạt `ShadowCastingMode.ShadowsOnly` đối với người chơi cục bộ, giúp bóng nhân vật hiển thị tự nhiên dưới đất mà không che khuất ống ngắm First-Person.
