# Story: Round Economy & Credit Ledger

> **ID**: `STORY-007`  
> **Epic**: `v-strike-economy-arsenal`  
> **Layer**: `Feature`  
> **System**: `Round Economy`  
> **Created**: 2026-11-21  
> **Status**: Complete  

---

## 1. Description

Hiện thực hóa bộ xử lý kinh tế thi đấu chiến thuật `EconomyManager.cs`:
- Quản lý số dư Credits cho người chơi và bot.
- Cộng thưởng $800 khởi điểm, $3000 khi thắng hiệp, $1900 khi thua hiệp (+ $500 mỗi round thua liên tiếp tới max $2900).
- Thưởng $200 cho mỗi mạng hạ gục và $300 cho toàn đội khi đặt Spike thành công.
- Khống chế trần tiền tối đa $9,000.
- Cung cấp API `TryPurchase(int cost)` và tính toán `MinNextRoundCredits` (số tiền tối thiểu đảm bảo nhận được ở hiệp sau).

---

## 2. Acceptance Criteria

- [x] Khởi tạo ván đấu với số dư $800.
- [x] Mua vật phẩm thành công khi đủ tiền, trừ đúng số Credits và từ chối khi không đủ tiền.
- [x] Nhận đúng tiền thưởng khi thắng ($3000) hoặc thua ($1900 + loss streak).
- [x] Không bao giờ vượt quá $9000 khi nhận thưởng.
- [x] Có bộ Unit Test xác thực toàn bộ logic số học trên (`EconomyAndWeaponTests.cs`).
