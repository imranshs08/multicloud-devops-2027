# Vault & ESO Secrets — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W30–W31` · **Topic Page:** [detail.html?topic=vault](../../detail.html?topic=vault) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `vault-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 1h 21m total (54m at 1.5x). KV v2, K8s auth method, dynamic DB secrets/leases & External Secrets Operator (ESO) syncing to K8s Secrets.
- **Skip:** SKIP multi-region Vault Enterprise DR replication licensing labs.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Vault Full Course | `55:47` | [Code with Gauri — HashiCorp Vault + ESO in Kubernetes (55m)](https://www.youtube.com/watch?v=n92R7nUggss) | — |
| 2 | ⬜ Pending | ESO in K8s | `25:13` | [External Secrets Operator (ESO) with Vault / AWS SM / AKV](https://www.youtube.com/watch?v=EonWeoFPpvM) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `vault-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=vault#quiz](../../detail.html?topic=vault#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why is a base64 Kubernetes Secret in Git NOT encrypted? |
| 2 | ⬜ Pending | Static KV v2 secrets vs Dynamic Secrets in Vault? |
| 3 | ⬜ Pending | How does Vault Seal / Unseal work (and Auto-Unseal)? |
| 4 | ⬜ Pending | Vault Storage Backend: Raft vs Consul? |
| 5 | ⬜ Pending | Auth Methods: AppRole vs Kubernetes Auth vs OIDC/JWT? |
| 6 | ⬜ Pending | External Secrets Operator (ESO) vs Vault Agent Sidecar? |
| 7 | ⬜ Pending | What happens to an app if Vault goes down? |
| 8 | ⬜ Pending | Why enable Vault Audit Devices? |
| 9 | ⬜ Pending | Explain Vault Namespaces (Enterprise) vs Path-Based Isolation. |
| 10 | ⬜ Pending | KV v2 gotcha in HCL policies? |
| 11 | ⬜ Pending | What is Response Wrapping in Vault? |
| 12 | ⬜ Pending | Transit Secrets Engine (Encryption as a Service)? |
| 13 | ⬜ Pending | PKI Secrets Engine use case? |
| 14 | ⬜ Pending | Root Token hygiene rule? |
| 15 | ⬜ Pending | Why encrypt K8s etcd at rest even when using Vault/ESO? |
| 16 | ⬜ Pending | How does secret rotation avoid breaking running pods? |
| 17 | ⬜ Pending | AWS Secrets Manager vs SSM Parameter Store vs Vault? |
| 18 | ⬜ Pending | Secret mounted via K8s subPath — what breaks? |
| 19 | ⬜ Pending | What is Vault DR vs Performance Replication? |
| 20 | ⬜ Pending | Zero-trust secret retrieval in Terraform? |
| 21 | ⬜ Pending | How do you handle Vault Raft snapshots? |
| 22 | ⬜ Pending | Pod receives Vault 403 permission denied — checklist? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `vault-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Vault & ESO Secrets** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
