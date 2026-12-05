# Security Policy — JoyChick 95

## 1. Supported Versions

**JoyChick 95** is currently in active pre-production (`Month 0` / prototype phase transitioning to `Unity 2D WebGL MVP`). Security updates apply strictly to the latest `main` branch and published builds.

| Component / Version | Supported | Notes |
| :--- | :---: | :--- |
| `main` branch (`prototype/index.html`, docs & specs) | **Yes** | Active development & custom-domain staging target |
| Interactive WebGL Builds *(upcoming `MVP` v0.1+)* | **Planned** | Monthly smoke builds + Brotli custom-domain deployments |
| Historical commits / unmaintained branches | **No** | Update to latest `main` |

---

## 2. Reporting a Vulnerability

Please **do NOT disclose security vulnerabilities via public GitHub Issues or Pull Requests**.

If you discover a vulnerability in `prototype/index.html`, WebGL loader templates, server header configurations, dependencies, or repository automation:

1. **Preferred Channel:** Use **GitHub Private Vulnerability Reporting** (`Security` → `Advisories` → `Report a vulnerability` on `https://github.com/KaitoDeus/JoyChick95`).
2. **Required Details:**
   * Affected file, WebGL build version, or custom-domain endpoint.
   * Step-by-step reproduction steps or minimal Proof-of-Concept (PoC).
   * Expected security impact (e.g., XSS in WebGL HTML shell, improper CORS/CSP configuration, sensitive data exposure).
3. **Response Timeline:**
   * Initial acknowledgment target: **within 72 hours**.
   * Assessment & patch plan: **within 7 business days**, with coordinated disclosure once mitigated.

---

## 3. Scope & Threat Model Boundaries

### In Scope
* Cross-Site Scripting (XSS) or DOM injection inside [`prototype/index.html`](./prototype/index.html) or upcoming custom Unity WebGL HTML templates.
* Unsafe hosting/header guidance on the Custom Domain (missing `Content-Security-Policy`, improper MIME handling for `.wasm` / `.br` assets, or open-redirect bugs).
* Accidental commit of private keys, deployment tokens, or `.env` secrets.
* Critical vulnerabilities in repository workflows, dependencies, or asset pipelines.

### Out of Scope
* Client-side modification of local browser `IndexedDB` / `LocalStorage` single-player save files by the player on their own device (single-player simulation saves are not anti-cheat server-authoritative).
* Intentional fictional parody branding (`JoyChick 95`, `Baby Chick Chef`) already separated from external marks.
* Availability issues of third-party DNS/CDN/browser vendors outside this repository.

---

## 4. Secure Development Practices for Contributors

* **No Embedded Secrets:** Never commit API keys, hosting credentials, deployment tokens, or `.env` files (`.gitignore` excludes `.env`, `.env.*`, and local working folders).
* **Safe DOM Manipulation:** In [`prototype/index.html`](./prototype/index.html) and custom WebGL JS bridges (`.jslib`), prefer `textContent` over unsanitized `innerHTML` for any dynamic values.
* **Custom Domain WebGL Headers:** When deploying compressed **Brotli (`.br`)** builds, configure strict MIME types (`application/wasm` for `.wasm.br`, `application/javascript` for `.js.br`), `Content-Encoding: br`, and explicit `Content-Security-Policy` headers tailored to WebAssembly execution without unnecessary `unsafe-eval` exposure where supported.
