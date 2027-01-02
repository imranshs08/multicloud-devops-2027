# Repository Rules & Daily Session Standards (Multi-Cloud & DevOps 2027)

Every daily study session in this repository MUST follow these standards automatically.

## 1. Mandatory 10-Point Study Notes Quality Gate
**Gold Reference:** `02-Foundations/01-Hardware-and-Networking/hardware-notes.md`  
**Full Rubric & Template:** `01-Roadmap/notes-template.md`

**Never write brief bullet-only summaries.** A topic note is NOT complete until it passes all 10 gates:
1. **Plain-English Definition** — 2–4 crisp sentences per subtopic, zero hand-waving, exact specs expanded.
2. **Real-World Analogy** — 1 memorable everyday analogy per major concept for instant spoken recall.
3. **Visual Diagrams (`images/`)** — 2–5 custom dark-mode diagrams (`images/<slug>.svg` + rendered `1280px` `.png` via headless Edge, `#0b1120` navy theme matching the repo palette; **always visually inspect rendered `.png`s** before committing, and embed `.png` so both `viewer.html` and the WPF Desktop App display them inline!).
4. **Deep Internals & Exact Numbers** — hardware/kernel/protocol mechanics, byte/packet layouts, defaults, limits & comparison tables.
5. **Worked Math / Real Scenarios** — minimum 2–3 concrete worked examples (CIDR, IOPS×BlockSize, cost/licensing math, latency budgets, etc.).
6. **Runnable Code / Config / YAML / CLI** — real copy-paste commands, Terraform, K8s/OpenShift YAML, Bash (`set -euo pipefail`), Python/Boto3, or PromQL/LogQL snippets with expected output & what flags/columns to watch (no pseudo-code!).
7. **Multi-Cloud & SRE Bridge** — AWS + Azure + Docker/K8s/OpenShift mapping, quotas, trade-offs & billing traps.
8. **Security, HA & Cost Notes** — least privilege, encryption, failure recovery & FinOps guardrails.
9. **2 Real-World Production Incident Playbooks** — *Symptom → Triage → Root Cause → Fix → Prevention*.
10. **5–7 Senior 5-YOE Interview Questions WITH Full Model Answers** — 4–6 structured sentences each citing concrete flags/numbers.

## 2. Tracking & Zero-Skip Discipline
- **Zero-Skip Carry-Forward:** Nothing unfinished (videos, labs, revision, English, daily tasks) is ever dropped — it carries forward to the next day until completed.
- **Sync All 5 Trackers Together** when completing topics:
  1. Module `README.md` resource table (`⬜ Pending` → `✅ Done` + `YYYY-MM-DD` + watch time)
  2. Module deep `*-notes.md` + `images/*.svg` + `images/*.png`
  3. `data/week-notes.js` (`WEEK_NOTES` + `TOPIC_STATUS` → `"in-progress"` blue / `"done"` green)
  4. `01-Roadmap/syllabus-tracker.md` (`[x]`)
  5. `desktop-app/progress.json` *(note: app auto-syncs Markdown tables & `week-notes.js` via `Sync Trackers Now` / `Commit & Push`)*

## 3. Desktop App & Repo Safety
- **Data vs Code:** Editing `.md`, `data/*.js`, HTML pages, or `progress.json` requires **NO app rebuild**. Only rebuild `desktop-app/DevOps2027Tracker.exe` (via `desktop-app/build.ps1`, strict **C# 5** for .NET 4.x `csc.exe`) when editing `desktop-app/*.cs`.
- **Versioned Windows Releases:** Whenever `desktop-app/*.cs` changes are committed and pushed, also create and push the next semantic version tag (`vX.Y.Z`, e.g. `v2.7.0` → `v2.7.1`) so `.github/workflows/release-desktop.yml` automatically builds and publishes the latest Windows `.exe`, portable `.zip`, and `SHA256SUMS.txt` on GitHub Releases (never commit `.exe` into Git history!).
- **Keep `.gitignore` clean:** `desktop-app/*.exe` and `desktop-app/backups/` stay untracked.
- **Public Repo Hygiene:** Never commit passwords, tokens, SSH keys, or sandbox secrets (this repo deploys publicly to GitHub Pages).
- **Pre-existing dirty files:** Do not stage or revert unrelated user changes (e.g., `print/MultiCloud-DevOps-2027-Visual-Interview-Playbook.pdf`) unless explicitly asked.
- **Git Author:** Pass `-c user.name="Imran Ahmad" -c user.email="imranshs08@gmail.com"` if global Git identity is unset.
