# Prometheus — Mastery Tracker & Resource Checklist

> **Domain:** Obs & GenAI · **Weeks:** `W36` · **Topic Page:** [detail.html?topic=prometheus](../../detail.html?topic=prometheus) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `prometheus-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 32m total (21m at 1.5x). Scrape config, Node Exporter, Alertmanager & PromQL (rate(), histogram_quantile(), burn rates).
- **Skip:** SKIP manual VM-by-VM agent installs beyond 1 lab — move straight to kube-prometheus-stack.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Production Tutorial | `17:55` | [Anton Putra — Prometheus & Grafana (Node Exporter & Alertmanager)](https://www.youtube.com/watch?v=Z7GxBf6us8Y) | — |
| 2 | ⬜ Pending | PromQL Mastery | `14:43` | [Tech On Cue — Prometheus, PromQL & Alertmanager Deep Dive](https://www.youtube.com/watch?v=ubBeoFYIkPc) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `prometheus-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=prometheus#quiz](../../detail.html?topic=prometheus#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why NEVER put user_id or request_id as a Prometheus label? |
| 2 | ⬜ Pending | Counter vs Gauge vs Histogram vs Summary? |
| 3 | ⬜ Pending | Why use rate() instead of irate() in alert rules? |
| 4 | ⬜ Pending | How do you compute true fleet-wide p99 latency in PromQL? |
| 5 | ⬜ Pending | Why alert on symptoms (burn rate) instead of raw CPU%? |
| 6 | ⬜ Pending | How does Alertmanager 'inhibition' reduce pager storms? |
| 7 | ⬜ Pending | Purpose of 'for: 5m' in an alert rule? |
| 8 | ⬜ Pending | What does 'up == 0' tell you? |
| 9 | ⬜ Pending | Recording Rules — why create them? |
| 10 | ⬜ Pending | Pull-based Prometheus vs Push-based metrics? |
| 11 | ⬜ Pending | What does rate() handle automatically when a pod restarts? |
| 12 | ⬜ Pending | Node Exporter vs cAdvisor vs kube-state-metrics? |
| 13 | ⬜ Pending | How do you compute an HTTP 5xx error percentage? |
| 14 | ⬜ Pending | Why does Prometheus HA run 2 replicas + Thanos/Mimir? |
| 15 | ⬜ Pending | What happens when scrape_interval is shorter than scrape_timeout? |
| 16 | ⬜ Pending | Multi-window multi-burn-rate SLO alerts? |
| 17 | ⬜ Pending | What is cardinality explosion mitigation? |
| 18 | ⬜ Pending | Handling absent metrics (e.g., job stopped emitting)? |
| 19 | ⬜ Pending | What does 'sum by (service)' vs 'sum without (pod)' do? |
| 20 | ⬜ Pending | Every alert annotation should include what? |
| 21 | ⬜ Pending | How do you avoid losing Prometheus alerts during a cluster outage? |
| 22 | ⬜ Pending | increase(metric[1h]) vs rate(metric[1h]) * 3600? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `prometheus-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Prometheus** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
