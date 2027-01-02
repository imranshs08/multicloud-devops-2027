# Master Agent Prompt — Multi-Cloud & DevOps 2027 Execution Standard

> **Repository:** `imranshs08/multicloud-devops-2027`
> **Queue Tracker:** [docs/WEEKLY-EXECUTION-QUEUE.md](WEEKLY-EXECUTION-QUEUE.md)
> **Core Standards:** [AGENTS.md](../AGENTS.md) · [07-Projects-Portfolio/CONVENTIONS.md](../07-Projects-Portfolio/CONVENTIONS.md)

Use this file as the single authoritative instruction contract whenever running a command of the form:
- `Follow docs/MASTER-AGENT-PROMPT.md -> RUN: NEXT`
- `Follow docs/MASTER-AGENT-PROMPT.md -> RUN: WEEK W##`
- `Follow docs/MASTER-AGENT-PROMPT.md -> RUN: PROJECT <ID>`
- `Follow docs/MASTER-AGENT-PROMPT.md -> RUN: AUDIT`

---

## 1. Non-Negotiable Core Rules

1. **Strict 1-Unit Atomic Execution:**
   - Execute **ONLY ONE** queue item per prompt (`WEEK W##` **or** `PROJECT <ID>`). Never batch multiple weeks or projects into one turn.
   - Zero `TODO`s, zero placeholder stubs, zero toy/insecure defaults, zero hand-waving bullet-only summaries.
2. **Repository Hygiene & Safety:**
   - **Never touch:** `desktop-app/progress.json`, `print/*.pdf`, `android-app/`, `.github/workflows/build-android-apk.yml`, or `.github/workflows/release-desktop.yml`.
   - **Desktop App Rule:** Do **not** edit `desktop-app/*.cs` unless explicitly requested. When explicitly requested, use **strict C# 5** only (no `$""`, no `?.`, no `nameof()`, no expression-bodied members) and verify with `desktop-app/build.ps1` (0 errors, 0 warnings). Note that new portfolio projects auto-light up via `File.Exists(localReadme)` with **no `.exe` rebuild required**.
   - **Public Repo Security:** Never hardcode passwords, PATs, SSH private keys, AWS Account IDs, Azure Subscription/Tenant IDs, or private LAN/corporate IPs. Use placeholders, variables, or OIDC (`${{ vars.* }}`).
   - **Git Identity:** When committing, pass `-c user.name="Imran Ahmad" -c user.email="imranshs08@gmail.com"` if global Git identity is unset.
3. **Visual Diagram Standard (`AGENTS.md` Gate 3):**
   - Author custom `1280×720` dark-mode SVG diagrams matching the repo palette:
     - Canvas: `#0b1120` · Panel/Cards: `#11192a` (`stroke: #334155`) · Accents: `#38bdf8` (sky), `#34d399` (emerald), `#fbbf24` (amber), `#818cf8` (indigo), `#f87171` (red) · Text: `#f8fafc` / `#94a3b8`.
   - Render every `.svg` to a `1280px` `.png` via headless Microsoft Edge (`--headless=new --disable-gpu --window-size=1280,720 --hide-scrollbars --force-device-scale-factor=1 --screenshot=...`).
   - **Always visually inspect** every rendered `.png` before finishing to verify zero text clipping, zero overlaps, and clean contrast.
   - Embed `.png` (not `.svg`) in Markdown so both `viewer.html` and the WPF Desktop App display diagrams inline.

---

## 2. Execution Modes

### Mode A — `RUN: NEXT`
1. Read [docs/WEEKLY-EXECUTION-QUEUE.md](WEEKLY-EXECUTION-QUEUE.md).
2. Locate the **first unchecked `[ ]` item** in numeric order (`#1` through `#66`).
3. Execute that exact item using **Mode B** (`WEEK W##`) or **Mode C** (`PROJECT <ID>`).
4. Run all verification gates, update its row to `[x]` (with a brief verified state note) in `docs/WEEKLY-EXECUTION-QUEUE.md`, print the exact scoped `git add / git commit / git push` commands, and **stop**.

---

### Mode B — `RUN: WEEK W##`
1. **Context Audit (Read Before Editing):**
   - Read `01-Roadmap/syllabus-tracker.md`, `01-Roadmap/weekly-must-know-concepts.md`, `data/week-notes.js`, and the topic folder(s) mapped to `W##` under `02-Foundations/`..`11-OpenShift/`.
2. **Preserve Strong Work & Fill Real Gaps Only:**
   - Keep strong existing explanations, tables, and verified diagrams intact.
   - Fill **only real gaps** against the 10-Point Study Notes Quality Gate in `AGENTS.md`:
     1. Plain-English definitions (2–4 crisp sentences per subtopic) + real-world analogies.
     2. **2–5 custom dark-mode diagrams** (`images/*.svg` + visually inspected `1280px` `images/*.png`).
     3. Deep SRE internals, kernel/protocol mechanics, exact defaults/limits & comparison tables.
     4. Minimum 2–3 worked math / real capacity / CIDR / cost / latency scenarios.
     5. Runnable copy-paste CLI, YAML, Terraform, Bash (`set -euo pipefail`), Python, or PromQL/KQL/LogQL drills with expected output & flags to watch.
     6. Multi-Cloud (AWS ↔ Azure ↔ K8s/OpenShift) mapping, security/HA/FinOps guardrails.
     7. **2 production incident playbooks** (*Symptom → Triage → Root Cause → Fix → Prevention*).
     8. **5–10 senior 5-YOE scenario interview Q&As** with structured 4–6 sentence model answers.
3. **Verify & Sync:**
   - Visually inspect every newly created or updated `.png` diagram.
   - If `data/week-notes.js` or any `.js` file is touched, validate syntax with `node --check` (or headless Edge DOM load check if Node is unavailable on host).
   - Update tracker notes/links in the module `README.md` or `data/week-notes.js` if needed (do **not** touch `desktop-app/progress.json`).
   - Mark `W##` as `[x]` in `docs/WEEKLY-EXECUTION-QUEUE.md`.
   - Print the exact scoped `git add / git commit / git push` commands and stop.

---

### Mode C — `RUN: PROJECT <ID>`
1. **Scaffold:**
   - Run `make -C 07-Projects-Portfolio scaffold ID=<ID>` in WSL Ubuntu (aligning strictly with `07-Projects-Portfolio/CONVENTIONS.md` and the exact 18-project path registry).
2. **Build All 6 Command Center Pillars (`Arch · IaC/YAML · CI/CD · Obs · README · Demo`):**
   - **Arch (`architecture/`):** Custom `1280×720` dark-mode `diagram.svg` + headless-Edge `diagram.png` (visually inspected) + `diagram.mmd` + `ADR.md` covering 3–4 real trade-off decisions.
   - **IaC / YAML (`iac/`):** Pinned provider/tool versions, input `validation` blocks, mandatory 5 tags (`Project`, `Environment`, `Owner`, `ManagedBy`, `CostCenter`), modern remote state locking (`use_lockfile = true` for AWS S3; `use_azuread_auth = true` + `use_oidc = true` for Azure Storage), zero public SSH/RDP (`0.0.0.0/0`), and `$0` mock tests (`terraform test` with `mock_provider` and/or `pytest` for Python/GenAI projects).
   - **CI / CD (`cicd/`):** GitHub Actions (plus Jenkinsfile / Argo CD Application where relevant) with top-level `permissions: { contents: read }`, job-scoped `id-token: write` OIDC auth (zero static keys), `concurrency`, `timeout-minutes`, PR `validate`/`test`/`trivy`/`gitleaks` gate, and manual environment approval for `apply`.
   - **Observability (`observability/`):** Real KQL / CloudWatch / PromQL alert definitions (`alerts.yaml`), `dashboard.json`, `slo.yaml`, and `RUNBOOK.md` with **3 realistic production outage playbooks**.
   - **Demo (`demo/`):** `verify.sh` (`set -euo pipefail`, offline + live assertions), `destroy.sh` (`DESTROY` confirmation prompt + orphan resource audit), and `DEMO_WALKTHROUGH.md` with exact commands and screenshot checklist.
   - **README (`README.md`):** Executive overview, embedded `architecture/diagram.png`, `$0` mock vs live deploy commands, FinOps cost table, security controls matrix, and **5 senior interview Q&As**.
3. **Mandatory Verification Gates:**
   - Run `make -C 07-Projects-Portfolio check-all PROJECT=<cloud>/<slug>` and `bash 07-Projects-Portfolio/<cloud>/<slug>/demo/verify.sh` in WSL Ubuntu:
     - `terraform fmt -check -recursive` & `terraform validate`: **PASS (0 warnings/errors)**
     - `terraform test` (and/or `pytest`): **100% PASS**
     - `trivy config --severity HIGH,CRITICAL`: **0 misconfigurations**
     - `gitleaks`: **0 leaks**
     - `shellcheck`, YAML, JSON, `kubeconform` (if K8s YAML), `hadolint` (if Dockerfile): **PASS**
   - Update `<ID>` row in `07-Projects-Portfolio/README.md` from inline code `⬜ Planned` to a live relative `.md` link (`<cloud>/<slug>/README.md`) with `✅ Shipped` and all 6 checkmarks (`☑`).
   - Flip `<ID>` to `built: true` in `index.html` and verify zero JS/HTML syntax errors.
   - Mark `<ID>` as `[x]` in `docs/WEEKLY-EXECUTION-QUEUE.md`.
   - Print the exact scoped `git add / git commit / git push` commands and stop.

---

### Mode D — `RUN: AUDIT`
- **Strictly Read-Only (zero file edits).**
- Read `docs/WEEKLY-EXECUTION-QUEUE.md`, `07-Projects-Portfolio/README.md`, and `index.html`, then print:
  1. Overall progress (`X / 66`), Weeks completed (`W / 48`), Projects shipped (`P / 18`).
  2. Next unchecked item (`RUN: NEXT` target).
  3. Phase-by-phase breakdown and any drift between `docs/WEEKLY-EXECUTION-QUEUE.md`, `07-Projects-Portfolio/README.md`, and `index.html`.
