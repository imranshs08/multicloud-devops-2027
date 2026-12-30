# Apache Maven — Mastery Tracker & Resource Checklist

> **Domain:** SCM & CI/CD · **Weeks:** `W24` · **Topic Page:** [detail.html?topic=maven](../../detail.html?topic=maven) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `maven-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 33m total (22m at 1.5x). pom.xml structure, build lifecycle (clean/compile/test/package/install), SNAPSHOT vs RELEASE, .m2 caching & multi-module parent POM.
- **Skip:** SKIP Java Spring coding internals, Swing/UI plugins, and custom Mojo plugin authoring.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Crash Course | `26:07` | [Maven Crash Course — Lifecycle, pom.xml & Dependencies](https://www.youtube.com/watch?v=Xatr8AZLOsE) | — |
| 2 | ⬜ Pending | CI Caching | `7:03` | [Karpado — Maven Multi-Module Project & Parent POM (7m)](https://www.youtube.com/watch?v=cA-y_iJAiOQ) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `maven-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=maven#quiz](../../detail.html?topic=maven#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | SNAPSHOT vs RELEASE versions — why never deploy SNAPSHOT to prod? |
| 2 | ⬜ Pending | Exact Maven build lifecycle order? |
| 3 | ⬜ Pending | What are GAV coordinates? |
| 4 | ⬜ Pending | Difference between 'mvn install' and 'mvn deploy'? |
| 5 | ⬜ Pending | Explain Maven dependency scopes. |
| 6 | ⬜ Pending | How does Maven resolve transitive version conflicts? |
| 7 | ⬜ Pending | <dependencies> vs <dependencyManagement>? |
| 8 | ⬜ Pending | How do you speed up slow Maven CI builds? |
| 9 | ⬜ Pending | Why use Nexus or Artifactory in enterprises? |
| 10 | ⬜ Pending | Where do registry credentials live (never in pom.xml!)? |
| 11 | ⬜ Pending | Surefire vs Failsafe plugins? |
| 12 | ⬜ Pending | What is a fat/uber JAR (shade/assembly plugin)? |
| 13 | ⬜ Pending | What causes 'mvn clean' to still leave broken cache issues? |
| 14 | ⬜ Pending | Multi-module Maven project advantage? |
| 15 | ⬜ Pending | Maven Profiles (-P prod) — pros & risks? |
| 16 | ⬜ Pending | Difference between Maven Wrapper (./mvnw) and global mvn? |
| 17 | ⬜ Pending | How do you skip tests safely vs skip compiling tests? |
| 18 | ⬜ Pending | Why run 'mvn -B' (batch mode) in CI pipelines? |
| 19 | ⬜ Pending | What is OWASP Dependency-Check / Trivy on Maven? |
| 20 | ⬜ Pending | Why does Maven download the internet on a fresh Docker build? |
| 21 | ⬜ Pending | What is the effective POM? |
| 22 | ⬜ Pending | Maven vs Gradle at a glance? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `maven-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Apache Maven** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
