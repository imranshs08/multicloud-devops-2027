# 📅 Cert-First 48-Week (960-Hour) Zero-Gap Master Plan

> **Goal Hit:** **`AZ-104 (Sun Feb 21, 2027)` → `CKA (Sun Apr 11, 2027 — 7 full weeks BEFORE June!)` → `AWS SAA (Sun May 23, 2027)`** — then full 5-YOE DevOps, Terraform (40h), DevSecOps/Vault (24h), GitOps (40h), Python (48h), 3-Pillar Obs (52h), GenAI (40h) & **5-Wk OpenShift 4 (100h)**!
> **Start:** `Mon Dec 28, 2026` | **Finish:** `Fri Dec 31, 2027` (`W48` ends `Dec 26` + `Dec 27–31` Celebration) | **Total:** **`48 Study Weeks (960h) + 4 Recharge Weeks`**
> **Locked Clock Schedule:** Mon–Fri **`08:00–10:00 AM`** · Sat–Sun **`08:00–10:00 AM` & `08:00–11:00 PM`** (`20 hrs/wk`)

## 🧭 Phase Overview (All 12 Phases = 960 Core Hours)
| Phase | Weeks | Dates | Focus | Hrs | Key Gate |
|-------|-------|-------|-------|-----|----------|
| **P1** | W01–W03 | Dec 28, 2026 – Jan 17, 2027 | Hardware, CIDR (16h), Linux Core/Debug, Bash & Git | **60 h** | CIDR + `systemd` + `lsof` |
| **P2** | W04–W08 | Jan 18 – Feb 21, 2027 | **Microsoft Azure (30 mods) + AZ-1→4 + Exam Week** | **100 h** | 🎯 **AZ-104 (`Feb 21`)** |
| **P3** | W09–W11 | Feb 22 – Mar 14, 2027 | **Docker Multi-Stage + Kubernetes Core (`M01–M22`)** | **60 h** | Distroless + Core K8s |
| **P4** | W12–W15 | Mar 15 – Apr 11, 2027 | **☸️ Dedicated 4-Week CKA Sprint (`80h` · `106h` total!)** | **80 h** | 🎯 **CKA (`Apr 11` · < June!)** |
| **P5** | W16–W21 | Apr 12 – May 23, 2027 | **AWS (32 mods, `AWS-1→4`) + DB Ops for SREs (`20h`)** | **120 h** | 🎯 **AWS SAA (`May 23`?)** |
| **P6** | W22 | May 24 – May 30, 2027 | **Pre-June Cert Buffer / Retake / Lock-In Week** | **20 h** | **ALL 3 CERTS < JUNE 1!** |
| **P7** | W23–W24 | May 31 – Jun 13, 2027 | **Nginx (`8h`), Linux Polish, GitLab CI (`14h`) & Maven (`6h`)** | **40 h** | Mock #1 + GitLab Capstone |
| **P8** | W25–W29 | Jun 21 – Jul 25, 2027 | **Terraform (`40h`), Jenkins, Trivy/SBOM, GHA+OIDC & Ansible** | **100 h** | AWS-5/6/8 · AZ-5/6/8 |
| **P9** | W30–W33 | Aug 02 – Aug 29, 2027 | **Sonar+Gitleaks, Vault+ESO (`24h`), Helm & Argo CD GitOps** | **80 h** | Mock #4 · AWS-7 & AZ-7 |
| **P10** | W34–W38 | Aug 30 – Oct 03, 2027 | **Python+Boto3 (`36h`), Flask (`12h`), Prom (`16h`), Loki (`14h`), OTel (`14h`)** | **100 h** | 3-Pillar Trace + Cleaner |
| **P11** | W39–W43 | Oct 11 – Nov 14, 2027 | **GenAI/RAG (`40h`), 4 Tech Mocks, System Design & Drills** | **100 h** | CAP-1 · Apps Live (`Nov 22+`) |
| **P12** | W44–W48 | Nov 22 – Dec 26, 2027 | **🔴 Dedicated 5-Week Red Hat OpenShift 4 (EX280-Ready!) + Dec 27–31** | **100 h** | **🏆 OCP-1** · Optional **EX280** |

> **4 Planned Guilt-Free Recharge Weeks:** `Jun 14–20` (after W24) · `Jul 26–Aug 1` (after W29) · `Oct 4–10` (after W38) · `Nov 15–21` (after W43) · `Dec 27–31` (Year-End Celebration!).
> **4 Execution Safeguards:** (1) **60-Sec Daily Tracking** (Mon–Sat: Page B + Heatmaps only; Sunday: batch-check Page A/Wall/Recap), (2) **Finish Sun < 8:30 PM** when possible, (3) **Nightly `09:55 AM` Cloud Teardown**, (4) **July+ Calibration Interviews** (1–2/mo after `W26` TF).

## 📅 Complete Week-by-Week Schedule (`W01–W48`)
- **W01 (`Mon Dec 28, 2026 – Sun Jan 03, 2027`):** Hardware & Deep Networking / CIDR Mastery — *Paper CIDR Split Drill*
- **W02 (`Mon Jan 04, 2027 – Sun Jan 10, 2027`):** Linux Core, FHS, systemd, Boot & Storage/LVM — *Custom systemd + LVM Lab*
- **W03 (`Mon Jan 11, 2027 – Sun Jan 17, 2027`):** Linux Debug (lsof/inodes/strace), Bash & Git/GitHub — *Health Script + Git Rebase*
- **W04 (`Mon Jan 18, 2027 – Sun Jan 24, 2027`):** Azure M01–M08: MG/Sub/RG, Entra ID, RBAC, MFA & KV — *Project AZ-4 (Entra + KV)*
- **W05 (`Mon Jan 25, 2027 – Sun Jan 31, 2027`):** Azure M09–M16: VMs, Storage, Disks, DNS, VMSS & AppSvc — *Projects AZ-1 & AZ-2*
- **W06 (`Mon Feb 01, 2027 – Sun Feb 07, 2027`):** Azure M17–M23: VNet, Peering, NSG/ASG, NAT, FW & AppGW — *Project AZ-3 (Secure VNet)*
- **W07 (`Mon Feb 08, 2027 – Sun Feb 14, 2027`):** Azure M24–M30: Traffic Mgr, CDN, MySQL, Monitor/KQL — *AZ-104 Mock #1 (≥78%)*
- **W08 (`Mon Feb 15, 2027 – Sun Feb 21, 2027`):** AZ-104 Timed Mocks, Weak-Spot Review & Exam Day! — *🎯 AZ-104 Exam (Feb 21)*
- **W09 (`Mon Feb 22, 2027 – Sun Feb 28, 2027`):** Docker Deep Dive (M01–M18): Multi-Stage, Non-Root & Compose — *Distroless <50MB Image*
- **W10 (`Mon Mar 01, 2027 – Sun Mar 07, 2027`):** Kubernetes Core 1/2: etcd, Pods, Deploy/STS/DS, Probes & QoS — *Core K8s Manifests Cold*
- **W11 (`Mon Mar 08, 2027 – Sun Mar 14, 2027`):** Kubernetes Core 2/2: Services, Ingress, RBAC, NetPol & PV/PVC — *Multi-Tier K8s App Live*
- **W12 (`Mon Mar 15, 2027 – Sun Mar 21, 2027`):** CKA 1/4: kubeadm Init/Upgrade, etcd Backup/Restore & RBAC (25%) — *etcd Restore <6 Min*
- **W13 (`Mon Mar 22, 2027 – Sun Mar 28, 2027`):** CKA 2/4: Workloads, Scheduling, Affinity, QoS & Storage (30%) — *Affinity + PVC Lab*
- **W14 (`Mon Mar 29, 2027 – Sun Apr 04, 2027`):** CKA 3/4: Gateway API, NetworkPolicy (+DNS 53) & crictl Debug (45%) — *Break-Fix Node & API Lab*
- **W15 (`Mon Apr 05, 2027 – Sun Apr 11, 2027`):** CKA 4/4: Lightning Labs, Mocks #1–3, killer.sh & 🎯 CKA Exam! — *🎯 CKA Exam (Apr 11!)*
- **W16 (`Mon Apr 12, 2027 – Sun Apr 18, 2027`):** AWS M01–M11: IAM/IMDSv2, EC2, S3, CLI, AMI/EBS/EFS — *Project AWS-1 (S3+CF+R53)*
- **W17 (`Mon Apr 19, 2027 – Sun Apr 25, 2027`):** AWS M12–M13: VPC, Subnets, Peering, TGW, NAT, NACL & SGs — *Project AWS-2 (Secure VPC)*
- **W18 (`Mon Apr 26, 2027 – Sun May 02, 2027`):** AWS M14–M18: ALB/NLB, ASG, Route 53, SNS & SQS — *Project AWS-3 (ELB+ASG)*
- **W19 (`Mon May 03, 2027 – Sun May 09, 2027`):** AWS M19–M25: Lambda, CloudWatch, CloudTrail, CloudFront & EB — *Project AWS-4 (3-Tier App)*
- **W20 (`Mon May 10, 2027 – Sun May 16, 2027`):** DB Ops for SREs: RDS Multi-AZ, Proxy, Pooling & Migrations — *Tested Restore Drill + Plan*
- **W21 (`Mon May 17, 2027 – Sun May 23, 2027`):** AWS M26–M32: WAF, KMS, SCPs, ECS/EKS & AWS↔Azure Matrix — *🎯 AWS SAA-C03 (May 23?)*
- **W22 (`Mon May 24, 2027 – Sun May 30, 2027`):** Pre-June Cert Buffer: AZ-104 + CKA + AWS All-3 Lock-In! — *ALL 3 CERTS < JUNE 1!*
- **W23 (`Mon May 31, 2027 – Sun Jun 06, 2027`):** Nginx Reverse Proxy, Deep Linux/Bash Polish & Mock #1 — *Nginx 504/Rate-Limit Lab*
- **W24 (`Mon Jun 07, 2027 – Sun Jun 13, 2027`):** GitLab CI/CD (12 Mods) & Apache Maven (6 Mods) Capstone — *Multi-Stage .gitlab-ci.yml*
- **W25 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Terraform 1/2: Core, State, Remote Lock, Workspaces & Import — *Remote Backend + Drift Lab*
- **W26 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Terraform 2/2: Reusable Modules, for_each, tflint & checkov — *Projects AWS-8 & AZ-8*
- **W27 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Jenkins Declarative + Shared Libs & Trivy/SBOM/cosign — *Signed Distroless Pipeline*
- **W28 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** GitHub Actions, Reusable Workflows & Keyless OIDC (AWS/Azure) — *AWS-5/6 & AZ-5/6 Live*
- **W29 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Ansible Mastery (M01–M18): Roles, Jinja2, Vault & Dyn Inv — *changed=0 Playbook + Lint*
- **W30 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** DevSecOps Gates: SonarQube SAST, Gitleaks & Vault Core / KV v2 — *PR Quality + Secret Gate*
- **W31 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** HashiCorp Vault Dynamic Secrets, K8s Auth & ESO — *Dynamic DB Creds + ESO*
- **W32 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Helm Charts & Kustomize Overlays (Dev/Stage/Prod) — *Reusable Chart + Overlays*
- **W33 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** Argo CD GitOps, App-of-Apps, Rollouts Canary & EKS/AKS — *Projects AWS-7 & AZ-7*
- **W34 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Python 1/2: Core, OOP, argparse, subprocess & requests — *Typed CLI Tool + Logging*
- **W35 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** Python 2/2: Boto3 Paginators, Azure SDK, Flask & pytest — *Orphan Cleaner + Webhook*
- **W36 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** Prometheus, PromQL Histograms, Alertmanager & kube-prom-stack — *SLO Burn-Rate Alerts*
- **W37 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** Grafana Dashboards-as-Code, Loki + Fluent Bit & LogQL — *Central Log Stack Live*
- **W38 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** OpenTelemetry Collector, Jaeger/Tempo, SRE/DORA & FinOps — *3-Pillar Correlated Trace*
- **W39 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** GenAI, LLMs, Prompting, Embeddings, Vector DBs & RAG — *RAG Ingest Pipeline*
- **W40 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** AI Security, MCP, Claude/Gemini & Streamlit CAP-1 — *CAP-1 · Warm DMs + Resume!*
- **W41 (`Mon Dec 20, 2027 – Sun Dec 26, 2027`):** 4 Full Recorded 60-Min Tech Mocks & 6 STAR Stories — *Mocks 4/4 · Full Apps Live!*
- **W42 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** System Design (3 Whiteboards), Mesh/eBPF & Repo Freeze — *Final GitHub Audit*
- **W43 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** 15-Min Blank-File Drills, Peer Mock & Negotiation Prep — *Zero-AI Speed Drills OK*
- **W44 (`Mon Dec 20, 2027 – Sun Dec 26, 2027`):** OpenShift 1/5: Arch, RHCOS, CRI-O, Operators/OLM & oc CLI — *Sandbox / CRC Ready*
- **W45 (`Mon Nov 29, 2027 – Sun Dec 05, 2027`):** OpenShift 2/5: OAuth/IdP, RBAC, SCCs (restricted-v2) & Routes — *Non-Root + Re-encrypt Route*
- **W46 (`Mon Dec 06, 2027 – Sun Dec 12, 2027`):** OpenShift 3/5: BuildConfigs/S2I, Tekton, OCP GitOps & Quotas — *Tekton → Argo CD Sync*
- **W47 (`Mon Dec 13, 2027 – Sun Dec 19, 2027`):** OpenShift 4/5: ODF Storage, MachineSets, Upgrades & must-gather — *EX280 Storage + Debug Lab*
- **W48 (`Mon Dec 20, 2027 – Sun Dec 26, 2027`):** OpenShift 5/5: OCP-1 Capstone, 2 EX280 Mocks & Graduation! — *🏆 OCP-1 · EX280 · 960h!*
