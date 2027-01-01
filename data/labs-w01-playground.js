window.W01_PLAYGROUND = {
  "version": "1.0",
  "week": "W01",
  "title": "W01 Enterprise SRE Playground — Hardware, Storage IOPS & Networking",
  "subtitle": "Challenge-first incident labs with live WSL2 auto-grading (Desktop), JS simulator & visual labs (Web/Android), 3-tier hints, hidden solutions & enterprise architecture briefs.",
  "challenges": [
    {
      "id": "w1_1",
      "code": "INC-101",
      "difficulty": "Core",
      "estMinutes": 8,
      "topic": "hardware",
      "title": "Node Over-Provisioned? Audit vCPUs, Cache & Linux Memory",
      "ticketSeverity": "SEV-3 · FINOPS",
      "scenario": "Finance flagged production host app-01 because 'free' memory looks tiny (<10%). They want to double the EC2/Azure VM size immediately (+$1,400/mo). Before approving spend, audit the host's real physical cores vs hyperthreads, inspect L1-L3 cache/NUMA topology, verify 'available' RAM vs 'buff/cache', and confirm zero swap thrashing.",
      "mission": [
        "Inspect CPU sockets, physical cores, threads-per-core, and cache sizes using lscpu.",
        "Compare 'free' vs 'buff/cache' vs 'available' memory using free -h.",
        "Sample live CPU queue (r), swap in/out (si/so), and I/O wait (wa) via vmstat 1 3.",
        "Save your live snapshot to /tmp/pg-w01/w1_1-audit.txt (at least CPU, Mem, and disk ROTA lines) so the grader can verify."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/w1_1-audit.txt && echo 'READY: Inspect live host CPU/RAM/swap and save snapshot to /tmp/pg-w01/w1_1-audit.txt'",
      "resetCmd": "rm -f /tmp/pg-w01/w1_1-audit.txt && echo 'RESET: Removed /tmp/pg-w01/w1_1-audit.txt'",
      "starterCmd": "lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'\nfree -h\nvmstat 1 3\nlsblk -d -o NAME,ROTA,SIZE,MODEL",
      "hints": [
        "Concept nudge: Linux intentionally fills unused RAM with disk page cache ('buff/cache') and instantly drops it when apps ask for RAM. The REAL free-memory metric is 'available', not 'free'.",
        "Tool nudge: Redirect the combined output of lscpu, free -h, vmstat 1 3, and lsblk -d -o NAME,ROTA,SIZE,MODEL into /tmp/pg-w01/w1_1-audit.txt using a { ...; } > file block.",
        "Template: { lscpu | grep -E 'CPU\\(s\\)|Thread|Core|Socket'; free -h; vmstat 1 3; lsblk -d -o NAME,ROTA,SIZE,MODEL; } > /tmp/pg-w01/w1_1-audit.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\n{\n  lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'\n  free -h\n  vmstat 1 3\n  lsblk -d -o NAME,ROTA,SIZE,MODEL\n  command -v numactl >/dev/null && numactl --hardware || true\n} | tee /tmp/pg-w01/w1_1-audit.txt",
      "flagBreakdown": [
        ["lscpu | grep -E ...", "Filters CPU topology with extended regex (-E): sockets, cores, threads (vCPUs), cache, and NUMA nodes."],
        ["free -h", "Human-readable memory table (-h). Always read 'available' (reclaimable cache included), never just 'free'."],
        ["vmstat 1 3", "Samples every 1s for 3 rows. Ignore row 1 (boot average). Watch r (run queue), si/so (swap), wa (I/O wait)."],
        ["lsblk -d -o NAME,ROTA,SIZE,MODEL", "Whole block devices only (-d). ROTA=0 means SSD/NVMe; ROTA=1 means spinning HDD."],
        ["tee /tmp/pg-w01/w1_1-audit.txt", "Writes output both to your terminal AND saves a copy for the auto-grader."]
      ],
      "checks": [
        {
          "label": "Audit file /tmp/pg-w01/w1_1-audit.txt exists & is non-empty",
          "cmd": "test -s /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": ["lscpu", "free", "vmstat"]
        },
        {
          "label": "Contains CPU topology (CPU(s) / Core / Thread)",
          "cmd": "grep -qE 'CPU\\(s\\)|Core|Thread' /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": ["lscpu"]
        },
        {
          "label": "Contains memory breakdown ('available' & 'Mem:')",
          "cmd": "grep -qi 'available' /tmp/pg-w01/w1_1-audit.txt && grep -q 'Mem:' /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": ["free"]
        },
        {
          "label": "Contains disk rotation check (ROTA column)",
          "cmd": "grep -q 'ROTA' /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": ["lsblk"]
        }
      ],
      "concept": {
        "architecture": "App Process -> Virtual RAM -> [Active Heap/RSS] + [Linux Page Cache (buff/cache)]\nAvailable RAM ≈ Free + Reclaimable Page Cache + SReclaimable Slab\nCPU Sizing: Total vCPUs = Sockets × Physical Cores × Threads/Core (SMT=2)",
        "underTheHood": "On x86 cloud VMs, 1 vCPU equals 1 Hyper-Thread sharing execution units and L1/L2 caches with its sibling thread on the same physical core. When Linux reads disk files, unused RAM becomes Page Cache — slashing read latency from milliseconds to nanoseconds. The OOM killer only triggers when active anonymous memory exhausts RAM after page cache is reclaimed (plus swap, if enabled).",
        "multiCloud": "AWS EC2 c7i/m7i: 1 vCPU = 1 Intel HT (except bare metal & Graviton c7g where 1 vCPU = 1 full core!). Azure D-series v5: same HT rule; check ACU and NUMA pinning for SAP/SQL. OpenShift/K8s: CPU requests map to cgroups shares; CPU limits enforce CFS throttling — avoid overly tight limits on latency-sensitive APIs!",
        "secCostTraps": "FinOps Trap: Right-sizing alarms based on 'MemFree' waste 30-50% of cloud RAM spend. Always alert on MemAvailable < 15% or PSI memory pressure (some/full avg60). Disable swap on Kubernetes worker nodes unless NodeSwap is explicitly configured, or pods stall silently instead of failing fast.",
        "interviewPitch": "\"When checking if a Linux node is truly memory-starved, I never trust the 'free' column from free -h because Linux intentionally uses idle RAM for reclaimable page cache. I inspect 'available', check vmstat rows 2 onward for sustained si/so swap activity and I/O wait, and verify vCPU sizing via lscpu since 2 cloud vCPUs usually share 1 physical core via SMT.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w1_2",
      "code": "INC-102",
      "difficulty": "SRE",
      "estMinutes": 12,
      "topic": "hardware",
      "title": "DB Stalling With Low MB/s! Prove IOPS vs Throughput",
      "ticketSeverity": "SEV-2 · DATABASE",
      "scenario": "Checkout Postgres latency spiked to 85 ms, yet monitoring shows disk throughput is only ~32 MB/s on a volume rated for 1,000 MB/s! Management thinks 'disk isn't the bottleneck.' Run real fio benchmarks comparing random 4KB reads (DB pattern) vs sequential 1MB reads (backup pattern) and prove Throughput = IOPS × Block Size.",
      "mission": [
        "Run a 5-second direct random 4KB read benchmark inside /tmp/lab-w01/test.bin and save summary to /tmp/pg-w01/rand4k.txt.",
        "Run a 5-second direct sequential 1MB read benchmark on the same file and save summary to /tmp/pg-w01/seq1m.txt.",
        "Use the interactive IOPS × Block Size simulator (Web) or inspect both fio summaries to verify IOPS vs BW (MB/s)."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w01 /tmp/pg-w01 && rm -f /tmp/pg-w01/rand4k.txt /tmp/pg-w01/seq1m.txt && echo 'READY: Run fio rand4k and seq1m tests into /tmp/pg-w01/'",
      "resetCmd": "rm -f /tmp/lab-w01/test.bin /tmp/pg-w01/rand4k.txt /tmp/pg-w01/seq1m.txt && echo 'RESET: Cleaned fio test artifacts'",
      "starterCmd": "fio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting",
      "hints": [
        "Concept nudge: Random 4KB I/O hits the IOPS ceiling long before MB/s looks high (e.g., 3,000 IOPS × 4 KB = only 12 MB/s!).",
        "Tool nudge: Bypass Linux RAM cache with --direct=1 so you measure real disk speed, not memory speed. Run both --bs=4k --rw=randread and --bs=1M --rw=read.",
        "Template: fio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w01 /tmp/pg-w01\nfio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt\nfio --name=seq1m --filename=/tmp/lab-w01/test.bin --size=64M --bs=1M --rw=read --ioengine=libaio --direct=1 --iodepth=4 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/seq1m.txt",
      "flagBreakdown": [
        ["--bs=4k vs --bs=1M", "Block size per I/O op. DB pages are 4-16 KB (IOPS-bound); backups & Kafka are 256 KB-1 MB (throughput-bound)."],
        ["--rw=randread vs read", "Random scattered lookups vs contiguous sequential streaming."],
        ["--ioengine=libaio", "Linux native asynchronous I/O engine allowing multiple requests in flight simultaneously."],
        ["--direct=1", "Sets O_DIRECT to bypass Linux page cache so you measure storage hardware, not RAM!"],
        ["--iodepth=16", "Keeps 16 parallel I/O requests queued (higher queue depth boosts IOPS but increases tail latency p99)."],
        ["--time_based --runtime=5", "Runs cleanly for 5s even if the 64 MB file finishes faster."]
      ],
      "checks": [
        {
          "label": "rand4k summary saved with IOPS & BW metrics",
          "cmd": "grep -qi 'IOPS=' /tmp/pg-w01/rand4k.txt && grep -qi 'BW=' /tmp/pg-w01/rand4k.txt",
          "simMatch": ["rand4k", "bs=4k"]
        },
        {
          "label": "seq1m summary saved with IOPS & BW metrics",
          "cmd": "grep -qi 'IOPS=' /tmp/pg-w01/seq1m.txt && grep -qi 'BW=' /tmp/pg-w01/seq1m.txt",
          "simMatch": ["seq1m", "bs=1m"]
        },
        {
          "label": "Direct I/O latency line (clat) captured in rand4k",
          "cmd": "grep -q 'clat' /tmp/pg-w01/rand4k.txt",
          "simMatch": ["direct=1", "rand4k"]
        }
      ],
      "concept": {
        "architecture": "Throughput (MB/s) = IOPS × Block Size (MB)\nExample AWS gp3 (default 3,000 IOPS, 125 MB/s):\n• 4 KB DB reads  -> 3,000 × 0.004 MB = 12 MB/s (STALLED at 3,000 IOPS!)\n• 1 MB Backup    -> 125   × 1.000 MB = 125 MB/s (STALLED at 125 MB/s!)",
        "underTheHood": "Every storage volume enforces two independent ceilings: operations/sec (IOPS) and bytes/sec (bandwidth). As queue depth rises, NVMe queues run in parallel boosting IOPS until controller saturation — after which Little's Law (L = λ × W) forces wait latency straight up! Always benchmark with O_DIRECT (--direct=1) so RAM cache doesn't fake 10 GB/s.",
        "multiCloud": "AWS EBS gp3: baseline 3,000 IOPS + 125 MB/s free; scale IOPS & throughput independently (up to 16,000 IOPS / 1,000 MB/s). Use io2 Block Express only for sub-ms HA DBs! Azure Managed Disks: Premium SSD v2 lets you decouple IOPS/throughput like gp3 (older Premium SSD P10/P30 ties IOPS to disk size — forcing fake over-provisioning!). OpenShift ODF/OCS: Ceph OSD NVMe IOPS governs etcd fsync (<10 ms p99 mandatory!).",
        "secCostTraps": "Billing Trap: Migrating gp2 -> gp3 saves ~20% instantly and avoids paying for 1 TB disk just to get 3,000 IOPS. Security: enable KMS/CMK encryption at rest by default on EBS/Managed Disks (zero measurable IOPS penalty on modern Nitro/Hyper-V hosts!).",
        "interviewPitch": "\"Throughput equals IOPS times block size. A Postgres database issuing random 4 KB or 8 KB reads hits the volume's IOPS ceiling — say 3,000 IOPS on default gp3, which is only 12 to 24 MB/s — while monitoring shows low bandwidth. I prove it with fio using --direct=1 to bypass page cache, check p99 clat latency, and either tune queries/indexes or independently raise provisioned IOPS on gp3 or Azure Premium SSD v2.\""
      },
      "simWidget": "iops"
    },
    {
      "id": "w1_3",
      "code": "INC-103",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "hardware",
      "title": "Mirror Degraded! Safe RAID 1 Loop Array & /proc/mdstat Audit",
      "ticketSeverity": "SEV-2 · STORAGE",
      "scenario": "A bare-metal DB host reports a failing NVMe mirror. Build a safe 2×64 MB sparse-file RAID 1 array (/dev/md127) using Linux loop devices (zero risk to your real disk!) and verify healthy [UU] status in /proc/mdstat. (If your WSL2 kernel omits md_mod, capture the diagnostic check gracefully!)",
      "mission": [
        "Create two 64 MB sparse image files (d1.img, d2.img) inside /tmp/lab-w01/raid/.",
        "Attach them to loop devices with losetup --show -f and inspect /proc/mdstat.",
        "Create /dev/md127 (--level=1 --raid-devices=2 --force) if WSL2 kernel supports mdadm, then save /proc/mdstat status to /tmp/pg-w01/raid-check.txt."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01 && truncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img && echo 'READY: Sparse d1.img and d2.img created (64 MB each). Check kernel md support!'",
      "resetCmd": "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true; for lp in $(losetup -j /tmp/lab-w01/raid/d1.img 2>/dev/null | cut -d: -f1) $(losetup -j /tmp/lab-w01/raid/d2.img 2>/dev/null | cut -d: -f1); do [ -n \"$lp\" ] && sudo losetup -d \"$lp\"; done; rm -rf /tmp/lab-w01/raid /tmp/pg-w01/raid-check.txt; echo 'RESET: RAID lab cleaned'",
      "starterCmd": "cat /proc/mdstat\nls -lh /tmp/lab-w01/raid/",
      "hints": [
        "Concept nudge: RAID 1 mirrors identical writes to 2 disks -> 50% usable capacity, 2× read opportunity, 1× write penalty, survives 1 disk failure. [UU] = healthy, [U_] = degraded!",
        "Tool nudge: Attach sparse files with losetup --show -f. Remember on WSL2 default kernels, md_mod is sometimes disabled — checking /proc/mdstat confirms if md is loaded.",
        "Template: L1=$(sudo losetup --show -f /tmp/lab-w01/raid/d1.img); L2=$(sudo losetup --show -f /tmp/lab-w01/raid/d2.img); sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01\ntruncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img\nif grep -q 'Personalities' /proc/mdstat 2>/dev/null; then\n  L1=$(sudo losetup --show -f /tmp/lab-w01/raid/d1.img)\n  L2=$(sudo losetup --show -f /tmp/lab-w01/raid/d2.img)\n  sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force\n  cat /proc/mdstat | tee /tmp/pg-w01/raid-check.txt\nelse\n  echo 'WSL2_NO_MD_MODULE: Kernel omits mdadm personalities; read /proc/mdstat [UU] vs [U_] theory.' | tee /tmp/pg-w01/raid-check.txt\nfi",
      "flagBreakdown": [
        ["truncate -s 64M", "Creates sparse 64 MB disk images instantaneously using near-zero real disk space."],
        ["losetup --show -f <file>", "Finds first free loop device (-f), binds image file, prints /dev/loopN (--show)."],
        ["mdadm --create /dev/md127 --level=1 --raid-devices=2", "Builds software RAID 1 mirror across 2 block devices."],
        ["/proc/mdstat", "Live kernel view: [UU] = both disks Up; [U_] = 1 disk failed (degraded — replace immediately!)."]
      ],
      "checks": [
        {
          "label": "Sparse disk images d1.img & d2.img exist in /tmp/lab-w01/raid/",
          "cmd": "test -f /tmp/lab-w01/raid/d1.img && test -f /tmp/lab-w01/raid/d2.img",
          "simMatch": ["truncate", "d1.img"]
        },
        {
          "label": "RAID status captured in /tmp/pg-w01/raid-check.txt ([UU] or WSL2 note)",
          "cmd": "test -s /tmp/pg-w01/raid-check.txt && grep -qE 'raid1|\\[U|WSL2_NO_MD_MODULE' /tmp/pg-w01/raid-check.txt",
          "simMatch": ["mdstat", "mdadm"]
        }
      ],
      "concept": {
        "architecture": "RAID 0 (Stripe): 100% cap · 0 fault tol · Write pen 1×\nRAID 1 (Mirror):  50% cap · 1 disk tol  · Write pen 2×\nRAID 5 (1 Par):  N-1 cap  · 1 disk tol  · Write pen 4× (read-modify-write!)\nRAID 6 (2 Par):  N-2 cap  · 2 disk tol  · Write pen 6×\nRAID 10 (1+0):    50% cap · 1/mirror    · Write pen 2× (Best DB choice!)",
        "underTheHood": "RAID 5 suffers the '4× write penalty' on small random DB writes: read old data + read old parity + write new data + write new parity. Plus during multi-TB rebuilds, an unrecoverable read error (URE) on another disk destroys the entire array! RAID 10 avoids parity math and rebuilds fast.",
        "multiCloud": "In AWS/Azure, cloud EBS & Managed Disks already replicate blocks synchronously across multiple storage racks inside 1 AZ (you rarely run mdadm for durability). Exception: ephemeral NVMe instance store (i3/c7id, Lsv3) where you stripe RAID 0 ONLY for cache/temp or RAID 10 with DB replication! Never treat RAID as a backup — it replicates accidental DROP TABLE instantly.",
        "secCostTraps": "SRE Trap: RAID is HA (availability), NOT DR/backup! Always pair with point-in-time snapshots + cross-region backups. If using bare-metal Linux mdadm, always monitor /proc/mdstat and alert on any '_' character.",
        "interviewPitch": "\"For write-heavy OLTP databases on bare metal I pick RAID 10 over RAID 5 because RAID 5 incurs a 4× read-modify-write parity penalty and risks a second-disk URE during multi-terabyte rebuilds. I verify live health in /proc/mdstat where [UU] means healthy and [U_] means degraded — and I always remind teams that RAID gives hardware availability, never backups against accidental deletes.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w1_4",
      "code": "INC-104",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "networking",
      "title": "Multi-AZ Subnet Collision & AWS/Azure 5-Reserved-IP Starvation",
      "ticketSeverity": "SEV-2 · NETWORK",
      "scenario": "EKS/AKS pod scaling failed with InsufficientFreeAddressesInSubnet in 10.10.12.0/28, and a teammate proposed 10.10.6.0/24 inside a VPC that already allocated 10.10.4.0/22! Use ipcalc + Python ipaddress to audit the 2-AZ layout (2 public /24, 2 app /22, 2 DB /24, 1 NAT/transit /28) and mathematically prove ZERO overlaps + exact cloud-usable IPs.",
      "mission": [
        "Use ipcalc on 10.10.0.0/24, 10.10.4.0/22, and 10.10.12.0/28 to inspect network, broadcast, and mask.",
        "Write & run a Python script /tmp/pg-w01/check_cidr.py using stdlib ipaddress that checks all 7 subnets for overlap and prints cloud_usable = total - 5.",
        "Verify the script prints ZERO_OVERLAP (and try adding 10.10.6.0/24 mentally or in the visual CIDR splitter to watch it turn RED!)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/check_cidr.py && echo 'READY: Build /tmp/pg-w01/check_cidr.py verifying zero overlap across the 7 subnets.'",
      "resetCmd": "rm -f /tmp/pg-w01/check_cidr.py && echo 'RESET: Removed /tmp/pg-w01/check_cidr.py'",
      "starterCmd": "ipcalc 10.10.0.0/24\nipcalc 10.10.4.0/22\nipcalc 10.10.12.0/28",
      "hints": [
        "Concept nudge: Total IPs = 2^(32 - prefix). On-prem loses 2 IPs (network + broadcast). AWS VPC & Azure VNet ALWAYS lose 5 IPs (network, router, DNS, future use, broadcast)!",
        "Tool nudge: Python's ipaddress.ip_network(cidr) gives .num_addresses, .network_address, .broadcast_address, and n1.overlaps(n2)!",
        "Template: Loop pairs (i, j) checking nets[i].overlaps(nets[j]); if zero overlaps print('ZERO_OVERLAP')."
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\nipcalc 10.10.0.0/24\nipcalc 10.10.4.0/22\nipcalc 10.10.12.0/28\ncat >/tmp/pg-w01/check_cidr.py <<'PY'\nimport ipaddress\ncidrs = [\"10.10.0.0/24\",\"10.10.1.0/24\",\"10.10.4.0/22\",\"10.10.8.0/22\",\"10.10.2.0/24\",\"10.10.3.0/24\",\"10.10.12.0/28\"]\nnets = [ipaddress.ip_network(c) for c in cidrs]\nfor n in nets:\n    print(f\"{str(n):15} total={n.num_addresses:<5} cloud_usable={n.num_addresses-5:<5} range={n.network_address} - {n.broadcast_address}\")\noverlaps = [(str(nets[i]), str(nets[j])) for i in range(len(nets)) for j in range(i+1, len(nets)) if nets[i].overlaps(nets[j])]\nif overlaps:\n    print(\"OVERLAP_FOUND:\", overlaps)\n    raise SystemExit(1)\nprint(\"ZERO_OVERLAP\")\nPY\npython3 /tmp/pg-w01/check_cidr.py",
      "flagBreakdown": [
        ["ipcalc 10.10.4.0/22", "Shows binary mask (255.255.252.0), range 10.10.4.0-10.10.7.255 (1,024 total IPs)."],
        ["ipaddress.ip_network(c)", "Validates strict CIDR bit-boundary alignment and gives exact range metadata."],
        ["num_addresses - 5", "Exact AWS VPC & Azure VNet reserved-IP deduction (/28=11 usable, /24=251 usable, /22=1,019 usable)."],
        ["n1.overlaps(n2)", "Mathematically detects ANY partial or complete subnet collision before terraform apply!"]
      ],
      "checks": [
        {
          "label": "Script /tmp/pg-w01/check_cidr.py exists",
          "cmd": "test -s /tmp/pg-w01/check_cidr.py",
          "simMatch": ["check_cidr", "ipcalc"]
        },
        {
          "label": "Script executes cleanly (exit 0) and prints ZERO_OVERLAP",
          "cmd": "python3 /tmp/pg-w01/check_cidr.py | grep -q 'ZERO_OVERLAP'",
          "simMatch": ["ZERO_OVERLAP", "ipaddress"]
        },
        {
          "label": "Outputs exact AWS/Azure usable IP count for /22 (1019) & /28 (11)",
          "cmd": "python3 /tmp/pg-w01/check_cidr.py | grep -q '1019' && python3 /tmp/pg-w01/check_cidr.py | grep -q '11'",
          "simMatch": ["1019", "10.10.12.0/28"]
        }
      ],
      "concept": {
        "architecture": "10.10.0.0/16 (65,536 IPs)\n├── Public  AZ-a: 10.10.0.0/24  (251 usable)  [ALB / NAT GW]\n├── Public  AZ-b: 10.10.1.0/24  (251 usable)\n├── DB      AZ-a: 10.10.2.0/24  (251 usable)  [Private RDS]\n├── DB      AZ-b: 10.10.3.0/24  (251 usable)\n├── App/K8s AZ-a: 10.10.4.0/22 (1019 usable)  [10.10.4.0 – 10.10.7.255]\n├── App/K8s AZ-b: 10.10.8.0/22 (1019 usable)  [10.10.8.0 – 10.10.11.255]\n└── Transit/GW:   10.10.12.0/28  (11 usable)  [Smallest AWS subnet]",
        "underTheHood": "A /22 steals 2 bits from the 3rd octet (block size = 4: .0, .4, .8, .12...). That means 10.10.4.0/22 swallows .4, .5, .6, AND .7 — so 10.10.6.0/24 collides dead-center inside it! AWS reserves .0 (net), .1 (VPC router), .2 (DNS), .3 (future), and broadcast. Azure reserves .0, .1 (gateway), .2 & .3 (DNS mapping), and broadcast.",
        "multiCloud": "AWS VPC: minimum /28, max /16; secondary CIDRs possible but NEVER overlap across VPC Peering / Transit Gateway! Azure VNet: same 5-IP rule; AKS Azure CNI burns 1 VNet IP per pod (use /20 or /21!). OpenShift: default pod clusterNetwork is 10.128.0.0/14 + serviceNetwork 172.30.0.0/16 — check against corp LAN first!",
        "secCostTraps": "Outage Trap: Overlapping CIDRs kill hybrid VPN / Direct Connect / ExpressRoute / VPC Peering months later — forcing painful re-IP migrations. Never use 10.0.0.0/16 or 192.168.0.0/16 defaults in production; assign a documented IPAM scheme!",
        "interviewPitch": "\"In AWS and Azure every subnet loses 5 reserved IPs — not 2 — so a /28 leaves only 11 usable addresses and a /24 leaves 251. For EKS/AKS app tiers I allocate /22 or larger blocks aligned cleanly on block-size boundaries (4 in the 3rd octet for /22), and I validate zero overlaps programmatically in Python or Terraform before applying — because overlapping CIDRs block future VPC peering, Transit Gateway, and hybrid VPN links.\""
      },
      "simWidget": "cidr"
    },
    {
      "id": "w1_5",
      "code": "INC-105",
      "difficulty": "5-YOE Trap",
      "estMinutes": 15,
      "topic": "networking",
      "title": "Checkout API Timing Out! 5-Layer DNS, Route, NAT, HTTP & TLS Triage",
      "ticketSeverity": "SEV-1 · OUTAGE",
      "scenario": "Users report intermittent timeouts calling upstream endpoint https://github.com. Before blaming code, isolate every OSI layer in under 60 seconds: L3 IP/default gateway & NAT (ip route), L4 listening ports (ss -tulpn), L7 DNS recursion (dig +trace), HTTP headers/status (curl -v & -w), and TLS 1.3 handshake + cert verification (openssl s_client).",
      "mission": [
        "Inspect eth0 IP + default NAT gateway with: ip -br a && ip route show.",
        "Inspect listening TCP/UDP sockets with: ss -tulpn.",
        "Compare dig +short vs dig +trace github.com (note Root -> .com TLD -> Auth NS!).",
        "Run curl -v -sS -o /dev/null and curl -w timings + openssl s_client -tls1_3, saving the timing+TLS summary to /tmp/pg-w01/net-probe.txt."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/net-probe.txt && echo 'READY: Probe L3 route, L4 sockets, DNS +trace, curl -w timings & TLS 1.3 into /tmp/pg-w01/net-probe.txt'",
      "resetCmd": "rm -f /tmp/pg-w01/net-probe.txt && echo 'RESET: Removed /tmp/pg-w01/net-probe.txt'",
      "starterCmd": "ip -br a && ip route show\nss -tulpn\ndig +short github.com A\ncurl -v -sS -o /dev/null https://github.com 2>&1 | head -n 30",
      "hints": [
        "Concept nudge: Read curl -w timestamps cumulatively from 0.000s! If dns is slow -> DNS/CoreDNS issue. If tcp is slow -> firewall/routing/SYN drop. If tls is slow -> CPU/handshake/MTU. If ttfb is slow -> app/DB behind the LB!",
        "Tool nudge: Always pass -servername github.com (SNI) to openssl s_client or multi-tenant CDNs return the wrong cert or handshake failure. Redirect </dev/null so openssl exits cleanly.",
        "Template: { ip route show | head -n 3; curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s http=%{http_code}\\n' https://github.com; openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Cipher|Verify return code'; } | tee /tmp/pg-w01/net-probe.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\nip -br a && ip route show\nss -tulpn\ndig +short github.com A\ndig +trace github.com\ncurl -v -sS -o /dev/null https://github.com 2>&1 | head -n 35\n{\n  ip route show | grep '^default' || true\n  curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s http=%{http_code}\\n' https://github.com\n  openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Cipher|Verify return code'\n} | tee /tmp/pg-w01/net-probe.txt",
      "flagBreakdown": [
        ["ip -br a && ip route show", "Compact interface IPs + kernel routing table ('default via X.X.X.X dev eth0' = your WSL2/cloud NAT gateway)."],
        ["ss -tulpn", "TCP (-t), UDP (-u), Listening (-l), Process (-p), Numeric (-n). Replaces deprecated netstat."],
        ["dig +trace github.com", "Walks live DNS hierarchy: Root (.) -> TLD (.com) -> Authoritative NS -> A record."],
        ["curl -v -sS -o /dev/null", "Shows raw TCP connect, TLS negotiation, request '>' & response '< HTTP/2 200' headers (stderr merged via 2>&1)."],
        ["curl -w 'dns=... tcp=... tls=... ttfb=...'", "Pinpoints EXACT millisecond bottleneck stage across DNS, TCP 3-way handshake, TLS, and backend TTFB."],
        ["openssl s_client -servername ... -tls1_3", "Sends SNI hostname, tests TLS 1.3 cipher + cert chain ('Verify return code: 0 (ok)')."]
      ],
      "checks": [
        {
          "label": "Probe file contains default route ('default via')",
          "cmd": "grep -q 'default via' /tmp/pg-w01/net-probe.txt",
          "simMatch": ["ip route"]
        },
        {
          "label": "curl -w captured dns/tcp/tls/ttfb timings & http=200",
          "cmd": "grep -q 'dns=' /tmp/pg-w01/net-probe.txt && grep -q 'http=200' /tmp/pg-w01/net-probe.txt",
          "simMatch": ["curl"]
        },
        {
          "label": "TLS 1.3 handshake verified (Protocol : TLSv1.3 & return code 0)",
          "cmd": "grep -q 'TLSv1.3' /tmp/pg-w01/net-probe.txt && grep -q 'Verify return code: 0' /tmp/pg-w01/net-probe.txt",
          "simMatch": ["openssl", "TLSv1.3"]
        }
      ],
      "concept": {
        "architecture": "Client -> [1. DNS] -> [2. TCP SYN/ACK] -> [3. TLS 1.3 (1-RTT)] -> [4. HTTP Request] -> [5. TTFB] -> [6. Body]\nWSL2 eth0 (172.x.x.x) == Private Cloud Subnet -> default via GW == NAT Gateway -> Internet",
        "underTheHood": "curl -w timings are CUMULATIVE from 0.000s: TCP time = (time_connect - time_namelookup). TLS 1.3 cuts handshake latency from 2-RTT (TLS 1.2) to 1-RTT — huge win on mobile/cross-region calls! Remember Connection Refused (RST) = port closed or service stopped; Timeout (no reply) = firewall/Security Group/NSG/route dropping packets silently!",
        "multiCloud": "AWS: check Route Table 0.0.0.0/0 -> NAT GW, Security Groups (stateful) AND NACLs (stateless — need ephemeral ports 1024-65535!). Azure: NSG rules + UDR (0.0.0.0/0) + Azure DNS 168.63.129.16. K8s/OpenShift: debug slow DNS (ndots:5 causing 5× lookup storms in CoreDNS!) and verify Service Endpoints + NetworkPolicies.",
        "secCostTraps": "FinOps Trap: Heavy NAT Gateway cross-AZ data processing ($0.045/GB!) — add FREE S3/DynamoDB Gateway Endpoints! Security: enforce TLS 1.2+/1.3 only, never bypass cert errors with curl -k in prod scripts, and automate cert renewal (ACM / cert-manager).",
        "interviewPitch": "\"I isolate network timeouts bottom-up in under a minute: ip route confirms default gateway/NAT reachability, ss -tulpn checks if the daemon is actually listening, dig +trace separates resolver caching from authoritative DNS failures, curl -w splits exact cumulative latency across DNS, TCP, TLS, and TTFB, and openssl s_client -servername verifies SNI and cert chain with TLS 1.3. Refused means RST from a closed port; timeout means a silent firewall, NACL, or route drop.\""
      },
      "simWidget": "waterfall"
    },
    {
      "id": "w1_6",
      "code": "OPS-106",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "hardware",
      "title": "Post-Incident Cleanup Audit (Zero Orphaned Loops or Temp Files)",
      "ticketSeverity": "OPS · HYGIENE",
      "scenario": "Every senior SRE leaves production (and their sandbox!) spotless after debugging. Stop /dev/md127 if created, detach every loop device attached to /tmp/lab-w01, and remove all W01 scratch folders (/tmp/lab-w01 and /tmp/pg-w01) so zero disk blocks or kernel handles leak.",
      "mission": [
        "Stop /dev/md127 if active (safe no-op if skipped).",
        "Detach any loop device backed by /tmp/lab-w01 using losetup -d.",
        "Delete /tmp/lab-w01 and verify zero /tmp/lab-w01 entries remain in losetup -a."
      ],
      "setupCmd": "echo 'AUDIT READY: Run cleanup commands, then click Verify My Fix to confirm zero leaks!'",
      "resetCmd": "echo 'Nothing to reset for cleanup lab.'",
      "starterCmd": "losetup -a\nls -la /tmp/lab-w01 /tmp/pg-w01 2>/dev/null || echo 'Already clean!'",
      "hints": [
        "Concept nudge: Tear down storage layers in reverse order: RAID array -> loop device -> backing image file!",
        "Tool nudge: Use losetup -j <file> to locate the exact /dev/loopN path before running sudo losetup -d \"$lp\".",
        "Template: [ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true; for lp in $(losetup -a | awk -F: '/\\/tmp\\/lab-w01/{print $1}'); do sudo losetup -d \"$lp\"; done; rm -rf /tmp/lab-w01 /tmp/pg-w01"
      ],
      "solutionCmd": "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nfor lp in $(sudo losetup -j /tmp/lab-w01/raid/d1.img 2>/dev/null | cut -d: -f1) $(sudo losetup -j /tmp/lab-w01/raid/d2.img 2>/dev/null | cut -d: -f1); do\n  [ -n \"$lp\" ] && sudo losetup -d \"$lp\"\ndone\nrm -rf /tmp/lab-w01 /tmp/pg-w01\nlosetup -a",
      "flagBreakdown": [
        ["[ -e /dev/md127 ] && ... || true", "Idempotent guard — stops RAID only if it exists; never aborts if skipped."],
        ["losetup -j <imgfile>", "Finds loop devices attached (-j) to that specific backing file."],
        ["losetup -d \"$lp\"", "Detaches (-d) loop device cleanly from kernel before removing backing image."],
        ["rm -rf /tmp/lab-w01 /tmp/pg-w01", "Removes all disposable W01 lab and auto-grader scratch artifacts."]
      ],
      "checks": [
        {
          "label": "No /tmp/lab-w01 directory remains",
          "cmd": "test ! -e /tmp/lab-w01",
          "simMatch": ["rm -rf", "lab-w01"]
        },
        {
          "label": "No /tmp/lab-w01 loop devices remain attached",
          "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-w01')",
          "simMatch": ["losetup"]
        },
        {
          "label": "/dev/md127 is stopped / absent",
          "cmd": "test ! -e /dev/md127",
          "simMatch": ["mdadm --stop", "rm -rf"]
        }
      ],
      "concept": {
        "architecture": "Create order: File -> Loop -> RAID/LVM -> FS -> Mount\nTeardown order: Unmount -> Stop RAID/LV/VG -> Detach Loop -> Delete File",
        "underTheHood": "Deleting a file while a loop device or process still holds an open reference leaves the kernel inode allocated (exact same leak mechanism as W03's deleted-but-open log incident!). Always detach cleanly first.",
        "multiCloud": "Same habit prevents orphan cloud spend: unattached EBS volumes, idle Elastic IPs ($3.60/mo each!), leftover Load Balancers, and un-deleted EKS snapshots quietly burn hundreds of dollars/month!",
        "secCostTraps": "FinOps Habit: Tag all temp cloud labs with env=sandbox + ttl=24h and run automated weekly sweeps (AWS Config / Azure Policy / cloud-nuke).",
        "interviewPitch": "\"I treat cleanup as part of every lab and incident — reversing resource dependencies cleanly (unmount, stop RAID/LVM, detach loop, delete file) so no kernel descriptors stay locked. In AWS/Azure I enforce the exact same lifecycle with tagging policies and automated cleanup for unattached volumes, snapshots, and idle Elastic IPs.\""
      },
      "simWidget": "none"
    }
  ]
};
