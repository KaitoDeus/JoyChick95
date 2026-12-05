# Contributing to JoyChick 95

Thank you for your interest in contributing to **JoyChick 95** — an independent **2D 16-bit Pixel Art Top-Down**, **multi-floor** fried-chicken store operations simulation built with **Unity 2D (URP / C#)** targeting **WebGL on a Custom Domain**.

Please review our canonical project specifications and mandatory guardrails before opening an issue or pull request.

---

## 1. Repository Map & Required Reading

| Document | Purpose |
| :--- | :--- |
| [`AGENTS.md`](./AGENTS.md) | Repository-wide engineering & AI coding guardrails |
| [`SRS.md`](./SRS.md) | Canonical Software Requirements Specification & `StationCode` roster |
| [`PRD.md`](./PRD.md) | Product vision, personas, KPIs, scope phasing & open questions (`OQ-01..04`) |
| [`FRD.md`](./FRD.md) | Detailed EARS functional rules, Business Rules (`BR-01..12`) & Traceability Matrix |
| [`USER_STORIES.md`](./USER_STORIES.md) | Agile backlog (`US-001`–`US-038`) with INVEST & Gherkin acceptance criteria |
| [`BPMN.md`](./BPMN.md) | BPMN 2.0 swimlane process specifications & diagrams (`assets/diagrams/en/`) |
| [`DESIGN.md`](./DESIGN.md) | `60–30–10` dusk palette, `VT323` typography rules & Crew character sheets |
| [`MEMORY.md`](./MEMORY.md) | Shared milestone log & confirmed architectural decisions |
| [`SECURITY.md`](./SECURITY.md) | Private vulnerability reporting & WebGL hosting security scope |

---

## 2. Mandatory Guardrails (Strictly Enforced)

1. **Copyright-Safe Parody Identity (Zero Tolerance):**
   * **JoyChick 95** is strictly an original fictional parody.
   * **Never** commit real-world F&B brand names, trademarked dish titles, original corporate logos, or external street addresses inside UI strings, pixel sprites, C# identifiers, comments, or documentation.
   * Always use **`JoyChick 95`**, the **Baby Chick Chef** mascot, brick-red **`95`** plaque, and generic/parody menu names.
2. **Anti-Fabrication Rule for Open Items:**
   * Do **not** guess or invent gameplay logic for unconfirmed shorthand codes or open items tracked in `SRS.md` Section 8 & `PRD.md` (`GS`, `HDT`, detailed `CC`/`CP` rules, locked `LAB`, exact `F-S-C` point weights). Open a Discussion or confirm directly with the maintainer first.
3. **Repository Hygiene:**
   * Never expose local machine paths or commit git-ignored private working directories (`docs/`, `memory/`, `GEMINI.md`, Unity `Library/`, `Temp/`, `Build/`).
   * Never embed proprietary tools' credentials or unvetted binary artifacts.
4. **Documentation Synchronization:**
   * Any substantive change to stations, floorplan wireframes, UI flows, C# systems, or WebGL configuration **must** update [`SRS.md`](./SRS.md) (`Last Updated` + Section 9 Changelog) and [`MEMORY.md`](./MEMORY.md) in the same PR.

---

## 3. Technical Standards Checklist

### 3.1. Pixel Art, Wireframes & UI (`DESIGN.md`)
* **Textures:** `Filter Mode = Point (no filter)`, `Compression = None`, uniform `Pixels Per Unit (PPU)` (`16` or `32`), **URP 2D Pixel Perfect Camera**, and CSS `image-rendering: pixelated;`.
* **Color Palette:** Substitute `#211314` (Espresso Ink) for `#000000` and `#FFF6E5` (Warm Cream) for `#FFFFFF`. Follow department borders (`COUNTER`: `#C93B2B`, `DINING`: `#F2A93B`, `KITCHEN`: `#47A89A`, `MANAGER`: `#6A5E60`).
* **Typography (`VT323`):** Use `prototype/assets/VT323-Regular.ttf` at **`font-weight: 400`** (no faux bold, preserving Vietnamese diacritics).
* **Rendering & Floors:** `Transparency Sort Mode = Custom Axis (0, 1, 0)` (Y-Sort), minimum **2-tile** corridors/stairs, concurrent single-scene multi-floor simulation via `Cinemachine Confiner`.

### 3.2. Unity C# & WebGL Pipeline
* Keep `MVP` (Months 1–3) cleanly isolated from `Phase 2` (`MANAGER`, `DailyDuty`, `PARTY ROOM`, HCMC Events) using `Department`, `StationCode`, `DailyDutyType`, `IInteractable`, `StationBase`, and `TaskQueueManager` (`isClaimed = true`).
* **WebGL Budgets:** Keep initial compressed download **≤ 35–40 MB** (`.ogg`/`.mp3` audio, stripped packages), configure **Brotli (`.br`)** headers (`Content-Encoding: br`, `application/wasm`) or *Decompression Fallback*, gate `AudioContext` playback behind user click (`START SHIFT`), and persist save data in **`IndexedDB`** (`F5`-safe).

---

## 4. Submitting Changes & Commit Convention

1. Fork or branch from `main` (keep branches focused on a single feature, asset set, or documentation sync).
2. Follow **Conventional Commits**:
   * `feat(gameplay): ...` — new Unity C# system, station, or UI screen
   * `art(maps|characters): ...` — sprites, tilemaps, or turnaround updates
   * `docs(srs|ba|maps): ...` — specification, BA docs (`PRD`/`FRD`/`USER_STORIES`/`BPMN`), or wireframe changes
   * `fix(webgl|ui): ...` — bug fixes or browser compatibility improvements
3. Before opening a Pull Request, verify:
   * [`prototype/index.html`](./prototype/index.html) loads cleanly with zero console errors (if UI touched).
   * Generated diagrams/maps render cleanly with zero overlapping text.
   * No restricted external brand strings or local paths exist in changed files.

---

## 5. Licensing & Third-Party Notices

* Code and project documentation contributions are licensed under the [**MIT License**](./LICENSE).
* Third-party UI font `prototype/assets/VT323-Regular.ttf` is distributed under the **SIL Open Font License (OFL) v1.1**.
