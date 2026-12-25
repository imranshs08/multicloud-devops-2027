# 🔴 11 — Red Hat OpenShift Container Platform (Months 10–11: Oct 25 – Nov 28, 2027)

> **Dedicated 5-Week Deep Dive (`W44–W48` · 100 Core Hours · EX280-Ready!)** — Complete OCP 4.x mastery!

---

## 📅 Weekly Breakdown (100 Hours)
| Week | Dates (Mon – Sun) | Focus | Key Deliverable |
|------|-------------------|-------|-----------------|
| **W44** | Oct 25 – Oct 31, 2027 | OCP 4 Arch, RHCOS, CRI-O, Operators/OLM, MCP, `oc` CLI, ROSA vs ARO | Sandbox / CRC cluster + `oc` drills |
| **W45** | Nov 01 – Nov 07, 2027 | OAuth/IdP, RBAC, **SCCs (`restricted-v2`!)**, Routes (Edge/Re-encrypt), OVN-K8s | Non-root random-UID + Re-encrypt Route |
| **W46** | Nov 08 – Nov 14, 2027 | BuildConfigs/S2I, Tekton Pipelines, OpenShift GitOps (Argo CD), Quotas/LimitRanges | Tekton → GitOps pipeline live |
| **W47** | Nov 15 – Nov 21, 2027 | ODF/Ceph Storage, MachineSets, Upgrades, `cluster-backup.sh`, CSRs & `must-gather` | Storage + Day-2 debug lab |
| **W48** | Nov 22 – Nov 28, 2027 | **OCP-1 Enterprise Capstone** + **2 Timed EX280 Mocks** + Final Career Update | Full 3-tier OCP app + optional EX280 |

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
