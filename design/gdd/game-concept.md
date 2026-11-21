# Game Concept: V-Strike — Tactical Breach

*Created: 2026-11-21*
*Status: Approved (Validated via Playable Prototype `prototypes/v-strike/`)*
*Engine: Unity 6000.6.4f1 (URP, C#)*
*Project Stage: Concept / Systems Design*

---

## Elevator Pitch

> **V-Strike** là tựa game bắn súng góc nhìn thứ nhất (Tactical 3D FPS) thi đấu theo hiệp trên PC, nơi người chơi làm chủ cơ chế ngắm bắn chuẩn xác từng phát đạn (precision gunplay) kết hợp bộ kỹ năng đặc vụ chiến thuật (khói chắn tầm nhìn, lướt né cơ động) để chiếm lĩnh cứ điểm và thực hiện nhiệm vụ Đặt/Gỡ Spike nghẹt thở trước các đội bot AI tinh nhuệ.

---

## Core Identity

| Aspect | Detail |
| ---- | ---- |
| **Genre** | Tactical First-Person Shooter (Tactical FPS) / Round-based Defusal |
| **Platform** | PC (Windows 64-bit via Unity Standalone) |
| **Target Audience** | Người chơi yêu thích FPS hardcore, đề cao kỹ năng cá nhân, phản xạ headshot và tư duy chiến thuật |
| **Player Count** | Single-player đối đầu hệ thống AI Bot (3v3 / 5v5), kiến trúc mở sẵn sàng cho LAN/Client-Server |
| **Session Length** | 15 – 25 phút mỗi trận (13 hiệp thắng hoặc thể thức rút gọn Bo7/Bo9) |
| **Monetization** | None (Sản phẩm Portfolio chất lượng cao, mã nguồn mở chuyên nghiệp) |
| **Estimated Scope** | Medium (3 – 6 tháng phát triển lên bản phát hành hoàn chỉnh trên Unity 6) |
| **Comparable Titles** | Valorant (Riot Games), Counter-Strike 2 (Valve), Rainbow Six Siege (Ubisoft) |

---

## Core Fantasy

Người chơi hóa thân thành một **Đặc vụ Tác chiến Đỉnh cao (Elite Tactical Operative)** bước vào những cuộc đụng độ căng thẳng tột độ. Mỗi bước di chuyển, mỗi góc kê súng đều đòi hỏi sự tập trung cao độ; một quyết định ném khói chặn đường hay một cú lướt né xuất thần có thể đảo ngược tình thế, và một pha nhấp chuột chuẩn xác vào đầu đối phương mang lại cảm giác thỏa mãn tột cùng của sự tinh hoa cơ học (mechanical mastery).

---

## Unique Hook

> **"Bắn súng chiến thuật chuẩn mực Valorant, được tối ưu hóa cho trải nghiệm đối đầu bot thông minh ngoại tuyến và kiến trúc modular hoàn chỉnh trên Unity 6."**

- **Explainable in one sentence**: Kỹ năng tạo khoảng trống chiến thuật, nhưng súng đạn mới là thứ kết liễu đối thủ.
- **Novelty**: Hệ thống AI Bot mô phỏng trực tiếp phản xạ, góc kê, độ lệch tâm khi di chuyển và khả năng phối hợp kỹ năng như người chơi thật mà không cần kết nối máy chủ phức tạp.
- **Connection to Fantasy**: Không phụ thuộc vào đường truyền mạng lag hay gian lận (cheat), mang lại một đấu trường rèn luyện phản xạ và chiến thuật thuần khiết.

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics (Cảm xúc cốt lõi của người chơi)

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Challenge** (Thử thách & Làm chủ kỹ năng) | **1 (Cao nhất)** | Độ giật súng chân thực (recoil/spread), headshot 1 viên kết liễu, bot phản xạ sắc bén, thời gian hạ gục (TTK) cực ngắn. |
| **Sensation** (Cảm giác giác quan) | **2** | Đồ họa 3D Low-poly cel-shaded phong cách Valorant tương phản cao; âm thanh súng nổ đanh thép; tiếng chuông vàng (ding chime) giòn giã khi headshot; hiệu ứng khói động volumetric. |
| **Expression** (Tự do chiến thuật) | **3** | Phối hợp góc ném khói (Smoke lineups) và hướng lướt né (Dash vector) tạo nên các lối tiếp cận site đa dạng. |
| **Fantasy** (Nhập vai đặc vụ) | **4** | Ngoại hình đặc vụ riêng biệt với các đường nét nhận diện (silhouette) sắc nét, vũ khí góc nhìn thứ nhất mô phỏng chi tiết. |
| **Fellowship** (Tinh thần đồng đội) | **5** | Đội hình 3v3 hoặc 5v5 chia vai trò: Tiên phong (Duelist), Phòng thủ (Sentinel), Kiểm soát (Controller). |

### Key Dynamics (Hành vi nảy sinh từ gameplay)

1. **Kê góc & Dừng bước nhấp bắn (Counter-Strafing & Angle Holding)**: Người chơi học được phản xạ thả phím di chuyển hoặc bấm phím ngược hướng để đưa vận tốc về 0 trước khi bóp cò nhằm đạt độ chính xác 100%.
2. **Kiểm soát thông tin tầm nhìn (Information Warfare)**: Kỹ năng Smoke ép đối phương phải mạo hiểm bước qua "màn sương mù" chịu bất lợi về tầm nhìn hoặc phải chuyển hướng sang khu vực Site khác.
3. **Quản lý thời gian & Căng thẳng Spike (Clutch Pressure)**: Khi Spike được kích hoạt, âm thanh đếm ngược dồn dập buộc phe phòng thủ phải nhanh chóng quyết định: xông vào gỡ bom hay giữ súng cho hiệp sau.

### Core Mechanics (Hệ thống cốt lõi triển khai)

1. **Tactical Gunplay & Dynamic Spread**:
   * Hệ thống tính toán độ lệch đạn (spread cone) dựa trên trạng thái vận tốc: Đứng yên (0.003), Đi bộ chậm bằng Shift (0.006), Chạy nhanh (0.065), Nhảy trên không (0.12).
   * Phân chia vùng trúng đạn (Hitboxes): Đầu (Damage 150 - Headshot), Thân (Damage 36), Chân (Damage 28).
2. **Agent Utility & Ability Framework**:
   * *Smoke Dome*: Triển khai khối cầu khói chặn tia quét tầm nhìn (Raycast LOS blocker) trong 12 giây.
   * *Tactical Dash*: Gia tốc tức thì theo hướng di chuyển hiện tại trong 0.22 giây với thời gian hồi chiêu 8 giây.
3. **Objective Spike Defusal**:
   * Đặt Spike tại khu vực Site A hoặc Site B (thời gian giữ phím 4.0s).
   * Đếm ngược 45s kích nổ với tần số âm thanh tăng dần.
   * Gỡ Spike (thời gian giữ phím 7.0s, có chốt an toàn ở mốc 50%).
4. **Behavior Tree AI Navigation**:
   * Bot tuần tra theo điểm mốc (Waypoints), quan sát mục tiêu qua góc nón tầm nhìn (Vision Cone), phản xạ có độ trễ người (0.3s), biết kê góc chờ mục tiêu và tương tác với Spike.

---

## Core Loop

### Moment-to-Moment (Khoảnh khắc 10 – 30 giây)
- Di chuyển thận trọng qua các ngõ ngách, kiểm tra góc chết (clearing angles).
- Phát hiện bóng dáng đối thủ -> Lập tức dừng di chuyển -> Căn crosshair vào đầu -> Bóp cò nhấp nhả (tap-fire/burst).
- Nghe âm thanh hit-marker và tiếng headshot vang lên -> Lướt né hoặc đổi góc.

### Short-Term (Hiệp đấu 1 – 2 phút)
- **Giai đoạn chuẩn bị (15s)**: Mua sắm vũ khí, giáp, kỹ năng; di chuyển đến hàng rào phong tỏa.
- **Giai đoạn giao tranh (100s)**: Phe Tấn công tìm cách dùng khói mở đường vào Site A/B; phe Phòng thủ kê súng cản bước.
- **Giai đoạn Spike (45s)**: Bom được đặt -> Toàn bộ nhịp độ dồn về cuộc chiến bảo vệ hoặc giải cứu khu vực đặt bom.

### Session-Level (Trận đấu 15 – 25 phút)
- Hai đội thi đấu thể thức theo hiệp (đổi phe Tấn công / Phòng thủ sau một nửa số hiệp).
- Tích lũy kinh tế qua từng hiệp thắng/thua để mua các trang bị uy lực hơn (Rifle, Heavy Armor).
- Tổng kết trận đấu: Bảng điểm KDA, độ chính xác Headshot %, danh hiệu MVP.

---

## Game Pillars

### Pillar 1: Độ Chuẩn Xác Của Đường Đạn Là Danh Dự (Gunplay is King)
> Không có bất kỳ chiêu thức hay yếu tố ngẫu nhiên nào có thể thay thế được kỹ năng ngắm bắn chuẩn xác vào đầu đối thủ. Mọi phát bắn khi đứng yên đều phải trung thực 100% với crosshair.
* *Design Test*: Nếu đang cân nhắc một kỹ năng gây sát thương diện rộng tự động tìm mục tiêu, quy tắc này lập tức loại bỏ nó. Kỹ năng chỉ phục vụ việc hỗ trợ tầm nhìn và di chuyển, súng mới là công cụ hạ sát.

### Pillar 2: Không Gian Đọc Vị Rõ Ràng (Crystal Clarity)
> Hình ảnh phải tối ưu cho độ đọc tình huống trong mili-giây. Viền nhân vật sắc nét, màu sắc site tương phản rõ ràng, hiệu ứng khói và đạn bay minh bạch, không có các chi tiết thừa thãi làm rối mắt người chơi.
* *Design Test*: Khi chọn giữa đồ họa siêu thực nhiều bụi cát che mắt với phong cách Low-poly cel-shaded tương phản cao, ta dứt khoát chọn Low-poly cel-shaded.

### Pillar 3: Áp Lực Thời Gian Và Cân Não Khách Quan (Fair & High Stakes)
> Mọi sai lầm đều phải trả giá bằng một hiệp đấu thua, nhưng mỗi thất bại luôn là một bài học rõ ràng (đối phương kê góc tốt hơn, dùng khói thông minh hơn, hoặc phản xạ nhanh hơn).
* *Design Test*: Tuyệt đối không có cơ chế "máu tự hồi phục sau khi nấp" (Health regen); lượng máu và giáp mất đi là vĩnh viễn trong hiệp đấu đó.

### Anti-Pillars (Những gì trò chơi TUYỆT ĐỐI KHÔNG làm)
- **KHÔNG Run-and-Gun**: Vừa chạy nhảy vừa xả đạn sẽ bị phạt độ lệch tâm cực nặng.
- **KHÔNG Yếu tố "Pay-to-Win" hay kỹ năng gây sát thương phép bừa bãi**: Mọi người chơi và bot đều khởi đầu với cùng một bộ thông số công bằng.
- **KHÔNG Bản đồ mê cung phức tạp**: Bản đồ chỉ tập trung vào 2 Site chính với các đường nối chiến lược rõ ràng (chokepoints, corridors).

---

## Technical Specifications (Unity 6)

| Thành phần | Triển khai trong Unity |
| ---- | ---- |
| **Engine & Pipeline** | Unity 6 (6000.6.4f1) với Universal Render Pipeline (URP) |
| **Scripting Backend** | C# (.NET Standard 2.1), cấu trúc Clean Architecture & Assembly Definitions |
| **Input System** | Unity New Input System (`com.unity.inputsystem`) hỗ trợ Pointer Lock và Custom Bindings |
| **Pathfinding & AI** | Unity AI Navigation (`com.unity.ai.navigation`) trên NavMesh Surface |
| **Audio Architecture** | Unity AudioMixer chia các nhóm Master, Weapons, Abilities, Footsteps, UI Stingers |
| **Testing** | Unity Test Framework (UTF) cho EditMode (Math/Spread tests) và PlayMode (Controller/Spike tests) |
| **Target Specs** | 60 - 144 FPS mượt mà trên phần cứng tầm trung, thời gian nạp dưới 5 giây |

---

## Next Steps (Giai đoạn tiếp theo)

- [x] Tạo và kiểm thử thành công bản prototype Web 3D (`prototypes/v-strike/`)
- [x] Thiết lập cấu hình Unity 6 và Full Rigor trong `project.yaml`
- [x] Hoàn thiện Game Concept Document (`design/gdd/game-concept.md`)
- [ ] Phân rã hệ thống qua `/map-systems` để tạo danh mục `design/gdd/systems-index.md`
- [ ] Viết tài liệu chi tiết cho từng hệ thống:
  - `design/gdd/system-gunplay.md` (Độ giật, sát thương, đường đạn)
  - `design/gdd/system-abilities.md` (Smoke, Dash, Cooldown)
  - `design/gdd/system-spike-rules.md` (Thể thức hiệp, logic bom)
  - `design/gdd/system-ai-bot.md` (Cây hành vi AI, NavMesh)
- [ ] Khởi tạo khung thư mục dự án Unity chuẩn trong thư mục `Assets/`
