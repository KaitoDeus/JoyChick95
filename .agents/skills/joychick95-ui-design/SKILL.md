---
name: joychick95-ui-design
description: >-
  Design system, 16-bit Pixel Art color palette, VT323 typography, and locked
  Main Menu UI flow specification for JoyChick 95. Use when designing,
  reviewing, or implementing UI screens, Unity Canvas/TextMeshPro styling,
  storefront pixel art, or interior department color coding in the JoyChick 95 project.
---

# JoyChick 95 — UI & Visual Design Skill

Use this skill whenever building or modifying UI screens, Pixel Art assets, Unity scenes, or WebGL interfaces for **JoyChick 95**.

## Core Rules (Mandatory)
1. **Copyright-Safe Parody Identity:** Never expose real-world fast-food brand names, proprietary dish names, or original logos inside UI text, sprites, or shipped assets. Always use **JoyChick 95** branding, the **Baby Chick Chef** mascot, and the brick-red **`95`** house-number plaque.
2. **Pixel Art Integrity:** Preserve crisp pixel edges (`Filter Mode = Point`, `Compression = None`, `URP 2D Pixel Perfect Camera`, CSS `image-rendering: pixelated`). Never use pure black `#000000` or pure white `#FFFFFF`—use `#211314` (ink) and `#FFF6E5` (warm cream).
3. **Official UI Font (`VT323`):** Use `VT323` (`prototype/assets/VT323-Regular.ttf`, SIL OFL, full Vietnamese diacritics support). Keep weight at `400` (no faux bold) and size >= `17px` on web (`18–26px` for body/buttons/headers) so Vietnamese accents remain sharp.
4. **No Invented Store Lore:** Keep internal codes (`GS`, `HDT`, `CC`, `CP`) faithful to user-confirmed operational notes without fabricating unconfirmed mechanics.

## Reference Documents
* **[DESIGN.md](../../../DESIGN.md)** — Master visual design spec (English): 60–30–10 palette, hex tokens, typography scale, component styling, logo/mascot rules, and department color coding.
* **[references/menu-flow.md](./references/menu-flow.md)** — Complete interactive Menu & Sub-screen flow (`Main Menu`, `PLAY` 2-step Dept/Station selection, `OPTION`, `CREDITS`, `QUIT`), bilingual `VI/EN` strings, and WebGL notes.

## Quick File Map
* **Interactive Prototype:** `prototype/index.html`
* **Approved Mockups:** `prototype/assets/menu_main.jpg`, `menu_play.jpg`, `menu_option.jpg`, `menu_credits.jpg`, `menu_quit.jpg`
* **Font Asset:** `prototype/assets/VT323-Regular.ttf`
