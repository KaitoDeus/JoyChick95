---
name: joychick95-map-pixelart
description: >-
  Design multi-floor grid wireframes (Ground Floor and Upper Floor) and 16-bit
  Pixel Art tilesets/sprites for JoyChick 95. Use when sketching store layouts
  in Excalidraw/LDtk/Tiled/Unity Tilemap, assigning department color zones, or
  configuring pixel sprites and Y-Sort layers.
---

# JoyChick 95 — Multi-Floor Map Wireframe & Pixel Art

Use this skill when designing store floorplans, tilemaps, or pixel art assets. Always pair with [`DESIGN.md`](../../../DESIGN.md).

## Steps

1. **Multi-Floor Scene Layout (Single-Scene Strategy):**
   * Place **Ground Floor**, **Upper Floor**, and the reserved **`MANAGER`** zone inside one Unity Scene separated by spatial offset (e.g., `100` units) with `Cinemachine Confiner` bounds per floor.
   * Ensure all customer/staff walkways and staircases are at least **2 tiles** wide to prevent AI Crew pathfinding deadlocks.
2. **1-to-1 Station & Zone Color Coding:**
   * Assign every workstation from the 14 fixed `StationCode`s onto the grid (`COUNTER`: `#C93B2B`, `DINING`: `#F2A93B`, `KITCHEN`: `#47A89A`, `MANAGER` slot: `#6A5E60`).
   * Connect `Ground Floor` and `Upper Floor` with **Stairs** (player/AI traversal) and a **Dumbwaiter** (food tray lift between Kitchen/Pass-counter and Upper Dining).
   * Design Kitchen flow strictly **one-way** (Cold Storage `FIFO` → Prep/Breading → Pressure Fryer → Holding Cabinet → Pass/Packing).
3. **Pixel Art & Layering Rules:**
   * Follow the `60–30–10` palette in [`DESIGN.md`](../../../DESIGN.md); never use `#000000` or `#FFFFFF` (use `#211314` ink and `#FFF6E5` cream).
   * Draw character sprites in 3 directions (`Down`, `Up`, `Right`; mirror `Left` via `SpriteRenderer.flipX`).
   * Organize tilemap layers cleanly: `Floor` → `Wall & Base Furniture` → `Y-Sorted Entities` → `Upper Props & Overhead` → `Lighting & FX` → `World-Space UI`.
   * Set Unity Texture import settings to `Filter Mode = Point`, `Compression = None`, and uniform `PPU` (`16` or `32`).

## Verification

* Confirm every `StationCode` in [`SRS.md`](../../../SRS.md) Table 2.2A has a mapped tile/zone on `Ground Floor` or `Upper Floor`.
* Confirm sprite rendering preserves sharp pixel edges with Y-Sort occlusion (`Custom Axis (0, 1, 0)`).
