# 🧱 02 — Foundations, Web & SCM (Phase 1: W01–W03 · Phase 7: W23–W24)

> **Cert-First Dates:** Fast Foundations **`Mon Dec 28, 2026 – Sun Jan 17, 2027` (`W01–W03` · 60h)** · Nginx, Linux/Bash Polish, GitLab CI & Maven **`Mon May 31 – Sun Jun 13, 2027` (`W23–W24` · 40h)**

## Day-0 Pre-Flight Checklist (Dec 26–27, 2026)
- [ ] WSL2 (Ubuntu) + VS Code + SSH key pair (`ed25519`) configured
- [ ] CLI tools verified: `git`, `docker`, `kubectl`, `terraform`, `ansible`, `python3`, `mvn`, `java`, `aws`, `az`, `helm`, `trivy`
- [ ] GitHub + GitLab accounts ready with SSH auth & MFA enabled
- [ ] Calendar locked: **Mon–Fri 08:00–10:00 AM** + **Sat & Sun 08:00–10:00 AM & 08:00–11:00 PM** (`20 hrs/wk`)

## Module Subfolders (Create notes as you progress!)
- `01-Hardware-and-Networking/` — **W01** ([Progress Log · 11/11 ✅](01-Hardware-and-Networking/README.md) · [Hardware & RAID Notes](01-Hardware-and-Networking/hardware-notes.md)) · CPU/RAM/NVMe/RAID/BIOS + OSI/CIDR/TCP/DNS/TLS
- `02-Linux/` — **W02–W03** (21 modules / 70+ commands + disk/inode/logrotate/systemd labs) · polish in **W23**
- `03-Git-and-GitHub/` — **W03** (9 modules + branching/rebase/cherry-pick/rulesets)
- `04-Nginx/` — **W23** (Reverse proxy, TLS, rate limiting, `X-Forwarded-For`, zero-downtime reload)
- `05-GitLab-and-Maven/` — **W24** (12 GitLab mods + Runner + `.gitlab-ci.yml` · 6 Maven mods + `pom.xml` + `.m2`)

> **Exit Gates:** `W01`: Paper CIDR Split Drill · `W03`: Linux/Bash/Git fast-track ready for **Azure (`W04`)** · `W24` (`Sun Jun 13, 2027`): ≥80% Mock #1 + Java Maven app built & tested via `.gitlab-ci.yml`!

## 🎥 Free Direct YouTube Courses (100% Validated · Watch Only What You Need!)
| Subject | Direct Free YouTube Pick | Watch / Skip Guide |
|---------|--------------------------|--------------------|
| **Hardware & RAID (`W01`)** | [Professor Messer — A+ 220-1201](https://www.youtube.com/playlist?list=PLG49S3nxzAnnes8ZGI-OBlKEukHCX46N8) · [11 Topic Videos](../detail.html?topic=hardware) | Watch ONLY **11 of 63** vids (`1h 52m` + `1h 25m` focused = **`3h 17m`** total) — skip printers/laptops/mobile/cables (saves `8h 19m`) |
| **Networking & CIDR (`W01`)** | [Professor Messer — Network+ N10-009](https://www.youtube.com/playlist?list=PLG49S3nxzAnl_tQe3kvnmeMid0mjF8Le8) · [NetworkChuck Subnetting](https://www.youtube.com/playlist?list=PLIhvC56v63IKrRHh3gvZZBAGvsvOhwrRF) · [18 Topic Videos](../detail.html?topic=networking) | Watch ONLY **24 of 87** vids (`4h 52m`; `6h 09m` zero-overlap w/ 5 unique vids) — OSI, ports, CIDR, NAT, VLAN, DHCP, DNS, NTP, VPN, CLI |
| **Linux 70+ Cmds (`W02–W03, W23`)** | [Learn Linux TV — Crash Course](https://www.youtube.com/playlist?list=PLT98CRl2KxKHKd_tH3ssq0HPrThx2hESW) · [freeCodeCamp Intro (6h)](https://www.youtube.com/watch?v=sWbUDq4S6Y8) · [22 Topic Videos](../detail.html?topic=linux) | Skip desktop spins, Flatpak, Arch/AUR/pacman & `fortune`/`cal` |
| **Nginx Reverse Proxy (`W23`)** | [Hussein Nasser — NGINX Crash Course](https://www.youtube.com/watch?v=hcw-NjOh8r0) · [JasCloudTech — Reverse Proxy/LB/TLS](https://www.youtube.com/watch?v=uFf-y7p9-Ok) | Focus on `upstream`, `proxy_pass`, TLS, rate limits & zero-downtime reload |
| **Git & GitHub (`W03`)** | [freeCodeCamp — Git & GitHub Playlist](https://www.youtube.com/playlist?list=PLWKjhJtqVAbkFiqHnNaxpOPhh9tSWMXIF) · [Learn Git Branching](https://learngitbranching.js.org/) | Focus on rebase, revert vs reset, stash, reflog & branch rulesets |
| **GitLab CI/CD (`W24`)** | [TechWorld with Nana — GitLab CI/CD Crash Course](https://www.youtube.com/watch?v=qP8kir2GUgo) · [Artifacts vs Cache](https://www.youtube.com/watch?v=U6Soxa0dWTQ) | Runners, `.gitlab-ci.yml`, DAG, Terraform HTTP state |
| **Maven (`W24`)** | [Maven Crash Course](https://www.youtube.com/watch?v=Xatr8AZLOsE) · [Multi-Module & Parent POM](https://www.youtube.com/watch?v=cA-y_iJAiOQ) | Lifecycle, `pom.xml`, SNAPSHOT vs RELEASE, `.m2` caching |

Full 35-topic YouTube watch/skip guide: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)
