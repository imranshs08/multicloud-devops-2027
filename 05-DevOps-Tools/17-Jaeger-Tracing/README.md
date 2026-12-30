# Jaeger / Tempo — Mastery Tracker & Resource Checklist

> **Domain:** Obs & GenAI · **Weeks:** `W38` · **Topic Page:** [detail.html?topic=jaeger](../../detail.html?topic=jaeger) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `jaeger-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 52m total (35m at 1.5x). Spans, trace IDs, context propagation & Grafana Tempo + OTel trace correlation with logs/metrics.
- **Skip:** SKIP legacy Zipkin setup or custom storage driver internals.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Veeramalla Tracing | `50:34` | [Abhishek Veeramalla — Distributed Tracing with Jaeger](https://www.youtube.com/watch?v=U9qInvWTe9w) | — |
| 2 | ⬜ Pending | Distributed Tracing | `2:17` | [Aref Karimi — Grafana Tempo & OpenTelemetry Traces](https://www.youtube.com/watch?v=ui6L3OUSa8E) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `jaeger-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=jaeger#quiz](../../detail.html?topic=jaeger#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Logs vs Metrics vs Traces — when do you open Jaeger/Tempo? |
| 2 | ⬜ Pending | How do you read a distributed trace waterfall fast? |
| 3 | ⬜ Pending | What is the N+1 query signature in a trace? |
| 4 | ⬜ Pending | Jaeger vs Grafana Tempo? |
| 5 | ⬜ Pending | Why sample 100% of errors and slow traces? |
| 6 | ⬜ Pending | What is clock skew in distributed traces? |
| 7 | ⬜ Pending | Trace tag vs Trace log (span event)? |
| 8 | ⬜ Pending | How do you trace gRPC calls? |
| 9 | ⬜ Pending | Why ignore /healthz and /metrics in tracing? |
| 10 | ⬜ Pending | Critical path in a trace? |
| 11 | ⬜ Pending | Broken/orphaned span symptoms? |
| 12 | ⬜ Pending | Span kind: CLIENT vs SERVER vs PRODUCER vs CONSUMER? |
| 13 | ⬜ Pending | Handling huge batch jobs in tracing? |
| 14 | ⬜ Pending | Service Map / Dependency Graph value? |
| 15 | ⬜ Pending | Trace retention best practice? |
| 16 | ⬜ Pending | TraceQL vs tag lookup? |
| 17 | ⬜ Pending | Why can tracing add latency overhead? |
| 18 | ⬜ Pending | Detecting retry storms in Jaeger? |
| 19 | ⬜ Pending | How do you secure Jaeger UI? |
| 20 | ⬜ Pending | OTel vs legacy Jaeger SDK? |
| 21 | ⬜ Pending | How do traces validate Canary deployments? |
| 22 | ⬜ Pending | Correlation with Kubernetes pod events? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `jaeger-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Jaeger / Tempo** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
