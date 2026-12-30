# Trivy + SBOM/cosign — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W27–W28` · **Topic Page:** [detail.html?topic=trivy](../../detail.html?topic=trivy) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `trivy-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 16m total (11m at 1.5x). Image/IaC CVE scanning (--exit-code 1 HIGH,CRIT), SBOM (CycloneDX) generation & keyless cosign signing in CI.
- **Skip:** SKIP manual spreadsheet vulnerability tracking and commercial scanner sales demos.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Trivy Scanning | `4:51` | [Trivy Container, IaC & SBOM Scanning Tutorial](https://www.youtube.com/watch?v=NO07gyp3utI) | — |
| 2 | ⬜ Pending | Supply Chain | `11:53` | [Sigstore cosign Keyless Image Signing Tutorial](https://www.youtube.com/watch?v=OqZlKbTRWOY) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `trivy-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=trivy#quiz](../../detail.html?topic=trivy#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Zero-day CVE drops today — how do SBOMs save hours of panic? |
| 2 | ⬜ Pending | What can Trivy scan beyond Docker images? |
| 3 | ⬜ Pending | How do you enforce a Trivy CI gate cleanly? |
| 4 | ⬜ Pending | What does '--ignore-unfixed' prevent? |
| 5 | ⬜ Pending | How does cosign keyless signing work? |
| 6 | ⬜ Pending | Why sign the immutable image digest (@sha256:...), not a tag? |
| 7 | ⬜ Pending | How do clusters block unsigned or vulnerable images at deploy time? |
| 8 | ⬜ Pending | Difference between syft and grype? |
| 9 | ⬜ Pending | Handling false-positive CVEs cleanly? |
| 10 | ⬜ Pending | Air-gapped Trivy scanning? |
| 11 | ⬜ Pending | Trivy IaC scan vs Checkov? |
| 12 | ⬜ Pending | What is SLSA provenance? |
| 13 | ⬜ Pending | Distroless + Trivy win? |
| 14 | ⬜ Pending | Should you scan images ONLY in CI or continuously post-deploy? |
| 15 | ⬜ Pending | CycloneDX vs SPDX SBOM formats? |
| 16 | ⬜ Pending | Trivy Operator inside Kubernetes? |
| 17 | ⬜ Pending | Why do base image updates sometimes matter more than code fixes? |
| 18 | ⬜ Pending | How do you cache Trivy DB in CI to avoid slowdowns/rate limits? |
| 19 | ⬜ Pending | What is VEX (Vulnerability Exploitability eXchange)? |
| 20 | ⬜ Pending | Difference between vulnerability scanning and runtime security? |
| 21 | ⬜ Pending | How do you convince dev teams not to hate Trivy gates? |
| 22 | ⬜ Pending | What does cosign verify check? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `trivy-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Trivy + SBOM/cosign** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
