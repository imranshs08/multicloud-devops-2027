# Linux (70+ Commands & SRE Internals) — Deep Field Manual & Visual Guide

> **Weeks:** `W02–W03` (42h core) + `W23` polish · **Domain:** Foundations / Linux Core, Storage, systemd & Production Debugging  
> **Progress:** **0 / 22 videos watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## Table of Contents
1. [Filesystem Hierarchy (FHS), Permissions & File Descriptors](#1-fhs-permissions--file-descriptors)
2. [Boot Chain, `systemd` (PID 1), Process States & Signals](#2-boot-chain-systemd-process-states--signals)
3. [Storage, LVM Live-Extend & `/etc/fstab` Safety](#3-storage-lvm-live-extend--etcfstab-safety)
4. [The 2 Classic "Disk Full" Outages (`lsof +L1` & `df -i`)](#4-deleted-but-open-files--inode-exhaustion)
5. [Text Processing, Search & Troubleshooting Toolkit (`awk`/`sed`/`grep`/`strace`)](#5-text-processing--debugging-toolkit)
6. [SSH Hardening, Users, `sudo`, Cron vs `systemd` Timers & `logrotate`](#6-ssh-users-timers--logrotate)
7. [Multi-Cloud & Kubernetes Bridge](#7-multi-cloud--kubernetes-bridge)
8. [2 Real-World Production Incident Playbooks](#8-real-world-production-incident-playbooks)
9. [Core Diagnostic Command Reference](#9-core-diagnostic-command-reference)
10. [Senior 5-YOE Interview Questions & Model Answers](#10-senior-5-yoe-interview-questions--model-answers)

---

## 1. FHS, Permissions & File Descriptors

### Definition
Linux follows the **Filesystem Hierarchy Standard (FHS)**: a single inverted tree rooted at `/` where everything — files, directories, hardware devices (`/dev`), and live kernel memory (`/proc`, `/sys`) — is exposed as a file. Access is governed by **UID/GID ownership + 3 permission triads (`rwx` = `4/2/1`) + 3 special bits (`SUID=4000`, `SGID=2000`, `Sticky=1000`)**. Every running process opens 3 default file descriptors: **`stdin` (`0`)**, **`stdout` (`1`)**, and **`stderr` (`2`)**.

### Analogy
Think of Linux like a **giant hospital**:
- **`/etc`** = policy binders on the wall (config files)
- **`/var/log`** = patient charts filling up daily (logs)
- **`/proc`** = the **live heart-rate monitor** (virtual RAM reflecting kernel state right now — takes 0 bytes on disk!)
- **`/tmp` (`1777`)** = the shared hallway whiteboard where anyone can write, **but Sticky Bit (`+t`) prevents strangers from erasing your notes!**

![Linux FHS Layout, Permissions & File Descriptors](images/linux-fhs-permissions-streams.png)

### Worked Math Examples
1. **`umask 0022` default permissions:** Files never get execute (`x`) by default → `666 − 022 = 644` (`rw-r--r--`). Directories need `x` to `cd` into them → `777 − 022 = 755` (`rwxr-xr-x`).
2. **`umask 0027` (hardened prod app):** Files → `640` (`rw-r-----`), Dirs → `750` (`rwxr-x---`) — locks out `Other` completely!
3. **Hard Link vs Soft Link (Symlink):**
   - **Hard link (`ln a b`):** Both names point to the **same inode** on the same filesystem. Deleting `a` leaves data alive until link count hits `0` (and no PID holds it open!).
   - **Symlink (`ln -s a b`):** Shortcut storing the *path string* to `a`; works across filesystems, breaks (**dangling link**) if `a` moves/deletes.

```bash
# Common FDs, redirects & permission audits
chmod 2770 /srv/team-data                 # SGID: new files inherit group
find / -xdev -perm -4000 -type f 2>/dev/null  # Audit SUID binaries!
app_cmd > /var/log/app.log 2>&1           # Merge stderr (2) into stdout (1)
app_cmd 2>&1 | tee -a /var/log/app.log    # Display live AND append to log
```

---

## 2. Boot Chain, `systemd`, Process States & Signals

### Definition
**`systemd`** is Linux's modern **PID 1** init & service manager. It starts daemons **in parallel** using declarative unit files (`/etc/systemd/system/*.service`), enforces resource limits via **cgroups**, logs structured output into **`journald`**, and groups boot milestones into **targets** (`multi-user.target` for headless servers, `graphical.target` for desktops).

### Analogy
**Air-traffic controller (`systemd`):** Reads flight plans (**unit files**), launches independent runways in parallel, automatically restarts crashed planes (`Restart=always`), and keeps a black-box flight recorder (**`journalctl`**).

![Linux Boot Chain, systemd & Process States](images/linux-systemd-boot-process.png)

### Production `systemd` Unit File (Copy-Paste Ready!)
```ini
# /etc/systemd/system/payments-api.service
[Unit]
Description=Payments API Service
After=network-online.target
Wants=network-online.target

[Service]
Type=simple
User=appuser
Group=appuser
WorkingDirectory=/opt/payments
ExecStart=/opt/payments/bin/server --port 8080
ExecReload=/bin/kill -HUP $MAINPID
Restart=on-failure
RestartSec=5s
LimitNOFILE=65536
NoNewPrivileges=true
ProtectSystem=strict

[Install]
WantedBy=multi-user.target
```
```bash
sudo systemctl daemon-reload && sudo systemctl enable --now payments-api
systemctl status payments-api
journalctl -u payments-api --since "30 min ago" -p err --no-pager
systemd-analyze blame | head -n 10         # find slow boot services!
```

### Zombie (`Z`) vs Uninterruptible (`D`) State
- **`Z` (Zombie):** Process is **already dead** (0 CPU, 0 RAM — just a slot in the process table waiting for its parent to call `wait()`). **`kill -9` does nothing!** Fix: send `SIGCHLD` to parent or restart the **parent PID (`PPID`)**.
- **`D` (Uninterruptible sleep):** Waiting inside kernel I/O (often a dead NFS mount or failing disk). **`kill -9` queues until I/O returns** — fix the underlying storage/NFS hang!

---

## 3. Storage, LVM Live-Extend & `/etc/fstab` Safety

### Definition
**LVM (*Logical Volume Manager*)** virtualizes physical disks into flexible pools: **PV** (*Physical Volume*, raw disk) → **VG** (*Volume Group*, combined storage pool) → **LV** (*Logical Volume*, slice formatted with `ext4` or `xfs`).

### Analogy
**Merging gas tanks:** Instead of cutting holes in fixed steel walls when one app fills up, LVM pours all disks into one shared pool (`VG`), then lets you expand any app's tank (`LV`) **live while the server is running**!

![LVM Live Storage Stack & Disk Full Outages](images/linux-lvm-inode-lsof.png)

```bash
# Zero-downtime live extend on ext4 OR xfs (-r resizes filesystem automatically!)
sudo pvcreate /dev/nvme1n1
sudo vgextend vg_data /dev/nvme1n1
sudo lvextend -L +20G -r /dev/vg_data/lv_app
# Or grow to use 100% free space:
sudo lvextend -l +100%FREE -r /dev/vg_data/lv_app
# Note: ext4 can shrink (offline), XFS can ONLY grow (never shrink!)

# Online Cloud Disk Resize Chain (AWS EBS / Azure Managed Disk expanded 50G -> 100G)
lsblk                                                # confirm raw disk shows 100G
sudo growpart /dev/nvme0n1 1                         # expand partition 1 online
sudo pvresize /dev/nvme0n1p1                         # inform LVM of new extents
sudo lvextend -l +100%FREE -r /dev/vg_data/lv_app    # extend LV + ext4/xfs live
df -hT /data                                         # verify 100G immediately!

# Always use UUID in /etc/fstab + test with mount -a before reboot!
blkid /dev/vg_data/lv_app
# UUID=xxxx-yyyy  /data  xfs  defaults,nofail  0  2
sudo mount -a && echo "fstab SAFE!"
```

### `ext4` vs `XFS` (Enterprise Linux Filesystem Decision Table)

| Dimension | `ext4` (Ubuntu / Debian Default) | `XFS` (RHEL / Rocky / OpenShift RHCOS Default) |
|-----------|----------------------------------|------------------------------------------------|
| **Online Grow** | ✅ Yes (`resize2fs` / `lvextend -r`) | ✅ Yes (`xfs_growfs` / `lvextend -r`) |
| **Shrink Support** | ✅ Offline only (`umount` → `e2fsck` → `resize2fs`) | ❌ **NEVER shrinkable** (must backup, recreate, restore!) |
| **Inode Allocation** | Fixed at `mkfs.ext4` time (can hit `df -i` 100%!) | **Dynamic inode allocation** (far more resilient to tiny files) |
| **Large Parallel I/O** | Good | **Excellent** (allocation groups scale across many CPU cores) |
| **Best Fit** | General root/app volumes needing shrink flexibility | High-throughput DBs, RHEL/OpenShift nodes, multi-TB logs |

### Safe Zero-Risk Loop-Device LVM Live-Extend Drill (`$0` in WSL2 Ubuntu)
```bash
#!/usr/bin/env bash
set -euo pipefail
mkdir -p /tmp/lab-w02
truncate -s 200M /tmp/lab-w02/disk1.img
truncate -s 200M /tmp/lab-w02/disk2.img
L1="$(sudo losetup --find --show /tmp/lab-w02/disk1.img)"
L2="$(sudo losetup --find --show /tmp/lab-w02/disk2.img)"
sudo pvcreate "${L1}" "${L2}"
sudo vgcreate vg_w02 "${L1}"
sudo lvcreate -L 120M -n lv_app vg_w02
sudo mkfs.ext4 -q /dev/vg_w02/lv_app
mkdir -p /tmp/lab-w02/mnt && sudo mount /dev/vg_w02/lv_app /tmp/lab-w02/mnt
df -h /tmp/lab-w02/mnt

# Live extend with zero unmount!
sudo vgextend vg_w02 "${L2}"
sudo lvextend -L +150M -r /dev/vg_w02/lv_app
df -h /tmp/lab-w02/mnt

# Mandatory clean teardown
sudo umount /tmp/lab-w02/mnt
sudo lvremove -y /dev/vg_w02/lv_app && sudo vgremove -y vg_w02 && sudo pvremove -y "${L1}" "${L2}"
sudo losetup -d "${L1}" "${L2}" && rm -rf /tmp/lab-w02
```

![Linux Cloud Disk Live-Resize, Shell Env Precedence & Admin Safety](images/linux-storage-resize-users-env.png)

---

## 4. Deleted-But-Open Files & Inode Exhaustion

- **Deleted-but-Open (`df -h` 100%, `du -sh` small!):** Running `rm` removes only the filename pointer; if a running daemon still holds the file descriptor open, Linux **refuses to reclaim disk blocks**. Fix safely with **`truncate -s 0 /proc/<PID>/fd/<FD>`** (zero downtime!).
- **Inode Exhaustion (`No space left on device`, `df -h` shows 15% used!):** Millions of tiny files filled **`df -i` (`IUse% = 100%`)**. Find top offender directories without crossing filesystems (`-xdev`) and purge with `find ... -delete` (avoids `rm *` `Argument list too long`!).

```bash
# 1) Deleted-but-open leak finder & safe zero-downtime fix
sudo lsof +L1 | sort -k7 -nr | head -n 10
sudo truncate -s 0 /proc/<PID>/fd/<FD>

# 2) Inode exhaustion finder & safe purge
df -ih
sudo find /var -xdev -type f | cut -d/ -f1-4 | sort | uniq -c | sort -nr | head -n 10
sudo find /var/spool/clientmqueue -type f -delete
```

---

## 5. Text Processing & Debugging Toolkit

```bash
# Log triage: top 10 client IPs returning HTTP 5xx
awk '$9 ~ /^5/ {print $1}' /var/log/nginx/access.log | sort | uniq -c | sort -nr | head -n 10

# Inspect failing syscalls (missing config, EACCES, ECONNREFUSED)
strace -f -e trace=openat,connect,stat -p <PID>

# Safe find + xargs handling spaces in filenames (-print0 / -0)
find /var/log -name "*.gz" -mtime +30 -print0 | xargs -0 rm -f

# Safe rsync mirror (--dry-run FIRST every time!)
rsync -avz --delete --dry-run /srv/src/ user@host:/srv/dst/
```

---

## 6. SSH, Users, `sudo`, Environment Vars, Packages, Timers & `logrotate`
- **SSH Hardening (`/etc/ssh/sshd_config`):** `PermitRootLogin no`, `PasswordAuthentication no`, `PubkeyAuthentication yes`, `AllowUsers deploy`. Use `ed25519` keys; always keep one live SSH session open while testing `sudo sshd -t && sudo systemctl reload sshd`!
- **Users, Groups & `sudo` Safety (`M09`):**
  - Core files: `/etc/passwd` (`0644`, UID/GID/shell), `/etc/shadow` (`0640`/`0000`, salted password hashes), `/etc/group` (`0644`).
  - **Classic Footgun:** `sudo usermod -G docker bob` **replaces** all supplementary groups and **locks Bob out of `sudo`/`wheel`**! Always include `-a` (append): `sudo usermod -aG docker bob`.
  - Drop least-privilege rules in `/etc/sudoers.d/<team>` (`0440`) and **always validate with `sudo visudo -cf /etc/sudoers.d/<team>`** — a single typo in `/etc/sudoers` breaks `sudo` for everyone!
- **Environment Variable Precedence (`M06`):**
  - **Login shell (`ssh`, `su -`):** `/etc/environment` → `/etc/profile` (`/etc/profile.d/*.sh`) → `~/.bash_profile` → `~/.bashrc`.
  - **Non-login interactive shell (new terminal tab):** skips `/etc/profile`; reads `~/.bashrc`.
  - **Non-interactive (`cron`, `systemd`, CI):** skips `~/.bashrc` and `~/.profile` completely! Always use absolute paths (`/usr/local/bin/...`) or `EnvironmentFile=/etc/default/app` in `systemd`.
- **Package Management Parity — RHEL/Rocky (`dnf`/`rpm`) vs Ubuntu/Debian (`apt`/`dpkg`) (`M10`/`M12`):**

| Operation | RHEL / Rocky / Alma (`dnf` / `rpm`) | Ubuntu / Debian (`apt` / `dpkg`) |
|-----------|-------------------------------------|----------------------------------|
| Refresh metadata & install | `sudo dnf install -y nginx` | `sudo apt-get update && sudo apt-get install -y nginx` |
| Security patches only | `sudo dnf upgrade --security -y` | `sudo unattended-upgrade` / security pocket |
| Find which package owns a binary | `rpm -qf /usr/sbin/ss` | `dpkg -S /usr/sbin/ss` |
| List all files installed by a package | `rpm -ql nginx` | `dpkg -L nginx` |
| Repo definitions directory | `/etc/yum.repos.d/*.repo` | `/etc/apt/sources.list.d/*.list` (or `.sources`) |

- **`cron` vs `systemd` Timers:** Timers integrate with `journalctl`, support `Persistent=true` (catches up missed runs after reboot!), CPU/RAM cgroup limits, and `OnCalendar=` syntax.
- **`logrotate`:** Prevent `lsof +L1` forever — use `postrotate` `kill -USR1` (Nginx) or `copytruncate` (apps that can't reopen FDs). Test safely with `sudo logrotate -d /etc/logrotate.d/app`.

### Security, HA & FinOps Guardrails
- **Security:** Harden `systemd` services with `NoNewPrivileges=true`, `ProtectSystem=strict`, `PrivateTmp=true`, and non-root `User=`; audit SUID binaries (`find / -xdev -perm -4000`) and restrict `sudo` to exact commands in `/etc/sudoers.d/`.
- **HA:** Always use `UUID=...` + `nofail` in `/etc/fstab` (and test with `sudo mount -a`), keep `Restart=on-failure` + `RestartSec=5s` in `systemd` units, and prefer `systemctl reload` over `restart` to avoid dropping live sockets.
- **FinOps:** Cap `systemd-journald` disk usage (`SystemMaxUse=500M` in `/etc/systemd/journald.conf`) and enforce `logrotate` retention so runaway logs never force expensive cloud EBS/Managed Disk expansions.

---

## 7. Multi-Cloud & Kubernetes Bridge
- **AWS / Azure:** Cloud-init bootstraps VMs via `systemd` units; resizing an EBS volume / Managed Disk still requires `growpart` + `resize2fs`/`xfs_growfs` inside Linux.
- **Docker / K8s / OpenShift:** Containers are *not* tiny VMs — they are regular Linux processes isolated by **namespaces** (PID/net/mnt/ipc/uts/user) and throttled by **cgroups** (`cpu.max`, `memory.max`). Debugging K8s nodes uses **`systemctl status kubelet`**, **`journalctl -u containerd`**, **`crictl`**, and **`df -ih`** (overlay2 inode exhaustion!).

---

## 8. Real-World Production Incident Playbooks

### Incident A — Disk Shows `100% Full`, Yet `du -sh /*` Adds Up to Only `12 GB` on an `80 GB` Volume
- **Symptom:** App crashes with `ENOSPC: no space left on device`; team deleted `app.log` earlier, freeing zero bytes!
- **Triage:** `df -h` (`100%`), `du -shx /*` (`12 GB`), **`sudo lsof +L1`** → reveals `java PID 4129 FD 7w /var/log/app.log (deleted) 68 GB`.
- **Fix & Prevention:** Run `sudo truncate -s 0 /proc/4129/fd/7` (instant 68 GB reclaimed, zero restart!). Configure `logrotate` with size cap + `copytruncate` / `USR1` reload.

### Incident B — Server Won't Boot After Reboot Following New Data Disk Mount
- **Symptom:** SSH unreachable; serial console drops to **Emergency Mode** (`Failed to mount /data`).
- **Triage:** Inspect `/etc/fstab` — someone entered `/dev/xvdb` instead of `UUID=...`, and EBS volume detached or device letter shifted on boot!
- **Fix & Prevention:** Boot emergency shell, remount `/` rw (`mount -o remount,rw /`), comment bad line or switch to `UUID=... defaults,nofail 0 2`, **always verify with `sudo mount -a`** before rebooting!

---

## 9. Core Diagnostic Command Reference
```bash
# Quick 30-second Linux health triage ("USE Method")
uptime; top -b -n 1 | head -n 5
free -h; vmstat 1 5
df -h; df -ih; iostat -xz 1 3
ss -tulpn; ip -br addr; ip route
systemctl --failed; journalctl -p err -b --no-pager | tail -n 20
```

---

## 10. Senior 5-YOE Interview Questions & Model Answers

1. **Q: `df -h` says `/` is `100%` full, but `du -shx /*` only shows `10 GB`. What happened and how do you fix it with zero downtime?**  
   - **A:** A running process holds an open file descriptor to a **deleted file** (`rm` removed the directory entry, but the inode stays allocated until link count AND open FD count both hit zero). Run **`sudo lsof +L1`** to locate the PID and FD number, then run **`sudo truncate -s 0 /proc/<PID>/fd/<FD>`** to reclaim blocks instantly without restarting the service. Prevent future occurrences with `logrotate` (`copytruncate` or `USR1` reload).

2. **Q: An app fails with `No space left on device`, yet `df -h` shows `85%` free. Why?**  
   - **A:** **Inode exhaustion** — millions of tiny files (sessions, temp mail, cache) consumed every inode slot on the filesystem. Verify with **`df -i`** (`IUse% = 100%`). Locate culprit folders via `find /var -xdev -type f | cut -d/ -f1-4 | sort | uniq -c | sort -nr | head` and remove them using `find <dir> -type f -delete` (avoiding `rm *` argument-length failure).

3. **Q: Why doesn't `kill -9 <PID>` remove a Zombie (`Z`) process?**  
   - **A:** A Zombie is **already dead** — it uses zero CPU/RAM and only remains in the process table so its parent can read its exit code via `wait()`. Because it's no longer running, signals cannot kill it. Either send `SIGCHLD` to the **parent PID (`PPID`)** so it reaps the child, or restart/kill the parent (init/`systemd` adopts and immediately reaps orphaned zombies).

4. **Q: `SIGTERM (15)` vs `SIGKILL (9)` vs `SIGHUP (1)` — when do you use each?**  
   - **A:** **`SIGHUP (1)`** triggers zero-downtime config reload in daemons like Nginx/sshd. **`SIGTERM (15)`** asks a process to stop gracefully — it is catchable, allowing connection draining and DB flushes (default in `kill` and Kubernetes termination). **`SIGKILL (9)`** is an uncatchable kernel kill producing exit code **`137`** (`128+9`) — last resort only, risks corrupting writes/locks.

5. **Q: Explain `PV → VG → LV` and the difference between resizing `ext4` vs `xfs`.**  
   - **A:** LVM abstracts physical disks (**PV**) into shared storage pools (**VG**) carved into logical slices (**LV**). You add a disk via `pvcreate` + `vgextend`, then grow live with `lvextend -L +XG -r /dev/vg/lv`. Crucially, **`ext4` can grow online and shrink offline**, while **`xfs` can ONLY grow online (`xfs_growfs`) — it can never be shrunk.**

6. **Q: What are `SUID`, `SGID`, and the `Sticky Bit` — and give one real example of each?**  
   - **A:** **`SUID` (`4000`)** runs an executable as the file owner (e.g., `/usr/bin/passwd` edits `/etc/shadow` as root). **`SGID` (`2000`)** on a directory forces new files inside to inherit the directory's group (great for shared team folders). **`Sticky Bit` (`1000`)** on `/tmp` (`1777`) lets anyone create files but ensures **only the file's owner (or root) can delete them**.

7. **Q: What are Linux namespaces and cgroups — and why do SREs care?**  
   - **A:** **Namespaces** control what a process can *see* (isolated PIDs, network stack, mounts, hostnames, users). **Cgroups** control what a process can *consume* (CPU quota, memory cap, I/O bandwidth). Together they form the core building blocks of **Docker, containerd, Kubernetes, and OpenShift** — so hitting a container's `memory.max` cgroup triggers `OOMKilled` (exit `137`) even when the host has plenty of free RAM.

8. **Q: An engineer ran `sudo usermod -G docker bob` and suddenly lost `sudo` access on a production server. Why — and how do you prevent `sudoers` lockouts?**  
   - **A:** Without the **`-a` (append)** flag, `usermod -G` **overwrites** all of Bob's supplementary groups with only `docker`, stripping `sudo`/`wheel` membership immediately. Always run **`sudo usermod -aG docker bob`**. For privilege changes, place scoped rules in `/etc/sudoers.d/<file>` (`chmod 0440`) and validate with **`visudo -c`** before closing your active root/admin session.

9. **Q: Why does a script work when run manually over SSH, yet fail with `command not found` when triggered by `cron` or a `systemd` unit?**  
   - **A:** Interactive SSH sessions start a **login shell** that sources `/etc/profile`, `~/.bash_profile`, and `~/.bashrc` (populating custom `$PATH` entries like `~/.local/bin`). `cron` and `systemd` spawn **non-interactive, non-login** processes with a minimal default `PATH=/usr/bin:/bin` and ignore `~/.bashrc`. Fix by declaring explicit `PATH=` / `EnvironmentFile=` in the `systemd` unit (or crontab) and using absolute binary paths; inspect live service environments via `tr '\0' '\n' < /proc/<PID>/environ`.

10. **Q: You expanded an AWS EBS / Azure Managed Disk from `50 GB` to `100 GB` in the console, yet `df -h` inside Linux still shows `50 GB`. Walk through the exact zero-downtime fix.**  
    - **A:** Expanding the cloud block device only enlarges the raw disk (`lsblk` shows `100G`); Linux's partition table, LVM metadata, and filesystem don't expand automatically. Run **`sudo growpart /dev/nvme0n1 1`** to grow the partition online, then for LVM run **`sudo pvresize /dev/nvme0n1p1`** followed by **`sudo lvextend -l +100%FREE -r /dev/vg_data/lv_app`** (`-r` automatically triggers `resize2fs` for `ext4` or `xfs_growfs` for `XFS` with zero unmount or downtime). Confirm the full `100 GB` via `df -hT`.
