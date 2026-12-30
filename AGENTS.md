# Repository Rules & Daily Session Standards (Multi-Cloud & DevOps 2027)

Every daily study session in this repository MUST follow these standards automatically.

## 1. Study Notes Standard (Gold Reference: `02-Foundations/01-Hardware-and-Networking/hardware-notes.md`)
**Never write brief bullet-only summaries.** Every completed topic note must be a deep, textbook-grade **5-YOE SRE Field Manual & Visual Guide** following [01-Roadmap/notes-template.md](01-Roadmap/notes-template.md):
- **Plain-English Definition** (precise, zero fluff)
- **Memorable Real-World Analogy** (for instant spoken interview recall)
- **Crisp Dark-Mode Visual Diagrams** (`images/<slug>.svg` + rendered `1280px` `.png` via headless Edge, `#0b1120` navy theme matching the repo — embed `.png` so both `viewer.html` and the WPF Desktop App display them inline!)
- **Deep Internals, Exact Numbers & Worked Math / Byte-Level / Packet-Level Examples**
- **Cloud / SRE / Kubernetes Bridge** (AWS + Azure + Docker/K8s/OpenShift real-world trade-offs & billing traps)
- **Copy-Paste CLI Diagnostic Commands** (with what columns/flags to watch)
- **Security, HA & Cost Notes**
- **1–2 Real-World Production Incident Playbooks** (Symptom → Triage → Root Cause → Fix)
- **Senior 5-YOE Interview Questions WITH Full Model Answers**

## 2. Tracking & Zero-Skip Discipline
- **Zero-Skip Carry-Forward:** Nothing unfinished (videos, labs, revision, English, daily tasks) is ever dropped — it carries forward to the next day until completed.
- **Sync All Trackers Together** when completing topics:
  1. Module `README.md` resource table (`⬜ Pending` → `✅ Done` + date)
  2. Module deep `*-notes.md` + `images/`
  3. `data/week-notes.js` (`WEEK_NOTES` + `TOPIC_STATUS` → `"in-progress"` blue / `"done"` green)
  4. `01-Roadmap/syllabus-tracker.md` (`[x]`)
  5. `desktop-app/progress.json` *(note: app auto-syncs Markdown tables & `week-notes.js` via `Sync Trackers Now` / `Commit & Push`)*

## 3. Desktop App & Repo Safety
- **Data vs Code:** Editing `.md`, `data/*.js`, HTML pages, or `progress.json` requires **NO app rebuild**. Only rebuild `desktop-app/DevOps2027Tracker.exe` (via `desktop-app/build.ps1`, strict **C# 5** for .NET 4.x `csc.exe`) when editing `desktop-app/Program.cs` or `desktop-app/WebTabs.cs`.
- **Keep `.gitignore` clean:** `desktop-app/*.exe` and `desktop-app/backups/` stay untracked.
- **Public Repo Hygiene:** Never commit passwords, tokens, SSH keys, or sandbox secrets (this repo deploys publicly to GitHub Pages).
- **Pre-existing dirty files:** Do not stage or revert unrelated user changes (e.g., `print/MultiCloud-DevOps-2027-Visual-Interview-Playbook.pdf`) unless explicitly asked.
- **Git Author:** Pass `-c user.name="Imran Ahmad" -c user.email="imranshs08@gmail.com"` if global Git identity is unset.
