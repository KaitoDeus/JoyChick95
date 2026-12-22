# Software Requirements Specification (SRS) — JoyChick 95

## Document Control

| Field | Specification |
| :--- | :--- |
| **Document ID** | `JC95-SRS-001` |
| **Project Title** | **JoyChick 95** |
| **Document Version** | `1.0` — Month 0 Baseline (Analysis & Specification prior to Unity coding) |
| **Effective / Last Updated** | `2026-12-22` |
| **Author / Solo Dev** | `KaitoDeus` |
| **Target Technology** | Unity 2D (URP / C#) → WebGL on Custom Domain (Brotli `.br`) |
| **Public Repository** | `https://github.com/KaitoDeus/JoyChick95` |
| **Maintenance Policy** | Automatically updated daily upon completion of every project task or milestone. |
| **Related Public Files** | [`README.md`](./README.md) · [`AGENTS.md`](./AGENTS.md) · [`CONTRIBUTING.md`](./CONTRIBUTING.md) · [`LICENSE`](./LICENSE) · [`SECURITY.md`](./SECURITY.md) · [`HISTORY.md`](./HISTORY.md) · [`MEMORY.md`](./MEMORY.md) · [`DESIGN.md`](./DESIGN.md) · [`PRD.md`](./PRD.md) · [`FRD.md`](./FRD.md) · [`USER_STORIES.md`](./USER_STORIES.md) · [`BPMN.md`](./BPMN.md) · [`Assets/Scripts/Runtime/Core/GameManager.cs`](./Assets/Scripts/Runtime/Core/GameManager.cs) · [`Assets/Editor/JoyChick95SetupTool.cs`](./Assets/Editor/JoyChick95SetupTool.cs) · [`Assets/WebGLTemplates/JoyChick95/index.html`](./Assets/WebGLTemplates/JoyChick95/index.html) · [`Assets/Resources/Fonts/VT323-Regular.ttf`](./Assets/Resources/Fonts/VT323-Regular.ttf) |

> **Diagram Standard:** System architecture and workflow figures are rendered as StarUML-style color-coded PNG diagrams under `Assets/diagrams/en/`.

---

## Table of Contents

1. [Introduction & Project Overview](#1-introduction--project-overview)
2. [Overall System Description & Shift Station Mapping](#2-overall-system-description--shift-station-mapping)
3. [Functional Requirements](#3-functional-requirements)
4. [Non-Functional Requirements](#4-non-functional-requirements)
5. [Analysis & Design Diagrams (StarUML Standard)](#5-analysis--design-diagrams-staruml-standard)
6. [Scope Matrix: MVP vs Phase 2](#6-scope-matrix-mvp-vs-phase-2)
7. [Execution Roadmap & WebGL Verification (7 Months)](#7-execution-roadmap--webgl-verification-7-months)
8. [Open Questions Pending Confirmation Before Unity Coding](#8-open-questions-pending-confirmation-before-unity-coding)
9. [Document Changelog](#9-document-changelog)

---

## 1. Introduction & Project Overview

### 1.1. Purpose & Development Workflow
This document defines the standardized Software Requirements Specification (**SRS**) for **JoyChick 95** — a **2D Pixel Art Top-Down**, **multi-floor** fried-chicken store operations and job simulation game.

The project follows a structured **Solo Dev** pipeline:

**Operations Analysis → Diagrams & SRS → UI Prototype & Wireframes → Unity C# Implementation → WebGL Custom Domain Deployment**

### 1.2. Spatial Context & Operational Basis
* **Store Setting:** A **multi-story independent street-front townhouse** restaurant typical of Ho Chi Minh City — comprising a **Ground Floor** for order counters, one-way kitchen, and ground dining; an **Upper Floor** for family dining and party events; and an expandable back-office/storage zone for Phase 2.
* **QSR Operational Foundation:** Models real-world Quick-Service Restaurant workflows (one-way kitchen, `FIFO` stock control, breading & resting, pressure frying, `Holding Time` expiration, multi-channel orders, and `F-S-C` quality scoring) mapped 1-to-1 against actual shift roster data.
* **Anti-Fabrication Principle:** Internal shorthand codes whose exact definitions or gameplay rules have not yet been confirmed by the developer (`GS`, `HDT`, detailed `CC`/`CP` mechanics) are preserved verbatim and tracked transparently in [Section 8](#8-open-questions-pending-confirmation-before-unity-coding).

### 1.3. Copyright & Parody Brand Rules (Mandatory)
* **Intellectual Property Safety:** All game titles, menu item names, logos, mascots, and visual assets are **independent fictional / parody creations**, using no real-world F&B brand names, trademarked dish names, or original logos.
* **Confirmed Brand Identity of `JoyChick 95`:**
  * **Game Title:** **`JoyChick 95`**
  * **Logo & Mascot:** Dark espresso signboard (`#2A1D1B`) with honey-gold border (`#F2A93B`), brick-red house-number badge `95` (`#C93B2B`), paired with a **chubby baby-chick mascot wearing a white chef hat** (reference artwork: [`prototype/assets/menu_main.jpg`](./prototype/assets/menu_main.jpg)).
  * **Official UI Font:** **`VT323`** ([`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf), SIL Open Font License, full Vietnamese diacritics support).

### 1.4. Glossary & Abbreviations

*Table 1.1 — Core Domain Terms & Abbreviations*

| Term / Code | Definition / Role in Specification | Status |
| :--- | :--- | :--- |
| **F – S – C** | Core operational scorecard pillars: **F**ood (Quality & safety), **S**peed & Service (SOS & hospitality), **C**leanliness & Condition (Hygiene & equipment). | Confirmed |
| **FIFO** | *First In, First Out* — Stock rotation in cold/dry storage and chronological kitchen ticket processing. | Confirmed |
| **Holding Time** | Maximum hot-holding duration in the holding cabinet (real-world standard: 60 minutes for fried chicken; expired batches become `Waste`). | Confirmed |
| **Waste** | Expired or burnt food batches that must be discarded and logged as shrinkage/loss. | Confirmed |
| **KDS** | *Kitchen Display System* — Screen showing incoming orders routed from POS / Kiosk / Delivery channels. | Confirmed |
| **SOS** | *Speed of Service* — Turnaround time from customer order placement to handoff. | Confirmed |
| **StationCode** | Identifier for the 14 fixed daily workstation assignments from the shift roster. | Confirmed |
| **DailyDuty** | 3 non-fixed, day-specific duties (`PARTY DECOR`, `2NDTC`, `MASCOT`). | Confirmed |
| **URP 2D / PPU** | *Universal Render Pipeline 2D* and *Pixels Per Unit* (`16` or `32 px/unit`) in Unity. | Confirmed |
| **Brotli (`.br`) / WASM** | Unity WebGL compression format and WebAssembly browser runtime target. | Confirmed |
| **`CC`**, **`CP`** | Fixed `COUNTER` stations with core task notes captured in `prototype/index.html`; detailed Unity interaction rules pending confirmation. | Core note captured |
| **`GS`**, **`HDT`** | Internal operational abbreviations appearing in `prototype/index.html` station notes (`CP`, `RICE/BURGER`, `PC`, `PANTRY`). | **Pending definition** |

---

## 2. Overall System Description & Shift Station Mapping

### 2.1. Gameplay Vision & Multi-Floor Design
* **Genre:** Time-Management / Job & Store Simulation / Semi-Tycoon (2D Pixel Art Top-Down, subtle 3/4 perspective).
* **Three Layers of "Multi-Floor Design":**
  1. **Multi-Floor Store Space:** `Ground Floor` (Counter, one-way Kitchen, Ground Dining) and `Upper Floor` (Family Dining, Party Zone), with reserved space for `MANAGER` (office & main storage) in Phase 2.
  2. **Tilemap Layering & Y-Sort Rendering:** Characters moving behind counters/tables are partially occluded, while characters in front overlap naturally; all floors simulate concurrently in a single Unity Scene.
  3. **Tiered Career Progression:** MVP focuses on the 3 **Crew** departments (`COUNTER`, `DINING`, `KITCHEN`); Phase 2 unlocks **`MANAGER`** (shift scheduling, daily duty toggling, P&L).

### 2.2. Department & Station Classification (1-to-1 Roster Mapping)

Reference shift parameters from the store shift roster:
* **Shift 1 (Morning/Midday):** `7.0–16.0` | Total Hours: `102.0` | Sales Ref: `50,000,000` | Dailies: `5.4%`.
* **Shift 2 (Afternoon/Night):** `15.0–23.0` | Total Hours: `85.0`.

*Table 2.1 — 14 Fixed Daily Stations (`Fixed Stations`)*

| Department | `StationCode` | Roster Shift Reference | Core Task Note (`prototype/index.html`) | SRS Functional Role |
| :--- | :--- | :--- | :--- | :--- |
| **COUNTER** | `CA 1` | Shift 1 (`10.0–15.0`, 4.0h), Shift 2 (`15.0–23.0`, 7.0h) | *Greet customers with a smile* | Cashier Register 1: greet guests, take dine-in/take-home orders, process payment, push `OrderTicket` to `KDS`. |
| **COUNTER** | `CA 2` | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`17.0–23.0`, 5.0h) | *Greet customers with a smile* | Cashier Register 2: operates in parallel with `CA 1` to split queue load. |
| **COUNTER** | `TAKE HOME` | Shift 1 (`4` slots), Shift 2 (`2` slots) | *Check notes / Cross off orders / Ensure all items* | Pack orders, verify order notes/cross-offs for completeness, and hand off take-away orders (plus delivery in Phase 2). |
| **COUNTER** | `SODA` | Shift 1 (`9.0–16.0`, 6.0h), Shift 2 (`16.0–23.0`, 6.0h) | *Prepare drinks at counter* | Scoop ice and dispense beverages matching `OrderTicket` items & quantities. |
| **COUNTER** | `CC` | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`CC / PARTY DECOR 300K`, `15.0–23.0`) | *Check Zalo / Monitor order completion* | Monitor coordination notes and track order completion at Counter; can dual-hat `PARTY DECOR` on event days. |
| **COUNTER** | `CP` | Shift 2 (`15.0–23.0`, 7.0h) | *Check GS, Quantity / Bill notes* | Afternoon/evening Counter support station: verify `GS` standard, item quantities, and bill notes. |
| **DINING** | `GROUND FLOOR` | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`15.0–23.0`, 7.0h) | *Ground floor guest support & clearing* | Assist ground-floor guests, clear dirty trays (`Bus-clearing`), wipe tables/floors, restock condiment station. |
| **DINING** | `UPPER FLOOR` | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`16.0–23.0`, 6.0h) | *Upper floor guest support & clearing* | Assist upper-floor guests, clear trays, maintain `C` score, support family/party seating. |
| **KITCHEN** | `PANTRY` | Shift 1 (`7.0–15.0`, 7.0h), Shift 2 (`PANTRY/ MASCOT`, `15.0–23.0`, 7.0h) | *Check HDT / Prepare items to standard* | Check `HDT` and prepare spaghetti & side dishes to standard. |
| **KITCHEN** | `FRYMAN` | Shift 1 (`7.0–15.0`, 7.0h), Shift 2 (`16.0–23.0`, 6.0h) | *Remind to toss chicken* | Bread chicken, wait resting timer, operate pressure fryer (toss reminder, periodic oil filtering), transfer to hot-holding cabinet. |
| **KITCHEN** | `BACK UP` | Shift 1 (`2` slots `9.0–16.0`), Shift 2 (`15.0–23.0`, `17.0–23.0`) | *Prepare products for peak hours* | Replenish kitchen stations via `FIFO` from cold/dry storage, prep peak-hour stock, monitor `Holding Time` & discard `Waste`. |
| **KITCHEN** | `RICE/BURGER` | Shift 1 (`8.0–15.0`, 6.0h), Shift 2 (`17.0–23.0`, 5.0h) | *Ensure finished items meet GS* | Portion rice meals and assemble burgers to specification and `GS` standard. |
| **KITCHEN** | `FRIES` | Shift 1 (`7.0–15.0`, 7.0h) | *Fry & portion French fries* | Fry batches of fries, drain oil, and portion servings per order. |
| **KITCHEN** | `PC` | Shift 2 (`15.0–23.0`, 7.0h) | *Check items thoroughly / Meet GS* | Inspect finished dishes for `GS` compliance and pace kitchen output during evening shift. |

*Table 2.2 — 3 Dynamic Daily Duties & Phase 2 Role*

| Type | Duty / Role Name | Assigned Department | Roster Notes & Gameplay Role |
| :--- | :--- | :--- | :--- |
| **Dynamic Duty** | `PARTY DECOR` | `COUNTER` (paired with `CC`) | Paired with `CC` on the shift roster (`300K` allowance). Decorate party area on event days. |
| **Dynamic Duty** | `2NDTC` | `DINING` | Roster reads `2NDTC 400K` (`8.0–15.0`, 6.0h). Table-side guest care & suggestive upselling of sides/drinks. |
| **Dynamic Duty** | `MASCOT` | `KITCHEN` (paired with `PANTRY`) | Roster reads `PANTRY/ MASCOT`. Wear baby-chick chef Mascot costume to entertain guests/parties. |
| **Phase 2 Role** | `MANAGER` | Cross-department (`Counter \| Dining \| Kitchen`) | Displayed as **LOCKED ("In Development")** on the MVP department selection screen. |

### 2.3. Technology Stack & Target Environment Constraints
* **Game Engine:** **Unity** (Unity 6 or 2022.3 LTS), **Universal 2D (URP)** template, **C#**.
* **Mandatory Target Platform:** **WebGL** deployed to a **Custom Domain** (Cloudflare Pages, Vercel, Netlify, or Nginx/Apache VPS) — not restricted to itch.io.
* **Supporting Toolchain:**
  * Flow & UML diagrams: **StarUML / Python Diagram Pipeline** (version-controlled `.png` outputs)
  * Grid wireframes: **Excalidraw / LDtk / Tiled / Unity Tilemap**
  * Pixel art creation: **Aseprite / LibreSprite**
  * Version control: **Git + GitHub Desktop** (`.gitignore` excludes `Library/`, `Temp/`, `Build/`, etc.).

---

## 3. Functional Requirements

> **Stage Legend:** `MVP` = Core phase (Months 1–3); `Phase 2` = Expansion phase (Months 4–6); `Prototype Ready` = Verified in [`prototype/index.html`](./prototype/index.html).

### 3.1. Out-of-Shift UI & Navigation (`FR-UI`)

*Table 3.1 — Out-of-Shift UI Functional Requirements*

| ID | Requirement Name | Detailed Specification | Stage / Status |
| :--- | :--- | :--- | :--- |
| `FR-UI-01` | Main Menu Screen | Displays the `JoyChick 95` dusk multi-story storefront (`16:9`) with 4 vertically stacked buttons: `PLAY`, `OPTION`, `CREDITS`, `QUIT`. | `MVP` (`Prototype Ready`) |
| `FR-UI-02` | 2-Step `PLAY` Flow (`Department` → `Station`) | Step 1: Choose 1 of 3 unlocked Crew departments (`COUNTER`, `DINING`, `KITCHEN`); `MANAGER` card stays locked (*"In Development"*) with shake/alert feedback. Step 2: Select a fixed `StationCode` with core task note before starting the shift. | `MVP` (`Prototype Ready`) |
| `FR-UI-03` | `OPTION` Screen (Settings) | Adjust 3 volume sliders (`Master` default 80%, `BGM` 65%, `SFX` 90%), toggle language (`Tiếng Việt` / `English`), toggle `Subtitle`, cycle `16:9` resolution (`1280×720`, `1600×900`, `1920×1080`), cycle display mode (`Windowed`, `Borderless`, `Fullscreen`), plus `DEFAULT` reset and `SAVE & BACK`. | `MVP` (`Prototype Ready`) |
| `FR-UI-04` | `CREDITS` Screen (Developer & Policies) | Two tabs: (1) **Developer:** Game title (`JoyChick 95`) and author (`KaitoDeus`); (2) **Policies & Terms:** Independent parody disclaimer, local browser storage privacy (`IndexedDB`/`LocalStorage`), terms of use. | `MVP` (`Prototype Ready`) |
| `FR-UI-05` | `QUIT` Confirmation Pop-up | Displays confirmation dialog (*"Are you sure you want to quit the game?"*) with `NO` / `YES`. On WebGL (where browsers block self-closing tabs), `YES` transitions to a safe quit state with a `RETURN TO MAIN MENU` button. | `MVP` (`Prototype Ready`) |
| `FR-UI-06` | WebGL Audio Activation Gate | First user click / `START SHIFT` action must unlock `AudioContext` and trigger BGM playback to comply with browser Autoplay policies. | `MVP` |

### 3.2. Core Systems, Multi-Floor Simulation & Shift Dispatch (`FR-SYS`)

*Table 3.2 — Core Systems & Multi-Floor Requirements*

| ID | Requirement Name | Detailed Specification | Stage |
| :--- | :--- | :--- | :--- |
| `FR-SYS-01` | Top-Down Movement & Station Interaction | Player moves in 4 directions (`Rigidbody2D` with `Gravity Scale = 0`) and interacts with authorized stations via `E` / `Space` implementing `IInteractable`. | `MVP` |
| `FR-SYS-02` | Concurrent Multi-Floor Simulation (`Ground Floor` – `Upper Floor`) | All floors (`Ground Floor`, `Upper Floor`, and future management zone) reside in a **single Unity Scene** (separated by spatial offset + `Cinemachine Confiner`) so customers and AI Crew simulate continuously across all floors without WebGL scene-loading overhead. | `MVP` |
| `FR-SYS-03` | Stairs & Food Dumbwaiter | Player/AI traverse floors via **Stairs** (repositioning agent & camera to target floor); a **Dumbwaiter** transfers trays from Ground to Upper Floor after a short delay (~2s). | `MVP` |
| `FR-SYS-04` | Shift Assignment & Department Permissions | `StaffAgent` stores `assignedDept` (`Counter`, `Dining`, `Kitchen`, `Management`), `primaryStation` (`StationCode`), `optionalDailyDuty` (`DailyDutyType`), and `allowedDepts`. | `MVP` |
| `FR-SYS-05` | Crew AI Dispatch (`TaskQueue` & 2D Pathfinding) | Uncontrolled stations are staffed by AI Crew using 2D pathfinding (`NavMeshPlus` or grid A*) and claiming tasks from `TaskQueueManager` matching `StationCode`/`Department` with `isClaimed = true` locking to prevent collisions. | `MVP` |
| `FR-SYS-06` | Shift Lifecycle & Cross-Floor Alerts | Shifts progress through `Opening Prep → Active Service → Shift Closing` (revenue, `Waste`, `F-S-C` summary). UI displays off-screen floor alerts (e.g., blinking floor badge when Upper Dining is dirty or guests wait too long). | `MVP` |
| `FR-SYS-07` | Dynamic Daily Duty Activation | At day start, based on scheduled events (e.g., booked party), the system assigns `PARTY DECOR`, `2NDTC`, or `MASCOT` to eligible Crew slots. | `Phase 2` |
| `FR-SYS-08` | Local Save / Load Persistence | Persist day progression, cash/revenue, upgrades, and settings as JSON via browser `IndexedDB` (WebGL) / `Application.persistentDataPath`, surviving `F5` page reloads. | `MVP` |

### 3.3. `COUNTER` Department (`FR-CTR`)

*Table 3.3 — COUNTER Functional Requirements*

| ID | Station | Function Name | Detailed In-Game Workflow | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-CTR-01` | **`CA 1`**, **`CA 2`** | Greet, Order Entry & Payment | Perform *"Greet customers with a smile"*, take dine-in (`Ground Floor`/`Upper Floor`) or `TAKE HOME` orders from queues, collect payment, and emit `OrderTicket` to `KDS`. | `MVP` |
| `FR-CTR-02` | **`TAKE HOME`** | Note Verification, Packing & Hand-off | Receive cooked food & drinks; perform *"Check notes / Cross off orders / Ensure all items"* (always carrying a chest-clipped pen), pack take-away bags, and hand off to take-home customers. | `MVP` |
| `FR-CTR-03` | **`SODA`** | Counter Beverage Prep | Scoop ice and dispense drinks matching `OrderTicket` types/quantities; pass to `CA 1`/`CA 2` or `TAKE HOME`. | `MVP` |
| `FR-CTR-04` | **`CC`** | Counter Coordination & Completion Control | Perform *"Check Zalo / Monitor order completion"* to track Counter readiness; may dual-hat `PARTY DECOR` on party days *(detailed Unity mini-game/interaction pending confirmation)*. | `MVP` *(details pending)* |
| `FR-CTR-05` | **`CP`** | `GS`, Quantity & Bill Note Check | Perform *"Check GS, Quantity / Bill notes"* during evening shift (`15.0–23.0`) to prevent order inaccuracies at peak load *(meaning of `GS` & mechanics pending confirmation)*. | `MVP` *(details pending)* |
| `FR-CTR-06` | **`PARTY DECOR`** *(Dynamic)* | Party Zone Setup & Decor | On scheduled party days, Crew assigned `CC / PARTY DECOR` decorates the party zone prior to guest arrival to unlock party bonuses. | `Phase 2` |
| `FR-CTR-07` | *Expansion* | Self-Ordering Kiosk & Delivery Tablets | Guests self-order at Kiosks (requiring `E` paper-jam fixes); 3PL delivery app orders arrive via counter tablet during peak hours or rain events. | `Phase 2` |

### 3.4. `DINING` Department (`FR-DIN`)

*Table 3.4 — DINING Functional Requirements*

| ID | Station | Function Name | Detailed In-Game Workflow | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-DIN-01` | **`GROUND FLOOR`** | Ground Floor Support & Clearing | Assist ground-floor guests, clear dirty trays (`Bus-clearing`) to unlock tables, sanitize/wipe tables with the 3-pouch utility belt (APS spray, white cloth, pink cloth), and refill condiment stations. | `MVP` |
| `FR-DIN-02` | **`UPPER FLOOR`** | Upper Floor Support & Clearing | Assist upper-floor guests, clear dirty trays to free seating, sanitize/wipe tables with the 3-pouch utility belt, maintain `C` cleanliness score, and support family/party tables. | `MVP` |
| `FR-DIN-03` | **`2NDTC`** *(Dynamic)* | Table-Side Care & Upselling | When `2NDTC` is scheduled, Crew patrols dining tables to assist seated guests and accept add-on side/drink orders for bonus revenue. | `Phase 2` |

### 3.5. `KITCHEN` Department (`FR-KIT`)

*Table 3.5 — KITCHEN Functional Requirements*

| ID | Station | Function Name | Detailed In-Game Workflow | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-KIT-01` | **`FRYMAN`** | Breading, Pressure Frying & Holding | Pull cold chicken (`FIFO`) → Breading station & *Resting* timer → Pressure fryer (`9–11s` scaled countdown, *"Remind to toss chicken"*, periodic oil filter; overcooking yields `Burnt`) → Holding cabinet. | `MVP` |
| `FR-KIT-02` | **`PANTRY`** | `HDT` Check & Pasta / Side Prep | Perform *"Check HDT / Prepare items to standard"*, prep pasta & non-fried side dishes per `OrderTicket` *(meaning of `HDT` pending confirmation)*. | `MVP` *(`HDT` pending)* |
| `FR-KIT-03` | **`RICE/BURGER`** | Rice & Burger Assembly (`GS`) | Prepare rice portions and assemble burgers accurately, *"Ensure finished items meet GS"* per order *(meaning of `GS` pending confirmation)*. | `MVP` |
| `FR-KIT-04` | **`FRIES`** | Fry & Portion French Fries | Cook fry batches, drain oil, and portion servings per `OrderTicket`. | `MVP` |
| `FR-KIT-05` | **`BACK UP`** | `FIFO` Replenishment, Peak Prep & `Waste` | Supply cold (`< 5°C`)/dry stock via `FIFO` to kitchen stations; *"Prepare products for peak hours"*; track `Holding Time` (`60m` scaled) and discard expired items to `Waste`. | `MVP` |
| `FR-KIT-06` | **`PC`** | Quality & Output Control (`GS`) | Perform *"Check items thoroughly / Meet GS"*: monitor holding-cabinet stock versus incoming ticket velocity and verify dish quality before pass-through. | `Phase 2` *(or MVP if all 14 stations kept)* |
| `FR-KIT-07` | **`MASCOT`** *(Dynamic)* | Mascot Entertainment | On party/event days, Crew assigned `PANTRY/ MASCOT` dons the baby-chick chef Mascot suit to entertain dining/party zones and boost *Joy*. | `Phase 2` |

### 3.6. `F–S–C` Scoring, HCMC Events & `MANAGER` (`FR-FSC`, `FR-EVT`, `FR-MGR`)

*Table 3.6 — Scoring, Events & Management Requirements*

| ID | Group | Function Name | Operational Description | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-FSC-01` | Scoring | 3-Pillar `F – S – C` Evaluation | End-of-shift/day evaluation across 3 meters: **F (Food):** Standard compliance, zero burnt/expired `Holding Time` handoffs; **S (Speed & Service):** Turnaround time (`SOS`), order accuracy, guest satisfaction; **C (Cleanliness & Condition):** Dining cleanliness (`GROUND FLOOR`/`UPPER FLOOR`), fryer oil filtering & equipment upkeep. | `MVP` |
| `FR-EVT-01` | Events | Peak Rush & Saigon Rainstorm | Lunch/dinner rushes (`11:30–13:00`, `18:00–20:30`) surge walk-in queues; **Saigon Rainstorm** lowers dine-in traffic while doubling delivery app order notifications. | `Phase 2` |
| `FR-EVT-02` | Events | Birthday Party (*Kids Party*) | Weekend/event party bookings on `UPPER FLOOR`: combines `PARTY DECOR`, group meal trays, and `MASCOT` rhythm/interaction mini-game. | `Phase 2` |
| `FR-EVT-03` | Events | Surprise `F-S-C` Audit | Inspector checks locked chemical storage, Crew dress code, cabinet `Holding Time`, and dining cleanliness across both floors. | `Phase 2` |
| `FR-MGR-01` | `MANAGER` | Multi-Dept Shift Manager & Aura | Unlocks `MANAGER` with `COUNTER \| DINING \| KITCHEN` permissions, proximity speed-boost *Aura*, and complaint resolution. | `Phase 2` |
| `FR-MGR-02` | `MANAGER` | Roster Scheduling, P&L & Upgrades | Management UI to allocate shift `Total Hour`, toggle `DailyDuty`, review P&L (`Sales`, `Waste`, `Dailies %`), order central stock, and buy equipment upgrades. | `Phase 2` |

---

## 4. Non-Functional Requirements

*Table 4.1 — Non-Functional Requirements & Acceptance Criteria*

| ID | Category | Specification & Acceptance Criteria |
| :--- | :--- | :--- |
| `NFR-WEB-01` | WebGL Build & Custom Domain | Build Unity **WebGL** with **Brotli (`.br`)** compression; configure hosting headers (`Content-Encoding: br`, MIME `application/wasm`) or enable *Decompression Fallback* in Player Settings. |
| `NFR-WEB-02` | Bundle Size & Web Audio | Initial WebGL download target **≤ 35–40 MB**; compressed `.ogg`/`.mp3` BGM; audio playback strictly gated behind first user click. |
| `NFR-WEB-03` | Browser Persistence | `IndexedDB` save data must persist across page reloads (`F5`) and browser restarts. |
| `NFR-GFX-01` | Crisp Pixel Art Rendering | Use **URP 2D Pixel Perfect Camera** (`PPU = 16` or `32`, 16:9 `Reference Resolution` e.g. `640×360` / `480×270`), set all sprites to `Filter Mode = Point (no filter)` and `Compression = None`, and apply CSS `image-rendering: pixelated; image-rendering: crisp-edges;`. |
| `NFR-GFX-02` | Y-Sort & Color Palette | Configure `Transparency Sort Mode = Custom Axis (0, 1, 0)`; adhere to locked 16-bit palette (`#2A1D1B`, `#211314`, `#383539`, `#4A4648`, `#7A322B`, `#C93B2B`, `#8E2220`, `#F2A93B`, `#C97B22`, `#FFF6E5`, `#E6D2B5`, `#F5C45E`, `#47A89A`). |
| `NFR-LOC-01` | Vietnamese & Bilingual UI | Use **TextMeshPro (TMP)** Font Asset generated from [`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf) covering full Vietnamese glyphs; runtime `Tiếng Việt` / `English` switching. |
| `NFR-PERF-01` | Runtime Performance | Maintain **≥ 60 FPS** on mid-range desktop browsers (Chrome/Edge/Firefox) with 15–17 Crew agents and concurrent customers on both `Ground Floor` and `Upper Floor`. |
| `NFR-EXT-01` | Extensible Architecture | Decouple `StationCode` (fixed) from `DailyDutyType` (daily); store menu/equipment data in `ScriptableObject` assets; adding `ManagerAgent` in Phase 2 requires zero edits to MVP Crew station scripts. |

---

## 5. Analysis & Design Diagrams (StarUML Standard)

All system diagrams are rendered as color-coded **StarUML-style** vector/PNG assets stored under `Assets/diagrams/en/` for consistent version control across GitHub and Microsoft Word.

### 5.1. Out-of-Shift UI Flow

![Figure 5.1 — Out-of-Shift UI Navigation Flow (StarUML Activity Style)](./Assets/diagrams/en/01_ui_flow.png)

### 5.2. System Use Case Diagram

![Figure 5.2 — Use Case Diagram for 3 Crew Departments, Daily Duties & Manager (StarUML)](./Assets/diagrams/en/02_use_case.png)

### 5.3. C# Class Architecture (`StationCode` + `DailyDuty` + `Manager`)

![Figure 5.3 — C# Class Architecture Diagram (StarUML)](./Assets/diagrams/en/03_class_architecture.png)

### 5.4. Primary Order Flow Sequence Diagram

![Figure 5.4 — Primary Order Flow Sequence Diagram (StarUML)](./Assets/diagrams/en/04_order_sequence.png)

### 5.5. State Machine Diagrams

#### 5.5.1. Kitchen Batch Lifecycle (`FRYMAN` & `BACK UP` Holding Time Control)

![Figure 5.5A — Kitchen Batch & Holding Time State Machine (StarUML)](./Assets/diagrams/en/05_kitchen_batch_fsm.png)

#### 5.5.2. Dining Table Lifecycle (`GROUND FLOOR` / `UPPER FLOOR`)

![Figure 5.5B — Dining Table Lifecycle State Machine (StarUML)](./Assets/diagrams/en/06_dining_table_fsm.png)

#### 5.5.3. Shift Lifecycle

![Figure 5.5C — Shift Lifecycle State Machine (StarUML)](./Assets/diagrams/en/07_shift_lifecycle_fsm.png)

### 5.6. Entity-Relationship Diagram (ERD)

![Figure 5.6 — Entity-Relationship Diagram for Shift Roster & Orders (StarUML)](./Assets/diagrams/en/08_data_erd.png)

---

## 6. Scope Matrix: MVP vs Phase 2

*Table 6.1 — MVP vs Phase 2 Release Scope Matrix*

| Feature / Module | MVP (Months 1–3) | Phase 2 (Months 4–6) | Current Status |
| :--- | :---: | :---: | :--- |
| **Menu UI (`PLAY`, `OPTION`, `CREDITS`, `QUIT`)** | Included | — | Interactive HTML prototype verified at [`prototype/index.html`](./prototype/index.html). |
| **3 Crew Departments (`COUNTER`, `DINING`, `KITCHEN`)** | Included | — | Full order, kitchen, and dining loop. |
| **`MANAGER` Department, Roster & P&L** | Locked UI | Included | Permission hooks reserved in `StaffAgent`/`ManagerAgent`. |
| **14 Fixed `StationCode`s** | Included *(TBD subset)* | — | Pending MVP station-subset confirmation. |
| **3 `DailyDuty`s (`PARTY DECOR`, `2NDTC`, `MASCOT`)** | Excluded | Included | Isolated via `DailyDutyType` enum. |
| **Multi-Floor (`GROUND FLOOR` – `UPPER FLOOR` + Stairs + Dumbwaiter)** | Included | Extended *(Manager zone)* | Concurrent simulation in a single Scene. |
| **Crew AI (`NavMeshPlus` + `TaskQueue`)** | Included | Extended *(Manager Aura)* | Prevents duplicate task claims via `isClaimed = true`. |
| **`F – S – C` Score & Shift Summary** | Baseline | Extended *(Audit Inspector)* | Pending exact `F-S-C` scoring formula. |
| **HCMC Events (Rain, Delivery, Kids Party, Kiosk)** | Excluded | Included | Scheduled for Month 5. |
| **WebGL Brotli Build & Custom Domain Deploy** | Monthly smoke builds | Optimize & Launch | Targets ≤ 35–40 MB, `IndexedDB`, Audio Gate. |

---

## 7. Execution Roadmap & WebGL Verification (7 Months)

![Figure 7.1 — 7-Month Execution & WebGL Verification Roadmap (StarUML)](./Assets/diagrams/en/09_roadmap_7_months.png)

* **Month 0 → Month 1 Exit Gate:**
  1. Finalize [`SRS.md`](./SRS.md) and [`DESIGN.md`](./DESIGN.md).
  2. Resolve open items in [Section 8](#8-open-questions-pending-confirmation-before-unity-coding).
  3. Complete 2-floor grid wireframes (`GROUND FLOOR` – `UPPER FLOOR`) in Excalidraw/LDtk/Tiled/Unity Tilemap covering all `StationCode`s.
* **Monthly WebGL Smoke-Build Rule:** Starting at the end of Month 1, run `Build & Run (WebGL)` every month to verify Vietnamese `VT323` `TMP` rendering, FPS, `IndexedDB` persistence, and browser Autoplay compliance.

---

## 8. Open Questions Pending Confirmation Before Unity Coding

To prevent fabricating domain logic prior to wireframe layout and C# implementation, the following items await confirmation:

1. **Definitions of `GS` & `HDT`, plus detailed Unity mechanics for `CC` and `CP`:**
   * Core prototype notes exist (`CC`: *Check Zalo / Monitor order completion*; `CP`: *Check GS, Quantity / Bill notes*; `PANTRY`: *Check HDT...*; `RICE/BURGER` & `PC`: *meet GS*).
   * Need exact expansions for **`GS`** and **`HDT`**, plus the concrete player interaction rules when operating `CC` and `CP` inside Unity.
2. **MVP Station Scope Cut (Months 1–3):**
   * Confirm whether MVP implements **all 14 fixed `StationCode`s** upfront or starts with a **core subset** first.
3. **Grid Floorplan Layout (`GROUND FLOOR` – `UPPER FLOOR`):**
   * Provide a rough sketch or spatial description mapping entrance, `COUNTER` stations, stairs/dumbwaiter, `KITCHEN` stations, and `GROUND FLOOR` / `UPPER FLOOR` seating zones.
4. **Minimal Menu & `F – S – C` Scoring Formula:**
   * Confirm the 3–4 parody menu items for MVP and the exact point weights/penalties for `F`, `S`, and `C`.

---

## 9. Document Changelog

*Table 9.1 — Document Revision History*

| Date | Task / Change Summary | Affected Sections |
| :--- | :--- | :--- |
| `2026-11-28` | Initial consolidated bilingual release merging project operations specs, shift roster mappings, `prototype/index.html` UI flow, `VT323` font specification, diagrams, MVP vs Phase 2 matrix, and daily sync policy. | All sections (`1`–`9`) |
| `2026-11-28` | Promoted [`DESIGN.md`](./DESIGN.md) to the repository root in English; added workspace rules (`.agents/rules/`) and 4 project skills (`joychick95-srs-sync`, `joychick95-map-pixelart`, `joychick95-unity-architecture`, `joychick95-webgl-deploy`). | Header, Section `9` |
| `2026-11-28` | Standardized the English specification as canonical root [`SRS.md`](./SRS.md) and kept the Vietnamese working translation local-only outside public Git tracking. | Header, Section `7`, Section `9` |
| `2026-11-28` | Replaced all Mermaid code blocks with clean color-coded **StarUML-style PNG diagrams** (`Assets/diagrams/en/`), reformatted tables and metadata to Microsoft Word document standard, and exported `docs/JoyChick95_SRS_EN.docx` & `docs/JoyChick95_SRS_VI.docx`. | Document Control, Tables, Sections `5`, `7`, `9` |
| `2026-11-28` | Standardized all public station, floor, and daily-duty identifiers into English (`GROUND FLOOR`, `UPPER FLOOR`, `RICE/BURGER`, `FRIES`, `PARTY DECOR`) across `SRS.md`, `AGENTS.md`, `MEMORY.md`, `DESIGN.md`, `.agents/`, and StarUML diagrams. | Sections `1`–`9` |
| `2026-11-28` | Updated [`prototype/index.html`](./prototype/index.html) and `menu-flow.md` with custom pixel-art department icons (`icon_chick`, `icon_counter`, `icon_dining`, `icon_kitchen`, `icon_lock`) and station canvas icons; removed obsolete local export notice from `SRS.md`. | Header, Section `9` |
| `2026-11-29` | Designed and generated 16-bit pixel-art 3-view character turnaround sheets (`Down`/`Right`/`Up`) for `COUNTER`, `DINING`, and `KITCHEN` (`Assets/characters/*`), documented in [`DESIGN.md`](./DESIGN.md) Section 2.3. | `DESIGN.md`, Section `9` |
| `2026-11-29` | Revised `COUNTER` crew character models into Male & Female variants (full black cap + hairnet, red collared polo, no apron, black trousers/shoes, chest-clipped pen for `TAKE HOME`). | `DESIGN.md`, `FR-CTR-02`, Section `9` |
| `2026-11-29` | Revised `DINING` crew character models into Male & Female variants (`dining_male_sheet.jpg`, `dining_female_sheet.jpg`: shared base uniform + 3-pouch belt holding APS spray bottle, white cloth, and pink cloth). | `DESIGN.md`, `FR-DIN-01/02`, Section `9` |
| `2026-11-29` | Updated `KITCHEN` uniform specification to 2 tiers: Regular Crew (shared black cap/hairnet + red polo + gray apron with upper-right brand emblem) and Master Chef (white chef hat + white apron with brand emblem & Master Chef badge; generated [`kitchen_masterchef_male_sheet.jpg`](./Assets/characters/kitchen_masterchef_male_sheet.jpg)). | `DESIGN.md`, Section `9` |
| `2026-11-30` | Completed the remaining 3 `KITCHEN` character turnaround sheets ([`kitchen_regular_male_sheet.jpg`](./Assets/characters/kitchen_regular_male_sheet.jpg), [`kitchen_regular_female_sheet.jpg`](./Assets/characters/kitchen_regular_female_sheet.jpg), [`kitchen_masterchef_female_sheet.jpg`](./Assets/characters/kitchen_masterchef_female_sheet.jpg)), finalizing all 8 Crew model sheets across the 3 departments. | `DESIGN.md`, Section `9` |
| `2026-11-30` | Regenerated both `KITCHEN` Master Chef sheets (`kitchen_masterchef_male_sheet.jpg`, `kitchen_masterchef_female_sheet.jpg`) to wear a **white peaked service cap + mesh hairnet** (replacing the chef toque). | `DESIGN.md`, Section `9` |
| `2026-11-30` | Color-coded Ground Floor wireframe V2 (`Assets/maps/floor1_ground_wireframe_v1.png`) and confirmed Floor 1 furniture/zones: red sofa benches, red backless stools, kids high chair, combined `COUNTER` zone (`ORDER`/`TAKE HOME`/`SODA`/`FILL SAUCE`), `SERVICE STATION`, `SINK`, `STAIR`, and `STAFF ONLY` back entrance & locker nook. | `DESIGN.md`, Section `9` |
| `2026-11-30` | Restructured and color-coded Upper Floor (Floor 2) wireframe (`Assets/maps/floor2_upper_wireframe_v1.png`) including `Dry Storage`, `SERVICE STATION`, `SINK`, `Kids Chair`, `STAIR`, locked `LAB`, `FIRE EXT.`, `Toilet Female/Male`, `TOOL ROOM`, and Phase-2 `PARTY ROOM`. | Section `9` |
| `2026-11-30` | Provisionally finalized Upper Floor (Floor 2) wireframe (`Assets/maps/floor2_upper_wireframe_v1.png`): converted bottom row to `3x 4p Booth` red sofas, updated bottom-left round-table chairs to Leaf Green (`#4D9E63`), tucked 3-seat round table against `PARTY ROOM`, elongated the left wing with a corner `FILL SAUCE` station near `STAIR`/`LAB`, represented `DRY STORAGE ROOM` as an enclosed room with `Door`, expanded dining walkways, and balanced the top utility corridor. | `DESIGN.md`, Section `9` |
| `2026-12-01` | Created `PARTY ROOM` interior wireframe (`Assets/maps/party_room_wireframe_v1.png`) for Phase 2: 2 speakers, 2-way sliding `Party Door`, `PARTY DECOR BANNER`, `Balloons`/`Decor Props`, balloon/pump/letter `STORAGE NOOK`, `LOVE TABLE (Cake, Gift & Props)`, and 5 paired brown square tables with pink/green backless round sofa stools in a compact ~50%-narrowed layout. | Section `9` |
| `2026-12-01` | Added `PARTY ROOM` 10+ guests U-shape banquet variant (`Assets/maps/party_room_u_shape_v1.png`) keeping the same room shell/props while reconfiguring the brown square tables into a 13-table U-shape surrounded by 15 pink/green backless round sofa stools. | Section `9` |
| `2026-12-01` | Drafted `DRY STORAGE ROOM` interior wireframe (`Assets/maps/dry_storage_wireframe_v1.png`) on Floor 2: 5 dry-goods racks (wall-mounted + center island with walkable loops) and a right-side vestibule corridor with `DOOR 1 (KEY)`, `OUTSIDE WINDOW`, and `DOOR 2 (KEY)`. | Section `9` |
| `2026-12-02` | Completed full-scale English `KITCHEN` wireframe V2 (`Assets/maps/kitchen_wireframe_v1.png`) matching the user's sketch proportions: `WALK-IN FREEZER`, `STAFF ONLY` utility nook, `MOP SINK`, `PREP NOOK`, `BACK UP TABLE 1`, 3-bay sink (`Sanitize`/`Wash & Rinse`/`Pre-Rinse`), `DISHWASHER`, `UTENSIL / TRAY RACK`, `COUNTER SUPPLY`, `SAUCE CABINET`, `CHICKEN FRIDGE`, `HAND WASH`, `OFFICE` + `BREAKER PANEL` + `PREP / EQUIP COUNTER`, `JACK TABLE`, `SHELF RACK 1–2`, `TO COUNTER`, `THAWING CABINET`, 2 `NOODLE STOVE`s, `BACK UP TABLE 2` + `VEGGIE SINK & PREP`, `FRIES FREEZER`, split `RICE/BURGER PREP` & `NOODLE PREP`, `BREADING TABLE`, `FRYER 1–4` + `SMALL FRYER 1–2`, rice pots, `PC PASS-THROUGH`, and all 4 floor drains (`DRAIN 1–4`). | Section `9` |
| `2026-12-03` | Refined `KITCHEN` wireframe (`Assets/maps/kitchen_wireframe_v1.png`): opened the South-facing `TO COUNTER (Floor 1)` passage through the bottom wall, converted `STAFF ONLY` into a wall door, centered the `WALK-IN FREEZER` door, detailed the top-left utility nook with `UR SINK`, `DRAIN`, and enclosed `STAFF ROOM` (door, hooks, 3 lockers), removed `WALL / UNUSED`, stretched `BREAKER PANEL` across the full width above `OFFICE` with a left-side pull door (`Pull <->`), placed `HAND WASH` + `PREP / EQUIP COUNTER` above `BREAKER PANEL`, and expanded spacing between all objects. | Section `9` |
| `2026-12-05` | Synthesized GitHub Senior BA skills into [`.agents/skills/joychick95-ba-suite/SKILL.md`](./.agents/skills/joychick95-ba-suite/SKILL.md) and delivered full enterprise BA suite: [`PRD.md`](./PRD.md), EARS-syntax [`FRD.md`](./FRD.md) (with end-to-end RTM), INVEST/Gherkin [`USER_STORIES.md`](./USER_STORIES.md) (`US-001`–`US-038`), [`BPMN.md`](./BPMN.md), and 4 BPMN 2.0 Swimlane PNGs (`Assets/diagrams/en/10_bpmn_*.png` – `13_bpmn_*.png`). | Header, Section `9`, BA Suite |
| `2026-12-05` | Added repository governance & GitHub community health files: [`CONTRIBUTING.md`](./CONTRIBUTING.md), [`LICENSE`](./LICENSE) (MIT, noting `VT323` SIL OFL 1.1), [`SECURITY.md`](./SECURITY.md), and continuous project changelog [`HISTORY.md`](./HISTORY.md) integrated into `02-srs-daily-sync.md` & `joychick95-srs-sync`. | Header, Section `9`, `.agents/` |
| `2026-12-07` | Extracted transparent 3-pose (`Down`/`Right`/`Up`, `192×96` px) sprite strips for all 8 Crew models (`prototype/assets/sprites/*.png`), built interactive 2D top-down 5-map gameplay prototype [`prototype/gameplay.html`](./prototype/gameplay.html) (Floor 1, Ground Floor Kitchen, Floor 2, Dry Storage, Party Room `<10` & `>=10` U-Shape, Y-Sort, AABB collision, cross-map portals, AI Crew patrols, `F–S–C`/`Waste` HUD), locked Screen `1C` in [`prototype/index.html`](./prototype/index.html) so `COUNTER` and `KITCHEN` always assign directly to Ground Floor (`Floor 1`), designed [`Assets/ui/key_mapping_wireframe_v1.png`](./Assets/ui/key_mapping_wireframe_v1.png), and implemented shared rebindable Key Mapping controls ([`prototype/assets/keybinds.js`](./prototype/assets/keybinds.js)) across `OPTIONS` and `gameplay.html` (`event.code` layout-safe rebinding, conflict auto-swap, reserved-key guard, live HUD sync, Pause menu). | Header, Section `9`, Prototype |
| `2026-12-14` | Authored dedicated Python development goals & 4-stage roadmap (`PYTHON_ROADMAP.md`) and built playable Python (`pygame 2.6.1`) Stage-`P0` feasibility PoC (`poc_python/`) porting the `MENU -> PLAY -> SHIFT_CONFIRM` flow, `VT323` Vietnamese rendering, Key Mapping auto-swap, all 5 interconnected wireframe maps, 8 Crew Y-Sort sprites, patrolling AI Crew, and headless verification (`avg_frame_ms=2.46 ms`). | Header, Section `9`, Python PoC |
| `2026-12-22` | Initialized official **Unity `6000.5.9f1` Universal 2D URP** project at repository root (`Assets/`, `Packages/`, `ProjectSettings/`), confirmed `GS`/`HDT`/`CC`/`CP` semantics + 4 parody menu items (*Crispy 95*, *Sunny Pasta*, *Chick Rice/Burger*, *Golden Fries & Soda*), migrated sprites/icons/font & restored 5 `menu_*.jpg` assets into `Assets/Resources/`, removed `poc_python/`, `prototype/`, and `PYTHON_ROADMAP.md`, and implemented + verified full C# systems (`GameManager`, `GridPathfinder2D` A\*, `CustomerAgent`, `TaskQueueManager` + `AICrewBrain`, 14 stations, 4-min Shift + 3 events, `MANAGER` unlock, `AudioManager`, `SaveService` IndexedDB, `KeybindManager`, `MenuFlowController`, `InGameHUD`, `JoyChick95SetupTool`, `JoyChick95BuildTool`, `CameraConfinerController`, `WebGLTemplates/JoyChick95`): passed `EditMode` (`5/5`) & `PlayMode` (`1/1`), built **Windows (`JoyChick95.exe`)** and **WebGL Brotli (`14.84 MB`)**, verified live in Chromium (`0` console/HTTP errors, `F5` IndexedDB persistence, live `COUNTER ZONE` 2D movement & `CC` interaction), packaged ZIP deliverables, and configured GitHub Actions CI + Auto-PR + Release workflows (`.github/workflows/`). | Header, Sections `2`–`9` |
