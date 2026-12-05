# Functional Requirements Document (FRD) — JoyChick 95

| Field | Specification |
| :--- | :--- |
| **Document ID** | `JC95-FRD-001` |
| **Product Title** | **JoyChick 95** |
| **Author / Solo Dev** | `KaitoDeus` |
| **Methodology Applied** | **IIBA BABOK v3 + EARS** (*Easy Approach to Requirements Syntax* — synthesized from GitHub `gmdaos/business-requirements-analyst`, `business-analyst-agent-skill`, and `ba-kit`) |
| **Last Updated** | `2026-12-05` |
| **Canonical Traceability** | Links [`PRD.md`](./PRD.md) ↔ [`SRS.md`](./SRS.md) ↔ [`FRD.md`](./FRD.md) ↔ [`USER_STORIES.md`](./USER_STORIES.md) ↔ [`BPMN.md`](./BPMN.md) |

---

## 1. EARS Specification Standard & Tagging Convention

Every functional requirement in this document is written using **EARS (Easy Approach to Requirements Syntax)** to eliminate ambiguity for Unity C# engineering and QA verification:

* **`[UBIQUITOUS]`** — Always active invariant: *The system shall ...*
* **`[EVENT-DRIVEN]`** — Discrete trigger: *WHEN `<trigger>`, the system shall ...*
* **`[STATE-DRIVEN]`** — Continuous condition: *WHILE `<state>`, the system shall ...*
* **`[UNWANTED]`** — Fault, error, or rule violation: *IF `<fault>`, THEN the system shall ...*
* **`[OPTIONAL]`** — Feature flag / Phase-2 toggle: *WHERE `<Phase 2 / DailyDuty enabled>`, the system shall ...*

> **Anti-Fabrication Notice:** Requirements depending on unconfirmed domain definitions (`GS`, `HDT`, exact `CC`/`CP` station rules, exact `F-S-C` point weights, locked `LAB`) are explicitly tagged `[OPEN-QUESTION: OQ-XX]` and must not have guessed math hardcoded.

---

## 2. Detailed EARS Functional Specifications

### 2.1. UI Shell, Localization, Audio & WebGL Persistence (`FRD-UI`)

| FRD ID | EARS Type | Requirement Statement | Linked SRS / BPMN | Stage |
| :--- | :--- | :--- | :--- | :--- |
| **`FRD-UI-01`** | `[UBIQUITOUS]` | The system shall render all UI panels using `VT323-Regular.ttf` (`font-weight: 400`, zero faux bold) with `#211314` / `#FFF6E5` contrast and `#2A1D1B`/`#F2A93B` frame styling across `16:9` aspect ratios (`1280×720`, `1600×900`, `1920×1080`). | `FR-UI-01`, `NFR-LOC-01`, `DESIGN.md` §3 | `MVP` |
| **`FRD-UI-02`** | `[EVENT-DRIVEN]` | WHEN the player selects `PLAY` on the Main Menu, the system shall transition to Step 1 (`SELECT DEPARTMENT`), unlocking `COUNTER`, `DINING`, and `KITCHEN` while displaying `MANAGER` as locked (`In Development`). | `FR-UI-02`, `BPMN-03` | `MVP` |
| **`FRD-UI-03`** | `[UNWANTED]` | IF the player clicks the locked `MANAGER` card during `MVP`, THEN the system shall prevent progression, play a horizontal shake animation, and display the localized *"In Development"* notice. | `FR-UI-02`, `DESIGN.md` §4.2 | `MVP` |
| **`FRD-UI-04`** | `[EVENT-DRIVEN]` | WHEN a Crew department (`COUNTER`, `DINING`, `KITCHEN`) is confirmed, the system shall present its mapped `StationCode` cards (`6`, `2`, or `6` cards respectively) along with localized core task notes before enabling `START SHIFT`. | `FR-UI-02`, `prototype/index.html` | `MVP` |
| **`FRD-UI-05`** | `[EVENT-DRIVEN]` | WHEN the player toggles language (`VI` ↔ `EN`) or modifies sliders (`Master` `80%`, `BGM` `65%`, `SFX` `90%`, `Subtitles`, `Resolution`, `Display Mode`) in `OPTION` and clicks `SAVE & BACK`, the system shall immediately apply settings to live UI/audio mixers and persist preferences in `IndexedDB`. | `FR-UI-03`, `NFR-WEB-03` | `MVP` |
| **`FRD-UI-06`** | `[EVENT-DRIVEN]` | WHEN running in Unity WebGL and the user triggers their first pointer click (`START SHIFT` or menu SFX), the system shall unlock browser `AudioContext` prior to starting looping BGM. | `FR-UI-06`, `BPMN-03` | `MVP` |
| **`FRD-UI-07`** | `[UNWANTED]` | IF the player confirms `QUIT` (`YES`) on a browser where `window.close()` is blocked by browser security, THEN the system shall silence active shift loops and transition cleanly to a safe Quit screen with a `RETURN TO MAIN MENU` trigger. | `FR-UI-05` | `MVP` |

---

### 2.2. Multi-Floor Runtime, Navigation & Facility Gates (`FRD-SYS` / `FRD-FAC`)

| FRD ID | EARS Type | Requirement Statement | Linked SRS / Wireframe | Stage |
| :--- | :--- | :--- | :--- | :--- |
| **`FRD-SYS-01`** | `[UBIQUITOUS]` | The system shall simulate `Ground Floor` (dining, `COUNTER ZONE`, `KITCHEN`), `Upper Floor` (`DINING`, `DRY STORAGE ROOM`, `PARTY ROOM`), and reserved `MANAGER` space concurrently inside one Unity Scene separated by spatial offset and `Cinemachine Confiner`. | `FR-SYS-02`, Floor 1 & 2 Wireframes | `MVP` |
| **`FRD-SYS-02`** | `[UBIQUITOUS]` | The system shall maintain `Transparency Sort Mode = Custom Axis (0, 1, 0)` (Y-Sort) and enforce `≥ 2-tile` navigable corridors between all dining tables (`4p Booth`, `8-Seat Table`, `Round Tables`, `Shelf Racks`) and staircases (`STAIR`). | `NFR-GFX-02`, `AGENTS.md` | `MVP` |
| **`FRD-SYS-03`** | `[EVENT-DRIVEN]` | WHEN a `StaffAgent` (player or AI) reaches the `STAIR` transition zone on `Floor 1` or `Floor 2`, the system shall reposition the agent to the paired floor landing and swap the player camera's `Cinemachine Confiner` bounds without reloading scenes. | `FR-SYS-03`, `Floor 1 & 2 Wireframes` | `MVP` |
| **`FRD-SYS-04`** | `[EVENT-DRIVEN]` | WHEN a `StaffAgent` places trays or party bulk orders into the `Dumbwaiter`, the system shall transfer the cargo between `Floor 1` and `Floor 2` (`SERVICE STATION`) after a configured transit delay (`~2s` baseline). | `FR-SYS-03`, `BPMN-01/04` | `MVP` |
| **`FRD-SYS-05`** | `[STATE-DRIVEN]` | WHILE an AI `StaffAgent` is idle and unblocked tasks exist in `TaskQueueManager` matching its `allowedDepts` and `StationCode`, the system shall assign one task, set `isClaimed = true` atomically, and pathfind via `NavMeshPlus`. | `FR-SYS-05`, `BPMN-03` | `MVP` |
| **`FRD-FAC-01`** | `[EVENT-DRIVEN]` | WHEN shift setup begins, the Crew agent shall enter through `STAFF ONLY DOOR`, access `STAFF ROOM` (door, `Hooks`, `3 Lockers`) to stow personal phone/bag, and equip its department uniform (`Cap/Hairnet`, chest pen / `3-pouch belt` / gray or white apron). | `Kitchen Wireframe`, `DESIGN.md` §2.3, `BPMN-03` | `MVP` |
| **`FRD-FAC-02`** | `[EVENT-DRIVEN]` | WHEN a Crew agent interacts with `BREAKER PANEL`'s left sliding door (`Pull <->`) above `OFFICE`, the system shall toggle kitchen electrical power (`OFF` ↔ `ON`), enabling powered fryers, noodle stoves, and dishwasher circuits during Active Service. | `Kitchen Wireframe`, `BPMN-03` | `MVP` |
| **`FRD-FAC-03`** | `[STATE-DRIVEN]` | WHILE a Crew agent lacks the required `Key` authorization, the system shall deny passage through `DRY STORAGE ROOM` `DOOR 1 (KEY)` and `DOOR 2 (KEY)` and keep chemical `TOOL ROOM` locked per hygiene compliance. | `Floor 2` & `Dry Storage Wireframes`, `BPMN-02` | `MVP` / `P2` |
| **`FRD-FAC-04`** | `[UBIQUITOUS]` | The system shall keep Floor 2's `LAB (LOCKED)` door non-enterable during `MVP` `[OPEN-QUESTION: OQ-04]`. | `Floor 2 Wireframe` | `MVP` |
| **`FRD-FAC-05`** | `[EVENT-DRIVEN]` | WHEN closing cleanup begins at `DISHWASHER` & the 3-Bay Sink (`KITCHEN`), the system shall enforce sequential wash processing across `1. Sanitize`, `2. Wash & Rinse`, and `3. Pre-Rinse` before staging dishes in `DISHWASHER`. | `Kitchen Wireframe`, `BPMN-03` | `MVP` |

---

### 2.3. `COUNTER` Department Functional Rules (`FRD-CTR`)

| FRD ID | EARS Type | Requirement Statement | Linked Station / SRS | Stage |
| :--- | :--- | :--- | :--- | :--- |
| **`FRD-CTR-01`** | `[EVENT-DRIVEN]` | WHEN a customer reaches the front of a `CA 1` or `CA 2` register queue, the system shall enable order intake (`Dine-In Floor 1`, `Dine-In Floor 2`, or `Take-Home`), compute bill total, spawn an `OrderTicket` (`CREATED`), and broadcast it to `KDS` (`TaskQueueManager`). | `CA 1`, `CA 2`, `FR-CTR-01` | `MVP` |
| **`FRD-CTR-02`** | `[EVENT-DRIVEN]` | WHEN an `OrderTicket` includes beverage items, the system shall enqueue a beverage task for `SODA` inside `COUNTER ZONE` requiring ice + matching drink cup preparation before tray closure. | `SODA`, `FR-CTR-03` | `MVP` |
| **`FRD-CTR-03`** | `[EVENT-DRIVEN]` | WHEN a `Take-Home` ticket receives all kitchen food (`PC PASS-THROUGH -> CP`) and `SODA` drinks, the `TAKE HOME` agent (carrying chest-clipped pen) shall verify ticket notes, cross off all lines, seal the bag, and mark the `OrderTicket` `HANDED_OFF`. | `TAKE HOME`, `FR-CTR-02` | `MVP` |
| **`FRD-CTR-04`** | `[EVENT-DRIVEN]` | WHEN `CC` or `CP` station workflows are invoked (`Check Zalo / Monitor order completion`, `Check GS, Quantity / Bill notes`), the system shall execute the station coordination check `[OPEN-QUESTION: OQ-01 — awaiting exact mini-game & GS definition]`. | `CC`, `CP`, `FR-CTR-04/05` | `MVP (TBD)` |
| **`FRD-CTR-05`** | `[OPTIONAL]` | WHERE `DailyDutyType.PARTY_DECOR` is active (`CC / PARTY DECOR`), the assigned Crew agent shall retrieve supplies from `STORAGE NOOK` (`Balloons`, `Pump`, `Letter Boards`), set up `PARTY DECOR BANNER` & `LOVE TABLE`, and open the 2-way sliding `Party Door <->`. | `PARTY DECOR`, `Party Room V1` | `Phase 2` |

---

### 2.4. `DINING` Department Functional Rules (`FRD-DIN`)

| FRD ID | EARS Type | Requirement Statement | Linked Station / Wireframe | Stage |
| :--- | :--- | :--- | :--- | :--- |
| **`FRD-DIN-01`** | `[EVENT-DRIVEN]` | WHEN a Dine-In guest completes eating on `GROUND FLOOR` or `UPPER FLOOR`, the system shall transition that table (`4p Booth`, `8-Seat Table`, `Round Table`, `Red Sofa Bench` pair, or `Kids Chair` seat) to state `DIRTY`, blocking new guests from sitting there. | `FR-DIN-01/02`, `06_dining_table_fsm.png` | `MVP` |
| **`FRD-DIN-02`** | `[EVENT-DRIVEN]` | WHEN a `DINING` agent interacts with a `DIRTY` table, the agent shall clear the tray to the floor's `SERVICE STATION` / `SINK` and wipe the table using its 3-pouch belt (`APS spray` + `white cloth` + `pink cloth`), restoring the table state to `READY` and improving the `C` score. | `GROUND FLOOR`, `UPPER FLOOR`, `DESIGN.md` §2.3 | `MVP` |
| **`FRD-DIN-03`** | `[STATE-DRIVEN]` | WHILE dining condiment stocks at `FILL SAUCE` (`Floor 1` beside `STAIR` or `Floor 2` outside `STAIR`/`LAB` corner) are depleted, the system shall notify `DINING` Crew to refill sauce cups to avoid `S` score penalties. | `Floor 1 & 2 Wireframes`, `BPMN-01` | `MVP` |
| **`FRD-DIN-04`** | `[STATE-DRIVEN]` | WHILE an `UPPER FLOOR` table stays `DIRTY` or an `UPPER FLOOR` guest waits beyond threshold (`> [TBD]s`) and the player's camera is on `GROUND FLOOR`, the system shall display a blinking off-screen floor alert badge. | `FR-SYS-06` | `MVP` |
| **`FRD-DIN-05`** | `[OPTIONAL]` | WHERE `DailyDutyType.SECOND_TC` (`2NDTC`) is active on `DINING`, patrolling tables shall trigger suggestive upsell prompts (`sides`/`drinks`) yielding bonus ticket revenue when fulfilled. | `2NDTC`, `FR-DIN-03` | `Phase 2` |

---

### 2.5. `KITCHEN` Department Functional Rules (`FRD-KIT`)

| FRD ID | EARS Type | Requirement Statement | Linked Station / Wireframe | Stage |
| :--- | :--- | :--- | :--- | :--- |
| **`FRD-KIT-01`** | `[UBIQUITOUS]` | The system shall restrict non-`KITCHEN` agents (except `MANAGER` in Phase 2) from operating `KITCHEN` cooking stations via `StaffAgent.allowedDepts` checks inside `IInteractable.CanInteract(StaffAgent)`. | `FR-SYS-04`, `joychick95-unity-architecture` | `MVP` |
| **`FRD-KIT-02`** | `[STATE-DRIVEN]` | WHILE `BACK UP` supplies cold stock from `WALK-IN FREEZER (< 5°C)` to `THAWING CABINET`, `CHICKEN FRIDGE`, or `FRIES FREEZER`, or dry stock from Floor 2 `DRY STORAGE ROOM`, the system shall consume the oldest batch timestamp first (**`FIFO`**). | `BACK UP`, `FR-KIT-05`, `BPMN-02` | `MVP` |
| **`FRD-KIT-03`** | `[EVENT-DRIVEN]` | WHEN `FRYMAN` loads raw chicken onto `BREADING TABLE` and transfers it to `FRYER 1–4`, the system shall run a resting timer followed by a `9–11s` scaled pressure-fry countdown (`165–175°C`) with a mid-cycle *"Remind to toss chicken"* prompt and periodic oil-filter meter. | `FRYMAN`, `FR-KIT-01`, `Kitchen Wireframe` | `MVP` |
| **`FRD-KIT-04`** | `[UNWANTED]` | IF a fryer batch exceeds its cook window without extraction, THEN the system shall trigger `Overcook` -> mark batch `Burnt`, disallow serving, and require discard to `Waste`. | `FR-KIT-01`, `BPMN-02` (`B2-B02`) | `MVP` |
| **`FRD-KIT-05`** | `[UNWANTED]` | IF a finished batch inside the Hot-Holding Cabinet exceeds its **60-minute `Holding Time` limit (`60s` scaled)**, THEN the system shall transition that batch to `EXPIRED_WASTE`, lock it against `PC PASS-THROUGH` serving, and log shrinkage cost upon discard; serving expired food in error penalizes `F` score. | `FR-KIT-05`, `FR-FSC-01`, `BPMN-02` (`B2-B03`) | `MVP` |
| **`FRD-KIT-06`** | `[EVENT-DRIVEN]` | WHEN a ticket requires pasta, rice, burgers, or fries, the system shall route prep to `NOODLE STOVE 1–2` (`20 + -` heat), `BACK UP TABLE 2` + `VEGGIE SINK & PREP`, `NOODLE PREP`, `RICE / BURGER PREP` + `COOKED RICE POT`/`RICE COOKER`, or `SMALL FRYER 1–2` respectively `[OPEN-QUESTION: OQ-01 for PANTRY HDT & GS check details]`. | `PANTRY`, `RICE/BURGER`, `FRIES`, `Kitchen Wireframe` | `MVP` |
| **`FRD-KIT-07`** | `[EVENT-DRIVEN]` | WHEN prepared components arrive at `PC PASS-THROUGH <---> CP`, the `PC` station/agent shall verify order completeness and `GS` compliance before releasing the tray to `COUNTER` (`CP` / `TAKE HOME`). | `PC`, `FR-KIT-06`, `BPMN-01/02` | `MVP` / `P2` |

---

### 2.6. Party Room, Events, Scoring & `MANAGER` (`FRD-FSC`, `FRD-EVT`, `FRD-MGR`)

| FRD ID | EARS Type | Requirement Statement | Linked SRS / Wireframe | Stage |
| :--- | :--- | :--- | :--- | :--- |
| **`FRD-FSC-01`** | `[EVENT-DRIVEN]` | WHEN `Shift Closing` triggers, the system shall aggregate `Revenue`, `Waste`, and the 3 `F - S - C` scores into an End-of-Shift summary modal and persist day progression via `IndexedDB` (`[OPEN-QUESTION: OQ-03]` for exact formula weights). | `FR-FSC-01`, `FR-SYS-08`, `BPMN-03` | `MVP` |
| **`FRD-EVT-01`** | `[OPTIONAL]` | WHERE a Phase-2 `Kids Party` triggers in Floor 2 `PARTY ROOM`, IF `guestCount >= 10`, THEN the room shall spawn the **13-table U-Shape Banquet layout + 15 outer stools**; OTHERWISE it shall use the **Standard 5-pair layout** with `MASCOT` center zone. | `Party Room V1 & U-Shape V1`, `BPMN-04` | `Phase 2` |
| **`FRD-EVT-02`** | `[OPTIONAL]` | WHERE `DailyDutyType.MASCOT` (`PANTRY / MASCOT`) is active during a party or Floor 2 rush, wearing the Baby Chick Chef costume shall run an audio rhythm mini-game near `SPK L/R` to raise Guest *Joy* (`S` score). | `MASCOT`, `FR-KIT-07`, `BPMN-04` | `Phase 2` |
| **`FRD-EVT-03`** | `[OPTIONAL]` | WHERE Phase-2 `Saigon Rainstorm` triggers, dine-in arrival rate shall decrease while Delivery App tablet orders (`COUNTER`) surge, challenging `KDS` & `TAKE HOME` throughput. | `FR-EVT-01`, `FR-CTR-07` | `Phase 2` |
| **`FRD-MGR-01`** | `[OPTIONAL]` | WHERE `MANAGER` is unlocked in `Phase 2`, `ManagerAgent` (inheriting `StaffAgent` with `COUNTER \| DINING \| KITCHEN` permissions) shall grant proximity work-speed *Aura*, schedule `Total Hour` & `DailyDutyType` toggles, and view P&L reports. | `FR-MGR-01/02`, `03_class_architecture.png` | `Phase 2` |

---

## 3. Core Business Rules Catalog (`BR-01` – `BR-12`)

| Rule ID | Domain Principle | Enforced Game Constraint |
| :--- | :--- | :--- |
| **`BR-01`** | **Parody Brand Safety** | Zero real-world F&B brand names, proprietary dish names, external addresses, or original logos anywhere in UI/code/assets. |
| **`BR-02`** | **One-Way Kitchen Hygiene** | Raw frozen pull (`WALK-IN FREEZER`), breading (`BREADING TABLE`), frying (`FRYER 1–4`), and pass-through (`PC`) flow unidirectionally; Crew cannot bring personal phones/bags past `STAFF ROOM`. |
| **`BR-03`** | **`FIFO` Stock Control** | Oldest thawed/dry batches are always consumed first; mixed expiry trays surface warnings during `BACK UP` restock. |
| **`BR-04`** | **`60-Minute Holding Cap`** | Hot-held fried batches expire at `60m` (game-scaled `60s`) and must go to `Waste`. |
| **`BR-05`** | **3-Bay Wash Sequence** | Dishes & utensils pass sequentially through `1. Sanitize` → `2. Wash & Rinse` → `3. Pre-Rinse` → `DISHWASHER`. |
| **`BR-06`** | **Department Dress Code Lock** | Crew sprites reflect exact gear per role (`TAKE HOME` pen, `DINING` 3-pouch belt, `KITCHEN` Regular gray vs Master Chef white cap/apron). |
| **`BR-07`** | **Key-Locked Dry Storage** | Both `DOOR 1 (KEY)` and `DOOR 2 (KEY)` on Floor 2 `DRY STORAGE ROOM` require key authorization. |
| **`BR-08`** | **Atomic AI Task Locking** | `TaskQueueManager` sets `isClaimed = true` before dispatching a `NavMeshPlus` agent to avoid two Crew colliding on the same task. |
| **`BR-09`** | **Single-Scene Multi-Floor** | No Unity scene reloads between Floor 1 & Floor 2; `Cinemachine Confiner` handles camera bounds cleanly. |
| **`BR-10`** | **WebGL Autoplay Compliance** | Browser BGM activates strictly on/after first user interaction click (`START SHIFT`). |
| **`BR-11`** | **No Synthetic Pixel Deformation** | Strictly `VT323` `400` weight, `Filter Mode = Point`, `Compression = None`, `#211314` / `#FFF6E5` ink/cream. |
| **`BR-12`** | **Anti-Fabrication Rule** | Unconfirmed mechanics (`GS`, `HDT`, `CC`, `CP`, `LAB`, `F-S-C` weights) stay paused until explicit stakeholder sign-off. |

---

## 4. End-to-End Requirements Traceability Matrix (`RTM`)

| PRD Goal | SRS ID | FRD (EARS) | User Story ID(s) | BPMN Node(s) | Unity C# Class / Asset Target | Verification Method |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `PRD-G1` | `FR-UI-01..06` | `FRD-UI-01..07` | `US-001`..`US-005` | `BPMN-03` (`Start`, `Audio Gate`) | `MenuController.cs`, `OptionsManager.cs`, `VT323 TMP` | HTML Prototype check + WebGL Smoke Test |
| `PRD-G2` | `FR-SYS-01..06` | `FRD-SYS-01..05` | `US-006`..`US-010` | `BPMN-01` (`B1-*`), `BPMN-03` | `StaffAgent.cs`, `TaskQueueManager.cs`, `Dumbwaiter.cs`, `StairPortal.cs` | Unity PlayMode 2-Floor Pathfinding & `60 FPS` Benchmark |
| `PRD-G2/G3` | `FR-SYS-07`, `FR-KIT-*` | `FRD-FAC-01..05` | `US-011`..`US-014` | `BPMN-02` (`B2-G01`), `BPMN-03` | `BreakerPanel.cs`, `StaffLockerRoom.cs`, `KeyLockedDoor.cs`, `ThreeBaySink.cs` | Interactive Door/Power State Transition Tests |
| `PRD-G2` | `FR-CTR-01..05` | `FRD-CTR-01..04` | `US-015`..`US-019` | `BPMN-01` (`B1-K01..K10`) | `CashierStation.cs`, `SodaStation.cs`, `TakeHomeStation.cs`, `OrderTicket.cs` | Order-to-KDS End-to-End Test + `[OQ-01]` gate |
| `PRD-G2/G3` | `FR-DIN-01..02` | `FRD-DIN-01..04` | `US-020`..`US-022` | `BPMN-01` (`B1-D01..D03`) | `DiningTableFSM.cs`, `FillSauceStation.cs`, `FloorAlertHUD.cs` | Table `Dirty -> Ready` & Off-Screen Alert Test |
| `PRD-G2/G3` | `FR-KIT-01..06` | `FRD-KIT-02..07` | `US-023`..`US-029` | `BPMN-02` (`B2-*`) | `PressureFryerFSM.cs`, `HoldingCabinet.cs`, `NoodleStoveStation.cs`, `PassThroughPC.cs` | Timer Boundary (`9-11s`, `60s Hold`) & `FIFO`/`Waste` Tests |
| `PRD-G3/G4` | `FR-FSC-01`, `NFR-WEB-*` | `FRD-FSC-01` | `US-030`..`US-031` | `BPMN-03` (`SCORING & WEBGL`) | `ScorecardManager.cs`, `IndexedDbSaveService.cs`, `.br` headers | WebGL Custom Domain `F5` Persistence & Bundle Size Audit (`≤40 MB`) |
| `PRD-G5` | `FR-CTR-06`, `FR-DIN-03`, `FR-KIT-07`, `FR-EVT-*`, `FR-MGR-*` | `FRD-CTR-05`, `FRD-DIN-05`, `FRD-EVT-01..03`, `FRD-MGR-01` | `US-032`..`US-038` | `BPMN-04` (`All`) | `PartyRoomController.cs` (`<10` vs `U-Shape`), `MascotRhythmGame.cs`, `ManagerAgent.cs` | Phase-2 Isolation & Manager Permission Regression Tests |
