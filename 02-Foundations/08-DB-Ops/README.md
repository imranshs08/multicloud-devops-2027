# DB Ops (RDS/PG) — Mastery Tracker & Resource Checklist

> **Domain:** Foundations · **Weeks:** `W20` · **Topic Page:** [detail.html?topic=db-ops](../../detail.html?topic=db-ops) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `db-ops-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 28m total (18m at 1.5x). Connection pooling, RDS Multi-AZ vs Read Replicas, RDS Proxy & Expand-and-Contract zero-downtime migrations.
- **Skip:** SKIP complex SQL query tuning puzzles or front-end ORM tutorials.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | DB Internals | `12:01` | [Hussein Nasser — PostgreSQL Connection Pooling (12m)](https://www.youtube.com/watch?v=GTeCtIoV2Tw) | — |
| 2 | ⬜ Pending | Zero-Downtime Migrations | `8:35` | [Expand and Contract Schema Migrations Explained](https://www.youtube.com/watch?v=2XhMr0UvU0c) | — |
| 3 | ⬜ Pending | RDS HA / Proxy | `7:26` | [AWS RDS Multi-AZ, Read Replicas & RDS Proxy](https://www.youtube.com/watch?v=fW_prKJR79Y) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `db-ops-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=db-ops#quiz](../../detail.html?topic=db-ops#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why NOT run 'ALTER TABLE DROP COLUMN old_col' during a live deployment? |
| 2 | ⬜ Pending | Multi-AZ vs Read Replica in RDS? |
| 3 | ⬜ Pending | Why do backups mean nothing until tested? |
| 4 | ⬜ Pending | Connection storm from Lambda/K8s scaling hits max_connections — fix? |
| 5 | ⬜ Pending | What is replication lag and what breaks when it spikes? |
| 6 | ⬜ Pending | Explain RPO vs RTO clearly. |
| 7 | ⬜ Pending | How do you diagnose a sudden slow query in Postgres/MySQL? |
| 8 | ⬜ Pending | What is index bloat / VACUUM in Postgres? |
| 9 | ⬜ Pending | Why does adding a NOT NULL column with no default lock old tables? |
| 10 | ⬜ Pending | Blue/Green RDS Deployment vs manual major upgrade? |
| 11 | ⬜ Pending | Why can't you enable encryption on an existing unencrypted RDS instance in place? |
| 12 | ⬜ Pending | What causes sudden 100% IOPS on RDS? |
| 13 | ⬜ Pending | How do you safely backfill 50M rows without melting production? |
| 14 | ⬜ Pending | Hot partition trap in DynamoDB? |
| 15 | ⬜ Pending | LSI vs GSI in DynamoDB? |
| 16 | ⬜ Pending | Why rotate DB credentials without downtime? |
| 17 | ⬜ Pending | Pitfall of putting databases in public subnets? |
| 18 | ⬜ Pending | Read Replica vs caching with Redis? |
| 19 | ⬜ Pending | What is a split-brain risk in self-managed HA databases? |
| 20 | ⬜ Pending | Check constraints & foreign keys during zero-downtime migrations? |
| 21 | ⬜ Pending | Why pin DB parameter groups in Terraform instead of using default? |
| 22 | ⬜ Pending | What metrics alert you BEFORE a DB dies? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `db-ops-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **DB Ops (RDS/PG)** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
