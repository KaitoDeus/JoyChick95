# Product Requirements Document (PRD) — JoyChick 95

| Field | Specification |
| :--- | :--- |
| **Document ID** | `JC95-PRD-001` |
| **Product Title** | **JoyChick 95** |
| **Owner / Solo Dev** | `KaitoDeus` |
| **Framework Applied** | Synthesized from GitHub BA/PM skills (`pm-skills/deliver-prd`, `awesome-copilot/prd`, `business-requirements-analyst`, `ba-kit`) |
| **Release Scope** | `v0.1 MVP` (Months 1–3: 3 Crew Departments) → `v0.2 Phase 2` (Months 4–6: Daily Duties, Kids Party, HCMC Events, `MANAGER`) |
| **Target Platform** | Unity 2D (URP / C#) → **WebGL on Custom Domain** (Brotli `.br`, `IndexedDB`, `≤ 35–40 MB`) |
| **Last Updated** | `2026-12-05` |
| **Linked Artifacts** | [`SRS.md`](./SRS.md) · [`FRD.md`](./FRD.md) · [`USER_STORIES.md`](./USER_STORIES.md) · [`BPMN.md`](./BPMN.md) · [`DESIGN.md`](./DESIGN.md) |

---

## 1. Executive Summary & Product Vision

### 1.1. Product Statement
For fans of cozy yet hectic 2D restaurant simulation games and QSR store staff interested in multi-station coordination, **JoyChick 95** is a **2D 16-bit Pixel Art Top-Down, multi-floor fried-chicken store operations simulator** running directly on the web (`Unity WebGL`). Unlike flat single-screen cooking games that reduce kitchen work to tapping one counter, **JoyChick 95** authentically models a multi-story street-front townhouse layout (`GROUND FLOOR`, `UPPER FLOOR`, one-way `KITCHEN`, `DRY STORAGE ROOM`, and Phase-2 `PARTY ROOM`), `FIFO` cold/dry supply, pressure-frying & `60-minute Holding Time` discipline, `F-S-C` quality scoring, and AI Crew shift handoffs across **14 real-world shift roster stations**.

### 1.2. Strategic Pillars
1. **Authentic Multi-Floor Spatial Simulation:** Ground Floor speed (Counters, Stairs, One-Way Kitchen) + Upper Floor hospitality (`SERVICE STATION`, `SINK`, `DRY STORAGE ROOM`, `PARTY ROOM`), simulated simultaneously in a single Unity Scene without WebGL scene-reload stalls.
2. **100% Copyright-Safe Original Parody:** Original **`JoyChick 95`** brand, **Baby Chick Chef** mascot, brick-red **`95`** plaque, `#211314` / `#FFF6E5` 16-bit palette, and custom sprite/audio assets — strictly free of external trademarks or proprietary F&B brand names.
3. **Browser-First Accessibility (`WebGL Custom Domain`):** Launches cleanly on a custom domain with `≤ 35–40 MB` initial payload, Brotli compression, `VT323` crisp Vietnamese/English pixel typography, Audio Autoplay gating, and `IndexedDB` local saves.
4. **De-Risked Solo-Dev Architecture:** Modular `IInteractable`, `ScriptableObject`, and `StaffAgent`/`Department` boundaries allow the Month 1–3 `MVP` (Crew loop) to ship reliably while reserving clean extension hooks for Month 4–6 `Phase 2` (`MANAGER`, `DailyDuty`, Events).

---

## 2. Problem Statement & Opportunity

| Current Gap in Casual Kitchen Simulators | How `JoyChick 95` Solves It |
| :--- | :--- |
| Most browser cooking sims abstract the kitchen into a single static bar with no cold storage, thawing, resting, or holding-expiration risks. | Models true one-way kitchen stations (`WALK-IN FREEZER` → `THAWING CABINET` → `BREADING TABLE` → `FRYER 1–4` → Hot-Holding `60m` → `Waste` vs `PC PASS-THROUGH`). |
| Multi-floor stores are rare in 2D WebGL due to scene-switching pauses and lost off-screen AI state. | Uses spatial floor offsets inside **one Unity Scene** (`Cinemachine Confiner`) plus `Dumbwaiter` & `Stair` traversal and off-screen floor alert badges. |
| Many solo indie prototypes fail WebGL deployment due to blurry pixel art, missing Vietnamese glyphs, broken Autoplay audio, or oversized builds. | Enforces hard engineering & product release gates (`PPU`, `Point` filtering, `VT323` Vietnamese TMP glyphs, click-gated `AudioContext`, `≤ 40 MB` Brotli). |

---

## 3. Target Personas & Jobs-to-be-Done (JTBD)

| Persona | Profile | Primary Motivation (JTBD) | Key Journeys in `JoyChick 95` |
| :--- | :--- | :--- | :--- |
| **P1 — Crew Roleplayer / Casual Sim Gamer** | Enjoys *Overcooked*-style station multitasking and 16-bit top-down pixel aesthetics in a browser with zero install. | *When I have a 10–15 minute break, I want to pick a station (`FRYMAN`, `CA 1`, `DINING`), feel the lunch rush, and beat the shift `F-S-C` target without complex controls.* | `PLAY` → Pick Dept & Station → Dress in `STAFF ROOM` → Operate Shift → View `F-S-C` Scorecard. |
| **P2 — QSR Insider / Store Ops Enthusiast** | Familiar with multi-station shift rosters (`COUNTER`, `DINING`, `KITCHEN`), `FIFO`, oil filtering, and `Waste` audits. | *When managing a simulated store, I want authentic details — key-locked dry storage, 3-bay sink sanitize order, `HOLDING TIME` expiry, and U-shape `>=10` party layouts — to matter.* | Pull `BREAKER PANEL`, enforce `FIFO`, dump expired `Holding Time` to save `F` score, host `PARTY ROOM` events (P2). |
| **P3 — Solo Developer (`KaitoDeus`)** | Building first full Unity 2D URP → WebGL commercial-grade indie project cleanly in staged milestones. | *When progressing from Month 0 analysis into Unity C#, I want unambiguous specs, closed wireframes, and zero invented rules so code refactors stay minimal.* | Vertical slice per `StationCode`, monthly WebGL smoke builds, open-question resolution before coding `CC`/`CP`/`GS`/`HDT`. |

---

## 4. Product Goals & Measurable Success Metrics (KPIs)

| Goal ID | Objective | Metric / Acceptance Target | Release Gate |
| :--- | :--- | :--- | :--- |
| **`PRD-G1`** | Deliver frictionless bilingual web onboarding (`VI` / `EN`) | 100% of 5 pre-shift screens (`Main`, `PLAY` 2-step, `OPTION`, `CREDITS`, `QUIT`) verified in `prototype/index.html` and ported identically to Unity Canvas with `VT323` Vietnamese glyphs. | `MVP` (Month 1) |
| **`PRD-G2`** | Deliver authentic multi-floor Crew gameplay across all 3 Crew departments | Complete end-to-end `OrderTicket` loop across `COUNTER` ↔ `KITCHEN` ↔ `DINING` (`Ground Floor` & `Upper Floor`) with `15–17` concurrent NPCs/Crew running at **≥ 60 FPS**. | `MVP` (Month 3) |
| **`PRD-G3`** | Enforce QSR quality & hygiene mechanics (`F-S-C` & `Waste`) | Frying (`9–11s` scaled + toss/filter), `60m` scaled `Holding Time` expiry → `Waste`, 3-pouch Dining sanitizing, and clean `End-of-Shift` `F-S-C` summary. | `MVP` (Month 3) |
| **`PRD-G4`** | Guarantee production-ready WebGL Custom Domain performance | Initial Brotli (`.br`) payload **≤ 35–40 MB**; zero unmuted Autoplay browser exceptions; `IndexedDB` save survives **100%** of `F5` reloads across Chrome, Edge, and Firefox. | `MVP` (Monthly Smoke Build) |
| **`PRD-G5`** | Unlock Depth & Replayability via Events and `MANAGER` Progression | Playable `PARTY DECOR` (`<10` Standard vs `>=10` U-Shape `PARTY ROOM`), `2NDTC`, `MASCOT`, Saigon Rain delivery surge, `F-S-C` Audit, and `MANAGER` Roster/P&L mode with zero Crew refactor. | `Phase 2` (Months 4–6) |

---

## 5. Product Scope, Phasing & Non-Goals

### 5.1. Release Phase Partitioning

| Capability / Module | `MVP` (Months 1–3) | `Phase 2` (Months 4–6) | Explicit Non-Goal / Deferred |
| :--- | :---: | :---: | :--- |
| **5-Screen Bilingual Pixel Menu & Settings** | **In Scope** (`Prototype Ready`) | Maintained | Cloud account sync / OAuth login |
| **`COUNTER`, `DINING`, `KITCHEN` Stations** | **In Scope** *(TBD full 14 vs core subset)* | All 14 stations complete | Voice chat or online co-op multiplayer |
| **Multi-Floor Store (`Floor 1`, `Floor 2`, `Kitchen`, `Dry Storage`)** | **In Scope** | Extended (`PARTY ROOM` active, `LAB` status TBD) | Real-world street map navigation outside store |
| **Facility Gates (`STAFF ROOM`, `BREAKER PANEL`, `3-Bay Sink`, `KEY` Doors)** | **Core Pre/Post-Shift Gates** | Audit ties directly to `C` score | Physics-based ragdoll / destructive props |
| **Crew AI (`TaskQueueManager` + `NavMeshPlus`)** | **In Scope** (`isClaimed = true`) | Enhanced with `MANAGER` Aura | External LLM dialogue generation |
| **`MANAGER` Role, Roster Scheduling & P&L** | **Locked Card (`In Development`)** | **In Scope** | Multi-branch Area Manager empire map |
| **`DailyDuty` (`PARTY DECOR`, `2NDTC`, `MASCOT`) & HCMC Events** | **Excluded** | **In Scope** (inc. `<10` / `>=10` U-Shape Party) | Native Android / iOS App Store packaging |

---

## 6. Month-0 Baseline Asset & Artifact Readiness Inventory

Every downstream sprint builds directly on completed Month-0 visual, spatial, and specification assets:

| Artifact Category | Current Verified Assets | Coverage Status |
| :--- | :--- | :--- |
| **Interactive UI Prototype** | [`prototype/index.html`](./prototype/index.html) (`Menu`, `PLAY`, `OPTION`, `CREDITS`, `QUIT`, `VT323`) | **100% Locked (`MVP Ready`)** |
| **Design Tokens & Character Sheets** | [`DESIGN.md`](./DESIGN.md) + **8 Male/Female Crew 3-view Turnaround Sheets** (`COUNTER` 2, `DINING` 2, `KITCHEN` Regular 2, `KITCHEN` Master Chef 2) | **100% Complete (`assets/characters/*`)** |
| **Multi-Floor Spatial Wireframes** | **6 Wireframes:** [`floor1_ground_wireframe_v1.png`](./assets/maps/floor1_ground_wireframe_v1.png), [`floor2_upper_wireframe_v1.png`](./assets/maps/floor2_upper_wireframe_v1.png), [`kitchen_wireframe_v1.png`](./assets/maps/kitchen_wireframe_v1.png), [`dry_storage_wireframe_v1.png`](./assets/maps/dry_storage_wireframe_v1.png), [`party_room_wireframe_v1.png`](./assets/maps/party_room_wireframe_v1.png), [`party_room_u_shape_v1.png`](./assets/maps/party_room_u_shape_v1.png) | **Floor 1, Floor 2, Party Room (`V1` & `U-Shape`) Complete; Kitchen & Dry Storage Drafted for Final Tilemap** |
| **System & Process Diagrams** | **9 StarUML Diagrams** (`01`–`09`) + **4 BPMN 2.0 Diagrams** (`10`–`13`) under `assets/diagrams/en/` | **100% Complete** |

---

## 7. Hypotheses, Risks, Assumptions & Open Questions (RAID)

### 7.1. Product Hypotheses to Validate in Playtesting
* **H1 (Time Compression vs Tension):** Scaling real-world `9–11 min` pressure frying to `9–11s` and `60 min` `Holding Time` to `60s` creates strong *Overcooked*-style urgency without causing unwinnable bottlenecks for a solo player.
* **H2 (2D Single-Scene Multi-Floor Clarity):** Players intuitively track tasks between `Ground Floor` and `Upper Floor` when paired with blinking off-screen floor alerts and a ~2s `Dumbwaiter` transfer loop.

### 7.2. Open Questions Blocking Final MVP Coding (`SRS.md` Section 8 Sync)
1. **`[OQ-01]` Definitions of `GS` & `HDT` + Detailed `CC`/`CP` Gameplay:** Exact domain expansions and interactive mechanics inside Unity must be confirmed before coding `CC`, `CP`, `PANTRY` (`HDT`), `RICE/BURGER`, and `PC`.
2. **`[OQ-02]` MVP Station Subset Decision:** Confirm whether Months 1–3 launch all **14 fixed `StationCode`s** or start with a focused core subset (e.g., `CA 1`, `SODA`, `TAKE HOME`, `GROUND FLOOR`, `FRYMAN`, `BACK UP`, `RICE/BURGER`) and roll remaining stations (`CC`, `CP`, `PC`) cleanly into Phase 2.
3. **`[OQ-03]` Minimal Parody Menu & Exact `F-S-C` Scoring Formula:** Lock 3–4 parody menu items (fried chicken buckets/pieces, parody pasta, rice/burger combo, fries, soda) plus numeric point weights/penalties for `F`, `S`, and `C`.
4. **`[OQ-04]` Locked `LAB` Room Role (Floor 2):** Confirm whether Floor 2's locked `LAB` remains decorative permanently or unlocks as an expansion station (e.g., QA testing / R&D) in Phase 2+.

### 7.3. Risk Register

| Risk ID | Risk Description | Severity | Mitigation Strategy |
| :--- | :--- | :---: | :--- |
| **`RSK-01`** | Scope creep blocks Solo Dev before Month 3 Vertical Slice ships | **High** | Enforce `Phase 2` firewall (`MANAGER`, `DailyDuty`, Kids Party, Rain events isolated behind `allowedDepts` & `DailyDutyType`). |
| **`RSK-02`** | Fabricated rules for unconfirmed shorthand codes (`GS`, `HDT`, `CC`, `CP`) | **Medium** | Tag affected specs/stories `[OPEN-QUESTION]` and block implementation until user confirmation. |
| **`RSK-03`** | WebGL bundle exceeds `40 MB` or breaks Brotli/IndexedDB/Audio on Custom Domain | **High** | Execute mandatory monthly WebGL smoke builds starting end of Month 1 with `.ogg`/`.mp3` audio, stripped unused Unity packages, and *Decompression Fallback*. |
| **`RSK-04`** | Tight corridors cause `NavMeshPlus` AI deadlocks around Floor 2 `8-Seat Table` or Kitchen `SHELF RACK`s | **Medium** | Enforce **≥ 2-tile** minimum aisle widths validated in wireframes and `isClaimed = true` atomic locking in `TaskQueueManager`. |
