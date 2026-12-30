# SonarQube (SAST) — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W30` · **Topic Page:** [detail.html?topic=sonarqube](../../detail.html?topic=sonarqube) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `sonarqube-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 36m total (24m at 1.5x). SAST Quality Gates breaking PRs + Gitleaks pre-commit hooks & CI secret scanning.
- **Skip:** SKIP custom Java/C# Sonar rule plugin authoring.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | SAST Quality Gate | `29:21` | [SonarQube + GitHub Actions / Jenkins Quality Gate](https://www.youtube.com/watch?v=2F6AoV3BtNA) | — |
| 2 | ⬜ Pending | Secret Scanning | `7:13` | [Your-Ram — Pre-Commit Hooks + Gitleaks Secret Scanning](https://www.youtube.com/watch?v=xfj4FEroiyk) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `sonarqube-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=sonarqube#quiz](../../detail.html?topic=sonarqube#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | SAST vs SCA vs DAST in a DevSecOps pipeline? |
| 2 | ⬜ Pending | What is a SonarQube Quality Gate? |
| 3 | ⬜ Pending | Why focus Quality Gates on 'Clean as You Code' (new code)? |
| 4 | ⬜ Pending | Bug vs Vulnerability vs Security Hotspot in SonarQube? |
| 5 | ⬜ Pending | Gitleaks vs TruffleHog? |
| 6 | ⬜ Pending | What happens when Gitleaks finds a real AWS key on a PR? |
| 7 | ⬜ Pending | Why run Gitleaks in BOTH pre-commit and server CI? |
| 8 | ⬜ Pending | Shallow clone (fetch-depth: 1) breaks SonarQube & Gitleaks — why? |
| 9 | ⬜ Pending | How do you avoid secret-scan false positives on test fixtures? |
| 10 | ⬜ Pending | SonarQube PR Decoration? |
| 11 | ⬜ Pending | Handling SonarQube server storage/DB in prod? |
| 12 | ⬜ Pending | SonarQube Community vs Developer Edition? |
| 13 | ⬜ Pending | Why track code coverage + mutation/integration tests? |
| 14 | ⬜ Pending | Technical debt ratio in SonarQube? |
| 15 | ⬜ Pending | How do you scan IaC (Terraform/K8s) alongside SonarQube? |
| 16 | ⬜ Pending | What is taint analysis in SAST? |
| 17 | ⬜ Pending | Preventing PR bypass of failed Security Gates? |
| 18 | ⬜ Pending | Where do SonarQube scanner tokens live? |
| 19 | ⬜ Pending | What is secret sprawl? |
| 20 | ⬜ Pending | Pre-commit hook distribution across a team? |
| 21 | ⬜ Pending | Difference between linting (flake8/eslint) and SAST (SonarQube)? |
| 22 | ⬜ Pending | What does SOC2/ISO27001 love about this toolchain? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `sonarqube-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **SonarQube (SAST)** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
