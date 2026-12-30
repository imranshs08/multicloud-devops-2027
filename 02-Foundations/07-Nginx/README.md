# Nginx Reverse Proxy — Mastery Tracker & Resource Checklist

> **Domain:** Foundations · **Weeks:** `W23` · **Topic Page:** [detail.html?topic=nginx](../../detail.html?topic=nginx) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `nginx-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 2h 37m total (1h 45m at 1.5x). server/location/upstream blocks, proxy_pass, X-Forwarded-For/Proto, TLS termination, rate limiting & zero-downtime reload.
- **Skip:** SKIP static HTML styling demos and WordPress/PHP-FPM deep dives.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Architecture Deep Dive | `2h 01m` | [Hussein Nasser — NGINX Crash Course & Internals](https://www.youtube.com/watch?v=hcw-NjOh8r0) | — |
| 2 | ⬜ Pending | Reverse Proxy + TLS | `36:30` | [JasCloudTech — Nginx Reverse Proxy, LB, HTTPS & Rate Limiting](https://www.youtube.com/watch?v=uFf-y7p9-Ok) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `nginx-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=nginx#quiz](../../detail.html?topic=nginx#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | App logs show every user IP as 127.0.0.1 behind Nginx — fix? |
| 2 | ⬜ Pending | How do you apply an Nginx config change with zero dropped requests? |
| 3 | ⬜ Pending | Why does Nginx return 502 Bad Gateway? |
| 4 | ⬜ Pending | Why does Nginx return 504 Gateway Timeout? |
| 5 | ⬜ Pending | Difference between proxy_pass with vs without trailing slash? |
| 6 | ⬜ Pending | How does upstream keepalive cut latency? |
| 7 | ⬜ Pending | Explain limit_req_zone burst & nodelay. |
| 8 | ⬜ Pending | Forward proxy vs Reverse proxy? |
| 9 | ⬜ Pending | What is TLS termination vs TLS passthrough? |
| 10 | ⬜ Pending | Why can uploading a 20 MB file return HTTP 413? |
| 11 | ⬜ Pending | Nginx location matching priority order? |
| 12 | ⬜ Pending | How do you serve a SPA (React/Vue) without 404 on page refresh? |
| 13 | ⬜ Pending | How do you hide Nginx version numbers for security hardening? |
| 14 | ⬜ Pending | Why set X-Forwarded-Proto $scheme? |
| 15 | ⬜ Pending | Event-driven Nginx vs Apache prefork? |
| 16 | ⬜ Pending | How do you enable passive health checks in OSS Nginx? |
| 17 | ⬜ Pending | What is worker_connections × worker_processes? |
| 18 | ⬜ Pending | How do you return custom JSON on 502/503/504 maintenance pages? |
| 19 | ⬜ Pending | Why do WebSockets fail behind Nginx? |
| 20 | ⬜ Pending | How do you enable gzip/brotli without hurting CPU? |
| 21 | ⬜ Pending | How does stale-while-revalidate caching protect uptime? |
| 22 | ⬜ Pending | How do you rotate Nginx logs cleanly? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `nginx-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Nginx Reverse Proxy** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
