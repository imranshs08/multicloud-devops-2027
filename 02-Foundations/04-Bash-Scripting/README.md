# Bash Scripting — Mastery Tracker & Resource Checklist

> **Domain:** Foundations · **Weeks:** `W03, W23` · **Topic Page:** [detail.html?topic=bash](../../detail.html?topic=bash) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `bash-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | **0 / 3** | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 3h 12m total (2h 08m at 1.5x). Variables, quoting, loops, functions, jq parsing, exit codes ($?), set -euo pipefail & trap cleanup.
- **Skip:** SKIP interactive menu/game scripts and legacy backtick/eval patterns.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | DevOps Scripting | `2h 52m` | [Abhishek Veeramalla — Shell Scripting Zero to Hero](https://www.youtube.com/watch?v=-PMX5lQGsVw) | — |
| 2 | ⬜ Pending | Defensive Bash | `19:23` | [LinuxHowTo — Bash Exit Codes & Error Handling in Linux (19m)](https://www.youtube.com/watch?v=FdV79A9ySQY) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `bash-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Phase 1 Local Labs (WSL2 Ubuntu · `$0`)
> Open [labs-phase1.html](../../labs-phase1.html) or the Desktop App's **`Phase 1 Labs ($0)`** tab for copy-paste commands & cleanup.

| Step | Status | Lab Task |
|------|--------|----------|
| `w3_6` | ⬜ Pending | 3.6 Write a defensive Bash health check + lint with shellcheck |
| `w3_7` | ⬜ Pending | 3.7 Safe rsync mirror drill (always --dry-run first!) |
| `w3_9` | ⬜ Pending | 3.9 Clean up W03 temp labs (keeps ~/devops-labs/phase1/healthcheck.sh) |

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=bash#quiz](../../detail.html?topic=bash#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Explain every flag in 'set -euo pipefail'. |
| 2 | ⬜ Pending | Why must you always double-quote "$var" in Bash? |
| 3 | ⬜ Pending | $@ vs $* when forwarding arguments? |
| 4 | ⬜ Pending | How do you ensure temp files are always deleted even on failure/Ctrl+C? |
| 5 | ⬜ Pending | [[ ... ]] vs [ ... ]? |
| 6 | ⬜ Pending | Why do variables modified inside a piped while loop disappear? |
| 7 | ⬜ Pending | Safe way to read lines containing spaces/backslashes? |
| 8 | ⬜ Pending | How do you parse JSON reliably in Bash (never grep/awk!)? |
| 9 | ⬜ Pending | How do you avoid 'Argument list too long' with find + rm/chmod? |
| 10 | ⬜ Pending | Why use #!/usr/bin/env bash instead of #!/bin/bash? |
| 11 | ⬜ Pending | How do you validate Bash scripts in CI? |
| 12 | ⬜ Pending | Cron job works manually but fails in crontab — why? |
| 13 | ⬜ Pending | How do you prevent overlapping cron runs? |
| 14 | ⬜ Pending | Difference between source script.sh and ./script.sh? |
| 15 | ⬜ Pending | How do you check if a variable is set with a default fallback? |
| 16 | ⬜ Pending | What does 2>&1 mean and why does order matter? |
| 17 | ⬜ Pending | How do you make a Bash script idempotent? |
| 18 | ⬜ Pending | How do you write structured logs from Bash? |
| 19 | ⬜ Pending | When should you stop using Bash and switch to Python? |
| 20 | ⬜ Pending | How do you trap exact failing line numbers for debugging? |
| 21 | ⬜ Pending | What does 'exec "$@"' do at the end of a Docker entrypoint.sh? |
| 22 | ⬜ Pending | Why avoid parsing 'ls' output? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `bash-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Bash Scripting** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
