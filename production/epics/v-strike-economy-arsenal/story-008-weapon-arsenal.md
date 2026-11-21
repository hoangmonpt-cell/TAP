# Story: Tactical Weapon Arsenal & Armor System

> **ID**: `STORY-008`  
> **Epic**: `v-strike-economy-arsenal`  
> **Layer**: `Feature`  
> **System**: `Weapon Arsenal`  
> **Created**: 2026-11-21  
> **Status**: Complete  

---

## 1. Description

Mở rộng cơ sở dữ liệu vũ khí và giáp theo phong cách Valorant:
- Cấu hình ScriptableObjects cho toàn bộ các dòng vũ khí:
  - Classic (Pistol miễn phí, 78 head / 26 body)
  - Ghost (Pistol giảm thanh $500, 105 head / 30 body)
  - Sheriff (Revolver nặng $800, 160 headshot 1-tap)
  - Spectre (Submachine gun $1600, tốc độ xả đạn cực nhanh)
  - Vandal (Rifle $2900, 160 headshot xuyên suốt mọi cự ly)
  - Phantom (Rifle giảm thanh $2900, không lộ vệt đạn)
  - Operator (Sniper hạng nặng $4700, 150 body 1-shot kill)
- Thiết lập hệ thống Giáp (Light Shield $400 - 25 HP, Heavy Shield $1000 - 50 HP) tích hợp vào `Damageable.cs`.
- Tích hợp 3D model từ bộ asset `PolyOne/Free Gun` (Ak47 -> Vandal, M16A1 -> Phantom, Barrett_M82A1 -> Operator, HK_MP5 -> Spectre, FN_Five_Seven -> Classic/Ghost/Sheriff).

---

## 2. Acceptance Criteria

- [x] Toàn bộ các loại vũ khí có ScriptableObject chuẩn xác với thông số sát thương, giá tiền và băng đạn.
- [x] Nhân vật có thể trang bị và hoán đổi vũ khí chính (Primary), vũ khí phụ (Sidearm) và dao (Melee).
- [x] Giáp hấp thụ đúng 66% sát thương cho tới khi cạn máu giáp.
- [x] Có Unit Test kiểm tra tỷ lệ hấp thụ sát thương của giáp và thông số vũ khí (`EconomyAndWeaponTests.cs`).
