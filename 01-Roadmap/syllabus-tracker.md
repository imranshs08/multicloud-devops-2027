# ✅ Complete 8-Month (33-Week) Syllabus Checkbox Tracker

> Check off each module **only after**: (1) SRE note written, (2) hands-on lab/CLI tested, and (3) recall quiz passed.

## 📆 Exact Start & End Dates (All 33 Weeks)

| Week | Start (Mon) | End (Sun) | Primary Focus | Week | Start (Mon) | End (Sun) | Primary Focus |
|------|-------------|-----------|---------------|------|-------------|-----------|---------------|
| **W01** | Dec 28, 2026 | Jan 03, 2027 | Hardware, Net/CIDR, Linux M01–06 | **W14** | Mar 29, 2027 | Apr 04, 2027 | Jenkins + GH Actions/OIDC · AZ-104 |
| **W02** | Jan 04, 2027 | Jan 10, 2027 | Linux M07–14 + Nginx Basics | **W15** | Apr 05, 2027 | Apr 11, 2027 | Docker + Trivy/SBOM/cosign |
| **W03** | Jan 11, 2027 | Jan 17, 2027 | Linux M15–21 + Git/GitHub | **W16** | Apr 12, 2027 | Apr 18, 2027 | Ansible (Roles, Vault, Dyn Inv) |
| **W04** | Jan 18, 2027 | Jan 24, 2027 | GitLab CI + Maven + Mock #1 | **W17** | Apr 19, 2027 | Apr 25, 2027 | DevSecOps: Sonar/Gitleaks/Vault/ESO |
| **W05** | Jan 25, 2027 | Jan 31, 2027 | AWS M01–11 + AWS-1 | **W18** | Apr 26, 2027 | May 02, 2027 | Kubernetes Core (CKA) |
| **W06** | Feb 01, 2027 | Feb 07, 2027 | AWS M12–18 + AWS-2 & 3 | **W19** | May 03, 2027 | May 09, 2027 | Helm/Kustomize/Argo CD · Warm DMs |
| **W07** | Feb 08, 2027 | Feb 14, 2027 | AWS M19–25 + DB Ops + AWS-4 | **W20** | May 10, 2027 | May 16, 2027 | Python, Boto3, Flask + Resume Final |
| **W08** | Feb 15, 2027 | Feb 21, 2027 | AWS M26–32 + Mock #2 | **W21** | May 17, 2027 | May 23, 2027 | Prom/Grafana/Loki/OTel + SRE/FinOps |
| **W09** | Feb 22, 2027 | Feb 28, 2027 | Azure M01–08 + AZ-4 | **W22** | May 24, 2027 | May 30, 2027 | GenAI/RAG Capstone · Full Apps Live |
| **W10** | Mar 01, 2027 | Mar 07, 2027 | Azure M09–16 + AZ-1 & 2 | **W23** | May 31, 2027 | Jun 06, 2027 | **☸️ CKA 1/4: Arch, `etcd`, RBAC** |
| **W11** | Mar 08, 2027 | Mar 14, 2027 | Azure M17–23 + AZ-3 | **W24** | Jun 07, 2027 | Jun 13, 2027 | **☸️ CKA 2/4: Sched & Storage** |
| **W12** | Mar 15, 2027 | Mar 21, 2027 | Azure M24–30 + Mock #3 | **W25** | Jun 14, 2027 | Jun 20, 2027 | **☸️ CKA 3/4: Net & Troubleshoot** |
| **W13** | Mar 22, 2027 | Mar 28, 2027 | Terraform + AWS-8 & AZ-8 | **W26** | Jun 21, 2027 | Jun 27, 2027 | **☸️ CKA 4/4: `killer.sh` & Exam!** |
| **W27** | Jun 28, 2027 | Jul 04, 2027 | 4 Tech Mocks & 6 STAR Stories | **W30** | Jul 19, 2027 | Jul 25, 2027 | **🔴 OCP 4 Arch, RHCOS, OLM & `oc`** |
| **W28** | Jul 05, 2027 | Jul 11, 2027 | System Design & Mesh/eBPF | **W31** | Jul 26, 2027 | Aug 01, 2027 | **🔴 OCP Auth, SCCs, Routes & OVN** |
| **W29** | Jul 12, 2027 | Jul 18, 2027 | Blank-File Drills & Offer Pipe | **W32** | Aug 02, 2027 | Aug 08, 2027 | **🔴 Builds/Tekton/ODF/Upgrades** |
| — | — | — | — | **W33** | Aug 09, 2027 | Aug 15, 2027 | **🏆 OCP-1 Capstone & EX280 Mocks** |

---

## 1. Foundations — Hardware & Networking (W01)
- [ ] Hardware: CPU/vCPU, RAM/ECC/Swap, HDD/SSD/NVMe & IOPS, BIOS/UEFI, RAID 0/1/5/10, NICs
- [ ] Networking: OSI & TCP/IP, IPv4/IPv6, **CIDR Subnetting**, TCP vs UDP, DNS, DHCP, NAT/PAT, Routing, HTTP/HTTPS/TLS, Core Ports

## 2. Linux — 21 Modules / 70+ Commands (W01–W03)
- [ ] M01: Linux OS Intro & Distros · [ ] M02: Importance in DevOps · [ ] M03: File System Hierarchy (FHS)
- [ ] M04: Basic Commands (`ls/cp/mv/rm/vi/diff`) · [ ] M05: Admin (`systemctl/top/cron`) · [ ] M06: Env Variables (`PATH/export`)
- [ ] M07: Networking Cmds (`ip/ss/lsof/dig/curl`) · [ ] M08: Server Install & Boot · [ ] M09: User Admin (`useradd/sudo/shadow`)
- [ ] M10: Package Mgmt (RPM/YUM/DNF/APT) · [ ] M11: File Mounting (`mount/fstab/NFS/CIFS`) · [ ] M12: RPM & YUM/DNF Repos
- [ ] M13: Archival (`tar/gzip/zip/xz`) · [ ] M14: Disk & Inodes (`df/du/lsblk/fdisk/ncdu`) · [ ] M15: Permissions (`chmod/chown/umask/SUID/SGID/Sticky`)
- [ ] M16: Shell Scripting (`set -euo pipefail`, loops, funcs) · [ ] M17: Process Mgmt (`ps/kill/nice/zombies`) · [ ] M18: SSH (`scp/sftp/rsync/keys/forwarding`)
- [ ] M19: Find & Search (`find/grep/awk/sed`) · [ ] M20: Debugging (`dmesg/journalctl/strace/tcpdump/vmstat/sar`) · [ ] M21: Linux Interview Prep

## 3. Git & GitHub (9) · GitLab (12) · Maven (6) (W03–W04)
- [ ] **Git (W03):** Intro · Features · Basic cmds · Clone/Add/Commit/Push · Public/Private Repos · GitHub Mgmt/Actions · Rebase/Merge/PR · Fetch/Pull · Stash/Reset/Revert/Checkout/Cherry-pick
- [ ] **GitLab (W04):** Intro · Git Bash · Console Repo · Groups & Vars · SSH/PAT/MFA · Runner · `.gitlab-ci.yml` · Pipelines/Jobs/Rules · Real-Time CI/CD · GitLab+Terraform (W14) · GitLab+Ansible (W16) · Full Project
- [ ] **Maven (W04):** Install · `pom.xml` · Global/Nexus Repo · `groupId/artifactId/SNAPSHOT` · Dependencies & Scopes · Plugins & Lifecycle

## 4. AWS Solution Architect — 32 Modules (W05–W08)
- [ ] 01 Cloud Intro · [ ] 02 Regions/AZs/Global · [ ] 03 IAM/MFA/Roles · [ ] 04 EC2 (Linux/Win/Keys)
- [ ] 05 EC2 Launch Types/Families · [ ] 06 S3/Glacier/Policies · [ ] 07 AWS CLI · [ ] 08 Apache HTTPD
- [ ] 09 SG & Elastic IP · [ ] 10 AMI & Snapshots · [ ] 11 EBS & EFS · [ ] 12 VPC & Subnets
- [ ] 13 Peering/TGW/NAT/NACL · [ ] 14 ELB (ALB/NLB/GWLB) & TG · [ ] 15 Auto Scaling Groups · [ ] 16 GoDaddy + Route 53
- [ ] 17 SNS · [ ] 18 SQS · [ ] 19 Lambda · [ ] 20 CloudWatch
- [ ] 21 CloudTrail · [ ] 22 CloudFront · [ ] 23 RDS (SQL/Multi-AZ) · [ ] 24 DynamoDB (NoSQL)
- [ ] 25 Elastic Beanstalk · [ ] 26 AWS Inspector · [ ] 27 WAF & Shield · [ ] 28 KMS Keys
- [ ] 29 Billing & Cost Mgmt · [ ] 30 AWS Organizations & SCPs · [ ] 31 ECS (EC2/Fargate) · [ ] 32 EKS

## 5. Microsoft Azure — 30 Modules (W09–W12)
- [ ] 01 Azure Intro · [ ] 02 Regions/AZ/Paired/AvSet · [ ] 03 MG/Sub/RG · [ ] 04 Budget Set
- [ ] 05 IAM/RBAC · [ ] 06 Entra ID/SP/Managed Identity · [ ] 07 MFA & Conditional Access · [ ] 08 Key Vault
- [ ] 09 Azure VMs (Bastion/Locks/Tags) · [ ] 10 Storage (Blob/File/Table/Queue) · [ ] 11 Azure Disks · [ ] 12 Pricing Calculator
- [ ] 13 Azure DNS · [ ] 14 Network Watcher & Topology · [ ] 15 VM Scale Sets · [ ] 16 App Service
- [ ] 17 VNet · [ ] 18 Peering (Local/Global) · [ ] 19 NSG & ASG · [ ] 20 NAT Gateway
- [ ] 21 Azure Firewall · [ ] 22 Load Balancer · [ ] 23 Application Gateway + WAF · [ ] 24 Traffic Manager
- [ ] 25 Azure CDN · [ ] 26 Image & Snapshot · [ ] 27 MySQL Flexible Server · [ ] 28 Monitor/Insights/Logs/KQL
- [ ] 29 Storage Security (SAS/RBAC/ATP) · [ ] 30 Mount Azure File Storage

## 6. DevOps Tools — Months 4 & 5 (W13–W21)
- [ ] **Terraform (18 mods · W13):** Intro, IaC, AWS+Azure, Providers, `init/plan/validate/apply/destroy`, State, Local vs Remote + Lock, AWS/Azure deploys, Workspaces, Local/Remote Modules, `tflint`/`checkov`, Drift/Import
- [ ] **Jenkins + GitHub Actions (W14):** Declarative `Jenkinsfile`, Controller/Agents, webhooks, RBAC, cleanWs + **GitHub Actions** (reusable workflows, matrix, environments, **OIDC keyless AWS/Azure auth!**)
- [ ] **Docker + Supply Chain (W15):** Containers vs VMs, Layers, Dockerfile/Multi-stage, non-root, Networking, Volumes, Compose, ECR/ACR, **Trivy CVE gate, SBOM (`syft`) & `cosign` signing**
- [ ] **Ansible (18 mods · W16):** SSH, YAML, Static/Dynamic Inventory, Vault, Ad-hoc, Galaxy, Playbooks/Tags/Error handling, Handlers, Jinja2, Roles, Var precedence, `ansible-lint`
- [ ] **DevSecOps & Secrets (W17 · NEW!):** **SonarQube** SAST quality gate · **Gitleaks** secret scan · **HashiCorp Vault** & **External Secrets Operator (ESO)** dynamic secrets
- [ ] **Kubernetes Core (22 mods · W18):** Arch, `etcd`, API, Pods/RS/Deploy/STS/DS, Probes/QoS, Rolling/Canary/Rollback, HPA/VPA/PDB, Services/Ingress/Gateway API, RBAC, NetworkPolicy, `securityContext`, `kubectl`
- [ ] **Helm, Kustomize & Argo CD GitOps (W19 · NEW!):** Helm charts/`values.yaml`/`--atomic` rollback · Kustomize `base/`+`overlays/` · **Argo CD** (Pull CD, self-heal, App-of-Apps, Rollouts)
- [ ] **Python (20 mods · W20):** Types, Dicts/Sets, Functions, OOP/Classes, File/JSON/YAML, Exceptions, `argparse`/`subprocess`, `requests` (timeouts/retries), Boto3 paginators, Azure SDK, Flask REST + `pytest`
- [ ] **3-Pillar Observability, SRE & FinOps (W21):** **Prometheus & Grafana** (`kube-prometheus-stack`, PromQL histograms, Alertmanager, CI/CD dash) + **Loki/Fluent Bit** (logs) + **OpenTelemetry/Tempo/Jaeger** (traces) + **SLI/SLO/Error Budgets & DORA 4** + **FinOps (Karpenter/Spot/OpenCost)**

## 6b. Extra 5-YOE Essentials Integrated
- [ ] **Nginx / Reverse Proxy Basics (W02):** TLS, `keepalive`, rate limiting, `X-Forwarded-For`, zero-downtime reload
- [ ] **DB Ops for SREs (W07):** RDS Proxy/PgBouncer pooling, slow queries, **tested restore drill**, expand-and-contract migrations
- [ ] **Service Mesh & eBPF Concepts (W28 · 2 h max):** Istio/Linkerd mTLS & retries vs Gateway API / Cilium eBPF

## 7. Generative AI, CKA (4 Wks), Certs & Career (W22–W29)
- [ ] **GenAI/AIOps (W22):** Fundamentals, LLMs, Prompting, Embeddings, RAG, SRE Chatbot, Security/PII redaction, Streamlit Deployment, End-to-End Capstone (`CAP-1`)
- [ ] **Soft Skills & Career:** Comm pitches · RCA post-mortems · 6 STAR stories · ATS Resume Final (W20) · LinkedIn Overhaul (W16) · Warm Outreach (May 3) · 4 Monthly Mocks · 4 Live Tech Mocks · **CKA Exam (Jun 27)** · 60–80 Applications (May 24–Jul 18)

## 8. All 18 Portfolio Projects (16 Cloud + AI + OpenShift)
- [ ] AWS-1 Static Site · [ ] AWS-2 Secure VPC · [ ] AWS-3 EC2+ELB+ASG · [ ] AWS-4 3-Tier Multi-AZ
- [ ] AWS-5 Infra w/ Jenkins · [ ] AWS-6 Python Docker CI/CD · [ ] AWS-7 EKS+TF+Jenkins · [ ] AWS-8 Reusable TF Modules
- [ ] AZ-1 VM Mgmt · [ ] AZ-2 HA VMSS+LB · [ ] AZ-3 Secure VNet+Peering · [ ] AZ-4 IAM/Entra/MFA/KV
- [ ] AZ-5 Python Docker CI/CD · [ ] AZ-6 Infra w/ Jenkins · [ ] AZ-7 AKS+TF+Jenkins · [ ] AZ-8 Reusable TF Modules
- [ ] **OCP-1** Enterprise 3-Tier OpenShift App (SCC + GitOps + Re-encrypt Route + Monitoring) · **W33**

## 9. Red Hat OpenShift 4 (Month 8 · W30–W33 · Jul 19 – Aug 15, 2027)
- [ ] **W33:** RHCOS, CRI-O, CVO, `oc get co`, OLM/Operators, MCP, IPI vs UPI, ROSA vs ARO, `oc` CLI, Projects & ImageStreams
- [ ] **W31:** OAuth/HTPasswd/LDAP/OIDC, RBAC, **SCCs (`restricted-v2` random UID!)**, **Routes** (Edge/Re-encrypt/Passthrough), OVN-K8s, EgressIP/EgressFirewall
- [ ] **W32:** BuildConfigs/S2I, Tekton/OpenShift GitOps, Quotas/LimitRanges, MachineSets, ODF/Ceph, `oc adm upgrade`, `cluster-backup.sh`, CSRs, `oc debug node`, `must-gather`
- [ ] **W33:** **🏆 OCP-1 Enterprise Capstone** + **2 Timed EX280-Style Mocks** + Resume/LinkedIn OpenShift update
