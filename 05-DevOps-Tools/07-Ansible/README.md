# Ansible — Mastery Tracker & Resource Checklist

> **Domain:** IaC & Python · **Weeks:** `W29` · **Topic Page:** [detail.html?topic=ansible](../../detail.html?topic=ansible) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `ansible-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: Jeff Geerling Ansible 101 (15h 40m, 16v) OR Veeramalla Zero to Hero (55:51) — pick Geerling for depth or Veeramalla for fast ramp (22h budget!). Inventory, ad-hoc commands, idempotent playbooks, variables precedence, handlers, roles, templates (Jinja2) & Ansible Vault.
- **Skip:** SKIP Ansible Tower/AWX commercial licensing demos and Windows-only WinRM deep dives (skim basics only).

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Playlist · Gold Standard | `16v (15h 40m)` | [Jeff Geerling — Ansible 101 (Author of Ansible for DevOps)](https://www.youtube.com/playlist?list=PL2_OBreMn7FqZkvMYt6ATmgC0KAGGJNAN) | — |
| 2 | ⬜ Pending | DevOps Focus | `55:51` | [Abhishek Veeramalla — Ansible Zero to Hero](https://www.youtube.com/watch?v=Z6T2r3Xhk5k) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `ansible-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=ansible#quiz](../../detail.html?topic=ansible#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | A handler notified in task #2 didn't run because task #5 failed — why? |
| 2 | ⬜ Pending | What proves a playbook is truly idempotent? |
| 3 | ⬜ Pending | Why does 'shell: echo foo >> /etc/app.conf' break idempotency? |
| 4 | ⬜ Pending | Ansible variable precedence — top vs bottom? |
| 5 | ⬜ Pending | Static inventory vs Dynamic Inventory plugins? |
| 6 | ⬜ Pending | How do you perform rolling zero-downtime patching with Ansible? |
| 7 | ⬜ Pending | Push-based Ansible vs Pull-based Chef/Puppet? |
| 8 | ⬜ Pending | How does block / rescue / always work? |
| 9 | ⬜ Pending | When do you use changed_when and failed_when? |
| 10 | ⬜ Pending | Jinja2 template (.j2) vs copy module? |
| 11 | ⬜ Pending | Ansible Vault best practices in CI/CD? |
| 12 | ⬜ Pending | How do you speed up slow Ansible runs across 200 servers? |
| 13 | ⬜ Pending | Explain Ansible Role directory structure. |
| 14 | ⬜ Pending | defaults/main.yml vs vars/main.yml in a role? |
| 15 | ⬜ Pending | Testing a change safely before touching prod? |
| 16 | ⬜ Pending | delegate_to vs run_once? |
| 17 | ⬜ Pending | How do you validate playbooks in CI? |
| 18 | ⬜ Pending | Why use FQCNs like ansible.builtin.copy instead of copy? |
| 19 | ⬜ Pending | How do you pin Galaxy roles & collections? |
| 20 | ⬜ Pending | include_tasks vs import_tasks? |
| 21 | ⬜ Pending | Ansible troubleshooting flag stack? |
| 22 | ⬜ Pending | Why combine Terraform + Ansible instead of doing everything in one? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `ansible-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Ansible** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
