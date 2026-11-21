# Epic: V-Strike Core Gameplay & Tactical Combat

> **Slug**: v-strike-core
> **Layer**: Core
> **GDD**: design/gdd/game-concept.md
> **Architecture Module**: CoreGameplay
> **Status**: Ready
> **Stories**: 6 stories created

## Overview

Triển khai khung cơ chế gameplay nền tảng cho V-Strike trên Unity 6 (URP, C#): từ điều khiển góc nhìn thứ nhất, bắn súng chiến thuật (tactical gunplay) với độ tán xạ theo vận tốc, bộ kỹ năng đặc vụ (khói/lướt), cơ chế đặt/gỡ Spike và bot AI đối kháng.

## Scope & Systems Covered

1. **Input & FPS Camera Controller** — Góc nhìn thứ nhất, điều khiển chuột, Pointer Lock, camera kick.
2. **Player Locomotion & Physics** — WASD, Shift đi bộ, nhảy, trạng thái vận tốc cho độ tán xạ đạn.
3. **Tactical Gunplay & Weapon Simulation** — Bắn đạn raycast, độ tán xạ động, độ giật hồi tâm, headshot 1-hit kill.
4. **Agent Abilities Framework** — Khối cầu khói (Smoke) chặn tia quét tầm nhìn và Lướt né nhanh (Dash).
5. **Spike & Round Lifecycle Manager** — Cơ chế nhặt/đặt Spike 4.0s, đếm ngược 45s, gỡ Spike 7.0s và điều kiện thắng/thua.
6. **AI Bot Navigation & Perception** — Bot tuần tra NavMesh, quan sát qua nón tầm nhìn, phản xạ có độ trễ và đấu súng.
7. **Tactical HUD & Feedback UI** — Tâm ngắm động co giãn, hit-marker vàng/đỏ, thanh máu/giáp/đạn.

## Stories

| ID | Title | Layer | Type | Estimate | Status | File |
|---|---|---|---|---|---|---|
| STORY-001 | First-Person Camera & Locomotion Controller | Foundation | Logic/Feel | M | Complete | `production/epics/v-strike-core/story-001-fps-controller.md` |
| STORY-002 | Tactical Gunplay & Dynamic Spread Simulation | Core | Logic/Feel | M | Complete | `production/epics/v-strike-core/story-002-tactical-gunplay.md` |
| STORY-003 | Agent Tactical Abilities (Smoke & Dash) | Core | Logic/Feel | M | Complete | `production/epics/v-strike-core/story-003-agent-abilities.md` |
| STORY-004 | Spike Plant & Defusal Round Lifecycle | Feature | Logic | M | Complete | `production/epics/v-strike-core/story-004-spike-mechanics.md` |
| STORY-005 | Tactical AI Bot Navigation & Perception | Feature | Logic | L | Complete | `production/epics/v-strike-core/story-005-ai-combat-bots.md` |
| STORY-006 | Tactical HUD, Reticle & Hit-Marker Feedback | Presentation | UI | S | Complete | `production/epics/v-strike-core/story-006-tactical-hud.md` |

## Definition of Done

- Toàn bộ 6 story được hoàn thiện, có unit/playmode test hoặc kiểm thử thực tế và đóng với `/story-done`.
- Các tiêu chí nghiệm thu (Acceptance Criteria) của từng story đều được kiểm chứng.
- Độ giật súng, độ tán xạ và kỹ năng mang lại cảm giác phản xạ mượt mà, chuẩn mực tactical shooter.
