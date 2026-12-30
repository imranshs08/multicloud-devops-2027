# Jenkins — Mastery Tracker & Resource Checklist

> **Domain:** SCM & CI/CD · **Weeks:** `W27` · **Topic Page:** [detail.html?topic=jenkins](../../detail.html?topic=jenkins) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `jenkins-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 1h 17m total (51m at 1.5x). Declarative Jenkinsfile, ephemeral Docker/K8s agents (controller 0 executors!), credentials binding & Shared Libraries.
- **Skip:** SKIP Freestyle UI-only jobs, Matrix jobs & legacy Scripted Groovy boilerplate.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Zero to Hero | `59:25` | [Abhishek Veeramalla — Jenkins Zero to Hero (3 Projects)](https://www.youtube.com/watch?v=zZfhAXfBvVA) | — |
| 2 | ⬜ Pending | Shared Libraries | `17:47` | [Jenkins Declarative Pipeline & Shared Libraries](https://www.youtube.com/watch?v=ecH4Kccy7ao) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `jenkins-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=jenkins#quiz](../../detail.html?topic=jenkins#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why set Controller (Master) executors to 0? |
| 2 | ⬜ Pending | Why is sh "curl -H 'Auth: $TOKEN'" dangerous? |
| 3 | ⬜ Pending | Why use H/15 * * * * instead of */15 * * * *? |
| 4 | ⬜ Pending | Poll SCM vs GitHub/GitLab Webhooks? |
| 5 | ⬜ Pending | Static SSH agent vs Ephemeral Docker/K8s agent? |
| 6 | ⬜ Pending | Declarative vs Scripted Jenkinsfile? |
| 7 | ⬜ Pending | How do Shared Libraries eliminate CI sprawl? |
| 8 | ⬜ Pending | What is a Multibranch Pipeline? |
| 9 | ⬜ Pending | How do you prevent overlapping Terraform/deploy builds? |
| 10 | ⬜ Pending | Where do you put cleanup steps so they run even on failure? |
| 11 | ⬜ Pending | Why pin Jenkins LTS and back up $JENKINS_HOME? |
| 12 | ⬜ Pending | stash/unstash vs archiveArtifacts? |
| 13 | ⬜ Pending | How do you gate production deploys safely in Jenkins? |
| 14 | ⬜ Pending | What happens if Jenkins runs with no HTTPS or default admin? |
| 15 | ⬜ Pending | Jenkins Configuration as Code (JCasC)? |
| 16 | ⬜ Pending | Handling secret files/kubeconfigs with withCredentials? |
| 17 | ⬜ Pending | What causes Jenkins OOM/slow UI? |
| 18 | ⬜ Pending | Jenkins vs GitHub Actions / GitLab CI? |
| 19 | ⬜ Pending | Pipeline 'when { branch "main" }' with 'beforeAgent true'? |
| 20 | ⬜ Pending | How do you stop a hung pipeline from holding executors forever? |
| 21 | ⬜ Pending | Explain parallel {} stage with failFast true. |
| 22 | ⬜ Pending | Why audit installed Jenkins plugins regularly? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `jenkins-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Jenkins** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
