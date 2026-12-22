# JoyChick 95 — Shared Project Memory (`MEMORY.md`)

* **Last Updated:** `2026-12-22`
* **Repository:** `https://github.com/KaitoDeus/JoyChick95`
* **Canonical Docs:** [`AGENTS.md`](./AGENTS.md) · [`CONTRIBUTING.md`](./CONTRIBUTING.md) · [`LICENSE`](./LICENSE) · [`SECURITY.md`](./SECURITY.md) · [`HISTORY.md`](./HISTORY.md) · [`SRS.md`](./SRS.md) · [`PRD.md`](./PRD.md) · [`FRD.md`](./FRD.md) · [`USER_STORIES.md`](./USER_STORIES.md) · [`BPMN.md`](./BPMN.md) · [`DESIGN.md`](./DESIGN.md) · [`Assets/Editor/JoyChick95SetupTool.cs`](./Assets/Editor/JoyChick95SetupTool.cs)

---

## 1. Confirmed Context & Decisions

1. **Game Concept & Architecture:**
   * **Genre:** 2D Pixel Art Top-Down (subtle 3/4 view), multi-floor store & job simulation (`Ground Floor`, `Upper Floor`, expandable `MANAGER` zone).
   * **Engine & Target Platform:** **Unity 2D (URP / C#)** → **WebGL** deployed on a **Custom Domain** (Cloudflare Pages / Vercel / Netlify / VPS with Brotli `.br` headers or Decompression Fallback, `IndexedDB` saves, ≤ 35–40 MB payload).
   * **Development Pipeline:** Solo Dev staged workflow — Operations & SRS → Interactive Prototype & Grid Wireframes (Excalidraw / LDtk / Tiled / Unity Tilemap) → Unity C# Vertical Slice → WebGL Custom Domain Polish.
2. **Brand Identity & Visual System (`DESIGN.md`):**
   * **Title & Logo:** **`JoyChick 95`** on an espresso signboard (`#2A1D1B`) with honey-gold border (`#F2A93B`) and brick-red **`95`** badge (`#C93B2B`).
   * **Mascot:** **Baby Chick Chef** (chubby yellow baby chick wearing a white chef hat).
   * **Palette (`60–30–10`):** Dusk multi-story corner storefront (`#383539`, `#2A1D1B`, `#C93B2B`, `#F2A93B`, `#47A89A`, ink `#211314`, warm cream `#FFF6E5` — never `#000000`/`#FFFFFF`).
   * **Department Color Coding:** `COUNTER` (`#C93B2B` + `#F2A93B`), `DINING` (`#F2A93B`), `KITCHEN` (`#47A89A`), `MANAGER` (locked `#262123`/`#6A5E60`).
   * **Official UI Font:** **`VT323`** (`prototype/assets/VT323-Regular.ttf`, SIL OFL, full Vietnamese glyphs, `font-weight: 400`).
3. **Interactive Menu Prototype (`prototype/index.html`):**
   * Completed 5-screen flow: `Main Menu`, 2-step `PLAY` (`Department` → `StationCode` with `MANAGER` locked as *"In Development"*), bilingual `VI`/`EN` `OPTION` (audio sliders, subtitles, 16:9 resolution, display mode), `CREDITS` (`KaitoDeus`), and `QUIT` confirmation pop-up.
4. **Department & Roster Mapping (`SRS.md`):**
   * **14 Fixed `StationCode`s (MVP Crew):**
     * `COUNTER`: `CA 1`, `CA 2`, `TAKE HOME`, `SODA`, `CC`, `CP`
     * `DINING`: `GROUND FLOOR`, `UPPER FLOOR`
     * `KITCHEN`: `PANTRY`, `FRYMAN`, `BACK UP`, `RICE/BURGER`, `FRIES`, `PC`
   * **3 `DailyDutyType`s (Phase 2):** `PARTY DECOR` (`COUNTER`), `2NDTC` (`DINING`), `MASCOT` (`KITCHEN`).
   * **`MANAGER` Role (Phase 2):** Cross-department control via `ManagerAgent : StaffAgent`.
   * **Scorecard Pillars:** **`F – S – C`** (*Food Quality*, *Speed & Service*, *Cleanliness & Condition*).

---

## 2. Resolved Decisions (Confirmed on `2026-12-22`)

* [x] **Confirm `GS`, `HDT`, `CC`, `CP` semantics:** `GS` = *Gold Standard* quality check at `PC`; `HDT` = Pantry recipe SOP checklist; `CC` = Counter coordination & order tracking; `CP` = Pass-through tray & bill verification.
* [x] **Confirm MVP Station Scope:** Implemented all `14` fixed `StationCode`s plus `MANAGER` (`ManagerAgent : StaffAgent`, unlocked at `score >= 80`) and `PARTY_DECOR` `<10`/`>=10` U-Shape room.
* [x] **Grid Floorplan Layout:** Single-scene Unity `Tilemap` + zero-dependency C# `GridPathfinder2D` (`A*`) across `Floor 1`, `Kitchen`, `Floor 2`, `Dry Storage`, and `Party Room`.
* [x] **Parody Menu & `F – S – C` Loop:** Confirmed 4 items (**Gà Giòn 95** / *Crispy 95*, **Mì Sốt Nắng** / *Sunny Pasta*, **Cơm/Burger Gà** / *Chick Rice/Burger*, **Khoai & Soda** / *Golden Fries & Soda*) in a 4-minute shift loop with `PeakRush`, `SaigonRain`, and `SurpriseAudit`.

---

## 3. Public Milestone & Decision Log

* `2026-11-28`: Initialized `JoyChick95` repository with `.gitignore` and `README.md`.
* `2026-11-28`: Locked `JoyChick 95` parody identity, Baby Chick Chef mascot, `VT323` typography, and interactive menu prototype (`prototype/index.html`).
* `2026-11-28`: Standardized root `SRS.md` (English), promoted `DESIGN.md` to root (English), and added workspace `.agents/rules/` and `.agents/skills/`.
* `2026-11-28`: Added root `AGENTS.md` and `MEMORY.md` for repository-wide agent instructions and public shared project state.
* `2026-11-28`: Standardized all public station, floor, and daily-duty identifiers into English (`GROUND FLOOR`, `UPPER FLOOR`, `RICE/BURGER`, `FRIES`, `PARTY DECOR`).
* `2026-11-28`: Upgraded `prototype/index.html` and `menu-flow.md` with pixel-art department icon cards (`icon_chick.png`, `icon_counter.png`, `icon_dining.png`, `icon_kitchen.png`, `icon_lock.png`) and per-station pixel icons.
* `2026-11-29`: Designed and generated 3-department 16-bit pixel-art character turnaround sheets (`Assets/characters/counter_crew_sheet.jpg`, `dining_crew_sheet.jpg`, `kitchen_crew_sheet.jpg`) with distinct top-down headgear silhouettes and `DESIGN.md` palette colors.
* `2026-11-29`: Revised `COUNTER` character sheets to Male & Female variants (`counter_male_sheet.jpg`, `counter_female_sheet.jpg`) with black full-coverage cap + hairnet, red polo, no apron, black trousers/shoes, and `TAKE HOME` chest pen.
* `2026-11-29`: Revised `DINING` character sheets to Male & Female variants (`dining_male_sheet.jpg`, `dining_female_sheet.jpg`) keeping the same base uniform plus a 3-pouch waist belt (APS spray bottle, white cloth, pink cloth).
* `2026-11-29`: Specified 2 `KITCHEN` character tiers (`Regular`: gray apron with upper-right JoyChick 95 emblem; `Master Chef`: white hat & white apron with emblem + Master Chef badge) and saved `kitchen_masterchef_male_sheet.jpg` (3 remaining Kitchen sheets paused on image quota limit).
* `2026-11-30`: Generated and saved the remaining 3 `KITCHEN` character sheets (`kitchen_regular_male_sheet.jpg`, `kitchen_regular_female_sheet.jpg`, `kitchen_masterchef_female_sheet.jpg`), completing all 8 Male/Female Crew model sheets.
* `2026-11-30`: Updated both `KITCHEN` Master Chef sheets (`kitchen_masterchef_male_sheet.jpg`, `kitchen_masterchef_female_sheet.jpg`) to use a white peaked service cap + mesh hairnet.
* `2026-11-30`: Color-coded Ground Floor wireframe (`Assets/maps/floor1_ground_wireframe_v1.png`) and locked Floor 1 object definitions (red sofa benches, red backless stools, kids high chair, `COUNTER` zone, `STAFF ONLY` back door & lockers, `SERVICE STATION`, `SINK`, `STAIR`).
* `2026-11-30`: Restructured and color-coded Upper Floor wireframe (`Assets/maps/floor2_upper_wireframe_v1.png`) with `Dry Storage`, `SERVICE STATION`, `SINK`, `STAIR`, locked `LAB`, `FIRE EXT.`, `Toilet Female/Male`, `TOOL ROOM`, and Phase-2 `PARTY ROOM`.
* `2026-11-30`: Provisionally finalized Upper Floor wireframe (`Assets/maps/floor2_upper_wireframe_v1.png`) with `3x 4p Booth` red sofas, Leaf Green chairs at the bottom-left round table, 3-seat round table tucked against `PARTY ROOM`, elongated left wing with corner `FILL SAUCE` near `STAIR`/`LAB`, `DRY STORAGE ROOM` shown as an enclosed room with `Door`, expanded dining walkways, and a balanced top utility corridor.
* `2026-12-01`: Created `PARTY ROOM` interior wireframe (`Assets/maps/party_room_wireframe_v1.png`) featuring 2 speakers, 2-way sliding `Party Door`, `PARTY DECOR BANNER`, `STORAGE NOOK`, `LOVE TABLE (Cake, Gift & Props)`, and brown square tables with pink/green backless round sofa stools in a compact layout.
* `2026-12-01`: Added `PARTY ROOM` 10+ guests U-shape banquet variant (`Assets/maps/party_room_u_shape_v1.png`) with 13 brown square tables in a U-shape and 15 outer pink/green backless round sofa stools.
* `2026-12-01`: Drafted `DRY STORAGE ROOM` interior wireframe (`Assets/maps/dry_storage_wireframe_v1.png`) featuring 5 dry-goods racks and a vestibule corridor with `DOOR 1 (KEY)`, `OUTSIDE WINDOW`, and `DOOR 2 (KEY)`.
* `2026-12-02`: Completed full-scale English `KITCHEN` wireframe V2 (`Assets/maps/kitchen_wireframe_v1.png`) matching sketch proportions with `WALK-IN FREEZER`, `MOP SINK`/`PREP NOOK`, 3-bay wash zone, `UTENSIL/TRAY RACK`, `OFFICE` + `BREAKER PANEL` + `PREP/EQUIP COUNTER`, `JACK TABLE`, `SHELF RACK 1–2`, `THAWING CABINET`, 2 `NOODLE STOVE`s, split `RICE/BURGER PREP` & `NOODLE PREP`, `BREADING TABLE`, 4+2 fryers, rice cookers, `PC PASS-THROUGH` to `CP`, and 4 floor drains (`DRAIN 1–4`).
* `2026-12-03`: Refined `KITCHEN` wireframe (`Assets/maps/kitchen_wireframe_v1.png`) with an unblocked South-facing `TO COUNTER` passage, `STAFF ONLY DOOR`, centered `WALK-IN FREEZER` door, `UR SINK`, single confirmed `DRAIN`, enclosed `STAFF ROOM` (hooks + 3 lockers), full-width `BREAKER PANEL` above `OFFICE` (left-side `Pull <->` door) topped by `HAND WASH` + `PREP / EQUIP COUNTER`, and wider spacing across all objects.
* `2026-12-05`: Synthesized GitHub Senior BA frameworks into `.agents/skills/joychick95-ba-suite/SKILL.md` and added full BA documentation suite: `PRD.md`, `FRD.md` (EARS + RTM), `USER_STORIES.md` (`US-001`–`US-038` INVEST + Gherkin AC), `BPMN.md`, and 4 BPMN 2.0 PNG diagrams (`10_bpmn_*.png` – `13_bpmn_*.png`).
* `2026-12-05`: Added GitHub community health & governance files (`CONTRIBUTING.md`, MIT `LICENSE`, `SECURITY.md`) plus chronological project changelog `HISTORY.md` wired into automatic SRS/Memory sync rules.
* `2026-12-07`: Extracted transparent `192×96` 3-pose (`Down`/`Right`/`Up`) sprite strips for all 8 Crew character models (`prototype/assets/sprites/*`), delivered the playable 5-map 2D top-down HTML5 Canvas gameplay prototype (`prototype/gameplay.html`), locked `COUNTER` & `KITCHEN` to Ground Floor (`Floor 1`) in `prototype/index.html` Screen `1C` (only `DINING` selects between `GROUND FLOOR` and `UPPER FLOOR`), designed `Assets/ui/key_mapping_wireframe_v1.png`, and implemented shared rebindable `event.code` Key Mapping (`prototype/assets/keybinds.js`) across `OPTIONS`, gameplay toolbar `[KEYS]`, and Pause menu with conflict auto-swap and `LocalStorage` persistence.
* `2026-12-14`: Added dedicated Python goals & 4-stage roadmap (`PYTHON_ROADMAP.md`) and implemented a playable Python (`pygame 2.6.1`) Stage-`P0` feasibility PoC (`poc_python/`) validating the Menu-to-Shift flow (`COUNTER`/`KITCHEN` locked to Ground Floor), `VT323` Vietnamese rendering, Key Mapping auto-swap, all 5 wireframe maps, Y-Sort across all 8 Crew sprites, AI Crew patrols, and `~2.46 ms/frame` headless smoke performance.
* `2026-12-22`: Switched officially to **Unity `6000.5.9f1` 2D URP** at repository root (`Assets/`, `Packages/`, `ProjectSettings/`), restored `menu_*.jpg` & relocated sprites/icons/`VT323` + generated `.wav` audio/customer sprites into `Assets/Resources/`, removed `poc_python/`, `prototype/`, and `PYTHON_ROADMAP.md`, resolved `OQ-01..04` (`GS`/`HDT`/`CC`/`CP` & 4 parody menu items), and implemented + verified full C# systems (`GridPathfinder2D` A\*, `CustomerAgent`, `TaskQueueManager` + `AICrewBrain`, 14 stations, 4-min Shift + events + `MANAGER` unlock, `AudioManager`, `SaveService` `IndexedDB`, `KeybindManager`, UI screens, `CameraConfinerController`, Editor Setup/Build tools, and `WebGLTemplates/JoyChick95`). Passed `EditMode` (`5/5`) and `PlayMode` (`1/1`) Unity tests, built **Windows (`JoyChick95.exe`)** and **WebGL Brotli (`14.84 MB`)**, verified live in Chromium (`0` console errors, `0` failed requests, `F5` `IndexedDB` persistence, live `WASD`/`E`/`Esc` gameplay), packaged ZIP bundles, and configured `.github/workflows/` (CI, Auto-PR, Release).
