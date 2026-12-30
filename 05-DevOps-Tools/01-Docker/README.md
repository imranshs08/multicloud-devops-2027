# Docker — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W09, W28` · **Topic Page:** [detail.html?topic=docker](../../detail.html?topic=docker) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `docker-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 3h 17m total (2h 11m at 1.5x). Namespaces/cgroups, Dockerfile layers & caching, exec-form CMD (SIGTERM!), volumes/networks, multi-stage & non-root distroless builds.
- **Skip:** SKIP Docker Swarm deeply (read 10-min overview only) and Docker Desktop GUI fluff.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Visual & Clear | `2h 46m` | [TechWorld with Nana — Docker Tutorial for Beginners](https://www.youtube.com/watch?v=3c-iBn73dDE) | — |
| 2 | ⬜ Pending | Multi-Stage & Prod | `31:30` | [Abhishek Veeramalla — Multi-Stage Docker Builds & Distroless](https://www.youtube.com/watch?v=yyJrZgoNal0) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `docker-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=docker#quiz](../../detail.html?topic=docker#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Container hangs 10s on 'docker stop' then dies with exit 137 — why? |
| 2 | ⬜ Pending | How is a container different from a VM? |
| 3 | ⬜ Pending | Explain dockerd → containerd → runc. |
| 4 | ⬜ Pending | CMD vs ENTRYPOINT? |
| 5 | ⬜ Pending | COPY vs ADD in Dockerfile? |
| 6 | ⬜ Pending | Why chain 'apt-get update && apt-get install ... && rm -rf /var/lib/apt/lists/*' in 1 RUN? |
| 7 | ⬜ Pending | How do multi-stage builds slash image size & attack surface? |
| 8 | ⬜ Pending | Copied .env or .git into image then deleted it — safe? |
| 9 | ⬜ Pending | Why NEVER use ':latest' in production? |
| 10 | ⬜ Pending | User-defined bridge network vs default bridge? |
| 11 | ⬜ Pending | Named Volume vs Bind Mount vs tmpfs? |
| 12 | ⬜ Pending | docker exec vs docker attach? |
| 13 | ⬜ Pending | ARG vs ENV in Dockerfile? |
| 14 | ⬜ Pending | Why run containers as a non-root USER? |
| 15 | ⬜ Pending | What does EXPOSE 8080 actually do? |
| 16 | ⬜ Pending | Layer cache optimization rule in Dockerfile? |
| 17 | ⬜ Pending | Container runs out of disk — what do you inspect? |
| 18 | ⬜ Pending | Read-only root filesystem (--read-only) — how do apps write /tmp? |
| 19 | ⬜ Pending | Multi-arch images (amd64 + arm64 Graviton)? |
| 20 | ⬜ Pending | Docker Compose depends_on gotcha? |
| 21 | ⬜ Pending | Why drop Linux capabilities (--cap-drop=ALL)? |
| 22 | ⬜ Pending | What is OverlayFS Copy-on-Write (CoW)? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `docker-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Docker** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
