---
name: joychick95-unity-architecture
description: >-
  Implement Unity 2D URP C# gameplay systems for JoyChick 95, including
  IInteractable stations, StaffAgent/ManagerAgent permissions, TaskQueueManager,
  NavMeshPlus 2D AI Crew, Pressure Fryer FSM, and Holding Time Waste tracking.
  Use when writing or refactoring Unity C# scripts.
---

# JoyChick 95 — Unity 2D URP & C# Gameplay Architecture

Use this skill when building or modifying Unity C# scripts, Prefabs, or ScriptableObjects for **JoyChick 95**.

## Steps

1. **Core Enums & Extensible Permissions:**
   * Define `Department` (`Counter`, `Dining`, `Kitchen`, `Management`), `StationCode` (14 fixed stations), and `DailyDutyType` (`None`, `TRANG_TRI_TIEC`, `SECOND_TC`, `MASCOT`).
   * Model `StaffAgent` with `assignedDept`, `primaryStation`, `optionalDailyDuty`, and `allowedDepts` so `ManagerAgent` (Phase 2) inherits `StaffAgent` without changing existing station scripts.
2. **Station Interaction & Data-Driven Items:**
   * Implement all interactive workstations via `IInteractable` (`CanInteract(StaffAgent)`, `Interact(StaffAgent)`) and base class `StationBase`.
   * Store menu items, fry timers, and equipment specs as `ScriptableObject` assets instead of hardcoding values.
3. **Kitchen State Machines & Quality Rules:**
   * **Pressure Fryer FSM:** `Empty` → `Prepping/Breading` → `Frying (9–11s)` → `Ready` → `Burnt`, plus periodic oil-filtering triggers.
   * **Holding Cabinet & Waste:** Track `Holding Time` countdown (60s game-time = 60m real-time); expired batches transition to `Waste` and must be discarded to protect the **`F`** (`Food`) score.
4. **Crew AI & Multi-Floor Dispatch:**
   * Use `NavMeshPlus` (or grid A*) for 2D top-down obstacle avoidance.
   * Route orders through `TaskQueueManager` matching `Department`/`StationCode` and lock claimed tasks (`isClaimed = true`) so multiple AI Crew never target the same task.
   * Keep `Rigidbody2D` with `Gravity Scale = 0` for 4-directional movement.

## Verification

* Verify `Manager` permissions can be granted via `allowedDepts` without editing any `StationBase` subclass.
* Confirm [`SRS.md`](../../../SRS.md) (and local `docs/SRS.md` when present) is updated if any new `StationCode`, `ScriptableObject` schema, or state transition is introduced.
