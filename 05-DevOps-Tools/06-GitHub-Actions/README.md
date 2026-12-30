# GitHub Actions + OIDC — Mastery Tracker & Resource Checklist

> **Domain:** SCM & CI/CD · **Weeks:** `W28` · **Topic Page:** [detail.html?topic=github-actions](../../detail.html?topic=github-actions) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `github-actions-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 44m total (29m at 1.5x). Workflow YAML, matrix builds, reusable workflows (workflow_call), environments & keyless OIDC to AWS/Azure.
- **Skip:** SKIP static access-key auth demos and custom JS/Docker Action marketplace publishing.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Full Course | `32:30` | [TechWorld with Nana — GitHub Actions CI/CD Tutorial](https://www.youtube.com/watch?v=R8_veQiYBjI) | — |
| 2 | ⬜ Pending | Keyless OIDC | `4:43` | [GitHub Actions OIDC to AWS IAM & Azure Entra](https://www.youtube.com/watch?v=7j_CZkmJtuE) | — |
| 3 | ⬜ Pending | Reusable Workflows | `7:43` | [GitHub Actions Reusable Workflows & Matrix Builds](https://www.youtube.com/watch?v=MBpyouQtY_M) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `github-actions-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=github-actions#quiz](../../detail.html?topic=github-actions#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | How does GitHub Actions OIDC deploy to AWS/Azure with zero static keys? |
| 2 | ⬜ Pending | Why pin 3rd-party Actions by full commit SHA instead of @v4 or @main? |
| 3 | ⬜ Pending | What is the default GITHUB_TOKEN risk? |
| 4 | ⬜ Pending | Script injection vulnerability in GitHub Actions? |
| 5 | ⬜ Pending | pull_request vs pull_request_target trap? |
| 6 | ⬜ Pending | How do Reusable Workflows (workflow_call) differ from Composite Actions? |
| 7 | ⬜ Pending | How do you prevent wasting CI minutes on obsolete pushes? |
| 8 | ⬜ Pending | GitHub Environments for prod gating? |
| 9 | ⬜ Pending | actions/cache vs actions/upload-artifact? |
| 10 | ⬜ Pending | Self-hosted runner security trap on public repos? |
| 11 | ⬜ Pending | How do matrix builds handle one flaky OS/version? |
| 12 | ⬜ Pending | What is the OIDC trust policy 'sub' claim? |
| 13 | ⬜ Pending | Passing outputs between jobs? |
| 14 | ⬜ Pending | How do you debug a failing workflow? |
| 15 | ⬜ Pending | Why validate workflows with 'actionlint'? |
| 16 | ⬜ Pending | Difference between GITHUB_ENV and GITHUB_OUTPUT? |
| 17 | ⬜ Pending | Monorepo optimization with 'paths:' filter? |
| 18 | ⬜ Pending | Handling secrets across multiple org repos? |
| 19 | ⬜ Pending | How do you enforce SBOM/signing on container releases? |
| 20 | ⬜ Pending | Timeout protection in GitHub Actions? |
| 21 | ⬜ Pending | Ephemeral vs persistent self-hosted runners? |
| 22 | ⬜ Pending | Using workflow_dispatch inputs? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `github-actions-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **GitHub Actions + OIDC** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
