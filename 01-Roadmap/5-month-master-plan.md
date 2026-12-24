# 📅 5-Month Rigorous Master Plan — Multi-Cloud (AWS + Azure) & DevOps

> **Start:** Mon **Dec 28, 2026** | **End:** Sun **May 30, 2027** | **Duration:** **22 Weeks (440 Core Hours)**
> **Cadence:** Mon–Fri **2 hrs/day** (10 h/wk) + Sat–Sun **5 hrs/day** (10 h/wk) = **20 hrs/wk**
> **Definition of Done:** *No module counts as DONE until it has (1) concise SRE notes, (2) a working CLI/lab artifact committed to Git, and (3) a 5-question recall check passed.*
> **Deep Concept Checklist (5-YOE bar):** [weekly-must-know-concepts.md](weekly-must-know-concepts.md) · **Course Links:** [course-resources-guide.md](course-resources-guide.md)

---

## 🧭 Schedule Overview

| Month | Weeks | Dates | Focus | Hours |
|-------|-------|-------|-------|-------|
| **Month 1** | W01–W04 | Dec 28, 2026 – Jan 24, 2027 | Hardware, Networking, Linux (21 mods), Git/GitHub (9), GitLab (12), Maven (6) | 80 h |
| **Month 2** | W05–W08 | Jan 25 – Feb 21, 2027 | AWS Solutions Architect (32 mods, Projects AWS-1 → AWS-4) | 80 h |
| **Month 3** | W09–W12 | Feb 22 – Mar 21, 2027 | Microsoft Azure (30 mods, Projects AZ-1 → AZ-4) + AZ-104 Prep | 80 h |
| **Month 4** | W13–W17 | Mar 22 – Apr 25, 2027 | Terraform (18), Jenkins (14), Docker (18), Ansible (18), Kubernetes (22) + Projects #5–#8 | 100 h |
| **Month 5** | W18–W22 | Apr 26 – May 30, 2027 | Python (20), Prometheus/Grafana (8), GenAI/AIOps Capstone, Certs & Job Launch | 100 h |

---

# 🧱 MONTH 1 — Foundations: Hardware, Networking, Linux, Git, GitLab & Maven
**Dates:** Mon Dec 28, 2026 – Sun Jan 24, 2027 | **Hours:** 80 h

### W01 · Mon Dec 28, 2026 – Sun Jan 03, 2027 (20 h)
**Theme:** Hardware + Networking (Basic → Advanced) & Linux Core (Modules 1–6)
- **Mon–Tue (4 h) — Hardware Foundations:**
  - CPU (cores, threads, vCPU, hyperthreading), RAM/ECC/swap, Disk types (HDD/SSD/NVMe, IOPS, throughput), BIOS vs UEFI, RAID (0/1/5/10), NICs & form factors
  - Map physical specs to cloud instance families (`t3`, `m6i`, `c6i`, `Standard_D2s_v5`)
- **Wed–Thu (4 h) — Networking Foundations:**
  - OSI 7 layers & TCP/IP, IPv4/IPv6, **CIDR & Subnetting drills** (`/16`, `/20`, `/24`, `/26`, `/28` by hand!)
  - TCP 3-way handshake vs UDP, DNS resolution chain, DHCP, NAT/PAT, Routing tables, HTTP/HTTPS/TLS, Ports (`22, 53, 80, 443, 3306, 5432, 6443, 8080, 9090, 3000`)
- **Fri (2 h) — Linux Modules 1–3:**
  - OS intro, distros (RHEL/Ubuntu/Debian), kernel basics, DevOps role, FHS (`/`, `/bin`, `/sbin`, `/etc`, `/var`, `/proc`, `/sys`, `/dev`, `/tmp`, `/usr`)
- **Sat (5 h) — Linux Modules 4–6 + Lab:**
  - Basic cmds (`ls`, `cd`, `cp`, `mv`, `rm`, `cat`, `less`, `head`, `tail`, `diff`, `comm`, `vi`/`vim`, `nano`, wildcards)
  - Admin cmds (`systemctl`, `top`, `htop`, `cron`, boot/runlevels, users/groups)
  - Env vars (`env`, `printenv`, `export`, `PATH`, temp vs persistent `.bashrc`/`/etc/profile`)
  - **Lab:** Configure WSL2/Ubuntu + SSH keys + complete 25 terminal drills GUI-free
- **Sun (5 h) — Deep Practice + Soft Skills #1:**
  - 3 h: Subnetting speed drill (10 VPC/VNet CIDR plans on paper) + write a custom `systemd` unit
  - 1 h: AI quiz session on OSI + CIDR + Linux FHS
  - 1 h: **Soft Skills #1 (Communication):** Record a 90-sec explanation of *"What happens when you visit `https://example.com`"*
- [ ] **W01 Gate Passed**

### W02 · Mon Jan 04 – Sun Jan 10, 2027 (20 h)
**Theme:** Linux Admin, Storage, Packages & Permissions (Modules 7–14)
- **Mon–Tue (4 h) — Linux Modules 7–8:**
  - Networking cmds (`ip addr`, `ping`, `traceroute`, `ss`, `netstat`, `lsof`, `curl`, `wget`, `nslookup`, `dig`)
  - Linux Server Installation & boot process (BIOS/UEFI → GRUB → Kernel → systemd)
- **Wed–Thu (4 h) — Linux Modules 9–12:**
  - User Admin (`useradd`, `usermod`, `userdel`, `groupadd`, `su`, `sudo`, `/etc/passwd`, `/etc/shadow`, `/etc/sudoers`)
  - Package Mgmt: **RPM vs YUM vs DNF vs APT**, repos, source builds
  - File Mounting: `mount`/`umount`, `/etc/fstab` permanent mounts, NFS/CIFS, loop mounts
- **Fri (2 h) — Linux Modules 13–14:**
  - Archival (`tar`, `zip`/`unzip`, `gzip`, `bzip2`, `xz`, split/merge, verify)
  - Disk usage (`df -h`, `du -sh`, `lsblk`, `fdisk`, **inodes `df -i`**, `ncdu`, swap space)
- **Sat (5 h) — Deep Lab (Disk Exhaustion & Logrotate):**
  - Simulate `/var/log` disk exhaustion + **deleted-open-file (`lsof +L1`)** + **inode exhaustion** and remediate cleanly
  - Configure `logrotate` with retention, compression & `copytruncate` semantics
- **Sun (5 h) — Break-Fix + Resume Prep #1:**
  - 3 h: Safe loop-mount `/etc/fstab` recovery + `cron` backup automation
  - 1 h: 20 Linux admin interview questions
  - 1 h: **Resume Prep #1:** Select single-column ATS template & audit existing bullets
- [ ] **W02 Gate Passed**

### W03 · Mon Jan 11 – Sun Jan 17, 2027 (20 h)
**Theme:** Linux Scripting/Debugging (Modules 15–21) + Git & GitHub (Modules 1–9)
- **Mon–Tue (4 h) — Linux Modules 15–17:**
  - Permissions (`chmod`, `chown`, `chgrp`, `umask`, **SUID/SGID/Sticky bit**)
  - Shell Scripting (vars, args, `if/elif/else`, `case`, `for`/`while`/`until`, functions, `set -euo pipefail`)
  - Process Mgmt (`ps`, `top`, `kill`/`pkill`/`killall`, `nice`/`renice`, `fg`/`bg`, zombie/orphan processes)
- **Wed (2 h) — Linux Modules 18–21:**
  - SSH (`ssh`, `scp`, `sftp`, `rsync`, key auth, `~/.ssh/config`, port forwarding)
  - Search (`find`, `grep` regex, `locate`, `awk`, `sed`)
  - Debugging (`dmesg`, `/var/log`, `journalctl`, `strace`, `lsof`, `tcpdump`, `vmstat`, `sar`)
- **Thu–Fri (4 h) — Git & GitHub Modules 1–9:**
  - DVCS vs SVN, `init`/`status`/`config`/`log`, `clone`/`add`/`commit`/`push`/`remote`
  - Public/Private repos, Forking, Branch protection, PRs, Code Review, GitHub Actions intro, Webhooks
  - `merge` vs `rebase`, conflict resolution, `fetch` vs `pull`, `stash`, `reset` vs `revert`, `checkout`/`switch`, `cherry-pick`
- **Sat (5 h) — Automation & Git Workflow Lab:**
  - Build a **defensive Bash health monitor** (disk, RAM, inodes, failed `systemd` units + `tar` archival + webhook alert stub)
  - Simulate 2-branch conflict → resolve with `rebase` → undo bad commit with `git revert` → `cherry-pick` hotfix
- **Sun (5 h) — Break-Fix Labs + Soft Skills #2:**
  - 3 h: Execute Bastion/SSH jump host, `tar`/`find`/`cron` nightmare, and zombie-PPID hunting drills
  - 1 h: 10 Git scenario interview questions
  - 1 h: **Soft Skills #2 (Problem Solving):** Write a 1-page RCA post-mortem for your W02 disk outage lab
- [ ] **W03 Gate Passed**

### W04 · Mon Jan 18 – Sun Jan 24, 2027 (20 h)
**Theme:** GitLab CI/CD (Modules 1–12) + Maven (Modules 1–6) + **Month 1 Gate**
- **Mon–Tue (4 h) — GitLab Modules 1–6:**
  - GitLab vs GitHub vs Bitbucket, Groups/Subgroups, Roles (Guest → Owner), Group CI Variables/Secrets
  - SSH keys vs PATs, MFA, Branch protection, GitLab Runner types & executors (Shell/Docker/K8s)
- **Wed (2 h) — GitLab Modules 7–12:**
  - `.gitlab-ci.yml`: stages, jobs, `script`, `image`, `before_script`/`after_script`, `artifacts`, `cache`, `include`/`extends`, `rules`/`when`, parallel/matrix
  - Design GitLab + Terraform & GitLab + Ansible pipeline templates (executed live in Month 4!)
- **Thu–Fri (4 h) — Maven Modules 1–6:**
  - Install JDK + Maven (`MAVEN_HOME`, `PATH`, `mvn -v`)
  - `pom.xml`, parent/child POMs, Build Lifecycle (`validate → compile → test → package → verify → install → deploy`)
  - Local repo (`.m2`), Maven Central vs Nexus/Artifactory (`settings.xml`), `groupId`/`artifactId`/`SNAPSHOT` vs Release
  - Dependency scopes (`compile`, `provided`, `runtime`, `test`, `system`), transitive mediation, plugins (`compiler`, `surefire`, `assembly`)
- **Sat (5 h) — Month 1 Capstone Project:**
  - Sample Java Maven app → `mvn test` + `mvn package` → multi-stage **`.gitlab-ci.yml`** pipeline (lint + build + test + artifact upload) with clean `README.md`
- **Sun (5 h) — 🔥 MONTHLY MOCK TEST #1 + Retro:**
  - 2 h: Timed 50-question exam (Hardware, Networking/CIDR, Linux 70+ cmds, Git, GitLab, Maven) — **Pass Gate: ≥80%**
  - 2 h: Close weak gaps + push Month 1 notes
  - 1 h: **LinkedIn Prep #1:** Draft headline & About section
- [ ] **W04 Month 1 Gate Passed (Score: ___%)**

---

# ☁️ MONTH 2 — AWS Solutions Architect Deep Dive (32 Mods · 30+ Services · AWS-1 → AWS-4)
**Dates:** Mon Jan 25 – Sun Feb 21, 2027 | **Hours:** 80 h | **Cost Safety:** Enable **$5 / $10 AWS Budget Alerts** & **destroy idle resources every Sunday!**

### W05 · Mon Jan 25 – Sun Jan 31, 2027 (20 h)
**Theme:** AWS Core, IAM, EC2, S3, CLI & Storage (Modules 1–11) + **AWS-1**
- **Mon–Tue (4 h) — Modules 1–5:** Service/Deployment models, Regions/AZs/Edge, **IAM** (Users, Groups, Policies, Roles, Keys, MFA), **EC2** (Linux/Win, Key Pairs, Launch Types, Instance Families)
- **Wed–Thu (4 h) — Modules 6–9:** **S3** (Buckets, Object vs File vs Block, Versioning, Glacier/Deep Archive, Bucket Policy vs IAM vs ACL), **AWS CLI** (profiles, `--query`), **Apache HTTPD** on EC2, **SGs & Elastic IP**
- **Fri (2 h) — Modules 10–11:** AMIs vs EBS Snapshots, **EBS vs EFS** (gp3/io2, single-AZ vs multi-AZ NFS)
- **Sat (5 h) — 🏆 AWS-1: Static Website (S3 + CloudFront + Route 53 + ACM):** Block Public Access ON, CloudFront **OAC**, TLS cert, versioning, lifecycle rule, diagram & `README.md`
- **Sun (5 h):** 3 h Custom AMI + Snapshot + EFS multi-AZ mount test · 1 h Recall quiz · 1 h **Soft Skills #3 (Teamwork):** STAR story
- [ ] **W05 Gate Passed**

### W06 · Mon Feb 01 – Sun Feb 07, 2027 (20 h)
**Theme:** VPC Networking, ELB, ASG, Route 53, SNS & SQS (Modules 12–18) + **AWS-2 & AWS-3**
- **Mon–Tue (4 h) — Modules 12–13:** **VPC** (CIDR, public/private subnets, RT, IGW), **VPC Peering, Transit Gateway, NAT GW, NACLs vs SGs**
- **Wed–Thu (4 h) — Modules 14–16:** **ELB** (ALB/NLB/GWLB, Target Groups, health checks, TLS), **ASG** (Launch Templates, scaling policies), **GoDaddy + Route 53** (Hosted Zones, Alias, Simple/Weighted/Latency/Failover/Geo routing)
- **Fri (2 h) — Modules 17–18:** **SNS** (pub/sub, fan-out), **SQS** (Standard vs FIFO, visibility timeout, DLQ)
- **Sat (5 h) — 🏆 AWS-2 (Secure Multi-AZ VPC) + 🏆 AWS-3 (Scalable Web App: EC2 + ALB + ASG + CloudWatch):** 2-AZ public/private/DB subnets, NAT GW, SSM/bastion, NACLs+SGs, ALB+ASG CPU alarm & SNS alert
- **Sun (5 h):** 3 h Break-fix stateless NACL return traffic + SNS→SQS fan-out · 1 h Interview Q&A · 1 h **Cost audit ($0 idle check!)**
- [ ] **W06 Gate Passed**

### W07 · Mon Feb 08 – Sun Feb 14, 2027 (20 h)
**Theme:** Serverless, Observability, CDN, Databases & PaaS (Modules 19–25) + **AWS-4**
- **Mon–Tue (4 h) — Modules 19–22:** **Lambda** (triggers, execution role, concurrency), **CloudWatch** (metrics, logs, alarms, insights), **CloudTrail** (audit trails), **CloudFront** (caching, OAC, signed URLs)
- **Wed–Thu (4 h) — Modules 23–25:** **RDS** (Multi-AZ vs Read Replicas, backups), **DynamoDB** (PK/SK, GSI/LSI, capacity modes, TTL), **Elastic Beanstalk** (deployment policies)
- **Fri (2 h):** Draw 3-Tier Multi-AZ AWS Architecture diagram (Route 53 → CloudFront+WAF → ALB → ASG → RDS Multi-AZ + S3 + CloudWatch)
- **Sat (5 h) — 🏆 AWS-4: 3-Tier Multi-AZ Web App:** Private app tier (ASG) + RDS Multi-AZ (private DB subnets) + public ALB + CloudFront + CloudWatch alarms + screenshots & cost sheet
- **Sun (5 h):** 3 h S3 → Lambda → DynamoDB + SNS mini-pipeline · 1 h DB/Serverless Q&A · 1 h **Tear down RDS/ALB/NAT + Resume Prep #2**
- [ ] **W07 Gate Passed**

### W08 · Mon Feb 15 – Sun Feb 21, 2027 (20 h)
**Theme:** AWS Security, Governance, Cost & Containers (Modules 26–32) + **Month 2 Gate**
- **Mon–Tue (4 h) — Modules 26–28:** **AWS Inspector** (CVE scanning), **WAF & Shield** (Web ACLs, rate limiting, DDoS), **KMS** (CMK, key policies, envelope encryption, rotation)
- **Wed–Thu (4 h) — Modules 29–30:** **Billing & Cost Mgmt** (Cost Explorer, Budgets, Savings Plans, Right-sizing), **AWS Organizations** (OUs, **SCPs**, consolidated billing)
- **Fri (2 h) — Modules 31–32:** **ECS** (Task Defs, EC2 vs Fargate, ECR), **EKS** (control plane, node groups, IRSA intro)
- **Sat (5 h) — Security & Governance Lab:** KMS CMK S3 encryption/deny test + sample SCP JSON policies + ECR/ECS Fargate smoke deploy & destroy
- **Sun (5 h) — 🔥 MONTHLY MOCK TEST #2 (AWS SAA-Style):**
  - 2 h 10 m: Timed **65-Q AWS mock** — **Pass Gate: ≥75%**
  - 1 h 50 m: Review misses + verify $0 idle spend
  - 1 h: **Soft Skills #4 (Leadership):** Practice explaining cost vs HA vs security trade-offs
- [ ] **W08 Month 2 Gate Passed (Score: ___%)**

---

# 🔷 MONTH 3 — Microsoft Azure Deep Dive (30 Mods · 30+ Services · AZ-1 → AZ-4) + AZ-104
**Dates:** Mon Feb 22 – Sun Mar 21, 2027 | **Hours:** 80 h

### W09 · Mon Feb 22 – Sun Feb 28, 2027 (20 h)
**Theme:** Azure Core, Governance, IAM, Entra ID, MFA & Key Vault (Modules 1–8) + **AZ-4**
- **Mon–Tue (4 h) — Modules 1–4:** Regions, AZs, **Paired Regions**, Availability Sets; **Management Groups → Subscriptions → Resource Groups**, Policy, Locks, Tags, **Budgets**
- **Wed–Thu (4 h) — Modules 5–7:** **Azure RBAC** (built-in/custom), **Entra ID** (**Service Principal vs Managed Identity**), **MFA & Conditional Access**
- **Fri (2 h) — Module 8:** **Azure Key Vault** (Keys, Secrets, Certs, RBAC vs Access Policy, soft-delete/purge protection)
- **Sat (5 h) — 🏆 AZ-4: Azure IAM, Entra ID, RBAC, MFA & Key Vault:** Custom RBAC role JSON, Entra groups, budget alert, Key Vault secret read via User-Assigned Managed Identity (zero hardcoded creds!)
- **Sun (5 h):** 3 h AWS↔Azure Identity cheat-sheet · 1 h AZ-104 Domain 1 quiz (30 Qs) · 1 h Optional AWS SAA-C03 readiness check
- [ ] **W09 Gate Passed**

### W10 · Mon Mar 01 – Sun Mar 07, 2027 (20 h)
**Theme:** Compute, Storage, Disks, Pricing, DNS, Watcher, VMSS & App Service (Modules 9–16) + **AZ-1 & AZ-2**
- **Mon–Tue (4 h) — Modules 9–11:** **Azure VMs** (Win/Linux, Bastion, Serial Console, Locks, Tags, Backup), **Storage** (Blob tiers, File, Table, Queue, LRS/ZRS/GRS), **Azure Disks** (tiers, snapshots, encryption)
- **Wed–Thu (4 h) — Modules 12–14:** **Pricing Calculator** (export 3-tier cost sheet), **Azure DNS** (Public/Private Zones), **Network Watcher & Topology** (IP Flow Verify, NSG Flow Logs, Packet Capture)
- **Fri (2 h) — Modules 15–16:** **VMSS** (Uniform/Flexible, autoscale, LB), **App Service** (Plans, deployment slots, custom domains)
- **Sat (5 h) — 🏆 AZ-1 (VM Mgmt) + 🏆 AZ-2 (HA Web App: VMSS + Azure LB):** AvSet VMs + tags/locks/NSGs + VMSS autoscale load test + Advisor cost checks
- **Sun (5 h):** 3 h Blob lifecycle + Private DNS + App Service slot swap · 2 h AZ-104 Domains 2 & 3 quiz *(or sit optional **AWS SAA-C03**!)*
- [ ] **W10 Gate Passed**

### W11 · Mon Mar 08 – Sun Mar 14, 2027 (20 h)
**Theme:** Azure Networking Mastery (Modules 17–23) + **AZ-3**
- **Mon–Tue (4 h) — Modules 17–19:** **VNet** (subnets, VPN/ExpressRoute, Service vs Private Endpoints), **VNet Peering** (local/global, non-transitivity), **NSGs & ASGs** (rules, Service Tags, effective rules)
- **Wed–Thu (4 h) — Modules 20–23:** **NAT Gateway**, **Azure Firewall** (App/Net/DNAT, policies, IDPS, UDRs), **Azure LB** (L4), **Application Gateway** (L7, **WAF**, SSL termination, URL routing)
- **Fri (2 h):** Compare classic **Application Gateway** vs **Application Gateway for Containers (Gateway API)**
- **Sat (5 h) — 🏆 AZ-3: Secure Segmented VNet + Cross-Region Peering:** Frontend/Backend/DB subnets, NSGs/ASGs, NAT GW, Global Peering, Network Watcher verification, IP plan doc
- **Sun (5 h):** 3 h Break-fix NSG conflict + `test-ip-flow` + App GW routing · 1 h AZ-104 Domain 4 quiz (40 Qs) · 1 h **Soft Skills #5 (Interview Presence):** Whiteboard AWS vs Azure networking
- [ ] **W11 Gate Passed**

### W12 · Mon Mar 15 – Sun Mar 21, 2027 (20 h)
**Theme:** Traffic Manager, CDN, Images, MySQL, Monitor/KQL, Storage Security & File Mounts (Modules 24–30) + **Month 3 Gate**
- **Mon–Tue (4 h) — Modules 24–27:** **Traffic Manager** (routing methods, DR), **Azure CDN**, **Custom Images & Snapshots** (Compute Gallery), **Azure Database for MySQL** (Flexible Server, HA, PITR)
- **Wed–Thu (4 h) — Modules 28–30:** **Azure Monitor** (metrics, alerts, App Insights, **Log Analytics + KQL**), **Storage Security** (SAS, Entra RBAC, CMK, Firewalls, ATP), **Mount Azure File Share** (Linux SMB/fstab + Windows)
- **Fri (2 h):** Write 10 reusable **KQL queries** + mount Azure File Share on Linux VM
- **Sat (5 h):** Complete full **AWS ↔ Azure 30-Service Comparison Matrix** + tear down all idle Azure Resource Groups
- **Sun (5 h) — 🔥 MONTHLY MOCK TEST #3 (AZ-104 Full Timed Mock):**
  - 2 h: **60-question AZ-104 mock** — **Pass Gate: ≥78%**
  - 2 h: Review weak domains; book **AZ-104 Exam for Sun Apr 4, 2027**
  - 1 h: **Resume Prep #3:** Add Azure Projects #1–#4 & Multi-Cloud matrix
- [ ] **W12 Month 3 Gate Passed (Score: ___%)**

---

# ⚙️ MONTH 4 — DevOps Automation, Containers & Kubernetes (Projects #5–#8)
**Dates:** Mon Mar 22 – Sun Apr 25, 2027 | **Hours:** 100 h (5 Weeks)

### W13 · Mon Mar 22 – Sun Mar 28, 2027 (20 h)
**Theme:** Terraform IaC (Modules 1–18) + **AWS-8 & AZ-8**
- **Mon–Tue (4 h) — Modules 1–10:** IaC, AWS & Azure providers, `init`/`fmt`/`validate`/`plan`/`apply`/`destroy`, **Remote State & Locking** (S3+DynamoDB / Azure Blob lease)
- **Wed–Thu (4 h) — Modules 11–18:** `variables`/`outputs`/`locals`, `count` vs `for_each`, `dynamic`, `data` sources, **Workspaces** (`dev`/`stage`/`prod`), **Local vs Remote Modules**, `terraform import` & drift
- **Fri (2 h):** Design reusable `modules/` + `envs/dev` + `envs/prod` layout
- **Sat (5 h) — 🏆 AWS-8 + 🏆 AZ-8 (Reusable Terraform Modules):** Modules covering core AWS (VPC/EC2/S3/IAM/SG) & Azure (VNet/VM/Storage/KV/NSG) with remote backends + `tflint` + `README.md`
- **Sun (5 h):** 3 h Simulate state drift + lock hijack (`force-unlock`) · 2 h **AZ-104 Final Mock #2** (target ≥85%)
- [ ] **W13 Gate Passed**

### W14 · Mon Mar 29 – Sun Apr 04, 2027 (20 h)
**Theme:** Jenkins CI/CD (Modules 1–14) + GitLab+TF + **AWS-5 & AZ-6** + **🎯 AZ-104 Exam**
- **Mon–Tue (4 h) — Modules 1–8:** Install, plugins, backup/DR, **Build Periodically / Poll SCM / Webhooks**, Freestyle/Pipeline/Matrix/**Multibranch** jobs
- **Wed–Thu (4 h) — Modules 9–14:** **Declarative vs Scripted `Jenkinsfile`**, parallel stages, **Master-Agent (SSH/JNLP)**, RBAC security, workspace cleanup
- **Fri (2 h):** Secrets management / **OIDC**, `trivy`, **GitLab CI + Terraform plan/apply** with manual approval gate
- **Sat (5 h) — 🏆 AWS-5 + 🏆 AZ-6 (Cloud Infra with Jenkins CI/CD):** Parameterized Jenkinsfile (`dev`/`prod`) with `plan → approval → apply` provisioning AWS/Azure infra
- **Sun (5 h) — 🎯 TARGET EXAM: Microsoft AZ-104 (Apr 4, 2027):** Light trap-note review → sit exam → rest & celebrate! *(7-day buffer if rescheduled)*
- [ ] **W14 Gate Passed / AZ-104: _____**

### W15 · Mon Apr 05 – Sun Apr 11, 2027 (20 h)
**Theme:** Docker Mastery (Modules 1–18) + **AWS-6 & AZ-5**
- **Mon–Tue (4 h) — Modules 1–12:** Containers vs VMs (namespaces/cgroups), Engine/`runc`, immutable layers, CLI (`exec` vs `attach`, `inspect`, `stats`), **Docker Hub / ECR / ACR**
- **Wed–Thu (4 h) — Modules 13–18:** `Dockerfile` (`CMD` vs `ENTRYPOINT`, `HEALTHCHECK`, non-root `USER`), **Multi-stage & distroless builds (<50 MB!)**, Networking (`bridge`/`host`/`none`/`overlay`), Volumes/Bind mounts, `docker-compose.yml`
- **Fri (2 h):** **Trivy** image scan gate (`HIGH`/`CRITICAL`), `.dockerignore`, digest pinning
- **Sat (5 h) — 🏆 AWS-6 + 🏆 AZ-5 (Python Docker CI/CD):** Multi-stage Python API image + Trivy scan → Jenkins pushes to **ECR** (deploy ECS/EC2) & **ACR** (deploy Web App/VM)
- **Sun (5 h):** 3 h 3-tier `docker-compose.yml` (UI + API + DB + volume + bridge + healthchecks) · 1 h Docker Q&A · 1 h **Resume Prep #4**
- [ ] **W15 Gate Passed**

### W16 · Mon Apr 12 – Sun Apr 18, 2027 (20 h)
**Theme:** Ansible (Modules 1–18) + GitLab + Ansible
- **Mon–Tue (4 h) — Modules 1–9:** Agentless arch, `ansible.cfg`, passwordless SSH, YAML linting, **Static vs Dynamic Inventory** (AWS/Azure plugins), Ad-hoc cmds (`--become`)
- **Wed–Thu (4 h) — Modules 10–18:** **Ansible Vault**, **Galaxy & Roles** (`ansible-galaxy init`), Playbooks/tags/`block-rescue-always`, **Handlers & `notify`**, **Jinja2 templates (`.j2`)**, Variable precedence
- **Fri (2 h):** Refactor patching/hardening playbook into proper **Roles + Handlers + Vault**
- **Sat (5 h) — Ansible Real-Time Lab:** Configure TF-provisioned cloud VMs with idempotent Roles (`common`, `docker`, `nginx-apache`, `app`) — verify `changed=0` on 2nd run + GitLab CI trigger!
- **Sun (5 h):** 3 h Broken playbook debug + dynamic inventory · 1 h Ansible Q&A · 1 h **LinkedIn Overhaul** (headline, About, 30+ skills, top 3 Featured repos)
- [ ] **W16 Gate Passed**

### W17 · Mon Apr 19 – Sun Apr 25, 2027 (20 h)
**Theme:** Kubernetes Mastery (Modules 1–22) + **AWS-7 (EKS) & AZ-7 (AKS)** + **🚀 Warm Outreach Starts!**
- **Mon–Tue (4 h) — Modules 1–11:** Architecture (Control Plane + Worker), K8s API, Desired vs Actual state, Pods/RS/Deployments, **Rolling/Canary/Rollback**, **HPA/VPA/Cluster Autoscaler**
- **Wed–Thu (4 h) — Modules 12–22:** Services (`ClusterIP`/`NodePort`/`LB`), Ingress & Gateway API, ConfigMaps, Secrets, Namespaces, Minikube/`kind`, Logging (EFK/Prom/Grafana), `kubectl` imperative speed drills
- **Fri (2 h) — CKA Deep Topics Sweep:** RBAC, NetworkPolicy, TLS certs, `etcd` backup/restore, `kubeadm` upgrade, PV/PVC/StorageClass, Troubleshooting
- **Sat (5 h) — 🏆 AWS-7 (EKS + TF + Jenkins) + 🏆 AZ-7 (AKS + TF + Jenkins):** Terraform-provisioned managed K8s → Jenkins CI/CD deploy → Ingress + HPA + ConfigMap/Secret + probes
- **Sun (5 h) — 🔥 MONTHLY MOCK TEST #4 + Warm Outreach Launch:**
  - 2 h: Timed 60-Q test (TF, Jenkins, Docker, Ansible, K8s) — **Pass Gate: ≥80%**
  - 2 h: K8s break-fix (`OOMKilled`, failed rollback, `CrashLoopBackOff`, CoreDNS failure)
  - 1 h: **🚀 Turn on "Open to Work" (recruiters) + send 10 targeted DMs**
- [ ] **W17 Month 4 Gate Passed (Score: ___%)**

---

# 🐍 MONTH 5 — Python, Observability, GenAI Capstone, Certs & Job Launch
**Dates:** Mon Apr 26 – Sun May 30, 2027 | **Hours:** 100 h (5 Weeks)

### W18 · Mon Apr 26 – Sun May 02, 2027 (20 h)
**Theme:** Python for DevOps (Modules 1–20)
- **Mon–Tue (4 h) — Modules 1–9:** venv, types, strings/f-strings, lists/arrays, tuples, nested dicts, sets, control flow & generators
- **Wed–Thu (4 h) — Modules 10–16:** functions (`*args`/`**kwargs`/lambda), **OOP** (classes, inheritance, `__init__`/`__str__`), file/JSON/YAML handling, custom exceptions, **`argparse`/`subprocess`/cron**
- **Fri (2 h) — Modules 17–20:** **`requests` API handling** (auth, retries, pagination), `pandas`/`numpy` intro, **Flask REST API** (`/health`, `/metrics`, webhook)
- **Sat (5 h) — 🏆 Python DevOps Automation Lab:**
  - Tool 1: **AWS Boto3 Orphan EC2/EBS/Snapshot Cleaner** (`--dry-run`, JSON report, webhook alert)
  - Tool 2: **Flask GitHub → Jira/Slack Webhook** (Dockerized + `pytest` unit tests!)
- **Sun (5 h):** 2 h CKA Mock #1 + Lightning Lab · 2 h **Resume vFINAL** (ATS PDF + quantified bullets) · 1 h Job Tracker setup + 10 DMs
- [ ] **W18 Gate Passed**

### W19 · Mon May 03 – Sun May 09, 2027 (20 h)
**Theme:** Prometheus & Grafana (Modules 1–8) + **🚀 FULL JOB APPLICATIONS LIVE!**
- **Mon–Tue (4 h) — Modules 1–4:** TSDB & pull model, **Exporters** (`node_exporter`, `cAdvisor`, `kube-state-metrics`), Docker Compose & Helm (`kube-prometheus-stack`), **PromQL** (`rate`, `histogram_quantile`, burn rates), **Alertmanager**
- **Wed–Thu (4 h) — Modules 5–8:** Grafana dashboards, variables, panels (time-series, gauge, heatmap), **CI/CD pipeline monitoring** (Jenkins/GitLab/ArgoCD build time, failure rate, alerts)
- **Fri (2 h):** Compare `Prometheus + Grafana` vs `Datadog` vs `Dynatrace` (alert fatigue, cost, cardinality)
- **Sat (5 h) — 🏆 Full Observability Lab:** `kube-prometheus-stack` + Python Flask `/metrics` + CI/CD Grafana dashboard + firing `>90% CPU` Alertmanager rule with runbook link
- **Sun (5 h):** 2 h **CKA `killer.sh` #1** · 2 h **Apply to 15–20 tailored roles** · 1 h 10 recruiter follow-ups + Golden Signals drill
- [ ] **W19 Gate Passed**

### W20 · Mon May 10 – Sun May 16, 2027 (20 h)
**Theme:** Generative AI & AIOps Capstone + **🎯 CKA EXAM TARGET**
- **Mon–Tue (4 h):** GenAI/LLMs, **Prompt Engineering** (few-shot, JSON, CoT), AI-assisted SQL/Python/Terraform/Bash + security review, ChatGPT/Claude/Gemini workflows
- **Wed–Thu (4 h):** Embeddings & **RAG**, SRE Runbook Chatbot, AI Security (prompt injection, PII/secret redaction), doc/image/code gen, speech-to-text & Robotics/GenAI overview
- **Fri (2 h):** Wrap an **AIOps Log Analyzer / Runbook RAG Assistant** in **Streamlit** + Dockerfile
- **Sat (5 h) — 🏆 Flagship End-to-End Capstone:** Wire unified README & architecture diagram: `Git → Maven/Pytest → Docker Multi-Stage + Trivy → Jenkins/GitLab CI → Terraform (AWS/Azure) → Ansible → EKS/AKS → Prom+Grafana → Streamlit AI Runbook Assistant`
- **Sun (5 h) — 🎯 TARGET EXAM: CKA (May 16, 2027):** Sit CKA *(once `killer.sh` ≥85–90%; +7d buffer if needed)* + Afternoon **Application Sprint #2 (15–20 roles)**
- [ ] **W20 Gate Passed / CKA: _____**

### W21 · Mon May 17 – Sun May 23, 2027 (20 h)
**Theme:** Technical Mock Interviews, System Design & Portfolio Audit
- **Mon (2 h):** Mock #1 — Linux, Networking, Git/GitLab, Maven & Scripting
- **Tue (2 h):** Mock #2 — AWS + Azure Architecture & Multi-Cloud Trade-offs
- **Wed (2 h):** Mock #3 — Terraform, Jenkins, Docker, Ansible & DevSecOps
- **Thu (2 h):** Mock #4 — Kubernetes, Troubleshooting, Prometheus/Grafana & Python/AIOps
- **Fri (2 h):** Lock **6 STAR stories** (Outage, Automation, Conflict, Deadline, Cost, Security)
- **Sat (5 h):** Whiteboard **3 System Design Scenarios** (99.99% HA 3-Tier DR, Zero-Downtime Canary GitOps, 3rd-Party API Resilience)
- **Sun (5 h):** 3 h Final GitHub audit (diagrams, zero secrets, working READMEs) · 2 h **Application Sprint #3 (15–20 roles)**
- [ ] **W21 Gate Passed**

### W22 · Mon May 24 – Sun May 30, 2027 (20 h)
**Theme:** Live Drills, Negotiation & Transition to Offer Pipeline
- **Mon–Wed (6 h):** **Blank-file 15-min drills (zero AI!)**: Dockerfile, K8s Deployment+HPA+Ingress, Terraform VPC module, Jenkinsfile, Bash/Python script
- **Thu (2 h):** Full 60-min live peer/mentor mock + 30-min feedback
- **Fri (2 h):** Compensation research, negotiation scripts, notice-period strategy
- **Sat (5 h):** 3 h Patch top 3 weakest interview gaps · 2 h **Application Sprint #4 (15–20 roles + HM DMs)**
- **Sun (5 h):** 🏁 Final `syllabus-tracker.md` sign-off → move to **10 h/wk Interview Maintenance Mode** until offer signed!
- [ ] **W22 COMPLETE — OFFER PIPELINE ACTIVE!**
