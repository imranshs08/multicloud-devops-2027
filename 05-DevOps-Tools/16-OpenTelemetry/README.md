# OpenTelemetry — Mastery Tracker & Resource Checklist

> **Domain:** Obs & GenAI · **Weeks:** `W38` · **Topic Page:** [detail.html?topic=opentelemetry](../../detail.html?topic=opentelemetry) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `opentelemetry-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 48m total (32m at 1.5x). OTel Collector pipeline (receivers → processors → exporters), sampling & Python auto/manual instrumentation.
- **Skip:** SKIP vendor-specific proprietary APM SDKs.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | CNCF Deep Dive | `38:52` | [OpenTelemetry Collector Architecture (KubeCon / CNCF)](https://www.youtube.com/watch?v=vzJpDNfA5xU) | — |
| 2 | ⬜ Pending | Hands-On Lab | `9:28` | [OpenTelemetry Metrics, Logs & Traces Tutorial](https://www.youtube.com/watch?v=azyVG0T1aVc) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `opentelemetry-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=opentelemetry#quiz](../../detail.html?topic=opentelemetry#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why has OpenTelemetry become the universal observability standard? |
| 2 | ⬜ Pending | OTel Collector pipeline architecture? |
| 3 | ⬜ Pending | Always include which processor in every OTel Collector? |
| 4 | ⬜ Pending | How do traces correlate across HTTP/async services? |
| 5 | ⬜ Pending | Head-based vs Tail-based sampling? |
| 6 | ⬜ Pending | Why does tail-based sampling require load-balancing by trace_id? |
| 7 | ⬜ Pending | Auto-instrumentation vs Manual instrumentation? |
| 8 | ⬜ Pending | What is OTLP? |
| 9 | ⬜ Pending | Gateway Collector vs Agent DaemonSet? |
| 10 | ⬜ Pending | PII & secret redaction in OTel? |
| 11 | ⬜ Pending | Semantic conventions in OTel? |
| 12 | ⬜ Pending | Span vs Trace vs Event vs Link? |
| 13 | ⬜ Pending | Correlating Metrics → Traces → Logs? |
| 14 | ⬜ Pending | Cost control trap with OTel? |
| 15 | ⬜ Pending | Baggage in OTel — caution? |
| 16 | ⬜ Pending | OTel Kubernetes Operator value? |
| 17 | ⬜ Pending | What does OTel resource detection do? |
| 18 | ⬜ Pending | Troubleshooting missing spans between two microservices? |
| 19 | ⬜ Pending | Cardinality control via OTel? |
| 20 | ⬜ Pending | Why does async queue tracing break often? |
| 21 | ⬜ Pending | OTel Collector self-observability? |
| 22 | ⬜ Pending | OTel vs proprietary agents (Datadog/Dynatrace)? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `opentelemetry-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **OpenTelemetry** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
