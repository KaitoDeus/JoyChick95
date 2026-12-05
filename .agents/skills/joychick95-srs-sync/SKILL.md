---
name: joychick95-srs-sync
description: >-
  Synchronize JoyChick 95 canonical English SRS (SRS.md), local Vietnamese SRS
  (docs/SRS.md when present), DESIGN.md, and prototype/index.html after any
  domain, UI, wireframe, or code change. Use whenever completing a milestone,
  clarifying station codes (CC/CP/GS/HDT), or reviewing copyright and scope
  consistency.
---

# JoyChick 95 — SRS & Domain Sync

Use this workflow after any project decision or implementation task to keep public and local documentation accurate and synchronized.

## Steps

1. **Audit Domain & Station Consistency:**
   * Verify the 3 Crew departments (`COUNTER`, `DINING`, `KITCHEN`), 14 fixed `StationCode`s, 3 `DailyDutyType`s (`PARTY DECOR`, `2NDTC`, `MASCOT`), and locked `MANAGER` slot match across [`SRS.md`](../../../SRS.md), [`DESIGN.md`](../../../DESIGN.md), and [`prototype/index.html`](../../../prototype/index.html).
   * Keep unconfirmed abbreviations (`GS`, `HDT`, detailed `CC`/`CP` gameplay mechanics) flagged in **Section 8 (Open Questions)** unless explicitly confirmed by the user.
2. **Enforce Copyright & Repo Privacy:**
   * Confirm zero real-world brand names, proprietary dish names, external addresses, private `docs/` links, or local machine paths appear in public files (`SRS.md`, `DESIGN.md`, `.agents/`).
3. **Update Public English `SRS.md`, `HISTORY.md` & Local Vietnamese Copy:**
   * Update canonical English [`SRS.md`](../../../SRS.md) at the repository root and mirror the semantic update to local `docs/SRS.md` (git-ignored) when present.
   * Update `Last Updated` at the top, append a row to **Section 9 (Document Changelog)**, and prepend the dated milestone summary to [`HISTORY.md`](../../../HISTORY.md).
4. **Sync Visual Spec if UI/Colors Changed:**
   * Mirror any palette, typography (`VT323`), or component changes in [`DESIGN.md`](../../../DESIGN.md).

## Verification

* Run a repository text scan across tracked Markdown/HTML files to ensure zero restricted brand terms or local file paths were introduced.
