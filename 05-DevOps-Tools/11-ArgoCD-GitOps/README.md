# Argo CD (GitOps) — Mastery Tracker & Resource Checklist

> **Domain:** SCM & CI/CD · **Weeks:** `W33` · **Topic Page:** [detail.html?topic=argocd](../../detail.html?topic=argocd) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `argocd-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 1h 43m total (1h 08m at 1.5x). Pull-based GitOps sync, self-heal/prune, App-of-Apps/ApplicationSets, multi-env Helm+Kustomize & Argo Rollouts canary.
- **Skip:** SKIP manual kubectl apply CD pipelines and UI-only app creation.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Full Tutorial | `47:53` | [TechWorld with Nana — Argo CD Tutorial for Beginners](https://www.youtube.com/watch?v=MeU5_k9ssrs) | — |
| 2 | ⬜ Pending | Multi-Env GitOps | `32:07` | [Kustomize + Helm + Argo CD — Multi-Env GitOps Guide (32m)](https://www.youtube.com/watch?v=xJLmUKy-v8M) | — |
| 3 | ⬜ Pending | Canary Rollouts | `23:25` | [Argo Rollouts Canary & Automated Prometheus Rollback](https://www.youtube.com/watch?v=cYr7jpw4WWs) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `argocd-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=argocd#quiz](../../detail.html?topic=argocd#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why is Pull-based GitOps (Argo CD) more secure than Push CI/CD? |
| 2 | ⬜ Pending | What happens when someone runs 'kubectl delete deploy api' in prod? |
| 3 | ⬜ Pending | Difference between prune: true and selfHeal: true? |
| 4 | ⬜ Pending | Break-glass emergency procedure with selfHeal enabled? |
| 5 | ⬜ Pending | App-of-Apps pattern vs ApplicationSet? |
| 6 | ⬜ Pending | Sync Waves & Sync Hooks — real use case? |
| 7 | ⬜ Pending | OutOfSync vs Degraded health status? |
| 8 | ⬜ Pending | How does Argo CD detect noisy defaulting fields causing perpetual OutOfSync? |
| 9 | ⬜ Pending | Why NOT track spec.replicas in Git when HPA is enabled? |
| 10 | ⬜ Pending | Argo Rollouts vs standard K8s Deployment? |
| 11 | ⬜ Pending | How do you manage Secrets in GitOps safely? |
| 12 | ⬜ Pending | GitOps folder structure for multi-env (dev/staging/prod)? |
| 13 | ⬜ Pending | How does Argo CD authenticate to private Git repos? |
| 14 | ⬜ Pending | Argo CD Image Updater — caution for prod? |
| 15 | ⬜ Pending | Multi-cluster Argo CD architecture? |
| 16 | ⬜ Pending | AppProject RBAC — why create one per team? |
| 17 | ⬜ Pending | How do you speed up Argo CD syncs vs polling delay? |
| 18 | ⬜ Pending | Helm + Argo CD — how does rendering work? |
| 19 | ⬜ Pending | What does 'Replace' vs 'Server-Side Apply' help with? |
| 20 | ⬜ Pending | Troubleshooting 'ComparisonError' on an Application? |
| 21 | ⬜ Pending | How do you handle CRDs ordering in GitOps? |
| 22 | ⬜ Pending | GitOps drift alert vs auto-heal in regulated prod? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `argocd-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Argo CD (GitOps)** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
