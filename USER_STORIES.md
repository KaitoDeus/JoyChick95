# Agile Product Backlog & User Stories — JoyChick 95

| Field | Specification |
| :--- | :--- |
| **Document ID** | `JC95-US-001` |
| **Product Title** | **JoyChick 95** |
| **Author / Solo Dev** | `KaitoDeus` |
| **Standards Applied** | **INVEST Criteria** + **Gherkin (`Given / When / Then`)** *(synthesized from GitHub `ba-zone-user-story-ac-writer`, `use-case-writer`, `pm-skills/deliver-user-stories`, and `pm-skills/deliver-acceptance-criteria`)* |
| **Last Updated** | `2026-12-05` |
| **Canonical Links** | [`PRD.md`](./PRD.md) · [`FRD.md`](./FRD.md) · [`SRS.md`](./SRS.md) · [`BPMN.md`](./BPMN.md) · [`DESIGN.md`](./DESIGN.md) |

---

## 1. Story Sizing & Priority Legend

* **Story Points (Fibonacci):** `1` (Trivial config/UI) · `2` (Simple single station/state) · `3` (Standard interaction + timer/AI) · `5` (Cross-floor/multi-component FSM) · `8` (Complex WebGL pipeline or full Phase-2 subsystem).
* **INVEST Compliance Check:** Every story below is **I**ndependent, **N**egotiable, **V**aluable, **E**stimable, **S**mall enough for a Solo Dev sprint, and **T**estable via explicit **Gherkin** scenarios.
* **Status Badges:**
  * `Prototype Ready` — Already verified in [`prototype/index.html`](./prototype/index.html), awaiting Unity port.
  * `MVP Ready` — Unblocked for Months 1–3 Unity C# implementation.
  * `MVP [OPEN-QUESTION]` — Blocked on pending domain clarification (`OQ-01` / `OQ-02` / `OQ-03` in `PRD.md` & `SRS.md`).
  * `Phase 2` — Scheduled for Months 4–6 expansion.

---

## 2. Epic Summary Overview

| Epic ID | Epic Name | Stories Covered | Release Scope | Total Points |
| :--- | :--- | :--- | :---: | :---: |
| **`EP-01`** | Out-of-Shift Pixel UI, `VT323` & WebGL Audio Shell | `US-001` – `US-005` | `MVP` | `12` |
| **`EP-02`** | Multi-Floor Runtime, `STAIR`/`Dumbwaiter` & Crew AI | `US-006` – `US-010` | `MVP` | `23` |
| **`EP-03`** | Facility Access, `STAFF ROOM`, `BREAKER PANEL` & Sanitation | `US-011` – `US-014` | `MVP` | `13` |
| **`EP-04`** | `COUNTER` Front-of-House Order & Packing Loop | `US-015` – `US-019` | `MVP` | `15` |
| **`EP-05`** | `DINING` Two-Floor Service, Bus-Clearing & Alerts | `US-020` – `US-022` | `MVP` | `11` |
| **`EP-06`** | `KITCHEN` One-Way Production, `FIFO` & `Holding Time` | `US-023` – `US-029` | `MVP` *(+P2 QC)* | `28` |
| **`EP-07`** | `F-S-C` Scorecard, `IndexedDB`, `PARTY ROOM` & `MANAGER` | `US-030` – `US-038` | `MVP` (`30–31`) / `P2` (`32–38`) | `44` |

---

## 3. Detailed User Stories & Gherkin Acceptance Criteria

### Epic `EP-01`: Out-of-Shift Pixel UI, `VT323` & WebGL Audio Shell

#### **`US-001` — Main Menu Storefront & Pixel Typography**
* **Story:** *As a* browser gamer visiting **JoyChick 95**, *I want* to see a crisp dusk storefront Main Menu rendered with pixel buttons and Vietnamese/English `VT323` typography, *so that* I immediately feel the game's parody identity with zero visual blur.
* **Meta:** Priority: `Must` | Points: `2` | Status: `Prototype Ready` | Trace: `FRD-UI-01`, `DESIGN.md`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Happy Path — Main Menu Render):** **Given** the WebGL canvas loads at `16:9` (`1280×720` / `1600×900` / `1920×1080`), **When** the Main Menu initializes, **Then** the unbranded chicken-bucket storefront, `JoyChick 95` badge, `Baby Chick Chef` mascot, and 4 vertical buttons (`PLAY`, `OPTION`, `CREDITS`, `QUIT`) render with `Filter Mode = Point` and `VT323-Regular` (`400` weight, no `#000000`/`#FFFFFF`).

#### **`US-002` — 2-Step `PLAY` Department & Station Selector (`MANAGER` Locked)**
* **Story:** *As a* Crew player, *I want* to select my department (`COUNTER`, `DINING`, or `KITCHEN`) and specific `StationCode` before starting my shift while seeing `MANAGER` clearly locked, *so that* I understand my assigned shift role and Phase-2 roadmap upfront.
* **Meta:** Priority: `Must` | Points: `3` | Status: `Prototype Ready` | Trace: `FRD-UI-02/03/04`, `BPMN-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Happy Path — Station Selection):** **Given** I am on `SELECT DEPARTMENT`, **When** I pick `KITCHEN` → click `NEXT` → choose `FRYMAN` → click `START SHIFT`, **Then** Step 2 displays all 6 kitchen stations with core notes (`"Remind to toss chicken"`) and launches the shift at `FRYMAN`.
  * **AC-02 (Locked Slot Interaction):** **Given** I am on `SELECT DEPARTMENT`, **When** I click the `MANAGER` card, **Then** `NEXT` remains disabled, the card performs a horizontal shake, and the localized notice (`"In Development"` / `"Đang phát triển"`) appears.

#### **`US-003` — Bilingual `OPTION` Settings (`VI` / `EN` & Display)**
* **Story:** *As a* bilingual player, *I want* to adjust `Master`/`BGM`/`SFX` sliders, switch between `Tiếng Việt` and `English`, toggle `Subtitle`, and save my `16:9` resolution and window mode, *so that* the game respects my language and comfort preferences across sessions.
* **Meta:** Priority: `Should` | Points: `3` | Status: `Prototype Ready` | Trace: `FRD-UI-05`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Language Switch & Persistence):** **Given** I open `OPTION` and switch Language from `Tiếng Việt` to `English`, **When** I click `SAVE & BACK` and reload (`F5`), **Then** all UI headings, station codes (`RICE/BURGER`, `FRIES`, `GROUND FLOOR`, `UPPER FLOOR`), and audio levels reload in `English` from `IndexedDB`/`LocalStorage`.
  * **AC-02 (Default Reset):** **Given** sliders were customized, **When** I click `DEFAULT`, **Then** volumes reset cleanly to `Master = 80%`, `BGM = 65%`, `SFX = 90%`.

#### **`US-004` — `CREDITS & POLICIES` Modal & WebGL Safe `QUIT`**
* **Story:** *As a* web player, *I want* to view clear parody copyright credits/privacy info and exit a shift safely via a `QUIT` confirmation dialog, *so that* clicking `QUIT` in a browser tab never freezes or leaves a broken blank page.
* **Meta:** Priority: `Could` | Points: `2` | Status: `Prototype Ready` | Trace: `FRD-UI-07`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (WebGL Safe Quit State):** **Given** I click `QUIT` and confirm `YES`, **When** the browser blocks `window.close()`, **Then** active BGM fades out and a safe confirmation screen appears with a working `RETURN TO MAIN MENU` button.

#### **`US-005` — WebGL First-Click Audio Autoplay Gate**
* **Story:** *As a* browser player, *I want* BGM and 8-bit click SFX to unlock seamlessly upon my first menu click or `START SHIFT` press, *so that* audio never triggers browser Autoplay console errors or muted lockouts.
* **Meta:** Priority: `Must` | Points: `2` | Status: `MVP Ready` | Trace: `FRD-UI-06`, `BR-10`, `BPMN-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Autoplay Unlock):** **Given** Chrome/Edge/Firefox enforces muted pre-gesture policies on initial load, **When** the user executes their first click on any menu button or `START SHIFT`, **Then** `AudioContext` transitions to `running` and BGM plays scaled by `Master × BGM`.

---

### Epic `EP-02`: Multi-Floor Runtime, `STAIR`/`Dumbwaiter` & Crew AI

#### **`US-006` — Single-Scene Concurrent Multi-Floor Simulation**
* **Story:** *As a* player in a multi-story store, *I want* customers eating on `UPPER FLOOR` and Crew working on `GROUND FLOOR` to run continuously at `≥ 60 FPS` without loading screens, *so that* store pacing never breaks when I walk upstairs.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-SYS-01`, `BR-09`, `07_shift_lifecycle_fsm.png`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Continuous Background Simulation):** **Given** a dine-in guest is seated at the `UPPER FLOOR` `8-Seat Table` and the camera focuses `GROUND FLOOR`, **When** their meal timer finishes, **Then** the table transitions to `DIRTY` and triggers a Floor 2 clean task without the player visiting Floor 2 first.

#### **`US-007` — `STAIR` Floor Traversal & `Cinemachine Confiner` Switch**
* **Story:** *As a* `DINING` or `BACK UP` Crew agent, *I want* to walk between `GROUND FLOOR` and `UPPER FLOOR` via the `≥ 2-tile` wide `STAIR` smoothly with automatic camera boundary switching, *so that* moving between floors feels instant and never clips the view into empty void space.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-SYS-02/03`, `Floor 1 & 2 Wireframes`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Bi-Directional Stair Transition):** **Given** the player reaches `STAIR` on `Ground Floor`, **When** walking into the stair trigger zone, **Then** the player sprite teleports smoothly to the `Upper Floor` `STAIR` landing (between `LAB` and `SERVICE STATION`) and `Cinemachine Confiner` switches bounds to `Upper Floor` within one frame.

#### **`US-008` — `Dumbwaiter` Cross-Floor Tray Transport**
* **Story:** *As a* `COUNTER` or `DINING` Crew member, *I want* to send prepared trays from `GROUND FLOOR` up to `UPPER FLOOR` `SERVICE STATION` (and empty dirty trays back down) via the `Dumbwaiter`, *so that* carrying multiple upstairs orders is fast and authentic.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-SYS-04`, `BPMN-01/04`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Upward Food Transfer):** **Given** the player holds an assembled `Upper Floor` tray and interacts (`E`/`Space`) with `Dumbwaiter`, **When** the `~2s` lift countdown finishes, **Then** the tray arrives at `Upper Floor` `SERVICE STATION` intact with `OrderTicket` ID preserved.
  * **AC-02 (Occupied Lift Edge Case):** **Given** the `Dumbwaiter` already holds an unclaimed tray, **When** another agent interacts to load a second batch, **Then** the UI prompts `"Lift occupied — clear destination first"` rather than overwriting the first tray.

#### **`US-009` — Atomic AI Crew Task Dispatch (`TaskQueueManager`)**
* **Story:** *As a* solo player managing one station, *I want* AI Crew (`StaffAgent`) to autonomously staff unselected stations and claim tasks without colliding on the same ticket or dirty table, *so that* the store operates as a realistic team.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-SYS-05`, `BR-08`, `BPMN-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Mutex Claim Lock):** **Given** two idle `DINING` AI agents detect one `DIRTY` booth on `Upper Floor`, **When** AI-1 claims the task from `TaskQueueManager`, **Then** `task.isClaimed` becomes `true` synchronously, AI-2 skips it cleanly, and AI-1 pathfinds via `NavMeshPlus`.

#### **`US-010` — Top-Down 4-Directional Control, `Y-Sort` & `IInteractable`**
* **Story:** *As a* player walking behind counters and around tables, *I want* responsive 4-directional movement (`Gravity Scale = 0`), accurate `Y-Sort` occlusion, and clear `E`/`Space` highlight prompts on nearby workstations, *so that* controls feel snappy during peak rushes.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-SYS-02`, `FR-SYS-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Permission-Checked Highlight):** **Given** a `COUNTER` player stands near `COUNTER` (`SODA`) vs `KITCHEN` (`FRYER 1`), **When** facing each object, **Then** `SODA` highlights as interactable (`CanInteract == true`), whereas `FRYER 1` displays a role-restricted indicator (`CanInteract == false` for `COUNTER` Crew).

---

### Epic `EP-03`: Facility Access, `STAFF ROOM`, `BREAKER PANEL` & Sanitation

#### **`US-011` — `STAFF ONLY DOOR` & `STAFF ROOM` Dress Code Gate**
* **Story:** *As a* starting Crew member, *I want* to enter via `STAFF ONLY DOOR` behind `Kitchen`, store personal items in the `3 Lockers` / `Hooks` inside `STAFF ROOM`, and equip my department uniform before entering kitchen prep, *so that* hygiene and department silhouettes (`DESIGN.md` §2.3) are visually enforced.
* **Meta:** Priority: `Should` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-FAC-01`, `BR-02/06`, `BPMN-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Equip Department Gear):** **Given** the agent interacts inside `STAFF ROOM` (`Hooks` / `3 Lockers`), **When** uniform prep completes for `DINING`, **Then** the character swaps to black cap+hairnet, red polo, and the 3-pouch belt (`APS spray + white cloth + pink cloth`), unlocking active shift start.

#### **`US-012` — `BREAKER PANEL` Left Pull Door (`Pull <->`) Power Toggle**
* **Story:** *As a* Crew opener/closer, *I want* to pull open the left sliding panel (`Pull <->`) on the full-width `BREAKER PANEL` above `OFFICE` to switch kitchen power `ON` at Opening and `OFF` at Closing, *so that* store appliances follow a realistic power-up workflow.
* **Meta:** Priority: `Should` | Points: `2` | Status: `MVP Ready` | Trace: `FRD-FAC-02`, `Kitchen Wireframe`, `BPMN-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Power-Gated Appliances):** **Given** `BREAKER PANEL` is in state `OFF`, **When** a player attempts to turn on `FRYER 1` or `NOODLE STOVE 1`, **Then** the UI warns `"Power OFF — Switch ON BREAKER PANEL above OFFICE"`; after sliding `Pull <->` to `ON`, fryers and stoves begin preheating.

#### **`US-013` — Floor 2 `DRY STORAGE ROOM` Dual Key-Locked Access**
* **Story:** *As a* `BACK UP` Crew or `MANAGER`, *I want* `DRY STORAGE ROOM` (`DOOR 1 (KEY)` and `DOOR 2 (KEY)` separated by the windowed vestibule) to enforce key ownership before allowing dry-goods restocking, *so that* store inventory access feels controlled.
* **Meta:** Priority: `Should` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-FAC-03`, `BR-07`, `Dry Storage Wireframe`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Locked vs Keyed Entry):** **Given** a regular `DINING` Crew without a storage key interacts with `DOOR 1 (KEY)`, **When** attempting to open it, **Then** access is denied (`"Key Required"`); **Given** a `BACK UP` or `MANAGER` holding the key, **Then** both `DOOR 1` and `DOOR 2` unlock smoothly to access the 5 `DRY GOODS RACK`s.

#### **`US-014` — Sequential `3-Bay Sink` & `DISHWASHER` Shift Closing Clean**
* **Story:** *As a* `KITCHEN` closing Crew, *I want* dirty trays and tools to move sequentially through `1. Sanitize` → `2. Wash & Rinse` → `3. Pre-Rinse` → `DISHWASHER` beside `UR SINK`, *so that* closing sanitation earns full `C (Cleanliness)` points.
* **Meta:** Priority: `Should` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-FAC-05`, `BR-05`, `Kitchen Wireframe`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Ordered 3-Bay Sequence):** **Given** the agent holds dirty fryer baskets/tongs at Closing, **When** placing them directly into `DISHWASHER` without passing Bays `1`, `2`, and `3`, **Then** the prompt enforces sequential pre-wash (`"Pre-wash in 3-Bay Sink first"`), crediting `C` bonus once `DISHWASHER` completes its cycle.

---

### Epic `EP-04`: `COUNTER` Front-of-House Order & Packing Loop

#### **`US-015` — Greet Customer, Enter Order & Emit `OrderTicket` (`CA 1` / `CA 2`)**
* **Story:** *As a* `CA 1` or `CA 2` Cashier, *I want* to greet queued guests, enter Dine-In (`Floor 1`/`Floor 2`) or `TAKE HOME` items, accept payment, and emit an `OrderTicket` to `KDS`, *so that* orders enter the store pipeline smoothly without queue abandonment.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-CTR-01`, `BPMN-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Order & Ticket Creation):** **Given** a customer queues at `CA 1` (south of `COUNTER ZONE`), **When** the cashier interacts (`E`), confirms greeting + items + payment, **Then** cash/sales increment, `OrderTicket(orderId, channel, items, createdAt)` appears on `KDS`, and `SODA` receives a beverage subtask if drinks are included.

#### **`US-016` — Beverage Dispensing (`SODA`) Matching `OrderTicket`**
* **Story:** *As a* `SODA` Crew, *I want* to scoop ice and fill cups matching active `OrderTicket` drink counts at `COUNTER ZONE`, *so that* trays and take-home bags never miss beverages or stall hand-offs.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-CTR-02`, `BPMN-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Exact Beverage Match):** **Given** an `OrderTicket` requests `2x Sparkling Berry Soda`, **When** `SODA` dispenses 2 iced cups and places them at the pickup slot, **Then** the drink line turns `READY` on the `OrderTicket`.

#### **`US-017` — Note Check, Cross-Off & Bag Hand-Off (`TAKE HOME`)**
* **Story:** *As a* `TAKE HOME` Crew (always wearing the chest-clipped pen), *I want* to verify all hot items from `PC PASS-THROUGH`, pair `SODA` drinks, cross off notes on the paper ticket, and hand off sealed bags, *so that* take-home guests receive 100% accurate orders.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-CTR-03`, `DESIGN.md` §2.3
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Missing Item Guard):** **Given** hot fries are missing from an active `Take-Home` tray, **When** `TAKE HOME` finishes cross-off check before receiving fries, **Then** the incomplete line flashes red on the ticket UI (`"Missing item: FRIES"`), preventing a partial hand-off unless forced (which penalizes `S`).

#### **`US-018` — Counter Coordination (`CC`) `[OPEN-QUESTION: OQ-01]`**
* **Story:** *As a* `CC` Crew member, *I want* to monitor Zalo coordination notes and Counter order completion `[exact Unity interaction TBD in OQ-01]`, *so that* Counter bottlenecks are resolved rapidly during peak shifts.
* **Meta:** Priority: `Should` | Points: `2` | Status: `MVP [OPEN-QUESTION]` | Trace: `FRD-CTR-04`, `OQ-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Blocked Pending Confirmation):** **Given** `CC` core note (`"Check Zalo / Monitor order completion"`) exists in `SRS.md`, **When** stakeholder confirms the exact UI mini-game and whether `CC` launches in Month 1–3 `MVP` (`OQ-02`), **Then** concrete Gherkin pass/fail rules will be locked prior to coding `CC`.

#### **`US-019` — Evening `GS`, Quantity & Bill Check (`CP`) `[OPEN-QUESTION: OQ-01]`**
* **Story:** *As a* `CP` evening Counter Crew (`15.0–23.0`), *I want* to verify `GS`, item quantities, and bill notes before trays leave `COUNTER`, *so that* evening rush orders maintain zero discrepancies.
* **Meta:** Priority: `Should` | Points: `2` | Status: `MVP [OPEN-QUESTION]` | Trace: `FRD-CTR-05`, `OQ-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Blocked Pending `GS` Definition):** **Given** `CP` specifies `"Check GS, Quantity / Bill notes"`, **When** `GS` is formally defined in `OQ-01` and `CP` ↔ `PC PASS-THROUGH` handoff rules are signed off, **Then** testable quality-gate criteria will be added here.

---

### Epic `EP-05`: `DINING` Two-Floor Service, Bus-Clearing & Alerts

#### **`US-020` — `GROUND FLOOR` Guest Support, Bus-Clearing & 3-Pouch Wiping**
* **Story:** *As a* `GROUND FLOOR` Dining Crew wearing the 3-pouch belt, *I want* to clear dirty trays from `Red Sofa Bench`, `4p Booth`, `8-Seat Table`, and `Kids Chair` zones to `SINK`/`SERVICE STATION` and wipe surfaces clean, *so that* tables turn over quickly for new guests and `C` stays high.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-DIN-01/02`, `Floor 1 Wireframe`, `06_dining_table_fsm.png`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Table `Dirty` → `Ready` Transition):** **Given** a `Ground Floor` `4p Booth` transitions to `Dirty` after guests depart, **When** `DINING` Crew interacts to clear trays to `SINK` and runs the spray + wipe action (`APS + white/pink cloth`), **Then** the table state returns to `Ready` and adds to `C` score.

#### **`US-021` — `UPPER FLOOR` Dining Care & Corner `FILL SAUCE` Restock**
* **Story:** *As an* `UPPER FLOOR` Dining Crew, *I want* to receive upstairs trays at `SERVICE STATION` (via `Dumbwaiter`/`STAIR`), clear dirty tables across the elongated left wing and central hall, and keep the corner `FILL SAUCE` station stocked, *so that* Floor 2 families never wait for condiments or clean seats.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-DIN-02/03`, `Floor 2 Wireframe`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Upper Floor Sauce Refill):** **Given** `FILL SAUCE` (at Floor 2 `STAIR`/`LAB` corner) reaches `0` stock, **When** `DINING` Crew brings a sauce refill canister from `SERVICE STATION` and interacts, **Then** condiment level resets to `100%` and clears any low-condiment guest wait warning.

#### **`US-022` — Blinking Off-Screen Cross-Floor Alerts**
* **Story:** *As a* player operating on `GROUND FLOOR`, *I want* a non-intrusive blinking floor indicator whenever `UPPER FLOOR` has accumulated dirty tables or waiting guests, *so that* multi-floor play feels fair rather than punishing my visibility.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-DIN-04`, `FR-SYS-06`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Off-Screen Floor Warning):** **Given** player camera focuses `Ground Floor` and ≥ 2 `Upper Floor` tables remain `Dirty` beyond `15s`, **When** threshold crosses, **Then** the `UPPER FLOOR` HUD pill blinks Honey Gold (`#F2A93B`) until addressed.

---

### Epic `EP-06`: `KITCHEN` One-Way Production, `FIFO` & `Holding Time`

#### **`US-023` — `FIFO` Replenishment from `WALK-IN FREEZER` & `DRY STORAGE`**
* **Story:** *As a* `BACK UP` Crew, *I want* to restock `THAWING CABINET`, `CHICKEN FRIDGE`, `FRIES FREEZER`, `COUNTER SUPPLY`, and `SAUCE CABINET` strictly following `FIFO`, *so that* kitchen stations never stall mid-rush or serve expired stock.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-KIT-02`, `BPMN-02`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Oldest Batch Pulled First):** **Given** `WALK-IN FREEZER (<5°C)` holds Chicken Lot A (`T=08:00`) and Lot B (`T=09:00`), **When** `BACK UP` transfers 1 crate to `THAWING CABINET`, **Then** Lot A is selected automatically before Lot B (`FIFO`).

#### **`US-024` — `BREADING TABLE` Coating & Resting Timer (`FRYMAN`)**
* **Story:** *As a* `FRYMAN`, *I want* to coat thawed chicken cleanly at `BREADING TABLE` and observe the short breading/resting progress bar before dropping into `FRYER 1–4`, *so that* authentic fried crust quality feeds directly into `F` score.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP Ready` | Trace: `FRD-KIT-03`, `BPMN-02`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Breading → Ready-to-Fry):** **Given** `FRYMAN` loads thawed chicken onto `BREADING TABLE` (`Kitchen Wireframe`), **When** bread-and-shake completes and resting bar fills (`100%`), **Then** batch transitions to `Prepped` ready for `FRYER 1–4`.

#### **`US-025` — `FRYER 1–4` Pressure Frying (`9–11s`), Toss Reminder & Oil Filter**
* **Story:** *As a* `FRYMAN`, *I want* `FRYER 1–4` to run a `9–11s` scaled pressure-fry cycle (`165–175°C`) with a *"Remind to toss chicken"* signal, periodic oil-filter gauge, and overcook `Burnt` error detection, *so that* managing all 4 fryers captures real kitchen adrenaline.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-KIT-03/04`, `BPMN-02` (`B2-B01/B02`)
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Toss & On-Time Extraction):** **Given** a breaded batch starts frying inside `FRYER 1`, **When** the mid-cycle toss prompt fires, player presses `E` to toss, and extracts cleanly at `Ready`, **Then** crispy chicken transfers to Hot-Holding with peak `F` rating.
  * **AC-02 (Overcook Burnt Failure):** **Given** `FRYER 1` reaches `Ready` and sits uncollected past the burn grace window, **When** `Overcook` boundary event fires, **Then** batch state transitions to `Burnt`, forcing discard to `Waste` and deducting `F`.

#### **`US-026` — `60-Minute Holding Time` Countdown & Mandatory `Waste` Discard**
* **Story:** *As a* `FRYMAN` or `BACK UP` Crew, *I want* every hot-held batch to display a `60s` scaled (`60-minute`) countdown and move expired batches into `Waste`, *so that* guests are never served stale chicken during slow intervals.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `FRD-KIT-05`, `BR-04`, `05_kitchen_batch_fsm.png`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Holding Expiry → Waste):** **Given** a cooked chicken tray sits in Hot-Holding for `60s` without `OrderTicket` consumption, **When** the timer hits `00:00`, **Then** the tray turns `EXPIRED_WASTE`, cannot pass through `PC`, and logs COGS loss when dumped into `Waste`.

#### **`US-027` — `PANTRY` Pasta & Side Prep (`NOODLE STOVE 1–2`, `VEGGIE SINK`) `[OQ-01]`**
* **Story:** *As a* `PANTRY` Crew, *I want* to cook pasta & sauces on `NOODLE STOVE 1–2` (`20 + -` temp controls), wash/cut vegetables at `VEGGIE SINK & PREP`, stage at `BACK UP TABLE 2`, assemble at `NOODLE PREP`, and perform the `HDT` check `[OQ-01]`, *so that* non-fried items sync with fried chicken orders.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP [OPEN-QUESTION]` | Trace: `FRD-KIT-06`, `Kitchen Wireframe`, `OQ-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Parallel Noodle & Veggie Prep):** **Given** an `OrderTicket` calls for parody spaghetti, **When** `PANTRY` heats sauce on `NOODLE STOVE 1`, preps veg at `VEGGIE SINK`, and combines at `NOODLE PREP`, **Then** pasta tray routes to `PC PASS-THROUGH` *(awaiting `OQ-01` confirmation of exact `HDT` rule before final validation)*.

#### **`US-028` — `RICE/BURGER PREP` & `FRIES` (`SMALL FRYER 1–2`) `[OQ-01]`**
* **Story:** *As a* `RICE/BURGER` or `FRIES` Crew, *I want* to scoop hot rice from `COOKED RICE POT` / `RICE COOKER`, assemble burgers at the upper half of the split table (`RICE / BURGER PREP`), and fry/portion fries from `FRIES FREEZER` in `SMALL FRYER 1–2`, *so that* combos assemble accurately per ticket.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP [OPEN-QUESTION]` | Trace: `FRD-KIT-06`, `Kitchen Wireframe`, `OQ-01/03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Combo Portioning):** **Given** `RICE/BURGER` & `FRIES` receive a ticket line, **When** rice/burger and drained fries are plated to ticket quantity, **Then** finished plates advance to `PC PASS-THROUGH` *(pending `OQ-01` `GS` definition)*.

#### **`US-029` — Final Dish QC & Pass-Through (`PC PASS-THROUGH <---> CP`)**
* **Story:** *As a* `PC` Crew stationed beside the bottom-right kitchen pass counter, *I want* to match assembled kitchen items against `OrderTicket` and `GS` (`[OQ-01]`) before placing them onto `PC PASS-THROUGH`, *so that* `COUNTER` (`CP` / `TAKE HOME`) never receives wrong dishes.
* **Meta:** Priority: `Should` | Points: `2` | Status: `MVP [OPEN-QUESTION]` | Trace: `FRD-KIT-07`, `BPMN-01/02`, `OQ-01/02`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Blocked Pending `OQ-01/02`):** **Given** `PC` sits primarily on evening Shift 2 in roster data (`15.0–23.0`), **When** `MVP` station subset (`OQ-02`) and `GS` rule (`OQ-01`) are confirmed, **Then** `PC` either gates every kitchen hand-off in `MVP` or activates dynamically as Shift 2 AI/player role.

---

### Epic `EP-07`: Scorecard, `IndexedDB`, `PARTY ROOM` & `MANAGER`

#### **`US-030` — End-of-Shift `F - S - C` Scorecard & `Waste` Summary `[OQ-03]`**
* **Story:** *As a* Crew player finishing a shift, *I want* a clear End-of-Shift breakdown showing Sales Revenue, `Waste` count/cost, and my **`F – S – C`** ratings, *so that* I know which operational pillar to improve next shift.
* **Meta:** Priority: `Must` | Points: `3` | Status: `MVP [OPEN-QUESTION]` | Trace: `FRD-FSC-01`, `BPMN-03`, `OQ-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Summary Display):** **Given** shift timer completes and closing sanitization wraps up, **When** `Closing Join` completes, **Then** the Shift Summary modal displays Sales, `Waste`, and `F`, `S`, `C` pillar bars *(exact point math awaits `OQ-03` lock)*.

#### **`US-031` — `IndexedDB` Persistence (`F5` Safe) & Brotli WebGL Budget (`≤ 40 MB`)**
* **Story:** *As a* player playing on the custom domain, *I want* my day progression, unlocked savings, and settings stored automatically in `IndexedDB` inside a lightweight Brotli WebGL build (`≤ 35–40 MB`), *so that* refreshing the tab (`F5`) never loses progress.
* **Meta:** Priority: `Must` | Points: `5` | Status: `MVP Ready` | Trace: `NFR-WEB-01..03`, `BPMN-03`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (`F5` Survival & Bundle Size Audit):** **Given** a shift summary finishes and saves JSON to `IndexedDB`, **When** the player presses `F5` and reopens the game on Chrome/Edge/Firefox, **Then** saved progression reloads accurately and network transfer on cold load measures `≤ 40 MB` compressed (`Content-Encoding: br`).

#### **`US-032` — *(Phase 2)* `PARTY DECOR` Setup & `<10` vs `>=10` U-Shape `PARTY ROOM`**
* **Story:** *As a* `CC / PARTY DECOR` Crew on a weekend party booking, *I want* to pull balloons, pump, and letter boards from `STORAGE NOOK`, decorate `PARTY DECOR BANNER` & `LOVE TABLE (Cake, Gift & Props)`, open 2-way `Party Door <->`, and toggle the room between Standard (`<10` guests) and U-Shape (`>=10` guests), *so that* small and large birthday groups fit naturally.
* **Meta:** Priority: `Should` | Points: `8` | Status: `Phase 2` | Trace: `FRD-CTR-05`, `FRD-EVT-01`, `Party Room V1 & U-Shape V1`, `BPMN-04`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (U-Shape Trigger at `>= 10` Guests):** **Given** a scheduled `Kids Party` booking arrives with `guestCount = 12`, **When** `PartyRoomController` initializes Floor 2 `PARTY ROOM`, **Then** the room spawns the **13-table U-Shape Banquet + 15 outer pink/green stools** leaving the central `HOST / MASCOT & SERVING AISLE` clear.
  * **AC-02 (Standard Trigger at `< 10` Guests):** **Given** `guestCount = 8`, **When** initialized, **Then** the room spawns the **5 paired brown table clusters** (`3` left, `2` right) per `party_room_wireframe_v1.png`.

#### **`US-033` — *(Phase 2)* `2NDTC` Table-Side Care & Upselling**
* **Story:** *As a* `DINING` Crew assigned `2NDTC`, *I want* to patrol tables and fulfill suggestive side-dish/drink add-on prompts, *so that* average ticket value (`S` & Sales) grows during Floor 1/Floor 2 family meals.
* **Meta:** Priority: `Could` | Points: `3` | Status: `Phase 2` | Trace: `FRD-DIN-05`, `FR-DIN-03`, `BPMN-04`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Upsell Add-On Loop):** **Given** `DailyDutyType.SECOND_TC` is active and a seated table raises an upsell bubble, **When** `2NDTC` Crew accepts (`E`) and delivers a side/drink via `SODA`/`COUNTER`, **Then** bonus ticket revenue is added.

#### **`US-034` — *(Phase 2)* `MASCOT` Baby Chick Suit & `SPK L/R` Rhythm Entertainment**
* **Story:** *As a* `PANTRY / MASCOT` Crew on a booked party day, *I want* to put on the `Baby Chick Chef` Mascot costume, enter `PARTY ROOM`, and play a rhythm prompt near `SPK L/R`, *so that* children's *Joy* (`S` score) stays high throughout the party.
* **Meta:** Priority: `Could` | Points: `5` | Status: `Phase 2` | Trace: `FRD-EVT-02`, `BPMN-04`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Party Joy Bonus):** **Given** `PARTY ROOM` audio is playing from `SPK L/R` and `MASCOT` completes timed rhythm hits inside the party stage, **When** streak reaches threshold, **Then** Guest *Joy* increases and awards end-of-party `S` bonus.

#### **`US-035` — *(Phase 2)* Self-Ordering Kiosk & Delivery App Tablets (`COUNTER`)**
* **Story:** *As a* `COUNTER` Crew during Phase 2 rushes, *I want* to clear Self-Ordering Kiosk paper jams and handle 3PL delivery tablet orders, *so that* queues don't stall on multi-channel peaks.
* **Meta:** Priority: `Could` | Points: `5` | Status: `Phase 2` | Trace: `FR-CTR-07`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Kiosk Paper Jam Fix):** **Given** a Kiosk enters `Jammed` state, **When** `COUNTER` Crew interacts (`E`) for `~2s`, **Then** Kiosk resumes taking self-orders automatically.

#### **`US-036` — *(Phase 2)* Saigon Rainstorm Weather Event & Rush Scaling**
* **Story:** *As a* store player during Phase 2, *I want* sudden tropical rainstorms outside the storefront windows to shift demand from walk-in tables toward surged Delivery tablet tickets, *so that* every shift adapts dynamically to HCMC weather rhythms.
* **Meta:** Priority: `Could` | Points: `5` | Status: `Phase 2` | Trace: `FRD-EVT-03`, `FR-EVT-01`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Weather Demand Shift):** **Given** `Saigon Rainstorm` FX activates outside glass windows, **When** rain persists, **Then** walk-in spawn rate drops while Delivery `OrderTicket` frequency doubles at `COUNTER` & `KDS`.

#### **`US-037` — *(Phase 2)* Surprise `F-S-C` Inspector Audit**
* **Story:** *As a* shift player aiming for top ratings, *I want* an unannounced Store Inspector to patrol `Ground Floor`, `Upper Floor` (`TOOL ROOM`), and `KITCHEN` verifying chemical locks, Crew dress code, and `Holding Time` compliance, *so that* maintaining discipline has meaningful stakes.
* **Meta:** Priority: `Could` | Points: `5` | Status: `Phase 2` | Trace: `FR-EVT-03`, `BR-02..07`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Audit Compliance Pass/Fail):** **Given** Inspector enters store, **When** `TOOL ROOM` / `DRY STORAGE` are locked, zero expired `Holding Time` batches sit in Hot-Holding, and dining tables are clean, **Then** Audit awards `F-S-C` gold star; otherwise exact violations deduct points with itemized feedback.

#### **`US-038` — *(Phase 2)* `MANAGER` Unlock (`ManagerAgent`, Shift Roster & P&L)**
* **Story:** *As an* experienced player unlocking the `MANAGER` card on `SELECT DEPARTMENT`, *I want* cross-department station access, a passive Crew speed-boost *Aura*, daily `Total Hour` / `DailyDutyType` scheduling, and a Store P&L dashboard, *so that* I experience full Store Leader progression without rewriting any Crew code.
* **Meta:** Priority: `Should` | Points: `8` | Status: `Phase 2` | Trace: `FRD-MGR-01`, `joychick95-unity-architecture`
* **Acceptance Criteria (Gherkin):**
  * **AC-01 (Universal Station Access & Aura):** **Given** `ManagerAgent : StaffAgent` has `allowedDepts = {Counter, Dining, Kitchen, Management}`, **When** walking near busy stations or interacting (`E`) anywhere across both floors, **Then** nearby AI Crew receive speed-boost *Aura* and every `IInteractable` permits direct manager intervention cleanly.
