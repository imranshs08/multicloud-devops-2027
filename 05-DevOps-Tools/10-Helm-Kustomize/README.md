# Helm & Kustomize — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W32` · **Topic Page:** [detail.html?topic=helm](../../detail.html?topic=helm) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `helm-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 40m total (27m at 1.5x). Chart templates/values, release upgrade/rollback, Kustomize base/overlays/configMapGenerator & when to pick Helm vs Kustomize.
- **Skip:** SKIP Helm v2 Tiller references (obsolete) and publishing public chart repos.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Helm Full | `14:15` | [TechWorld with Nana — Helm Tutorial for Beginners](https://www.youtube.com/watch?v=-ykwb1d0DXU) | — |
| 2 | ⬜ Pending | Kustomize Full | `10:48` | [Kustomize Overlays, Patches & configMapGenerator](https://www.youtube.com/watch?v=LWbbL3jZcgo) | — |
| 3 | ⬜ Pending | Helm vs Kustomize | `15:42` | [When to Use Helm vs Kustomize (Real Production)](https://www.youtube.com/watch?v=s1-dnYet5f8) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `helm-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=helm#quiz](../../detail.html?topic=helm#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why doesn't updating a ConfigMap restart pods using it as env vars? |
| 2 | ⬜ Pending | What does 'helm upgrade --install --atomic --timeout 5m' do? |
| 3 | ⬜ Pending | Helm vs Kustomize — when to pick which? |
| 4 | ⬜ Pending | How do you inspect final rendered YAML before applying? |
| 5 | ⬜ Pending | Values precedence order in Helm? |
| 6 | ⬜ Pending | How do Helm Hooks work? |
| 7 | ⬜ Pending | Why does 'helm upgrade' occasionally fail with 'another operation in progress'? |
| 8 | ⬜ Pending | Where does Helm 3 store release state? |
| 9 | ⬜ Pending | Helm Chart.yaml version vs appVersion? |
| 10 | ⬜ Pending | OCI Helm Registries? |
| 11 | ⬜ Pending | What does '_helpers.tpl' do? |
| 12 | ⬜ Pending | Difference between 'include' and 'template' in Helm? |
| 13 | ⬜ Pending | Kustomize Strategic Merge Patch vs JSON 6902 Patch? |
| 14 | ⬜ Pending | Kustomize configMapGenerator benefit? |
| 15 | ⬜ Pending | Preventing Helm deleting CRDs accidentally on uninstall? |
| 16 | ⬜ Pending | Why lint charts with 'helm lint' + 'kubeconform'? |
| 17 | ⬜ Pending | Handling Secrets in Helm safely? |
| 18 | ⬜ Pending | Helmfile — what problem does it solve? |
| 19 | ⬜ Pending | Kustomize 'components/' feature? |
| 20 | ⬜ Pending | What breaks when using 'lookup' function in Helm with Argo CD? |
| 21 | ⬜ Pending | How do you prevent drifting 'helm list' after manual kubectl edit? |
| 22 | ⬜ Pending | Kustomize 'images:' transformer? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `helm-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Helm & Kustomize** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
