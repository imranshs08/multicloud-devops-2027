# Red Hat OpenShift — Mastery Tracker & Resource Checklist

> **Domain:** Containers & K8s · **Weeks:** `W44–W48` · **Topic Page:** [detail.html?topic=openshift](../../detail.html?topic=openshift) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 4** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `openshift-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 4h 37m total (TekNeed DO280/EX280 4h 08m + Route lab 4:04 + StorageClass 23:52; 3h 04m at 1.5x) + Red Hat Developer Sandbox. TekNeed DO280/EX280 full course (architecture, oc CLI, SCC restricted-v2, Routes/OAuth, Projects/RBAC, Operators, MachineConfigs) + EX280 lab videos + Red Hat Developer Sandbox.
- **Skip:** SKIP bare-metal UPI disconnected installation on first pass (read architecture conceptually).

## Resource Tracker (0 / 4 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | OpenShift 4 Core | `4h 08m` | [TekNeed — OpenShift Container Platform Full Course (DO280/EX280, 4h)](https://www.youtube.com/watch?v=7prd-nSw-IU) | — |
| 2 | ⬜ Pending | SCCs & Routes | `4:04` | [Chayan Deokar — EX280 Lab: Configure a Secure OpenShift Route](https://www.youtube.com/watch?v=DHKIgK_9Wmw) | — |
| 3 | ⬜ Pending | EX280 Day-2 Ops | `23:52` | [kubernetesWay — Red Hat EX280 StorageClass & Exam Prep (23m)](https://www.youtube.com/watch?v=dt7DrIEP7QQ) | — |
| 4 | ⬜ Pending | Free Live Cluster · Interactive Web | `—` | [Red Hat Developer Sandbox (Free OpenShift Cluster)](https://developers.redhat.com/developer-sandbox) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `openshift-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=openshift#quiz](../../detail.html?topic=openshift#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Official Nginx Docker Hub image crashes with Permission Denied on OpenShift — why & right fix? |
| 2 | ⬜ Pending | What does OpenShift add over vanilla Kubernetes? |
| 3 | ⬜ Pending | Explain the 3 OpenShift Route TLS termination modes. |
| 4 | ⬜ Pending | Why shouldn't you SSH into RHCOS nodes to edit /etc files? |
| 5 | ⬜ Pending | First 3 commands when troubleshooting an OCP cluster? |
| 6 | ⬜ Pending | Worker node stuck NotReady / won't join cluster? |
| 7 | ⬜ Pending | SCCs vs Kubernetes Pod Security Admission (PSA)? |
| 8 | ⬜ Pending | What is a Project vs a Namespace in OpenShift? |
| 9 | ⬜ Pending | What does 'oc debug node/<node>' do? |
| 10 | ⬜ Pending | Explain Operator Lifecycle Manager (OLM) resources. |
| 11 | ⬜ Pending | ROSA vs ARO vs self-managed OCP? |
| 12 | ⬜ Pending | IPI vs UPI installation? |
| 13 | ⬜ Pending | How do you back up & restore etcd in OpenShift 4? |
| 14 | ⬜ Pending | What is 'oc adm must-gather'? |
| 15 | ⬜ Pending | OVN-Kubernetes vs legacy OpenShift SDN? |
| 16 | ⬜ Pending | What is an EgressIP in OpenShift? |
| 17 | ⬜ Pending | DeploymentConfig (DC) vs Deployment? |
| 18 | ⬜ Pending | BuildConfig & S2I (Source-to-Image)? |
| 19 | ⬜ Pending | Why designate dedicated Infra Nodes in OpenShift? |
| 20 | ⬜ Pending | Cluster upgrade stuck mid-rollout — top causes? |
| 21 | ⬜ Pending | What is ImageStream & why do enterprises use it? |
| 22 | ⬜ Pending | User-Workload Monitoring in OpenShift? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `openshift-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Red Hat OpenShift** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
