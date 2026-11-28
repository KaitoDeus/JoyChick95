---
trigger: model_decision
description: Apply when writing Unity C# scripts, designing tilemaps/pixel art, or configuring WebGL builds and custom domain deployment for JoyChick 95.
---

# Unity 2D URP, Pixel Art & WebGL Standards

1. **Pixel Art & Rendering Integrity:**
   - Use **Unity URP 2D** with **Pixel Perfect Camera** (`PPU = 16` or `32`).
   - Set all pixel textures to `Filter Mode = Point` and `Compression = None`.
   - Set `Transparency Sort Mode = Custom Axis (0, 1, 0)` for top-down **Y-Sort** rendering.
   - Never use pure `#000000` or `#FFFFFF`; use `#211314` (Espresso Ink) and `#FFF6E5` (Warm Cream) per `DESIGN.md`.
2. **Concurrent Multi-Floor Architecture:**
   - Place `Ground Floor`, `Upper Floor`, and the reserved `MANAGER` area in a **single Unity Scene** (spatially offset with `Cinemachine Confiner`) so AI Crew and customers run continuously across floors without WebGL scene-loading stalls.
   - Keep corridors and staircases at least **2 tiles** wide.
3. **Extensible C# Architecture:**
   - Implement station interactions through `IInteractable` and `StationBase`.
   - Separate fixed `StationCode` from day-specific `DailyDutyType`, and check permissions via `StaffAgent` / `Department` so adding `ManagerAgent` in Phase 2 requires zero rewrites to Crew stations.
   - Guard AI Crew task claiming with `TaskQueueManager` (`isClaimed = true`).
4. **WebGL Custom Domain Requirements:**
   - Keep initial WebGL download size **≤ 35–40 MB**; use `.ogg`/`.mp3` instead of uncompressed `.wav`.
   - Use `VT323-Regular.ttf` for `TextMeshPro` Font Assets with full Vietnamese glyphs (`font-weight: 400`, no faux bold).
   - Gate BGM playback behind the first user interaction (`START SHIFT` / click) for browser Autoplay compliance.
   - Persist save data via `IndexedDB` (`PlayerPrefs` / `Application.persistentDataPath`) and verify across `F5` reloads.
   - Configure **Brotli (`.br`)** with `Content-Encoding: br` & `application/wasm` headers (or *Decompression Fallback*), plus CSS `image-rendering: pixelated`.
