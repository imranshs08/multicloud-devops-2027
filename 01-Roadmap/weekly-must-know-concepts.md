# 🧠 Weekly Must-Know Concepts — 8-Month (33-Week) 5-YOE DevOps, CKA, Multi-Cloud & OpenShift Mastery (W01–W33)

> **Purpose:** Your **exact knowledge contract** for every week (`Dec 28, 2026 – Aug 15, 2027` · **660 Core Hours** — including **4 dedicated CKA weeks `W23–W26`** + **4 dedicated OpenShift 4 weeks `W30–W33`**!). Do not mark a week complete until you can **explain the concepts without notes** and pass the **"Can You Do This Cold?"** exit checks.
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
- **Nginx Reverse Proxy Basics (Added 5-YOE!):** `server`/`location`/`upstream` blocks, `proxy_pass`, **`X-Forwarded-For` / `X-Forwarded-Proto`**, TLS termination, `keepalive` upstream connections, rate limiting (`limit_req_zone`), `nginx -t` + zero-downtime `nginx -s reload`.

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
- **RDS (SQL) + DB Ops for SREs (Added 5-YOE!):** Engines (MySQL, Postgres, Aurora); **Multi-AZ** (sync standby, **DR/HA**, no read traffic!) vs **Read Replicas** (async, read scaling); Backups (PITR up to 35d) + **actually testing a restore!**; **RDS Proxy / PgBouncer** connection pooling; slow query logs & basic indexing/EXPLAIN; replication lag; **expand-and-contract zero-downtime schema migrations**; IAM DB Auth; Encryption at rest (enable at creation!).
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
**Study:** Veeramalla Terraform Zero to Hero + `count` vs `for_each` *(see [YouTube Guide](course-resources-guide.md))*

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

## W14 · Mar 29 – Apr 04, 2027 — Jenkins + GitHub Actions + OIDC + AZ-104 Exam
**Study:** Jenkins Zero to Hero (Declarative focus) + GitHub Actions Docs

### Must-Know Concepts
- **Jenkins (Declarative Focus):** Controller vs **ephemeral Docker/K8s Agents** (set Controller executors = `0`!), `$JENKINS_HOME` backup/DR, cron **`H/15 * * * *`** hash spread, **Webhooks**, **Multibranch Pipeline**, Declarative `Jenkinsfile` (`pipeline`, `agent`, `options`, `parallel`, `when`, `post`, `input` manual prod gate!), **Shared Libraries**, `withCredentials` + **single-quoted shell** (blocks Groovy injection!), `cleanWs()`.
- **GitHub Actions (Added 5-YOE!):** Workflows (`.github/workflows/*.yml`), triggers (`push`, `pull_request`, `workflow_dispatch`, `workflow_call`), **Reusable Workflows & Composite Actions**, `matrix` strategy, **Environments** (required reviewers, secrets, protection rules), concurrency cancel-in-progress, dependency caching (`actions/cache`), **least-privilege `permissions:` block** (`contents: read`, `id-token: write`).
- **OIDC Keyless Auth (Critical!):** How GitHub Actions / GitLab CI exchanges a short-lived JWT with **AWS IAM Identity Provider (`sts:AssumeRoleWithWebIdentity`)** or **Azure Entra ID Federated Identity Credential** — **zero long-lived access keys or client secrets stored in CI!**

### 5-YOE Production Gotchas
- **Never store `AWS_ACCESS_KEY_ID` or static Azure SP secrets in CI** — always configure **OIDC trust policy restricted to exact repo + branch/environment!**
- **Double-quoted Groovy `sh "curl -H 'Auth: $TOKEN'"`** leaks secrets & enables injection; always use single quotes.
- **Unpinned 3rd-party GitHub Actions (`@main`)** = supply chain risk — pin by **full commit SHA**!

### Can You Do This Cold?
- [ ] Build **AWS-5 & AZ-6**: Declarative `Jenkinsfile` + a parallel **GitHub Actions OIDC workflow** deploying with zero static cloud keys!
- [ ] **Sun Apr 4, 2027:** Sit **Microsoft AZ-104** *(only if timed mocks ≥85%!)*.

---

## W15 · Apr 05 – Apr 11, 2027 — Docker Mastery + Supply Chain Security (Trivy · SBOM · cosign)
**Study:** TechWorld with Nana Docker 3h + Veeramalla Multi-Stage/Distroless + Trivy/Sigstore Docs

### Must-Know Concepts
- **Kernel Mechanics:** Shared host kernel; **Namespaces** (`pid/net/mnt/uts/ipc/user`) + **cgroups v2** + OverlayFS; `dockerd → containerd → runc`.
- **`Dockerfile` & Hardening:** Layer caching order, `COPY` vs `ADD`, `ARG` vs `ENV`, **`CMD` vs `ENTRYPOINT` (exec form!)**, `HEALTHCHECK`, **`.dockerignore`**, **Multi-stage builds** (`alpine`/`scratch`/`distroless` <50 MB), **non-root `USER`**, read-only rootfs, `--cap-drop=ALL`, digest pinning.
- **Supply Chain Security (Added 5-YOE!):** **Trivy** CVE gate (`--severity HIGH,CRITICAL --exit-code 1`), **SBOM generation (`syft` / `trivy image --format cyclonedx`)** (inventory of every OS + app package for audit/zero-day response!), **Image Signing (`cosign sign` + keyless OIDC / `cosign verify`)** so clusters only run signed images!
- **Networking, Volumes & Compose:** User-defined **bridge** (embedded DNS!) vs `host`/`none`/`overlay`; Named Volumes vs Bind Mounts vs `tmpfs`; `docker-compose.yml` (`service_healthy`), `exec` vs `attach`, `buildx` multi-arch, **ECR / ACR immutable Git-SHA tags**.

### 5-YOE Production Gotchas
- **Shell-form `CMD`** swallows `SIGTERM` → 10s hang + `SIGKILL`. Always use **exec form**.
- **Deleting a secret in a later `RUN` layer** leaves it readable in earlier layers — use `.dockerignore` + BuildKit `--mount=type=secret`.
- **Never deploy `:latest` in prod!**

### Can You Do This Cold?
- [ ] Build **AWS-6 & AZ-5**: Multi-stage Python image (<80 MB, non-root, Trivy clean) + generate **CycloneDX SBOM** + push immutable SHA tag to ECR/ACR.

---

## W16 · Apr 12 – Apr 18, 2027 — Ansible Configuration Management (M01–M18)
**Study:** Jeff Geerling — Ansible 101 Playlist + Veeramalla Ansible Zero to Hero

### Must-Know Concepts
- **Agentless Architecture:** Push over SSH/WinRM + Python on target; `ansible.cfg`, `forks`, SSH `ControlMaster`, `--check`/`--diff`.
- **Inventory & Ad-Hoc:** Static (`inventory.yml`) vs **Dynamic Inventory Plugins** (`aws_ec2`, `azure_rm`); `ping`/`setup`/`service`/`--become`.
- **Playbooks & Idempotency:** Declarative modules over `shell`/`command`; `changed_when`/`failed_when`, `register`, `set_fact`, `tags`, `block/rescue/always`, `serial` rolling batches.
- **Handlers, Jinja2 & Vars:** `notify → handlers` (runs once at end unless `meta: flush_handlers`), `.j2` templates, **Variable Precedence** (`defaults` < `group_vars` < `host_vars` < `playbook vars` < `set_fact` < **`-e extra_vars`**).
- **Roles, Galaxy & Vault:** `ansible-galaxy init`, `requirements.yml`, **Ansible Vault**, `ansible-lint` + `yamllint`.

### 5-YOE Production Gotchas
- `shell: echo line >> file` breaks idempotency — use `lineinfile` / `template`.
- Later task failure skips handlers unless `--force-handlers` is set.

### Can You Do This Cold?
- [ ] Reusable Roles (`common`, `docker`, `nginx`, `app`) w/ Vault + Jinja2 → **`changed=0` on 2nd run!** + **LinkedIn Overhaul**.

---

## W17 · Apr 19 – Apr 25, 2027 — DevSecOps & Secrets Week (SonarQube · Gitleaks · Vault · ESO) + Month 4 Gate
**Study:** Official Docs + Hands-On Local Docker/K8s Labs

### Must-Know Concepts
- **SAST & Code Quality (SonarQube):** Static analysis for bugs, code smells, security hotspots & test coverage; **Quality Gate** breaking the PR pipeline before merge! Differentiate **SAST** (source code) vs **DAST** (running app) vs **SCA** (open-source deps).
- **Secret Scanning (Gitleaks / TruffleHog):** Pre-commit hooks (`pre-commit`) + CI scan on PR diffs & full Git history; remediation rule = **rotate immediately first, then scrub history w/ `git filter-repo`!**
- **HashiCorp Vault:** Architecture (Raft integrated storage, Seal/Unseal/Shamir keys/Auto-unseal via KMS/Key Vault), Auth Methods (**AppRole, Kubernetes Auth, OIDC/JWT**), **Static KV v2 vs Dynamic Secrets** (short-lived DB/AWS creds generated on demand & auto-revoked!), Policies (HCL least privilege), Audit devices.
- **External Secrets Operator (ESO) / Secrets Store CSI:** Syncing secrets from **AWS Secrets Manager / Azure Key Vault / Vault** into K8s Secrets cleanly — **never store base64 Secrets in Git!**

### 5-YOE Production Gotchas
- **Committing a secret to a *private* repo is still an incident** — rotate first!
- **Base64 K8s `Secret` in Git = plaintext!** Use **ESO** or **SealedSecrets/SOPS** with KMS.
- **Dynamic Vault DB creds** eliminate shared static passwords & shrink blast radius to minutes!

### Can You Do This Cold?
- [ ] Wire **Gitleaks + SonarQube Quality Gate + Trivy + SBOM** into one CI pipeline.
- [ ] Run Vault locally (dev/Raft), create a KV v2 policy + read secret via API/K8s auth, and pass **Month 4 Mock Test #4 (≥80%)**!

---

# ☸️ MONTH 5 — Kubernetes, GitOps, Python, 3-Pillar Observability, SRE & FinOps

## W18 · Apr 26 – May 02, 2027 — Kubernetes Core & CKA Foundations (M01–M22)
**Study:** TechWorld with Nana K8s 4h + Veeramalla K8s Days + CKA etcd Lab + Killercoda + `kubernetes.io/docs`

### Must-Know Concepts
- **Architecture:** Control Plane (`kube-apiserver`, **`etcd`** [odd quorum 3/5!], `scheduler`, `controller-manager`) vs Worker (`kubelet`, `kube-proxy` [iptables/IPVS/eBPF], `containerd`); reconciliation loops; API groups/versions.
- **Workloads:** Pods (sidecars, **Init Containers**), ReplicaSets, **Deployments** (`maxSurge`/`maxUnavailable`, rollback), **StatefulSets** (stable DNS, ordered rollout, per-pod PVC), **DaemonSets**, Jobs/CronJobs.
- **Config, Secrets & Storage:** ConfigMaps (`subPath` breaks auto-reload!), Secrets (enable KMS encryption at rest!), **PV / PVC / StorageClass** (`RWO/ROX/RWX`, `Retain`/`Delete`, `WaitForFirstConsumer`).
- **Probes, QoS & Scaling:** `startupProbe` / `readinessProbe` / `livenessProbe`; `requests` vs `limits` (**CPU throttled**, **Mem = `OOMKilled` 137**); **HPA / VPA / Cluster Autoscaler / Karpenter**; **PDB**, Taints/Tolerations, Affinity, `topologySpreadConstraints`.
- **Networking, Security & Maintenance:** Services (`ClusterIP`/`NodePort`/`LB`/Headless), **CoreDNS**, Ingress & **Gateway API**, CNI, **NetworkPolicies** (default-allow until 1 policy matches!), **RBAC** (`auth can-i`), `securityContext` (`runAsNonRoot`, `readOnlyRootFilesystem`, drop `ALL`), **`etcd` backup/restore**, **`kubeadm` upgrade**.

### 5-YOE Production Gotchas
- **Shallow liveness probes** — never check external DB health or one blip restarts the whole fleet!
- **`etcd` restore** requires updating the static pod manifest `/etc/kubernetes/manifests/etcd.yaml` data dir!

### Can You Do This Cold?
- [ ] Debug `CrashLoopBackOff`, `OOMKilled`, `Pending`, `ImagePullBackOff`, and CoreDNS failure purely via `kubectl`.

---

## W19 · May 03 – May 09, 2027 — Helm, Kustomize & Argo CD GitOps + EKS/AKS + 🚀 Warm Outreach!
**Study:** Official Helm, Kustomize & Argo CD Docs + Hands-On Kind/EKS/AKS

### Must-Know Concepts
- **Helm (Packaging):** `Chart.yaml`, `values.yaml`, `templates/` (Go templating, `{{ .Values.* }}`, `helpers.tpl`, `include`), `helm lint`, `helm template` (dry-run inspect!), **`helm upgrade --install --atomic --timeout`**, `helm history` & `helm rollback`, OCI registries (push charts to ECR/ACR!).
- **Kustomize (Overlay Patching):** Template-free YAML patching; **`base/` + `overlays/dev|staging|prod`**, `kustomization.yaml`, strategic merge patches vs JSON6902 patches, `configMapGenerator` (auto hash suffix → auto rollout!), `images:` tag override (`kubectl apply -k`).
- **Argo CD (Pull-Based GitOps — Huge 5-YOE Must!):** **Push CD vs Pull CD** (why GitOps eliminates giving CI cluster-admin creds!); **`Application` & `AppProject` CRDs**, Sync Policies (**Automated `prune` + `selfHeal`**), Drift Detection, **Sync Waves & Hooks** (`PreSync` DB migrate!), **App-of-Apps pattern / `ApplicationSet`** (multi-cluster/multi-env!); **Argo Rollouts** overview (**Canary traffic split & automated metric rollback!**).

### 5-YOE Production Gotchas
- **`helm --atomic`** auto-rolls back failed releases — lifesaver in CI/CD!
- **Argo CD `prune: true` + `selfHeal: true` in prod** can delete manually added resources/hotfixes immediately — know your break-glass override procedure!
- **ConfigMap changes don't restart Deployments** unless hashed (Kustomize `configMapGenerator` / Helm checksum annotation)!

### Can You Do This Cold?
- [ ] Build **AWS-7 (EKS + TF + Argo CD)** & **AZ-7 (AKS + TF + Argo CD)**: Package app w/ Helm/Kustomize → deploy declaratively via Argo CD → prove self-heal after manual `kubectl delete`!
- [ ] **🚀 Warm Outreach Starts (May 3):** Enable **Open to Work (recruiters)** + send **10 targeted DMs**!

---

## W20 · May 10 – May 16, 2027 — Python for DevOps & Automation (M01–M20)
**Study:** Veeramalla Python for DevOps (YouTube) *(or Angela Yu selected modules)*

### Must-Know Concepts
- **Core Python & Reliability:** `venv`/`pip`, types, f-strings, mutability, comprehensions, generators (memory-safe log parsing!), nested dicts, sets; functions (`*args`/`**kwargs`, avoid mutable defaults!), **OOP** (`class`, `__init__`, dataclasses, inheritance), `with open()`, `json`/`pyyaml`, specific `try/except` (never bare `except:`!).
- **DevOps Scripting, Cloud SDKs & APIs:** **`argparse`** (`--dry-run` default!), `os.environ`, **`subprocess.run(..., check=True)`** (no `shell=True`!), structured `logging`; **`requests`** (mandatory `timeout=`, `raise_for_status()`, exponential backoff, pagination); **`boto3`** (**paginators**, `ClientError`, STS); **Azure SDK (`DefaultAzureCredential`)**; **Flask REST** (`/health`, `/metrics`, HMAC webhook auth) + **`pytest` + mocking**.

### 5-YOE Production Gotchas
- Missing `timeout=` on `requests` hangs CronJobs forever; missing `boto3` pagination silently skips resources!

### Can You Do This Cold?
- [ ] Ship **Boto3 Orphan EC2/EBS/Snapshot Cleaner** (`--dry-run`, paginator, `pytest`) + **Flask Webhook** + **Resume vFINAL (ATS PDF)**.

---

## W21 · May 17 – May 23, 2027 — 3-Pillar Observability (Metrics · Logs · Traces) + SRE/DORA + FinOps
**Study:** Anton Putra Prometheus & Grafana (YouTube) + Grafana Loki / OTel Docs

### Must-Know Concepts
- **Metrics — Prometheus & Grafana:** Pull-based TSDB, **Counter / Gauge / Histogram / Summary**, Exporters (`node_exporter`, `cAdvisor`, `kube-state-metrics`); **PromQL cold:** `rate(...[5m])` (never `irate` for alerts!), `sum by (...)`, **`histogram_quantile(0.99, sum by (le) (rate(latency_bucket[5m])))`**, recording rules; **Alertmanager** (`for:`, grouping, inhibition, silences, `runbook_url`); **Grafana** variables, Dashboards-as-Code JSON provisioning, CI/CD pipeline dashboard!
- **Logs — Loki / Fluent Bit (Added 5-YOE!):** Why **Grafana Loki** labels *only low-cardinality metadata* (namespace/app/env — **NOT log body!**) vs Elasticsearch/OpenSearch full-text indexing (cost vs query power!); **Fluent Bit / Promtail / Alloy** DaemonSet collection; **LogQL** basics (`{app="api"} |= "error" | json`).
- **Traces — OpenTelemetry & Tempo / Jaeger (Added 5-YOE!):** Vendor-neutral **OTel Collector** (receivers → processors → exporters — batching, tail-based sampling!), Trace Context propagation (`traceparent` W3C header), Spans & latency waterfalls in **Jaeger / Tempo**; correlating **Metric → Trace Exemplar → Log (`trace_id`)**!
- **SRE & DORA Metrics:** **Four Golden Signals** (Latency, Traffic, Errors, Saturation); **SLI → SLO → Error Budget → Multi-Window Burn-Rate Alerts** (fast 2%/1h + slow 5%/6h!); **Blameless Post-Mortems**; **DORA 4 Metrics** (**Deployment Frequency, Lead Time for Changes, Change Failure Rate, MTTR**).
- **FinOps at Scale:** **Karpenter / Spot Instances + PDBs + termination handler**, **OpenCost / Kubecost** namespace cost visibility, right-sizing `requests`, **cross-AZ & NAT Gateway egress traps**, S3/Blob lifecycle math.

### 5-YOE Production Gotchas
- **High-cardinality labels (`user_id`, `request_id`) in Prometheus or Loki** OOM-kills your observability stack!
- **Averaging pre-computed `p99` quantiles across pods** is mathematically wrong — always aggregate **Histogram `_bucket`s**!

### Can You Do This Cold?
- [ ] Deploy **`kube-prometheus-stack` + Loki + OTel/Tempo (or Jaeger)** → correlate a slow Flask request from **Grafana metric → trace → error log** + fire sustained Alertmanager alert!

---

# 🚀 MONTH 6 — GenAI Capstone, CKA Exam, Mocks, System Design & Offer Pipeline

## W22 · May 24 – May 30, 2027 — GenAI, RAG & Streamlit AIOps Capstone + 🚀 Full Applications Live!
**Study:** freeCodeCamp Production RAG 7.5h + OWASP LLM Top 10 + MCP + Streamlit *(see [YouTube Guide](course-resources-guide.md))*

### Must-Know Concepts
- **LLMs & Prompting:** Tokens/context limits, `temperature`, structured JSON/tool calling, cost/latency trade-offs, prompt caching, cloud APIs vs local models (Ollama/vLLM).
- **RAG & Agents:** Chunking (size + overlap!), embeddings, vector DB (Chroma/FAISS/pgvector), hybrid search (BM25 + vector), citations & hallucination evals; agent tool-calling loop w/ human-in-the-loop for destructive actions; **MCP** basics.
- **AI Security (5-YOE Critical!):** **Prompt injection** (inside log lines/PRs!), **secret/PII redaction before calling external APIs**, RBAC-scoped RAG retrieval, never auto-applying AI IaC/YAML without `checkov`/`trivy`/OPA scans!
- **Streamlit UI:** `@st.cache_resource`, session state, file upload, streaming output, Dockerized + `/health`.

### Can You Do This Cold?
- [ ] Ship **CAP-1:** Dockerized **Streamlit AIOps Runbook & Log Analyzer (RAG)** w/ secret redaction + unified End-to-End diagram!
- [ ] **🚀 Full Job Applications Live (May 24):** **15–20 tailored roles/week**!

---

## W23 · May 31 – Jun 06, 2027 — CKA Week 1/4: Cluster Architecture, `kubeadm`, `etcd` & RBAC (25%)
**Study:** TechWorld with Nana K8s + CKA `etcd` Lab + Killercoda CKA Scenarios + `kubernetes.io/docs`

### Must-Know Concepts
- **Cluster Install & Upgrade (`kubeadm`):** Pre-flight (`swapoff`, `br_netfilter`, `containerd`), `kubeadm init` / `kubeadm join --token`, **safe minor version upgrade order** (`drain` → upgrade `kubeadm` → `kubeadm upgrade plan` / `apply` → upgrade `kubelet` & `kubectl` → `systemctl daemon-reload && restart kubelet` → `uncordon`) — control plane FIRST, then workers!
- **`etcd` Backup & Restore (Guaranteed Exam Q!):** Check flags on `/etc/kubernetes/manifests/etcd.yaml` (`--cert-file`, `--key-file`, `--trusted-ca-file`), `ETCDCTL_API=3 etcdctl snapshot save`, **restore to a NEW `--data-dir`**, then update `hostPath` volume in static pod manifest `/etc/kubernetes/manifests/etcd.yaml` and wait for API server recovery!
- **RBAC & Authentication:** `CertificateSigningRequest` (`openssl` key + CSR → base64 → `kubectl certificate approve`), `ServiceAccount`, **`Role` vs `ClusterRole`**, **`RoleBinding` vs `ClusterRoleBinding`**, testing with `kubectl auth can-i <verb> <resource> --as=system:serviceaccount:<ns>:<sa>`.
- **Kubeconfig & Multi-Context:** `~/.kube/config` (`clusters`, `users`, `contexts`), `kubectl config use-context <ctx>`, `--kubeconfig=`, switching cluster context at the START of every CKA exam question!

### 5-YOE Production Gotchas
- **Forgetting `kubectl config use-context`** at the start of a question modifies the wrong cluster = automatic 0 points!
- **Restoring `etcd` over the live directory** corrupts running state — always restore to a fresh path (e.g. `/var/lib/etcd-from-backup`) and repoint `etcd.yaml`!
- **`RoleBinding` referencing a `ClusterRole`** grants those cluster-wide permissions *only inside that single namespace* — common interview trap!

### Can You Do This Cold?
- [ ] Perform a full **`etcd` snapshot save & restore** to a new directory under 6 minutes with zero errors.
- [ ] Upgrade a control-plane + worker node using `kubeadm` cleanly without leaving nodes cordoned.
- [ ] Create a user/SA with least-privilege RBAC and verify allow + deny via `kubectl auth can-i`.

---

## W24 · Jun 07 – Jun 13, 2027 — CKA Week 2/4: Workloads, Scheduling, Autoscaling & Storage (30%)
**Study:** Killercoda CKA Labs + `kubernetes.io/docs` (Workloads, Scheduling, Storage)

### Must-Know Concepts
- **Controllers & Rollouts:** `Deployment` (rolling/recreate, `rollout status/history/undo`), `StatefulSet` (ordered DNS + stable PVC), `DaemonSet` (log/monitoring agents), `Job`/`CronJob`, `initContainers` & native `sidecar` containers (`restartPolicy: Always`).
- **Config & Security:** `ConfigMap`/`Secret` (env vs volume mount, `subPath` doesn't auto-update!), `securityContext` (`runAsNonRoot`, `readOnlyRootFilesystem`, `capabilities.drop: ["ALL"]`), `requests`/`limits`, **QoS classes** (`Guaranteed`, `Burstable`, `BestEffort`).
- **Advanced Scheduling:** `nodeName` (bypasses scheduler!), `nodeSelector`, **`taints` & `tolerations`** (`NoSchedule`, `PreferNoSchedule`, `NoExecute` — *repels, doesn't attract!*), **`nodeAffinity`** (`required` vs `preferred`), **`podAntiAffinity`** (`topologyKey: kubernetes.io/hostname`), `HPA` + `PDB` (`minAvailable` / `maxUnavailable`).
- **Storage Internals:** `StorageClass` (`volumeBindingMode: WaitForFirstConsumer`, `allowVolumeExpansion: true`), `PersistentVolume` (`ReadWriteOnce`/`ReadOnlyMany`/`ReadWriteMany`), `PersistentVolumeClaim`, reclaim policies (`Retain` vs `Delete`), `emptyDir` vs `hostPath`.

### 5-YOE Production Gotchas
- **Taints & Tolerations do NOT force a pod onto that node** — combine with `nodeAffinity` if you want exclusive placement!
- **Editing a `ConfigMap` mounted via `subPath`** never updates inside running pods — omit `subPath` or roll the Deployment!
- **`PVC` stuck `Pending`?** Often `WaitForFirstConsumer` (needs a scheduled pod!), missing StorageClass, or mismatched `accessModes`/`size`!

### Can You Do This Cold?
- [ ] Schedule pods cleanly using `taint`/`toleration` + `nodeAffinity` + `podAntiAffinity` from scratch.
- [ ] Provision a `StorageClass`, bind a `PVC` to a pod, verify persistence across pod deletion, and expand a volume.

---

## W25 · Jun 14 – Jun 20, 2027 — CKA Week 3/4: Networking, Gateway API & Deep Troubleshooting (45%)
**Study:** Killercoda Networking & Troubleshooting Scenarios + `kubernetes.io/docs`

### Must-Know Concepts
- **Services & Exposure:** `ClusterIP` (`None` headless for STS), `NodePort` (`30000–32767`), `LoadBalancer`, `Endpoints`/`EndpointSlice` debugging (`selector` mismatch!), `Ingress` (pathType `Prefix`/`Exact`, TLS secret) + **Gateway API** (`GatewayClass`, `Gateway`, `HTTPRoute` — *new CKA 2025+ domain!*).
- **NetworkPolicy (Default-Allow Trap!):** Zero-trust pod firewall — once ANY `NetworkPolicy` selects a pod for `Ingress`/`Egress`, all unselected traffic is **denied**! Always remember **UDP/TCP `53` egress for CoreDNS** when restricting egress!
- **CoreDNS & CNI Debugging:** `kube-dns` Service IP, `nslookup` from a temp `busybox`/`dnsutils` pod, checking `/etc/resolv.conf`, `coredns` ConfigMap & logs; CNI configs in `/etc/cni/net.d/` (Calico/Flannel/Cilium).
- **Node & Control-Plane Troubleshooting (High Exam Weight!):** `NotReady` node → `systemctl status kubelet containerd` + `journalctl -u kubelet -f` + `/var/lib/kubelet/config.yaml` (wrong CA/port/cgroup driver!); broken **static pods** in `/etc/kubernetes/manifests/` (`kube-apiserver`, `kube-scheduler`, `kube-controller-manager`) → inspect via `crictl ps -a` & `crictl logs` (since `kubectl` is dead when API server is down!).

### 5-YOE Production Gotchas
- **NetworkPolicy with `egress` rule blocking port `53` breaks ALL DNS resolution** — always allow `kube-system` DNS egress!
- **When `kube-apiserver` is down, `kubectl logs` won't work** — SSH to control plane and use `crictl ps -a` / `crictl logs <id>` or `/var/log/pods/`!
- **Typo in a Service `selector`** produces empty `EndpointSlice` — pod is `Running`, Service returns `connection refused`!

### Can You Do This Cold?
- [ ] Write a default-deny-all + allow-specific-namespace + allow-DNS `NetworkPolicy` without copying templates.
- [ ] Fix a broken `NotReady` worker (`kubelet` stopped / wrong config) AND a broken `kube-apiserver`/`kube-scheduler` static pod manifest using `crictl`!

---

## W26 · Jun 21 – Jun 27, 2027 — CKA Week 4/4: Speed Drills, `killer.sh` & 🎯 CKA Exam Day!
**Focus:** Imperative Muscle Memory, Documentation Bookmarking & Zero-Panic Execution

### Must-Know Drills
- [ ] Configure `~/.bashrc` alias/autocomplete (`alias k=kubectl`, `export do="--dry-run=client -o yaml"`, `export now="--force --grace-period=0"`).
- [ ] Complete **KodeKloud Lightning Labs + Mock Exams #1–#3** (score ≥85%).
- [ ] Complete **`killer.sh` Session #1 & #2** (score ≥85–90% — harder than the real exam!).
- [ ] Timed 15-min drills: `etcd` restore, `kubeadm` upgrade, `NetworkPolicy`, `Gateway API`, `RBAC`, `PV/PVC` & broken static pod fix.
- [ ] **Sun Jun 27, 2027:** Sit **🎯 CKA EXAM** *(+7d buffer if `killer.sh` <80%)* + **Application Sprint #2 (15–20 roles)**!

---

# 🎤 MONTH 7 — Mocks, System Design, Drills & Offer Pipeline (W27–W29 · 60 h)

## W27 · Jun 28 – Jul 04, 2027 — 4 Full Technical Mocks & 6 STAR Stories
**Focus:** Spoken Clarity, Trade-Off Reasoning & Interview Muscle Memory

- [ ] **Mock #1 (Mon):** Linux internals, Networking/CIDR, Nginx, Git/GitLab & Maven
- [ ] **Mock #2 (Tue):** AWS + Azure multi-cloud architecture & DB Ops for SREs
- [ ] **Mock #3 (Wed):** Terraform, Jenkins/GitHub Actions/OIDC, Docker/Supply Chain, Ansible, Vault/ESO
- [ ] **Mock #4 (Thu):** Kubernetes/CKA, Helm/Kustomize/Argo CD, 3-Pillar Obs/SLO/DORA, FinOps, Python & AIOps
- [ ] **Fri:** Lock **6 crisp STAR stories** (Outage · Automation ROI · Security Hardening · Cost Win · Conflict · Tight Deadline)
- [ ] **Sat–Sun:** Patch weakest mock areas + **Application Sprint #3 (15–20 roles)**

---

## W28 · Jul 05 – Jul 11, 2027 — System Design, Service Mesh/eBPF Concepts & Portfolio Freeze
**Focus:** Senior Architecture Thinking & Public Proof

- [ ] **Whiteboard Design 1:** 99.99% HA 3-Tier Multi-AZ + Multi-Region DR (`RPO < 15m`, `RTO < 1h`, DNS TTL math, DB failover)
- [ ] **Whiteboard Design 2:** Zero-Downtime Multi-Cluster CI/CD + GitOps Canary (`SAST → Gitleaks → Trivy → SBOM/cosign → Argo CD Rollouts → SLO rollback`)
- [ ] **Whiteboard Design 3:** 3rd-Party API Outage Resilience (Circuit Breaker, Redis stale-while-revalidate, SQS/Service Bus async queue, fallback, synthetic monitors)
- [ ] **2-Hr Conceptual Edge:** **Service Mesh** (Istio/Linkerd sidecar vs ambient mTLS, retries, timeouts, traffic split — *when it's overkill!*) + **Cilium / eBPF** (replaces `kube-proxy` iptables at scale, L3–L7 observability w/ Hubble)
- [ ] **Final GitHub Audit:** Zero secrets, diagrams, reproduce + destroy steps on every pinned repo + **Application Sprint #4 (15–20 roles)**

---

## W29 · Jul 12 – Jul 18, 2027 — Blank-File Speed Drills, Negotiation & Pipeline Transition
**Focus:** Zero-AI Execution Confidence & Offer Close

- [ ] **15-Min Blank-File Drills (Zero AI, Docs Only!):** Multi-stage non-root **Dockerfile** · K8s **Deployment + Service + Ingress + HPA + Probes + PDB** · **Helm/Kustomize** overlay · **Argo CD `Application`** · **Terraform VPC/VNet + Remote Backend** · **GitHub Actions OIDC** workflow · **Bash (`set -euo pipefail`)** & **Python Boto3 (`--dry-run`)** scripts
- [ ] **Live 60-Min Peer/Mentor Mock** + 30-min feedback
- [ ] **Compensation & Negotiation Prep:** Market bands (Senior DevOps / Cloud / Platform / SRE), counter-offer & notice-period scripts
- [ ] **Ready for Offer Pipeline!** Move job-search mode to targeted interviewing alongside Month 8 OpenShift.


---

# 🔴 MONTH 8 — Red Hat OpenShift Container Platform Deep Dive (W30–W33 · 80 h)

## W30 · Mon Jul 19 – Sun Jul 25, 2027 — OpenShift 4 Architecture, Operators, RHCOS & `oc` CLI
**Study:** TekNeed OpenShift 4 Full Course (DO280/EX280) + Red Hat Docs + Developer Sandbox / CRC

### Must-Know Concepts
- **What OpenShift Adds Over Vanilla K8s:** Opinionated enterprise platform — **RHCOS** (immutable Ignition-booted OS, atomic upgrades!), **CRI-O** runtime, built-in OAuth, HAProxy Router, Integrated Registry, Monitoring stack & **Operators everywhere**!
- **Control Plane & Operators:** **`ClusterVersionOperator (CVO)`**, **`ClusterOperators`** (`oc get co` — check `AVAILABLE/PROGRESSING/DEGRADED`), **Operator Lifecycle Manager (OLM)** (`CatalogSource`, `OperatorGroup`, `Subscription`, `InstallPlan`, `CSV`).
- **Machine Management:** **Machine API** (`Machine`, `MachineSet`, `MachineHealthCheck`, `ClusterAutoscaler`), **`MachineConfig` & `MachineConfigPool (mcp)`** (immutable node config changes — rolling cordon, drain, apply, reboot!).
- **Install & Managed Offerings:** **IPI** (Installer-Provisioned Infrastructure) vs **UPI** (User-Provisioned Infrastructure) vs **Agent-based**; **ROSA (AWS)** & **ARO (Azure)** (managed OCP w/ shared SRE support!).
- **`oc` CLI Mastery:** `oc login`, `oc whoami`, `oc new-project` (vs `kubectl create ns`), `oc new-app`, `oc expose`, `oc status`, `oc explain`, `oc adm top`, `oc project <name>`, **`ImageStreams` & `ImageStreamTags`**.

### 5-YOE Production Gotchas
- **SSHing into RHCOS nodes to edit `/etc/` manually breaks immutability** — next `MachineConfig` sync overwrites it or degrades the MCP! Always change nodes via **`MachineConfig` YAML**.
- **Check `oc get co` & `oc get mcp` BEFORE any maintenance or upgrade** — never start an upgrade with a `Degraded` ClusterOperator!
- **Projects ≠ plain Namespaces** — `oc new-project` automatically applies default `LimitRange`/`ResourceQuota` templates if configured.

### Can You Do This Cold?
- [ ] Spin up **Red Hat Developer Sandbox** (or local CRC), inspect `oc get co`, `oc get mcp`, `oc get nodes`, and deploy an app using `oc new-app` + `ImageStream`.
- [ ] Compare **OCP vs EKS vs AKS** & **ROSA vs ARO** cleanly in 2 minutes.

---

## W31 · Mon Jul 26 – Sun Aug 01, 2027 — OCP Auth, RBAC, SCCs, Routes & OVN-Kubernetes
**Study:** Red Hat OCP Docs (Auth/Security/Networking) + Hands-On Sandbox

### Must-Know Concepts
- **Authentication & Identity Providers:** Built-in **OAuth Server** (`oauth-openshift`), **HTPasswd**, **LDAP / Active Directory**, **OIDC / Microsoft Entra ID**; Secrets in `openshift-config`, **remove `kubeadmin` after configuring admin IdP!**
- **Authorization & RBAC:** `Users`, `Groups`, ClusterRoles (`cluster-admin`, `admin`, `edit`, `view`, `self-provisioner`), `oc adm policy add-role-to-user/group`, `oc adm policy who-can`, restricting project self-provisioning.
- **SCCs (Security Context Constraints — #1 OCP Interview Topic!):** Pre-Pod admission control (before PSA!); key SCCs: **`restricted-v2`** (default — assigns a **random non-root UID** from project range + group `0`!), **`nonroot-v2`**, **`anyuid`**, **`privileged`**; `oc adm policy add-scc-to-user anyuid -z <sa>` (**avoid unless truly forced!**).
- **Making Images OCP-Compliant:** Design containers to run as **arbitrary UID belonging to root group `0`** (`chgrp -R 0 /app && chmod -R g=u /app`) instead of weakening SCCs!
- **Routes (HAProxy Router):** External exposure object; **3 TLS Termination Modes:** **Edge** (TLS stops at router → HTTP to pod), **Passthrough** (encrypted end-to-end straight to pod — no HTTP path routing!), **Re-encrypt** (TLS router decrypts, inspects/routes, **re-encrypts** to pod cert!); IngressControllers & Router sharding.
- **OVN-Kubernetes & Advanced Networking:** Replaced legacy OpenShift SDN; **Geneve** overlay, `NetworkPolicy`, **EgressIP** (static outbound IPs for external DB firewalls!), **EgressFirewall** (DNS/CIDR outbound egress allowlist), **Multus** (multiple NICs for telco/legacy).

### 5-YOE Production Gotchas
- **"Permission denied" running an official Nginx/Postgres Docker Hub image on OpenShift?** Default **`restricted-v2` SCC assigns a random high UID** (e.g., `1000670000`) & forbids binding port `80`/`443`! Fix the image (listen `8080` + group-`0` perms) — **don't blindly grant `anyuid`/`privileged`!**
- **Using Passthrough Route breaks path-based routing & HTTP header injection** because the router never decrypts the payload!

### Can You Do This Cold?
- [ ] Configure HTPasswd IdP + custom Group RBAC (`edit`/`view` across 2 projects).
- [ ] Fix a failing root-only container image so it runs cleanly under **`restricted-v2` SCC**, then expose it via a **Re-encrypt TLS Route**!

---

## W32 · Mon Aug 02 – Sun Aug 08, 2027 — Builds, Pipelines/GitOps, Storage, Scaling, Upgrades & Day-2 Ops
**Study:** Red Hat OCP Docs (Builds, Storage, Updating, Troubleshooting)

### Must-Know Concepts
- **Builds & CI/CD on OCP:** **BuildConfigs** (**S2I Source-to-Image**, Docker strategy, Pipeline), **DeploymentConfigs (legacy — triggers/hooks)** vs standard K8s **Deployments**, **OpenShift Pipelines (Tekton)** (Tasks, Pipelines, Workspaces, PipelineRuns), **OpenShift GitOps (Argo CD)** operator.
- **Multi-Tenancy & Governance:** **Project Request Template**, `ResourceQuota`, `LimitRange`, **Taints/Tolerations**, Infra Nodes (dedicated router/monitoring/registry nodes — **don't pay Red Hat worker subscriptions for infra workloads where eligible!**).
- **Storage & ODF:** **OpenShift Data Foundation (ODF / Ceph)**, StorageClasses (`RWO`/`RWX`/`Object`), CSI Volume Snapshots, PV reclaim policies & troubleshooting `Pending` PVCs.
- **Scaling & Node Ops:** Scaling `MachineSet` replicas, `ClusterAutoscaler` + `MachineAutoscaler`, `oc adm cordon` / `drain --ignore-daemonsets --delete-emptydir-data` / `uncordon`, **MCP paused upgrades** (`maxUnavailable`).
- **Upgrades, Backup & Troubleshooting (EX280 Core!):** **`oc adm upgrade`** (channels: `stable-4.x`, `eus-4.x`), Control plane → workers rolling update; **OCP `etcd` backup** via **`/usr/local/bin/cluster-backup.sh`** & restore (`cluster-restore.sh`!); **`oc adm must-gather`** (support bundle!); **`oc debug node/<node>` + `chroot /host`** + `crictl ps/logs` + `journalctl -u kubelet -u crio` + **CSR approval** (`oc get csr` → `oc adm certificate approve`!).

### 5-YOE Production Gotchas
- **Worker node stuck `NotReady` / won't join cluster?** Check **Pending CSRs (`oc get csr`)**! Nodes cannot rotate/register certs until kubelet/serving CSRs are approved.
- **Forgetting `etcd` encryption or `cluster-backup.sh` static pod backup** before an OCP minor upgrade = unrecoverable risk!
- **Paused MachineConfigPool (`paused: true`)** leaves cluster upgrades stalled indefinitely after nodes reboot out of order!

### Can You Do This Cold?
- [ ] Run `oc debug node/<node>` → inspect `crio`/`kubelet` logs via `chroot /host`.
- [ ] Write a `ResourceQuota` + `LimitRange` + `MachineSet` scale-up + dry-run `cluster-backup.sh` runbook + simulate `oc adm must-gather` triage.

---

## W33 · Mon Aug 09 – Sun Aug 15, 2027 — OCP-1 Enterprise Capstone, EX280 Mock Drills & Career Close-Out
**Focus:** Proof-of-Work & Enterprise Job Interviews

### Must-Know Deliverables & Drills
- [ ] **🏆 OCP-1 Enterprise Capstone:** Deploy a 3-tier app on OpenShift (non-root **`restricted-v2` SCC** compliant, group `0` perms, listening `8080`) → built via **Tekton/BuildConfig** → synced by **OpenShift GitOps (Argo CD)** → exposed via **Re-encrypt TLS Route** → protected by **NetworkPolicy + ResourceQuota + HPA** → scraped by **User-Workload Monitoring (Prometheus + Grafana)**!
- [ ] **EX280-Style Timed Mock #1 (2 h):** Projects/RBAC/HTPasswd, SCC fix, Routes (Edge/Re-encrypt), NetworkPolicy, Quota/LimitRange, PV/PVC, HPA.
- [ ] **EX280-Style Timed Mock #2 (2 h):** Broken image/UID, pending CSR, degraded `co`, `oc debug node`, `etcd` backup runbook, `must-gather` diagnostics.
- [ ] **Enterprise Positioning:** Update Resume, LinkedIn & 60-sec pitch with **`OpenShift 4 · ROSA · ARO · SCCs · Operators/OLM · OVN-K8s · Routes · Tekton · OpenShift GitOps`**!
- [ ] **🏁 8-MONTH GRADUATION (Sun Aug 15, 2027):** Full Multi-Cloud (AWS + Azure) + CKA + DevOps + DevSecOps + GitOps + 3-Pillar Observability + GenAI + **Red Hat OpenShift** mastery complete!
