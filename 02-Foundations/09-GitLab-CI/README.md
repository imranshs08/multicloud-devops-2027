# GitLab CI/CD — Mastery Tracker & Resource Checklist

> **Domain:** SCM & CI/CD · **Weeks:** `W24` · **Topic Page:** [detail.html?topic=gitlab](../../detail.html?topic=gitlab) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `gitlab-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 1h 40m total (1h 07m at 1.5x). Runners, .gitlab-ci.yml stages, artifacts vs cache, DAG (needs:), rules & Terraform HTTP state backend.
- **Skip:** SKIP GitLab EE self-managed HA installation and Jira/Slack chatops extras.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Full Crash Course | `1h 08m` | [TechWorld with Nana — GitLab CI/CD Crash Course](https://www.youtube.com/watch?v=qP8kir2GUgo) | — |
| 2 | ⬜ Pending | Runners & YAML | `3:40` | [GitLab CI/CD Runners, Artifacts vs Cache & DAG](https://www.youtube.com/watch?v=U6Soxa0dWTQ) | — |
| 3 | ⬜ Pending | GitLab + Terraform | `28:06` | [GitLab CI/CD Terraform State & Pipeline Demo](https://www.youtube.com/watch?v=X-Amz-Hdy8Q) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `gitlab-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=gitlab#quiz](../../detail.html?topic=gitlab#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | artifacts vs cache in .gitlab-ci.yml — exact difference? |
| 2 | ⬜ Pending | Shared vs Group vs Project GitLab Runners? |
| 3 | ⬜ Pending | Shell vs Docker vs Kubernetes runner executor? |
| 4 | ⬜ Pending | Why does a Masked variable sometimes refuse to mask? |
| 5 | ⬜ Pending | Protected variables vs standard variables? |
| 6 | ⬜ Pending | How does 'needs:' (DAG) speed up pipelines? |
| 7 | ⬜ Pending | rules: vs deprecated only:/except:? |
| 8 | ⬜ Pending | How do you keep .gitlab-ci.yml DRY across 50 repos? |
| 9 | ⬜ Pending | GitLab-managed Terraform HTTP backend? |
| 10 | ⬜ Pending | How do you prevent concurrent prod deploys colliding? |
| 11 | ⬜ Pending | How do you avoid DinD security risks building images? |
| 12 | ⬜ Pending | GitLab Environments & Review Apps? |
| 13 | ⬜ Pending | before_script vs after_script gotcha? |
| 14 | ⬜ Pending | Preventing 'when: on_success' artifact bloat? |
| 15 | ⬜ Pending | GitLab CI/CD OIDC id_tokens to AWS/Azure? |
| 16 | ⬜ Pending | GitLab Parent-Child & Multi-Project Pipelines? |
| 17 | ⬜ Pending | Merge Trains — why use them? |
| 18 | ⬜ Pending | How do you run Ansible safely from GitLab CI? |
| 19 | ⬜ Pending | What is Auto DevOps and when do teams disable it? |
| 20 | ⬜ Pending | Debugging a stuck 'pending' pipeline job? |
| 21 | ⬜ Pending | GitLab Roles: Developer vs Maintainer? |
| 22 | ⬜ Pending | Fail-fast matrix builds with parallel: matrix? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `gitlab-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **GitLab CI/CD** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
