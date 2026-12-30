# Hardware & RAID — Deep SRE Study Notes (Visual Edition)

> **Week:** W01 · **Date:** 2026-12-30 · **Domain:** Foundations / Hardware & Cloud Sizing · **Progress:** **11 / 11 resources completed ✅** (`3h 16m 34s` watched)

---

## 1. The Big Picture
Every cloud VM SKU (`m6i.xlarge`, `r7g.2xlarge`, `Standard_D4s_v5`) is still a physical server sitting inside someone else's rack. Once you understand **CPU execution threads, cache latency, ECC RAM, swap/OOM behavior, NUMA topology, UEFI/GPT boot, NVMe vs SATA vs HDD, IOPS math, and RAID trade-offs**, right-sizing cloud instances and debugging production slowdowns becomes instant instinct.

---

## 2. All 11 Completed Topics (Definitions, Analogies & Diagrams)

### 2.1 CompTIA A+ 220-1201 Core Hardware Foundations (11 Targeted Videos)
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Professor Messer — CompTIA A+ 220-1201 Training Course](https://www.youtube.com/playlist?list=PLG49S3nxzAnnes8ZGI-OBlKEukHCX46N8)
- **Scope:** `#31–32` (Memory), `#33–34` (Storage & RAID), `#39–42` (BIOS/UEFI, TPM/HSM, CPU), `#54–55` (Virtualization), `#59` (Storage Troubleshooting).
- **Definition:** The physical building blocks of a server — CPU, RAM, storage controllers, firmware (BIOS/UEFI), hardware security chips (TPM/HSM), and hardware virtualization extensions (`VT-x` / `AMD-V`).
- **Analogy:** Think of a server like a **commercial restaurant kitchen**: the CPU is the **chef**, RAM is the **prep counter**, disk is the **pantry**, BIOS/UEFI is the **morning opening checklist**, TPM/HSM is the **locked safe**, and virtualization lets you run **multiple isolated mini-kitchens** under one roof.
- **Cloud / SRE Bridge:**
  - **Virtualization (`VT-x` / `AMD-V`):** Lets hypervisors (KVM, AWS Nitro, Hyper-V) run isolated VMs at near-native speed.
  - **TPM / HSM:** Hardware roots of trust for **measured boot**, disk encryption keys (BitLocker / LUKS), and cloud KMS / CloudHSM protection.
  - **Storage Troubleshooting:** Catch dying drives before outage by watching **SMART** counters (reallocated sectors, wear leveling, CRC/I/O errors in `dmesg`).

---

### 2.2 CPU Hyper-Threading (SMT)
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Techquickie — What is Hyper-Threading Technology?](https://www.youtube.com/watch?v=wnS50lJicXc)
- **Definition:** **Simultaneous Multithreading (SMT)** (Intel *Hyper-Threading*, AMD *SMT*) lets **1 physical CPU core** expose **2 logical CPUs (threads)** to the OS by duplicating lightweight state (registers, instruction pointer) while sharing execution units and L1/L2 cache.
- **Analogy:** **1 chef watching 2 ticket rails.** When order A is waiting on the oven (a RAM/cache stall), the chef immediately chops veggies for order B. You don't magically get 2 full chefs — just fewer idle seconds (~**15–30% real-world uplift**).
- **Key Limits & When to Disable:**
  - **Not 2× speed:** Two tight CPU-bound loops (crypto/math/HPC) compete for the same execution units and add tail-latency jitter.
  - **Disable when:** Running ultra-low-latency trading, strict real-time/HPC workloads, or hardening against CPU side-channel leaks (Spectre/MDS).

---

### 2.3 Cloud vCPU & AWS EC2 Sizing (Optimize CPUs)
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [knowledgeindia — AWS Optimize vCPUs & Hyper-Threading](https://www.youtube.com/watch?v=Ap-P6eyvOlM)
- **Definition:** A **vCPU** is the slice of compute AWS/Azure assigns to a VM. On **x86 (`m6i`, `c6i`, `r6i`)**, `1 vCPU = 1 hyperthread` (half a physical core). On **ARM / Graviton (`m7g`, `c7g`, `r7g`)**, `1 vCPU = 1 full physical core` (no SMT!).
- **Analogy:** Renting **office desks**. An x86 vCPU is a **shared desk shift** (2 people sharing 1 calculator); a Graviton vCPU is your **own dedicated desk**.
- **AWS Optimize CPUs (`CpuOptions`):**
  ```text
  Intel/AMD x86 EC2 (e.g., m6i.xlarge) : 4 vCPUs = 2 physical cores × 2 threads
  ARM/Graviton EC2  (e.g., m7g.xlarge) : 4 vCPUs = 4 physical cores (1:1, no SMT!)
  ```
  - Launch with fewer active cores (`CoreCount`) or disable SMT (`ThreadsPerCore=1`) — **same instance price**, but slashes **per-core license fees** (Oracle, SQL Server, RHEL) and eliminates thread contention.
- **VM Family RAM:vCPU Ratios:**
  - **General Purpose (`M` / `D`):** ~**4:1** GB RAM/vCPU — web/app servers.
  - **Compute Optimized (`C` / `F`):** ~**2:1** GB RAM/vCPU — stateless APIs, CI builds, batch compute.
  - **Memory Optimized (`R` / `E`):** ~**8:1** GB RAM/vCPU — databases, Redis, JVM heaps, analytics.
- **Burstable Trap (`T3` / `B-series`):** Sustained CPU drains credits (`CPUCreditBalance`), causing throttling (or surprise bills in Unlimited mode).
- **Noisy Neighbor Signal:** High **`%st` (CPU steal time)** in `top`/`vmstat` means the hypervisor is starving your VM of physical CPU cycles.

---

### 2.4 CPU L1 / L2 / L3 Cache Architecture
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Technical Deepak — L1 L2 L3 CPU Cache Architecture](https://www.youtube.com/watch?v=I2E0VW3uG78)
- **Definition:** Ultra-fast SRAM memory built directly onto the CPU die in 3 tiers (`L1` fastest/smallest per core → `L2` per core → `L3` larger/shared across all cores on the socket) that stores recently or nearby accessed 64-byte **cache lines** so the CPU avoids slow trips to RAM.
- **Analogy:** **Desk vs Drawer vs Office Shelf vs Warehouse:**
  - **Registers / L1 (~1 ns):** Tools literally in your hands.
  - **L2 (~4 ns):** Inside your top desk drawer.
  - **L3 (~15 ns):** Shared shelf in your team room.
  - **Main RAM (~80–100+ ns):** Walking down to the building warehouse.
  - **NVMe / HDD (μs to ms):** Driving to another city for supplies.
- **Why It Matters in Prod:** High context switching (too many runnable threads vs cores) or noisy multi-tenant neighbors thrash **L3 cache**, spiking **p99 latency** even when CPU% looks fine.

![CPU Hyper-Threading, L1/L2/L3 Cache & NUMA Architecture](images/cpu-cache-numa-architecture.png)

---

### 2.5 ECC Server Memory
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Techquickie — ECC Memory As Fast As Possible](https://www.youtube.com/watch?v=ldhQ0a9-oKs)
- **Definition:** **Error-Correcting Code (ECC) RAM** adds extra parity bits (e.g., **72-bit bus** instead of standard 64-bit) to implement **SECDED** (*Single Error Correction, Double Error Detection*) directly between CPU and memory.
- **Analogy:** **Spell-check + safety brake on every byte.** If a stray cosmic ray flips **1 letter** ("cat" → "bat"), ECC silently fixes it back to "cat" and logs the event. If **2 letters** flip and it can't be sure of the real word, it halts cleanly instead of saving corrupted garbage into your bank database.
- **Key Nuance:** **On-die ECC** inside consumer DDR5 chips is **not** full end-to-end **channel/side-band ECC** used in enterprise servers.

---

### 2.6 Linux Swap & OOM Killer
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Kernel Kafe — Swap & OOM Killer: Why Linux Kills Processes](https://www.youtube.com/watch?v=BEsZ7eHZMFE)
- **Definition:** **Swap** is disk space Linux uses to temporarily park idle memory pages when RAM fills up. When both RAM and swap are exhausted (or a container hits its **cgroup memory limit**), the **OOM (Out-Of-Memory) Killer** ranks processes by `oom_score + oom_score_adj` and sends `SIGKILL (9)` — exiting with **`137`** (`128 + 9`).
- **Analogy:** Your **work desk (RAM)** fills up. First you toss scrap paper (**clean page cache**). Still full? You stack old folders in the **hallway (swap)** — constantly walking back and forth wastes all your time (**swap thrashing**!). Finally, security walks in (**OOM Killer**) and escorts out the person taking the most desk space (**highest `oom_score`**).

![Linux Memory Pressure, Swap Thrashing & OOM Killer](images/linux-swap-oom-flow.png)

- **Key Controls & Signals:**
  - `free -h`: Check **`available`**, not just `free` (Linux intentionally uses unused RAM for reclaimable page cache).
  - `vm.swappiness` (often `60`): Lower values (`1–10`) keep active app memory in RAM longer while keeping swap as a spike safety valve.
  - `oom_score_adj`: `-1000` protects critical daemons (`sshd`); `+1000` volunteers a process first.
  - **Containers / K8s:** **`OOMKilled` (exit `137`)** usually means the Pod exceeded its own `resources.limits.memory` cgroup cap — **even when the host node still has tons of free RAM!**
  - **Spot Thrashing:** Sustained non-zero `si` (swap-in) and `so` (swap-out) in `vmstat 1 5`.

---

### 2.7 NUMA Performance for Docker & Kubernetes
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Krish Dinesh — NUMA Performance for Docker & Kubernetes](https://www.youtube.com/watch?v=OXDjFqi6haQ)
- **Definition:** **Non-Uniform Memory Access (NUMA)** splits RAM on multi-socket servers into local banks directly attached to each CPU socket. Reading **local RAM** is fast; reading **remote RAM** over the socket interconnect (Intel UPI / AMD Infinity Fabric) adds latency and congestion.
- **Analogy:** **Two chefs sharing a duplex kitchen.** Grabbing spices from your **own counter (local NUMA node)** takes 1 second; walking into the **other chef's room (remote node)** slows down every single dish. *(See the right half of the CPU/Cache/NUMA diagram above!)*
- **Docker / Kubernetes Controls:**
  - **Docker:** Pin CPUs & memory with `--cpuset-cpus` and `--cpuset-mems`.
  - **Kubernetes:** For latency-critical **Guaranteed QoS** pods (`requests == limits`, integer CPUs), enable Kubelet **CPU Manager** (`--cpu-manager-policy=static`) + **Topology Manager** (`single-numa-node`).

---

### 2.8 UEFI vs Legacy BIOS & GPT vs MBR
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Chris Titus Tech — UEFI vs Legacy BIOS & GPT vs MBR](https://www.youtube.com/watch?v=4Byg1MReCKI)
- **Definition:** **BIOS/UEFI** is the motherboard firmware that initializes hardware and hands off to the OS bootloader. **MBR/GPT** is the disk partition table format describing where OS partitions start and end.
- **Analogy:** **Paper index card (MBR)** vs **modern digital catalog with a backup copy and tamper seal (GPT + UEFI Secure Boot)**. An old index card runs out of room at 4 entries / 2 TB and has no backup if torn; GPT holds 128+ entries, stores a backup copy at the end of the disk, and verifies digital signatures against bootkit malware.

| Feature | Legacy BIOS + MBR | UEFI + GPT |
|---------|-------------------|------------|
| Max disk size | **2 TB** (32-bit LBA) | **~9.4 ZB** (64-bit LBA) |
| Primary partitions | **4 max** (3 primary + 1 extended) | **128** (Windows default; OS-dependent) |
| Partition table copy | Single header at sector 0 (fragile) | Primary + **backup table** at end of disk + CRC32 |
| Security | No native boot verification | **Secure Boot** (signed bootloaders/kernels) |
| Boot mode | 16-bit real mode, slower init | 32/64-bit firmware, faster init, EFI System Partition (ESP) |
| Cloud standard | Legacy images / tiny boot disks | Modern AWS/Azure AMIs & >2 TB OS/data disks |

- **Linux Boot Chain:** `UEFI/BIOS → GPT/MBR → GRUB2 → Kernel (vmlinuz) + initramfs → PID 1 (systemd) → Targets & Services`

---

### 2.9 Storage Media: HDD vs SATA SSD vs NVMe
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [TechSpot — Real-World Performance: NVMe vs SATA vs HDD](https://www.youtube.com/watch?v=S4zdft1HDbY)
- **Definition:**
  - **HDD:** Spinning magnetic platters + moving mechanical arm (cheap, high latency).
  - **SATA SSD:** Flash chips using the legacy **AHCI** protocol over SATA (**1 queue, 32 commands**).
  - **NVMe SSD:** Flash chips connected directly over **PCIe lanes** (**64,000 queues × 64,000 commands each!**).
- **Analogy:** **Single-lane dirt road with a gate (HDD)** → **1-lane paved expressway (SATA SSD)** → **64-lane bullet highway straight to the CPU (NVMe)**.
- **Real-World Takeaway:** SATA SSD feels huge over HDD for boot/OS. Where **NVMe dominates** is heavy **parallel random I/O, queue depth, and p99 tail latency** (databases, WAL logs, Docker image builds).
- **Cloud Ephemeral Trap:** Local NVMe **instance store** wipes ALL data on stop/start or host failure — replicate at DB layer or use durable EBS / Managed Disks.

---

### 2.10 IOPS, Throughput & Latency (Cloud Storage)
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [John Savill — IOPS, Throughput & Latency Explained](https://www.youtube.com/watch?v=HovW_gov6Qc)
- **Definition:**
  - **IOPS:** Number of individual read/write operations per second.
  - **Throughput (MB/s):** Total data volume transferred per second (`Throughput = IOPS × Block Size`).
  - **Latency (ms / μs):** Wait time for a **single** I/O operation to complete.
- **Analogy:** **Highway toll plaza:** **IOPS** = how many **cars/second** pass through; **Block Size** = how many **passengers per car**; **Throughput** = total **passengers/second**; **Latency** = how long **one car** waits in line.
  - **OLTP Database:** Thousands of tiny **4 KB** cars → needs **high IOPS & ultra-low latency**.
  - **Backups / Video:** Few giant **1 MB** buses → needs **high MB/s throughput**.

![Storage Media (HDD / SATA / NVMe) & IOPS vs Throughput](images/storage-boot-nvme-iops.png)

- **Cloud Disk Bridge:**
  - **AWS EBS `gp3` vs `gp2`:** Always prefer **`gp3`** — gives **3,000 IOPS & 125 MB/s baseline free** and lets you scale IOPS/throughput **independently** of disk size (unlike legacy `gp2`'s `3 IOPS/GB` burst-credit trap!). Use **`io2`** for mission-critical sub-ms durability.
  - **Azure Managed Disks:** Disk size sets tier limits (`Premium SSD`, `Standard SSD`, `Ultra Disk`); watch credit bursting AND VM-level uncached IOPS/throughput caps (a fast disk on a small VM still bottlenecks!).

---

### 2.11 RAID 0, 1, 5, 6 & 10
- **Status:** ✅ Completed (`2026-12-30`) · **Resource:** [Gagan Singh — RAID 0, 1, 5, 6 & 10 Explained](https://www.youtube.com/watch?v=auM38-4pMDo)
- **Definition:** **RAID (Redundant Array of Independent Disks)** combines multiple physical drives into one logical volume using **striping** (speed), **mirroring** (duplication), and/or **parity** (XOR math to reconstruct a dead disk).
- **Analogy:**
  - **RAID 0 (Stripe):** Splitting 1 book across 2 friends so both read at once — twice as fast, but if **either** loses their half, the book is ruined.
  - **RAID 1 (Mirror):** Keeping an exact **photocopy** — survives 1 lost binder, costs 2× paper.
  - **RAID 5 / 6 (Parity):** Storing **math clues (`P`, `Q`)** so if 1 (RAID 5) or 2 (RAID 6) binders burn, you recalculate the missing pages — saves space, but updating clues slows down every write (**4× / 6× write penalty**).
  - **RAID 10 (Stripe of Mirrors):** Two mirrored teams reading in parallel — **fast writes, fast rebuilds, gold standard for prod databases**.

![RAID 0, 1, 5, 6 & 10 Visual Cheat Sheet](images/raid-levels-comparison.png)

| Level | Min Disks | Usable Capacity | Fault Tolerance | Write Penalty | Best Fit |
|-------|-----------|-----------------|-----------------|---------------|----------|
| **RAID 0** | 2 | **100%** | **0 disks** | 1× | Temp/scratch only |
| **RAID 1** | 2 | **50%** | 1 disk / pair | 2× | OS / boot volumes |
| **RAID 5** | 3 | `(N−1)/N` | 1 disk | **4×** | Light writes (risky rebuild on large TB disks) |
| **RAID 6** | 4 | `(N−2)/N` | 2 disks | **6×** | Read-heavy archives / NAS |
| **RAID 10** | 4 | **50%** | 1 disk / pair | 2× | **Production OLTP databases** |

- **Golden Rule:** **RAID is NOT a backup!** It protects against dead disks, **not** accidental `DROP TABLE`, ransomware, or region outages.

---

## 3. Core Diagnostic Commands
```bash
# CPU cores, threads per core, caches & NUMA nodes
lscpu | grep -E 'Model name|CPU\(s\)|Thread|Core|Socket|cache|NUMA'

# Memory pressure & swap activity (look at 'available' and si/so)
free -h && vmstat 1 5
dmidecode -t memory | grep -E 'Size:|Speed:|Type:|Error'   # root required

# Check OOM kills in kernel logs
dmesg -T | grep -iE 'oom|killed process'
journalctl -k | grep -iE 'oom|killed process'

# Block devices, rotational flag (0=SSD/NVMe, 1=HDD) & GPT/MBR table
lsblk -d -o NAME,ROTA,TRAN,SIZE,MODEL
sudo parted -l | grep -E 'Model|Disk|Partition Table'

# CPU steal time (%st) & NUMA layout
top -b -n 1 | head -n 5
numactl --hardware

# Storage benchmark (4KB random IOPS vs 1MB sequential throughput) & RAID state
cat /proc/mdstat
```

---

## 4. Security, HA & Cost Notes
- **Hardware Security:** Enable **UEFI Secure Boot**, TPM/HSM-backed key storage, and end-to-end **ECC RAM** on production hosts.
- **HA / Recovery:** Ephemeral NVMe instance stores lose data on stop/start — pair with DB replication or durable block storage (EBS / Managed Disks) + real off-host backups/snapshots (remember: RAID ≠ backup!).
- **Cost Optimization:** Prefer **Graviton (ARM)** for 1:1 vCPU-to-core value, **Optimize CPUs** for per-core licenses, and **`gp3`** over legacy `gp2` burst credits.

---

## 5. Production Gotchas & Interview Traps
- **1 vCPU ≠ 1 physical core on x86:** Usually 1 hyperthread; ARM/Graviton maps 1:1.
- **Low `free` RAM in `free -h` is healthy:** Always read **`available`**!
- **Container `OOMKilled` (exit `137`) ≠ node out of RAM:** Usually a cgroup `resources.limits.memory` hit.
- **High `%st` (CPU steal):** Hypervisor / noisy neighbor starving your VM — resize or move host.
- **MBR >2 TB limit:** Always partition cloud/data disks with **GPT**.
- **RAID 5 rebuild risk:** On huge multi-TB drives, rebuilding a dead disk puts heavy read stress on survivors, risking a second failure (prefer **RAID 10** for DBs or **RAID 6** for archives).

---

## 6. `D+1` Recall Questions (Answer Without Looking!)
1. On AWS, what is the difference between a vCPU on `m6i.xlarge` (x86) and `m7g.xlarge` (Graviton), and when would you use **Optimize CPUs**?
2. Why does a single-bit DRAM flip behave differently on ECC vs non-ECC server RAM, and what happens on a double-bit flip?
3. Trace what Linux does from the moment RAM fills up until a process gets exit code **`137`**, and how `vmstat` reveals swap thrashing.
4. When does **NUMA** hurt Docker/Kubernetes latency, and what kubelet policies fix it?
5. Give 3 reasons modern cloud servers use **UEFI + GPT** instead of **Legacy BIOS + MBR**.
6. Using the toll-plaza analogy, explain **`Throughput = IOPS × Block Size`** and why **`gp3`** beats legacy **`gp2`**.
7. Compare **RAID 5 vs RAID 6 vs RAID 10** write penalties — and explain why **RAID is never a backup**.
