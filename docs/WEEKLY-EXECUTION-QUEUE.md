# 66-Item Weekly & Portfolio Execution Queue (`W01–W48` + `18 Projects`)

> **Completed:** `10 / 66` (`Weeks: 6 / 48` · `Projects: 4 / 18` — **Phase 1 COMPLETE:** `W01–W06` + `AZ-1`, `AZ-2`, `AZ-3`, `AZ-4`)
> **Next Item (`RUN: NEXT`):** `#11 — WEEK W07`
> **Execution Contract:** [docs/MASTER-AGENT-PROMPT.md](MASTER-AGENT-PROMPT.md)

## Quick Commands

```text
Follow docs/MASTER-AGENT-PROMPT.md -> RUN: NEXT
Follow docs/MASTER-AGENT-PROMPT.md -> RUN: WEEK W01
Follow docs/MASTER-AGENT-PROMPT.md -> RUN: PROJECT AZ-1
Follow docs/MASTER-AGENT-PROMPT.md -> RUN: AUDIT
```

---

## Phase 1 — Foundations & Azure Core (`W01–W06` · Items `#1–#10`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 1 | [x] | WEEK | `W01` | Hardware & Deep Networking / CIDR Mastery | ✅ Audited & gap-filled: `hardware-notes.md` (527L, 4 PNGs) + `networking-notes.md` (5 PNGs, IPv6 dual-stack, `/16–/32` table, Bash drill, 10 Q&As) |
| 2 | [x] | WEEK | `W02` | Linux Core, FHS, systemd, Boot & Storage/LVM | ✅ Audited & gap-filled: `linux-notes.md` (4 PNGs, cloud LVM resize + safe loop script, ext4 vs XFS, env/sudo/`dnf`↔`apt`, 10 Q&As) |
| 3 | [x] | WEEK | `W03` | Linux Debug (`lsof`/inodes/`strace`), Bash & Git/GitHub | ✅ Audited & gap-filled: `bash`/`git`/`github` upgraded to 2 PNGs each (`flock`/`jq`, `DAG`/`bisect`, OIDC/SHA pin) + 7 Q&As each |
| 4 | [x] | WEEK | `W04` | Azure M01–M08: MG/Sub/RG, Entra ID, RBAC, MFA & KV | ✅ Audited & gap-filled: `azure-notes.md` M01–M08 internals, Policy/RBAC/IMDS tables, KQL/CLI drills, 2nd PNG & 8 Q&As |
| 5 | [x] | PROJECT | `AZ-4` | Entra IAM, RBAC, MFA & Key Vault | ✅ Shipped (`8d79848`): 6 pillars, `diagram.png`, 6 `$0` mock tests, `0` Trivy/Gitleaks, `index.html` live |
| 6 | [x] | WEEK | `W05` | Azure M09–M16: VMs, Storage, Disks, DNS, VMSS & AppSvc | ✅ Audited & gap-filled: `azure-notes.md` M09–M16 (Blob tiers/rehydration, dual IOPS cap, DNS/Watcher, AppSvc slots, 3rd PNG & 11 Q&As) |
| 7 | [x] | PROJECT | `AZ-1` | Deploy & Manage Azure VMs (AvSet + Advisor) | ✅ Shipped: 6 pillars, `diagram.png`, 5 `$0` mock tests, `0` Trivy/Gitleaks, `index.html` live |
| 8 | [x] | PROJECT | `AZ-2` | HA Web App (VMSS + Standard Load Balancer + NAT GW) | ✅ Shipped (`67beeb3`): 6 pillars, `diagram.png`, 5 `$0` mock tests, `0` Trivy/Gitleaks, `index.html` live |
| 9 | [x] | WEEK | `W06` | Azure M17–M23: VNet, Peering, NSG/ASG, NAT, FW & AppGW | ✅ Audited & gap-filled: `azure-notes.md` M17–M23 (reserved subnets, double NSG, AzFW DNAT→Net→App, NAT 64K SNAT, LB/AppGW/FD/AGC, 4th PNG & 14 Q&As) |
| 10 | [x] | PROJECT | `AZ-3` | Secure VNet + Global Peering + NSG | ✅ Shipped: 6 pillars, Hub-Spoke + Global Peering (`eastus`↔`westus2`), `diagram.png`, 6 `$0` mock tests, `0` Trivy/Gitleaks, `index.html` live |

---

## Phase 2 — Azure Exam, Docker, Kubernetes & CKA Sprint (`W07–W15` · Items `#11–#19`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 11 | [ ] | WEEK | `W07` | Azure M24–M30: Traffic Mgr, CDN, MySQL, Monitor/KQL | `azure-notes.md` (67L, 1 PNG); needs KQL/Storage SAS/RBAC/SMB drills & diagrams |
| 12 | [ ] | WEEK | `W08` | AZ-104 Timed Mocks, Weak-Spot Review & Exam Day | Needs AZ-104 exam-cram matrix, scenario drills & weak-spot checklist |
| 13 | [ ] | WEEK | `W09` | Docker Deep Dive (M01–M18): Multi-Stage, Non-Root & Compose | `docker-notes.md` (67L, 1 PNG); needs deeper namespaces/cgroups, Compose & supply-chain diagrams |
| 14 | [ ] | WEEK | `W10` | Kubernetes Core 1/2: etcd, Pods, Deploy/STS/DS, Probes & QoS | `kubernetes-notes.md` (113L, 1 PNG); needs control-plane & scheduling diagrams + drills |
| 15 | [ ] | WEEK | `W11` | Kubernetes Core 2/2: Services, Ingress, RBAC, NetPol & PV/PVC | `kubernetes-notes.md` (113L, 1 PNG); needs Service/Ingress/RBAC/NetPol deep-dive & YAML |
| 16 | [ ] | WEEK | `W12` | CKA 1/4: `kubeadm` Init/Upgrade, etcd Backup/Restore & RBAC | Needs step-by-step `etcdctl` restore (<6m) & `kubeadm` upgrade runbooks |
| 17 | [ ] | WEEK | `W13` | CKA 2/4: Workloads, Scheduling, Affinity, QoS & Storage | Needs taint/toleration, affinity, PDB & CSI storage drills |
| 18 | [ ] | WEEK | `W14` | CKA 3/4: Gateway API, NetworkPolicy (+DNS 53) & `crictl` Debug | Needs Gateway API YAML, DNS-53 NetPol & node break-fix playbooks |
| 19 | [ ] | WEEK | `W15` | CKA 4/4: Lightning Labs, Mocks #1–3, `killer.sh` & CKA Exam | Needs CKA speed cheatsheet, mock drills & troubleshooting Q&As |

---

## Phase 3 — AWS Core & Architecture (`W16–W19` · Items `#20–#27`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 20 | [ ] | WEEK | `W16` | AWS M01–M11: IAM/IMDSv2, EC2, S3, CLI, AMI/EBS/EFS | `aws-notes.md` (67L, 1 PNG); needs M01–M11 internals, IAM policy evaluation & storage diagrams |
| 21 | [ ] | PROJECT | `AWS-1` | Static Site (S3 + CloudFront + Route 53 + ACM) | ⬜ Planned (`aws/aws-01-static-site-s3-cloudfront-r53`) |
| 22 | [ ] | WEEK | `W17` | AWS M12–M13: VPC, Subnets, Peering, TGW, NAT, NACL & SGs | `aws-notes.md` (67L, 1 PNG); needs Multi-AZ VPC/TGW/NACL vs SG internals & diagrams |
| 23 | [ ] | PROJECT | `AWS-2` | Secure Multi-AZ VPC (Subnets + NAT + NACLs + SGs) | ⬜ Planned (`aws/aws-02-secure-multi-az-vpc-nat-nacl-sg`) |
| 24 | [ ] | WEEK | `W18` | AWS M14–M18: ALB/NLB, ASG, Route 53, SNS & SQS | `aws-notes.md` (67L, 1 PNG); needs ALB/NLB, ASG lifecycle hooks & Route 53 routing diagrams |
| 25 | [ ] | PROJECT | `AWS-3` | Scalable Web App (EC2 + ALB + Auto Scaling Group) | ⬜ Planned (`aws/aws-03-ec2-alb-asg`) |
| 26 | [ ] | WEEK | `W19` | AWS M19–M25: Lambda, CloudWatch, CloudTrail, CloudFront & EB | `aws-notes.md` (67L, 1 PNG); needs serverless/edge internals & incident playbooks |
| 27 | [ ] | PROJECT | `AWS-4` | 3-Tier Multi-AZ App (EC2 + ALB + RDS + CF + WAF) | ⬜ Planned (`aws/aws-04-3tier-multi-az-app-rds`) |

---

## Phase 4 — DB Ops, Cert Buffer, Nginx, GitLab, Terraform & CI/CD Supply Chain (`W20–W28` · Items `#28–#42`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 28 | [ ] | WEEK | `W20` | DB Ops for SREs: RDS Multi-AZ, Proxy, Pooling & Migrations | `db-ops-notes.md` (55L, 1 PNG); needs pooling math, PITR restore drill & expand-contract diagrams |
| 29 | [ ] | WEEK | `W21` | AWS M26–M32: WAF, KMS, SCPs, ECS/EKS & AWS↔Azure Matrix | `aws-notes.md` (67L, 1 PNG); needs KMS/SCP/ECS/EKS depth & 30-service AWS↔Azure matrix |
| 30 | [ ] | WEEK | `W22` | Pre-June Cert Buffer: AZ-104 + CKA + AWS All-3 Lock-In | Needs cross-cert weak-spot review & rapid exam recall sheet |
| 31 | [ ] | WEEK | `W23` | Nginx Reverse Proxy, Deep Linux/Bash Polish & Mock #1 | `nginx-notes.md` (48L, 1 PNG); needs keepalive/504 tuning, rate-limit config & diagrams |
| 32 | [ ] | WEEK | `W24` | GitLab CI/CD (12 Mods) & Apache Maven (6 Mods) Capstone | `gitlab-notes.md` (49L, 1 PNG) + `maven-notes.md` (26L, 1 PNG); needs full `.gitlab-ci.yml` & `pom.xml` |
| 33 | [ ] | WEEK | `W25` | Terraform 1/2: Core, State, Remote Lock, Workspaces & Import | `terraform-notes.md` (48L, 1 PNG); needs state graph, `use_lockfile`, import blocks & diagrams |
| 34 | [ ] | WEEK | `W26` | Terraform 2/2: Reusable Modules, `for_each`, `tflint` & `checkov` | `terraform-notes.md` (48L, 1 PNG); needs module composition, `moved` blocks & `terraform test` |
| 35 | [ ] | PROJECT | `AWS-8` | Reusable AWS Terraform Modules (15+ Services) | ⬜ Planned (`aws/aws-08-reusable-terraform-modules`) |
| 36 | [ ] | PROJECT | `AZ-8` | Reusable Azure Terraform Modules (15+ Services) | ⬜ Planned (`azure/az-08-reusable-terraform-modules`) |
| 37 | [ ] | WEEK | `W27` | Jenkins Declarative + Shared Libs & Trivy/SBOM/Cosign | `jenkins-notes.md` (45L, 1 PNG) + `trivy-notes.md` (34L, 1 PNG); needs supply-chain diagrams & pipelines |
| 38 | [ ] | WEEK | `W28` | GitHub Actions, Reusable Workflows & Keyless OIDC (AWS/Azure) | `github-actions-notes.md` (45L, 1 PNG); needs OIDC JWT flow diagram, reusable workflows & hardening |
| 39 | [ ] | PROJECT | `AWS-5` | AWS Infra Provisioning (Jenkins + GitHub Actions OIDC) | ⬜ Planned (`aws/aws-05-infra-provisioning-jenkins`) |
| 40 | [ ] | PROJECT | `AWS-6` | Python Docker CI/CD (SBOM + Cosign + ECR/ECS) | ⬜ Planned (`aws/aws-06-python-docker-cicd-sbom-cosign`) |
| 41 | [ ] | PROJECT | `AZ-5` | Python Docker CI/CD (SBOM + Cosign + ACR) | ⬜ Planned (`azure/az-05-python-docker-cicd-sbom-cosign`) |
| 42 | [ ] | PROJECT | `AZ-6` | Azure Infra Provisioning (Jenkins + GitHub Actions OIDC) | ⬜ Planned (`azure/az-06-infra-jenkins-github-actions`) |

---

## Phase 5 — Ansible, Vault, Helm, GitOps, Python & 3-Pillar Observability (`W29–W39` · Items `#43–#55`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 43 | [ ] | WEEK | `W29` | Ansible Mastery (M01–M18): Roles, Jinja2, Vault & Dyn Inv | `ansible-notes.md` (50L, 1 PNG); needs var precedence table, idempotent roles & diagrams |
| 44 | [ ] | WEEK | `W30` | DevSecOps Gates: SonarQube SAST, Gitleaks & Vault Core / KV v2 | `sonarqube-notes.md` (106L, 1 PNG) + `vault-notes.md` (128L, 1 PNG); needs unseal/gate diagrams |
| 45 | [ ] | WEEK | `W31` | HashiCorp Vault Dynamic Secrets, K8s Auth & ESO | `vault-notes.md` (128L, 1 PNG); needs ESO YAML, K8s auth flow diagram & lease rotation drills |
| 46 | [ ] | WEEK | `W32` | Helm Charts & Kustomize Overlays (Dev/Stage/Prod) | `helm-notes.md` (106L, 1 PNG); needs Helm vs Kustomize comparison, `--atomic` & overlay diagrams |
| 47 | [ ] | WEEK | `W33` | Argo CD GitOps, App-of-Apps, Rollouts Canary & EKS/AKS | `argocd-notes.md` (110L, 1 PNG); needs reconciliation loop, sync waves & Rollouts diagrams |
| 48 | [ ] | PROJECT | `AWS-7` | EKS with Terraform + Argo CD GitOps | ⬜ Planned (`aws/aws-07-eks-terraform-argocd-gitops`) |
| 49 | [ ] | PROJECT | `AZ-7` | AKS with Terraform + Argo CD GitOps | ⬜ Planned (`azure/az-07-aks-terraform-argocd-gitops`) |
| 50 | [ ] | WEEK | `W34` | Python 1/2: Core, OOP, `argparse`, `subprocess` & `requests` | `python-notes.md` (111L, 1 PNG); needs typed SRE CLI patterns, retries/timeouts & diagrams |
| 51 | [ ] | WEEK | `W35` | Python 2/2: Boto3 Paginators, Azure SDK, Flask & `pytest` | `python-notes.md` (111L) + `flask-notes.md` (107L, 1 PNG); needs paginator/HMAC webhook drills |
| 52 | [ ] | WEEK | `W36` | Prometheus, PromQL Histograms, Alertmanager & `kube-prom-stack` | `prometheus-notes.md` (111L, 1 PNG); needs PromQL `rate()`/`histogram_quantile` & burn-rate math |
| 53 | [ ] | WEEK | `W37` | Grafana Dashboards-as-Code, Loki + Fluent Bit & LogQL | `grafana-notes.md` (102L, 1 PNG); needs Loki label cardinality, LogQL drills & pipeline diagram |
| 54 | [ ] | WEEK | `W38` | OpenTelemetry Collector, Jaeger/Tempo, SRE/DORA & FinOps | `opentelemetry-notes.md` (123L) + `jaeger-notes.md` (100L); needs 3-pillar correlation diagram |
| 55 | [ ] | WEEK | `W39` | GenAI, LLMs, Prompting, Embeddings, Vector DBs & RAG | `rag-notes.md` (95L) + `huggingface-notes.md` (87L); needs RAG chunking/retrieval eval diagrams |

---

## Phase 6 — GenAI / AIOps Capstone (`W40` · Items `#56–#57`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 56 | [ ] | WEEK | `W40` | AI Security, MCP, Claude/Gemini & Streamlit CAP-1 Prep | `claude-notes.md` (105L), `gemini-notes.md` (84L), `streamlit-notes.md` (105L); needs PII/MCP guardrails |
| 57 | [ ] | PROJECT | `CAP-1` | GenAI / RAG SRE Runbook Chatbot (Multi-Cloud AIOps) | ⬜ Planned (`capstone/cap-01-genai-rag-sre-runbook-chatbot`) |

---

## Phase 7 — Interviews, Career & Red Hat OpenShift 4 / EX280 (`W41–W48` · Items `#58–#66`)

| # | Done | Type | Target | Focus / Deliverable | Current State |
|---|:---:|---|---|---|---|
| 58 | [ ] | WEEK | `W41` | 4 Full Recorded 60-Min Tech Mocks & 6 STAR Stories | Audit `09-Interview-Prep/` & `10-Career-and-SoftSkills/` mock rubrics + STAR templates |
| 59 | [ ] | WEEK | `W42` | System Design (3 Whiteboards), Mesh/eBPF & Repo Freeze | Needs 3 dark-mode system design diagrams + Istio/Linkerd vs Cilium eBPF comparison |
| 60 | [ ] | WEEK | `W43` | 15-Min Blank-File Drills, Peer Mock & Negotiation Prep | Needs timed blank-file Terraform/K8s/Bash drills & salary negotiation playbook |
| 61 | [ ] | WEEK | `W44` | OpenShift 1/5: Arch, RHCOS, CRI-O, Operators/OLM & `oc` CLI | `openshift-notes.md` (90L, 1 PNG); needs CVO/OLM/MCO architecture diagram & `oc` drills |
| 62 | [ ] | WEEK | `W45` | OpenShift 2/5: OAuth/IdP, RBAC, SCCs (`restricted-v2`) & Routes | `openshift-notes.md` (90L, 1 PNG); needs SCC UID range & Edge/Re-encrypt/Passthrough diagram |
| 63 | [ ] | WEEK | `W46` | OpenShift 3/5: BuildConfigs/S2I, Tekton, OCP GitOps & Quotas | `openshift-notes.md` (90L, 1 PNG); needs Tekton→Argo CD pipeline YAML & ResourceQuota drills |
| 64 | [ ] | WEEK | `W47` | OpenShift 4/5: ODF Storage, MachineSets, Upgrades & `must-gather` | `openshift-notes.md` (90L, 1 PNG); needs `cluster-backup.sh`, CSR approval & node debug runbook |
| 65 | [ ] | WEEK | `W48` | OpenShift 5/5: OCP-1 Capstone, 2 EX280 Mocks & Graduation | Needs EX280 timed mock drills, final troubleshooting checklist & graduation audit |
| 66 | [ ] | PROJECT | `OCP-1` | Enterprise 3-Tier OpenShift App (SCC + GitOps + Re-encrypt) | ⬜ Planned (`openshift/ocp-01-enterprise-3tier-scc-gitops`) |
