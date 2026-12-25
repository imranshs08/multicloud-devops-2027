# 🧠 Weekly Must-Know Concepts — Cert-First 48-Week (960-Hr) Zero-Gap Plan (W01–W48)

> **Order:** **`AZ-104 (Feb 21)` → `CKA (Apr 11 — 7 wks BEFORE June!)` → `AWS SAA (May 23)` → `Full DevOps, GitOps, Python, Obs, GenAI & 5-Wk OpenShift 4 (May 31 – Nov 28, 2027)`**
> **Total:** `48 Weeks × 20 hrs/wk = 960 Core Hours` · **Under-Allocated Tools: `0 / 34`** · **Locked Slots:** Mon–Fri `08–10 AM` · Sat–Sun `08–10 AM & 08–11 PM`
> **Companions:** [5-month-master-plan.md](5-month-master-plan.md) · [Hours Audit](../hours-audit.html) · [Spaced Recap](../recap-plan.html) · [YouTube Guide](course-resources-guide.md)

# 🧱 PHASE 1 — Fast Foundations (W01–W03 · 60 h · Dec 28, 2026 – Jan 17, 2027)

## W01 · Mon Dec 28, 2026 – Sun Jan 03, 2027 — Hardware & Deep Networking / CIDR Mastery
**Study:** Professor Messer A+ 220-1201 (11 of 63) + N10-009 (20 of 87) + NetworkChuck Subnetting + TLS 1.3 / mTLS

### Must-Know Concepts
- **Compute & Hardware Internals:** Physical cores vs hyperthreading vs vCPU (cloud sizing!); L1/L2/L3 cache; RAM vs swap vs OOM Killer; ECC memory; NUMA basics; BIOS vs UEFI + GPT vs MBR.
- **Storage Physics & RAID:** HDD vs SATA SSD vs NVMe; **IOPS vs Throughput (MB/s) vs Latency**; RAID 0 (stripe), RAID 1 (mirror), RAID 5 (parity, 4× write penalty), RAID 10 (best DB choice).
- **OSI & TCP/IP Layers:** Encapsulation (`Data → Segment → Packet → Frame → Bits`); L2 (MAC/ARP/VLAN) vs L3 (IP/Routing/ICMP) vs L4 (TCP/UDP/NLB) vs L7 (HTTP/DNS/TLS/ALB).
- **IPv4 CIDR & Subnetting (Memorize!):** `/16` (65,536), `/20` (4,096), `/22` (1,024), `/24` (256), `/25` (128), `/26` (64), `/27` (32), `/28` (16); RFC 1918 ranges; **AWS & Azure reserve 5 IPs/subnet**.
- **Core Protocols, HTTP/3 & TLS 1.3:** TCP 3-way handshake, `FIN`/`RST`, `TIME_WAIT`, UDP (DNS/NTP/QUIC); DNS recursion & records (`A/AAAA/CNAME/ALIAS/MX/TXT/NS`, TTL); DHCP DORA; NAT/SNAT/DNAT/PAT; HTTP/1.1 vs 2 vs 3 & `502/503/504`; TLS 1.3 handshake, SAN & **mTLS**; Core ports (`22, 53, 80, 123, 389, 443, 445, 636, 1433, 3306, 5432, 6379, 6443, 8080, 9090, 9100`).

### 5-YOE Production Gotchas
- **502 vs 503 vs 504:** `502` = invalid upstream response; `503` = no healthy backends/overload; `504` = timeout (LB keep-alive mismatch!).
- **`/28` in AWS/Azure = only 11 usable IPs** (16 − 5 reserved) — frequent EKS/AKS subnet exhaustion trap!
- **Random small DB writes exhaust IOPS**, not MB/s throughput!

### Can You Do This Cold?
- [ ] Split `10.10.0.0/16` on paper into 2 public `/24`, 2 private app `/22`, and 2 private DB `/24` subnets across 2 AZs with zero overlap.
- [ ] Trace `curl -v https://api.example.com` end-to-end (ARP → DNS → TCP → TLS 1.3 → HTTP).

---

## W02 · Mon Jan 04, 2027 – Sun Jan 10, 2027 — Linux Core, FHS, systemd, Boot & Storage/LVM
**Study:** freeCodeCamp Intro to Linux (6h) + Learn Linux TV (streams, systemd, LVM, fstab) + ByteByteGo Boot

### Must-Know Concepts
- **Linux Distros & FHS:** RHEL/Rocky/Alma vs Ubuntu/Debian; `/bin`, `/sbin`, `/usr`, `/etc`, `/var` (logs/spool), `/tmp`, `/dev`, `/opt`, `/boot`, `/home`, **`/proc`** & **`/sys`**.
- **Core CLI & Text Streams:** `ls/cp/mv/rm/ln`, `stdin(0)/stdout(1)/stderr(2)`, pipes `|`, redirection `> >> 2>&1`, globs, `vi`/`vim` survival (`i`, `Esc`, `:wq`, `:q!`, `dd`, `yy`, `p`, `/pat`, `:%s/a/b/g`).
- **Boot Process:** UEFI/BIOS → GPT/MBR → **GRUB2** → Kernel (`vmlinuz` + `initramfs`) → **`PID 1` (`systemd`)** → Targets (`multi-user.target` vs `graphical.target`).
- **`systemd` & Env Vars:** Unit files (`/etc/systemd/system/`), `systemctl start/stop/restart/reload/enable/mask/status`, `env`, `printenv`, `export`, `$PATH`, `/etc/environment` vs `/etc/profile` vs `~/.bashrc`.

### 5-YOE Production Gotchas
- **`systemctl reload` vs `restart`:** `reload` sends graceful SIGHUP without dropping active connections!
- **Missing kernel module in `initramfs`** halts boot before root mounts.

### Can You Do This Cold?
- [ ] Write & enable a custom `systemd` unit with `Restart=always` and verify it survives reboot.
- [ ] Explain the complete Linux boot chain from power-on to login prompt without notes.

---

## W03 · Mon Jan 11, 2027 – Sun Jan 17, 2027 — Linux Debug (lsof/inodes/strace), Bash & Git/GitHub
**Study:** Learn Linux TV (perms, kill, SSH, rsync, awk) + lsof +L1 / logrotate / strace + freeCodeCamp Git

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

---

# 🔷 PHASE 2 — Microsoft Azure & AZ-104 Cert #1 (W04–W08 · 100 h · Jan 18 – Feb 21, 2027)

## W04 · Mon Jan 18, 2027 – Sun Jan 24, 2027 — Azure M01–M08: MG/Sub/RG, Entra ID, RBAC, MFA & KV
**Study:** John Savill Azure Master Class v3 (Entra, RBAC, MG/Sub/RG, Key Vault) + Veeramalla Azure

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

## W05 · Mon Jan 25, 2027 – Sun Jan 31, 2027 — Azure M09–M16: VMs, Storage, Disks, DNS, VMSS & AppSvc
**Study:** John Savill Master Class v3 & AZ-104 Study List (VMs, VMSS, Storage, Disks, DNS, App Service)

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

## W06 · Mon Feb 01, 2027 – Sun Feb 07, 2027 — Azure M17–M23: VNet, Peering, NSG/ASG, NAT, FW & AppGW
**Study:** John Savill Master Class v3 (VNet, Peering, NSG/ASG, NAT GW, Firewall, LB, AppGW + WAF)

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

## W07 · Mon Feb 08, 2027 – Sun Feb 14, 2027 — Azure M24–M30: Traffic Mgr, CDN, MySQL, Monitor/KQL
**Study:** John Savill AZ-104 Study List (Monitor/KQL, MySQL Flex, Traffic Mgr, CDN, Storage Sec)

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

## W08 · Mon Feb 15, 2027 – Sun Feb 21, 2027 — AZ-104 Timed Mocks, Weak-Spot Review & Exam Day!
**Study:** John Savill AZ-104 Exam Cram + MS Learn Labs + TutorialsDojo Timed Mocks (≥85%)

### Must-Know Concepts
- **AZ-104 Exam Domains:** Manage Azure Identities & Governance (20–25%), Storage (15–20%), Compute (20–25%), Virtual Networking (15–20%), Monitor & Maintain Resources (10–15%).
- **Speed & Trap Review:** Control-plane `Owner/Contributor` vs data-plane `Storage Blob Data Reader`; non-transitive VNet peering; `CanNotDelete` locks block Owners; NIC + Subnet NSG double evaluation; AzCopy & SAS token expiry.

### 5-YOE Production Gotchas
- **Booking AZ-104 before clearing ≥85% on timed TutorialsDojo/MS Learn mocks** wastes exam fees — hit the gate first!

### Can You Do This Cold?
- [ ] Score **≥85%** on 2 timed AZ-104 mocks AND sit **🎯 Microsoft AZ-104 (Sun Feb 21, 2027)**!

---

---

# 🐳 PHASE 3 — Docker & Kubernetes Core (W09–W11 · 60 h · Feb 22 – Mar 14, 2027)

## W09 · Mon Feb 22, 2027 – Sun Feb 28, 2027 — Docker Deep Dive (M01–M18): Multi-Stage, Non-Root & Compose
**Study:** TechWorld with Nana Docker 3h + Abhishek Veeramalla Multi-Stage & Distroless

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

## W10 · Mon Mar 01, 2027 – Sun Mar 07, 2027 — Kubernetes Core 1/2: etcd, Pods, Deploy/STS/DS, Probes & QoS
**Study:** TechWorld with Nana K8s 4h + Veeramalla K8s Days + Killercoda Labs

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

## W11 · Mon Mar 08, 2027 – Sun Mar 14, 2027 — Kubernetes Core 2/2: Services, Ingress, RBAC, NetPol & PV/PVC
**Study:** TechWorld with Nana K8s 4h + Killercoda Labs + kubernetes.io/docs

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

---

# ☸️ PHASE 4 — Dedicated 4-Week CKA Cert #2 (W12–W15 · 80 h · Mar 15 – Apr 11, 2027 · BEFORE JUNE!)

## W12 · Mon Mar 15, 2027 – Sun Mar 21, 2027 — CKA 1/4: kubeadm Init/Upgrade, etcd Backup/Restore & RBAC (25%)
**Study:** CKA etcd Backup/Restore Lab + Killercoda CKA Scenarios + kubernetes.io/docs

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

## W13 · Mon Mar 22, 2027 – Sun Mar 28, 2027 — CKA 2/4: Workloads, Scheduling, Affinity, QoS & Storage (30%)
**Study:** Killercoda Scheduling/Storage Labs + kubernetes.io/docs (STS/DS/Taints/PV/PVC)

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

## W14 · Mon Mar 29, 2027 – Sun Apr 04, 2027 — CKA 3/4: Gateway API, NetworkPolicy (+DNS 53) & crictl Debug (45%)
**Study:** Killercoda Networking & Troubleshooting + kubernetes.io/docs (Gateway API/NetPol)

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

## W15 · Mon Apr 05, 2027 – Sun Apr 11, 2027 — CKA 4/4: Lightning Labs, Mocks #1–3, killer.sh & 🎯 CKA Exam!
**Study:** KodeKloud Lightning Labs + Mocks #1–#3 + killer.sh #1 & #2 (≥85–90%)

### Must-Know Drills
- [ ] Configure `~/.bashrc` alias/autocomplete (`alias k=kubectl`, `export do="--dry-run=client -o yaml"`, `export now="--force --grace-period=0"`).
- [ ] Complete **KodeKloud Lightning Labs + Mock Exams #1–#3** (score ≥85%).
- [ ] Complete **`killer.sh` Session #1 & #2** (score ≥85–90% — harder than the real exam!).
- [ ] Timed 15-min drills: `etcd` restore, `kubeadm` upgrade, `NetworkPolicy`, `Gateway API`, `RBAC`, `PV/PVC` & broken static pod fix.
- [ ] **Sun Apr 11, 2027:** Sit **🎯 CKA EXAM** *(+7d buffer if `killer.sh` <80%)* — **7 full weeks before June!**

---

---

# ☁️ PHASE 5 — AWS 32 Modules & DB Ops Cert #3 (W16–W21 · 120 h · Apr 12 – May 23, 2027)

## W16 · Mon Apr 12, 2027 – Sun Apr 18, 2027 — AWS M01–M11: IAM/IMDSv2, EC2, S3, CLI, AMI/EBS/EFS
**Study:** Abhishek Veeramalla AWS Zero to Hero + freeCodeCamp SAA-C03 (IAM/EC2/S3/EBS/EFS)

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

## W17 · Mon Apr 19, 2027 – Sun Apr 25, 2027 — AWS M12–M13: VPC, Subnets, Peering, TGW, NAT, NACL & SGs
**Study:** Veeramalla AWS Zero to Hero + Cloud with Vin (50 VPCs: TGW, Route Tables & PrivateLink)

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

## W18 · Mon Apr 26, 2027 – Sun May 02, 2027 — AWS M14–M18: ALB/NLB, ASG, Route 53, SNS & SQS
**Study:** Veeramalla AWS Zero to Hero + freeCodeCamp SAA-C03 (ELB/ASG/Route 53/SNS/SQS)

### Must-Know Concepts
- **Load Balancing & Scaling:** **ALB** (L7 path/host/TLS) vs **NLB** (L4 ultra-low latency/static IP) vs **GWLB**; Target Groups, health-check grace periods, Sticky Sessions, **Auto Scaling Groups** (Launch Templates, target tracking, warm pools, instance refresh).
- **DNS & Messaging:** **Route 53** (routing policies: Simple/Weighted/Latency/Failover/Geolocation, `ALIAS` vs `CNAME`, private hosted zones, health checks), **SNS** (pub/sub fan-out) vs **SQS** (Standard vs FIFO, visibility timeout, **Dead-Letter Queues!**).

### 5-YOE Production Gotchas
- **Unset ASG health-check type = `ELB`:** EC2 stays marked healthy even when the app returns HTTP 500!
- **SQS Visibility Timeout < Lambda timeout** causes duplicate message processing!

### Can You Do This Cold?
- [ ] Ship **AWS-3:** ALB + Target Group + Auto Scaling Group (Launch Template) + Route 53 + CloudWatch alarm stress test.

---

## W19 · Mon May 03, 2027 – Sun May 09, 2027 — AWS M19–M25: Lambda, CloudWatch, CloudTrail, CloudFront & EB
**Study:** Veeramalla AWS Zero to Hero + freeCodeCamp SAA-C03 (Lambda/CW/CT/CF/Beanstalk)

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

## W20 · Mon May 10, 2027 – Sun May 16, 2027 — DB Ops for SREs: RDS Multi-AZ, Proxy, Pooling & Migrations
**Study:** Hussein Nasser PG Pooling + RDS Multi-AZ vs Replicas + Expand-and-Contract Migrations

### Must-Know Concepts
- **HA vs Scaling:** **RDS Multi-AZ** (sync standby for HA/DR — **zero read scaling!**) vs **Read Replicas** (async — read scaling & cross-region DR!).
- **Connection Management:** **RDS Proxy / PgBouncer** for Lambda/serverless bursts, `max_connections` math, idle-in-transaction leaks, TLS enforcement.
- **Performance & Maintenance:** Slow-query logs / `pg_stat_statements`, `EXPLAIN ANALYZE`, B-tree vs composite indexes, autovacuum/bloat basics, maintenance windows & parameter groups.
- **Backups & Zero-Downtime Migrations:** Automated snapshots, **PITR**, **mandatory tested restore drill!**, and **Expand → Dual-Write → Backfill → Switch Reads → Contract** schema migrations.

### 5-YOE Production Gotchas
- **Never run `ALTER TABLE DROP COLUMN`** in the same deploy that stops reading it — older pods crash mid-rollout!
- **Untested backups are just hope** — prove RTO/RPO with an actual restore drill!

### Can You Do This Cold?
- [ ] Restore an RDS snapshot to a fresh instance, verify row integrity, measure RTO, and write an Expand-and-Contract migration plan.

---

## W21 · Mon May 17, 2027 – Sun May 23, 2027 — AWS M26–M32: WAF, KMS, SCPs, ECS/EKS & AWS↔Azure Matrix
**Study:** Veeramalla AWS Zero to Hero (WAF/KMS/SCP/ECS/EKS) + TutorialsDojo Mock #2 + $0 Audit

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

---

# 🛡️ PHASE 6 — Pre-June Cert Buffer & Lock-In (W22 · 20 h · May 24 – May 30, 2027)

## W22 · Mon May 24, 2027 – Sun May 30, 2027 — Pre-June Cert Buffer: AZ-104 + CKA + AWS All-3 Lock-In!
**Study:** Catch-up buffer / retake cushion / full multi-cloud & K8s blank-file recap

### Focus & Pre-June Verification Checklist
- [ ] **Confirm Cert #1:** **Microsoft AZ-104** passed (`Feb 21, 2027` target) OR final retake done!
- [ ] **Confirm Cert #2:** **CKA (Kubernetes)** passed (`Apr 11, 2027` target — 7 wks before June!) OR final retake done!
- [ ] **Confirm Cert #3:** **AWS SAA-C03** *(optional)* cleared (`May 23, 2027` target) + `$0` idle cloud spend!
- [ ] Complete 3 blank-file drills across CIDR, `lsof +L1`, Azure RBAC, CKA `etcd`/NetPol, and AWS VPC/RDS before starting Phase 7!

---

---

# 🌐 PHASE 7 — Nginx, Linux Polish, GitLab & Maven (W23–W24 · 40 h · May 31 – Jun 13, 2027)

## W23 · Mon May 31, 2027 – Sun Jun 06, 2027 — Nginx Reverse Proxy, Deep Linux/Bash Polish & Mock #1
**Study:** Hussein Nasser/JasCloudTech Nginx + Better Stack Logrotate + OpsMind vmstat/iostat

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

## W24 · Mon Jun 07, 2027 – Sun Jun 13, 2027 — GitLab CI/CD (12 Mods) & Apache Maven (6 Mods) Capstone
**Study:** TechWorld with Nana GitLab CI/CD + Artifacts vs Cache + Marco Codes Maven + Karpado

### Must-Know Concepts
- **GitLab Architecture:** Groups/Subgroups, protected branches, masked/protected CI/CD variables, SSH/PAT/MFA, self-hosted vs SaaS **GitLab Runners** (shell, Docker, K8s executors; tags & concurrency).
- **`.gitlab-ci.yml` Mastery:** `stages`, `jobs`, `script`/`before_script`/`after_script`, `rules:` (replaces `only`/`except`), `when: manual`, **`needs:` DAG parallelization**, `extends`/YAML anchors & reusable templates.
- **Artifacts vs Cache & Security:** Passing build outputs strictly via **`artifacts:`** (never `cache:`!), dependency caching (`.m2`), GitLab Container Registry & **Terraform HTTP remote state backend**.

### 5-YOE Production Gotchas
- **Using `cache:` instead of `artifacts:`** causes random missing-JAR deploy failures when runners are cold!
- **Unprotected CI variables** leak prod secrets to feature-branch merge request pipelines!

### Can You Do This Cold?
- [ ] Register a Docker GitLab Runner and build a multi-stage DAG `.gitlab-ci.yml` with `artifacts`, `cache`, and a manual prod approval gate.

---

---

# ⚙️ PHASE 8 — Terraform (40h), Jenkins, GHA OIDC, Supply Chain & Ansible (W25–W29 · 100 h)

## W25 · Mon Jun 14, 2027 – Sun Jun 20, 2027 — Terraform 1/2: Core, State, Remote Lock, Workspaces & Import
**Study:** Abhishek Veeramalla Terraform Zero to Hero Playlist (Core, State, S3/Blob Lock)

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

## W26 · Mon Jun 21, 2027 – Sun Jun 27, 2027 — Terraform 2/2: Reusable Modules, for_each, tflint & checkov
**Study:** Veeramalla Terraform Modules + Ayush count vs for_each Deep Dive + tflint/checkov

### Must-Know Concepts
- **Reusable Modules:** Clean module interface (`variables.tf`, `outputs.tf`, `versions.tf`), semantic-versioned Git module tags, **composition over inheritance**, split state by blast radius (`network`, `data`, `eks/aks`, `app`!).
- **Looping & Dynamic Infra:** **`for_each` over `count`** (stable map keys!), `dynamic` blocks, `locals`, `lifecycle` (`prevent_destroy`, `create_before_destroy`, `ignore_changes`), `moved` blocks for zero-destroy refactors!
- **Quality & Security Gates:** `terraform fmt -check`, `terraform validate`, **`tflint`**, **`checkov` / `tfsec`** policy scans, saving & applying exact `tfplan` artifact in CI!

### 5-YOE Production Gotchas
- **Deleting item #0 from a `count = 3` list destroys/recreates items #1 and #2!** Always use `for_each`.
- **Running unreviewed `terraform apply -auto-approve` in CI** wipes prod DBs — apply saved plan artifacts after PR review!

### Can You Do This Cold?
- [ ] Ship **AWS-8 & AZ-8:** Reusable AWS + Azure TF modules with `for_each`, remote locking, `tflint` + `checkov` CI check, and zero drift.

---

## W27 · Mon Jun 28, 2027 – Sun Jul 04, 2027 — Jenkins Declarative + Shared Libs & Trivy/SBOM/cosign
**Study:** Veeramalla Jenkins Zero to Hero + Shared Libs + Trivy SBOM + Sigstore cosign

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
- [ ] **Sun Feb 21, 2027:** Sit **Microsoft AZ-104** *(only if timed mocks ≥85%!)*.

---

## W28 · Mon Jul 05, 2027 – Sun Jul 11, 2027 — GitHub Actions, Reusable Workflows & Keyless OIDC (AWS/Azure)
**Study:** TechWorld with Nana GH Actions + Keyless OIDC to AWS/Azure + Reusable Matrix Workflows

### Must-Know Concepts
- **GitHub Actions Core:** `.github/workflows/*.yml`, `on:` triggers (`push`, `pull_request`, `workflow_dispatch`), `concurrency` (`cancel-in-progress`), **matrix builds**, `actions/cache`, **Environments** (required reviewers & prod secrets), **`workflow_call` reusable workflows** & composite actions.
- **Keyless OIDC Auth (Critical!):** `permissions: { id-token: write, contents: read }`; GitHub mints short-lived JWT → exchanged via AWS `sts:AssumeRoleWithWebIdentity` or Azure Entra Federated Identity Credential (**ZERO long-lived keys in secrets!**).
- **Supply Chain Safety:** **Pin third-party Actions by full commit SHA**, never `@main`!

### 5-YOE Production Gotchas
- **Overly broad OIDC trust policy** (`repo:org/*:*`) lets ANY branch/repo assume prod IAM role — always scope to exact `repo`, `ref`, or `environment`!

### Can You Do This Cold?
- [ ] Ship **AWS-5 & AZ-6:** Reusable GitHub Actions workflow using **keyless OIDC** to deploy infra with zero static cloud keys!

---

## W29 · Mon Jul 12, 2027 – Sun Jul 18, 2027 — Ansible Mastery (M01–M18): Roles, Jinja2, Vault & Dyn Inv
**Study:** Jeff Geerling Ansible 101 Playlist + Veeramalla Ansible Zero to Hero + LinkedIn Overhaul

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

---

# 🔐 PHASE 9 — DevSecOps, Vault/ESO (24h), Helm & Argo CD GitOps (W30–W33 · 80 h)

## W30 · Mon Jul 19, 2027 – Sun Jul 25, 2027 — DevSecOps Gates: SonarQube SAST, Gitleaks & Vault Core / KV v2
**Study:** SonarQube CI Quality Gate + Gitleaks Pre-Commit + Code with Gauri HashiCorp Vault

### Must-Know Concepts
- **Shift-Left SAST & Secret Scanning:** **SonarQube** Quality Gates failing PRs on critical bugs/vulnerabilities/coverage; **Gitleaks** pre-commit hook + CI historical scan; secret rotation incident playbook (**rotate FIRST → `git filter-repo`**).
- **Vault Core & KV v2:** Vault architecture (storage backend, seal/unseal, Shamir/auto-unseal KMS), KV v2 versioned secrets, policies (least-privilege HCL paths), token TTLs & AppRole basics.

### 5-YOE Production Gotchas
- **Deleting a leaked key in a new commit leaves it inside Git history forever** — immediately revoke/rotate in IAM!

### Can You Do This Cold?
- [ ] Wire **Gitleaks + SonarQube Quality Gate** into a live PR pipeline that blocks a deliberately vulnerable commit!

---

## W31 · Mon Jul 26, 2027 – Sun Aug 01, 2027 — HashiCorp Vault Dynamic Secrets, K8s Auth & ESO
**Study:** Code with Gauri Vault+ESO (55m) + KodeKloud ESO + Mock #4 (≥80%)

### Must-Know Concepts
- **Vault on Kubernetes:** Kubernetes Auth Method (ServiceAccount JWT → Vault role → short-lived token), **Dynamic Database Secrets** (Vault creates per-app ephemeral Postgres/RDS creds with TTL lease & auto-revocation!), PKI engine basics.
- **External Secrets Operator (ESO):** `SecretStore`/`ClusterSecretStore` → `ExternalSecret` → syncs Vault / AWS Secrets Manager / Azure Key Vault into native K8s `Secret` with rotation `refreshInterval`!

### 5-YOE Production Gotchas
- **Unsealed Vault with static root token in production** defeats Vault's purpose — use KMS auto-unseal + scoped policies + short TTLs!

### Can You Do This Cold?
- [ ] Deploy Vault + **ESO** on K8s syncing a secret from Vault/cloud SM into a running pod with zero plaintext YAML in Git + pass **Mock #4 (≥80%)**!

---

## W32 · Mon Aug 02, 2027 – Sun Aug 08, 2027 — Helm Charts & Kustomize Overlays (Dev/Stage/Prod)
**Study:** TechWorld with Nana Helm + Anton Putra Kustomize + Helm vs Kustomize

### Must-Know Concepts
- **Helm Mastery:** `Chart.yaml`, `values.yaml`, `_helpers.tpl`, Go templates (`quote`, `nindent`, `required`, `tpl`, `range`), `helm template`, `helm lint`, **`helm upgrade --install --atomic --timeout`**, release history & `helm rollback`.
- **Kustomize Overlays:** `base/` + `overlays/dev|stage|prod/`, strategic merge vs JSON6902 patches, **`configMapGenerator`/`secretGenerator`** (automatic content-hash rolling restarts!), `kubectl kustomize`.
- **When to Pick Which:** Helm for reusable/third-party packaged apps; Kustomize for environment diffs on owned manifests (or Helm + Kustomize post-render together!).

### 5-YOE Production Gotchas
- **Forgetting `--atomic` on `helm upgrade`** leaves broken half-deployed releases stuck in `pending-upgrade`!

### Can You Do This Cold?
- [ ] Package a microservice as a clean Helm chart AND manage `dev`/`prod` overrides with Kustomize `configMapGenerator`.

---

## W33 · Mon Aug 09, 2027 – Sun Aug 15, 2027 — Argo CD GitOps, App-of-Apps, Rollouts Canary & EKS/AKS
**Study:** TechWorld with Nana Argo CD + Kustomize+Helm+ArgoCD + Argo Rollouts Canary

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
- [ ] **Sun Aug 15, 2027:** Commit `AWS-7` & `AZ-7` GitOps repos (with destroy script) + confirm `$0` idle bill!

---

---

# 🐍 PHASE 10 — Python/Boto3 (48h) & 3-Pillar Observability (52h) (W34–W38 · 100 h)

## W34 · Mon Aug 16, 2027 – Sun Aug 22, 2027 — Python 1/2: Core, OOP, argparse, subprocess & requests
**Study:** Abhishek Veeramalla Python for DevOps Playlist (Core, OOP, YAML, HTTP Timeouts)

### Must-Know Concepts
- **Python Core for DevOps:** Data types, dicts/sets, list/dict comprehensions, functions (`*args`/`**kwargs`, avoid mutable defaults!), **OOP/Classes**, context managers (`with`), file/JSON/YAML parsing (`pyyaml` safe_load!).
- **CLI & System Glue:** **`argparse`** subcommands & `--dry-run` defaults, **`subprocess.run(..., check=True)`** (never `shell=True` with untrusted input!), **`requests`** with mandatory **`timeout=`**, retries/backoff, structured JSON logging & clean exit codes.

### 5-YOE Production Gotchas
- **Calling `requests.get(url)` without `timeout=`** hangs cron jobs/webhooks forever during network blackholes!
- **Using `yaml.load()` instead of `yaml.safe_load()`** allows arbitrary code execution!

### Can You Do This Cold?
- [ ] Build a clean CLI tool (`argparse`, `logging`, `timeout=`, `--dry-run`, non-zero exit codes) that parses YAML/JSON and queries a REST API safely.

---

## W35 · Mon Aug 23, 2027 – Sun Aug 29, 2027 — Python 2/2: Boto3 Paginators, Azure SDK, Flask & pytest
**Study:** Veeramalla Python/Boto3 + Dr Pi pytest Mocking + freeCodeCamp Flask + HMAC Webhooks

### Must-Know Concepts
- **Cloud SDK Automation:** **Boto3** (`client` vs `resource`, **paginators / `NextToken`**, `ClientError` handling, throttling backoff) + **Azure SDK (`DefaultAzureCredential`)** — zero hardcoded keys!
- **Flask Webhooks & Testing:** Minimal REST service (`/healthz`, `/metrics`, **HMAC-SHA256 webhook signature verification**), running under **Gunicorn** (never `app.run()` in prod!), **`pytest` + `unittest.mock`** / `moto` tests.

### 5-YOE Production Gotchas
- **Single `ec2.describe_snapshots()` call silently truncates results** in big AWS accounts — ALWAYS use paginators!

### Can You Do This Cold?
- [ ] Ship an idempotent **Boto3 orphan EBS/snapshot cleaner** (`--dry-run` default + `pytest` mocks) + Dockerized **Flask HMAC webhook** under Gunicorn.

---

## W36 · Mon Aug 30, 2027 – Sun Sep 05, 2027 — Prometheus, PromQL Histograms, Alertmanager & kube-prom-stack
**Study:** Anton Putra Prometheus & Grafana + Tech On Cue PromQL/Alertmanager

### Must-Know Concepts
- **Prometheus Internals:** Pull-based scraping, TSDB retention, `ServiceMonitor`/`PodMonitor`, `kube-prometheus-stack` Helm deployment, **4 Golden Signals** (Latency, Traffic, Errors, Saturation) & **RED / USE** methods.
- **PromQL & Alertmanager:** `counter` vs `gauge` vs `histogram` vs `summary`; **`rate()` vs `irate()`**, `histogram_quantile(0.99, sum(rate(..._bucket[5m])) by (le))`, **multi-window SLO error-budget burn-rate alerts**, Alertmanager `inhibit_rules`, grouping & routing (Slack/PagerDuty).

### 5-YOE Production Gotchas
- **Using high-cardinality labels (`user_id`, `request_id`, `pod_ip`)** explodes Prometheus memory & crashes TSDB!
- **Alerting on CPU % instead of user-facing SLO burn rate** creates massive alert fatigue!

### Can You Do This Cold?
- [ ] Deploy `kube-prometheus-stack`, write a p99 latency PromQL query, and fire a test SLO burn-rate alert through Alertmanager!

---

## W37 · Mon Sep 06, 2027 – Sun Sep 12, 2027 — Grafana Dashboards-as-Code, Loki + Fluent Bit & LogQL
**Study:** Grafana Loki Zero to Hero (Fluent Bit + LogQL) + Pavan Grafana Alerting

### Must-Know Concepts
- **Grafana Provisioning (Dashboards-as-Code):** JSON dashboards stored in Git, ConfigMap sidecar auto-loading, template variables (`$namespace`, `$service`), datasources provisioning & RBAC folders.
- **Centralized Logging (Loki + Fluent Bit / Alloy):** Structured JSON logs, **label cardinality discipline** (index `app`/`env`/`namespace` — NOT raw IP/traceId!), **LogQL** filters (`|=`, `|~`, `| json`, `rate()`), retention/object-storage backend (S3/Blob).

### 5-YOE Production Gotchas
- **Indexing dynamic values as Loki labels** slows queries & blows up chunk index — keep labels low-cardinality and filter inside LogQL!

### Can You Do This Cold?
- [ ] Ship Fluent Bit/Alloy → **Loki** + provisioned Grafana dashboard correlating error rate spike with exact JSON error logs!

---

## W38 · Mon Sep 13, 2027 – Sun Sep 19, 2027 — OpenTelemetry Collector, Jaeger/Tempo, SRE/DORA & FinOps
**Study:** CNCF OTel Collector + Python OTel Tracing + Veeramalla Jaeger + Tempo + OpenCost

### Must-Know Concepts
- **OpenTelemetry (OTel):** Unified vendor-neutral telemetry — **OTel Collector pipeline** (`receivers → processors → exporters`), context propagation (`traceparent` W3C header), **head vs tail sampling**, Python auto/manual spans.
- **Distributed Tracing (Jaeger / Grafana Tempo):** Spans, trace IDs, exemplar linking (click Prometheus p99 spike → jump straight to exact slow Tempo trace & Loki log!).
- **SRE, DORA & FinOps:** SLI/SLO/SLA/Error Budgets, blameless RCA post-mortems, **DORA 4 metrics** (Deploy Freq, Lead Time, CFR, MTTR), **FinOps** (Karpenter/Spot + PDBs, OpenCost/Kubecost, NAT/egress audit).

### 5-YOE Production Gotchas
- **100% trace sampling in high-RPS production** blows up storage bill — use probabilistic/tail-based sampling (always sample errors & slow >500ms!).

### Can You Do This Cold?
- [ ] Wire a Python/Flask service through **OTel Collector → Tempo/Jaeger**, correlate a trace ID with Loki logs, and sketch your FinOps cost checklist!

---

---

# 🤖 PHASE 11 — GenAI/RAG, Mocks, System Design & Drills (W39–W43 · 100 h)

## W39 · Mon Sep 20, 2027 – Sun Sep 26, 2027 — GenAI, LLMs, Prompting, Embeddings, Vector DBs & RAG
**Study:** freeCodeCamp Production RAG (7.5h) + Hugging Face Embeddings + Ollama→vLLM

### Must-Know Concepts
- **LLMs & Prompting:** Tokens, context limits, `temperature`, structured JSON / tool calling, prompt caching, cost vs latency trade-offs, cloud APIs vs local open-weight models (**Ollama / vLLM** on K8s).
- **Embeddings & RAG Pipeline:** Chunking (size + overlap!), Hugging Face / OpenAI embeddings, vector DBs (**Chroma / FAISS / pgvector**), **hybrid search (BM25 + vector)**, citations & basic faithfulness/hallucination evals.

### 5-YOE Production Gotchas
- **Bad chunking splits runbook commands in half**, causing hallucinated CLI steps!

### Can You Do This Cold?
- [ ] Ingest real Markdown SRE runbooks into a vector DB and retrieve accurate grounded answers with source file citations!

---

## W40 · Mon Sep 27, 2027 – Sun Oct 03, 2027 — AI Security, MCP, Claude/Gemini & Streamlit CAP-1
**Study:** IBM OWASP LLM Top 10 + MCP Crash Course + Claude/Gemini DevOps + Chai aur Code Streamlit

### Must-Know Concepts
- **AI Security (5-YOE Critical!):** **OWASP LLM Top 10**, **prompt injection** (inside log lines / PR comments!), **secret/PII redaction BEFORE calling external APIs**, RBAC-scoped RAG retrieval, never auto-applying AI IaC/YAML without `checkov`/`trivy`!
- **Agentic Ops, MCP & Streamlit:** Tool-calling loops with human-in-the-loop approval for destructive actions, **Model Context Protocol (MCP)**, **Claude Code & Gemini CLI** workflows, **Streamlit** (`@st.cache_resource`, `session_state`, Dockerized + `/healthz`).

### 5-YOE Production Gotchas
- **Forgetting `@st.cache_resource`** reloads gigabyte embedding models on every button click!

### Can You Do This Cold?
- [ ] Ship **CAP-1:** Dockerized **Streamlit AIOps Runbook & Log Analyzer (RAG)** w/ secret redaction!
- [ ] **🚀 Warm Outreach Live (Sep 27–Oct 03):** Open to Work (recruiters) + first 10 warm DMs + lock **Resume vFINAL**!

---

## W41 · Mon Oct 04, 2027 – Sun Oct 10, 2027 — 4 Full Recorded 60-Min Tech Mocks & 6 STAR Stories
**Study:** 4 Recorded Tech Mocks + 6 Quantified STAR Stories + 770 Q&As (detail.html)

- [ ] **Mock #1 (Mon):** Linux internals, Networking/CIDR, Nginx, Git/GitLab & Maven
- [ ] **Mock #2 (Tue):** AWS + Azure multi-cloud architecture & DB Ops for SREs
- [ ] **Mock #3 (Wed):** Terraform, Jenkins/GitHub Actions/OIDC, Docker/Supply Chain, Ansible, Vault/ESO
- [ ] **Mock #4 (Thu):** Kubernetes/CKA, Helm/Kustomize/Argo CD, 3-Pillar Obs/SLO/DORA, FinOps, Python & AIOps
- [ ] **Fri:** Lock **6 crisp STAR stories** (Outage · Automation ROI · Security Hardening · Cost Win · Conflict · Tight Deadline)
- [ ] **Sat–Sun:** Patch weakest mock areas + **Application Sprint #3 (15–20 roles)**

---

## W42 · Mon Oct 11, 2027 – Sun Oct 17, 2027 — System Design (3 Whiteboards), Mesh/eBPF & Repo Freeze
**Study:** 3 Whiteboard Designs + Istio/Cilium eBPF Briefing + Zero-Secret Repo Audit

- [ ] **Whiteboard Design 1:** 99.99% HA 3-Tier Multi-AZ + Multi-Region DR (`RPO < 15m`, `RTO < 1h`, DNS TTL math, DB failover)
- [ ] **Whiteboard Design 2:** Zero-Downtime Multi-Cluster CI/CD + GitOps Canary (`SAST → Gitleaks → Trivy → SBOM/cosign → Argo CD Rollouts → SLO rollback`)
- [ ] **Whiteboard Design 3:** 3rd-Party API Outage Resilience (Circuit Breaker, Redis stale-while-revalidate, SQS/Service Bus async queue, fallback, synthetic monitors)
- [ ] **2-Hr Conceptual Edge:** **Service Mesh** (Istio/Linkerd sidecar vs ambient mTLS, retries, timeouts, traffic split — *when it's overkill!*) + **Cilium / eBPF** (replaces `kube-proxy` iptables at scale, L3–L7 observability w/ Hubble)
- [ ] **Final GitHub Audit:** Zero secrets, diagrams, reproduce + destroy steps on every pinned repo + **Application Sprint #4 (15–20 roles)**

---

## W43 · Mon Oct 18, 2027 – Sun Oct 24, 2027 — 15-Min Blank-File Drills, Peer Mock & Negotiation Prep
**Study:** Blank-File Dockerfile/K8s/TF/Argo/OIDC/Bash/Python Drills + Comp Negotiation

- [ ] **15-Min Blank-File Drills (Zero AI, Docs Only!):** Multi-stage non-root **Dockerfile** · K8s **Deployment + Service + Ingress + HPA + Probes + PDB** · **Helm/Kustomize** overlay · **Argo CD `Application`** · **Terraform VPC/VNet + Remote Backend** · **GitHub Actions OIDC** workflow · **Bash (`set -euo pipefail`)** & **Python Boto3 (`--dry-run`)** scripts
- [ ] **Live 60-Min Peer/Mentor Mock** + 30-min feedback
- [ ] **Compensation & Negotiation Prep:** Market bands (Senior DevOps / Cloud / Platform / SRE), counter-offer & notice-period scripts
- [ ] **Ready for Offer Pipeline!** Move job-search mode to targeted interviewing alongside Month 8 OpenShift.

---

---

# 🔴 PHASE 12 — Dedicated 5-Week Red Hat OpenShift 4 (W44–W48 · 100 h · EX280-Ready!)

## W44 · Mon Oct 25, 2027 – Sun Oct 31, 2027 — OpenShift 1/5: Arch, RHCOS, CRI-O, Operators/OLM & oc CLI
**Study:** TekNeed OpenShift 4 Full Course (DO280/EX280, 4h) + Red Hat Developer Sandbox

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

## W45 · Mon Nov 01, 2027 – Sun Nov 07, 2027 — OpenShift 2/5: OAuth/IdP, RBAC, SCCs (restricted-v2) & Routes
**Study:** TekNeed OpenShift 4 + EX280 Secure Route Lab + Red Hat Docs (Auth/SCC/OVN)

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

## W46 · Mon Nov 08, 2027 – Sun Nov 14, 2027 — OpenShift 3/5: BuildConfigs/S2I, Tekton, OCP GitOps & Quotas
**Study:** Red Hat OCP Docs (Builds, Pipelines/Tekton, OpenShift GitOps, Quotas)

### Must-Know Concepts
- **Builds & CI/CD on OCP:** **BuildConfigs** (**S2I Source-to-Image**, Docker strategy, Binary), **DeploymentConfigs (legacy)** vs standard K8s **Deployments**, **OpenShift Pipelines (Tekton)** (`Task`, `Pipeline`, `Workspace`, `PipelineRun`).
- **OpenShift GitOps & Governance:** **Argo CD** operator managing multi-env OCP apps, **Project Request Template**, `ResourceQuota`, `LimitRange`, `Taints`/`Tolerations`, **Infra Nodes** (save Red Hat worker subscription costs!).

### 5-YOE Production Gotchas
- **Deploying new apps on legacy `DeploymentConfig` instead of `Deployment`** — red flag in modern OCP 4 interviews!

### Can You Do This Cold?
- [ ] Build a container via **Tekton / BuildConfig**, push to internal Registry (`ImageStream`), and sync via **OpenShift GitOps (Argo CD)**!

---

## W47 · Mon Nov 15, 2027 – Sun Nov 21, 2027 — OpenShift 4/5: ODF Storage, MachineSets, Upgrades & must-gather
**Study:** EX280 StorageClass Lab + cluster-backup.sh + oc debug node + CSRs + must-gather

### Must-Know Concepts
- **Storage & ODF:** **OpenShift Data Foundation (ODF / Ceph)**, StorageClasses (`RWO`/`RWX`/`Object`), CSI Volume Snapshots, PV reclaim policies & troubleshooting `Pending` PVCs.
- **Scaling, Upgrades & EX280 Day-2 Ops:** Scaling `MachineSet` replicas, `ClusterAutoscaler`, `oc adm cordon/drain/uncordon`, **MCP paused upgrades**, **`oc adm upgrade`** (`stable-4.x`, `eus-4.x`), **`/usr/local/bin/cluster-backup.sh` etcd backup**, **`oc adm must-gather`**, **`oc debug node/<node>` + `chroot /host`**, and **CSR approval** (`oc get csr` → `oc adm certificate approve`).

### 5-YOE Production Gotchas
- **Worker node stuck `NotReady`?** Always check pending CSRs (`oc get csr`) FIRST!
- **Paused `MachineConfigPool`** stalls cluster upgrades silently!

### Can You Do This Cold?
- [ ] Run `oc debug node/<node>` → inspect `crio`/`kubelet` logs via `chroot /host`, write an `etcd` `cluster-backup.sh` runbook & simulate `must-gather` triage!

---

## W48 · Mon Nov 22, 2027 – Sun Nov 28, 2027 — OpenShift 5/5: OCP-1 Capstone, 2 EX280 Mocks & Graduation!
**Study:** OCP-1 3-Tier App + 2 Timed EX280 Mocks + Career Close-Out · 🏁 960h Complete!

### Must-Know Deliverables & Drills
- [ ] **🏆 OCP-1 Enterprise Capstone:** Deploy a 3-tier app on OpenShift (non-root **`restricted-v2` SCC** compliant, group `0` perms, listening `8080`) → built via **Tekton/BuildConfig** → synced by **OpenShift GitOps (Argo CD)** → exposed via **Re-encrypt TLS Route** → protected by **NetworkPolicy + ResourceQuota + HPA** → scraped by **User-Workload Monitoring (Prometheus + Grafana)**!
- [ ] **EX280-Style Timed Mock #1 (2 h):** Projects/RBAC/HTPasswd, SCC fix, Routes (Edge/Re-encrypt), NetworkPolicy, Quota/LimitRange, PV/PVC, HPA.
- [ ] **EX280-Style Timed Mock #2 (2 h):** Broken image/UID, pending CSR, degraded `co`, `oc debug node`, `etcd` backup runbook, `must-gather` diagnostics.
- [ ] **Enterprise Positioning:** Update Resume, LinkedIn & 60-sec pitch with **`OpenShift 4 · ROSA · ARO · SCCs · Operators/OLM · OVN-K8s · Routes · Tekton · OpenShift GitOps`**!
- [ ] **🏁 11-MONTH GRADUATION (Sun Nov 28, 2027):** Full Multi-Cloud (AWS + Azure) + CKA + DevOps + DevSecOps + GitOps + 3-Pillar Observability + GenAI + **Red Hat OpenShift** mastery complete!

---
