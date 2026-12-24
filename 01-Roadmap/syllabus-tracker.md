# ✅ Complete 5-Month Syllabus Checkbox Tracker

> Check off each module **only after**: (1) SRE note written, (2) hands-on lab/CLI tested, and (3) recall quiz passed.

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

## 6. DevOps Tools — Month 4 & Month 5 (W13–W19)
- [ ] **Terraform (18 mods · W13):** Intro, IaC, AWS+Azure, Providers, `init/plan/validate/apply/destroy`, State, Local vs Remote + Lock, AWS/Azure deploys, Workspaces, Local/Remote Modules, Real-time project
- [ ] **Jenkins (14 mods · W14):** Install, CI/CD, Plugins, Mgmt/Backup, Scheduling/Periodic/Poll SCM, Webhooks, Job types, Declarative/Scripted Jenkinsfile, Master-Agent, Users/RBAC, Workspaces
- [ ] **Docker (18 mods · W15):** Intro, Install, Containers vs VMs, Images/Layers, CLI/Engine/`runc`, Hub/ECR/ACR, `exec` vs `attach`, Dockerfile/Multi-stage, Custom images, Networking, Volumes, Trivy scan
- [ ] **Ansible (18 mods · W16):** Intro/Config, SSH, YAML, Docker+Apache, Inventory (static/dynamic), Hosts/Groups, Vault, Ad-hoc, Galaxy, Playbooks/Tags/Error handling, Handlers, Jinja2, Modules, Roles, Var precedence
- [ ] **Kubernetes (22 mods · W17):** Intro, Arch, Components, API, Objects, Setup, API versions, Desired state, Pods/RS/Deploy, Updates/Canary/Rollback, Scaling/HPA/VPA/CA, Services/Ingress, ConfigMaps, Secrets, Namespaces, Minikube/kind, Logging, `kubectl`
- [ ] **Python (20 mods · W18):** Intro, Install, Types/Strings/Numbers, Lists/Arrays, Tuples, Dicts, Sets, Control flow, Functions, OOP/Classes, File/JSON, Exceptions, `argparse`/Scripting, `requests` APIs, Boto3/Azure SDK, Flask REST + `pytest`
- [ ] **Prometheus & Grafana (8 mods · W19):** Intro, Setup (Docker/Helm/K8s), Exporters/Alertmanager/PromQL, Dashboards, Panel types, CI/CD pipeline monitoring & alerts *(PDF p.32 M9 copy-paste typo excluded)*

## 7. Generative AI & Career (W20–W22)
- [ ] **GenAI/AIOps (W20):** Fundamentals, LLMs, Prompting, AI SQL/Python/TF, Embeddings, RAG, SRE Chatbot, Security/PII, Streamlit Deployment, End-to-End Capstone
- [ ] **Soft Skills & Career:** Comm pitches (W01/11/19) · RCA post-mortems · 6 STAR stories · ATS Resume Final (W18) · LinkedIn Overhaul (W16–17) · 4 Monthly Mocks · 4 Live Tech Mocks · 60–80 Applications (May 3–30)

## 8. All 16 Cloud Portfolio Projects
- [ ] AWS-1 Static Site · [ ] AWS-2 Secure VPC · [ ] AWS-3 EC2+ELB+ASG · [ ] AWS-4 3-Tier Multi-AZ
- [ ] AWS-5 Infra w/ Jenkins · [ ] AWS-6 Python Docker CI/CD · [ ] AWS-7 EKS+TF+Jenkins · [ ] AWS-8 Reusable TF Modules
- [ ] AZ-1 VM Mgmt · [ ] AZ-2 HA VMSS+LB · [ ] AZ-3 Secure VNet+Peering · [ ] AZ-4 IAM/Entra/MFA/KV
- [ ] AZ-5 Python Docker CI/CD · [ ] AZ-6 Infra w/ Jenkins · [ ] AZ-7 AKS+TF+Jenkins · [ ] AZ-8 Reusable TF Modules
