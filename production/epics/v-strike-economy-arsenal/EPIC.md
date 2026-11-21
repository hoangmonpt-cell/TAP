# Epic: V-Strike Economy & Tactical Weapon Arsenal

> **Slug**: `v-strike-economy-arsenal`  
> **Layer**: `Feature`  
> **System**: `Round Economy & Weapon Arsenal`  
> **Source GDD**: `design/gdd/systems-index.md` (System #9) & `design/gdd/game-concept.md`  
> **Created**: 2026-11-21  
> **Status**: In Progress  

---

## 1. Overview & Objective

Epic này hiện thực hóa toàn bộ hệ thống kinh tế thi đấu chiến thuật (Round Economy) và kho vũ khí đa dạng (Weapon Arsenal) chuẩn mực Valorant, được điều khiển trực tiếp qua giao diện Mua sắm (Buy Menu UI Toolkit) đầu mỗi hiệp đấu.

Mục tiêu chính:
1. **Nền kinh tế hiệp đấu công bằng & áp lực**: Cơ chế thưởng/phạt tiền minh bạch, tạo ra các hiệp đấu Eco (súng lục), Force Buy (nửa tiền), và Full Buy (Vandal/Phantom + Giáp nặng + Full kỹ năng).
2. **Kho vũ khí đa năng**: Mở rộng từ 1 khẩu Vandal lên đầy đủ 6 phân khúc vũ khí (Sidearm, SMG, Shotgun, Rifle, Sniper, Heavy) và 2 cấp độ giáp bảo vệ.
3. **Giao diện Buy Phase chuẩn Valorant**: Cho phép người chơi nhấn phím `B` trong thời gian chuẩn bị để duyệt súng, xem bảng so sánh chỉ số damage/fire rate thời gian thực, mua giáp và theo dõi tiền của đồng đội.

---

## 2. Scope & Stories Breakdown

| Story ID | Title | Scope | Test Type |
|---|---|---|---|
| `STORY-007` | Round Economy & Credit Ledger | Quản lý tiền Credits ($800 pistol, $3000 win, $1900 loss, $200 kill, cap $9000) | Logic / Unit Tests |
| `STORY-008` | Expanded Weapon Arsenal Data | Catalog ScriptableObjects cho Classic, Ghost, Sheriff, Spectre, Phantom, Operator | Data / EditMode Tests |
| `STORY-009` | Buy Menu UI Toolkit & Controller | Giao diện Buy Phase theo ảnh tham chiếu, hỗ trợ phím B, mua súng/giáp và trừ tiền | UI / Integration |

---

## 3. Economic Rules & Tuning Knobs

* **Initial Credits (Round 1 / Halftime)**: $800
* **Round Win Credits**: $3,000
* **Round Loss Base**: $1,900
* **Loss Streak Increments**: +$500 cho mỗi round thua liên tiếp (tối đa $2,900)
* **Spike Plant Bonus**: +$300 cho toàn đội Attacker
* **Kill Reward**: +$200 cho người hạ gục
* **Max Credit Cap**: $9,000
* **Shield Armor Values**:
  * Light Shield: ¤400 -> +25 Shield HP (Hấp thụ 66% sát thương)
  * Heavy Shield: ¤1,000 -> +50 Shield HP (Hấp thụ 66% sát thương)

---

## 4. Weapon Catalog Specification

| Category | Weapon | Cost | Mag | Head Dmg | Body Dmg | Leg Dmg | Fire Rate | Special |
|---|---|---|---|---|---|---|---|---|
| **Sidearms** | Classic | ¤0 | 12 | 78 | 26 | 22 | 0.148s | 3-round burst right-click |
| | Frenzy | ¤450 | 13 | 78 | 26 | 22 | 0.100s | Full auto micro-smg |
| | Ghost | ¤500 | 15 | 105 | 30 | 25 | 0.148s | Silenced, 1-tap unarmored |
| | Sheriff | ¤800 | 6 | 160 | 55 | 47 | 0.250s | 1-tap headshot mọi giáp |
| **SMGs** | Spectre | ¤1,600 | 30 | 78 | 26 | 22 | 0.075s | Silenced run & gun |
| **Shotguns**| Bucky | ¤900 | 5 | 40/pellet | 20/pellet | 15/pellet | 0.900s | 15 pellets spread |
| **Rifles** | Phantom | ¤2,900 | 30 | 156/140 | 39/35 | 33/29 | 0.091s | Silenced, tracerless |
| | Vandal | ¤2,900 | 25 | 160 | 40 | 34 | 0.105s | Flat damage all ranges |
| **Snipers** | Operator | ¤4,700 | 5 | 255 | 150 | 120 | 1.333s | 1-shot body kill, dual zoom |

---

## 5. Architectural Alignment & Dependencies

* `VStrike.Economy.EconomyManager` liên kết với `VStrike.Round.RoundManager` qua các sự kiện `OnRoundStarted`, `OnRoundEnded`, `OnPlayerKill`.
* `VStrike.UI.BuyMenuController` lắng nghe Input `KeyCode.B` khi `RoundManager.CurrentState == RoundState.BuyPhase`.
* Tận dụng `UIDocument` và `PanelSettings` sẵn có trong scene để render popup Buy Menu đè lên Tactical HUD một cách mượt mà.
