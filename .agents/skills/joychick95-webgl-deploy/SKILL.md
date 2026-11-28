---
name: joychick95-webgl-deploy
description: >-
  Configure, optimize, test, and deploy JoyChick 95 Unity WebGL builds to a
  custom domain. Use when setting up VT323 TextMeshPro Vietnamese fonts, browser
  Autoplay audio gates, IndexedDB persistence, Brotli (.br) compression headers,
  or custom WebGL HTML templates.
---

# JoyChick 95 — WebGL Build, Optimization & Custom Domain Deploy

Use this skill for monthly WebGL smoke builds and final custom-domain deployment.

## Steps

1. **Pixel-Crisp Custom WebGL Template:**
   * Lock a clean `16:9` viewport and apply `image-rendering: pixelated; image-rendering: crisp-edges;` to `<canvas>`.
   * Replace the default Unity spinner with **JoyChick 95** branding matching [`DESIGN.md`](../../../DESIGN.md).
2. **Vietnamese Typography & Browser Compliance:**
   * Build the `TextMeshPro` Font Asset from [`prototype/assets/VT323-Regular.ttf`](../../../prototype/assets/VT323-Regular.ttf) with the complete Vietnamese Unicode character set (`font-weight: 400`).
   * Gate all `AudioSource` BGM playback behind the player's first click (`START SHIFT` / menu interaction) to comply with browser Autoplay policies.
   * Use `.ogg`/`.mp3` audio compression and verify total initial WebGL payload stays **≤ 35–40 MB**.
3. **Persistence (`IndexedDB`):**
   * Verify `PlayerPrefs` / JSON save files in `Application.persistentDataPath` survive browser `F5` reloads in `IndexedDB`.
   * Handle the WebGL `QUIT` action cleanly (transition to a safe quit screen with a return button instead of attempting to close the browser tab).
4. **Compression & Hosting Headers:**
   * Enable **Brotli (`.br`)** in `Player Settings > Publishing Settings` and check `Managed Stripping Level`.
   * On the custom domain host (Cloudflare Pages, Vercel, Netlify, Nginx, or Apache), serve `.br` assets with `Content-Encoding: br` and `.wasm` with `application/wasm` (or enable **Decompression Fallback** if custom server headers cannot be configured).

## Verification

* Run `Build & Run (WebGL)` in Chrome/Edge, reload with `F5` to confirm `IndexedDB` save retention, inspect DevTools Network tab for `200 OK` + `Content-Encoding: br` / `application/wasm`, and verify zero missing-glyph boxes (`□□□`) on Vietnamese text.
