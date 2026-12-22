# JoyChick 95

> **2D Pixel Art Top-Down Multi-Floor Store Operations Simulation** built with **Unity `6000.5.9f1` (Universal 2D URP / C#)** targeting **WebGL Custom Domain (Brotli `.br`)** and **Windows Desktop**.

## Project Structure

* `Assets/Scripts/Runtime/` — Modular C# systems (`GameManager`, `GridPathfinder2D` A\*, `TaskQueueManager` AI Crew, `CustomerAgent`, 14 `StationBase` stations, `AudioManager`, `SaveService` IndexedDB, `KeybindManager`, `MenuFlowController`, `InGameHUD`).
* `Assets/Editor/` — Automated Unity setup (`JoyChick95SetupTool`) & CLI builds (`JoyChick95BuildTool` for Windows & WebGL Brotli).
* `Assets/Tests/` — `EditMode` and `PlayMode` NUnit verification suites.
* `Assets/Resources/` — Pixel sprites, icons, `VT323-Regular.ttf`, restored UI artwork, and retro `.wav` audio clips.
* `Assets/WebGLTemplates/JoyChick95/` — Pixel-crisp `16:9` WebGL custom domain HTML shell.

## Quick Start in Unity `6000.5.9f1`

1. Open the cloned `JoyChick95` repository folder in **Unity Hub** (`6000.5.9f1`, ensuring a Personal/Plus/Pro Unity license is activated).
2. In the Unity menu bar, run **`JoyChick95 → 1. Run Full Project Setup`** to configure URP 2D Y-Sort, import sprites/TMP `VT323` Vietnamese fonts, and generate `Assets/Scenes/MainStoreScene.unity`.
3. Press **Play** or run **`JoyChick95 → 2. Build Windows (.exe)`** / **`JoyChick95 → 3. Build WebGL (Brotli .br)`**.

## Canonical Specifications

[`SRS.md`](./SRS.md) · [`PRD.md`](./PRD.md) · [`FRD.md`](./FRD.md) · [`USER_STORIES.md`](./USER_STORIES.md) · [`BPMN.md`](./BPMN.md) · [`DESIGN.md`](./DESIGN.md) · [`MEMORY.md`](./MEMORY.md) · [`HISTORY.md`](./HISTORY.md)

