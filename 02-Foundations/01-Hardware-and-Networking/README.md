# W01 — Hardware & Networking Progress Log

> **Phase 1 · Week W01 (`Dec 28, 2026 – Jan 03, 2027`)** · **Last Updated:** `2026-12-30`

## Hardware & RAID Resource Tracker (11 / 11 Completed ✅)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ✅ Done | Full Course · 63 Videos *(watch 11)* | `1h 51m 47s` | [Professor Messer — CompTIA A+ 220-1201 Training Course](https://www.youtube.com/playlist?list=PLG49S3nxzAnnes8ZGI-OBlKEukHCX46N8) | 2026-12-30 |
| 2 | ✅ Done | CPU · Hyper-Threading | `4:47` | [Techquickie — What is Hyper-Threading Technology?](https://www.youtube.com/watch?v=wnS50lJicXc) | 2026-12-30 |
| 3 | ✅ Done | Cloud · vCPU & EC2 Sizing | `13:27` | [knowledgeindia — AWS Optimize vCPUs & Hyper-Threading](https://www.youtube.com/watch?v=Ap-P6eyvOlM) | 2026-12-30 |
| 4 | ✅ Done | CPU · L1/L2/L3 Cache | `5:38` | [Technical Deepak — L1 L2 L3 CPU Cache Architecture](https://www.youtube.com/watch?v=I2E0VW3uG78) | 2026-12-30 |
| 5 | ✅ Done | RAM · ECC Server Memory | `4:58` | [Techquickie — ECC Memory As Fast As Possible](https://www.youtube.com/watch?v=ldhQ0a9-oKs) | 2026-12-30 |
| 6 | ✅ Done | RAM · Swap & OOM Killer | `8:09` | [Kernel Kafe — Swap & OOM Killer: Why Linux Kills Processes](https://www.youtube.com/watch?v=BEsZ7eHZMFE) | 2026-12-30 |
| 7 | ✅ Done | Cloud · NUMA in K8s/Docker | `10:11` | [Krish Dinesh — NUMA Performance for Docker & Kubernetes](https://www.youtube.com/watch?v=OXDjFqi6haQ) | 2026-12-30 |
| 8 | ✅ Done | Boot · MBR vs GPT Disks | `13:18` | [Chris Titus Tech — UEFI vs Legacy BIOS & GPT vs MBR](https://www.youtube.com/watch?v=4Byg1MReCKI) | 2026-12-30 |
| 9 | ✅ Done | Storage · HDD vs SATA vs NVMe | `6:53` | [TechSpot — Real-World Performance: NVMe vs SATA vs HDD](https://www.youtube.com/watch?v=S4zdft1HDbY) | 2026-12-30 |
| 10 | ✅ Done | Cloud · IOPS/Throughput/Latency | `13:07` | [John Savill — IOPS, Throughput & Latency Explained](https://www.youtube.com/watch?v=HovW_gov6Qc) | 2026-12-30 |
| 11 | ✅ Done | RAID · 0, 1, 5, 6 & 10 | `4:19` | [Gagan Singh — RAID 0, 1, 5, 6 & 10 Explained](https://www.youtube.com/watch?v=auM38-4pMDo) | 2026-12-30 |

> **Verified Watch Time:** **3h 16m 34s** total (**3h 16m 34s** done · **`0m` remaining! ✅**) — `2h 11m` at 1.5× speed.

### Professor Messer A+ 220-1201 Watch List (11 of 63 Targeted)
- Watch only: `#31–32` (3.3 Memory), `#33–34` (3.4 Storage & RAID), `#39–42` (3.5 BIOS, HSM/TPM, CPU), `#54–55` (4.1 Virtualization), `#59` (5.2 Storage Troubleshooting).
- Skipped 52 non-cloud/server videos (laptops, mobile, displays, cables, printers, power/cooling/mobo form factors).

## Study Notes
- [hardware-notes.md](hardware-notes.md) — Full **10-Point Gold-Standard SRE Field Manual & Visual Guide** (all 11 topics + NIC offloading `TSO/GSO/RSS`, 4 dark-mode `.svg`/`.png` diagrams, 2 incident playbooks & 7 model 5-YOE interview answers).

## Hardware & Day-0 Full Mastery Scorecard (Synced from `progress.json` · `2026-12-30`)
| Pillar | Done / Total | Status | Remaining (Zero-Skip Carry-Forward) |
|--------|--------------|--------|-------------------------------------|
| **🎥 Hardware Videos** | **11 / 11** | ✅ Complete | — |
| **📝 Visual SRE Notes** | **10 / 10 gates** | ✅ Complete | — |
| **🎤 Senior 5-YOE Q&A Bank** | **10 / 22** | 🔵 In Progress | `#11–#22` (`NIC offloading`, `%st`, `T3/B-series`, `thrashing`, `IOPS math`, `queue depth`, `SMT off`, `SMART`, `R/E vs C/F`, `hot-plug`, `cache miss`, `gp2 vs gp3`) |
| **🐧 Day-0 WSL2 Setup** | **4 / 6** | 🔵 In Progress | `0.5` (lab folder + Git + `ed25519` SSH), `0.6` (verify PID 1 `systemd` + CLI tools) |
| **🛠️ Hardware Local Labs** | **2 / 4** | 🔵 In Progress | `1.1` (CPU/Cache/NUMA/RAM inspect), `1.2` (`fio` 4KB random vs 1MB sequential) |
| **📅 Daily Pillars (`2026-12-30`)** | **3 / 3** | ✅ Complete | Lab ✅ · Revision ✅ · English ✅ *(task `t2`: start Networking & CIDR carries forward!)* |

### Day-0 & Hardware Lab Step Status
| Step | Status | Title |
|------|--------|-------|
| `0.1` | ✅ Done | Install WSL2 + Ubuntu 24.04 & verify version 2 |
| `0.2` | ✅ Done | Enable `systemd` inside WSL2 Ubuntu (`/etc/wsl.conf`) |
| `0.3` | ✅ Done | Restart WSL2 so `systemd` boots as PID 1 |
| `0.4` | ✅ Done | Install all Phase 1 CLI tools in one shot |
| `0.5` | ⬜ Pending | Create `~/devops-labs/phase1`, configure Git & generate `ed25519` SSH key |
| `0.6` | ⬜ Pending | Verify PID 1 is `systemd` & every Phase 1 tool prints `OK` |
| `1.1` | ⬜ Pending | Inspect CPU cores, hyperthreads, L1–L3 cache, NUMA & RAM |
| `1.2` | ⬜ Pending | Benchmark random 4KB IOPS vs sequential 1MB throughput (`fio`) |
| `1.3` | ✅ Done | Safe loop-file RAID 1 mirror test (`mdadm`) |
| `1.6` | ✅ Done | Clean up W01 `fio` & RAID loop files |

## Next Up in W01
1. Finish remaining **Hardware Q&As (`#11–#22`)**, **Day-0 (`0.5–0.6`)**, and **Hardware Labs (`1.1–1.2`)** — nothing skipped!
2. Start **Networking & CIDR Subnetting** (18 videos in [course-resources-guide.md](../../01-Roadmap/course-resources-guide.md)) — apply the exact same [notes-template.md](../../01-Roadmap/notes-template.md) 10-point standard (`networking-notes.md` + `images/`).
