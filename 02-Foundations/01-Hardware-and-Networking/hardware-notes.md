# Hardware & RAID — SRE Study Note

> **Week:** W01 · **Date:** 2026-12-30 · **Domain:** Foundations / Hardware & Cloud Sizing · **Progress:** 11 / 11 resources completed ✅

---

## 1. The Why (Plain-English Analogy)
Every cloud VM SKU (`m6i.xlarge`, `r7g.2xlarge`, `Standard_D4s_v5`) is still a physical server sitting in someone's rack. Understanding CPU execution threads, cache hierarchy, ECC memory, swap/OOM behavior, NUMA topology, UEFI/GPT boot, and NVMe vs SATA vs HDD latency lets you size cloud instances accurately and diagnose performance incidents without guessing.

---

## 2. Completed Topics (11 / 11 ✅)

### 2.1 CompTIA A+ 220-1201 Core Hardware Foundations (11 Targeted Videos)
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Professor Messer — CompTIA A+ 220-1201 Training Course](https://www.youtube.com/playlist?list=PLG49S3nxzAnnes8ZGI-OBlKEukHCX46N8)
- **Scope:** `#31–32` (Memory), `#33–34` (Storage & RAID), `#39–42` (BIOS/UEFI, TPM/HSM, CPU), `#54–55` (Virtualization), `#59` (Storage Troubleshooting).
- **Cloud/SRE Bridge:**
  - **Virtualization (VT-x / AMD-V):** Hardware-assisted CPU extensions that let hypervisors (KVM/Nitro/Hyper-V) run isolated VMs with near-native speed.
  - **TPM / HSM:** Hardware roots of trust for measured boot, disk encryption keys (BitLocker/LUKS), and cloud KMS/CloudHSM key protection.
  - **Storage Troubleshooting:** Recognize failing-drive signals early (SMART attributes like reallocated sectors, wear leveling, CRC/I/O errors in `dmesg`).

---

### 2.2 CPU Hyper-Threading (SMT)
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Techquickie — What is Hyper-Threading Technology?](https://www.youtube.com/watch?v=wnS50lJicXc)
- **How It Works:** Simultaneous Multithreading (SMT) exposes **2 logical CPUs (threads)** per physical core on x86 (Intel Hyper-Threading / AMD SMT). Both threads keep separate architectural state (registers, instruction pointers) so the core can fill idle pipeline slots while one thread stalls on memory or cache misses.
- **Key Limits:**
  - It is **not** 2× physical speed — both threads share the core's execution units, L1/L2 cache, and decoders. Typical real-world uplift is **~15–30%** depending on workload.
  - Two CPU-bound threads (e.g., tight crypto/math loops) contend for the same execution units and can add tail-latency jitter.
- **When to Disable:** Ultra-low-latency trading/real-time systems, certain HPC workloads, or when isolating against side-channel risks (Spectre/MDS) and noisy-thread jitter.

---

### 2.3 Cloud vCPU & AWS EC2 Sizing (Optimize CPUs)
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [knowledgeindia — AWS Optimize vCPUs & Hyper-Threading](https://www.youtube.com/watch?v=Ap-P6eyvOlM)
- **Mental Model:**
  ```text
  Intel/AMD x86 EC2 (e.g., m6i.xlarge) : 4 vCPUs = 2 physical cores × 2 threads
  ARM/Graviton EC2  (e.g., m7g.xlarge) : 4 vCPUs = 4 physical cores (1:1, no SMT!)
  ```
- **AWS Optimize CPUs (`CpuOptions`):**
  - Lets you launch an EC2 instance with fewer **active cores** (`CoreCount`) or disable hyper-threading (`ThreadsPerCore=1`) — **same instance price**, but cuts **per-core software licensing cost** (Oracle, SQL Server, RHEL) and reduces thread contention for HPC/DBs.
  - Example: `m5.2xlarge` (4 cores × 2 threads = 8 vCPUs) can run with `CoreCount=2, ThreadsPerCore=1` (2 vCPUs) while keeping full RAM & network bandwidth.
- **SKU Family Ratios:**
  - **General Purpose (`M` / `D`):** ~4:1 GB RAM per vCPU — balanced web/app servers.
  - **Compute Optimized (`C` / `F`):** ~2:1 GB RAM per vCPU — stateless APIs, CI builds, batch compute.
  - **Memory Optimized (`R` / `E`):** ~8:1 GB RAM per vCPU — databases, Redis, JVM heaps, in-memory analytics.
- **Burstable Trap (`T3` / `B-series`):** Sustained CPU drains credits (`CPUCreditBalance`), causing hard throttling (or surprise overage bills in Unlimited mode).
- **Noisy Neighbor Signal:** High **`%st` (CPU steal time)** in `top`/`vmstat` means the hypervisor is starving your VM of physical CPU cycles.

---

### 2.4 CPU L1 / L2 / L3 Cache Architecture
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Technical Deepak — L1 L2 L3 CPU Cache Architecture](https://www.youtube.com/watch?v=I2E0VW3uG78)
- **Hierarchy (Fastest/Smallest → Slowest/Largest):**
  ```text
  CPU Registers  ->  L1 Cache (per core, split L1i/L1d, ~32–64 KB, ~1 ns)
                 ->  L2 Cache (per core, ~256 KB–1 MB, ~3–10 ns)
                 ->  L3 Cache (shared across cores on socket, MBs, ~10–25 ns)
                 ->  Main RAM (DRAM, GBs–TBs, ~60–100+ ns)
                 ->  NVMe / SSD / HDD (μs to ms)
  ```
- **Why It Matters:**
  - **Spatial & temporal locality:** CPU fetches memory in **cache lines** (typically 64 bytes). Data accessed sequentially or reused frequently stays hot in L1/L2/L3.
  - **Cache miss penalty:** An L3 miss forces the CPU to wait **hundreds of cycles** fetching from RAM.
  - **Cloud/Container Impact:** High context switching (too many runnable threads vs cores) or multi-tenant L3 thrashing reduces hit rate and raises p99 latency.

---

### 2.5 ECC Server Memory
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Techquickie — ECC Memory As Fast As Possible](https://www.youtube.com/watch?v=ldhQ0a9-oKs)
- **What It Solves:** Cosmic rays, alpha particles, and electrical noise occasionally flip bits in DRAM. On massive server fleets running 24/7, silent flips corrupt databases, caches, or kernel memory.
- **How It Works:** Adds extra parity/check bits (e.g., 72-bit wide bus vs 64-bit non-ECC) implementing **SECDED** (*Single Error Correction, Double Error Detection*):
  - **Single-bit flip:** Automatically corrected on the fly (logged as corrected error / CE).
  - **Double-bit flip:** Detected and halted cleanly to prevent silent data corruption (machine check exception / kernel panic).
- **Important Nuance:** **On-die ECC** built into standard DDR5 chips is not full end-to-end **channel/side-band ECC** used in enterprise servers.

---

### 2.6 Linux Swap & OOM Killer
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Kernel Kafe — Swap & OOM Killer: Why Linux Kills Processes](https://www.youtube.com/watch?v=BEsZ7eHZMFE)
- **Memory Pressure Flow:**
  ```text
  App allocates RAM
    -> Kernel reclaims clean page cache / buffers first
    -> Still short? Pushes anonymous pages to Swap (if enabled)
         -> Heavy si/so paging = SWAP THRASHING (disk IOPS maxed, SSH freezes!)
    -> RAM + Swap exhausted (or cgroup memory limit hit in Docker/K8s)
         -> OOM Killer scores processes (oom_score + oom_score_adj)
         -> Sends SIGKILL (9) to highest-scoring victim (exit code 137!)
  ```
- **Key Controls & Signals:**
  - `free -h`: Check **`available`**, not just `free` (`available` accounts for reclaimable page cache).
  - `vm.swappiness` (default `60` on many distros): Lower values (e.g., `1–10`) tell Linux to prefer keeping app memory in RAM over swapping early, while still keeping a safety valve for sudden spikes.
  - `oom_score_adj` (`-1000` disables OOM killing for critical daemons like `sshd`; `+1000` makes a process first to die).
  - **Containers/K8s:** Exceeding a container's cgroup memory limit triggers a **cgroup OOM kill (`OOMKilled`, exit code `137`)** even when the host node still has free RAM.
  - **Spot thrashing:** Sustained non-zero `si` (swap-in) and `so` (swap-out) columns in `vmstat 1`.

---

### 2.7 NUMA Performance for Docker & Kubernetes
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Krish Dinesh — NUMA Performance for Docker & Kubernetes](https://www.youtube.com/watch?v=OXDjFqi6haQ)
- **Mental Model:**
  ```text
  [ Socket 0: Cores 0..15 ] <-> [ Local RAM Node 0 ]   (fast: local access)
              ↕   interconnect (UPI / Infinity Fabric — extra latency!)
  [ Socket 1: Cores 16..31 ] <-> [ Local RAM Node 1 ]  (slower from Socket 0)
  ```
- **Why It Matters:** Multi-socket servers (and large cloud VMs / bare-metal K8s nodes) split RAM into NUMA nodes attached to each CPU socket. Cross-socket ("remote") memory access adds latency and saturates the interconnect.
- **Docker / Kubernetes Controls:**
  - **Docker:** Pin containers to specific CPUs and memory nodes with `--cpuset-cpus` and `--cpuset-mems`.
  - **Kubernetes:** For latency-critical **Guaranteed QoS** pods (`requests == limits`, integer CPUs), enable:
    - Kubelet **CPU Manager** (`--cpu-manager-policy=static`) for exclusive CPU pinning.
    - Kubelet **Topology Manager** (`single-numa-node` / `best-effort` / `restricted`) so CPU, memory, and PCIe/SR-IOV devices align on the same NUMA node.

---

### 2.8 UEFI vs Legacy BIOS & GPT vs MBR
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Chris Titus Tech — UEFI vs Legacy BIOS & GPT vs MBR](https://www.youtube.com/watch?v=4Byg1MReCKI)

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
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [TechSpot — Real-World Performance: NVMe vs SATA vs HDD](https://www.youtube.com/watch?v=S4zdft1HDbY)

| Media | Interface / Bus | Typical Latency | Seq Throughput | Strengths / Best Fit |
|-------|-----------------|-----------------|----------------|----------------------|
| **HDD** | SATA / SAS (spinning platters) | **~5–10 ms** | ~100–250 MB/s | Cheap cold storage, sequential backups/archives |
| **SATA SSD** | SATA III (AHCI, 1 queue / 32 cmds) | **~0.1–0.5 ms** | ~500–550 MB/s | OS disks, general workloads, legacy bays |
| **NVMe SSD** | PCIe (64K queues / 64K cmds each) | **~0.02–0.1 ms** | ~3,500–7,000+ MB/s | Prod DBs, WAL logs, high-concurrency random I/O |

- **Real-World Takeaway:** For everyday app loading/boot, SATA SSD already feels massive compared to HDD; where **NVMe crushes SATA** is high **parallel random I/O, queue depth, and p99 tail latency** (databases, message queues, container image pulls/builds).
- **Cloud Ephemeral Trap:** Local NVMe **instance store** volumes are physically attached to the host — **stop/start or host failure wipes all data**, so replicate at the app/DB layer or use durable EBS / Azure Managed Disks for state.

---

### 2.10 IOPS, Throughput & Latency (Cloud Storage)
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [John Savill — IOPS, Throughput & Latency Explained](https://www.youtube.com/watch?v=HovW_gov6Qc)
- **Core Formula:** `Throughput (MB/s) = IOPS × Block Size`
  - **IOPS** = I/O operations per second (matters for small random DB reads/writes, e.g., 4 KB–16 KB).
  - **Throughput** = MB/s moved sequentially (matters for backups, log shipping, video/analytics).
  - **Latency** = time for a single I/O request to complete (ms/μs); spikes when **queue depth** exceeds disk capacity or throttles.
- **Cloud Disk Bridge:**
  - **AWS EBS:** `gp3` decouples IOPS & throughput from disk size (3,000 IOPS & 125 MB/s baseline free, unlike legacy `gp2`'s 3 IOPS/GB burst-credit trap); `io2` for mission-critical sub-ms/high-durability DBs.
  - **Azure Managed Disks:** Disk size sets tier limits (`Premium SSD`, `Standard SSD`, `Ultra Disk`); watch credit-based bursting and VM-level uncached IOPS/throughput caps!

### 2.11 RAID 0, 1, 5, 6 & 10
- **Status:** ✅ Completed (`2026-12-30`)
- **Resource:** [Gagan Singh — RAID 0, 1, 5, 6 & 10 Explained](https://www.youtube.com/watch?v=auM38-4pMDo)
- **Quick Comparison:**
  - **RAID 0 (Striping):** 100% usable · **0 fault tolerance** · fastest read/write (any single disk failure loses everything).
  - **RAID 1 (Mirroring):** 50% usable · survives **1 disk loss** per pair · great for OS/boot volumes.
  - **RAID 5 (Striping + 1 Parity):** `(N-1)/N` usable · min 3 disks · survives 1 disk · **4× write penalty** (slow random writes + risky large-disk rebuild).
  - **RAID 6 (Striping + 2 Parity):** `(N-2)/N` usable · min 4 disks · survives 2 disks · **6× write penalty** (good for read-heavy archives).
  - **RAID 10 (Stripe of Mirrors):** 50% usable · min 4 disks · fast read/write, fast rebuild · **gold standard for production OLTP databases**.
- **Golden Rule:** **RAID is NOT a backup** — it protects against disk failure, not accidental `DROP TABLE`, ransomware, or region outage!

---

## 4. Core Diagnostic Commands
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
numactl --hardware   # if numactl package is installed
```

---

## 5. Security, HA & Cost Notes
- **Least-privilege / Hardware security:** Enable **Secure Boot** (UEFI+GPT) and TPM/HSM-backed key storage where required; keep ECC memory for production hosts to avoid silent corruption.
- **Failure mode & recovery:** Ephemeral NVMe instance stores lose data on stop/start or host failure — always back persistent state with replication or durable block storage (EBS / Managed Disks).
- **Billing trap / Cost optimization:**
  - Use **AWS Graviton (ARM)** for 1:1 vCPU-to-core performance/dollar.
  - Use **Optimize CPUs** when software licenses charge per active core/vCPU.
  - Monitor `CPUCreditBalance` on burstable `T3`/`B-series` VMs so Unlimited mode doesn't surprise you on the bill.

---

## 6. Production Gotchas & Interview Traps
- **1 vCPU ≠ 1 physical core on x86:** Usually 1 hyperthread (half a core); ARM/Graviton vCPUs map 1:1 to physical cores.
- **Disabling swap blindly:** Without tuning `vm.swappiness`, Linux hits the OOM Killer faster under brief memory spikes.
- **Container `OOMKilled` (exit code 137) ≠ node out of RAM:** It usually means the container hit its own cgroup memory limit.
- **High `%st` (CPU steal):** Not your app's fault — the hypervisor/noisy neighbor is starving your VM.
- **Using MBR on >2 TB volumes:** MBR hard-caps usable disk capacity at 2 TB (and 4 primary partitions); always use GPT.

---

## 7. `D+1` Recall Questions (Answer Without Looking!)
1. On AWS, what is the difference between a vCPU on `m6i.xlarge` (x86) and `m7g.xlarge` (Graviton), and when would you use **Optimize CPUs**?
2. Why does a single-bit DRAM flip behave differently on ECC vs non-ECC server RAM, and what happens on a double-bit flip?
3. Trace what the Linux kernel does from the moment RAM gets tight until a process receives exit code `137` — and how does `vmstat` reveal swap thrashing?
4. When does **NUMA** hurt Docker/Kubernetes latency, and what kubelet policies fix it?
5. Give 3 reasons modern servers/cloud images use **UEFI + GPT** instead of **Legacy BIOS + MBR**.
6. What makes **NVMe** dramatically outperform **SATA SSD** under database workloads even when single-file load times look close?
