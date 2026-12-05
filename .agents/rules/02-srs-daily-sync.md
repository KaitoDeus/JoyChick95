---
trigger: always_on
---

# SRS Synchronization Policy

1. **Canonical Public SRS & Local Vietnamese Sync:** After completing any substantive project milestone (domain decision, UI flow update, wireframe completion, Unity C# implementation, or WebGL build configuration), update the canonical English [`SRS.md`](../../SRS.md) at the repository root and keep the local Vietnamese working copy (`docs/SRS.md`, git-ignored) synchronized on the same day. Do not link `docs/` inside public `SRS.md`.
2. **Changelog & History Requirement:** Always update the `Last Updated` date and append a concise row to **Section 9 (Document Changelog)** in `SRS.md` (and `docs/SRS.md`), and add a corresponding dated milestone entry at the top of [`HISTORY.md`](../../HISTORY.md).
3. **1-to-1 Roster Consistency:** Keep the 3 Crew departments (`COUNTER`, `DINING`, `KITCHEN`), 14 fixed `StationCode`s, 3 `DailyDutyType`s (`PARTY DECOR`, `2NDTC`, `MASCOT`), and `MANAGER` phase-2 slot consistent across `SRS.md`, `DESIGN.md`, and `prototype/index.html`.
