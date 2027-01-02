# Microsoft Azure — Mastery Tracker & Resource Checklist

> **Domain:** Cloud · **Weeks:** `W04–W08, W22` · **Topic Page:** [detail.html?topic=azure](../../detail.html?topic=azure) · **Last Synced:** `2027-01-02`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **10 / 10 gates** | ✅ Complete | [azure-notes.md](azure-notes.md) + 4 dark-mode diagrams (AZ-104 Hierarchy, W04 Entra/RBAC/KV, W05 VMs/Storage/AppSvc & W06 VNet/NSG/FW/AppGW) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time (all 3 playlists = 87h 25m — DO NOT watch all 3 inside 100h!): Pick ONE primary — John Savill Master Class v2/v3 (23h 47m, 13v) OR Veeramalla Zero to Hero (21h 44m, 30v) — and use AZ-104 Study List (41h 54m, 30v) only for exam weak spots. John Savill Master Class v3 ONLY for: Entra ID/RBAC, VNets/Peering/NSG, VMs/VMSS, Storage, Key Vault, Monitor, AKS & ARM/Bicep. Use AZ-104 Study List for exam revision.
- **Skip:** SKIP duplicate beginner intros and Azure Synapse/IoT/Gaming/Media services.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Playlist · Gold Standard | `13v (23h 47m)` | [John Savill — Azure Master Class v3](https://www.youtube.com/playlist?list=PLlVtbbG169nGccbp8VSpAozu3w9xSQJoY) | — |
| 2 | ⬜ Pending | Playlist · Exam Prep | `30v (41h 54m)` | [John Savill — AZ-104 Study List](https://www.youtube.com/playlist?list=PLlVtbbG169nGlGPWs9xaLKT1KfwqREHbs) | — |
| 3 | ⬜ Pending | Playlist · DevOps Focus | `30v (21h 43m)` | [Abhishek Veeramalla — Azure Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIcxgCUyBHVOcWs0Krjx9xR) | — |

## Deep Study Notes (10-Point Gold-Standard Gate — Complete ✅)
- Target file: `azure-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [x] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [x] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=azure#quiz](../../detail.html?topic=azure#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Contributor can manage a Storage Account, yet Entra ID blob reads return 403. Why? |
| 2 | ⬜ Pending | Management Group vs Subscription vs Resource Group? |
| 3 | ⬜ Pending | Azure Policy vs RBAC? |
| 4 | ⬜ Pending | Resource Locks vs RBAC Owner? |
| 5 | ⬜ Pending | Service Principal vs Managed Identity? |
| 6 | ⬜ Pending | Availability Set vs Availability Zone vs Paired Regions? |
| 7 | ⬜ Pending | Why can't A talk to C when A↔B and B↔C VNets are peered? |
| 8 | ⬜ Pending | How are NSGs evaluated on a VM? |
| 9 | ⬜ Pending | Service Endpoint vs Private Endpoint (Private Link)? |
| 10 | ⬜ Pending | What causes SNAT port exhaustion and how do you fix it? |
| 11 | ⬜ Pending | Azure Firewall rule processing order? |
| 12 | ⬜ Pending | Azure Load Balancer vs Application Gateway vs Front Door? |
| 13 | ⬜ Pending | What is AGIC vs Application Gateway for Containers (AGC)? |
| 14 | ⬜ Pending | How do you rescue a Linux VM locked out by a bad sshd_config or ufw rule? |
| 15 | ⬜ Pending | Deleting an Azure VM left charges behind — why? |
| 16 | ⬜ Pending | Blob Storage LRS vs ZRS vs GRS vs GZRS? |
| 17 | ⬜ Pending | Moving a Blob from Archive to Hot fails immediately — why? |
| 18 | ⬜ Pending | User Delegation SAS vs Service SAS vs Account SAS? |
| 19 | ⬜ Pending | Why do ISP networks block mounting Azure Files via SMB? |
| 20 | ⬜ Pending | App Service Slot Swap accidentally broke production DB config — why? |
| 21 | ⬜ Pending | Key Vault soft-delete vs purge protection? |
| 22 | ⬜ Pending | Basic KQL query to find top 10 noisy containers in Log Analytics? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Complete the live hands-on Azure portfolio projects: [AZ-4 (W04)](../../07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault/README.md), [AZ-1 (W05)](../../07-Projects-Portfolio/azure/az-01-vms-avset-advisor/README.md), and [AZ-2 (W05)](../../07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer/README.md).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Microsoft Azure** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
