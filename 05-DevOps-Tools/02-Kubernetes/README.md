# Kubernetes (CKA) — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W10–W15, W22` · **Topic Page:** [detail.html?topic=kubernetes](../../detail.html?topic=kubernetes) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 4** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `kubernetes-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: Nana K8s Full Course (3h 36m) + etcd Lab (6:41) = 3h 44m core (2h 29m at 1.5x). Veeramalla DevOps Zero to Hero playlist is 37h 43m (59v — watch K8s Days only, NOT all 59!). Architecture/etcd, Pods/Deploy/STS/DS, Services/Ingress/NetworkPolicy, RBAC, probes/QoS, Helm/troubleshooting & CKA etcd backup/restore. Practice daily on Killercoda.
- **Skip:** SKIP building clusters from scratch with raw certs (Kubernetes the Hard Way) until after CKA.

## Resource Tracker (0 / 4 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Visual Complete | `3h 36m` | [TechWorld with Nana — Kubernetes Full Course](https://www.youtube.com/watch?v=X48VuDVv0do) | — |
| 2 | ⬜ Pending | Playlist · DevOps | `59v (37h 43m)` | [Abhishek Veeramalla — DevOps Zero to Hero (K8s Days)](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIKMhk8WhzN1pYoJ1YU8Csa) | — |
| 3 | ⬜ Pending | CKA Prep | `6:41` | [DevOpsCertification — CKA etcd Backup & Restore Lab](https://www.youtube.com/watch?v=idGboAZpniE) | — |
| 4 | ⬜ Pending | Free Browser Labs · Interactive Web | `—` | [Killercoda — Free Interactive K8s Scenarios](https://killercoda.com/) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `kubernetes-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=kubernetes#quiz](../../detail.html?topic=kubernetes#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | readinessProbe vs livenessProbe — how does a bad livenessProbe cause an outage? |
| 2 | ⬜ Pending | Why is etcd always deployed with an odd number of nodes (3 or 5)? |
| 3 | ⬜ Pending | CPU limit hit vs Memory limit hit? |
| 4 | ⬜ Pending | Step-by-step CrashLoopBackOff debugging? |
| 5 | ⬜ Pending | Pod stuck in Pending — top 4 causes? |
| 6 | ⬜ Pending | Deployment vs StatefulSet vs DaemonSet? |
| 7 | ⬜ Pending | ClusterIP vs NodePort vs LoadBalancer vs Headless (None)? |
| 8 | ⬜ Pending | Why is a NetworkPolicy tricky when you apply the very first one? |
| 9 | ⬜ Pending | How does PodDisruptionBudget (PDB) protect HA? |
| 10 | ⬜ Pending | QoS classes: Guaranteed vs Burstable vs BestEffort? |
| 11 | ⬜ Pending | How does CoreDNS resolve services across namespaces? |
| 12 | ⬜ Pending | Taints/Tolerations vs Node Affinity? |
| 13 | ⬜ Pending | Rolling update maxSurge & maxUnavailable for zero downtime? |
| 14 | ⬜ Pending | Why add 'preStop: sleep 5' before shutdown? |
| 15 | ⬜ Pending | PV Reclaim Policy: Retain vs Delete + WaitForFirstConsumer? |
| 16 | ⬜ Pending | How do you restore an etcd snapshot cleanly? |
| 17 | ⬜ Pending | Correct kubeadm minor upgrade sequence? |
| 18 | ⬜ Pending | How does HPA calculate desired replicas? |
| 19 | ⬜ Pending | RBAC check command to test permissions instantly? |
| 20 | ⬜ Pending | Ingress vs Gateway API? |
| 21 | ⬜ Pending | Static Pod vs regular Pod? |
| 22 | ⬜ Pending | Why does ImagePullBackOff happen in private ECR/ACR? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `kubernetes-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Kubernetes (CKA)** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
