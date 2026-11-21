# Systems Index: V-Strike — Tactical Breach

> **Status**: Approved
> **Created**: 2026-11-21
> **Last Updated**: 2026-11-21
> **Source Concept**: design/gdd/game-concept.md
> **Engine**: Unity 6000.6.4f1 (URP, C#)

---

## Overview

V-Strike: Tactical Breach xây dựng một trải nghiệm bắn súng góc nhìn thứ nhất (Tactical 3D FPS) đề cao độ chính xác cơ học và tư duy chiến thuật. Kiến trúc trò chơi xoay quanh 3 trụ cột thiết kế: **Gunplay is King** (Độ chính xác đường đạn là tối thượng), **Crystal Clarity** (Hình ảnh và âm thanh phản xạ tức thì, không nhiễu loạn), và **Fair & High Stakes** (Áp lực đặt/gỡ Spike và không hồi máu tự động).

Phạm vi cơ học của trò chơi bao gồm 12 hệ thống được tổ chức theo 5 tầng kiến trúc phụ thuộc. Trong đó, 9 hệ thống thuộc phân tầng MVP thiết lập toàn bộ vòng lặp cơ bản: di chuyển, kê góc ngắm bắn, kích hoạt chiêu thức khói/lướt, tương tác mục tiêu Spike và giao chiến với các đội bot AI có phản xạ như người chơi thật trên nền tảng Unity 6.

---

## Systems Enumeration

| # | System Name | Category | Priority | Status | Design Doc | Depends On |
|---|-------------|----------|----------|--------|------------|------------|
| 1 | Input & First-Person Camera | Core | MVP | Not Started | — | — |
| 2 | Player Locomotion & Physics | Core | MVP | Not Started | — | Input & First-Person Camera |
| 3 | Audio Architecture & Spatial SFX (inferred) | Audio | MVP | Not Started | — | — |
| 4 | Tactical Gunplay & Weapon Simulation | Gameplay | MVP | Not Started | — | Input & First-Person Camera, Player Locomotion & Physics |
| 5 | Health, Armor & Damage Dispatcher (inferred) | Gameplay | MVP | Not Started | — | — |
| 6 | Agent Abilities Framework | Gameplay | MVP | Not Started | — | Player Locomotion & Physics |
| 7 | Spike & Round Lifecycle Manager | Gameplay | MVP | Not Started | — | Health, Armor & Damage Dispatcher |
| 8 | Behavior Tree AI Navigation & Perception | Gameplay | MVP | Not Started | — | Player Locomotion & Physics, Tactical Gunplay & Weapon Simulation, Health, Armor & Damage Dispatcher |
| 9 | Round Economy & Weapon Arsenal (inferred) | Economy | Vertical Slice | Not Started | — | Spike & Round Lifecycle Manager, Tactical Gunplay & Weapon Simulation |
| 10 | Tactical HUD & Hit-Feedback UI (inferred) | UI | MVP | Not Started | — | Tactical Gunplay & Weapon Simulation, Health, Armor & Damage Dispatcher, Agent Abilities Framework |
| 11 | Match Scoreboard & Result Screen (inferred) | UI | Vertical Slice | Not Started | — | Spike & Round Lifecycle Manager |
| 12 | Settings & Controls Config (inferred) | Meta | Alpha | Not Started | — | Input & First-Person Camera, Audio Architecture & Spatial SFX |

---

## Categories

| Category | Description | Typical Systems |
|----------|-------------|-----------------|
| **Core** | Các hệ thống nền tảng xử lý góc nhìn, điều khiển và tương tác vật lý | Input & First-Person Camera, Player Locomotion & Physics |
| **Gameplay** | Các hệ thống cơ chế mang lại tính thi đấu và trải nghiệm cốt lõi | Tactical Gunplay, Health & Damage, Agent Abilities, Spike & Round Lifecycle, AI Navigation |
| **Economy** | Quản lý kinh tế và tài nguyên trang bị qua các hiệp | Round Economy & Weapon Arsenal |
| **UI** | Giao diện hiển thị trực quan thông tin và phản hồi giác quan | Tactical HUD & Hit-Feedback, Match Scoreboard & Result Screen |
| **Audio** | Hệ thống định vị không gian và âm thanh phản hồi xúc giác | Audio Architecture & Spatial SFX |
| **Meta** | Cấu hình trải nghiệm ngoài vòng lặp thi đấu trực tiếp | Settings & Controls Config |

---

## Priority Tiers

| Tier | Definition | Target Milestone | Design Urgency |
|------|------------|------------------|----------------|
| **MVP** | 9 hệ thống cốt lõi bắt buộc để kiểm chứng vòng lặp bắn súng, kỹ năng và đặt/gỡ Spike với bot | Bản chơi được đầu tiên (First Playable) | Thiết kế & Lập trình ĐẦU TIÊN |
| **Vertical Slice** | Bổ sung hệ thống Mua sắm kinh tế (Buy Phase) và Bảng điểm thi đấu hoàn chỉnh | Bản Demo hoàn chỉnh 1 map | Thiết kế & Lập trình THỨ HAI |
| **Alpha** | Hệ thống cài đặt âm lượng, độ nhạy chuột và cấu hình phím tùy biến | Hoàn thiện tính năng | Thiết kế & Lập trình THỨ BA |
| **Full Vision** | Mở rộng hệ thống đặc vụ (Agent roster), bản đồ bổ sung, vũ khí nâng cao | Phát hành hoàn chỉnh | Thiết kế khi cần thiết |

---

## Dependency Map

### Foundation Layer (Không phụ thuộc hệ thống khác)
1. **Input & First-Person Camera** — Nền tảng tiếp nhận chuột/bàn phím, khóa con trỏ (PointerLock) và định vị góc nhìn mắt nhân vật.
2. **Audio Architecture & Spatial SFX** — Bộ trộn AudioMixer và hệ thống định vị âm thanh 3D cho toàn bộ trò chơi.
3. **Health, Armor & Damage Dispatcher** — Khung dữ liệu lượng máu, giáp và quy tắc trừ sát thương độc lập.

### Core Layer (Phụ thuộc tầng Foundation)
1. **Player Locomotion & Physics** — Phụ thuộc `Input & First-Person Camera` để nhận diện hướng di chuyển theo góc quay camera.
2. **Tactical Gunplay & Weapon Simulation** — Phụ thuộc `Input & First-Person Camera` (hướng bắn raycast) và `Player Locomotion & Physics` (lấy vận tốc tính độ giật/tán xạ đạn).
3. **Agent Abilities Framework** — Phụ thuộc `Player Locomotion & Physics` (kỹ năng Dash truyền lực đẩy gia tốc nhân vật).

### Feature Layer (Phụ thuộc tầng Core)
1. **Spike & Round Lifecycle Manager** — Phụ thuộc `Health, Armor & Damage Dispatcher` để xác định điều kiện quét sạch phe đối phương hoặc hết giờ.
2. **Behavior Tree AI Navigation & Perception** — Phụ thuộc `Player Locomotion & Physics` (NavMesh agent), `Tactical Gunplay` (AI bắn súng) và `Health & Damage` (AI nhận sát thương).
3. **Round Economy & Weapon Arsenal** — Phụ thuộc `Spike & Round Lifecycle Manager` (nhận thưởng tiền theo kết quả hiệp) và `Tactical Gunplay` (cấp phát loại súng).

### Presentation Layer (Phụ thuộc tầng Feature & Core)
1. **Tactical HUD & Hit-Feedback UI** — Hiển thị crosshair động từ `Tactical Gunplay`, chỉ số máu/giáp từ `Health & Damage`, biểu tượng chiêu từ `Agent Abilities`.
2. **Match Scoreboard & Result Screen** — Hiển thị tỷ số hiệp đấu và KDA từ `Spike & Round Lifecycle Manager`.

### Polish Layer (Phụ thuộc toàn bộ hệ thống)
1. **Settings & Controls Config** — Tác động vào thông số độ nhạy chuột của `Input` và âm lượng của `Audio`.

---

## Bottlenecks & High-Risk Systems

1. **Tactical Gunplay & Weapon Simulation**:
   * *Mức độ rủi ro*: **Rất cao (Critical)**.
   * *Nguyên nhân*: Chi phối trực tiếp trụ cột "Gunplay is King". Nếu thuật toán tính độ tán xạ khi di chuyển so với đứng yên không mượt mà, cảm giác bắn sẽ bị hỏng hoàn toàn.
2. **Behavior Tree AI Navigation & Perception**:
   * *Mức độ rủi ro*: **Cao (High)**.
   * *Nguyên nhân*: Yêu cầu thuật toán quét tầm nhìn nón (Vision Cone) phải kiểm tra va chạm thể tích khói (Smoke sphere obstruction) để bot không bắn xuyên khói gian lận.

---

## Recommended Design Order

| Order | System Name | Priority | Layer | Responsible Agent | Est. Effort |
|-------|-------------|----------|-------|-------------------|-------------|
| 1 | Input & First-Person Camera | MVP | Foundation | game-designer | S (1 session) |
| 2 | Player Locomotion & Physics | MVP | Core | game-designer | S (1 session) |
| 3 | Health, Armor & Damage Dispatcher | MVP | Foundation | systems-designer | S (1 session) |
| 4 | Tactical Gunplay & Weapon Simulation | MVP | Core | combat-designer | M (2-3 sessions) |
| 5 | Agent Abilities Framework | MVP | Core | combat-designer | M (2-3 sessions) |
| 6 | Spike & Round Lifecycle Manager | MVP | Feature | systems-designer | M (2-3 sessions) |
| 7 | Behavior Tree AI Navigation & Perception | MVP | Feature | ai-designer | L (4+ sessions) |
| 8 | Tactical HUD & Hit-Feedback UI | MVP | Presentation | ui-designer | S (1 session) |
| 9 | Audio Architecture & Spatial SFX | MVP | Foundation | audio-designer | S (1 session) |
| 10 | Round Economy & Weapon Arsenal | Vertical Slice | Feature | economy-designer | M (2-3 sessions) |
| 11 | Match Scoreboard & Result Screen | Vertical Slice | Presentation | ui-designer | S (1 session) |
| 12 | Settings & Controls Config | Alpha | Polish | lead-programmer | S (1 session) |
