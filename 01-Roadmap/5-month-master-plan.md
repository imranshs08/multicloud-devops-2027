# 📅 7-Month (30-Week) Realistic Master Plan — Multi-Cloud, 5-YOE DevOps & Red Hat OpenShift

> **Upgraded to 7 Months (`30 Weeks · 600 Core Hours`)** — adds a **dedicated Month 7 (`W27–W30`) for Red Hat OpenShift 4 (EX280-grade deep dive!)**
> **Start:** Mon **Dec 28, 2026** | **End:** Sun **Jul 25, 2027** | **Duration:** **30 Weeks (600 Core Hours)**
> **Locked Clock Schedule:** Mon–Fri **`08:00–10:00 AM`** (10 h/wk) · Sat–Sun **`08:00–10:00 AM` & `08:00–11:00 PM`** (10 h/wk)
> **Companions:** [weekly-must-know-concepts.md](weekly-must-know-concepts.md) · [course-resources-guide.md](course-resources-guide.md) · [syllabus-tracker.md](syllabus-tracker.md)

---

## 🧭 Schedule Overview (Why 7 Months Beats Cramming!)
Adding **GitOps (Argo CD), Helm & Kustomize, GitHub Actions + OIDC, DevSecOps (SonarQube, Gitleaks, SBOM/cosign, Vault/ESO), 3-Pillar Observability (Loki/Fluent Bit + OpenTelemetry/Tempo), Nginx, DB Ops for SREs, SRE/DORA/FinOps — plus a dedicated Month 7 for Red Hat OpenShift 4 (`W27–W30`)** — keeps **`20 hrs/wk` sustainable (`600 core hrs`)** with zero burnout!

| Month | Weeks | Dates | Focus | Hours | Key Gate |
|-------|-------|-------|-------|-------|----------|
| **Month 1** | W01–W04 | Dec 28, 2026 – Jan 24, 2027 | Hardware, Networking/CIDR, Linux (21 mods / 70+ cmds), **Nginx basics**, Git/GitHub, GitLab CI, Maven | 80 h | Mock #1 (≥80%) + GitLab/Maven Capstone |
| **Month 2** | W05–W08 | Jan 25 – Feb 21, 2027 | **AWS Solutions Architect** (32 mods, AWS-1 → AWS-4) + **DB Ops for SREs** | 80 h | Mock #2 SAA-style (≥75%) + $0 idle bill |
| **Month 3** | W09–W12 | Feb 22 – Mar 21, 2027 | **Microsoft Azure** (30 mods, AZ-1 → AZ-4) + AWS↔Azure Matrix | 80 h | Mock #3 AZ-104 (≥78%) |
| **Month 4** | W13–W17 | Mar 22 – Apr 25, 2027 | **Terraform**, **Jenkins + GitHub Actions + OIDC**, **Docker + Trivy + SBOM/cosign**, **Ansible**, **DevSecOps (SonarQube, Gitleaks, Vault/ESO)** | 100 h | 🎯 **AZ-104 (Apr 4)** + Projects #5, #6, #8 |
| **Month 5** | W18–W21 | Apr 26 – May 23, 2027 | **Kubernetes (CKA)**, **Helm + Kustomize + Argo CD (GitOps)**, **Python + Boto3 + Flask**, **3-Pillar Observability (Prom + Grafana + Loki + OTel) + SRE/DORA + FinOps** | 80 h | Projects #7 (EKS/AKS) · **Warm Outreach (May 3)** |
| **Month 6** | W22–W26 | May 24 – Jun 27, 2027 | **GenAI/RAG/Streamlit Capstone**, **CKA Final Sprint & Exam**, **4 Tech Mocks + System Design + Service Mesh/eBPF**, **Blank-File Drills & Offer Pipeline** | 100 h | **Full Apps (May 24)** · 🎯 **CKA (Jun 6)** |
| **Month 7** | W27–W30 | Jun 28 – Jul 25, 2027 | **🔴 Red Hat OpenShift Container Platform (OCP 4) Deep Dive:** RHCOS, Operators/OLM, `oc`, SCCs, Routes, OVN-K8s, Tekton/GitOps, ODF, Upgrades, `must-gather`, ROSA/ARO & **EX280 Drills** | 80 h | **🏆 OCP-1 Capstone** · Optional **EX280** |

---

## 🧱 MONTH 1 (W01–W04 · Dec 28, 2026 – Jan 24, 2027 · 80 h)
- **W01 (`Mon Dec 28, 2026 – Sun Jan 03, 2027`):** Hardware (CPU/RAM/NVMe/RAID/BIOS) + Networking/CIDR/OSI/DNS/TLS + Linux M01–M06 · Soft Skills #1
- **W02 (`Mon Jan 04 – Sun Jan 10, 2027`):** Linux Admin, Storage/LVM/fstab, Packages, Disk/Inodes/Logrotate (M07–M14) + **Nginx reverse proxy basics** (TLS, upstream, `X-Forwarded-For`, rate limit) · Resume #1
- **W03 (`Mon Jan 11 – Sun Jan 17, 2027`):** Linux Permissions, Defensive Bash, Processes/Signals, SSH, `awk`/`sed`, Debugging (M15–M21) + Git & GitHub (M01–M09) · RCA post-mortem
- **W04 (`Mon Jan 18 – Sun Jan 24, 2027`):** **GitLab CI/CD** (M01–M12) + **Maven** (M01–M06) + Multi-stage `.gitlab-ci.yml` Maven Capstone · **🔥 Mock Test #1 (≥80%)**

## ☁️ MONTH 2 (W05–W08 · Jan 25 – Feb 21, 2027 · 80 h)
- **W05 (`Mon Jan 25 – Sun Jan 31, 2027`):** AWS M01–M11 (IAM/IMDSv2, EC2, S3, CLI, AMI/EBS/EFS) + **🏆 AWS-1** (Static Site S3+CF+R53+ACM)
- **W06 (`Mon Feb 01 – Sun Feb 07, 2027`):** AWS M12–M18 (VPC, Peering/TGW/NAT/NACL, ELB, ASG, Route 53, SNS/SQS) + **🏆 AWS-2** & **AWS-3**
- **W07 (`Mon Feb 08 – Sun Feb 14, 2027`):** AWS M19–M25 (Lambda, CloudWatch, CloudTrail, CloudFront, RDS, DynamoDB, Beanstalk) + **DB Ops for SREs** (RDS Proxy/pooling, slow queries, **tested backup restore!**, expand-and-contract migrations) + **🏆 AWS-4** (3-Tier Multi-AZ)
- **W08 (`Mon Feb 15 – Sun Feb 21, 2027`):** AWS M26–M32 (Inspector, WAF/Shield, KMS, Billing, Org/SCP, ECS, EKS) + **🔥 Mock Test #2 (AWS SAA 65 Qs ≥75%)** + $0 idle bill audit

## 🔷 MONTH 3 (W09–W12 · Feb 22 – Mar 21, 2027 · 80 h)
- **W09 (`Mon Feb 22 – Sun Feb 28, 2027`):** Azure M01–M08 (MG/Sub/RG, Budgets, RBAC, Entra ID/MI, MFA, Key Vault) + **🏆 AZ-4**
- **W10 (`Mon Mar 01 – Sun Mar 07, 2027`):** Azure M09–M16 (VMs/Bastion, Storage/Redundancy, Disks, Pricing, DNS, Watcher, VMSS, App Service) + **🏆 AZ-1 & AZ-2** · *(Optional: AWS SAA-C03)*
- **W11 (`Mon Mar 08 – Sun Mar 14, 2027`):** Azure M17–M23 (VNet, Peering, NSG/ASG, NAT GW, Firewall, LB, AppGW+WAF/AGC) + **🏆 AZ-3**
- **W12 (`Mon Mar 15 – Sun Mar 21, 2027`):** Azure M24–M30 (Traffic Mgr, CDN, Images, MySQL Flex, Monitor/KQL, Storage Sec, File Mounts) + **AWS↔Azure 30-Service Matrix** + **🔥 Mock Test #3 (AZ-104 ≥78%)**

## ⚙️ MONTH 4 (W13–W17 · Mar 22 – Apr 25, 2027 · 100 h)
- **W13 (`Mon Mar 22 – Sun Mar 28, 2027`):** **Terraform** (M01–M18: state, remote lock, `for_each`, workspaces, modules, drift/import, `tflint`/`checkov`) + **🏆 AWS-8 & AZ-8** · AZ-104 Mock #2
- **W14 (`Mon Mar 29 – Sun Apr 04, 2027`):** **Jenkins** (Declarative `Jenkinsfile`, Controller/Agents, webhooks — *skip deep Matrix/Scripted Groovy!*) + **GitHub Actions Lab** (reusable workflows, matrix, environments, **OIDC keyless auth to AWS/Azure!**) + **🏆 AWS-5 & AZ-6** · **🎯 AZ-104 Exam (Sun Apr 4)**
- **W15 (`Mon Apr 05 – Sun Apr 11, 2027`):** **Docker** (M01–M18: namespaces/cgroups, multi-stage distroless, non-root, Compose, ECR/ACR — *skip Swarm!*) + **Trivy CVE gate** + **SBOM (`syft`) & `cosign` image signing** + **🏆 AWS-6 & AZ-5**
- **W16 (`Mon Apr 12 – Sun Apr 18, 2027`):** **Ansible** (M01–M18: Roles, Jinja2, Vault, Galaxy, dynamic inventory, `changed=0` idempotency, `ansible-lint`) + GitLab+Ansible trigger · **LinkedIn Overhaul**
- **W17 (`Mon Apr 19 – Sun Apr 25, 2027`):** **DevSecOps & Secrets Week (NEW!):** **SonarQube** SAST quality gate in CI · **Gitleaks** pre-commit + CI secret scan · **HashiCorp Vault** & **External Secrets Operator (ESO)** basics (dynamic DB/cloud secrets, zero plaintext K8s Secrets!) · **🔥 Mock Test #4 (≥80%)**

## ☸️ MONTH 5 (W18–W21 · Apr 26 – May 23, 2027 · 80 h)
- **W18 (`Mon Apr 26 – Sun May 02, 2027`):** **Kubernetes Core (M01–M22):** Control plane, `etcd`, Deployments/STS/DS, Probes/QoS, HPA/VPA/PDB, Services/Ingress/Gateway API, RBAC, NetworkPolicy, `securityContext`, troubleshooting + Resume KodeKloud CKA labs
- **W19 (`Mon May 03 – Sun May 09, 2027`):** **Helm, Kustomize & Argo CD GitOps (NEW!):** `Chart.yaml`/`values.yaml`/`helm upgrade --atomic` · Kustomize `base/` + `overlays/dev|prod` · **Argo CD** (Pull CD, self-heal, drift detection, App-of-Apps, Canary/Rollouts intro) + **🏆 AWS-7 (EKS) & AZ-7 (AKS)** · **🚀 Warm Outreach Starts (May 3 — Open to Work + 10 DMs!)**
- **W20 (`Mon May 10 – Sun May 16, 2027`):** **Python for DevOps (M01–M20):** Core, OOP, `argparse`, `subprocess`, `requests` (timeout/retries), **Boto3** paginator cleaner (`--dry-run`), Azure SDK `DefaultAzureCredential`, **Flask webhook + `pytest`** · **Resume vFINAL**
- **W21 (`Mon May 17 – Sun May 23, 2027`):** **3-Pillar Observability + SRE/DORA + FinOps (NEW!):** **Prometheus + Grafana** (`kube-prometheus-stack`, PromQL histograms, Alertmanager) + **Loki / Fluent Bit** (logs) + **OpenTelemetry Collector / Tempo or Jaeger** (traces) · **SLO/Error Budget burn-rate alerts & DORA 4 metrics** · **FinOps** (Karpenter/Spot+PDBs, OpenCost/Kubecost, NAT/egress audit)

## 🚀 MONTH 6 (W22–W26 · May 24 – Jun 27, 2027 · 100 h)
- **W22 (`Mon May 24 – Sun May 30, 2027`):** **GenAI, RAG & Streamlit AIOps Capstone** (`CAP-1`: secret-redacted log/runbook RAG assistant, Dockerized + unified Multi-Cloud/DevOps/AI diagram) · **🚀 FULL JOB APPLICATIONS LIVE (May 24 — 15–20 tailored roles/wk!)**
- **W23 (`Mon May 31 – Sun Jun 06, 2027`):** **CKA Final Sprint & Exam:** KodeKloud Lightning Labs + Mocks #1–#3 + **`killer.sh` #1 & #2** (≥85–90%) · **🎯 CKA EXAM (Sun Jun 6, 2027)** · Application Sprint #2
- **W24 (`Mon Jun 07 – Sun Jun 13, 2027`):** **4 Full Recorded 60-Min Technical Mocks** (Linux/Net/Git · AWS+Azure · TF/CI-CD/DevSecOps/Ansible · K8s/GitOps/Obs/Python/AI) + **6 Locked STAR Stories** · Application Sprint #3
- **W25 (`Mon Jun 14 – Sun Jun 20, 2027`):** **System Design & Conceptual Edge:** 3 Whiteboard Designs (99.99% HA/DR, Zero-Downtime GitOps Canary, 3rd-Party API Resilience) + **2-hr Conceptual Briefing: Service Mesh (Istio/Linkerd mTLS) & Cilium/eBPF** + Final GitHub Audit · Application Sprint #4
- **W26 (`Mon Jun 21 – Sun Jun 27, 2027`):** **Blank-File 15-Min Speed Drills (Zero AI!)** + Live Peer/Mentor Mock + Compensation/Negotiation Prep + Patch Top 3 Interview Gaps · **Ready for Offer Pipeline!**

## 🔴 MONTH 7 — Red Hat OpenShift 4 Deep Dive (W27–W30 · Jun 28 – Jul 25, 2027 · 80 h)
- **W27 (`Mon Jun 28 – Sun Jul 04, 2027`):** OCP 4 Architecture, **RHCOS**, **CRI-O**, **Operators/OLM**, `ClusterOperators`, `MachineConfigPool`, IPI/UPI, **ROSA (AWS) vs ARO (Azure)**, `oc` CLI, Projects & ImageStreams
- **W28 (`Mon Jul 05 – Sun Jul 11, 2027`):** OAuth/IdP (HTPasswd/LDAP/OIDC), RBAC, **SCCs (`restricted-v2` random UID!)**, **Routes** (Edge/Re-encrypt/Passthrough), **OVN-Kubernetes**, NetworkPolicies, EgressIP & EgressFirewall
- **W29 (`Mon Jul 12 – Sun Jul 18, 2027`):** BuildConfigs/S2I, **Tekton & OpenShift GitOps**, Quotas/LimitRanges, MachineSets, **ODF/Ceph Storage**, Upgrades (`oc adm upgrade`), **`cluster-backup.sh` etcd backup**, `oc debug node`, CSRs & **`oc adm must-gather`**
- **W30 (`Mon Jul 19 – Sun Jul 25, 2027`):** **🏆 OCP-1 Enterprise Capstone** (3-tier non-root random-UID app + GitOps + Re-encrypt Route + User-Workload Monitoring) + **2 Timed EX280-Style Mocks** + Resume/LinkedIn update · **🏁 7-Month Graduation!**

---

## ✂️ Explicitly Cut / Trimmed (Zero Regrets!)
- Docker Swarm deep-dive · Legacy Jenkins Matrix/Scripted Groovy · `pandas`/`numpy`/`scikit-learn`/`selenium`/Robotics fluff · Desktop printer/cabling trivia.
