# Business Process Model & Notation (BPMN 2.0) — JoyChick 95

| Field | Specification |
| :--- | :--- |
| **Document ID** | `JC95-BPMN-001` |
| **Project Title** | **JoyChick 95** |
| **Standard Applied** | OMG **BPMN 2.0** *(synthesized from GitHub BA/BPMN agent skills: `claude-bpmn-skill`, `okhp3-mermaid-bpmn`, and `business-requirements-analyst`)* |
| **Last Updated** | `2026-12-05` |
| **Related Canonical Docs** | [`SRS.md`](./SRS.md) · [`PRD.md`](./PRD.md) · [`FRD.md`](./FRD.md) · [`USER_STORIES.md`](./USER_STORIES.md) · [`DESIGN.md`](./DESIGN.md) |

---

## 1. BPMN 2.0 Notation & Semantic Integrity Rules

Every process model in this repository enforces strict **BPMN 2.0 control-flow integrity** (deadlock-free execution, unambiguous gateway branching, and explicit boundary-event exception handling):

| BPMN Element | Notation Standard in Diagrams | Semantic Rule Enforced in Unity Simulation |
| :--- | :--- | :--- |
| **Pool (`Participant`)** | Outer horizontal container with rotated title header | Represents independent systems or actors (`Customer`, `JoyChick 95 Store`, `One-Way Kitchen & Storage`, `Upper Floor Party Room Operations`). |
| **Swimlane (`Lane`)** | Color-coded horizontal band aligned to `DESIGN.md` tokens (`#C93B2B` `COUNTER`, `#2D756B` `KITCHEN`, `#C97B22` `DINING`, `#4A4648` `FACILITY`/`STORAGE`, `#2B5B84` `Customer`) | Assigns ownership to `Department`, `StationCode`, or system runtime controller (`TaskQueueManager`). Cross-lane communication uses dashed **Message Flows** or explicit cross-lane sequence handoffs. |
| **Start / End Event** | Thin single ring (Start) / Thick ring (Terminal End) | Every execution token created at Start must reach a matching End Event (no dangling tokens). |
| **Boundary Event (`Timer` / `Error`)** | Double circle attached cleanly to an Activity perimeter | Handles interruptions cleanly: **Non-Interrupting Timer** (Fryer toss/filter reminder) vs **Interrupting Error/Timer** (Overcook → `Burnt`; 60m Holding Expired → `Waste`). |
| **Exclusive Gateway (`X` XOR)** | Diamond marked `X` | Exactly one outgoing sequence flow executes based on mutually exclusive guards (`[Dine-In]` vs `[Take-Home]`, `[Dry]` vs `[Frozen]`, `[< 10]` vs `[>= 10]`). Paired with an explicit merge `X` or distinct terminal End Events. |
| **Parallel Gateway (`+` AND)** | Diamond marked `+` | Fires all outgoing branches simultaneously (`Emit OrderTicket` + `Dispense Drinks`, parallel kitchen stations) without guards; synchronizes at a matching join `+` before proceeding. |

---

## 2. `BPMN-01`: End-to-End Order-to-Cash & Multi-Floor Service

**Scope:** `MVP` (`GROUND FLOOR`, `UPPER FLOOR`, `COUNTER`, `KITCHEN`, `DINING`) | **Traceability:** `FR-CTR-01..05`, `FR-DIN-01..02`, `FR-KIT-01..06`, `FR-SYS-02..05`

![BPMN-01 — End-to-End Order-to-Cash & Multi-Floor Service](./assets/diagrams/en/10_bpmn_order_fulfillment.png)

### 2.1. Pool & Swimlane Specification (`BPMN-01`)

| Pool / Lane | Node ID | Element Type | Process Step & Unity Component Binding | Spatial Zone / Wireframe Anchor |
| :--- | :--- | :--- | :--- | :--- |
| **Customer** | `B1-C01` | Start Event | Customer spawns at exterior entrance and queues at Front Counter. | `ENTRANCE (Double Door)` (`Floor 1`) |
| **Customer** | `B1-C02` | User Task | Select dine-in (`Ground Floor`/`Upper Floor`) or take-home order and pay (`Cash`/`Card`/`QR`). | `COUNTER ZONE` (`Floor 1`) |
| **COUNTER** | `B1-K01` | Message Start | Receive customer order intent at `CA 1` or `CA 2`. | `CA 1` / `CA 2` (`COUNTER ZONE`) |
| **COUNTER** | `B1-K02` | Task | *"Greet customers with a smile"*, enter items, confirm payment (`OrderTicket` created). | `CA 1` / `CA 2` |
| **COUNTER** | `B1-K03` | `+` Parallel Split | Simultaneously dispatch hot food ticket to Kitchen KDS and drink order to `SODA`. | Internal `OrderTicket` bus |
| **COUNTER** | `B1-K04` | Task | Emit `OrderTicket` message to `KDS` (`TaskQueueManager`). | `KDS` / `COUNTER ZONE` |
| **COUNTER** | `B1-K05` | Task | Scoop ice and dispense beverages matching `OrderTicket` (`SODA`). | `SODA` (`COUNTER ZONE`) |
| **COUNTER** | `B1-K06` | `+` Parallel Join | Wait for beverage completion & kitchen food ready signal at Pass-Through (`PC <-> CP`). | `PC PASS-THROUGH` |
| **COUNTER** | `B1-K07` | `X` XOR Split | Route by fulfillment channel: `[Dine-In]` vs `[Take-Home]`. | `COUNTER ZONE` |
| **COUNTER** | `B1-K08` | Task (`[Dine-In]`) | Assemble dining tray; send via **Dumbwaiter (~2s)** if customer is seated on `Upper Floor`. | `COUNTER` / `SERVICE STATION` (`F1/F2`) |
| **COUNTER** | `B1-K09` | Task (`[Dine-In]`) | Verify `GS`, item completeness, and bill notes (`CC` / `CP` `[OPEN-QUESTION]`), then hand tray to guest. | `CC` / `CP` (`COUNTER ZONE`) |
| **COUNTER** | `B1-K10` | Task (`[Take-Home]`) | Cross off items on paper ticket (*chest-clipped pen*), pack sealed bag (`TAKE HOME`), hand off. | `TAKE HOME` (`COUNTER ZONE`) |
| **KITCHEN** | `B1-T01` | Message Catch | `KDS` receives `OrderTicket` from `COUNTER`. | `KITCHEN` (`Floor 1`) |
| **KITCHEN** | `B1-T02` | `+` Parallel Split | Split hot-holding pull (`FRYMAN` / `BACK UP`) and made-to-order prep (`PANTRY`, `RICE/BURGER`, `FRIES`). | One-Way `KITCHEN` |
| **KITCHEN** | `B1-T03` | Task | Quality check finished tray at **`PC PASS-THROUGH`** and notify `CP` (`COUNTER`). | `PC PASS-THROUGH <---> CP` (`Kitchen Wireframe`) |
| **DINING** | `B1-D01` | Message Catch | Detect occupied table transition to `Dirty` once customer finishes eating on `Floor 1` or `Floor 2`. | `Floor 1` / `Floor 2` Dining Zones |
| **DINING** | `B1-D02` | Task | Walk between floors (`STAIR` or receive empty trays via `Dumbwaiter`), bus dirty tray to `SINK` / `SERVICE STATION`. | `STAIR`, `SINK`, `SERVICE STATION` |
| **DINING** | `B1-D03` | Task | Wipe table using **3-pouch waist belt** (`APS spray` + `white cloth` + `pink cloth`), refill `FILL SAUCE`, unlock table seat & credit `C` score. | `FILL SAUCE` (`F1` Counter / `F2` Lab Corner) |

---

## 3. `BPMN-02`: One-Way Kitchen Production, FIFO Supply, Frying & 60m Holding

**Scope:** `MVP` (`KITCHEN` & `DRY STORAGE ROOM`) | **Traceability:** `FR-KIT-01..06`, `FR-FSC-01`, Kitchen Wireframe V2 & Dry Storage Wireframe V1

![BPMN-02 — One-Way Kitchen Production, FIFO Supply, Pressure Frying & 60m Holding](./assets/diagrams/en/11_bpmn_kitchen_fifo_holding.png)

### 3.1. Exception, Boundary Event & FIFO Rules (`BPMN-02`)

| Node / Boundary ID | Swimlane | Event / Gateway Type | Trigger Condition | System Action & Consequence |
| :--- | :--- | :--- | :--- | :--- |
| `B2-G01` | `BACK UP & STORAGE` | `X` XOR Gateway | Low dry supply vs low frozen/chilled stock | `[Dry]`: Navigate to `Floor 2` **`DRY STORAGE ROOM`**, unlock **`DOOR 1 (KEY)`** + **`DOOR 2 (KEY)`**, pull `FIFO` items (`COUNTER SUPPLY` / `SAUCE CABINET`). `[Frozen]`: Open **`WALK-IN FREEZER (<5°C)`** centered door, move `FIFO` batches to **`THAWING CABINET`** / **`CHICKEN FRIDGE`** / **`FRIES FREEZER`**. |
| `B2-B01` | `FRYMAN` | Non-Interrupting Timer Boundary (`T`) | Mid-cycle countdown inside `FRYER 1–4` (`9–11s` scaled) | Prompts player/AI *"Remind to toss chicken"* and checks periodic oil filter gauge; skipped oil filter lowers `C` & `F` quality. |
| `B2-B02` | `FRYMAN` | Interrupting Error Boundary (`!`) | Fryer timer exceeds max safe window (`[Overcook]`) | Immediately aborts normal completion token, marks batch `Burnt`, routes to **`Mark Burnt & Discard`**, increments `Waste` cost, and penalizes `F` score. |
| `B2-B03` | `FRYMAN` | Interrupting Timer Boundary (`T`) | Hot-holding batch reaches **60-minute limit (`60s` scaled)** without being served | Immediately locks batch from serving (`Cannot Serve Expired`), routes to **`Discard Expired Holding (BACK UP Waste Log)`**, protects audit `F` compliance while logging shrinkage cost. |
| `B2-P01` | `PANTRY / PC` | `+` Parallel Split | Concurrent side-dish assembly | Branch 1: `NOODLE STOVE 1–2 (20 + -)` + `BACK UP TABLE 2` + `VEGGIE SINK & PREP` + `NOODLE PREP`. Branch 2: `RICE / BURGER PREP` + `COOKED RICE POT` / `RICE COOKER` + `FRIES FREEZER` + `SMALL FRYER 1–2`. |
| `B2-P02` | `PC` | Task | Inspect assembled order against `OrderTicket` & `GS` (`[OPEN-QUESTION]`) | Passes verified tray through **`PC PASS-THROUGH <---> CP`**. |

---

## 4. `BPMN-03`: Shift Lifecycle, Facility Gates, Crew AI & Closing

**Scope:** `MVP` (with Phase-2 `MANAGER` hooks isolated) | **Traceability:** `FR-UI-06`, `FR-SYS-01..08`, `FR-FSC-01`, `NFR-WEB-01..03`

![BPMN-03 — Shift Lifecycle, Staff Room Dress Code, Facility Power & Crew AI](./assets/diagrams/en/12_bpmn_shift_lifecycle.png)

### 4.1. Key Facility & Technical Control Nodes (`BPMN-03`)

| Step / Node | Swimlane | Behavioral Detail Mapped to Repository Specs |
| :--- | :--- | :--- |
| **`STAFF ONLY DOOR` & `STAFF ROOM`** | `CREW / PLAYER` | Player/Crew enters via outer `STAFF ONLY DOOR` (`Kitchen Wireframe`), opens `STAFF ROOM` door, stores phone/bag on `Hooks` / **3 Lockers**, and equips department dress code (`DESIGN.md` §2.3: cap+hairnet, chest pen for `TAKE HOME`, 3-pouch belt for `DINING`, gray or white chef cap/apron for `KITCHEN`). |
| **`BREAKER PANEL (Pull <->)` & Audio Gate** | `FACILITY / OFFICE` | Before cooking stations activate, Crew pulls open left-side sliding panel **`Pull <->`** on the full-width **`BREAKER PANEL`** above `OFFICE` to switch Store Power `ON`; clicking `START SHIFT` simultaneously unlocks WebGL `AudioContext` (`FR-UI-06`). |
| **`TaskQueueManager` AI Dispatch Loop** | `AI CREW & TASKQUEUE` | Unselected workstations spawn AI `StaffAgent`s. Each agent polls `TaskQueueManager` filtered by `Department`/`StationCode`, atomically locks tasks with `isClaimed = true` (`FR-SYS-05`), and traverses `Ground Floor` / `Upper Floor` via `NavMeshPlus` (min 2-tile corridors) until closing signal. |
| **Deep Clean & Shutoff** | `CREW` & `FACILITY` | At `Shift Closing`, utensils pass through **`BACK UP TABLE 1` → 3-Bay Sink (`1. Sanitize` → `2. Wash & Rinse` → `3. Pre-Rinse`) → `DISHWASHER`**, `DRY STORAGE ROOM` keys/doors lock, and `BREAKER PANEL` is pulled `OFF`. |
| **Scorecard & `IndexedDB` Persist** | `SCORING & WEBGL SAVE` | Closing join (`+`) computes `F - S - C` bars, Revenue, and `Waste` totals (`FR-FSC-01`), then writes save JSON into browser **`IndexedDB`** (`NFR-WEB-03`) surviving `F5` reloads. |

---

## 5. `BPMN-04`: Upper Floor Kids Party Operations (`Phase 2`)

**Scope:** `Phase 2` (`Months 4–6`) | **Traceability:** `FR-CTR-06`, `FR-DIN-03`, `FR-KIT-07`, `FR-EVT-02`, Floor 2 & Party Room Wireframes (`v1` & `U-Shape v1`)

![BPMN-04 — Upper Floor Kids Party Workflow](./assets/diagrams/en/13_bpmn_party_room_phase2.png)

### 5.1. Party Room Variant Routing (`< 10 Guests` vs `>= 10 Guests`)

| Condition (`BPMN-04` XOR Gateway) | Target Spatial Variant | Table & Stool Configuration | Operational Notes |
| :--- | :--- | :--- | :--- |
| **`[Guest Count < 10]`** *(Default)* | [`party_room_wireframe_v1.png`](./assets/maps/party_room_wireframe_v1.png) | **5 paired brown square tables** (`3 pairs Left`, `2 pairs Right` leaving center & right-mid Mascot stage) + pink & green backless round sofa stools | `OPEN PARTY & MASCOT ZONE` in center; cake & gifts placed on `LOVE TABLE`. |
| **`[Guest Count >= 10]`** | [`party_room_u_shape_v1.png`](./assets/maps/party_room_u_shape_v1.png) | **13 brown square tables in U-Shape** (`5` bottom bridge + `4` left arm + `4` right arm) + **15 outer backless round sofa stools** | Open stage at top facing `PARTY DECOR BANNER`; inner U acts as `HOST / MASCOT & SERVING AISLE`. |

---

## 6. BPMN Validation & Deadlock Verification Audit

| Diagram | Pools & Lanes Verified | All Splits Paired / Terminated? | Boundary Exceptions Attached to Activities? | Cross-Floor Handoffs Modeled? |
| :--- | :---: | :---: | :---: | :--- |
| **`BPMN-01`** (`10_bpmn_order_fulfillment.png`) | `Customer` Pool + 3 Crew Lanes | Yes (`+` Fork→Join; `X` Take-Home & Dine-In end cleanly) | Yes (`Table Occupied -> Dirty` signal) | Yes (`COUNTER` ↔ `UPPER FLOOR` Dumbwaiter & `STAIR`) |
| **`BPMN-02`** (`11_bpmn_kitchen_fifo_holding.png`) | `BACK UP`, `FRYMAN`, `PANTRY/PC` | Yes (`X` Dry/Frozen join; `+` Split/Join) | Yes (`Toss/Filter`, `Overcook -> Burnt`, `60m Expired -> Waste`) | Yes (`Floor 2 DRY STORAGE` → `Floor 1 KITCHEN`) |
| **`BPMN-03`** (`12_bpmn_shift_lifecycle.png`) | `CREW`, `FACILITY`, `AI`, `SAVE` | Yes (`+` Run split joins cleanly at `Closing Join`) | Yes (Audio Gate + Lockout checks) | Yes (`STAIR` F1/F2 traversal + `IndexedDB`) |
| **`BPMN-04`** (`13_bpmn_party_room_phase2.png`) | `GUEST/HOST` + 3 DailyDuty Lanes | Yes (`X` Count join; `+` Parallel lanes each reach End Event) | Yes (Timer End triggers cleanup) | Yes (`Floor 1 KITCHEN` → Dumbwaiter → `Floor 2 PARTY ROOM`) |
