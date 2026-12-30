# Terraform — Mastery Tracker & Resource Checklist

> **Domain:** IaC & Python · **Weeks:** `W25–W26` · **Topic Page:** [detail.html?topic=terraform](../../detail.html?topic=terraform) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `terraform-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: Veeramalla TF Zero to Hero (14h 30m, 13v) + count vs for_each (11:04) = 14h 41m total (9h 47m at 1.5x) — fits cleanly in 40h! Providers, variables/outputs, remote state & locking, modules, count vs for_each, dynamic blocks & CI plan/apply.
- **Skip:** SKIP Terragrunt/CDKTF until core TF is cold, and Terraform Cloud billing tours.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Playlist · Complete | `13v (14h 30m)` | [Abhishek Veeramalla — Terraform Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvI0O4PeKVV1-yJoX2AqIWuf) | — |
| 2 | ⬜ Pending | Best Practices | `11:04` | [Ayush Builds Tech — Terraform count vs for_each Deep Dive](https://www.youtube.com/watch?v=5-GB1w5Zm4c) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `terraform-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=terraform#quiz](../../detail.html?topic=terraform#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | count = 3 created EC2 #0,#1,#2. Removing #0 destroys #1 and #2 — why? |
| 2 | ⬜ Pending | Why treat terraform.tfstate like a production database? |
| 3 | ⬜ Pending | How does remote state locking work on AWS vs Azure? |
| 4 | ⬜ Pending | Someone crashed mid-apply and left the state locked — safe fix? |
| 5 | ⬜ Pending | Why apply a saved 'tfplan' artifact in CI instead of running apply -auto-approve? |
| 6 | ⬜ Pending | terraform refresh vs plan -refresh-only? |
| 7 | ⬜ Pending | Workspaces vs separate backend/directory per environment? |
| 8 | ⬜ Pending | Explain lifecycle meta-arguments. |
| 9 | ⬜ Pending | How do you refactor a resource into a module WITHOUT destroying prod? |
| 10 | ⬜ Pending | Declarative import {} block (TF 1.5+) vs CLI 'terraform import'? |
| 11 | ⬜ Pending | Why commit .terraform.lock.hcl? |
| 12 | ⬜ Pending | What causes Terraform circular dependency errors? |
| 13 | ⬜ Pending | How do you prevent 'sensitive = true' secrets leaking into state? |
| 14 | ⬜ Pending | Local vs Remote Terraform Modules & versioning? |
| 15 | ⬜ Pending | terraform taint vs -replace? |
| 16 | ⬜ Pending | How do you handle multi-region / multi-account deployments? |
| 17 | ⬜ Pending | What tools scan Terraform in CI before apply? |
| 18 | ⬜ Pending | Difference between data source and resource? |
| 19 | ⬜ Pending | How do you manage state file size/blast radius at scale? |
| 20 | ⬜ Pending | Terraform dynamic blocks — when to use & avoid? |
| 21 | ⬜ Pending | What happens if someone deletes the remote state file? |
| 22 | ⬜ Pending | Terraform vs OpenTofu / Pulumi / Bicep? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `terraform-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Terraform** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
