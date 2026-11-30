# JoyChick 95 — Visual & UI Design System (`DESIGN.md`)

> Official visual design specification, 16-bit Pixel Art color palette, `VT323` typography rules, and UI component standards for **JoyChick 95** (2D Pixel Art Top-Down Multi-Floor Store Simulation — Unity 2D URP → WebGL).

---

## 1. Brand Identity & Copyright-Safe Parody Direction

* **Official Game Title:** **`JoyChick 95`**
* **Official Mascot:** **Baby Chick Chef** — a round, chubby yellow baby chick with cheerful curved eyes (`^ ^`), rosy cheeks, a small orange beak, and a red comb peeking out beneath a white chef hat, framed inside a circular espresso-and-gold badge.
* **Official Signboard Logo:** Dark espresso signboard (`#2A1D1B`) with a honey-gold border (`#F2A93B`), warm-cream **`JoyChick`** lettering (`#FFF6E5`) with a warm gold drop shadow, paired with a brick-red house-number badge (`#C93B2B`) reading **`95`** on the right.
* **Main Menu Reference Artwork ([`prototype/assets/menu_main.jpg`](./prototype/assets/menu_main.jpg)):**
  * Multi-story corner townhouse storefront at dusk (layered tiled roof, charcoal-gray exterior walls, brick-red corrugated fascia, warm yellow-lit storefront windows, mint-teal `OPEN` neon sign, foliage on the right, and brick-tiled sidewalk).
  * The upper-left billboard shows only an **unbranded fried-chicken bucket illustration** (no real-world brand text, no proprietary logos, and no street crowd obscuring the UI buttons).

---

## 2. Official Color Palette (`60 – 30 – 10` Rule)

### 2.1. Core Architecture, Background & UI Tokens

| Role | Color Name | Hex Token | Share / Usage |
| :--- | :--- | :---: | :--- |
| **Deep Background / Modal Frame** | Dark Espresso | `#2A1D1B` | Modal panels, logo signboard fill, dark UI surfaces |
| **Card / Sub-panel Surface** | Roasted Wood / Sub-card | `#221615` / `#3B2622` | Settings groups (`OPTION`), department & station cards |
| **Storefront Walls** | Charcoal / Stone Gray | `#383539` / `#4A4648` | Ground & upper floor exterior walls (`60%` restful base) |
| **Dusk Sky** | Twilight Plum Gradient | `#2B2632` → `#3E3540` | Evening sky behind the storefront roofline |
| **Primary Parody Accent** | Brick Red / Deep Crimson | `#C93B2B` / `#8E2220` | `95` house-number badge, corrugated fascia, `QUIT` header, `COUNTER` border |
| **Roof Tiles** | Terracotta Roof Brown | `#7A322B` | Multi-layered upper roof tiles |
| **Action Highlight** | Honey Gold / Amber Shadow | `#F2A93B` / `#C97B22` | Primary buttons (`PLAY`, `SAVE`, `START SHIFT`), modal inner border, active selection |
| **Window Illumination** | Warm Lamp Gold | `#F5C45E` | Interior warm light glowing through glass windows |
| **Light Text & Highlights** | Warm Butter Cream / Soft Cream | `#FFF6E5` / `#E6D2B5` | Primary & secondary UI text *(never use pure `#FFFFFF`)* |
| **Secondary Balance Accent (`10%`)** | Soft Mint Teal | `#47A89A` | `OPEN` neon sign, active `ON` toggles, language switcher, `KITCHEN` border |
| **Darkest Pixel Ink** | Espresso Ink | `#211314` | Sprite outlines, UI borders, pixel drop shadows *(never use pure `#000000`)* |

### 2.2. Department & Expansion Slot Color Coding

| Department | Accent Border / Badge | Usage in UI & Multi-Floor Wireframes |
| :--- | :---: | :--- |
| **`COUNTER`** | `#C93B2B` *(Brick Red)* + `#F2A93B` | Front-of-house ordering, cashiers, drinks, and take-home packing |
| **`DINING`** | `#F2A93B` *(Honey Gold)* | `Ground Floor` and `Upper Floor` guest seating & clearing *(note: dining sofa benches, backless stools, and the 3 long 4p sofa-booth sets along the bottom wall of both floors use Brick Red `#C93B2B`; the 2 chairs at the bottom-left round table on `Upper Floor` use Leaf Green `#4D9E63` / `#2E6B40`; all other dining chairs use Wood-Gold `#D49A45` / `#9B6218`)* |
| **`KITCHEN`** | `#47A89A` *(Mint Teal)* | One-way cooking stations (high contrast against golden fried chicken) |
| **`MANAGER`** *(In Development)* | `#262123` / `#6A5E60` *(Locked Slate)* | Locked state on the `PLAY` department selector; reserved slot on floorplan |

### 2.3. Crew Character Models & Silhouettes (3 MVP Departments)

Each Crew department is designed with a **distinct top-down headgear silhouette** and department-accented apron so players can identify staff roles at a glance at `16×16` or `32×32` sprite scale (`Down`, `Up`, `Right`, with `Left` mirrored via `SpriteRenderer.flipX`):

| Department | Headgear Silhouette | Uniform & Apron | Signature Prop / Sheet |
| :--- | :--- | :--- | :--- |
| **`COUNTER`** *(Male & Female)* | Full-coverage black service cap + black mesh hairnet (`#211314` / `#2A1D1B` / `#383539`; neat hairnet bun for Female) | Tucked **red collared polo shirt** (`#C93B2B` / `#8E2220`), **no apron**, black dress trousers, black shoes | Pen clipped on chest (`TAKE HOME` always carries a pen) + paper bag ([`counter_male_sheet.jpg`](./assets/characters/counter_male_sheet.jpg) · [`counter_female_sheet.jpg`](./assets/characters/counter_female_sheet.jpg)) |
| **`DINING`** *(Male & Female)* | Full-coverage black service cap + black mesh hairnet (matching `COUNTER`; neat hairnet bun for Female) | Tucked **red collared polo shirt** (`#C93B2B` / `#8E2220`), **no apron**, black dress trousers & shoes, plus a **3-pouch utility waist belt** | Belt holds **APS sanitizer spray bottle + white wiping cloth + pink wiping cloth** + serving tray ([`dining_male_sheet.jpg`](./assets/characters/dining_male_sheet.jpg) · [`dining_female_sheet.jpg`](./assets/characters/dining_female_sheet.jpg)) |
| **`KITCHEN` — Regular Crew** *(Male & Female)* | Full-coverage black service cap + black mesh hairnet (matching `COUNTER`/`DINING`) | Red collared polo, black trousers/shoes + **medium-gray full bib apron** (`#6E6A6D`/`#4A4648`) with the **JoyChick 95 Baby Chick Chef emblem** on the upper-right chest | Stainless steel frying tongs ([`kitchen_regular_male_sheet.jpg`](./assets/characters/kitchen_regular_male_sheet.jpg) · [`kitchen_regular_female_sheet.jpg`](./assets/characters/kitchen_regular_female_sheet.jpg)) |
| **`KITCHEN` — Master Chef** *(Male & Female)* | Crisp **white full-coverage peaked service cap + mesh hairnet** (`#FFF6E5`/`#E6D2B5`; neat hairnet bun for Female) | Red collared polo, black trousers/shoes + **white full bib apron** (`#FFF6E5`/`#E6D2B5`) with the **JoyChick 95 emblem** on the upper-right chest and a **gold/red Master Chef badge** | Stainless steel frying tongs ([`kitchen_masterchef_male_sheet.jpg`](./assets/characters/kitchen_masterchef_male_sheet.jpg) · [`kitchen_masterchef_female_sheet.jpg`](./assets/characters/kitchen_masterchef_female_sheet.jpg)) |

*(All character sprites strictly use `#211314` espresso-ink outlines and `#FFF6E5` warm butter-cream highlights instead of pure `#000000` / `#FFFFFF`.)*

---

## 3. Typography System (`VT323`)

* **Official UI Font:** **`VT323`** ([`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf), **SIL Open Font License**, full **`vietnamese`** diacritic coverage).
* **CSS Fallback Stack:** `'VT323', 'Courier New', monospace`.
* **Mandatory Rendering Rules:**
  1. **No Faux Bold (`font-weight: 400`):** `VT323` only ships a Regular weight; synthetic bolding blurs pixel edges and merges Vietnamese tone marks.
  2. **Legible Scale on Web / `960 × 540` Viewport:**
     * Modal Headers (`.panel-title`): `26px` (`line-height: 1`)
     * Department & Station Titles: `21px–24px`
     * Action Buttons (`.px-btn`) & Confirmation Body: `20px–22px`
     * Descriptions, Tooltips, Badges & Quick-Jump Bar: `16px–19px` (minimum `16px`)
  3. **Unity Integration (`NFR-LOC-01`):** Generate a *TextMeshPro Font Asset* directly from `VT323-Regular.ttf` including the complete Vietnamese Unicode character range.

---

## 4. Pixel Art & UI Component Standards

### 4.1. Pixel Integrity Across Unity & WebGL
* **Unity Texture Import Settings:** `Filter Mode = Point (no filter)`, `Compression = None`, uniform `Pixels Per Unit (PPU)` (`16` or `32`) across the project.
* **Camera & Sorting:** Use **URP 2D Pixel Perfect Camera** and `Transparency Sort Mode = Custom Axis (0, 1, 0)` for Y-Sort depth layering.
* **WebGL `<canvas>` CSS:** Enforce `image-rendering: pixelated; image-rendering: crisp-edges;`.
* **No Pure Black or White:** Always substitute `#211314` for black and `#FFF6E5` for white.

### 4.2. UI Component Styling (Reference: [`prototype/index.html`](./prototype/index.html))
* **Modal Panels (`.px-panel`):** Fill `#2A1D1B`, outer border `4px solid #211314`, inner frame `inset 0 0 0 3px #F2A93B`. Modals with colored header bars (such as `QUIT`) require `padding: 3px` so the inner gold border frames all four edges cleanly.
* **Buttons (`.px-btn`):** `3px solid #211314` outline with a `3px` bottom pixel bevel (`#C97B22` for gold, `#2D1D1A` for brown, `#571211` for brick red, `#2D756B` for mint teal) and a `translateY(2px)` press state.
* **Selection Cards (`.dept-card`):** `#3B2622` surface with a `3px` department-colored border; transitions to `#4F312A` fill with a bright `#F2A93B` border when selected.
* **Locked Card (`.mgr-locked`):** `#262123` surface, dashed `#6A5E60` border, padlock indicator, gentle horizontal shake animation, and localized status message on click.

---

## 5. Related Project References

* **Interactive UI Flow Spec:** [`.agents/skills/joychick95-ui-design/references/menu-flow.md`](./.agents/skills/joychick95-ui-design/references/menu-flow.md)
* **Interactive Web Prototype:** [`prototype/index.html`](./prototype/index.html)
* **Software Requirements Specification:** [`SRS.md`](./SRS.md)
