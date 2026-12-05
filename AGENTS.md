# JoyChick 95 — Agent Instructions (`AGENTS.md`)

> Repository-wide instructions for AI coding assistants working on **JoyChick 95**.

## Project Summary

* **Game Concept:** **JoyChick 95** — a **2D Pixel Art Top-Down**, **multi-floor** fried-chicken store operations and job simulation game (`Ground Floor`, `Upper Floor`, and an expandable Phase-2 `MANAGER` zone).
* **Tech Stack:** **Unity 2D (URP / C#)** targeting **WebGL on a Custom Domain** (not limited to itch.io).
* **Author / Solo Dev:** `KaitoDeus` (`https://github.com/KaitoDeus/JoyChick95`).

## Canonical Public Documents

* [`SRS.md`](./SRS.md) — Canonical Software Requirements Specification (English): 3 Crew departments, 14 fixed `StationCode`s, 3 `DailyDutyType`s, functional/non-functional requirements, Mermaid diagrams, and MVP vs Phase-2 matrix.
* [`DESIGN.md`](./DESIGN.md) — Visual & UI Design System: `60–30–10` dusk storefront palette, department color tokens, `VT323` typography rules, and pixel component specs.
* [`MEMORY.md`](./MEMORY.md) — Shared public project state, confirmed decisions, open questions, and milestone log.
* [`HISTORY.md`](./HISTORY.md) — Reverse-chronological project history & changelog synced with commits and deliverables.
* [`CONTRIBUTING.md`](./CONTRIBUTING.md) · [`LICENSE`](./LICENSE) · [`SECURITY.md`](./SECURITY.md) — Contributor guidelines, MIT license (`VT323` SIL OFL 1.1), and WebGL/repo security policy.
* [`prototype/index.html`](./prototype/index.html) — Interactive bilingual (`VI`/`EN`) pixel-art menu prototype.
* `.agents/rules/` & `.agents/skills/` — Modular project rules and procedural skills (`joychick95-ui-design`, `joychick95-srs-sync`, `joychick95-map-pixelart`, `joychick95-unity-architecture`, `joychick95-webgl-deploy`).

## Mandatory Guardrails

1. **Copyright-Safe Parody Identity:** Never use real-world fast-food brand names, proprietary dish names, external street addresses, or original logos inside UI text, sprites, code identifiers, or repository documentation. Always use **JoyChick 95**, the **Baby Chick Chef** mascot, and the brick-red **`95`** house-number plaque.
2. **Anti-Fabrication Rule:** Never invent unconfirmed gameplay mechanics for internal shorthand codes (`GS`, `HDT`, or detailed `CC`/`CP` rules). Keep unconfirmed codes verbatim and confirm with the user before implementing rules for them.
3. **Repository Hygiene:** Never expose machine-local paths or commit git-ignored private working notes.
4. **SRS, Memory & History Synchronization:** After completing any substantive task (domain decision, UI flow change, wireframe layout, BA deliverable, Unity C# system, or WebGL config), update [`SRS.md`](./SRS.md) (including `Last Updated` and Section 9 Changelog), [`MEMORY.md`](./MEMORY.md), and [`HISTORY.md`](./HISTORY.md).
5. **Solo Dev Workflow & Scope Protection:** Follow the staged pipeline (`Operations & SRS → Prototype & Wireframes → Unity 2D C# → WebGL Custom Domain`), explain Unity/WebGL terms clearly, and keep `MVP` (Months 1–3) focused on the 3 Crew departments while isolating `MANAGER`, `DailyDuty`, and Phase-2 events for Months 4–6.
6. **Unity 2D & WebGL Technical Standards:**
   * **Pixel Art:** `URP 2D Pixel Perfect Camera` (`PPU = 16` or `32`), `Filter Mode = Point`, `Compression = None`, `Transparency Sort Mode = Custom Axis (0, 1, 0)` (Y-Sort), CSS `image-rendering: pixelated`, and `#211314` / `#FFF6E5` instead of pure `#000000` / `#FFFFFF`.
   * **Multi-Floor Scene:** Simulate `Ground Floor`, `Upper Floor`, and the reserved `MANAGER` zone concurrently inside a single Unity Scene (`Cinemachine Confiner` per floor), with corridors and stairs at least **2 tiles** wide.
   * **C# Architecture:** Use `IInteractable`, `StationBase`, `StaffAgent`, `Department`, `StationCode`, `DailyDutyType`, `ScriptableObject`, and `TaskQueueManager` (`isClaimed = true`).
   * **WebGL Custom Domain:** Keep initial build size **≤ 35–40 MB**, embed Vietnamese `VT323` glyphs in `TextMeshPro`, gate audio behind the first click, verify `IndexedDB` persistence across `F5` reloads, and configure **Brotli (`.br`)** (`Content-Encoding: br`, `application/wasm`) or *Decompression Fallback*.
