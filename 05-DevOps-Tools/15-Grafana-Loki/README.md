# Grafana & Loki — Mastery Tracker & Resource Checklist

> **Domain:** Obs & GenAI · **Weeks:** `W37` · **Topic Page:** [detail.html?topic=grafana](../../detail.html?topic=grafana) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `grafana-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 16m total (11m at 1.5x). Loki + Fluent Bit log aggregation (LogQL), dashboard variables/provisioning & alerting rules.
- **Skip:** SKIP pixel-art dashboard styling (note: PDF p.32 Module 9 'Control Flow' is a Python copy-paste typo — ignore it!).

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Grafana Loki | `11:12` | [Grafana Loki + Alloy / Fluent Bit Log Aggregation](https://www.youtube.com/watch?v=s43IBSVyTpQ) | — |
| 2 | ⬜ Pending | Dashboards-as-Code | `5:47` | [Pavan Elthepu — Grafana Alerting Tutorial](https://www.youtube.com/watch?v=EMS9OdhSnrU) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `grafana-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=grafana#quiz](../../detail.html?topic=grafana#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why is Grafana Loki drastically cheaper than Elasticsearch for K8s logs? |
| 2 | ⬜ Pending | High-cardinality label trap in Loki? |
| 3 | ⬜ Pending | What is Dashboards-as-Code? |
| 4 | ⬜ Pending | Grafana Alloy / Fluent Bit vs Promtail? |
| 5 | ⬜ Pending | Basic LogQL error-rate metric query? |
| 6 | ⬜ Pending | How do Grafana template variables make 1 dashboard serve 50 services? |
| 7 | ⬜ Pending | Grafana Unified Alerting vs Prometheus Alertmanager? |
| 8 | ⬜ Pending | Designing a dashboard that actually helps during a 3 AM outage? |
| 9 | ⬜ Pending | What is a Grafana Exemplar? |
| 10 | ⬜ Pending | Difference between Loki structured metadata and stream labels? |
| 11 | ⬜ Pending | How do you prevent huge Grafana queries crashing Prometheus? |
| 12 | ⬜ Pending | Heatmap vs line graph for latency? |
| 13 | ⬜ Pending | CI/CD pipeline observability dashboard metrics? |
| 14 | ⬜ Pending | Securing Grafana in enterprise? |
| 15 | ⬜ Pending | Grafana multi-tenancy? |
| 16 | ⬜ Pending | Troubleshooting 'No Data' on a Grafana panel? |
| 17 | ⬜ Pending | Annotations on Grafana graphs — why awesome? |
| 18 | ⬜ Pending | Persistent state for Grafana? |
| 19 | ⬜ Pending | Loki retention & object storage lifecycle? |
| 20 | ⬜ Pending | OpenSearch/EFK vs Loki — when pick OpenSearch? |
| 21 | ⬜ Pending | Log volume exploded 10× overnight — immediate fix? |
| 22 | ⬜ Pending | What is a Grafana folder permission model? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `grafana-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Grafana & Loki** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
