# Software Requirements Specification (SRS) — JoyChick 95

> **Language:** **English** *(Canonical Public Specification)*  
> **Document Status:** Month 0 Baseline (Analysis & Specification complete prior to Unity implementation)  
> **Last Updated:** 2026-11-28  
> **Maintenance Policy:** Automatically updated after every completed milestone or project task.  
> **Author / Solo Dev:** `KaitoDeus`  
> **Git Repository:** `https://github.com/KaitoDeus/JoyChick95`  
> **Related Public Repository Assets:** [`README.md`](./README.md) · [`AGENTS.md`](./AGENTS.md) · [`MEMORY.md`](./MEMORY.md) · [`DESIGN.md`](./DESIGN.md) · [`prototype/index.html`](./prototype/index.html) · [`prototype/assets/menu_main.jpg`](./prototype/assets/menu_main.jpg) · [`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf)

---

## Table of Contents

1. [Introduction & Project Overview](#1-introduction--project-overview)
2. [Overall System Description & Shift Station Mapping](#2-overall-system-description--shift-station-mapping)
3. [Functional Requirements](#3-functional-requirements)
4. [Non-Functional Requirements](#4-non-functional-requirements)
5. [Analysis & Design Diagrams](#5-analysis--design-diagrams)
6. [Scope Matrix: MVP vs Phase 2](#6-scope-matrix-mvp-vs-phase-2)
7. [Execution Roadmap & WebGL Verification (7 Months)](#7-execution-roadmap--webgl-verification-7-months)
8. [Open Questions Pending Confirmation Before Unity Coding](#8-open-questions-pending-confirmation-before-unity-coding)
9. [Document Changelog](#9-document-changelog)

---

## 1. Introduction & Project Overview

### 1.1. Purpose & Development Workflow
This document is the standardized Software Requirements Specification (**SRS**) for **JoyChick 95** *(Vietnamese reference title: Tiệm Gà 95)* — a **2D Pixel Art Top-Down**, **multi-floor** fried-chicken store operations and job simulation game.

The project follows a structured **Solo Dev** workflow:

$$\text{Operations Analysis} \rightarrow \text{Diagrams \& SRS} \rightarrow \text{UI Prototype \& Wireframes} \rightarrow \text{Unity C\# Implementation} \rightarrow \text{WebGL Custom Domain Deployment}$$

### 1.2. Spatial Context & Operational Basis
* **Store Setting:** A **multi-story independent street-front townhouse** restaurant typical of Ho Chi Minh City — comprising a **Ground Floor (`TRỆT`)** for order counters, one-way kitchen, and ground dining; an **Upper Floor (`LẦU`)** for family dining and party events; and an expandable back-office/storage zone for later phases.
* **QSR Operational Foundation:** Models real-world Quick-Service Restaurant workflows (one-way kitchen, `FIFO` inventory control, breading & resting, pressure frying, `Holding Time` expiration, multi-channel orders, and `F-S-C` quality scoring) mapped 1-to-1 against actual shift roster data.
* **Anti-Fabrication Principle:** Internal shorthand codes whose exact definitions or gameplay rules have not yet been confirmed by the developer (`GS`, `HDT`, detailed `CC`/`CP` mechanics) are preserved verbatim and tracked transparently in [Section 8](#8-open-questions-pending-confirmation-before-unity-coding).

### 1.3. Copyright & Parody Brand Rules (MANDATORY)
* **Intellectual Property Safety:** All game titles, menu item names, logos, mascots, and visual assets are **independent fictional / parody creations**, using no real-world F&B brand names, trademarked dish names, or original logos.
* **Confirmed Brand Identity of `JoyChick 95`:**
  * **Game Title:** **`JoyChick 95`**
  * **Logo & Mascot:** Dark espresso signboard (`#2A1D1B`) with honey-gold border (`#F2A93B`), brick-red street-number badge `95` (`#C93B2B`), paired with a **chubby baby-chick mascot wearing a white chef hat** (reference artwork: [`prototype/assets/menu_main.jpg`](./prototype/assets/menu_main.jpg)).
  * **Official UI Font:** **`VT323`** ([`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf), SIL Open Font License, full Vietnamese diacritics support).

### 1.4. Glossary & Abbreviations

| Term / Code | Definition / Role in Specification | Status |
| :--- | :--- | :--- |
| **F – S – C** | Core operational scorecard pillars: **F**ood (Quality & safety), **S**peed & Service (SOS & hospitality), **C**leanliness & Condition (Hygiene & equipment). | Confirmed |
| **FIFO** | *First In, First Out* — Stock rotation in cold/dry storage and chronological kitchen ticket processing. | Confirmed |
| **Holding Time** | Maximum hot-holding duration in the holding cabinet (real-world standard: 60 minutes for fried chicken; expired batches become `Waste`). | Confirmed |
| **Waste** | Expired or burnt food batches that must be discarded and logged as shrinkage/loss. | Confirmed |
| **KDS** | *Kitchen Display System* — Screen showing incoming orders routed from POS / Kiosk / Delivery channels. | Confirmed |
| **SOS** | *Speed of Service* — Turnaround time from customer order placement to handoff. | Confirmed |
| **StationCode** | Identifier for the 14 fixed daily workstation assignments from the shift roster. | Confirmed |
| **DailyDuty** | 3 non-fixed, day-specific duties (`TRANG TRÍ TIỆC`, `2NDTC`, `MASCOT`). | Confirmed |
| **URP 2D / PPU** | *Universal Render Pipeline 2D* and *Pixels Per Unit* (`16` or `32 px/unit`) in Unity. | Confirmed |
| **Brotli (`.br`) / WASM** | Unity WebGL compression format and WebAssembly browser runtime target. | Confirmed |
| **`CC`**, **`CP`** | Fixed `COUNTER` stations with core task notes captured in `prototype/index.html`; detailed Unity interaction rules pending confirmation. | Core note captured |
| **`GS`**, **`HDT`** | Internal operational abbreviations appearing in `prototype/index.html` station notes (`CP`, `CƠM/BURGER`, `PC`, `PANTRY`). | **Pending definition** |

---

## 2. Overall System Description & Shift Station Mapping

### 2.1. Gameplay Vision & Multi-Floor Design
* **Genre:** Time-Management / Job & Store Simulation / Semi-Tycoon (2D Pixel Art Top-Down, subtle 3/4 perspective).
* **Three Layers of "Multi-Floor Design":**
  1. **Multi-Floor Store Space:** Ground Floor `TRỆT` (Counter, one-way Kitchen, Ground Dining) and Upper Floor `LẦU` (Family Dining, Party Zone), with reserved space for `MANAGER` (office & main storage) in Phase 2.
  2. **Tilemap Layering & Y-Sort Rendering:** Characters moving behind counters/tables are partially occluded, while characters in front overlap naturally; all floors simulate concurrently in a single Unity Scene.
  3. **Tiered Career Progression:** MVP focuses on the 3 **Crew** departments (`COUNTER`, `DINING`, `KITCHEN`); Phase 2 unlocks **`MANAGER`** (shift scheduling, daily duty toggling, P&L).

### 2.2. Department & Station Classification (1-to-1 Roster Mapping)

Reference shift parameters from the store shift roster:
* **Shift 1 (Morning/Midday):** `7.0–16.0` | Total Hours: `102.0` | Sales Ref: `50,000,000` | Dailies: `5.4%`.
* **Shift 2 (Afternoon/Night):** `15.0–23.0` | Total Hours: `85.0`.

#### Table 2.2A — 14 Fixed Daily Stations (`Fixed Stations`)

| Department | `StationCode` | Roster Shift Reference | Core Task Note (`prototype/index.html`) | SRS Functional Role |
| :--- | :--- | :--- | :--- | :--- |
| **COUNTER** | `CA 1` | Shift 1 (`10.0–15.0`, 4.0h), Shift 2 (`15.0–23.0`, 7.0h) | *Greet customers with a smile* | Cashier Register 1: greet guests, take dine-in/take-home orders, process payment, push `OrderTicket` to `KDS`. |
| **COUNTER** | `CA 2` | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`17.0–23.0`, 5.0h) | *Greet customers with a smile* | Cashier Register 2: operates in parallel with `CA 1` to split queue load. |
| **COUNTER** | `TAKE HOME` | Shift 1 (`4` slots), Shift 2 (`2` slots) | *Check notes / Cross off orders / Ensure all items* | Pack orders, verify order notes/cross-offs for completeness, and hand off take-away orders (plus delivery in Phase 2). |
| **COUNTER** | `SODA` | Shift 1 (`9.0–16.0`, 6.0h), Shift 2 (`16.0–23.0`, 6.0h) | *Prepare drinks at counter* | Scoop ice and dispense beverages matching `OrderTicket` items & quantities. |
| **COUNTER** | `CC` | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`CC/ TRANG TRÍ TIỆC 300K`, `15.0–23.0`) | *Check Zalo / Monitor order completion* | Monitor coordination notes and track order completion at Counter; can dual-hat `TRANG TRÍ TIỆC` on event days. |
| **COUNTER** | `CP` | Shift 2 (`15.0–23.0`, 7.0h) | *Check GS, Quantity / Bill notes* | Afternoon/evening Counter support station: verify `GS` standard, item quantities, and bill notes. |
| **DINING** | `TRỆT` *(Ground Floor)* | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`15.0–23.0`, 7.0h) | *Ground floor guest support & clearing* | Assist ground-floor guests, clear dirty trays (`Bus-clearing`), wipe tables/floors, restock condiment station. |
| **DINING** | `LẦU` *(Upper Floor)* | Shift 1 (`7.0–14.0`, 6.0h), Shift 2 (`16.0–23.0`, 6.0h) | *Upper floor guest support & clearing* | Assist upper-floor guests, clear trays, maintain `C` score, support family/party seating. |
| **KITCHEN** | `PANTRY` | Shift 1 (`7.0–15.0`, 7.0h), Shift 2 (`PANTRY/ MASCOT`, `15.0–23.0`, 7.0h) | *Check HDT / Prepare items to standard* | Check `HDT` and prepare spaghetti & side dishes to standard. |
| **KITCHEN** | `FRYMAN` | Shift 1 (`7.0–15.0`, 7.0h), Shift 2 (`16.0–23.0`, 6.0h) | *Remind to toss chicken* | Bread chicken, wait resting timer, operate pressure fryer (toss reminder, periodic oil filtering), transfer to hot-holding cabinet. |
| **KITCHEN** | `BACK UP` | Shift 1 (`2` slots `9.0–16.0`), Shift 2 (`15.0–23.0`, `17.0–23.0`) | *Prepare products for peak hours* | Replenish kitchen stations via `FIFO` from cold/dry storage, prep peak-hour stock, monitor `Holding Time` & discard `Waste`. |
| **KITCHEN** | `CƠM/BURGER` *(Rice/Burger)* | Shift 1 (`8.0–15.0`, 6.0h), Shift 2 (`17.0–23.0`, 5.0h) | *Ensure finished items meet GS* | Portion rice meals and assemble burgers to specification and `GS` standard. |
| **KITCHEN** | `KHOAI` *(Fries)* | Shift 1 (`7.0–15.0`, 7.0h) | *Fry & portion French fries* | Fry batches of fries, drain oil, and portion servings per order. |
| **KITCHEN** | `PC` | Shift 2 (`15.0–23.0`, 7.0h) | *Check items thoroughly / Meet GS* | Inspect finished dishes for `GS` compliance and pace kitchen output during evening shift. |

#### Table 2.2B — 3 Dynamic Daily Duties & Phase 2 Role

| Type | Duty / Role Name | Assigned Department | Roster Notes & Gameplay Role |
| :--- | :--- | :--- | :--- |
| **Dynamic Duty** | `TRANG TRÍ TIỆC` *(Party Decor)* | `COUNTER` (paired with `CC`) | Roster reads `CC/ TRANG TRÍ TIỆC 300K`. Decorate party area on event days. |
| **Dynamic Duty** | `2NDTC` | `DINING` | Roster reads `2NDTC 400K` (`8.0–15.0`, 6.0h). Table-side guest care & suggestive upselling of sides/drinks. |
| **Dynamic Duty** | `MASCOT` | `KITCHEN` (paired with `PANTRY`) | Roster reads `PANTRY/ MASCOT`. Wear baby-chick chef Mascot costume to entertain guests/parties. |
| **Phase 2 Role** | `MANAGER` | Cross-department (`Counter \| Dining \| Kitchen`) | Displayed as **LOCKED ("In Development")** on the MVP department selection screen. |

### 2.3. Technology Stack & Target Environment Constraints
* **Game Engine:** **Unity** (Unity 6 or 2022.3 LTS), **Universal 2D (URP)** template, **C#**.
* **Mandatory Target Platform:** **WebGL** deployed to a **Custom Domain** (Cloudflare Pages, Vercel, Netlify, or Nginx/Apache VPS) — not restricted to itch.io.
* **Supporting Toolchain:**
  * Flow diagrams: **Excalidraw**
  * Grid wireframes: **LDtk / Tiled / Unity Tilemap**
  * Pixel art creation: **Aseprite / LibreSprite**
  * Version control: **Git + GitHub Desktop** (`.gitignore` excludes `Library/`, `Temp/`, `Build/`, etc.).

---

## 3. Functional Requirements

> **Stage Legend:**
> * **`MVP`:** Core phase (Development Months 1–3) — complete multi-floor Crew gameplay loop.
> * **`Phase 2`:** Expansion phase (Months 4–6) — `DynamicDuty`, `MANAGER`, HCMC events, upgrades & release polish.
> * **`Prototype Ready`:** Interactive bilingual UI flow verified in [`prototype/index.html`](./prototype/index.html).

### 3.1. Out-of-Shift UI & Navigation (`FR-UI`)

| ID | Requirement Name | Detailed Specification | Stage / Status |
| :--- | :--- | :--- | :--- |
| `FR-UI-01` | Main Menu Screen | Displays the `JoyChick 95` dusk multi-story storefront (`16:9`) with 4 vertically stacked buttons: `PLAY`, `OPTION`, `CREDITS`, `QUIT`. | `MVP` (`Prototype Ready`) |
| `FR-UI-02` | 2-Step `PLAY` Flow (`Department` → `Station`) | **Step 1:** Choose 1 of 3 unlocked Crew departments (`COUNTER`, `DINING`, `KITCHEN`); `MANAGER` card is shown locked (*"In Development"*) with shake/subtitle feedback on click.<br>**Step 2:** Display fixed `StationCode` cards with core task descriptions for the chosen department before starting the shift. | `MVP` (`Prototype Ready`) |
| `FR-UI-03` | `OPTION` Screen (Settings) | Adjust 3 volume sliders (`Master` default 80%, `BGM` 65%, `SFX` 90%), toggle language (`Tiếng Việt` / `English`), toggle `Subtitle`, cycle `16:9` resolution (`1280×720`, `1600×900`, `1920×1080`), cycle display mode (`Windowed`, `Borderless`, `Fullscreen`), plus `DEFAULT` reset and `SAVE & BACK`. | `MVP` (`Prototype Ready`) |
| `FR-UI-04` | `CREDITS` Screen (Developer & Policies) | Two tabs:<br>- **Developer:** Game title (`JoyChick 95`) and author (`KaitoDeus`).<br>- **Policies & Terms:** Independent parody disclaimer, local browser storage privacy (`IndexedDB`/`LocalStorage`), terms of use. | `MVP` (`Prototype Ready`) |
| `FR-UI-05` | `QUIT` Confirmation Pop-up | Displays confirmation dialog (*"Are you sure you want to quit the game?"*) with `NO` / `YES`. On WebGL (where browsers block self-closing tabs), `YES` transitions to a safe quit state with a `RETURN TO MAIN MENU` button. | `MVP` (`Prototype Ready`) |
| `FR-UI-06` | WebGL Audio Activation Gate | First user click / `START SHIFT` action must unlock `AudioContext` and trigger BGM playback to comply with browser Autoplay policies. | `MVP` |

### 3.2. Core Systems, Multi-Floor Simulation & Shift Dispatch (`FR-SYS`)

| ID | Requirement Name | Detailed Specification | Stage |
| :--- | :--- | :--- | :--- |
| `FR-SYS-01` | Top-Down Movement & Station Interaction | Player moves in 4 directions (`Rigidbody2D` with `Gravity Scale = 0`) and interacts with authorized stations via `E` / `Space` implementing `IInteractable`. | `MVP` |
| `FR-SYS-02` | Concurrent Multi-Floor Simulation (`TRỆT` – `LẦU`) | All floors (`TRỆT`, `LẦU`, and future management zone) reside in a **single Unity Scene** (separated by spatial offset + `Cinemachine Confiner`) so customers and AI Crew simulate continuously across all floors without WebGL scene-loading overhead. | `MVP` |
| `FR-SYS-03` | Stairs & Food Dumbwaiter | Player/AI traverse floors via **Stairs** (repositioning agent & camera to target floor); a **Dumbwaiter** transfers trays from Ground to Upper Floor after a short delay (~2s). | `MVP` |
| `FR-SYS-04` | Shift Assignment & Department Permissions | `StaffAgent` stores `assignedDept` (`Counter`, `Dining`, `Kitchen`, `Management`), `primaryStation` (`StationCode`), `optionalDailyDuty` (`DailyDutyType`), and `allowedDepts`. | `MVP` |
| `FR-SYS-05` | Crew AI Dispatch (`TaskQueue` & 2D Pathfinding) | Uncontrolled stations are staffed by AI Crew using 2D pathfinding (`NavMeshPlus` or grid A*) and claiming tasks from `TaskQueueManager` matching `StationCode`/`Department` with `isClaimed = true` locking to prevent collisions. | `MVP` |
| `FR-SYS-06` | Shift Lifecycle & Cross-Floor Alerts | Shifts progress through `Opening Prep → Active Service → Shift Closing` (revenue, `Waste`, `F-S-C` summary). UI displays off-screen floor alerts (e.g., blinking floor badge when Upper Dining is dirty or guests wait too long). | `MVP` |
| `FR-SYS-07` | Dynamic Daily Duty Activation | At day start, based on scheduled events (e.g., booked party), the system assigns `TRANG TRÍ TIỆC`, `2NDTC`, or `MASCOT` to eligible Crew slots. | `Phase 2` |
| `FR-SYS-08` | Local Save / Load Persistence | Persist day progression, cash/revenue, upgrades, and settings as JSON via browser `IndexedDB` (WebGL) / `Application.persistentDataPath`, surviving `F5` page reloads. | `MVP` |

### 3.3. `COUNTER` Department (`FR-CTR`)

| ID | Station | Function Name | Detailed In-Game Workflow | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-CTR-01` | **`CA 1`**, **`CA 2`** | Greet, Order Entry & Payment | Perform *"Greet customers with a smile"*, take dine-in (`TRỆT`/`LẦU`) or `TAKE HOME` orders from queues, collect payment, and emit `OrderTicket` to `KDS`. | `MVP` |
| `FR-CTR-02` | **`TAKE HOME`** | Note Verification, Packing & Hand-off | Receive cooked food & drinks; perform *"Check notes / Cross off orders / Ensure all items"*, pack take-away bags, and hand off to take-home customers. | `MVP` |
| `FR-CTR-03` | **`SODA`** | Counter Beverage Prep | Scoop ice and dispense drinks matching `OrderTicket` types/quantities; pass to `CA 1`/`CA 2` or `TAKE HOME`. | `MVP` |
| `FR-CTR-04` | **`CC`** | Counter Coordination & Completion Control | Perform *"Check Zalo / Monitor order completion"* to track Counter readiness; may dual-hat `TRANG TRÍ TIỆC` on party days *(detailed Unity mini-game/interaction pending confirmation)*. | `MVP` *(details pending)* |
| `FR-CTR-05` | **`CP`** | `GS`, Quantity & Bill Note Check | Perform *"Check GS, Quantity / Bill notes"* during evening shift (`15.0–23.0`) to prevent order inaccuracies at peak load *(meaning of `GS` & mechanics pending confirmation)*. | `MVP` *(details pending)* |
| `FR-CTR-06` | **`TRANG TRÍ TIỆC`** *(Dynamic)* | Party Zone Setup & Decor | On scheduled party days, Crew assigned `CC/ TRANG TRÍ TIỆC` decorates the party zone prior to guest arrival to unlock party bonuses. | `Phase 2` |
| `FR-CTR-07` | *Expansion* | Self-Ordering Kiosk & Delivery Tablets | Guests self-order at Kiosks (requiring `E` paper-jam fixes); 3PL delivery app orders arrive via counter tablet during peak hours or rain events. | `Phase 2` |

### 3.4. `DINING` Department (`FR-DIN`)

| ID | Station | Function Name | Detailed In-Game Workflow | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-DIN-01` | **`TRỆT`** *(Ground Floor)* | Ground Floor Support & Clearing | Assist ground-floor guests, clear dirty trays (`Bus-clearing`) to unlock tables, wipe tables/floors, and refill condiment stations. | `MVP` |
| `FR-DIN-02` | **`LẦU`** *(Upper Floor)* | Upper Floor Support & Clearing | Assist upper-floor guests, clear dirty trays to free seating, maintain `C` cleanliness score, and support family/party tables. | `MVP` |
| `FR-DIN-03` | **`2NDTC`** *(Dynamic)* | Table-Side Care & Upselling | When `2NDTC` is scheduled, Crew patrols dining tables to assist seated guests and accept add-on side/drink orders for bonus revenue. | `Phase 2` |

### 3.5. `KITCHEN` Department (`FR-KIT`)

| ID | Station | Function Name | Detailed In-Game Workflow | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-KIT-01` | **`FRYMAN`** | Breading, Pressure Frying & Holding | Pull cold chicken (`FIFO`) → Breading station & *Resting* timer → Pressure fryer (`9–11s` scaled countdown, *"Remind to toss chicken"*, periodic oil filter; overcooking yields `Burnt`) → Holding cabinet. | `MVP` |
| `FR-KIT-02` | **`PANTRY`** | `HDT` Check & Pasta / Side Prep | Perform *"Check HDT / Prepare items to standard"*, prep pasta & non-fried side dishes per `OrderTicket` *(meaning of `HDT` pending confirmation)*. | `MVP` *(`HDT` pending)* |
| `FR-KIT-03` | **`CƠM/BURGER`** *(Rice/Burger)* | Rice & Burger Assembly (`GS`) | Prepare rice portions and assemble burgers accurately, *"Ensure finished items meet GS"* per order *(meaning of `GS` pending confirmation)*. | `MVP` |
| `FR-KIT-04` | **`KHOAI`** *(Fries)* | Fry & Portion French Fries | Cook fry batches, drain oil, and portion servings per `OrderTicket`. | `MVP` |
| `FR-KIT-05` | **`BACK UP`** | `FIFO` Replenishment, Peak Prep & `Waste` | Supply cold (`< 5°C`)/dry stock via `FIFO` to kitchen stations; *"Prepare products for peak hours"*; track `Holding Time` (`60m` scaled) and discard expired items to `Waste`. | `MVP` |
| `FR-KIT-06` | **`PC`** | Quality & Output Control (`GS`) | Perform *"Check items thoroughly / Meet GS"*: monitor holding-cabinet stock versus incoming ticket velocity and verify dish quality before pass-through. | `Phase 2` *(or MVP if all 14 stations kept)* |
| `FR-KIT-07` | **`MASCOT`** *(Dynamic)* | Mascot Entertainment | On party/event days, Crew assigned `PANTRY/ MASCOT` dons the baby-chick chef Mascot suit to entertain dining/party zones and boost *Joy*. | `Phase 2` |

### 3.6. `F–S–C` Scoring, HCMC Events & `MANAGER` (`FR-FSC`, `FR-EVT`, `FR-MGR`)

| ID | Group | Function Name | Operational Description | Stage |
| :--- | :--- | :--- | :--- | :--- |
| `FR-FSC-01` | Scoring | 3-Pillar `F – S – C` Evaluation | End-of-shift/day evaluation across 3 meters:<br>- **F (Food):** Standard compliance, zero burnt/expired `Holding Time` handoffs.<br>- **S (Speed & Service):** Turnaround time (`SOS`), order accuracy, guest satisfaction.<br>- **C (Cleanliness & Condition):** Dining floor cleanliness (`TRỆT`/`LẦU`), fryer oil filtering & equipment upkeep. | `MVP` |
| `FR-EVT-01` | Events | Peak Rush & Saigon Rainstorm | Lunch/dinner rushes (`11:30–13:00`, `18:00–20:30`) surge walk-in queues; **Saigon Rainstorm** lowers dine-in traffic while doubling delivery app order notifications. | `Phase 2` |
| `FR-EVT-02` | Events | Birthday Party (*Kids Party*) | Weekend/event party bookings on `LẦU`: combines `TRANG TRÍ TIỆC`, group meal trays, and `MASCOT` rhythm/interaction mini-game. | `Phase 2` |
| `FR-EVT-03` | Events | Surprise `F-S-C` Audit | Inspector checks locked chemical storage, Crew dress code, cabinet `Holding Time`, and dining cleanliness across both floors. | `Phase 2` |
| `FR-MGR-01` | `MANAGER` | Multi-Dept Shift Manager & Aura | Unlocks `MANAGER` with `COUNTER \| DINING \| KITCHEN` permissions, proximity speed-boost *Aura*, and complaint resolution. | `Phase 2` |
| `FR-MGR-02` | `MANAGER` | Roster Scheduling, P&L & Upgrades | Management UI to allocate shift `Total Hour`, toggle `DailyDuty`, review P&L (`Sales`, `Waste`, `Dailies %`), order central stock, and buy equipment upgrades. | `Phase 2` |

---

## 4. Non-Functional Requirements

| ID | Category | Specification & Acceptance Criteria |
| :--- | :--- | :--- |
| `NFR-WEB-01` | WebGL Build & Custom Domain | Build Unity **WebGL** with **Brotli (`.br`)** compression; configure hosting headers (`Content-Encoding: br`, MIME `application/wasm`) or enable *Decompression Fallback* in Player Settings. |
| `NFR-WEB-02` | Bundle Size & Web Audio | Initial WebGL download target **≤ 35–40 MB**; compressed `.ogg`/`.mp3` BGM; audio playback strictly gated behind first user click. |
| `NFR-WEB-03` | Browser Persistence | `IndexedDB` save data must persist across page reloads (`F5`) and browser restarts. |
| `NFR-GFX-01` | Crisp Pixel Art Rendering | Use **URP 2D Pixel Perfect Camera** (`PPU = 16` or `32`, 16:9 `Reference Resolution` e.g. `640×360` / `480×270`), set all sprites to `Filter Mode = Point (no filter)` and `Compression = None`, and apply CSS `image-rendering: pixelated; image-rendering: crisp-edges;`. |
| `NFR-GFX-02` | Y-Sort & Color Palette | Configure `Transparency Sort Mode = Custom Axis (0, 1, 0)`; adhere to locked 16-bit palette (`#2A1D1B`, `#211314`, `#383539`, `#4A4648`, `#7A322B`, `#C93B2B`, `#8E2220`, `#F2A93B`, `#C97B22`, `#FFF6E5`, `#E6D2B5`, `#F5C45E`, `#47A89A`). |
| `NFR-LOC-01` | Vietnamese & Bilingual UI | Use **TextMeshPro (TMP)** Font Asset generated from [`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf) covering full Vietnamese glyphs; runtime `Tiếng Việt` / `English` switching. |
| `NFR-PERF-01` | Runtime Performance | Maintain **≥ 60 FPS** on mid-range desktop browsers (Chrome/Edge/Firefox) with 15–17 Crew agents and concurrent customers on both `TRỆT` and `LẦU`. |
| `NFR-EXT-01` | Extensible Architecture | Decouple `StationCode` (fixed) from `DailyDutyType` (daily); store menu/equipment data in `ScriptableObject` assets; adding `ManagerAgent` in Phase 2 requires zero edits to MVP Crew station scripts. |

---

## 5. Analysis & Design Diagrams

### 5.1. Out-of-Shift UI Flow (Aligned with `prototype/index.html`)

```mermaid
flowchart LR
    Boot["WebGL Click Gate"] --> Menu["Main Menu (PLAY / OPTION / CREDITS / QUIT)"]
    Menu -->|PLAY| Dept["Select Department (COUNTER / DINING / KITCHEN / MANAGER-Locked)"]
    Dept -->|Pick 1 of 3 Crew| Station["Select Station (StationCode)"]
    Dept -.->|Click MANAGER| LockedMsg["Alert: In Development"]
    Station -->|START SHIFT| Shift["Multi-Floor Gameplay (TRET - LAU)"]
    Menu -->|OPTION| Opt["Audio / Language VT323 / Subtitles / Resolution / Display"]
    Opt -->|Save Locally| Menu
    Menu -->|CREDITS| Cred["Developer & Parody Policies Tabs"]
    Menu -->|QUIT| Quit["Web-Safe Quit Confirmation Pop-up"]
```

### 5.2. Use Case Diagram (3 Crew Departments, Daily Duties & Manager)

```mermaid
flowchart LR
    Customer(["Customer"])
    CrewPlayer(["Player / Crew"])
    CrewAI(["AI Crew"])
    Manager(["Phase 2: Manager"])

    subgraph CTR["COUNTER Department"]
        UC_CA["CA 1 & CA 2: Greet, Take Orders & Payment"]
        UC_SODA["SODA: Prepare Drinks"]
        UC_TH["TAKE HOME: Check Notes, Pack & Hand-off"]
        UC_CC_CP["CC & CP: Check Zalo, GS & Bill Notes"]
        UC_PARTY["Dynamic: TRANG TRI TIEC (Party Decor)"]
    end

    subgraph DIN["DINING Department"]
        UC_TRET["TRET: Ground Floor Support & Clearing"]
        UC_LAU["LAU: Upper Floor Support & Clearing"]
        UC_2ND["Dynamic: 2NDTC Table Care & Upsell"]
    end

    subgraph KIT["KITCHEN Department"]
        UC_FRY["FRYMAN: Bread, Pressure Fry & Holding"]
        UC_PAN["PANTRY: Check HDT, Pasta & Sides"]
        UC_CB["COM/BURGER: Prep Rice & Burger to GS"]
        UC_KHOAI["KHOAI: Fry & Portion Fries"]
        UC_BU["BACK UP: FIFO Stock & Waste Disposal"]
        UC_PC["PC: Thorough Item & GS Output Check"]
        UC_MAS["Dynamic: MASCOT Entertainment"]
    end

    subgraph MGR["Phase 2: MANAGER"]
        UC_MGR["Roster Scheduling, Toggle Duties & P&L"]
    end

    Customer --> UC_CA
    Customer --> UC_TH
    Customer --> UC_TRET
    Customer --> UC_LAU

    CrewPlayer --> CTR
    CrewPlayer --> DIN
    CrewPlayer --> KIT
    CrewAI --> CTR
    CrewAI --> DIN
    CrewAI --> KIT

    Manager -.-> UC_MGR
    Manager -.-> UC_CC_CP
    Manager -.-> UC_PC
```

### 5.3. C# Class Architecture (`StationCode` + `DailyDuty` + `Manager`)

```mermaid
classDiagram
    class Department {
        <<enumeration>>
        Counter
        Dining
        Kitchen
        Management
    }

    class StationCode {
        <<enumeration>>
        CA_1
        CA_2
        TAKE_HOME
        SODA
        CC
        CP
        TRET
        LAU
        PANTRY
        FRYMAN
        BACK_UP
        COM_BURGER
        KHOAI
        PC
    }

    class DailyDutyType {
        <<enumeration>>
        None
        TRANG_TRI_TIEC
        SECOND_TC
        MASCOT
    }

    class IInteractable {
        <<interface>>
        +CanInteract(StaffAgent agent) bool
        +Interact(StaffAgent agent) void
    }

    class StaffAgent {
        +string staffId
        +Department assignedDept
        +StationCode primaryStation
        +DailyDutyType optionalDailyDuty
        +List~Department~ allowedDepts
        +bool isPlayerControlled
        +CanOperate(Department dept, DailyDutyType duty) bool
    }

    class ManagerAgent {
        +float auraRadius
        +AssignShiftRoster(ShiftSchedule schedule) void
        +ToggleDailyDuty(StaffAgent staff, DailyDutyType duty) void
    }

    class StationBase {
        #Department ownerDept
        #StationCode stationCode
        +CanInteract(StaffAgent agent) bool
        +Interact(StaffAgent agent) void
    }

    class ShiftSchedule {
        +int shiftIndex
        +float totalHours
        +float dailySalesTarget
        +float laborPercent
        +List~ShiftSlot~ slots
    }

    class TaskQueueManager {
        +List~TaskItem~ pendingTasks
        +EnqueueTask(Department dept, StationCode station, DailyDutyType duty) void
        +ClaimTask(StaffAgent agent) TaskItem
    }

    StaffAgent <|-- ManagerAgent
    StaffAgent --> Department : belongs_to
    StaffAgent --> StationCode : assigned_station
    StaffAgent --> DailyDutyType : optional_duty
    IInteractable <|.. StationBase
    StationBase --> Department : owner
    StationBase --> StationCode : code
    ShiftSchedule --> StaffAgent : configures
    StaffAgent --> TaskQueueManager : requests_task
```

### 5.4. Primary Order Flow Sequence Diagram

```mermaid
sequenceDiagram
    actor KH as Customer
    participant CA as COUNTER (CA 1 / CA 2)
    participant SODA as COUNTER (SODA)
    participant TH as COUNTER (TAKE HOME)
    participant KIT as KITCHEN (FRYMAN / PANTRY / COM_BURGER / KHOAI)
    participant BU as KITCHEN (BACK UP / PC)
    participant DIN as DINING (TRET / LAU)

    KH->>CA: Place order at register (Dine-in or Take-home)
    CA->>KIT: Push OrderTicket to KDS & Kitchen stations
    CA->>SODA: Request beverages

    BU-->>KIT: Replenish FIFO stock & pace output (PC)
    KIT-->>CA: Deliver cooked dishes to pass counter

    alt Dine-in
        SODA-->>CA: Place drinks onto tray
        CA->>KH: Hand over dine-in tray
        KH->>DIN: Dine at TRET or LAU tables
        KH-->>DIN: Leave dirty tray upon departure
        DIN->>DIN: Crew TRET/LAU clear tray & wipe table
    else Take-home
        SODA-->>TH: Route drinks to Take Home
        KIT-->>TH: Route food items to Take Home
        TH->>KH: Check notes, cross off items, bag & hand off
    end
```

### 5.5. State Machines

#### 5.5.1. Kitchen Batch Lifecycle (`FRYMAN` & `BACK UP` Holding Time Control)
```mermaid
stateDiagram-v2
    [*] --> ColdStock : BACK_UP supplies from cold storage (FIFO)
    ColdStock --> Prepping : FRYMAN breads & rests batch
    Prepping --> Frying : FRYMAN pressure-fries
    Frying --> Burnt : Overcooked (missed pull)
    Frying --> HotHolding : Placed in holding cabinet
    HotHolding --> Delivered : Served via CA / TAKE_HOME
    HotHolding --> Waste : Holding Time expired
    Burnt --> Waste : Discarded
    Waste --> [*] : BACK_UP logs & disposes Waste
    Delivered --> [*]
```

#### 5.5.2. Dining Table States (`TRỆT` / `LẦU`)
```mermaid
stateDiagram-v2
    [*] --> CleanEmpty : Ready for guests
    CleanEmpty --> Occupied : Guests seated & dining
    Occupied --> DirtyLocked : Guests leave dirty tray
    DirtyLocked --> BeingCleaned : Crew TRET or LAU clearing
    BeingCleaned --> CleanEmpty : Wiped & reopened
```

#### 5.5.3. Shift Lifecycle
```mermaid
stateDiagram-v2
    [*] --> ShiftSetup : Select Department & StationCode
    ShiftSetup --> OpeningPrep : Opening (Briefing, power on, FIFO check)
    OpeningPrep --> ActiveService : Active Shift (Orders, cooking, clearing)
    ActiveService --> ShiftClosing : Shift End (Revenue, Waste, F-S-C tally)
    ShiftClosing --> SavedSummary : Persist to IndexedDB / JSON
    SavedSummary --> [*] : Return to Menu or Next Day
```

### 5.6. Entity-Relationship Diagram (ERD)

```mermaid
erDiagram
    SHIFT_SCHEDULE ||--|{ SHIFT_SLOT : has_assignments
    MENU_ITEM ||--o{ ORDER_LINE : contains
    ORDER_TICKET ||--|{ ORDER_LINE : includes
    SHIFT_SCHEDULE ||--o{ ORDER_TICKET : processes

    SHIFT_SCHEDULE {
        int dayNumber PK
        int shiftNumber "1 | 2"
        float totalHours
        int salesTarget
        float laborRatioPercent
    }

    SHIFT_SLOT {
        string slotId PK
        int dayNumber FK
        string department "COUNTER | DINING | KITCHEN"
        string stationCode "CA_1 | TAKE_HOME | FRYMAN | TRET..."
        string dynamicDuty "None | TRANG_TRI_TIEC | 2NDTC | MASCOT"
        float fromHour
        float toHour
        float breakHour
        float totalHour
    }

    MENU_ITEM {
        string itemId PK
        string displayName
        string prepStation "FRYMAN | PANTRY | COM_BURGER | KHOAI | SODA"
        int sellPrice
        int costPrice
        float prepSeconds
    }

    ORDER_TICKET {
        string orderId PK
        string cashierStation "CA_1 | CA_2"
        string fulfillmentType "TRET | LAU | TAKE_HOME"
        string status "Pending | Ready | Completed"
        float createdAt
    }

    ORDER_LINE {
        string orderId FK
        string itemId FK
        int quantity
    }
```

---

## 6. Scope Matrix: MVP vs Phase 2

| Feature / Module | MVP (Months 1–3) | Phase 2 (Months 4–6) | Current Status |
| :--- | :---: | :---: | :--- |
| **Menu UI (`PLAY`, `OPTION`, `CREDITS`, `QUIT`)** | ✅ | ➖ | Interactive HTML prototype verified at [`prototype/index.html`](./prototype/index.html). |
| **3 Crew Departments (`COUNTER`, `DINING`, `KITCHEN`)** | ✅ | ➖ | Full order, kitchen, and dining loop. |
| **`MANAGER` Department, Roster & P&L** | 🔒 *(Locked UI)* | ✅ | Permission hooks reserved in `StaffAgent`/`ManagerAgent`. |
| **14 Fixed `StationCode`s** | ✅ *(confirm full 14 vs core subset)* | ➖ | Pending MVP station-subset confirmation. |
| **3 `DailyDuty`s (`TRANG TRÍ TIỆC`, `2NDTC`, `MASCOT`)** | ❌ | ✅ | Isolated via `DailyDutyType` enum. |
| **Multi-Floor (`TRỆT` – `LẦU` + Stairs + Dumbwaiter)** | ✅ | ✅ *(adds Manager zone)* | Concurrent simulation in a single Scene. |
| **Crew AI (`NavMeshPlus` + `TaskQueue`)** | ✅ | ✅ *(adds Manager Aura)* | Prevents duplicate task claims via `isClaimed = true`. |
| **`F – S – C` Score & Shift Summary** | ✅ *(baseline)* | ✅ *(adds Audit Inspector)* | Pending exact `F-S-C` scoring formula. |
| **HCMC Events (Rain, Delivery, Kids Party, Kiosk)** | ❌ | ✅ | Scheduled for Month 5. |
| **WebGL Brotli Build & Custom Domain Deploy** | Monthly smoke builds | ✅ *(Optimize & Launch)* | Targets ≤ 35–40 MB, `IndexedDB`, Audio Gate. |

---

## 7. Execution Roadmap & WebGL Verification (7 Months)

```mermaid
flowchart LR
    M0["Month 0: SRS, Diagrams, Prototype & Wireframes"] --> M1["Month 1: Unity 2D URP, Git, VT323 TMP & IInteractable"]
    M1 --> M2["Month 2: Counter + Kitchen (Ground Floor Vertical Slice)"]
    M2 --> M3["Month 3: Multi-Floor, Dining, Crew AI & F-S-C (MVP)"]
    M3 --> M4["Month 4: Pixel Art (Point/NoComp), Audio & Manager"]
    M4 --> M5["Month 5: Delivery, Saigon Rain, Kids Party & Audit"]
    M5 --> M6["Month 6: Playtest, Brotli WebGL & Custom Domain"]
```

* **Month 0 → Month 1 Exit Gate:**
  1. Finalize [`SRS.md`](./SRS.md) and [`DESIGN.md`](./DESIGN.md).
  2. Resolve open items in [Section 8](#8-open-questions-pending-confirmation-before-unity-coding).
  3. Complete 2-floor grid wireframes (`TRỆT` – `LẦU`) in Excalidraw/LDtk/Tiled/Unity Tilemap covering all `StationCode`s.
* **Monthly WebGL Smoke-Build Rule:** Starting at the end of Month 1, run `Build & Run (WebGL)` every month to verify Vietnamese `VT323` `TMP` rendering, FPS, `IndexedDB` persistence, and browser Autoplay compliance.

---

## 8. Open Questions Pending Confirmation Before Unity Coding

To prevent fabricating domain logic prior to wireframe layout and C# implementation, the following items await confirmation:

1. **Definitions of `GS` & `HDT`, plus detailed Unity mechanics for `CC` and `CP`:**
   * Core prototype notes exist (`CC`: *Check Zalo / Monitor order completion*; `CP`: *Check GS, Quantity / Bill notes*; `PANTRY`: *Check HDT...*; `CƠM/BURGER` & `PC`: *meet GS*).
   * Need exact expansions for **`GS`** and **`HDT`**, plus the concrete player interaction rules when operating `CC` and `CP` inside Unity.
2. **MVP Station Scope Cut (Months 1–3):**
   * Confirm whether MVP implements **all 14 fixed `StationCode`s** upfront or starts with a **core subset** first.
3. **Grid Floorplan Layout (`TRỆT` – `LẦU`):**
   * Provide a rough sketch or spatial description mapping entrance, `COUNTER` stations, stairs/dumbwaiter, `KITCHEN` stations, and `TRỆT`/`LẦU` seating zones.
4. **Minimal Menu & `F – S – C` Scoring Formula:**
   * Confirm the 3–4 parody menu items for MVP and the exact point weights/penalties for `F`, `S`, and `C`.

---

## 9. Document Changelog

| Date | Task / Change Summary | Affected Sections |
| :--- | :--- | :--- |
| `2026-11-28` | Initial consolidated bilingual release (`SRS.md` & `SRS.en.md`) merging project operations specs, shift roster mappings, `prototype/index.html` UI flow, `VT323` font specification, Mermaid diagrams, MVP vs Phase 2 matrix, and daily sync policy. | All sections (`1`–`9`) |
| `2026-11-28` | Promoted [`DESIGN.md`](./DESIGN.md) to the repository root in English; added workspace rules (`.agents/rules/`) and 4 project skills (`joychick95-srs-sync`, `joychick95-map-pixelart`, `joychick95-unity-architecture`, `joychick95-webgl-deploy`). | Header, Section `9` |
| `2026-11-28` | Standardized the English specification as canonical root [`SRS.md`](./SRS.md) and kept the Vietnamese working translation local-only outside public Git tracking. | Header, Section `7`, Section `9` |
| `2026-11-28` | Added repository-root [`AGENTS.md`](./AGENTS.md) and [`MEMORY.md`](./MEMORY.md) for public agent guidance and shared project state tracking. | Header, Section `9` |
