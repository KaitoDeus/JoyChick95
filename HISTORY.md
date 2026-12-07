# Project History & Changelog — JoyChick 95 (`HISTORY.md`)

> Chronological milestone history, specification revisions, art/wireframe deliveries, and engineering governance logs for **JoyChick 95** (`Month 0` → `MVP` → `Phase 2`).
>
> **Maintenance Rule:** Automatically append dated milestone entries here alongside [`SRS.md`](./SRS.md) and [`MEMORY.md`](./MEMORY.md) upon completing any substantive project deliverable or commit.

---

## Timeline Overview

| Phase | Period | Key Deliverables Reached | Status |
| :--- | :--- | :--- | :--- |
| **Month 0 — Analysis, UI Prototype & BA Architecture** | `2026-11-28` – `2026-12-07` | Canonical `SRS.md`, `DESIGN.md`, interactive `prototype/index.html` + playable 5-map `prototype/gameplay.html` (`VT323`), 8 Crew character sheets + transparent sprite strips (`prototype/assets/sprites/*`), 6 multi-floor map wireframes, 9 StarUML + 4 BPMN 2.0 diagrams, full Senior BA Suite (`PRD.md`, `FRD.md`, `USER_STORIES.md`, `BPMN.md`), and GitHub governance (`CONTRIBUTING.md`, `LICENSE`, `SECURITY.md`). | **Near Exit Gate** *(pending `OQ-01..04` confirmation)* |
| **Months 1–3 — Unity 2D URP `MVP`** | Planned | Single-scene `Floor 1` + `Floor 2`, 3 Crew departments, `NavMeshPlus` + `TaskQueueManager`, `PressureFryerFSM`, `Holding Time`, `IndexedDB` + monthly WebGL Brotli smoke builds (`≤ 40 MB`). | **Scheduled** |
| **Months 4–6 — `Phase 2` & Custom Domain Launch** | Planned | `DailyDutyType` (`PARTY DECOR`, `2NDTC`, `MASCOT`), `<10`/`>=10` `PARTY ROOM`, HCMC Events (Rain, Kiosk, 3PL Delivery, Audit), `MANAGER` unlock & P&L, Custom Domain launch. | **Scheduled** |

---

## Detailed Chronological History *(Newest First)*

### `2026-12-07` — Playable 2D Top-Down 5-Map Gameplay Prototype & Extracted Sprites
* Extracted clean transparent 3-pose (`Down | Right | Up`, `192×96` px) PNG sprite strips for all 8 Crew models into `prototype/assets/sprites/` (`counter_male/female`, `dining_male/female`, `kitchen_regular_male/female`, `kitchen_masterchef_male/female`), preserving white aprons/caps and crisp pixel edges.
* Built interactive 16:9 HTML5 Canvas gameplay prototype ([`prototype/gameplay.html`](./prototype/gameplay.html)) implementing all 5 connected wireframe spaces:
  * **Maps & Live Variant:** `Floor 1` (Counter Zone, `FILL SAUCE`, `STAIR`, Dining), `Kitchen` (`BREAKER PANEL Pull <->`, `STAFF ROOM`, `WALK-IN FREEZER`, `3-Bay Sink`, `FRYER 1–4`, `NOODLE STOVE 1–2`, `PC PASS-THROUGH`), `Floor 2` (`LAB` locked, `SERVICE STATION`, `DRY STORAGE DOOR`, `TOOL ROOM`, `PARTY DOOR`), `Dry Storage` (5 racks + `DOOR 1/2 (KEY)`), and `Party Room` with live toggle between `<10` Standard and `>=10` 13-table U-Shape layouts.
  * **Systems:** Y-Sort depth rendering, AABB collision, cross-map doors/stairs teleportation, `WASD`/Arrow/Touch D-pad movement, `E`/`Space` interactive station loops (`F–S–C`, `Waste`, Fryer timer/toss/burn, Hot-Holding countdown), live character sprite switching, and patrolling AI Crew.
* Wired direct launch integration into [`prototype/index.html`](./prototype/index.html) (toolbar shortcut pill + `START SHIFT` Screen `1C` CTA forwarding `?dept=&station=&lang=&map=`), and locked Screen `1C` floor assignment so `COUNTER` and `KITCHEN` always stay fixed on `Ground Floor` (`Floor 1`), while only `DINING` selects between `Ground Floor` and `Upper Floor`.
* Designed [`assets/ui/key_mapping_wireframe_v1.png`](./assets/ui/key_mapping_wireframe_v1.png) and implemented shared `event.code` Key Mapping ([`prototype/assets/keybinds.js`](./prototype/assets/keybinds.js)) across `OPTIONS` (`ĐỔI PHÍM ▶` / `KEY MAPPING ▶` in [`prototype/index.html`](./prototype/index.html)) and gameplay (`KEYS` bar pill + Pause menu in [`prototype/gameplay.html`](./prototype/gameplay.html)) with Primary/Alt slots, conflict auto-swap, reserved-key guard, `LocalStorage` sync, and dynamic world/HUD key prompts.

### `2026-12-05` — GitHub Community Health, Security Policy & Project History
* Added repository governance and community standard files at root:
  * [`CONTRIBUTING.md`](./CONTRIBUTING.md) — Parody brand guardrails, anti-fabrication rules (`GS`, `HDT`, `CC`, `CP`), Unity 2D URP / WebGL Brotli checklist, and `VT323` (`SIL OFL v1.1`) notice.
  * [`LICENSE`](./LICENSE) — Canonical **MIT License** (`Copyright (c) 2026 KaitoDeus`).
  * [`SECURITY.md`](./SECURITY.md) — Private vulnerability reporting workflow, WebGL custom-domain headers/CSP/XSS threat boundaries, and `IndexedDB` scope definition.
  * [`HISTORY.md`](./HISTORY.md) — Created persistent repository changelog synced via `.agents/rules/02-srs-daily-sync.md` and `joychick95-srs-sync`.
* Updated [`SRS.md`](./SRS.md), [`MEMORY.md`](./MEMORY.md), and [`AGENTS.md`](./AGENTS.md) cross-links and rules.

### `2026-12-05` — Senior Business Analyst Suite & BPMN 2.0 Diagrams (`939e99d`)
* Synthesized open-source GitHub BA & PM agent skills (`pm-skills`, `awesome-copilot`, `business-requirements-analyst`, `ba-zone-user-story-ac-writer`, `use-case-writer`, `business-analyst-agent-skill`, `ba-kit`, `claude-bpmn-skill`, `okhp3-mermaid-bpmn`) into [`.agents/skills/joychick95-ba-suite/SKILL.md`](./.agents/skills/joychick95-ba-suite/SKILL.md).
* Delivered enterprise-grade public BA suite:
  * [`PRD.md`](./PRD.md) — Product vision, JTBD personas, KPIs (`PRD-G1`–`G5`), MVP/Phase-2 scope matrix, Month-0 readiness inventory, and RAID/open-question register (`OQ-01..04`).
  * [`FRD.md`](./FRD.md) — **EARS** functional specifications (`[UBIQUITOUS]`, `[EVENT-DRIVEN]`, `[STATE-DRIVEN]`, `[UNWANTED]`, `[OPTIONAL]`), 12 Business Rules (`BR-01`–`BR-12`), and full end-to-end Requirements Traceability Matrix (`RTM`).
  * [`USER_STORIES.md`](./USER_STORIES.md) — **38 INVEST User Stories** (`US-001`–`US-038`, `146 Story Points`) across 7 Epics (`EP-01`–`EP-07`) with testable Gherkin `Given/When/Then` Acceptance Criteria.
  * [`BPMN.md`](./BPMN.md) & 4 OMG **BPMN 2.0** swimlane diagrams (`assets/diagrams/en/`):
    * [`10_bpmn_order_fulfillment.png`](./assets/diagrams/en/10_bpmn_order_fulfillment.png) — Order-to-Cash (`Customer`, `COUNTER`, `KITCHEN`, `DINING` F1/F2).
    * [`11_bpmn_kitchen_fifo_holding.png`](./assets/diagrams/en/11_bpmn_kitchen_fifo_holding.png) — One-way Kitchen, `FIFO`, Fryer Timer/Error boundary events, and `60m Holding Time -> Waste`.
    * [`12_bpmn_shift_lifecycle.png`](./assets/diagrams/en/12_bpmn_shift_lifecycle.png) — Shift Prep (`STAFF ROOM`, `BREAKER PANEL Pull <->`, Audio Gate), `TaskQueueManager` AI dispatch, 3-Bay Sink + `DISHWASHER`, `F-S-C`, and `IndexedDB`.
    * [`13_bpmn_party_room_phase2.png`](./assets/diagrams/en/13_bpmn_party_room_phase2.png) — Phase-2 Kids Party routing (`<10` standard vs `>=10` 13-table U-Shape).

### `2026-12-03` — Kitchen Wireframe Finalization (`b50e971`)
* Refined [`assets/maps/kitchen_wireframe_v1.png`](./assets/maps/kitchen_wireframe_v1.png) with exact spatial accuracy:
  * Opened the `<--- TO COUNTER (Floor 1)` exit southward through the bottom wall.
  * Added outer `STAFF ONLY DOOR`, enclosed `STAFF ROOM` (`Door`, `Hooks`, `3 Lockers`), `UR SINK`, centered `WALK-IN FREEZER` door, and confirmed floor `DRAIN`.
  * Enlarged `BREAKER PANEL` across the full width above `OFFICE` with a left-side sliding panel (`Pull <->`) topped by `HAND WASH` and `PREP / EQUIP COUNTER`.

### `2026-12-02` — Dry Storage Room & Full-Scale English Kitchen Wireframe (`628fd8d`, `6654d4b`)
* Drafted Floor 2 [`assets/maps/dry_storage_wireframe_v1.png`](./assets/maps/dry_storage_wireframe_v1.png) featuring 5 `DRY GOODS RACK` units with loop aisles and a windowed vestibule corridor gated by `DOOR 1 (KEY)` and `DOOR 2 (KEY)`.
* Standardized [`assets/maps/kitchen_wireframe_v1.png`](./assets/maps/kitchen_wireframe_v1.png) to full sketch scale and English station labels (`BACK UP TABLE 1/2`, 3-Bay Sink `1. Sanitize` / `2. Wash & Rinse` / `3. Pre-Rinse`, `DISHWASHER`, `COUNTER SUPPLY`, `SAUCE CABINET`, `CHICKEN FRIDGE`, `THAWING CABINET`, `NOODLE STOVE 1–2`, `VEGGIE SINK & PREP`, `FRIES FREEZER`, split `RICE/BURGER PREP` & `NOODLE PREP`, `BREADING TABLE`, `FRYER 1–4`, `SMALL FRYER 1–2`, `COOKED RICE POT`, `RICE COOKER`, `JACK TABLE`, `SHELF RACK 1–2`, and `PC PASS-THROUGH <---> CP`).

### `2026-12-01` — Upper Floor (`Floor 2`) Completion & Party Room Variants (`21cad93`)
* Completed [`assets/maps/floor2_upper_wireframe_v1.png`](./assets/maps/floor2_upper_wireframe_v1.png): elongated left wing with `FILL SAUCE` near `STAIR`/`LAB (LOCKED)`, `FIRE EXT.`, enclosed `DRY STORAGE ROOM` with `Door`, `SERVICE STATION`, `SINK`, `Kids Chair`, `Toilet Female/Male`, `TOOL ROOM`, Leaf Green (`#4D9E63`) bottom-left round-table chairs, 3-seat round table tucked beside `PARTY ROOM`, `DINING 8-Seat Table`, and `3x 4p Booth` red sofas.
* Created two `PARTY ROOM` Phase-2 variants:
  * Standard (`< 10` guests): [`assets/maps/party_room_wireframe_v1.png`](./assets/maps/party_room_wireframe_v1.png) (`SPK L/R`, `Party Door <->`, `PARTY DECOR BANNER`, `STORAGE NOOK`, `LOVE TABLE (Cake, Gift & Props)`, 5 brown square table pairs with pink/green backless round sofa stools).
  * Large Party (`>= 10` guests): [`assets/maps/party_room_u_shape_v1.png`](./assets/maps/party_room_u_shape_v1.png) (13 brown square tables in U-Shape + 15 outer stools + central `HOST / MASCOT & SERVING AISLE`).

### `2026-11-30` — Ground Floor Wireframe & Full 8-Sheet Crew Sprite Art (`186171e`, `4f857d2`, `dc4ca04`, `1494ad7`, `0fc5783`)
* Delivered color-coded Ground Floor wireframe [`assets/maps/floor1_ground_wireframe_v1.png`](./assets/maps/floor1_ground_wireframe_v1.png) (`ENTRANCE`, `COUNTER ZONE`, `FILL SAUCE`, `STAIR`, `SERVICE STATION`, `SINK`, `STAFF ONLY`, `KITCHEN` block, `Red Sofa Bench`, `4p` / `8-Seat Table`, `3x 4p Booth`, `Kids Chair`, `Red Stool`).
* Finalized all 8 16-bit Pixel Art 3-view Crew turnaround sheets (`assets/characters/`):
  * `COUNTER` (`counter_male_sheet.jpg`, `counter_female_sheet.jpg`)
  * `DINING` (`dining_male_sheet.jpg`, `dining_female_sheet.jpg` with 3-pouch belt)
  * `KITCHEN` Regular (`kitchen_regular_male_sheet.jpg`, `kitchen_regular_female_sheet.jpg`)
  * `KITCHEN` Master Chef white peaked cap + hairnet (`kitchen_masterchef_male_sheet.jpg`, `kitchen_masterchef_female_sheet.jpg`).

### `2026-11-29` — Character Uniform Specs & Counter/Dining Sprite Sheets (`92134d2`, `758befa`)
* Locked 3-tier visual uniform hierarchy in [`DESIGN.md`](./DESIGN.md) (`§2.3`) ensuring instant top-down silhouette readability (`#211314` / `#FFF6E5`, caps/hairnets, aprons, and waist belts) and generated initial Crew turnaround sheets.

### `2026-11-28` — Repository Initialization, UI Prototype, Canonical Specs & Diagrams (`bec03b0` – `d25131a`)
* **`bec03b0` – `7ff5087`:** Initialized `JoyChick95`, baseline `.gitignore`, and initial bilingual SRS specifications.
* **`74de752` – `6c609a6`:** Created `joychick95-ui-design` skill and interactive bilingual (`VI`/`EN`) 5-screen pixel-art menu prototype ([`prototype/index.html`](./prototype/index.html)) with `VT323-Regular.ttf` and concept artwork (`prototype/assets/menu_*.jpg`).
* **`061fb88` – `5cbf4fd`:** Promoted canonical root docs ([`AGENTS.md`](./AGENTS.md), [`DESIGN.md`](./DESIGN.md), [`MEMORY.md`](./MEMORY.md), [`SRS.md`](./SRS.md)), `.agents/rules/` + 4 core workflow skills, exported **9 StarUML-style architecture/workflow diagrams** (`assets/diagrams/en/01`–`09`), and standardized all public station, floor, and duty names into English (`GROUND FLOOR`, `UPPER FLOOR`, `RICE/BURGER`, `FRIES`, `PARTY DECOR`).
* **`3d3f20c` – `d25131a`:** Added custom pixel-art department icons (`icon_chick`, `icon_counter`, `icon_dining`, `icon_kitchen`, `icon_lock`) and station canvas icons to [`prototype/index.html`](./prototype/index.html).
