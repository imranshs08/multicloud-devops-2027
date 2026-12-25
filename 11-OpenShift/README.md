# 🔴 11 — Red Hat OpenShift Container Platform (Month 7: Jun 28 – Jul 25, 2027)

> **Dedicated 4-Week Deep Dive (`W27–W30` · 80 Core Hours)** — Enterprise Kubernetes mastery covering **OCP 4.x internals, RHCOS, Operators/OLM, SCCs, Routes, OVN-Kubernetes, Tekton/GitOps, ROSA (AWS), ARO (Azure), Day-2 Ops & EX280-grade troubleshooting!**

---

## 📅 Weekly Breakdown
| Week | Dates (Mon – Sun) | Focus | Key Deliverable |
|------|-------------------|-------|-----------------|
| **W27** | Jun 28 – Jul 04, 2027 | OCP 4 Architecture, RHCOS, CRI-O, Operators/OLM, MCP, `oc` CLI, ROSA vs ARO | Local CRC / Red Hat Sandbox cluster + `oc` drills |
| **W28** | Jul 05 – Jul 11, 2027 | OAuth/IdP, RBAC, **SCCs (`restricted-v2`!)**, Routes (Edge/Re-encrypt/Passthrough), OVN-K8s & EgressIP | Fix non-root random-UID app + Re-encrypt Route |
| **W29** | Jul 12 – Jul 18, 2027 | BuildConfigs/S2I, Tekton/OpenShift GitOps, Quotas/LimitRanges, MachineSets, ODF/Storage, Upgrades & `must-gather` | `cluster-backup.sh` etcd backup + upgrade & debug lab |
| **W30** | Jul 19 – Jul 25, 2027 | **OCP-1 Enterprise Capstone** + **2 Timed EX280-Grade Hands-On Mocks** + Resume/LinkedIn update | Full 3-tier OCP app + GitOps + User-Workload Monitoring |

## 🎥 Free Direct YouTube Course & Live Sandbox
- **Full Course (4h+):** [TekNeed — OpenShift Container Platform Course (DO280/EX280)](https://www.youtube.com/watch?v=7prd-nSw-IU)
- **EX280 Labs:** [Secure Route Lab](https://www.youtube.com/watch?v=DHKIgK_9Wmw) · [EX280 StorageClass Lab](https://www.youtube.com/watch?v=dt7DrIEP7QQ) · [All OpenShift Q&As](../detail.html?topic=openshift)
- **Free Live Cluster:** [Red Hat Developer Sandbox](https://developers.redhat.com/developer-sandbox) · Local: **OpenShift Local (CRC)**
- **Official Docs:** Red Hat OpenShift Container Platform Docs (`docs.redhat.com` — *allowed during EX280!*)

## 🔥 Vanilla Kubernetes vs. Red Hat OpenShift (Know Cold!)
| Capability | Vanilla Kubernetes (EKS/AKS) | Red Hat OpenShift (OCP / ROSA / ARO) |
|------------|------------------------------|--------------------------------------|
| Node OS & Runtime | Ubuntu/RHEL/AL2 + `containerd` | **RHCOS** (immutable!) + **CRI-O** |
| CLI | `kubectl` | **`oc`** (superset of `kubectl`!) |
| Namespace | `Namespace` | **Project** (adds annotations, quotas, isolation) |
| External Exposure | Ingress / Gateway API | **Routes** (HAProxy Router — Edge, Re-encrypt, Passthrough) |
| Pod Security | Pod Security Admission (PSA) | **SCCs** (random UID by default via `restricted-v2`!) |
| Lifecycle & Add-ons | Manual / Helm | **Operators & OLM** + **ClusterOperators** (`oc get co`) |
| OS Config Changes | Manual / Packer / ASG | **MachineConfigOperator (`mcp`)** + rolling reboots |
| CI/CD & GitOps | Jenkins / GH Actions / Argo CD | **OpenShift Pipelines (Tekton)** + **OpenShift GitOps (Argo CD)** |
| Built-in Registry | External (ECR / ACR / Harbor) | **Internal Integrated Registry** + **ImageStreams** |
