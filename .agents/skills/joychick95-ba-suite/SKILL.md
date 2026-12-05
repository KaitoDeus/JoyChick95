---
name: joychick95-ba-suite
description: >-
  Senior Business Analyst workflow for JoyChick 95 synthesizing open-source GitHub BA
  skills: BABOK + EARS functional syntax (gmdaos/business-requirements-analyst),
  Product framing & PRD delivery (product-on-purpose/pm-skills, github/awesome-copilot),
  INVEST User Stories + Gherkin Given/When/Then AC (phucnt-bazone-vietnam/ba-zone-user-story-ac-writer
  & use-case-writer, SoftwareOneHN/ba-kit, devfolorunso/business-analyst-agent-skill),
  and BPMN 2.0 swimlane/gateway/boundary-event verification (claude-bpmn-skill, okhp3-mermaid-bpmn).
---

# JoyChick 95 — Senior Business Analyst Suite

Use this synthesized framework whenever authoring, auditing, or extending product, process, and functional backlog artifacts (`PRD.md`, `FRD.md`, `USER_STORIES.md`, `BPMN.md`, and BPMN 2.0 diagrams).

## Synthesized Methodology Stack (From Open-Source GitHub BA Skills)

| Source Pattern / Reference Archetype | Applied Standard in JoyChick 95 | Output Artifact |
| :--- | :--- | :--- |
| **`pm-skills` (`deliver-prd`) & `awesome-copilot` (`prd`)** | Problem framing, user personas, measurable KPIs, explicit non-goals, hypothesis log, and phased release gates (`MVP` vs `Phase 2`). | `PRD.md` |
| **`business-requirements-analyst` (BABOK + EARS)** | Classify every functional rule using EARS patterns (`UBIQUITOUS`, `EVENT-DRIVEN`, `STATE-DRIVEN`, `UNWANTED`, `OPTIONAL`) paired with an end-to-end Requirements Traceability Matrix (`RTM`). | `FRD.md` |
| **`ba-zone-user-story-ac-writer` & `use-case-writer`** | Decompose features into **INVEST**-compliant User Stories (`As a... I want... So that...`) with Fibonacci sizing and testable **Gherkin** (`Given / When / Then`) scenarios covering Happy Path, Edge Cases, and Error Handling. | `USER_STORIES.md` |
| **`business-analyst-agent-skill` & `ba-kit`** | Separate **Facts** vs **Assumptions** vs **Open Questions** (`RAID` register) and bind specs directly to UI prototypes, wireframes, and engineering data contracts (`ScriptableObject`, `StaffAgent`, `OrderTicket`). | `PRD.md`, `FRD.md` |
| **`claude-bpmn-skill` & `okhp3-mermaid-bpmn`** | Model As-Is/To-Be operations with strict BPMN 2.0 Pools, Department Swimlanes, paired `XOR`/`AND` Gateways (explicit default flows), Boundary Events (`Timer`/`Error`/`Message`), and deadlock/token verification. | `BPMN.md` + `assets/diagrams/en/10..13_bpmn_*.png` |

## EARS Requirement Patterns (Mandatory in `FRD.md`)

1. **`[UBIQUITOUS]`**: `The <system> shall <response>.`
2. **`[EVENT-DRIVEN]`**: `WHEN <trigger>, the <system> shall <response>.`
3. **`[STATE-DRIVEN]`**: `WHILE <state/condition>, the <system> shall <response>.`
4. **`[UNWANTED]`**: `IF <fault/violation>, THEN the <system> shall <mitigation>.`
5. **`[OPTIONAL]`**: `WHERE <Phase 2 / DailyDuty toggle is enabled>, the <system> shall <behavior>.`

## Mandatory Project Guardrails

1. **Zero Fabrication on Pending Domain Codes:** Never invent gameplay mechanics or expansions for `GS`, `HDT`, unconfirmed `CC`/`CP` rules, or unconfirmed `F-S-C` point weights. Flag affected specs with `[OPEN-QUESTION]` referencing `SRS.md` Section 8.
2. **Copyright-Safe Parody Identity:** Use only `JoyChick 95`, `Baby Chick Chef`, badge `95`, and generic/parody F&B names across all public artifacts. Never reference external brand names, proprietary dish names, real street addresses, or local file paths (`docs/`, `GEMINI.md`, machine drives).
3. **1-to-1 Alignment with Canonical Spatial & Visual Assets:** Keep every station, door, room, prop, and color code synchronized across `SRS.md`, `DESIGN.md`, `prototype/index.html`, and all 6 map wireframes under `assets/maps/`.
4. **Diagram Consistency:** Export visual BPMN 2.0 diagrams as color-coded `.png` files under `assets/diagrams/en/` using the StarUML/BPMN palette (`#211314`, `#C93B2B`, `#F2A93B`, `#47A89A`, `#6A5E60`) and clean lane geometry.

## Quality Self-Check Gate (Run Before Finalizing Any BA Artifact)

- Every `PRD` goal maps cleanly to `FRD` (`EARS`) rules, `USER_STORIES` (`INVEST`), and `BPMN` tasks inside the `RTM`.
- Every `AND` / `XOR` split gateway pairs with a clean merge or terminal end event (no orphan tokens or deadlocks).
- Every `User Story` contains at least one Happy Path + one Alternate/Unwanted `Given/When/Then` scenario.
- Zero tracked public files contain links to `docs/` or restricted external brand terms.
