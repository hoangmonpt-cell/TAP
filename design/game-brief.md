# Game Brief: V-Strike

## In your words
game fps giống valorant
1. Chế độ: Đấu theo hiệp (Round-based): Đặt/Gỡ Spike hoặc diệt sạch bot, 1 mạng mỗi hiệp
2. Kỹ năng: Kết hợp 2 kỹ năng đặc trưng (1 chiêu dựng khói che tầm nhìn + 1 chiêu lướt/dịch chuyển) cùng súng
3. Đối thủ: Đấu với AI Bot (3v3 chia 2 phe Tấn công / Phòng thủ, bot biết đi tuần và đấu súng)
4. Cảm giác: Tactical hardcore: Đứng yên bắn chuẩn, độ giật cao, headshot kết liễu nhanh (TTK thấp), có thanh giáp
5. Đồ họa: 3D Low-poly phong cách Valorant (Màu sắc tươi sáng, khu vực đặt bom A/B rõ ràng)

**Pitch:** Một tựa game FPS chiến thuật 3D theo hiệp nơi bạn phối hợp kỹ năng đặc vụ (khói, lướt) cùng những pha đấu súng headshot chuẩn xác để gỡ bom và hạ gục đội bot đối phương. *(inferred (strong))*

**Genre:** first-person-shooter, competitive-multiplayer

**Controls:** WASD di chuyển, Chuột ngắm và bắn, R nạp đạn, Shift đi chậm (bắn chuẩn), Space nhảy, E kỹ năng Khói (Smoke), Q kỹ năng Lướt (Dash), F nhặt/gỡ Spike. *(guessed)*

**Question:** Cảm giác ngắm bắn góc nhìn thứ nhất (FPS) kết hợp kỹ năng khói/lướt và cơ chế đặt/gỡ bom chiến thuật trên nền web 3D có đủ cuốn hút và mượt mà trong một hiệp đấu ngắn không? *(inferred (strong))*

**Hooks:** Đấu súng góc nhìn thứ nhất 3D đòi hỏi dừng lại ngắm bắn chính xác (tactical gunplay), kết hợp linh hoạt chiêu che tầm nhìn (Smoke screen) và tái định vị (Dash) để chiếm site đặt bom đối đầu với bot.

**Intent:**

## Look and references
- Look: 3D Low-poly phong cách Valorant; tông màu tươi sáng, tương phản rõ rệt; sàn đấu góc cạnh sạch sẽ với 2 khu vực đặt bom Site A (xanh ngọc) và Site B (cam vàng); vũ khí hiển thị góc nhìn thứ nhất góc dưới màn hình; crosshair sắc nét có hit-marker khi bắn trúng; kẻ địch hiển thị viền đỏ nổi bật; every figure drawn, no emoji, no plain circles.
- References: Valorant (tactical shooting, spike defusal, smoke/dash agent abilities), Counter-Strike (round-based bomb defusal, recoil mechanic).
- View: 3D · Camera: first-person (FPS), mouse-look with pointer lock.

## First minute
Người chơi bắt đầu ở khu vực Spawn của phe Phòng thủ/Tấn công, cầm khẩu rifle và đầy đủ 2 kỹ năng. Đồng hồ đếm ngược chuẩn bị kết thúc, người chơi di chuyển qua hành lang dẫn tới Site A, nhấn Q để lướt nhanh qua góc nghẽn (choke point), ném khói E chắn tầm nhìn của bot địch đang kê súng. Một bot đối thủ lao ra, người chơi dừng bước, căn crosshair vào đầu đối thủ và nhấp bắn: âm thanh hit-confirm và âm báo headshot vang lên báo hiệu hạ gục.

## Challenge
Bot phản xạ nhanh và kê góc hiểm tại các ngách vào site; nếu vừa chạy vừa bắn độ lệch tâm cực lớn khiến đạn bay trượt. Người chơi phải căn góc, dùng kỹ năng tạo lợi thế địa hình và gỡ bom trước khi hết giờ.

## Core loop
- Mua/Chuẩn bị súng và kỹ năng đầu hiệp → Di chuyển, kê góc và dùng kỹ năng (khói, dash) chiếm lĩnh khu vực đặt bom.
- Đấu súng tiêu diệt đối phương hoặc đặt/gỡ Spike thành công.
- Nhận điểm hiệp đấu và tài nguyên để bắt đầu hiệp kế tiếp.

## Goal & fail state
- Thắng hiệp bằng cách tiêu diệt toàn bộ bot đối phương HOẶC gỡ thành công Spike (khi phòng thủ) / bảo vệ Spike nổ (khi tấn công).
- Thất bại khi toàn bộ thành viên phe mình bị hạ gục hoặc Spike nổ/hết giờ mà chưa hoàn thành mục tiêu.

## Features
- [x] Điều khiển góc nhìn thứ nhất (FPS Controller) với cơ chế Pointer Lock, di chuyển WASD, nhảy, đi bộ giảm độ giật.
- [x] Hệ thống bắn súng chiến thuật: Độ giật khi di chuyển so với đứng yên, thay đạn, hiển thị HUD máu/giáp/đạn, hit-marker âm thanh khi trúng đích và headshot.
- [x] 2 kỹ năng đặc vụ: Phủ khối cầu khói (Smoke sphere che tầm nhìn) và Lướt né nhanh (Tactical Dash).
- [x] Đấu trường 3D Low-poly thu nhỏ gồm 2 khu vực Site A, Site B và các góc kê (angles, choke points).
- [x] Hệ thống AI Bot (tuần tra, phát hiện mục tiêu theo tầm nhìn, dừng lại bắn, biết đặt hoặc gỡ bom).
- [x] Cơ chế hiệp đấu và Spike (Cài đặt bom, đếm ngược thời gian kích nổ, tương tác gỡ bom).

## Your systems
- FPS controller & Gunplay · in the slice
- Agent Abilities (Smoke, Dash) · in the slice
- AI Bots (Patrol, Aim, Fire) · in the slice
- Spike Plant & Defusal · in the slice
- Round manager & Scoreboard · in the slice
- Economy shop & weapon buy · thin stand-in *(guessed)*

## Keep

## Avoid
- Sao chép nguyên vẹn mô hình nhân vật hoặc bản đồ có bản quyền của Riot Games.
- Chế độ nhiều người chơi qua mạng phức tạp (chỉ tập trung local client với bot thông minh).

## Out of scope
- Máy chủ online nhiều người chơi (Online multiplayer netcode) → needs a server: not built yet
- Hệ thống xếp hạng (Ranked matchmaking) → needs a server: not built yet
- Hệ thống mua skin súng và nhân vật nâng cao → later

## Build order
1. Dựng nền tảng Three.js: Camera FPS (PointerLock), phòng đấu trường 3D gồm hành lang và 2 khu vực Site A / B.
2. Hệ thống vũ khí góc nhìn thứ nhất, bắn đạn raycast, độ giật theo trạng thái di chuyển, crosshair và âm thanh/hiệu ứng hit-marker.
3. Kỹ năng đặc vụ: Smoke ball che tầm nhìn và Dash tái định vị.
4. Hệ thống AI Bot đối kháng và logic phe Tấn công / Phòng thủ.
5. Cơ chế Spike (đặt/gỡ bom), đồng hồ đếm ngược và kết thúc hiệp đấu (Round End / Win / Loss).

---
**Kill condition:** Nếu điều khiển camera góc nhìn thứ nhất và cảm giác đấu súng trên trình duyệt bị giật lag, thiếu chính xác sau 2 lần tinh chỉnh.

**Who it's for / what they feel:** Dành cho người chơi yêu thích thể loại bắn súng chiến thuật Valorant/CS, muốn trải nghiệm cảm giác đấu súng phản xạ nhanh, tính toán góc ngắm và kỹ năng ngay trên web.

**Games you love / don't:** Thích Valorant (chiến thuật, kỹ năng đặc vụ tạo đột biến, headshot đã tay); không thích game bắn súng chạy nhảy xả đạn bừa bãi.
