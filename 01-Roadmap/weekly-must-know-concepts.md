# 🧠 Weekly Must-Know Concepts — 5-YOE DevOps & Multi-Cloud Mastery (W01–W22)

> **Purpose:** Your **exact knowledge contract** for every week (`Dec 28, 2026 – May 30, 2027`). Do not mark a week complete until you can **explain the concepts without notes** and pass the **"Can You Do This Cold?"** exit checks.
>
> **Time Slots:** Mon–Fri `08:00–10:00 AM` · Sat–Sun `08:00–10:00 AM` & `08:00–11:00 PM` (20 hrs/wk)
> **Companions:** [5-month-master-plan.md](5-month-master-plan.md) · [course-resources-guide.md](course-resources-guide.md)

---

# 🧱 MONTH 1 — Foundations (Hardware, Networking, Linux, Git, GitLab, Maven)

## W01 · Dec 28, 2026 – Jan 03, 2027 — Hardware, Networking & Linux Core (M01–M06)
**Study:** Jason Dion A+ (hardware only) + Network+ (`N10-009`) + Imran Afzal Linux (start)

### Must-Know Concepts
- **Compute & Hardware Internals:** Physical cores vs hyperthreading vs vCPU (cloud sizing!); L1/L2/L3 cache; RAM vs swap vs OOM Killer trigger; ECC memory; NUMA basics; BIOS vs UEFI + GPT vs MBR boot disks.
- **Storage Physics:** HDD vs SATA SSD vs NVMe; **IOPS vs Throughput (MB/s) vs Latency**; random vs sequential workloads; **RAID 0** (stripe, zero fault tolerance), **RAID 1** (mirror, 50% capacity), **RAID 5** (parity, min 3 disks, write penalty), **RAID 10** (stripe of mirrors, best DB choice).
- **OSI & TCP/IP Layers:** Exact encapsulation (`Data → Segment → Packet → Frame → Bits`); L2 (MAC/ARP/VLAN/Switch) vs L3 (IP/Routing/ICMP) vs L4 (TCP/UDP/Ports/NLB) vs L7 (HTTP/DNS/TLS/ALB).
- **IPv4 CIDR & Subnetting (Memorize!):** `/16` (65,536), `/20` (4,096), `/24` (256), `/25` (128), `/26` (64), `/27` (32), `/28` (16); RFC 1918 private ranges (`10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`); **cloud reserved IPs** (**AWS reserves 5/subnet**, **Azure reserves 5/subnet**!).
- **Core Protocols & Ports:** TCP 3-way handshake (`SYN → SYN-ACK → ACK`), `FIN`/`RST`, TIME_WAIT/ephemeral ports; UDP use cases (DNS, NTP, QUIC); DNS recursion (`Root → TLD → Authoritative`), `A`/`AAAA`/`CNAME`/`ALIAS`/`MX`/`TXT`/`NS`, TTL caching; DHCP DORA; NAT/SNAT/DNAT/PAT; HTTP/1.1 vs HTTP/2 vs HTTP/3, status codes (`2xx/3xx/401 vs 403/404/429/500/502/503/504`); TLS 1.3 handshake, cert chain, SAN, mTLS; Ports: `22, 25, 53, 80, 123, 389, 443, 445, 636, 1433, 3306, 5432, 6379, 6443, 8080, 9090, 9100`.
- **Linux FHS & Basics:** `/bin`, `/sbin`, `/usr`, `/etc`, `/var` (logs/spool!), `/tmp`, `/dev`, `/opt`, `/boot`, `/home`, **`/proc`** & **`/sys`** virtual filesystems; absolute vs relative paths; `stdin(0)/stdout(1)/stderr(2)`, pipes `|`, redirection `> >> 2>&1`; globs (`* ? []`); `vi`/`vim` survival (`i`, `Esc`, `:wq`, `:q!`, `dd`, `yy`, `p`, `/pattern`, `:%s/a/b/g`).
- **Systemd & Env Vars:** Unit files (`/etc/systemd/system/`), `systemctl start/stop/restart/reload/enable/mask/status`, targets (`multi-user.target` vs `graphical.target`), `env`, `printenv`, `export`, `$PATH` lookup order, `/etc/environment` vs `/etc/profile` vs `~/.bashrc`.

### 5-YOE Production Gotchas
- **502 vs 503 vs 504:** `502` = upstream crashed/invalid response; `503` = no healthy backends/overloaded; `504` = backend timed out (keep-alive/LB timeout mismatch!).
- **`/28` in AWS/Azure only gives 11 usable IPs** (16 − 5 reserved), NOT 14 — huge trap in EKS/AKS subnet planning!
- `systemctl reload` vs `restart` (graceful SIGHUP vs drop active connections!).

### Can You Do This Cold?
- [ ] Split `10.10.0.0/16` on paper into 2 public `/24`, 2 private app `/22`, and 2 private DB `/24` subnets across 2 AZs with zero overlap.
- [ ] Explain end-to-end packet flow for `curl -v https://api.example.com` (ARP → DNS → TCP → TLS → HTTP).
- [ ] Write & enable a custom `systemd` service unit with `Restart=always` and verify it survives reboot.

---

## W02 · Jan 04 – Jan 10, 2027 — Linux Admin, Storage, Packages & Troubleshooting (M07–M14)
**Study:** Imran Afzal Linux (admin/storage/networking)

### Must-Know Concepts
- **Linux Networking CLI:** `ip a`, `ip route`, `ip neigh` (ARP), `ss -tulpn` (replaces `netstat`), `ping`, `traceroute`/`mtr`, `dig +short`, `dig +trace`, `nslookup`, `curl -ivkL --resolve`, `wget`, `lsof -i :PORT`.
- **Boot Process:** BIOS/UEFI → MBR/GPT → Bootloader (**GRUB2**) → Kernel (`vmlinuz` + `initramfs` drivers!) → `PID 1` (`systemd`) → Targets → Login/services.
- **Users, Groups & Privilege Escalation:** `/etc/passwd` (7 fields), `/etc/shadow` (hash/expiry), `/etc/group`, `useradd -m -s -G`, `usermod -aG` (**never omit `-a`!**), `passwd -l/-e`, `su` vs `su -` (login shell env!), `sudo` & **`visudo`** (`/etc/sudoers.d/`), `NOPASSWD` risks.
- **Package Management:** RHEL (`rpm -qa/-qf/-ql`, `yum`/`dnf` repo files in `/etc/yum.repos.d/`, GPG keys, `dnf history undo`) vs Debian/Ubuntu (`dpkg`, `apt update/upgrade/autoremove`, `/etc/apt/sources.list.d/`).
- **Storage, Mounting & LVM:** Block devices (`lsblk`, `blkid`, `fdisk`/`parted`), filesystems (`ext4` vs `xfs` — XFS can grow but **cannot shrink!**), **LVM** (`PV → VG → LV` + online `lvextend -r`), `mount`/`umount`, **`/etc/fstab` fields (6 cols) + UUID vs `/dev/sdX` + `nofail`**, NFS vs CIFS/SMB mounts, loop mounts.
- **Archival & Disk/Inodes:** `tar -czf/-xzf/-tzf/-C`, `gzip`/`bzip2`/`xz`, `df -h`, **`df -i` (inodes!)**, `du -shx * | sort -h`, `ncdu`, swap (`mkswap`, `swapon`, `vm.swappiness`), `logrotate` (`daily`, `rotate`, `maxsize`, `compress`, `delaycompress`, `notifempty`, `create`, **`copytruncate`**).

### 5-YOE Production Gotchas
- **Disk shows 100% full in `df -h` but `du -sh` shows low usage?** A running process holds an open descriptor to a **deleted file**! Find via `lsof +L1` and truncate (`> /proc/<pid>/fd/<fd>`) or gracefully reload/restart — `rm` only unlinks the directory entry!
- **Disk has free GBs but "No space left on device"?** **Inode exhaustion (`df -i`)** from millions of tiny files (session/spool/cache).
- **Bad `/etc/fstab` entry hangs boot into emergency mode!** Always test with **`mount -a`** before rebooting, use UUIDs, and add `nofail` for non-critical mounts!
- **`logrotate copytruncate` race condition:** Truncating active JVM logs can lose lines written between copy and truncate — prefer app-native rotation or `postrotate` signal where supported.

### Can You Do This Cold?
- [ ] Diagnose & reclaim space from a deleted-open-file without rebooting.
- [ ] Create a loop-backed LVM volume, format XFS, mount via UUID in `/etc/fstab`, verify with `mount -a`, and safely extend it online.
- [ ] Write a `logrotate` config with `dateext`, `compress`, `create 0640`, and dry-run test via `logrotate -d`.

---

## W03 · Jan 11 – Jan 17, 2027 — Linux Permissions, Scripting, Debugging & Git/GitHub (M15–M21 + Git M01–M09)
**Study:** Imran Afzal Linux (scripting/perf) + Colt Steele Git & GitHub *(or freeCodeCamp Git)*

### Must-Know Concepts
- **Permissions & Special Bits:** `rwx` (`4/2/1`) for files vs **directories** (`x` = enter/traverse, `w` = create/delete inside!), `chmod` octal & symbolic, `chown`/`chgrp`, **`umask`** (files `666 - umask`, dirs `777 - umask`), **SUID (`4xxx`)**, **SGID (`2xxx`)**, **Sticky Bit (`1xxx` on `/tmp`!)**, `chattr +i` immutable flag.
- **Process Management & Signals:** `ps aux`, `ps -ef --forest`, `top`/`htop` (**load average** = runnable + uninterruptible `D` state over 1/5/15m!), signals: `SIGTERM(15)` (graceful) vs `SIGKILL(9)` (un-catchable) vs `SIGHUP(1)` (reload); `nice`/`renice`; `nohup`, `bg`/`fg`; **Zombie (`Z`)** (dead child awaiting parent `wait()` — kill **parent**, not zombie!) vs **Orphan** (adopted by PID 1).
- **Defensive Bash Scripting:** `#!/usr/bin/env bash`, **`set -euo pipefail`**, `IFS=$'\n\t'`, quoting `"$var"`, `$1`/`$@`/`$#`/`$?`, `[[ ... ]]` vs `[ ... ]`, `if/case/for/while`, functions & `local`, `trap cleanup EXIT`, `mktemp`, `jq` parsing.
- **SSH & File Transfer:** `ssh-keygen -t ed25519`, `~/.ssh/authorized_keys` (`0600`, `~/.ssh` = `0700`), `~/.ssh/config`, **Jump Host (`ProxyJump -J`)**, local/remote/dynamic port forwarding (`-L`, `-R`, `-D`), `scp` vs `rsync -avz --delete --dry-run`.
- **Search & Text Processing:** `find` (`-type`, `-name`, `-mtime`, `-size`, `-perm`, `-exec ... +`), `grep -rnEi`, regex basics, **`awk`** (`-F`, `$1`, `$NF`, `NR`, `END{}`), **`sed -i`** (substitution, delete lines), `cut`/`sort`/`uniq -c`/`tr`/`xargs`.
- **Deep Debugging Stack:** `dmesg -T`, `journalctl -u svc -f --since`, `strace -p <pid> -e trace=openat,connect`, `tcpdump -ni any port 443`, `vmstat 1` (`r`, `si/so`, `wa`), `iostat -xz 1`, `free -h` (`available` vs `free`!), `sar`.
- **Git Internals & Workflows:** Working tree → Staging (Index) → Local Repo (`.git/objects`: blob, tree, commit, SHA-1) → Remote; **`merge` vs `rebase`** (never rebase shared public branches!), **3-way conflict resolution**, `fetch` vs `pull`, `stash` (`push -u`, `pop`, `apply`), **`reset --soft / --mixed / --hard`** vs **`revert`** (safe for pushed history!), `cherry-pick`, `reflog` (save deleted commits!), **Git Flow vs Trunk-Based**, branch protection & PR reviews, `.gitignore`.

### 5-YOE Production Gotchas
- **High Load Average with low CPU%?** Check **`D` state (uninterruptible disk/NFS I/O wait)** via `vmstat` (`wa`) and `ps aux`!
- **`kill -9` on a zombie does nothing** — it's already dead; inspect PPID (`ps -o ppid= -p <zpid>`).
- **Accidentally ran `git reset --hard`?** Recover within 90 days via **`git reflog`**!
- **Never commit a secret and "just delete it in the next commit"** — it stays in Git history forever; rotate the secret + scrub with `git filter-repo`!

### Can You Do This Cold?
- [ ] Write a Bash script (`set -euo pipefail`, `trap`) that checks disk/inode/`systemd` health, rotates logs >100 MB with `tar`, and exits non-zero on threshold breach.
- [ ] Create a Git merge conflict on two branches, resolve it via **`git rebase`**, revert a pushed commit with `git revert`, and cherry-pick a hotfix cleanly.

---

## W04 · Jan 18 – Jan 24, 2027 — GitLab CI/CD (M01–M12) & Maven (M01–M06) + Month 1 Gate
**Study:** Valentin Despa GitLab CI/CD *(or TechWorld with Nana)* + Bharath Thippireddy Maven

### Must-Know Concepts
- **GitLab Hierarchy & Security:** Groups → Subgroups → Projects; Roles (`Guest`, `Reporter`, `Developer`, `Maintainer`, `Owner`); Protected Branches & Protected Tags; **CI/CD Variables** (Masked, Protected, File-type, Group vs Project scope); Deploy Tokens vs Project Access Tokens vs SSH keys.
- **GitLab Runners:** Shared vs Group vs Project runners; **Executors** (`shell` vs `docker` vs `kubernetes` — ephemeral isolation!); tags matching, concurrency, runner registration token / auth token.
- **`.gitlab-ci.yml` Mastery:** `stages`, `default`, `image`, `services` (e.g., Postgres/DinD), `before_script`/`after_script`/`script`, **`artifacts` (pass outputs between stages)** vs **`cache` (speed up deps like `.m2/`)**, `dependencies`/`needs` (**DAG parallel execution!**), `rules` (`if`, `changes`, `when: manual`), `only`/`except` (legacy), `include` (local/remote/template) & `extends` (DRY pipelines!), `environments` + rollback.
- **GitLab + IaC/Config Blueprints:** Storing Terraform state in GitLab HTTP backend, `plan` MR artifact → manual `apply` on `main`; Ansible dynamic execution with masked SSH key & Vault password variables.
- **Maven Build Automation:** `pom.xml` coordinates (**GAV:** `groupId`, `artifactId`, `version`); **`SNAPSHOT` vs `RELEASE`** (immutable releases!); **Build Lifecycle** (`validate → compile → test → package → verify → install → deploy`); local repo (`~/.m2/repository`), Central vs **Nexus/Artifactory** (`settings.xml` mirrors/servers); **Dependency Scopes** (`compile`, `provided`, `runtime`, `test`, `system`); transitive dependencies & conflict mediation (**nearest definition wins!**); `<dependencyManagement>` & parent/child multi-module POMs; plugins (`compiler`, `surefire`, `failsafe`, `assembly`/`shade`).

### 5-YOE Production Gotchas
- **`artifacts` vs `cache`:** Never use `cache` to pass compiled JARs to the deploy stage — cache is best-effort and may be cold! Use **`artifacts`**.
- **Slow Maven builds in CI?** Cache `~/.m2/repository`, run `mvn -B -T 1C` (batch mode, parallel threads), and use dependency caching layers in Docker!
- **Masked GitLab variable fails to mask** if it's <8 chars, contains spaces/newlines, or lacks proper regex format.

### Can You Do This Cold?
- [ ] Write a multi-stage `.gitlab-ci.yml` with `lint → build → test → package`, caching `.m2/`, saving the `.jar` as an artifact, and gating `deploy` with `rules: when: manual` on `main`.
- [ ] Pass **Month 1 Mock Test #1 (≥80%)**.

---

# ☁️ MONTH 2 — AWS Solutions Architect (32 Modules, AWS-1 → AWS-4)

## W05 · Jan 25 – Jan 31, 2027 — AWS Core, IAM, EC2, S3, CLI & Block/File Storage (M01–M11)
**Study:** Stéphane Maarek SAA-C03 + Veeramalla AWS Zero to Hero (M01–M11)

### Must-Know Concepts
- **Global Infrastructure:** Regions, **Availability Zones** (isolated power/cooling/fiber, low-latency links), Local Zones, Wavelength, Edge Locations & Regional Edge Caches; Shared Responsibility Model (Security *of* vs *in* the Cloud).
- **IAM Deep Mechanics:** Root account (lock down + MFA, zero access keys); Users, Groups, **IAM Policies** (JSON `Effect/Principal/Action/Resource/Condition`), **Evaluation Logic** (**Explicit DENY always overrides ALLOW** → Default Deny!); Identity-based vs Resource-based policies; **IAM Roles + STS `AssumeRole`** (temporary creds!), Instance Profiles (never put keys on EC2!), **Permissions Boundaries**, MFA enforcement, Access Analyzer.
- **EC2 Compute:** Families (`T` burstable credits, `M` general, `C` compute, `R` memory, `I/D` storage, `G/P` GPU, Graviton ARM cost win!); Launch Types (**On-Demand, Savings Plans, Reserved [Std/Conv], Spot [interruptible, 2-min notice!], Dedicated Host/Instance**); **IMDSv2** (session token — blocks SSRF!); User Data (runs once at boot as root!), Key Pairs, Placement Groups (`Cluster`, `Spread`, `Partition`).
- **S3 Mastery:** Object vs Block vs File; **Strong read-after-write consistency**; Bucket naming (global unique), Versioning, **Storage Classes** (`Standard`, `Intelligent-Tiering`, `Standard-IA`, `One Zone-IA`, `Glacier Instant/Flexible/Deep Archive`), Lifecycle rules, CRR/SRR replication, **Block Public Access** + **Bucket Policy vs ACL vs IAM**, Encryption (`SSE-S3`, `SSE-KMS`, `SSE-C`), Presigned URLs, S3 Event Notifications, Object Lock (WORM), VPC Gateway Endpoint (free!).
- **EC2 Storage & Images:** **AMI** (baking golden images, region-scoped, copy cross-region) vs **EBS Snapshot** (incremental in S3!); **EBS** (`gp3` baseline 3k IOPS decoupled from size!, `io2`, `st1`, `sc1`, single-AZ attach, Multi-Attach io2 only, DeleteOnTermination) vs **EFS** (managed NFSv4, **Multi-AZ**, elastic, POSIX, bursting vs provisioned) vs **Instance Store** (ephemeral, ultra-fast).
- **AWS CLI & Security Basics:** Named profiles (`~/.aws/credentials` & `config`), `--query` (JMESPath), `--output table/json/text`, pagination, `aws s3 sync`; **Security Groups** (stateful, allow-only, instance/ENI level) vs Elastic IP (billed when idle or attached!).

### 5-YOE Production Gotchas
- **IMDSv1 SSRF vulnerability:** Always enforce `HttpTokens=required` (**IMDSv2**) on every EC2 Launch Template!
- **AWS charges for idle IPv4 addresses (including Elastic IPs)** since 2024 — audit & release!
- **S3 Cross-Account access** requires **both** IAM policy in Account B *and* Bucket Policy in Account A (plus KMS key policy if SSE-KMS!).

### Can You Do This Cold?
- [ ] Build **AWS-1**: Private S3 static site served via CloudFront **OAC** (Block Public Access ON), ACM TLS, Route 53 Alias, versioning + lifecycle rule.
- [ ] Create custom AMI, attach & format `gp3` EBS volume, and mount shared EFS across 2 AZs.

---

## W06 · Feb 01 – Feb 07, 2027 — VPC, Routing, ELB, ASG, Route 53, SNS & SQS (M12–M18)
**Study:** Stéphane Maarek SAA-C03 + Veeramalla AWS (VPC/LB/Route53)

### Must-Know Concepts
- **VPC Design:** CIDR non-overlapping planning (think future peering/VPN!), Public vs Private App vs Private DB subnets across ≥2 AZs, **Route Tables** (longest-prefix match!), **IGW** (1/VPC, requires public IP or EIP), **Egress-only IGW** (IPv6).
- **Private Connectivity & Security:** **NAT Gateway** (AZ-scoped — **1 per AZ for HA!**, managed, billed hourly + per GB; placed in *public* subnet!) vs NAT Instance; **VPC Peering** (**non-transitive!**, overlapping CIDRs forbidden) vs **Transit Gateway** (hub-and-spoke transitive routing, centralizes egress/inspection); **VPC Endpoints** (Gateway: S3/DynamoDB = **free**; Interface/PrivateLink: ENI-based private DNS); **NACLs** (subnet-level, **stateless**, rule numbers, ALLOW & DENY — must allow ephemeral return ports `1024–65535`!) vs **Security Groups** (stateful, allow-only, reference another SG ID!).
- **Elastic Load Balancing (ELB):** **ALB** (L7 HTTP/HTTPS/gRPC, path/host/header routing, WAF, stickiness, WebSockets, TLS termination) vs **NLB** (L4 TCP/UDP/TLS, static IP/EIP, ultra-low latency, preserves client IP) vs **GWLB** (L3 bump-in-the-wire inspection appliances); Target Groups, Health Checks, **Cross-Zone LB**, Connection Draining (`deregistration_delay`).
- **Auto Scaling Groups (ASG):** **Launch Templates** (not deprecated Launch Configs), Min/Desired/Max, Scaling policies (**Target Tracking**, Step, Simple, Scheduled), **ELB health check vs EC2 health check** (`health_check_grace_period`), Lifecycle hooks, Instance Refresh, Mixed Instances Policy (On-Demand + Spot).
- **Route 53 & DNS:** Public vs Private Hosted Zones, **`Alias` vs `CNAME`** (Alias works at zone apex `example.com` + free queries to AWS resources!), GoDaddy NS delegation; **Routing Policies** (Simple, Weighted, Latency, Failover Active-Passive, Geolocation, Geoproximity, MultiValue Answer) + Health Checks.
- **Decoupling (SNS & SQS):** **SNS** (pub/sub push, fan-out to SQS/Lambda/HTTP/Email, FIFO topics) vs **SQS** (pull queue: **Standard** [at-least-once, best-effort order] vs **FIFO** [exactly-once, strict order, 300/3k TPS]; **Visibility Timeout**, Long Polling `20s`, **Dead-Letter Queue (DLQ)** + `maxReceiveCount`).

### 5-YOE Production Gotchas
- **Single NAT Gateway in AZ-a** = single point of failure + cross-AZ data transfer charges for AZ-b!
- **ALB 504 timeout?** Verify Target Group SG allows ALB SG, app listens on right interface (`0.0.0.0`, not `127.0.0.1`), and **keep-alive timeout > ALB idle timeout (60s)**.
- **NACL blocks return traffic** when you only add inbound 443 and forget outbound ephemeral `1024–65535`!

### Can You Do This Cold?
- [ ] Build **AWS-2 (Secure Multi-AZ VPC)** + **AWS-3 (ALB + ASG + CloudWatch CPU alarm → SNS)** and destroy every NAT GW/ALB/EC2 before bed.
- [ ] Implement **SNS → 2 SQS queues fan-out** with a DLQ triggered after 2 failed receives.

---

## W07 · Feb 08 – Feb 14, 2027 — Serverless, Monitoring, Audit, CDN, Databases & PaaS (M19–M25)
**Study:** Stéphane Maarek SAA-C03 + Veeramalla AWS (CloudWatch/Lambda/CloudFront)

### Must-Know Concepts
- **AWS Lambda:** Runtime, handler, Execution Role (IAM), **max timeout 15 min**, memory (128 MB–10 GB — scales CPU proportionally!), `/tmp` ephemeral storage, **Cold Starts** (VPC ENI overhead solved via Hyperplane, **Provisioned Concurrency**, SnapStart), Sync vs Async (retries ×2 + DLQ/Destinations) vs Event Source Mapping (SQS/Kinesis/DynamoDB Streams), Concurrency limits (Reserved vs Unreserved).
- **CloudWatch:** Metrics (standard 1m vs detailed), Namespaces, **Log Groups/Streams/Retention** (don't leave Never Expire — huge hidden bill!), Metric Filters, **Alarms** (`OK`/`ALARM`/`INSUFFICIENT_DATA`, Composite Alarms), **Logs Insights** query syntax, CloudWatch Agent (RAM & disk metrics aren't collected by default!).
- **CloudTrail:** API audit trail (WHO did WHAT, WHEN, FROM WHERE); **Management Events** vs **Data Events** (S3 object/Lambda invoke — expensive at scale!) vs Insights; Multi-Region Trail → immutable S3 + Log File Validation + KMS + Athena querying.
- **CloudFront (CDN):** Edge caching, Origins (S3 via **OAC**, ALB, custom), Cache Policy / TTL / Origin Request Policy, Invalidation (cost!), Signed URLs vs Signed Cookies, Geo-restriction, **Viewer Protocol Policy (Redirect HTTP→HTTPS)**, Lambda@Edge vs CloudFront Functions.
- **RDS (SQL):** Engines (MySQL, Postgres, MariaDB, Oracle, SQL Server, Aurora); **Multi-AZ** (sync standby, **DR/HA**, auto failover, no read traffic!) vs **Read Replicas** (async, **read scaling**, promotable!); Automated Backups (PITR up to 35d) vs Manual Snapshots; Subnet Groups, Parameter Groups, RDS Proxy (Lambda connection pooling!), IAM DB Auth, Encryption at rest (must enable at creation!).
- **DynamoDB (NoSQL):** Single-table design mindset, **Partition Key** (hot partition risk!) + optional Sort Key, **LSI** (same PK, created w/ table) vs **GSI** (different PK/SK, anytime), **On-Demand vs Provisioned (+ Auto Scaling)**, RCU/WCU math, **DAX** (in-memory cache), **TTL**, **DynamoDB Streams**, Global Tables (multi-region active-active).
- **Elastic Beanstalk:** Managed PaaS (underlying EC2/ALB/ASG you still own/patch); **Deployment Policies:** All-at-once (downtime), Rolling, Rolling w/ Additional Batch, **Immutable** (zero risk, slow), **Blue/Green** (swap URLs!).

### 5-YOE Production Gotchas
- **CloudWatch doesn't ship RAM or Disk% metrics by default** — install CloudWatch Agent!
- **Multi-AZ ≠ Read Scaling** (except Multi-AZ DB Cluster with 2 readable standbys); classic interview trap!
- **Lambda connecting to RDS under burst** exhausts DB connections → put **RDS Proxy** in front!

### Can You Do This Cold?
- [ ] Build **AWS-4 (3-Tier Multi-AZ App):** CloudFront → ALB → Private ASG → Private RDS MySQL Multi-AZ + CloudWatch alarms + teardown!
- [ ] Build S3 upload → Lambda → DynamoDB metadata + SNS notification end-to-end.

---

## W08 · Feb 15 – Feb 21, 2027 — AWS Security, Governance, Cost & Containers (M26–M32) + Month 2 Gate
**Study:** Stéphane Maarek SAA-C03 + Veeramalla AWS (Security/Cost/ECS/EKS)

### Must-Know Concepts
- **AWS Inspector:** Automated continuous vulnerability scanning (CVEs + network reachability) for **EC2, ECR images, and Lambda**; findings integrated with Security Hub / EventBridge.
- **WAF & Shield:** **WAF** (L7 on CloudFront/ALB/API GW — Web ACLs, OWASP Core Rule Set, SQLi/XSS, IP sets, **Rate-Based Rules**, Bot Control); **Shield Standard** (free L3/L4 DDoS) vs **Shield Advanced** (paid L7/DRT/cost protection).
- **KMS (Encryption):** Symmetric vs Asymmetric, **AWS Owned vs AWS Managed vs Customer Managed Keys (CMK)**; **Envelope Encryption** (Data Key encrypts payload, CMK encrypts Data Key); **Key Policy** (required even for root/IAM admins in same account!), Grants, Cross-account sharing, Automatic Annual Rotation, Key Deletion waiting period (7–30 days!).
- **Billing & Cost Management:** Cost Explorer, **AWS Budgets** (actual vs forecasted alerts), Cost & Usage Report (CUR), **Cost Allocation Tags**, **Trusted Advisor**, Compute Optimizer, Savings Plans vs Reserved Instances, S3 Intelligent-Tiering, idle resource hunting (unattached EBS, idle NAT/EIP/ALB, old snapshots).
- **AWS Organizations & Governance:** Management Account vs Member Accounts, **OUs (Organizational Units)**, Consolidated Billing (volume discounts + RI/SP sharing), **Service Control Policies (SCPs)** (**guardrails, NOT grants** — intersection of SCP & IAM! Management account is **exempt** from SCPs!), Control Tower / Landing Zone basics.
- **ECS & EKS Intro:** **ECS** (Task Definition, Service, Cluster, **EC2 vs Fargate** serverless launch type, `awsvpc` networking, Task Role vs Task Execution Role); **EKS** (managed K8s control plane, Managed Node Groups vs Karpenter vs Fargate, **IRSA / Pod Identity**).

### 5-YOE Production Gotchas
- **SCP never grants permissions** — an AdministratorAccess IAM user still gets blocked if the OU SCP denies the action!
- **Task Execution Role vs Task Role (ECS):** Execution Role pulls ECR image & writes logs; Task Role is what your *app code* assumes to call S3/DynamoDB!
- **Pass Month 2 Mock Test #2 (AWS SAA-style 65 Qs ≥75%)** + verify **$0 idle spend**!

---

# 🔷 MONTH 3 — Microsoft Azure (30 Modules, AZ-1 → AZ-4) + AZ-104

## W09 · Feb 22 – Feb 28, 2027 — Azure Foundations, Governance, Entra ID & Key Vault (M01–M08)
**Study:** John Savill Azure Master Class v3 + Scott Duffy AZ-104

### Must-Know Concepts
- **Hierarchy & Resilience:** **Tenant (Entra ID) → Management Groups → Subscriptions → Resource Groups → Resources**; Regions, **Availability Zones** (3 AZs), **Paired Regions** (300+ mi, sequential updates, GRS replication), **Availability Sets** (**Fault Domains** = rack/power, **Update Domains** = planned reboot; max 3 FD / 20 UD).
- **Governance & Cost:** **Azure Policy** (effect: `Deny`, `Audit`, `Append`, `DeployIfNotExists`, `Modify` — **blocks even Owners** for resource compliance!), Initiatives, **Resource Locks** (`CanNotDelete` vs `ReadOnly` — **blocks Delete even for Owner!**), Tags (not inherited by default — enforce via Policy!), **Cost Management Budgets & Alerts**.
- **Azure RBAC vs Entra ID Roles:** **Entra ID** manages *directory objects* (Users, Groups, Apps, Global Admin); **Azure RBAC** manages *Azure resources* (Owner, Contributor [cannot assign RBAC!], Reader, User Access Admin). Scope inheritance: MG → Sub → RG → Resource. **RBAC Deny Assignments** override Allow.
- **Service Principals vs Managed Identities:** App Registration → Enterprise App (Service Principal w/ client secret or cert — **rotation risk!**) vs **Managed Identity** (**zero secrets, Azure rotates creds!**): **System-Assigned** (lifecycle tied to 1 resource) vs **User-Assigned** (standalone, reusable across multiple VMs/AKS/Apps!).
- **MFA & Conditional Access:** Entra MFA methods (Authenticator, FIDO2, OATH), **Conditional Access** (`If [user/location/risk/device] → Then [grant/MFA/compliant device/block]`), Break-glass emergency accounts!
- **Azure Key Vault:** **Keys** (crypto ops/HSM), **Secrets** (passwords/conn strings), **Certificates** (TLS auto-renew); **Vault Access Policy vs Azure RBAC (recommended!)**; **Soft-delete** + **Purge Protection** (prevents permanent ransomware wipe!); Private Endpoint & Firewall restrictions.

### 5-YOE Production Gotchas
- **Contributor can create/delete VMs but CANNOT grant RBAC** (only Owner / User Access Admin can!).
- **Resource Locks override Owner** — remove the lock *before* `az group delete` or Terraform destroy!
- **Always prefer Managed Identity / Workload Identity** over static Service Principal secrets in CI/CD & AKS!

### Can You Do This Cold?
- [ ] Build **AZ-4**: Custom RBAC role JSON, Budget alert, Key Vault (RBAC mode + soft-delete), and read a secret from a VM/container using a **User-Assigned Managed Identity**.

---

## W10 · Mar 01 – Mar 07, 2027 — Azure VMs, Storage, Disks, DNS, Watcher, VMSS & App Service (M09–M16)
**Study:** John Savill AZ-104 + Scott Duffy AZ-104

### Must-Know Concepts
- **Azure VMs:** Series (`B` burstable, `D` general, `E` memory, `F` compute, `L` storage, `N` GPU); OS vs Temp vs Data Disks; **Azure Bastion** (browser RDP/SSH over HTTPS 443 — **no public IP on VM!**), **Serial Console** (boot/kernel/firewall lockout rescue!), Run Command, Custom Script Extension, Azure Backup (Recovery Services Vault).
- **Storage Accounts & Services:** Account types (`Standard General-purpose v2`, `Premium Block Blobs`); Services: **Blob** (Block/Append/Page; tiers: **Hot, Cool, Cold, Archive [rehydration takes hours!]**), **Azure Files** (SMB/NFS), **Table** (NoSQL KV), **Queue** (async messages).
- **Storage Redundancy:** **LRS** (3 copies, 1 DC), **ZRS** (3 AZs), **GRS** (paired region, async), **RA-GRS** (read-only secondary), **GZRS / RA-GZRS** (3 AZs + paired region!). Failover implications.
- **Managed Disks:** Standard HDD, Standard SSD, **Premium SSD / v2**, Ultra Disk; snapshots (incremental!), encryption (PMK vs CMK / Encryption at Host), Disk tiers & bursting.
- **Pricing Calculator, DNS & Network Watcher:** Estimating multi-region egress/HA costs; **Azure DNS** (Public Zones — no domain purchase? delegate registrar NS! vs **Private DNS Zones** linked to VNets + auto-registration!); **Network Watcher** (**IP Flow Verify**, **Next Hop**, **Connection Troubleshoot**, **NSG Flow Logs**, Packet Capture, Topology).
- **VMSS & App Service:** **VM Scale Sets** (**Flexible** vs Uniform orchestration, autoscale metrics/schedule, LB integration, upgrade policies); **App Service** (Plan tiers Free/Basic/Std/Premium, **Deployment Slots** for zero-downtime blue/green swaps, auto-scale, VNet integration, Easy Auth).

### 5-YOE Production Gotchas
- **Changing Blob from Archive → Hot fails immediately** until you trigger **Rehydrate** (Standard up to 15h / High priority <1h)!
- **Deleting a VM does NOT delete its NIC, OS Disk, or Public IP by default** unless `deleteOption: Delete` is set — major orphan bill source!
- **App Service Slot Swap** swaps *non-slot-sticky* app settings too — mark DB prod strings/flags as **Deployment Slot Settings**!

### Can You Do This Cold?
- [ ] Build **AZ-1 (VM + AvSet + Locks + Bastion)** and **AZ-2 (HA VMSS + Azure LB + autoscale rule)** + export a 3-tier Pricing Calculator estimate.

---

## W11 · Mar 08 – Mar 14, 2027 — Azure Networking Mastery (M17–M23)
**Study:** John Savill Azure Networking + Scott Duffy AZ-104

### Must-Know Concepts
- **VNet Architecture:** Non-overlapping CIDR planning, reserved subnets (`GatewaySubnet`, `AzureFirewallSubnet`, `AzureBastionSubnet`, `RouteServerSubnet`); **Service Endpoints** (traffic stays on MS backbone, still public IP!) vs **Private Endpoints / Private Link** (true private IP inside your subnet + Private DNS!).
- **VNet Peering:** **Local** vs **Global** (cross-region), **non-transitive** (A↔B and B↔C does **NOT** let A talk to C — need NVA/Azure Firewall or Hub-Spoke!), `Allow Gateway Transit` / `Use Remote Gateways`, billing (ingress & egress charges!).
- **NSGs & ASGs:** Rule priorities **`100–4096`** (lowest number wins!), 5-tuple, **stateful**; **evaluated TWICE** (inbound: **Subnet NSG → NIC NSG**; outbound: **NIC NSG → Subnet NSG** — **both must ALLOW!**); **Service Tags** (`AzureCloud`, `Storage`, `Internet`, `VirtualNetwork`); **ASGs** (group VMs logically inside NSG rules without brittle IPs!).
- **User-Defined Routes (UDRs) & NAT Gateway:** System routes vs UDRs (**longest-prefix match wins!**; `0.0.0.0/0 → VirtualAppliance` forces egress through Firewall — watch out for **asymmetric routing**!); **Azure NAT Gateway** (zone-resilient outbound SNAT, **beats LB SNAT port exhaustion**, overrides default outbound access!).
- **Azure Firewall:** Managed stateful L3–L7 NVA; **Rule Processing Order:** **DNAT → Network → Application**; Firewall Policies, **Threat Intelligence & IDPS** (Premium), TLS inspection, Central logging to Log Analytics.
- **Load Balancer vs Application Gateway:** **Azure LB** (L4 TCP/UDP, Public/Internal, Health Probes, Zonal/Zone-redundant, HA Ports for NVAs) vs **Application Gateway v2** (L7 HTTP/HTTPS, **WAF [OWASP + custom rules]**, SSL termination, E2E TLS, **URL path & host routing**, cookie affinity, autoscaling) — plus awareness of **App Gateway for Containers (AGC / Gateway API)**.

### 5-YOE Production Gotchas
- **Double NSG Trap:** Allowing port 443 on the NIC NSG still fails if the **Subnet NSG** denies it! Always check **Effective Security Rules** / **IP Flow Verify**.
- **SNAT Port Exhaustion** on high-concurrency outbound calls → attach **Azure NAT Gateway** (64,512 SNAT ports per Public IP!).
- **Forced tunneling (`0.0.0.0/0` UDR)** breaks Azure management/KMS/AKS traffic unless required service routes/FW rules are allowed!

### Can You Do This Cold?
- [ ] Build **AZ-3**: 3-tier segmented VNet + NSGs + ASGs + NAT GW + Global VNet Peering + verify flows with `az network watcher test-ip-flow`.

---

## W12 · Mar 15 – Mar 21, 2027 — Traffic Manager, CDN, Images, MySQL, Monitor/KQL & Storage Security (M24–M30) + Month 3 Gate
**Study:** John Savill + Scott Duffy AZ-104

### Must-Know Concepts
- **Global Routing & Edge:** **Traffic Manager** (DNS-level L4, global failover — **Priority, Weighted, Performance, Geographic, Multivalue, Subnet**; note DNS TTL lag!) vs **Azure Front Door** (global L7 Anycast HTTP/TLS + WAF + CDN) vs **Azure CDN**.
- **Custom Images & Snapshots:** Generalized (`waagent -deprovision` / Sysprep) vs Specialized images; **Azure Compute Gallery (SIG)** for versioning & cross-region/subscription replication.
- **Azure Database for MySQL (Flexible Server):** Single Server retired → **Flexible Server**; Zone-redundant HA vs Same-zone HA, Private Access (VNet integration) vs Public, Automated backup/PITR, TLS 1.2+, read replicas, burstable vs general vs memory SKUs.
- **Azure Monitor & KQL:** Platform Metrics vs Diagnostic Settings vs Activity Log; **Alerts & Action Groups** (Email/SMS/Webhook/Logic App/Runbook); **Application Insights** (APM/traces/dependencies); **Log Analytics Workspace + KQL essentials** (`| where`, `| summarize count() by`, `| project`, `| extend`, `| join`, `| bin(TimeGenerated, 5m)`, `| render timechart` on `Heartbeat`, `Perf`, `AzureActivity`, `ContainerLogV2`).
- **Storage Security:** **Shared Access Signatures (SAS)** — **User Delegation SAS (Entra-backed, safest!)** vs Service SAS vs Account SAS; Stored Access Policies (revocable!); Account Keys (rotate via Key Vault!); Entra ID RBAC (`Storage Blob Data Contributor`); Storage Firewalls/VNet rules/Private Endpoints; CMK encryption; **Defender for Storage (ATP)**.
- **Azure File Storage Mounts:** SMB 3.0 (`TCP 445` — often blocked by ISPs!) on Windows (`net use`) & Linux (`cifs-utils`, `/etc/smbcredentials`, persistent `/etc/fstab` w/ `_netdev`), AD/Entra Kerberos auth, Azure File Sync hybrid basics.

### 5-YOE Production Gotchas
- **Storage "Owner/Contributor" CANNOT read Blob data** via Entra ID — must assign **data-plane RBAC** (`Storage Blob Data Reader/Contributor`)!
- **ISP blocks port 445** for SMB mounts from home laptops → use Azure VM inside VNet, VPN, or Private Endpoint!
- **Pass Month 3 Mock Test #3 (Full 60-Q AZ-104 ≥78%)** + complete your **AWS ↔ Azure 30-Service Comparison Matrix**!

---

# ⚙️ MONTH 4 — DevOps Automation, Containers & Kubernetes (Terraform, Jenkins, Docker, Ansible, K8s)

## W13 · Mar 22 – Mar 28, 2027 — Terraform IaC Mastery (M01–M18)
**Study:** Veeramalla Terraform Zero to Hero *(or Bryan Krausen Udemy)*

### Must-Know Concepts
- **HCL Core & Lifecycle:** Declarative DAG dependency graph (implicit vs `depends_on`), `provider` blocks + version pinning (`required_providers`, `.terraform.lock.hcl`!), `resource`, `data` sources, `variable` (types, validation, `sensitive = true`), `output`, `locals`; **`terraform init` → `fmt -check` → `validate` → `plan -out=tfplan` → `apply tfplan` → `destroy`**.
- **State Internals (Critical!):** `terraform.tfstate` JSON = single source of truth (**contains plaintext secrets!**); **Local vs Remote Backend** (AWS **S3 + versioning + encryption + DynamoDB/S3 native lockfile**; Azure **Storage Blob w/ native lease locking**); **State Locking** & safe `force-unlock`; `terraform state list/show/mv/rm` (refactor without recreating prod!).
- **Advanced HCL Patterns:** **`count` vs `for_each`** (why **`for_each` beats `count`** — removing element #0 with `count` shifts indexes and destroys/recreates everything!), `dynamic` blocks, conditionals & splat `[*]`, built-in functions (`merge`, `lookup`, `cidrsubnet`, `templatefile`, `try`), **`lifecycle` meta-arguments** (`create_before_destroy`, `prevent_destroy`, `ignore_changes`).
- **Environments & Modularity:** **Workspaces** (`dev`/`stage`/`prod` — same backend, isolated state; pros/cons vs **directory/separate-state isolation** for prod security!); **Local vs Remote Modules** (Git tags/SHA pinning, Terraform Registry, semantic versioning, clean `inputs`/`outputs`/`README`).
- **Drift, Import & Security:** `terraform plan -refresh-only`, **`import {}` block (declarative TF 1.5+)** vs `terraform import`, `moved {}` blocks (zero-downtime refactors!), `removed {}` blocks; **Zero secrets in `.tfvars` committed** (Vault / Secrets Manager / Key Vault / OIDC!); scanning with **`tflint` + `checkov` / `trivy config`**.

### 5-YOE Production Gotchas
- **Never commit `terraform.tfstate` or `*.tfvars` with secrets** — even `sensitive = true` hides CLI output only, NOT state!
- **`count` index shift** in production deletes active subnets/EC2s/RGs — always refactor resource collections to **`for_each` with stable map keys**!
- **Never run `terraform apply -auto-approve` blindly in prod CI** without applying the exact saved `tfplan` artifact reviewed in PR!

### Can You Do This Cold?
- [ ] Build **AWS-8 & AZ-8**: Reusable modules + remote locked state + `tflint` clean + `dev`/`prod` isolation.
- [ ] Simulate out-of-band console drift & recover a stuck state lock cleanly.

---

## W14 · Mar 29 – Apr 04, 2027 — Jenkins CI/CD (M01–M14) + GitLab+TF + AZ-104 Exam
**Study:** Jenkins Zero to Hero (Ricardo Andre Gonzalez Gomez) + Jenkins Docs

### Must-Know Concepts
- **Architecture & Setup:** Controller (formerly Master) vs **Agents** (static SSH/JNLP vs **ephemeral Docker/Kubernetes agents** — clean builds, auto-scale!), `$JENKINS_HOME` backup/DR, plugin dependency & LTS upgrade discipline, global tool configs.
- **Triggers & Job Types:** Manual vs **Build Periodically (cron `H/15 * * * *` hash spread!)** vs **Poll SCM** (wasteful!) vs **Webhooks** (event-driven, instant, secret HMAC validation!); Freestyle vs Pipeline vs Matrix vs **Multibranch Pipeline** (`Jenkinsfile` auto-discovers branches & PRs!).
- **Declarative vs Scripted `Jenkinsfile`:** `pipeline`, `agent`, `environment`, `parameters`, `options` (`timeout`, `disableConcurrentBuilds`, `buildDiscarder`), `stages`/`stage`/`steps`, **`parallel`**, **`when` conditions**, **`post` (`always/success/failure/cleanup`)**, `input` (manual prod approval gate!), **Shared Libraries** (`vars/*.groovy` for org-wide DRY CI/CD!).
- **Security & Workspaces:** Matrix-based RBAC, **Credentials Binding (`withCredentials`, `credentials()`)**, **avoiding shell interpolation injection** (`sh 'echo "$SECRET"'` single quotes, NOT double quotes!), **OIDC/short-lived IAM/Managed Identity** over long-lived keys, workspace cleanup (`cleanWs()`), `archiveArtifacts` & `stash`/`unstash`.

### 5-YOE Production Gotchas
- **Double-quoted Groovy `sh "curl -H 'Auth: $TOKEN'"` exposes secrets in console & leaks Groovy injection** — always use **single quotes** with env binding!
- **Cron `*/15 * * * *` across 200 jobs causes thundering herd** — use Jenkins **`H/15 * * * *`**!
- **Running builds on the Controller node** lets a compromised build steal every credential in `$JENKINS_HOME` — always set Controller executors to **`0`**!

### Can You Do This Cold?
- [ ] Build **AWS-5 & AZ-6**: Parameterized Declarative `Jenkinsfile` (`plan → manual approval → apply`) using ephemeral agent, credentials binding, `cleanWs()`, and webhook trigger.
- [ ] **Sun Apr 4, 2027:** Sit **Microsoft AZ-104** *(only if timed mocks ≥85%!)*.

---

## W15 · Apr 05 – Apr 11, 2027 — Docker Mastery (M01–M18)
**Study:** Bret Fisher — Docker Mastery (Udemy)

### Must-Know Concepts
- **Kernel Mechanics (Container ≠ Lightweight VM!):** Shared host Linux kernel; **Namespaces** (`pid`, `net`, `mnt`, `uts`, `ipc`, `user` = isolation) + **cgroups v2** (CPU/memory/I/O limits) + OverlayFS Union File System (read-only image layers + thin CoW writable layer); Docker architecture (`dockerd → containerd → runc` OCI runtime).
- **Image & `Dockerfile` Mastery:** Layer caching order (least-changing first!); `FROM`, `WORKDIR`, `COPY` vs `ADD` (prefer `COPY`!), `RUN` (chain w/ `&&` + clean apt/apk cache in same layer!), `ARG` (build-time) vs `ENV` (runtime), `EXPOSE` (metadata only!), **`CMD` vs `ENTRYPOINT` (exec form `["app"]` vs shell form — PID 1 signal trap!)**, `HEALTHCHECK`, **`.dockerignore`**.
- **Production Hardening:** **Multi-stage builds** (build SDK in stage 1 → copy binary/artifact to **`alpine` / `scratch` / `distroless`** — shrink 1 GB → <50 MB!), **non-root `USER`**, read-only rootfs, drop Linux capabilities (`--cap-drop=ALL`), digest pinning (`@sha256:...`), **Trivy CVE gate** (`--severity HIGH,CRITICAL --exit-code 1`).
- **Networking, Volumes & Compose:** **Bridge** (user-defined gives **embedded DNS resolution**; default `bridge` does NOT!), `host`, `none`, `overlay` (multi-host Swarm), port publishing (`-p host:container`); **Named Volumes** vs **Bind Mounts** vs **`tmpfs`**; **`docker-compose.yml`** (`depends_on` w/ `condition: service_healthy`, networks, secrets, limits, restart policies).
- **CLI & Registries:** `docker exec` (new process — safe to exit) vs `attach` (PID 1 stdout — Ctrl+C kills container unless `Ctrl+P Ctrl+Q`!), `inspect`, `stats`, `logs -f --tail`, `system df`, `buildx` multi-arch (`amd64`/`arm64`), **Docker Hub / AWS ECR / Azure ACR** (immutable tags, Git SHA tags — **never `:latest` in prod!**).

### 5-YOE Production Gotchas
- **Shell-form `CMD "python app.py"` runs under `/bin/sh -c`**, swallowing `SIGTERM` → container hangs 10s then gets `SIGKILL`ed! Use **exec form** `CMD ["python", "app.py"]`.
- **Copying `.git` or `.env` into image** bakes secrets into intermediate layers even if deleted in a later `RUN`! Always use `.dockerignore` + BuildKit `--mount=type=secret`.
- **Never trust `:latest`** — tag with immutable Git commit SHA + semver!

### Can You Do This Cold?
- [ ] Build **AWS-6 & AZ-5**: Multi-stage Python Flask/FastAPI image (<50–80 MB, non-root, `HEALTHCHECK`, Trivy clean) pushed via Jenkins to **ECR/ACR**.
- [ ] Run a 3-tier `docker-compose.yml` with custom bridge DNS, persistent volume & health-gated startup.

---

## W16 · Apr 12 – Apr 18, 2027 — Ansible Configuration Management (M01–M18)
**Study:** Jeff Geerling — Ansible 101 (YouTube) *(or Mumshad Ansible Udemy)*

### Must-Know Concepts
- **Agentless Architecture & Config:** Push-based over SSH (Linux) / WinRM (Windows) + Python on target; `ansible.cfg` precedence, `forks` (parallelism), SSH multiplexing (`ControlMaster`), passwordless ed25519 keys, `--check` (dry-run) & `--diff`.
- **Inventory & Ad-Hoc:** Static (`hosts.ini` / `inventory.yml` w/ groups & children) vs **Dynamic Inventory Plugins** (`amazon.aws.aws_ec2`, `azure.azcollection.azure_rm` — query tags live!); Ad-hoc (`ansible all -m ping`, `-m setup` facts, `-m service`, `--become`).
- **Playbooks, Modules & Idempotency:** Desired state (prefer declarative modules like `apt`/`dnf`/`copy`/`template`/`lineinfile`/`user`/`service` over `shell`/`command`!); **`changed_when` / `failed_when`**, `register`, `set_fact`, `tags`, `delegate_to`, `run_once`, **`block / rescue / always`** error handling, `serial` (rolling batches!).
- **Handlers, Jinja2 & Variables:** **`notify` → `handlers`** (run **once** at end of play even if notified 5× — unless `meta: flush_handlers`!); **Jinja2 `.j2` templates** (`{{ var }}`, `{% if %}`, `{% for %}`, filters like `default`/`to_json`/`b64encode`); **Variable Precedence** (memorize key hierarchy: `role defaults` < `inventory group_vars` < `inventory host_vars` < `playbook vars` < `set_fact` < **`-e extra_vars` wins everything!**).
- **Roles, Galaxy & Vault:** Standard role layout (`ansible-galaxy init`: `tasks/`, `handlers/`, `templates/`, `files/`, `vars/`, `defaults/`, `meta/main.yml`), `requirements.yml` collection/role pinning, **Ansible Vault** (`create`, `edit`, `encrypt_string`, `--vault-password-file`), linting w/ **`ansible-lint` + `yamllint`**.

### 5-YOE Production Gotchas
- **Idempotency failure:** Using `shell: echo "foo" >> /etc/app.conf` appends duplicates every run! Use `lineinfile` / `blockinfile` / `template`.
- **Handler doesn't fire if a task fails later in the play** unless `--force-handlers` is set!
- **Never commit plaintext Vault password file** — pass via CI masked variable or Vault ID script.

### Can You Do This Cold?
- [ ] Build reusable Roles (`common`, `docker`, `nginx`, `app`) configuring TF-provisioned cloud VMs with Vault secrets + Jinja2 config + **verify `changed=0` on 2nd run!**
- [ ] Complete **LinkedIn Overhaul** (headline, About, 30+ skills, top 3 Featured repos).

---

## W17 · Apr 19 – Apr 25, 2027 — Kubernetes Mastery (M01–M22) + Month 4 Gate + Warm Outreach!
**Study:** Mumshad Mannambeth — CKA (Udemy) + `kubernetes.io/docs`

### Must-Know Concepts
- **Architecture & Reconciliation:** Control Plane (`kube-apiserver`, **`etcd`** [Raft consensus, quorum odd # 3/5!], `kube-scheduler`, `kube-controller-manager`, `cloud-controller-manager`) vs Worker (`kubelet`, `kube-proxy` [iptables/IPVS/eBPF Cilium], **`containerd`** CRI); Declarative **desired vs actual state** control loops; K8s API groups/versions (`v1`, `apps/v1`, `networking.k8s.io/v1`).
- **Core Workloads:** Pods (multi-container sidecar/ambassador/adapter, **Init Containers**), ReplicaSets, **Deployments** (`RollingUpdate` `maxSurge`/`maxUnavailable`, **`rollout undo/history/status`**, Canary basics), **StatefulSets** (stable DNS, ordered rollout, per-pod PVC), **DaemonSets** (logs/monitoring agent per node), **Jobs & CronJobs**.
- **Config, Secrets & Storage:** ConfigMaps (env vs volume — **subPath disables auto-reload!**), **Secrets** (Opaque, TLS, `dockerconfigjson` — **base64 is NOT encryption!** Enable KMS encryption at rest or **External Secrets Operator / CSI Key Vault**!), **PV / PVC / StorageClass** (`ReadWriteOnce/ReadOnlyMany/ReadWriteMany`, `Retain` vs `Delete`, `WaitForFirstConsumer`).
- **Probes, Resources & Autoscaling:** **`startupProbe` vs `readinessProbe` (traffic gate!) vs `livenessProbe` (restart gate!)**; `requests` (scheduling!) vs `limits` (**CPU = throttled**, **Memory = `OOMKilled` Exit 137!**); QoS classes (`Guaranteed`, `Burstable`, `BestEffort`); **HPA**, **VPA**, **Cluster Autoscaler / Karpenter**; **PodDisruptionBudgets (PDB)**, Taints/Tolerations, Node/Pod Affinity & `topologySpreadConstraints`.
- **Networking, Security & Maintenance:** Services (`ClusterIP`, `NodePort`, `LoadBalancer`, `ExternalName`, Headless `None`, Endpoints/EndpointSlices), **CoreDNS** (`svc.ns.svc.cluster.local`), **Ingress** (TLS/host/path) & **Gateway API**, **CNI** (Calico/Cilium/Flannel), **NetworkPolicies** (default-allow until 1 policy selects pod!), **RBAC** (`Role`/`ClusterRole` + `RoleBinding`/`ClusterRoleBinding`, `ServiceAccount`, `kubectl auth can-i`), `securityContext` (`runAsNonRoot`, `readOnlyRootFilesystem`, drop `ALL` caps), **`etcd` snapshot/restore**, **`kubeadm` upgrade** (control plane → workers drain/uncordon, max 1 minor skew!).

### 5-YOE Production Gotchas
- **`CrashLoopBackOff` vs `ImagePullBackOff` vs `Pending` vs `OOMKilled (137)`:** Check `kubectl describe pod` Events + `kubectl logs --previous` + exit code!
- **Liveness probe hitting an external DB** triggers cascading cluster restart storms when the DB blips — keep liveness shallow!
- **Secret mounted via `subPath`** never updates dynamically; restart/Reloader required!
- **`etcd` restore needs the new data dir updated in `/etc/kubernetes/manifests/etcd.yaml`** (static pod)!

### Can You Do This Cold?
- [ ] Build **AWS-7 (EKS + TF + Jenkins)** & **AZ-7 (AKS + TF + Jenkins)** with Ingress, HPA, ConfigMap/Secret, probes & PDB.
- [ ] Pass **Month 4 Mock Test #4 (≥80%)** + turn on **Open to Work (recruiters)** + send **10 targeted warm DMs**!

---

# 🐍 MONTH 5 — Python, Observability, GenAI Capstone, Certs & Full Job Launch

## W18 · Apr 26 – May 02, 2027 — Python for DevOps & Automation (M01–M20)
**Study:** Veeramalla Python for DevOps (YouTube) *(or Angela Yu selected modules)*

### Must-Know Concepts
- **Core Python & Data Structures:** `venv` / `pip` / `requirements.txt`; types, f-strings, slicing, **mutability** (list/dict/set vs tuple/str); **list/dict comprehensions**, generators (memory-safe log streaming!), nested dicts (`d.get("a", {}).get("b")`), sets (`union/intersection/diff`).
- **Functions, OOP & Reliability:** `def`, `*args`/`**kwargs`, defaults (**never mutable default `def f(x=[])`!**), `lambda`, LEGB scope; **OOP** (`class`, `__init__`, inheritance, encapsulation, `__str__`/`__repr__`, dataclasses); **Files & Structured Data** (`with open(...)`, `pathlib`, `json`, `pyyaml`, `csv`); **Exceptions** (`try/except/else/finally`, catch specific exceptions — **never bare `except:`**, custom exceptions).
- **DevOps Scripting & APIs:** **`argparse`** (`--dry-run`, `--region`, `--verbose`), **`os.environ`**, **`subprocess.run(..., check=True, capture_output=True, text=True)`** (avoid `shell=True` injection!), `logging` module (structured levels, **not `print()`**); **`requests`** (`timeout=` mandatory!, `raise_for_status()`, retries/exponential backoff, pagination, Bearer/API key auth).
- **Cloud SDKs & REST Webhooks:** **AWS `boto3`** (`client` vs `resource`, **paginators** — never assume 1 page returns all EC2/S3!, `ClientError` handling, STS assume role); **Azure SDK** (`DefaultAzureCredential`!); **Flask REST API** (`@app.route`, JSON payloads, `/health`, `/metrics`, **HMAC webhook signature verification**!), **unit testing w/ `pytest` + mocking (`unittest.mock`)**.

### 5-YOE Production Gotchas
- **Missing `timeout=` on `requests.get()`** hangs automation forever in cron/K8s jobs!
- **Calling `boto3.client('ec2').describe_snapshots()` without pagination** silently misses resources!
- **Always build destructive scripts with `--dry-run` default + explicit `--apply` flag + audit JSON log!**

### Can You Do This Cold?
- [ ] Build **Boto3 Orphan EC2/EBS/Snapshot Cleaner** (`--dry-run`, paginator, `logging`, webhook alert, `pytest` tests).
- [ ] Build **Flask GitHub → Slack/Jira Webhook** + finalize **Resume vFINAL** (single-column ATS PDF).

---

## W19 · May 03 – May 09, 2027 — Prometheus, Grafana & Pipeline Observability (M01–M08) + 🚀 Full Apps Live!
**Study:** Anton Putra Prometheus & Grafana (YouTube) *(or Udemy Observability course)*

### Must-Know Concepts
- **Three Pillars & Golden Signals:** **Metrics** (Prometheus), **Logs** (Loki/EFK/OpenSearch), **Traces** (Jaeger/Tempo/OTel); **Four Golden Signals** (Latency, Traffic, Errors, Saturation); **RED** (Rate, Errors, Duration) & **USE** (Utilization, Saturation, Errors); **SLI → SLO → Error Budget → SLA**.
- **Prometheus Architecture:** **Pull-based scraping** (service discovery on K8s), TSDB storage & retention, metric types (**Counter** [only increases!], **Gauge** [up/down], **Histogram** [buckets `_bucket`, `_sum`, `_count` — server-side quantiles!], **Summary**); **Exporters** (`node_exporter`, `cAdvisor`, `kube-state-metrics`, `blackbox_exporter`, custom app `/metrics`).
- **PromQL Mastery (Must Write Cold!):** `rate(http_requests_total[5m])` (**never `irate` for alerts!**), `sum by (status, service) (...)`, error ratio `sum(rate(...{code=~"5.."}[5m])) / sum(rate(...[5m]))`, **`histogram_quantile(0.99, sum by (le) (rate(latency_bucket[5m])))`**, `increase()`, `absent()`, `up == 0`, recording rules (precompute heavy queries!).
- **Alertmanager & Anti-Fatigue:** Alert rule **`for:` duration** (kills flapping!), labels (`severity`, `team`), annotations (`summary`, `runbook_url`), **routing tree, grouping, inhibition** (suppress pod alerts if node is down!), **silences**; alert on **symptoms (burn rate)**, not just noisy causes!
- **Grafana & CI/CD Dashboards:** Data sources, **Dashboard Variables** (`$namespace`, `$service`), panels (Time Series, Stat, Gauge, Heatmap, Table), thresholds, **Dashboards-as-Code** (JSON provisioning / ConfigMap!), **CI/CD metrics** (Jenkins Prometheus plugin / GitLab / ArgoCD build time, queue wait, failure rate!).

### 5-YOE Production Gotchas
- **High-cardinality labels (putting `user_id` or `request_id` in a Prometheus metric!)** blows up TSDB RAM & crashes Prometheus!
- **Using `rate()` on a Gauge** or averaging pre-computed `p99` Summary quantiles across pods produces garbage math — always use **Histograms + `sum by (le)`**!
- **Alert fatigue:** Every un-actionable alert trains engineers to ignore PagerDuty!

### Can You Do This Cold?
- [ ] Deploy **`kube-prometheus-stack`**, scrape custom Flask `/metrics`, build a CI/CD + app Grafana dashboard, and fire a sustained `>90% CPU` alert routed via Alertmanager with a runbook link.
- [ ] **Sun May 9:** Complete **CKA `killer.sh` #1** + send **15–20 tailored job applications**!

---

## W20 · May 10 – May 16, 2027 — Generative AI, RAG & AIOps Capstone + 🎯 CKA Exam Target
**Study:** Ed Donner AI Engineer Core Track (Udemy — selected RAG/agent modules)

### Must-Know Concepts
- **LLM Fundamentals:** Tokens & context window limits, `temperature`/`top_p`, structured JSON output (function/tool calling), latency & token cost optimization, prompt caching; comparing **ChatGPT, Claude, Gemini** & local models (Ollama/vLLM) for privacy-sensitive SRE tasks.
- **Prompt Engineering for DevOps:** System instructions, few-shot examples, Chain-of-Thought, grounding with exact tool output (`kubectl describe` / `terraform plan`), constraining output to safe read-only commands first!
- **Embeddings & RAG Architecture:** Document ingestion → **chunking (size + overlap!)** → embedding vectors → **vector DB** (Chroma/FAISS/pgvector) → semantic/hybrid search (BM25 + vector!) → prompt augmentation + **citations** → **evaluating hallucinations** (faithfulness, recall, golden test set!).
- **AI Agents & MCP Basics:** Tool/function calling loop, human-in-the-loop approval for destructive actions (`delete`, `apply`, `restart`!), **Model Context Protocol (MCP)** overview.
- **AI Security (Critical 5-YOE Bar!):** **Prompt Injection** (direct & indirect inside log lines/PRs!), **PII/Secret Redaction** *before* sending logs/configs to external LLM APIs, RBAC scoping for RAG docs (don't leak secrets across teams!), **never auto-apply AI-generated IAM/Terraform/K8s YAML without policy scans (`checkov`/`trivy`/OPA)!**
- **Streamlit Deployment:** Caching (`@st.cache_resource`), session state, file upload, streaming responses, Dockerfile + `/health` check.

### Can You Do This Cold?
- [ ] Ship **CAP-1:** Dockerized **Streamlit AIOps Runbook & Log Analyzer (RAG)** with secret redaction + unified End-to-End Multi-Cloud + DevOps + AI Capstone README/diagram!
- [ ] **Sun May 16, 2027:** Sit **CKA** *(after `killer.sh` ≥85–90%)* + **Application Sprint #2 (15–20 roles)**!

---

## W21 · May 17 – May 23, 2027 — Mock Interviews, System Design & Portfolio Audit
**Focus:** Active Speaking, Architecture Trade-offs & Proof-of-Work Freeze

### Must-Know Concepts & Drills
- **4 Recorded 60-Min Technical Mocks:**
  1. Linux Internals, Networking/CIDR, Git/GitLab & Maven
  2. AWS + Azure Multi-Cloud Architecture & Trade-offs (Cost vs HA vs Security vs Compliance)
  3. Terraform State/Scale, Jenkins/GitLab Security (OIDC), Docker Hardening & Ansible
  4. Kubernetes Troubleshooting, PromQL/SLO Design, Python Automation & AIOps Security
- **3 Whiteboard System Designs (Draw + Defend!):**
  1. **99.99% HA 3-Tier Multi-AZ App + Multi-Region DR** (`RPO < 15m`, `RTO < 1h`, Active-Passive vs Active-Active, DNS failover TTL math, DB replication!)
  2. **Zero-Downtime Multi-Cluster CI/CD + GitOps Release Pipeline** (SAST/SCA/SBOM/Trivy, signed images, Canary/Blue-Green, automated SLO-based rollback!)
  3. **3rd-Party API Outage Resilience** (Circuit Breaker, Redis stale-while-revalidate cache, SQS/Service Bus async decoupling, graceful degradation, secondary fallback, synthetic probes!)
- **6 Locked STAR Stories:** Outage · Automation ROI · Security Hardening · Cost Optimization · Cross-Team Conflict · Tight Deadline.

### Can You Do This Cold?
- [ ] Deliver a crisp **60-sec "Tell me about yourself"** pitched squarely at 5-YOE Senior DevOps/Multi-Cloud roles.
- [ ] Audit every pinned GitHub repo (zero secrets, clear diagrams, exact reproduce + destroy commands) + **Application Sprint #3 (15–20 roles)**.

---

## W22 · May 24 – May 30, 2027 — Blank-File Speed Drills, Negotiation & Job Transition
**Focus:** Zero-AI Execution Confidence & Offer Pipeline

### Must-Know Blank-File Drills (15 Min Each — Zero AI, Docs Only!)
- [ ] Multi-stage, non-root Python **Dockerfile** + `.dockerignore`
- [ ] Kubernetes **Deployment + Service + Ingress + HPA + ConfigMap + Probes + PDB** YAML
- [ ] Reusable **Terraform VPC/VNet + Remote Backend + Security Group/NSG** module
- [ ] Declarative **Jenkinsfile** or **`.gitlab-ci.yml`** (lint → test → build → Trivy scan → manual prod deploy)
- [ ] Defensive **Bash** (`set -euo pipefail`, `trap`) disk/log alert script + **Python** `requests`/Boto3 CLI script (`--dry-run`)

### Negotiation & Close-Out
- [ ] Research market compensation bands (target: Senior DevOps / Cloud / Platform / SRE / Multi-Cloud Engineer).
- [ ] Prepare calm counter-offer & notice-period negotiation scripts.
- [ ] **Application Sprint #4 (15–20 roles + Hiring Manager DMs)** → Transition into **10 hrs/wk Maintenance Mode** until offer signed!
