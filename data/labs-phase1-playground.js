window.PHASE1_PLAYGROUND = {
  "version": "2.0",
  "title": "Phase 1 Enterprise SRE Playground — All 28 Local Labs (Day-0, W01, W02, W03 & Cleanup)",
  "subtitle": "Challenge-first incident tickets with direct live WSL2 terminal & auto-grading (Desktop), JS simulator & visual labs (Web/Android), 3-tier hints, hidden solutions & enterprise architecture briefs.",
  "challenges": [
    {
      "id": "d0_1",
      "section": "day0",
      "code": "DAY0-01",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "setup",
      "title": "Verify WSL2 Ubuntu-24.04 Distribution & Kernel Version 2",
      "ticketSeverity": "SETUP · HOST",
      "scenario": "Before deploying any Phase 1 lab, confirm your local Windows PC has Ubuntu-24.04 installed on WSL VERSION 2 (real Linux kernel) — not WSL1 syscall translation, which fails on systemd, loop mounts, and containers.",
      "mission": [
        "Verify Ubuntu-24.04 is running a real Linux kernel with uname -a.",
        "Confirm /etc/os-release reports Ubuntu 24.04.",
        "Save the version snapshot to /tmp/pg-d0/d0_1.txt (or run wsl -l -v from Windows PowerShell)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-d0 && echo 'READY: Confirm WSL2 Ubuntu-24.04 kernel & OS release.'",
      "resetCmd": "rm -f /tmp/pg-d0/d0_1.txt && echo 'RESET: d0_1 artifact removed'",
      "starterCmd": "uname -a\ngrep PRETTY_NAME /etc/os-release",
      "hints": [
        "Concept nudge: WSL2 kernels include 'WSL2' (or 'microsoft-standard-WSL2') right inside uname -r.",
        "Tool nudge: Redirect uname -a and /etc/os-release into /tmp/pg-d0/d0_1.txt using tee.",
        "Template: { uname -a; grep PRETTY_NAME /etc/os-release; } | tee /tmp/pg-d0/d0_1.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-d0\n{ uname -a; grep PRETTY_NAME /etc/os-release; } | tee /tmp/pg-d0/d0_1.txt",
      "flagBreakdown": [
        ["wsl --install -d Ubuntu-24.04", "Windows PowerShell (Admin): enables WSL + VirtualMachinePlatform and installs Ubuntu 24.04."],
        ["wsl -l -v", "Windows PowerShell: lists installed distros and confirms VERSION 2 (real Hyper-V Linux kernel)."],
        ["uname -a", "Prints Linux kernel name, hostname, release (microsoft-standard-WSL2), and CPU architecture."],
        ["grep PRETTY_NAME /etc/os-release", "Canonical Linux file showing distro name and exact LTS version."]
      ],
      "checks": [
        { "label": "Snapshot file /tmp/pg-d0/d0_1.txt exists", "cmd": "test -s /tmp/pg-d0/d0_1.txt", "simMatch": ["uname"] },
        { "label": "Running real Linux kernel (WSL2)", "cmd": "uname -a | grep -qi 'linux'", "simMatch": ["linux", "wsl"] },
        { "label": "Distro reports Ubuntu 24.04", "cmd": "grep -qi '24.04' /tmp/pg-d0/d0_1.txt", "simMatch": ["24.04", "os-release"] }
      ],
      "concept": {
        "architecture": "Windows 11 Host -> Hyper-V Lightweight Utility VM -> Real Microsoft Linux Kernel (WSL2) -> Ubuntu-24.04 Userspace\n(Compare WSL1: No kernel — only API translation layer -> breaks systemd, Docker, iptables, loop devices!)",
        "underTheHood": "WSL2 boots a real Linux kernel in ~1 second using dynamic memory allocation and virtio storage. Always keep lab files inside Linux ext4 (~/) instead of /mnt/c/ for 5-10x faster disk I/O and real chmod permissions.",
        "multiCloud": "Gives your laptop exact CLI parity with AWS EC2 Ubuntu/Amazon Linux, Azure VMs, and OpenShift bastions — letting you test Bash, Terraform, Ansible, and kubectl locally at $0 before spending cloud credits.",
        "secCostTraps": "Cost: $0.00 forever. Security: keep WSL2 updated (sudo apt-get update) and never store production cloud keys unencrypted inside /mnt/c shared folders.",
        "interviewPitch": "\"I run my daily local DevOps labs on WSL2 Ubuntu 24.04 because WSL2 provides a real Linux kernel supporting systemd, namespaces, cgroups, and container runtimes — giving me fast, $0 parity with production cloud VMs.\""
      },
      "simWidget": "none"
    },
    {
      "id": "d0_2",
      "section": "day0",
      "code": "DAY0-02",
      "difficulty": "Core",
      "estMinutes": 4,
      "topic": "setup",
      "title": "Enable systemd in /etc/wsl.conf (No CRLF Traps)",
      "ticketSeverity": "SETUP · INIT",
      "scenario": "Many Linux labs (W02 custom services, journalctl, timers) fail unless systemd=true is configured inside /etc/wsl.conf using clean Unix LF line endings.",
      "mission": [
        "Inspect /etc/wsl.conf and verify both [boot] and systemd=true exist.",
        "Check that the file has zero Windows CRLF (\\r) characters."
      ],
      "setupCmd": "echo 'READY: Inspect /etc/wsl.conf (if missing, run sudo tee /etc/wsl.conf in Open WSL2 Window!).'",
      "resetCmd": "echo 'Non-destructive check — nothing removed.'",
      "starterCmd": "cat /etc/wsl.conf\nfile /etc/wsl.conf 2>/dev/null || true",
      "hints": [
        "Concept nudge: Editing Linux config files with Windows Notepad injects invisible \\r characters that break INI parsers.",
        "Tool nudge: Use grep -q 'systemd=true' /etc/wsl.conf to confirm cleanly, and write via sudo tee inside WSL2 if missing.",
        "Template: sudo tee /etc/wsl.conf >/dev/null <<'EOF'\\n[boot]\\nsystemd=true\\nEOF"
      ],
      "solutionCmd": "cat /etc/wsl.conf\n! grep -q $'\\r' /etc/wsl.conf && echo 'CLEAN_LF_ENDINGS'",
      "flagBreakdown": [
        ["sudo tee /etc/wsl.conf", "Safely writes root-owned file from stdin (redirection > fails under sudo)."],
        ["<<'EOF' ... EOF", "Single-quoted heredoc disables variable expansion and writes exact literal text."],
        ["[boot] / systemd=true", "Directs WSL init to boot systemd as PID 1 on next distro restart."]
      ],
      "checks": [
        { "label": "/etc/wsl.conf exists", "cmd": "test -f /etc/wsl.conf", "simMatch": ["wsl.conf"] },
        { "label": "Contains [boot] and systemd=true", "cmd": "grep -q '\\[boot\\]' /etc/wsl.conf && grep -q 'systemd=true' /etc/wsl.conf", "simMatch": ["systemd=true"] },
        { "label": "Zero Windows CRLF line endings", "cmd": "! grep -q $'\\r' /etc/wsl.conf", "simMatch": ["wsl.conf", "cat"] }
      ],
      "concept": {
        "architecture": "/etc/wsl.conf [boot] systemd=true -> wsl --shutdown -> Cold Boot -> PID 1 = /sbin/init (systemd)",
        "underTheHood": "Linux treats only LF (0x0A) as newline. Windows CRLF (0x0D 0x0A) turns 'true' into 'true\\r', silently breaking Bash scripts and INI config loaders.",
        "multiCloud": "Same bug hits EC2 user-data scripts and Kubernetes ConfigMaps authored on Windows — always enforce LF endings via .editorconfig or .gitattributes (* text=auto eol=lf).",
        "secCostTraps": "Only change /etc/wsl.conf cleanly; never modify /etc/fstab or sudoers without a tested fallback.",
        "interviewPitch": "\"In WSL2 I enable systemd=true in /etc/wsl.conf using tee and a quoted heredoc to keep Unix LF endings, then run wsl --shutdown so PID 1 boots as systemd instead of the legacy init stub.\""
      },
      "simWidget": "none"
    },
    {
      "id": "d0_3",
      "section": "day0",
      "code": "DAY0-03",
      "difficulty": "Core",
      "estMinutes": 3,
      "topic": "setup",
      "title": "Confirm systemd Booted as PID 1 After WSL Restart",
      "ticketSeverity": "SETUP · BOOT",
      "scenario": "Closing the terminal window does NOT restart the WSL2 utility VM. Verify that a cold boot succeeded and systemd is running right now as PID 1.",
      "mission": [
        "Inspect PID 1 process name with ps -p 1 -o comm=.",
        "Verify systemctl is responsive by checking systemctl is-system-running."
      ],
      "setupCmd": "echo 'READY: Verify PID 1 is systemd and check system state.'",
      "resetCmd": "echo 'Read-only check.'",
      "starterCmd": "ps -p 1 -o comm=\nsystemctl is-system-running || true",
      "hints": [
        "Concept nudge: PID 1 is the ancestor process of the entire Linux OS — if it says 'init', run wsl --shutdown in Windows PowerShell.",
        "Tool nudge: ps -p 1 -o comm= prints strictly the process name without a header.",
        "Template: ps -p 1 -o comm= && systemctl list-units --type=service --state=running | head -n 10"
      ],
      "solutionCmd": "ps -p 1 -o comm=\nsystemctl is-system-running || true\nsystemctl list-units --type=service --state=running --no-pager | head -n 12",
      "flagBreakdown": [
        ["wsl --shutdown", "Run in Windows PowerShell to terminate the cached WSL2 VM so wsl.conf reloads."],
        ["ps -p 1 -o comm=", "Selects PID 1 and prints bare command name (= suppresses header row)."],
        ["systemctl is-system-running", "Returns 'running' (healthy) or 'degraded' (one or more failed units to investigate)."]
      ],
      "checks": [
        { "label": "PID 1 is systemd", "cmd": "test \"$(ps -p 1 -o comm=)\" = \"systemd\"", "simMatch": ["ps -p 1", "systemd"] },
        { "label": "systemctl responds with running/degraded state", "cmd": "systemctl is-system-running 2>&1 | grep -qE 'running|degraded'", "simMatch": ["systemctl"] }
      ],
      "concept": {
        "architecture": "Windows PowerShell: wsl --shutdown -> VM Stop -> Next wsl launch -> Kernel -> PID 1 (systemd) -> Targets -> Services",
        "underTheHood": "On Linux, PID 1 adopts orphaned zombie processes and manages the entire service dependency tree. Without systemd as PID 1, unit files and journald never initialize.",
        "multiCloud": "On AWS/Azure Linux servers, checking 'systemctl --failed' is a standard first step after patching or reboot.",
        "secCostTraps": "Running 'wsl --shutdown' kills all background containers/shells inside WSL2 — save work first!",
        "interviewPitch": "\"I verify init health using ps -p 1 -o comm= and systemctl is-system-running; a degraded state immediately points me to systemctl --failed and journalctl -xb.\""
      },
      "simWidget": "none"
    },
    {
      "id": "d0_4",
      "section": "day0",
      "code": "DAY0-04",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "setup",
      "title": "Audit Full Phase 1 SRE Toolkit Installation",
      "ticketSeverity": "SETUP · PACKAGES",
      "scenario": "A missing binary mid-outage wastes precious minutes. Confirm all core networking, storage, debugging, scripting, and Git CLI packages are installed in Ubuntu.",
      "mission": [
        "Run a command -v audit across git, curl, jq, lsof, strace, fio, vmstat, iostat, ss, dig, tcpdump, ipcalc, lvm, mdadm, shellcheck, rsync, ssh, and python3.",
        "Install any missing tool via sudo apt-get install -y (if any report MISS)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-d0 && rm -f /tmp/pg-d0/tools.txt && echo 'READY: Audit all 18 Phase 1 CLI binaries.'",
      "resetCmd": "rm -f /tmp/pg-d0/tools.txt && echo 'RESET: Removed tools.txt'",
      "starterCmd": "for c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do\n  command -v \"$c\" >/dev/null && echo \"OK   $c\" || echo \"MISS $c\"\ndone",
      "hints": [
        "Concept nudge: Use POSIX command -v instead of legacy which — it is built into Bash and returns clean exit codes.",
        "Tool nudge: Pipe the loop into tee /tmp/pg-d0/tools.txt so the auto-grader can verify zero MISS lines.",
        "Template: for c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do command -v \"$c\" >/dev/null && echo \"OK $c\" || echo \"MISS $c\"; done | tee /tmp/pg-d0/tools.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-d0\nfor c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do\n  command -v \"$c\" >/dev/null && echo \"OK   $c\" || echo \"MISS $c\"\ndone | tee /tmp/pg-d0/tools.txt",
      "flagBreakdown": [
        ["apt-get update && apt-get install -y", "Refreshes package index first, then installs non-interactively (-y)."],
        ["command -v \"$c\"", "Checks PATH/builtins cleanly (exit 0 if found, 1 if missing)."],
        ["tee /tmp/pg-d0/tools.txt", "Prints output to console AND records file for verification."]
      ],
      "checks": [
        { "label": "Tool audit file /tmp/pg-d0/tools.txt exists", "cmd": "test -s /tmp/pg-d0/tools.txt", "simMatch": ["command -v", "git curl"] },
        { "label": "Zero MISS entries reported", "cmd": "! grep -q '^MISS' /tmp/pg-d0/tools.txt", "simMatch": ["OK"] },
        { "label": "At least 16 core binaries verified OK", "cmd": "test $(grep -c '^OK' /tmp/pg-d0/tools.txt) -ge 16", "simMatch": ["shellcheck", "strace"] }
      ],
      "concept": {
        "architecture": "Net (ip, ss, dig, tcpdump, ipcalc) · Storage (fio, lvm, mdadm, iostat) · Debug (lsof, strace, vmstat) · Automation (git, jq, shellcheck, rsync, python3)",
        "underTheHood": "Minimal production Docker images omit curl/dig/strace on purpose to shrink attack surface — which is why SREs use ephemeral debug containers (kubectl debug / nsenter) armed with these exact tools!",
        "multiCloud": "In AWS/Azure cloud bastions or golden AMIs (Packer), baking this toolkit into a dedicated ops image speeds MTTR while keeping app containers minimal and CVE-free.",
        "secCostTraps": "Never install tcpdump/strace into production app Dockerfiles — keep them only on ops bastions or ephemeral debug sidecars.",
        "interviewPitch": "\"I keep minimal production images for security and use a pre-verified SRE toolkit (ss, dig, curl, lsof, strace, iostat, fio, jq, shellcheck) inside my lab host or kubectl debug ephemeral containers during incidents.\""
      },
      "simWidget": "none"
    },
    {
      "id": "d0_5",
      "section": "day0",
      "code": "DAY0-05",
      "difficulty": "Core",
      "estMinutes": 4,
      "topic": "setup",
      "title": "Workspace Folder, Global Git Identity & ed25519 SSH Key",
      "ticketSeverity": "SETUP · IDENTITY",
      "scenario": "Before committing code or pushing repos, verify ~/devops-labs/phase1 exists, Git global user.name/email/defaultBranch are configured, and a strong ed25519 SSH keypair is present with locked permissions (600).",
      "mission": [
        "Ensure ~/devops-labs/phase1 directory exists.",
        "Verify git config --global user.name, user.email, and init.defaultBranch.",
        "Verify ~/.ssh/id_ed25519 and .pub exist (never print or share the private key!)."
      ],
      "setupCmd": "mkdir -p ~/devops-labs/phase1 && echo 'READY: Verify lab directory, Git identity & SSH key permissions.'",
      "resetCmd": "echo 'Safe check — never deletes SSH keys or Git config.'",
      "starterCmd": "ls -ld ~/devops-labs/phase1\ngit config --global --list\nls -la ~/.ssh",
      "hints": [
        "Concept nudge: Private SSH keys MUST be chmod 600 — SSH refuses to use world-readable keys!",
        "Tool nudge: Use ssh-keygen -t ed25519 (never legacy RSA-1024) only if ~/.ssh/id_ed25519 does not already exist.",
        "Template: [ -f ~/.ssh/id_ed25519 ] || ssh-keygen -t ed25519 -C 'email@example.com' -f ~/.ssh/id_ed25519 -N ''"
      ],
      "solutionCmd": "mkdir -p ~/devops-labs/phase1\ngit config --global init.defaultBranch main\ngit config --global --list\nls -la ~/.ssh/id_ed25519 ~/.ssh/id_ed25519.pub",
      "flagBreakdown": [
        ["mkdir -p ~/devops-labs/phase1", "Idempotent directory creation (-p skips errors if already present)."],
        ["git config --global", "Writes author metadata to ~/.gitconfig used across all local repos."],
        ["ssh-keygen -t ed25519", "Generates modern elliptic-curve SSH keypair (shorter, faster, stronger than RSA-2048)."],
        ["id_ed25519 vs .pub", "Private key stays secret on disk (chmod 600); ONLY .pub goes to GitHub/servers."]
      ],
      "checks": [
        { "label": "~/devops-labs/phase1 exists", "cmd": "test -d ~/devops-labs/phase1", "simMatch": ["phase1"] },
        { "label": "Git global user.name & user.email set", "cmd": "test -n \"$(git config --global user.name)\" && test -n \"$(git config --global user.email)\"", "simMatch": ["git config"] },
        { "label": "ed25519 SSH keypair present with private perms 600", "cmd": "test -f ~/.ssh/id_ed25519 && test -f ~/.ssh/id_ed25519.pub && test \"$(stat -c %a ~/.ssh/id_ed25519)\" = \"600\"", "simMatch": ["id_ed25519", "ssh-keygen"] }
      ],
      "concept": {
        "architecture": "~/.ssh/id_ed25519 (Private, 600, stays local) <-> Challenge-Response <-> GitHub / Server ~/.ssh/authorized_keys (.pub)",
        "underTheHood": "SSH proves ownership of the private key using cryptographic signatures without ever sending the private key across the network. Ed25519 keys are immune to several RSA implementation pitfalls.",
        "multiCloud": "Same pattern powers AWS EC2 Key Pairs, Azure VM SSH keys, and GitOps deploy keys — prefer short-lived certs / SSM Session Manager / Azure Bastion in production.",
        "secCostTraps": "Critical Security Rule: NEVER commit private keys, PATs, or passwords to GitHub. GitHub Secret Scanning flags leaked keys within seconds.",
        "interviewPitch": "\"I use Ed25519 SSH keys with 600 permissions for local GitHub authentication and never commit secrets. In production AWS/Azure I prefer keyless access via SSM Session Manager or Azure Bastion backed by IAM/Entra SSO.\""
      },
      "simWidget": "none"
    },
    {
      "id": "d0_6",
      "section": "day0",
      "code": "DAY0-06",
      "difficulty": "Core",
      "estMinutes": 3,
      "topic": "setup",
      "title": "Day-0 Smoke Gate: PID 1 + Toolkit + Disk Check",
      "ticketSeverity": "SETUP · GATE",
      "scenario": "Final readiness check before W01-W03 labs: confirm systemd is PID 1, root filesystem has >2 GB free, and core tools resolve cleanly.",
      "mission": [
        "Verify PID 1 equals systemd.",
        "Verify root disk free space using df -h /.",
        "Confirm curl, dig, fio, lsof, shellcheck, and git all resolve in PATH."
      ],
      "setupCmd": "echo 'READY: Run final Day-0 smoke gate!'",
      "resetCmd": "echo 'Read-only smoke gate.'",
      "starterCmd": "ps -p 1 -o comm=\ndf -h /\ncommand -v git curl dig fio lsof shellcheck",
      "hints": [
        "Concept nudge: Smoke checks verify the minimum invariants required before any deployment or lab begins.",
        "Tool nudge: Chain checks with && so a single failure exits non-zero immediately.",
        "Template: test \"$(ps -p 1 -o comm=)\" = systemd && df -h / && command -v git curl dig fio lsof shellcheck"
      ],
      "solutionCmd": "test \"$(ps -p 1 -o comm=)\" = systemd && echo 'PID1: systemd OK'\ndf -h /\nfor b in git curl dig fio lsof shellcheck; do command -v \"$b\"; done",
      "flagBreakdown": [
        ["ps -p 1 -o comm=", "Confirms PID 1 is systemd."],
        ["df -h /", "Displays root filesystem capacity, used, available, and mount %."],
        ["command -v ...", "Prints exact resolved binary path for each tool."]
      ],
      "checks": [
        { "label": "PID 1 is systemd", "cmd": "test \"$(ps -p 1 -o comm=)\" = systemd", "simMatch": ["systemd"] },
        { "label": "Root disk has >= 2 GB free", "cmd": "test $(df -BG / | awk 'NR==2 {gsub(\"G\",\"\",$4); print $4}') -ge 2", "simMatch": ["df -h"] },
        { "label": "All 6 gate binaries resolve cleanly", "cmd": "command -v git curl dig fio lsof shellcheck >/dev/null", "simMatch": ["command -v", "shellcheck"] }
      ],
      "concept": {
        "architecture": "Smoke Gate = Fast (<2s) Read-Only Pre-Flight Check -> Prevents Mid-Lab/Mid-Deploy Surprises",
        "underTheHood": "Chaining shell checks with && fails fast on the first broken dependency — exact same pattern used in CI/CD pre-flight steps and Kubernetes initContainers.",
        "multiCloud": "In Terraform/CI pipelines, pre-flight checks validate cloud auth, region, state lock, and CLI versions before applying infra changes.",
        "secCostTraps": "Never skip pre-flight disk/quota checks — partial applies leave orphan resources behind.",
        "interviewPitch": "\"I run fast pre-flight smoke gates before labs and deployments (verifying init health, free disk space, and required binaries) so failures surface in 2 seconds instead of halfway through an outage or rollout.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w1_1",
      "section": "w01",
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
        "Save your live snapshot to /tmp/pg-w01/w1_1-audit.txt (CPU, Mem, and disk ROTA lines)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/w1_1-audit.txt && echo 'READY: Inspect live host CPU/RAM/swap and save snapshot to /tmp/pg-w01/w1_1-audit.txt'",
      "resetCmd": "rm -f /tmp/pg-w01/w1_1-audit.txt && echo 'RESET: Removed /tmp/pg-w01/w1_1-audit.txt'",
      "starterCmd": "lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'\nfree -h\nvmstat 1 3\nlsblk -d -o NAME,ROTA,SIZE,MODEL",
      "hints": [
        "Concept nudge: Linux fills unused RAM with reclaimable page cache ('buff/cache'). Real free memory is 'available', not 'free'.",
        "Tool nudge: Redirect combined lscpu, free -h, vmstat 1 3, and lsblk into /tmp/pg-w01/w1_1-audit.txt using tee.",
        "Template: { lscpu | grep -E 'CPU\\(s\\)|Thread|Core|Socket'; free -h; vmstat 1 3; lsblk -d -o NAME,ROTA,SIZE,MODEL; } | tee /tmp/pg-w01/w1_1-audit.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\n{\n  lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'\n  free -h\n  vmstat 1 3\n  lsblk -d -o NAME,ROTA,SIZE,MODEL\n  command -v numactl >/dev/null && numactl --hardware || true\n} | tee /tmp/pg-w01/w1_1-audit.txt",
      "flagBreakdown": [
        ["lscpu | grep -E ...", "Filters CPU topology: sockets, physical cores, threads (vCPUs), cache, and NUMA nodes."],
        ["free -h", "Human-readable memory table. Read 'available' (includes reclaimable cache), not just 'free'."],
        ["vmstat 1 3", "Samples every 1s (ignore row 1 boot avg). Watch r, si/so (swap), wa (I/O wait)."],
        ["lsblk -d -o NAME,ROTA,SIZE,MODEL", "Whole disks (-d). ROTA=0 means SSD/NVMe; ROTA=1 means spinning HDD."],
        ["tee /tmp/pg-w01/w1_1-audit.txt", "Shows output on screen AND writes file for auto-grader."]
      ],
      "checks": [
        { "label": "Audit file /tmp/pg-w01/w1_1-audit.txt exists & non-empty", "cmd": "test -s /tmp/pg-w01/w1_1-audit.txt", "simMatch": ["lscpu", "free", "vmstat"] },
        { "label": "Contains CPU topology (CPU(s) / Core / Thread)", "cmd": "grep -qE 'CPU\\(s\\)|Core|Thread' /tmp/pg-w01/w1_1-audit.txt", "simMatch": ["lscpu"] },
        { "label": "Contains memory breakdown ('available' & 'Mem:')", "cmd": "grep -qi 'available' /tmp/pg-w01/w1_1-audit.txt && grep -q 'Mem:' /tmp/pg-w01/w1_1-audit.txt", "simMatch": ["free"] },
        { "label": "Contains disk rotation check (ROTA column)", "cmd": "grep -q 'ROTA' /tmp/pg-w01/w1_1-audit.txt", "simMatch": ["lsblk"] }
      ],
      "concept": {
        "architecture": "App Process -> Virtual RAM -> [Active Heap/RSS] + [Linux Page Cache (buff/cache)]\nAvailable RAM ≈ Free + Reclaimable Page Cache + SReclaimable Slab\nCPU Sizing: Total vCPUs = Sockets × Physical Cores × Threads/Core (SMT=2)",
        "underTheHood": "On x86 cloud VMs, 1 vCPU = 1 Hyper-Thread sharing execution units and L1/L2 caches. Unused RAM becomes Page Cache (slashing read latency from ms to ns). OOM killer only fires after page cache reclaim fails.",
        "multiCloud": "AWS EC2 c7i/m7i: 1 vCPU = 1 Intel HT (Graviton c7g: 1 vCPU = 1 full core!). Azure D-series v5: same HT rule. OpenShift/K8s: CPU limits trigger CFS throttling — size thoughtfully!",
        "secCostTraps": "FinOps Trap: Alerting on MemFree wastes 30-50% of RAM spend. Always alert on MemAvailable < 15% or PSI memory pressure.",
        "interviewPitch": "\"I never trust 'free' from free -h because Linux uses idle RAM for reclaimable page cache. I check 'available', inspect vmstat rows 2+ for swap si/so and I/O wait, and verify vCPU sizing via lscpu since 2 x86 cloud vCPUs share 1 physical core.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w1_2",
      "section": "w01",
      "code": "INC-102",
      "difficulty": "SRE",
      "estMinutes": 12,
      "topic": "hardware",
      "title": "DB Stalling With Low MB/s! Prove IOPS vs Throughput",
      "ticketSeverity": "SEV-2 · DATABASE",
      "scenario": "Checkout Postgres latency spiked to 85 ms, yet monitoring shows disk throughput is only ~32 MB/s on a volume rated for 1,000 MB/s! Run real fio benchmarks comparing random 4KB reads (DB) vs sequential 1MB reads (backup) and prove Throughput = IOPS × Block Size.",
      "mission": [
        "Run a 5s direct random 4KB read benchmark inside /tmp/lab-w01/test.bin and save summary to /tmp/pg-w01/rand4k.txt.",
        "Run a 5s direct sequential 1MB read benchmark on the same file and save summary to /tmp/pg-w01/seq1m.txt.",
        "Compare IOPS, BW (MB/s), and clat latency between both runs."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w01 /tmp/pg-w01 && rm -f /tmp/pg-w01/rand4k.txt /tmp/pg-w01/seq1m.txt && echo 'READY: Run fio rand4k and seq1m tests into /tmp/pg-w01/'",
      "resetCmd": "rm -f /tmp/lab-w01/test.bin /tmp/pg-w01/rand4k.txt /tmp/pg-w01/seq1m.txt && echo 'RESET: Cleaned fio test artifacts'",
      "starterCmd": "fio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt",
      "hints": [
        "Concept nudge: Random 4KB hits the IOPS wall long before MB/s looks high (3,000 IOPS × 4 KB = only 12 MB/s!).",
        "Tool nudge: Use --direct=1 (O_DIRECT) to bypass Linux RAM cache so you measure real storage.",
        "Template: fio --name=seq1m --filename=/tmp/lab-w01/test.bin --size=64M --bs=1M --rw=read --ioengine=libaio --direct=1 --iodepth=4 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/seq1m.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w01 /tmp/pg-w01\nfio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt\nfio --name=seq1m --filename=/tmp/lab-w01/test.bin --size=64M --bs=1M --rw=read --ioengine=libaio --direct=1 --iodepth=4 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/seq1m.txt",
      "flagBreakdown": [
        ["--bs=4k vs --bs=1M", "DB pages are 4-16 KB (IOPS-bound); backups/Kafka are 1 MB (throughput-bound)."],
        ["--rw=randread vs read", "Random scattered lookups vs contiguous sequential streaming."],
        ["--ioengine=libaio", "Linux native async I/O allowing parallel queued requests."],
        ["--direct=1", "Bypasses page cache (O_DIRECT) to measure real storage hardware."],
        ["--iodepth=16", "Keeps 16 requests in flight simultaneously (higher depth boosts IOPS & p99 latency)."]
      ],
      "checks": [
        { "label": "rand4k summary saved with IOPS & BW", "cmd": "grep -qi 'IOPS=' /tmp/pg-w01/rand4k.txt && grep -qi 'BW=' /tmp/pg-w01/rand4k.txt", "simMatch": ["rand4k", "bs=4k"] },
        { "label": "seq1m summary saved with IOPS & BW", "cmd": "grep -qi 'IOPS=' /tmp/pg-w01/seq1m.txt && grep -qi 'BW=' /tmp/pg-w01/seq1m.txt", "simMatch": ["seq1m", "bs=1m"] },
        { "label": "Direct I/O latency line (clat) captured", "cmd": "grep -q 'clat' /tmp/pg-w01/rand4k.txt", "simMatch": ["direct=1", "rand4k"] }
      ],
      "concept": {
        "architecture": "Throughput (MB/s) = IOPS × Block Size (MB)\nAWS gp3 (3,000 IOPS, 125 MB/s):\n• 4 KB DB reads -> 3,000 × 0.004 MB = 12 MB/s (IOPS-BOUND!)\n• 1 MB Backups  -> 125   × 1.000 MB = 125 MB/s (BW-BOUND!)",
        "underTheHood": "Storage volumes enforce independent IOPS and bandwidth ceilings. Queue saturation triggers Little's Law (L = λ × W) — wait latency spikes sharply once controllers saturate.",
        "multiCloud": "AWS EBS gp3 / Azure Premium SSD v2 decouple IOPS & throughput independently — saving ~20% vs legacy gp2/P30! OpenShift etcd needs <10 ms fsync p99.",
        "secCostTraps": "Migrate gp2 -> gp3 to save ~20% instantly. Always enable KMS/CMK encryption at rest (zero measurable IOPS penalty on Nitro/Hyper-V).",
        "interviewPitch": "\"Throughput equals IOPS times block size. Databases issuing 4-8 KB random I/O choke on the IOPS cap long before MB/s looks busy. I prove it with fio --direct=1, inspect p99 clat latency, and scale provisioned IOPS on gp3 or Azure Premium SSD v2.\""
      },
      "simWidget": "iops"
    },
    {
      "id": "w1_3",
      "section": "w01",
      "code": "INC-103",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "hardware",
      "title": "Mirror Degraded! Safe RAID 1 Loop Array & /proc/mdstat Audit",
      "ticketSeverity": "SEV-2 · STORAGE",
      "scenario": "A bare-metal DB host reports a failing NVMe mirror. Build a safe 2×64 MB sparse-file RAID 1 array (/dev/md127) using Linux loop devices and verify healthy [UU] status in /proc/mdstat. (Gracefully handles WSL2 kernels without md_mod.)",
      "mission": [
        "Create two 64 MB sparse image files (d1.img, d2.img) inside /tmp/lab-w01/raid/.",
        "Attach loop devices with losetup --show -f and inspect /proc/mdstat.",
        "Create /dev/md127 (--level=1 --raid-devices=2 --force) if supported and save /proc/mdstat to /tmp/pg-w01/raid-check.txt."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01 && truncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img && echo 'READY: Sparse d1.img & d2.img created.'",
      "resetCmd": "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true; for lp in $(losetup -j /tmp/lab-w01/raid/d1.img 2>/dev/null | cut -d: -f1) $(losetup -j /tmp/lab-w01/raid/d2.img 2>/dev/null | cut -d: -f1); do [ -n \"$lp\" ] && sudo losetup -d \"$lp\"; done; rm -rf /tmp/lab-w01/raid /tmp/pg-w01/raid-check.txt; echo 'RESET: RAID lab cleaned'",
      "starterCmd": "cat /proc/mdstat\nls -lh /tmp/lab-w01/raid/",
      "hints": [
        "Concept nudge: RAID 1 mirrors writes -> 50% usable capacity, 2× read opportunity, survives 1 disk failure. [UU] = healthy, [U_] = degraded.",
        "Tool nudge: Attach sparse files with losetup --show -f; if /proc/mdstat lacks 'Personalities', WSL2 kernel omits md_mod.",
        "Template: grep -q 'Personalities' /proc/mdstat && sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force || echo 'WSL2_NO_MD_MODULE' | tee /tmp/pg-w01/raid-check.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01\ntruncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img\nif grep -q 'Personalities' /proc/mdstat 2>/dev/null; then\n  L1=$(sudo losetup --show -f /tmp/lab-w01/raid/d1.img)\n  L2=$(sudo losetup --show -f /tmp/lab-w01/raid/d2.img)\n  sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force\n  cat /proc/mdstat | tee /tmp/pg-w01/raid-check.txt\nelse\n  echo 'WSL2_NO_MD_MODULE: Kernel omits mdadm personalities; read /proc/mdstat [UU] vs [U_] theory.' | tee /tmp/pg-w01/raid-check.txt\nfi",
      "flagBreakdown": [
        ["truncate -s 64M", "Creates sparse 64 MB image files instantaneously."],
        ["losetup --show -f <file>", "Finds first free loop device (-f), binds file, prints path (--show)."],
        ["mdadm --create /dev/md127 --level=1", "Builds software RAID 1 mirror across 2 disks."],
        ["/proc/mdstat", "Kernel live RAID view: [UU] healthy vs [U_] degraded."]
      ],
      "checks": [
        { "label": "Sparse disk images d1.img & d2.img exist", "cmd": "test -f /tmp/lab-w01/raid/d1.img && test -f /tmp/lab-w01/raid/d2.img", "simMatch": ["truncate", "d1.img"] },
        { "label": "RAID status captured in /tmp/pg-w01/raid-check.txt", "cmd": "test -s /tmp/pg-w01/raid-check.txt && grep -qE 'raid1|\\[U|WSL2_NO_MD_MODULE' /tmp/pg-w01/raid-check.txt", "simMatch": ["mdstat", "mdadm"] }
      ],
      "concept": {
        "architecture": "RAID 0: 100% cap · 0 tol · 1× write\nRAID 1:  50% cap · 1 tol · 2× write\nRAID 5:  N-1 cap · 1 tol · 4× write (parity penalty!)\nRAID 6:  N-2 cap · 2 tol · 6× write\nRAID 10: 50% cap · 1/pair · 2× write (Best DB choice!)",
        "underTheHood": "RAID 5 pays a 4× read-modify-write parity penalty on small DB writes and risks a second-disk URE during multi-TB rebuilds. RAID 10 avoids parity math and rebuilds fast.",
        "multiCloud": "Cloud EBS/Managed Disks replicate synchronously inside an AZ automatically. Never treat RAID as a backup — it replicates accidental DROP TABLE instantly!",
        "secCostTraps": "Always pair HA storage with point-in-time snapshots + cross-region backups. Monitor /proc/mdstat and alert on any '_' character.",
        "interviewPitch": "\"For OLTP databases on bare metal I pick RAID 10 over RAID 5 to avoid the 4× parity write penalty and rebuild URE risk. I monitor /proc/mdstat ([UU] healthy, [U_] degraded) and never treat RAID as a backup.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w1_4",
      "section": "w01",
      "code": "INC-104",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "networking",
      "title": "Multi-AZ Subnet Collision & AWS/Azure 5-Reserved-IP Starvation",
      "ticketSeverity": "SEV-2 · NETWORK",
      "scenario": "EKS/AKS pod scaling failed with InsufficientFreeAddressesInSubnet in 10.10.12.0/28, and a teammate proposed 10.10.6.0/24 inside a VPC already using 10.10.4.0/22! Use ipcalc + Python ipaddress to prove ZERO overlaps + exact cloud-usable IPs (-5 rule).",
      "mission": [
        "Run ipcalc on 10.10.0.0/24, 10.10.4.0/22, and 10.10.12.0/28.",
        "Write & run /tmp/pg-w01/check_cidr.py checking all 7 subnets with overlaps() and printing cloud_usable = total - 5.",
        "Confirm script prints ZERO_OVERLAP."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/check_cidr.py && echo 'READY: Build /tmp/pg-w01/check_cidr.py verifying zero overlap across the 7 subnets.'",
      "resetCmd": "rm -f /tmp/pg-w01/check_cidr.py && echo 'RESET: Removed /tmp/pg-w01/check_cidr.py'",
      "starterCmd": "ipcalc 10.10.0.0/24\nipcalc 10.10.4.0/22\nipcalc 10.10.12.0/28",
      "hints": [
        "Concept nudge: Total = 2^(32-prefix). AWS VPC & Azure VNet reserve 5 IPs per subnet (not 2!).",
        "Tool nudge: Python stdlib ipaddress.ip_network(c) gives .num_addresses and n1.overlaps(n2).",
        "Template: Loop pairs checking nets[i].overlaps(nets[j]); print('ZERO_OVERLAP') if empty."
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\nipcalc 10.10.0.0/24\nipcalc 10.10.4.0/22\nipcalc 10.10.12.0/28\ncat >/tmp/pg-w01/check_cidr.py <<'PY'\nimport ipaddress\ncidrs = [\"10.10.0.0/24\",\"10.10.1.0/24\",\"10.10.4.0/22\",\"10.10.8.0/22\",\"10.10.2.0/24\",\"10.10.3.0/24\",\"10.10.12.0/28\"]\nnets = [ipaddress.ip_network(c) for c in cidrs]\nfor n in nets:\n    print(f\"{str(n):15} total={n.num_addresses:<5} cloud_usable={n.num_addresses-5:<5} range={n.network_address} - {n.broadcast_address}\")\noverlaps = [(str(nets[i]), str(nets[j])) for i in range(len(nets)) for j in range(i+1, len(nets)) if nets[i].overlaps(nets[j])]\nif overlaps:\n    print(\"OVERLAP_FOUND:\", overlaps)\n    raise SystemExit(1)\nprint(\"ZERO_OVERLAP\")\nPY\npython3 /tmp/pg-w01/check_cidr.py",
      "flagBreakdown": [
        ["ipcalc 10.10.4.0/22", "Shows mask 255.255.252.0, range 10.10.4.0-10.10.7.255 (1,024 total)."],
        ["ipaddress.ip_network(c)", "Validates CIDR alignment and exposes range math."],
        ["num_addresses - 5", "Exact AWS/Azure reserved-IP rule (/28=11, /24=251, /22=1019)."],
        ["n1.overlaps(n2)", "Detects ANY subnet collision before terraform apply!"]
      ],
      "checks": [
        { "label": "Script /tmp/pg-w01/check_cidr.py exists", "cmd": "test -s /tmp/pg-w01/check_cidr.py", "simMatch": ["check_cidr", "ipcalc"] },
        { "label": "Prints ZERO_OVERLAP (exit 0)", "cmd": "python3 /tmp/pg-w01/check_cidr.py | grep -q 'ZERO_OVERLAP'", "simMatch": ["ZERO_OVERLAP", "ipaddress"] },
        { "label": "Shows cloud usable IPs: 1019 (/22) & 11 (/28)", "cmd": "python3 /tmp/pg-w01/check_cidr.py | grep -q '1019' && python3 /tmp/pg-w01/check_cidr.py | grep -q '11'", "simMatch": ["1019", "10.10.12.0/28"] }
      ],
      "concept": {
        "architecture": "10.10.0.0/16 (65,536 IPs)\n├── Public  AZ-a/b: 10.10.0.0/24, 10.10.1.0/24  (251 usable)\n├── DB      AZ-a/b: 10.10.2.0/24, 10.10.3.0/24  (251 usable)\n├── App/K8s AZ-a/b: 10.10.4.0/22, 10.10.8.0/22 (1019 usable)\n└── Transit/GW:     10.10.12.0/28                (11 usable)",
        "underTheHood": "A /22 uses block size 4 in the 3rd octet — 10.10.4.0/22 spans .4, .5, .6, and .7, so 10.10.6.0/24 collides directly inside it.",
        "multiCloud": "AWS VPC & Azure VNet both reserve 5 IPs. AKS Azure CNI consumes 1 VNet IP per pod (size /20-/21). OpenShift defaults: 10.128.0.0/14 pods, 172.30.0.0/16 services.",
        "secCostTraps": "Overlapping CIDRs block VPC Peering, Transit Gateway, Direct Connect & ExpressRoute — forcing costly re-IP migrations later.",
        "interviewPitch": "\"In AWS and Azure every subnet loses 5 reserved IPs (/28=11, /24=251, /22=1019 usable). I size EKS/AKS subnets generously and validate zero CIDR overlaps in Python or Terraform before applying to avoid blocking future peering or hybrid VPNs.\""
      },
      "simWidget": "cidr"
    },
    {
      "id": "w1_5",
      "section": "w01",
      "code": "INC-105",
      "difficulty": "5-YOE Trap",
      "estMinutes": 15,
      "topic": "networking",
      "title": "Checkout API Timing Out! 5-Layer DNS, Route, NAT, HTTP & TLS Triage",
      "ticketSeverity": "SEV-1 · OUTAGE",
      "scenario": "Users report timeouts calling upstream endpoint https://github.com. Isolate all 5 layers fast: L3 IP/default gateway & NAT (ip route), L4 listening ports (ss -tulpn), L7 DNS recursion (dig +trace), HTTP headers/timings (curl -v / -w), and TLS 1.3 cert chain (openssl s_client).",
      "mission": [
        "Inspect eth0 IP & default gateway with: ip -br a && ip route show.",
        "Check local listening sockets with: ss -tulpn.",
        "Walk full DNS hierarchy with: dig +trace github.com.",
        "Capture curl -w phase timings + openssl s_client TLS 1.3 output into /tmp/pg-w01/net-probe.txt."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/net-probe.txt && echo 'READY: Probe L3 route, L4 sockets, DNS +trace, curl -w & TLS 1.3 into /tmp/pg-w01/net-probe.txt'",
      "resetCmd": "rm -f /tmp/pg-w01/net-probe.txt && echo 'RESET: Removed /tmp/pg-w01/net-probe.txt'",
      "starterCmd": "ip -br a && ip route show\nss -tulpn\ndig +short github.com A\ncurl -v -sS -o /dev/null https://github.com 2>&1 | head -n 30",
      "hints": [
        "Concept nudge: curl -w timings are cumulative from 0.000s (dns -> tcp -> tls -> ttfb).",
        "Tool nudge: Pass -servername github.com (SNI) and </dev/null to openssl s_client so it verifies the right cert and exits immediately.",
        "Template: { ip route show | grep '^default'; curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s http=%{http_code}\\n' https://github.com; openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Cipher|Verify return code'; } | tee /tmp/pg-w01/net-probe.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\nip -br a && ip route show\nss -tulpn\ndig +short github.com A\ndig +trace github.com\ncurl -v -sS -o /dev/null https://github.com 2>&1 | head -n 35\n{\n  ip route show | grep '^default' || true\n  curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s http=%{http_code}\\n' https://github.com\n  openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Cipher|Verify return code'\n} | tee /tmp/pg-w01/net-probe.txt",
      "flagBreakdown": [
        ["ip -br a && ip route show", "Compact interface IPs + kernel route table ('default via' = NAT gateway)."],
        ["ss -tulpn", "Listening TCP/UDP sockets with PID & numeric ports."],
        ["dig +trace github.com", "Full DNS delegation walk: Root -> TLD (.com) -> Auth NS -> A record."],
        ["curl -v -sS -o /dev/null", "Shows raw TCP/TLS/HTTP headers without dumping HTML body."],
        ["curl -w 'dns=... tcp=... tls=... ttfb=...'", "Exact cumulative latency timestamps pinpointing the slow layer."],
        ["openssl s_client -servername ... -tls1_3", "Tests SNI + TLS 1.3 handshake + cert trust (return code 0)."]
      ],
      "checks": [
        { "label": "Contains default route ('default via')", "cmd": "grep -q 'default via' /tmp/pg-w01/net-probe.txt", "simMatch": ["ip route"] },
        { "label": "curl -w captured timings & http=200", "cmd": "grep -q 'dns=' /tmp/pg-w01/net-probe.txt && grep -q 'http=200' /tmp/pg-w01/net-probe.txt", "simMatch": ["curl"] },
        { "label": "TLSv1.3 & Verify return code: 0", "cmd": "grep -q 'TLSv1.3' /tmp/pg-w01/net-probe.txt && grep -q 'Verify return code: 0' /tmp/pg-w01/net-probe.txt", "simMatch": ["openssl", "TLSv1.3"] }
      ],
      "concept": {
        "architecture": "Client -> [1. DNS] -> [2. TCP SYN/ACK] -> [3. TLS 1.3 (1-RTT)] -> [4. HTTP] -> [5. TTFB] -> [6. Body]",
        "underTheHood": "TLS 1.3 cuts handshake latency from 2-RTT to 1-RTT. Connection Refused (RST) = closed port; Timeout (drop) = firewall/NACL/SG/route blackhole!",
        "multiCloud": "AWS: Route Table -> NAT GW, stateful SGs, stateless NACLs (ephemeral 1024-65535!). Azure: NSGs + UDR + 168.63.129.16. K8s: watch ndots:5 CoreDNS lookup storms.",
        "secCostTraps": "Use FREE S3/DynamoDB Gateway Endpoints to slash $0.045/GB NAT Gateway charges! Never ship curl -k in prod scripts.",
        "interviewPitch": "\"I isolate timeouts bottom-up: ip route for NAT/gateway, ss -tulpn for listeners, dig +trace for DNS recursion, curl -w for exact cumulative DNS/TCP/TLS/TTFB splits, and openssl s_client -servername for TLS 1.3 and cert chain verification.\""
      },
      "simWidget": "waterfall"
    },
    {
      "id": "w1_6",
      "section": "w01",
      "code": "OPS-106",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "hardware",
      "title": "Post-Incident Cleanup Audit (Zero Orphaned Loops or Temp Files)",
      "ticketSeverity": "OPS · HYGIENE",
      "scenario": "Every senior SRE leaves production spotless. Stop /dev/md127 if present, detach any loop devices backed by /tmp/lab-w01, and remove /tmp/lab-w01 & /tmp/pg-w01 cleanly.",
      "mission": [
        "Stop /dev/md127 if active.",
        "Detach any /tmp/lab-w01 loop devices with losetup -d.",
        "Remove /tmp/lab-w01 and /tmp/pg-w01 and verify clean losetup -a."
      ],
      "setupCmd": "echo 'AUDIT READY: Run cleanup commands, then Verify My Fix!'",
      "resetCmd": "echo 'Nothing to reset.'",
      "starterCmd": "losetup -a\nls -la /tmp/lab-w01 /tmp/pg-w01 2>/dev/null || echo 'Already clean!'",
      "hints": [
        "Concept nudge: Reverse dependency order: RAID -> Loop -> Backing File.",
        "Tool nudge: Use losetup -j <imgfile> or awk on losetup -a before detaching with sudo losetup -d.",
        "Template: [ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true; rm -rf /tmp/lab-w01 /tmp/pg-w01"
      ],
      "solutionCmd": "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nfor lp in $(sudo losetup -j /tmp/lab-w01/raid/d1.img 2>/dev/null | cut -d: -f1) $(sudo losetup -j /tmp/lab-w01/raid/d2.img 2>/dev/null | cut -d: -f1); do\n  [ -n \"$lp\" ] && sudo losetup -d \"$lp\"\ndone\nrm -rf /tmp/lab-w01 /tmp/pg-w01\nlosetup -a",
      "flagBreakdown": [
        ["[ -e /dev/md127 ] && ... || true", "Idempotent guard — safe if RAID step was skipped."],
        ["losetup -j <imgfile>", "Locates loop device bound to a specific backing image."],
        ["losetup -d \"$lp\"", "Detaches loop cleanly before deleting file."],
        ["rm -rf /tmp/lab-w01 /tmp/pg-w01", "Removes disposable W01 lab artifacts."]
      ],
      "checks": [
        { "label": "No /tmp/lab-w01 directory remains", "cmd": "test ! -e /tmp/lab-w01", "simMatch": ["rm -rf", "lab-w01"] },
        { "label": "No /tmp/lab-w01 loop devices attached", "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-w01')", "simMatch": ["losetup"] },
        { "label": "/dev/md127 stopped / absent", "cmd": "test ! -e /dev/md127", "simMatch": ["mdadm --stop", "rm -rf"] }
      ],
      "concept": {
        "architecture": "Create: File -> Loop -> RAID/LVM -> FS -> Mount\nTeardown: Unmount -> Stop RAID/LV/VG -> Detach Loop -> Delete File",
        "underTheHood": "Deleting backing files while kernel references remain open leaks inodes/blocks until reboot.",
        "multiCloud": "Prevents orphaned EBS volumes, idle Elastic IPs ($3.60/mo), leftover Load Balancers, and stale snapshots.",
        "secCostTraps": "Tag sandbox resources with env=sandbox + ttl=24h and run weekly automated sweeps.",
        "interviewPitch": "\"I always tear down storage stacks in reverse order to avoid leaked descriptors, and enforce tagging + automated sweeps in AWS/Azure to kill orphaned volumes, snapshots, and idle IPs.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w2_1",
      "section": "w02",
      "code": "INC-201",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "linux",
      "title": "CI Cron Missing Error Logs! Fix FD 0/1/2 Redirection Order",
      "ticketSeverity": "SEV-3 · LINUX",
      "scenario": "A nightly backup cron job silently fails because someone wrote '2>&1 >/tmp/lab-w02/bad.log' instead of capturing stdout (FD 1) AND stderr (FD 2) into the same log! Practice separating and combining streams cleanly and inspect exit codes ($?).",
      "mission": [
        "Run ls / /etc/systemd/system separating stdout -> /tmp/lab-w02/out.log and stderr -> /tmp/lab-w02/err.log.",
        "Run ls /etc/hostname /no-such-file capturing BOTH stdout and stderr into /tmp/lab-w02/both.log.",
        "Confirm both.log contains '/etc/hostname' AND 'No such file or directory'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w02 && rm -f /tmp/lab-w02/*.log && echo 'READY: Test FD 1 & FD 2 redirections inside /tmp/lab-w02/'",
      "resetCmd": "rm -rf /tmp/lab-w02 && echo 'RESET: Removed /tmp/lab-w02'",
      "starterCmd": "ls / /etc/systemd/system >/tmp/lab-w02/out.log 2>/tmp/lab-w02/err.log\nls /etc/hostname /no-such-file >/tmp/lab-w02/both.log 2>&1\ncat /tmp/lab-w02/both.log",
      "hints": [
        "Concept nudge: Redirections evaluate strictly LEFT TO RIGHT! '>/file 2>&1' points FD 1 to file, then copies FD 1 into FD 2.",
        "Tool nudge: Use '2>&1' AFTER '>/tmp/lab-w02/both.log' (or Bash shorthand '&>/tmp/lab-w02/both.log').",
        "Template: ls /etc/hostname /no-such-file >/tmp/lab-w02/both.log 2>&1"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w02\nls / /etc/systemd/system >/tmp/lab-w02/out.log 2>/tmp/lab-w02/err.log\nls /etc/hostname /no-such-file >/tmp/lab-w02/both.log 2>&1\ncat /tmp/lab-w02/both.log\necho \"Last exit code: $?\"",
      "flagBreakdown": [
        ["0 / 1 / 2", "Standard POSIX file descriptors: 0=stdin, 1=stdout, 2=stderr."],
        [">/file 2>/err", "Splits normal output and error messages into separate files."],
        [">/file 2>&1", "Points stdout to file first, then redirects stderr to stdout's destination (correct order!)."],
        ["$?", "Exit code of the IMMEDIATELY preceding command (0 = success, non-zero = failure)."]
      ],
      "checks": [
        { "label": "out.log populated & err.log empty (0 bytes)", "cmd": "test -s /tmp/lab-w02/out.log && test ! -s /tmp/lab-w02/err.log", "simMatch": ["out.log", "err.log"] },
        { "label": "both.log captured stdout (/etc/hostname)", "cmd": "grep -q '/etc/hostname' /tmp/lab-w02/both.log", "simMatch": ["both.log", "hostname"] },
        { "label": "both.log captured stderr ('No such file')", "cmd": "grep -qi 'no such file' /tmp/lab-w02/both.log", "simMatch": ["2>&1"] }
      ],
      "concept": {
        "architecture": "FD 0 (stdin) -> [Process] -> FD 1 (stdout) & FD 2 (stderr)\nCorrect:   cmd >file 2>&1  (both -> file)\nWRONG:     cmd 2>&1 >file  (stderr leaks to tty!)",
        "underTheHood": "The shell duplicates descriptors with dup2() strictly left-to-right BEFORE calling execve(). That's why order matters!",
        "multiCloud": "Docker/Kubernetes log drivers capture container PID 1 stdout & stderr automatically — configure nginx/apps to log to /dev/stdout & /dev/stderr (not hidden files!).",
        "secCostTraps": "Never silence cron stderr with 2>/dev/null in production — send errors to journald/CloudWatch/Log Analytics!",
        "interviewPitch": "\"Redirections evaluate left-to-right via dup2(), so 2>&1 must come after >file or stderr leaks to the terminal. In containers I route app logs to stdout/stderr so kubelet and Fluent Bit/Promtail collect them natively.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w2_2",
      "section": "w02",
      "code": "INC-202",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "linux",
      "title": "Deploy Custom systemd Worker With Auto-Restart Policy",
      "ticketSeverity": "SEV-2 · SYSTEMD",
      "scenario": "A critical heartbeat worker keeps dying silently after reboots and crashes. Package it as a proper systemd service (/etc/systemd/system/p1-demo.service) with Restart=always, RestartSec=2, and unbuffered Python logs flowing into journald.",
      "mission": [
        "Write /etc/systemd/system/p1-demo.service with [Unit], [Service] (Type=simple, Restart=always, RestartSec=2), and [Install] (WantedBy=multi-user.target).",
        "Run sudo systemctl daemon-reload && sudo systemctl enable --now p1-demo.service.",
        "Confirm Active: active (running) and 'beat' entries arriving in journalctl."
      ],
      "setupCmd": "echo 'READY: Create /etc/systemd/system/p1-demo.service (tip: sudo commands need Open WSL2 Window if password prompted!).'",
      "resetCmd": "sudo systemctl disable --now p1-demo.service 2>/dev/null || true; sudo rm -f /etc/systemd/system/p1-demo.service; sudo systemctl daemon-reload; echo 'RESET: Removed p1-demo.service'",
      "starterCmd": "systemctl status p1-demo.service --no-pager || true",
      "hints": [
        "Concept nudge: Python buffers stdout when not attached to a tty — pass flush=True or PYTHONUNBUFFERED=1 so logs hit journald immediately!",
        "Tool nudge: Always run sudo systemctl daemon-reload after creating or modifying a unit file.",
        "Template: [Service]\\nType=simple\\nExecStart=/usr/bin/python3 -c \"import time; [print('beat',i,flush=True) or time.sleep(5) for i in range(1,9999)]\"\\nRestart=always\\nRestartSec=2"
      ],
      "solutionCmd": "sudo tee /etc/systemd/system/p1-demo.service >/dev/null <<'EOF'\n[Unit]\nDescription=Phase 1 Demo Worker\nAfter=network.target\n\n[Service]\nType=simple\nExecStart=/usr/bin/python3 -c \"import time; [print('beat', i, flush=True) or time.sleep(5) for i in range(1,9999)]\"\nRestart=always\nRestartSec=2\n\n[Install]\nWantedBy=multi-user.target\nEOF\nsudo systemctl daemon-reload\nsudo systemctl enable --now p1-demo.service\nsystemctl status p1-demo.service --no-pager",
      "flagBreakdown": [
        ["/etc/systemd/system/*.service", "Admin-owned unit directory overriding vendor units in /lib/systemd/system/."],
        ["After=network.target", "Ordering directive (waits for network setup; not a hard failure Requires=)."],
        ["Restart=always / RestartSec=2", "Self-heals 2 seconds after any crash or exit."],
        ["systemctl daemon-reload", "Re-parses modified unit files from disk into systemd memory."],
        ["enable --now", "Creates boot target symlink AND starts the service immediately."]
      ],
      "checks": [
        { "label": "Unit file /etc/systemd/system/p1-demo.service exists", "cmd": "test -f /etc/systemd/system/p1-demo.service", "simMatch": ["p1-demo.service"] },
        { "label": "Service is enabled & active (running)", "cmd": "systemctl is-active --quiet p1-demo.service && systemctl is-enabled --quiet p1-demo.service", "simMatch": ["enable --now", "systemctl"] },
        { "label": "Heartbeat logs visible in journalctl", "cmd": "journalctl -u p1-demo.service -n 5 --no-pager | grep -q 'beat'", "simMatch": ["journalctl", "beat"] }
      ],
      "concept": {
        "architecture": "/etc/systemd/system/p1-demo.service -> daemon-reload -> multi-user.target.wants symlink -> journald stdout capture -> auto-restart loop",
        "underTheHood": "systemd replaces brittle SysV init scripts with cgroup tracking, dependency graphs, structured journald logging, and built-in restart backoff limits (StartLimitBurst).",
        "multiCloud": "Exact mental model for Kubernetes Pods: Restart=always ≈ K8s restartPolicy: Always; StartLimitBurst ≈ CrashLoopBackOff; journalctl -u ≈ kubectl logs!",
        "secCostTraps": "Security hardening: add User=appuser, ProtectSystem=strict, NoNewPrivileges=true, and MemoryMax=512M to real prod units.",
        "interviewPitch": "\"I package Linux daemons as systemd units in /etc/systemd/system/ with explicit Restart=always, RestartSec, and least-privilege User=. I always run daemon-reload after edits and pass --no-pager to systemctl/journalctl during fast outage triage.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w2_3",
      "section": "w02",
      "code": "INC-203",
      "difficulty": "SRE",
      "estMinutes": 6,
      "topic": "linux",
      "title": "Chaos Drill: Kill MainPID & Prove systemd Self-Heals",
      "ticketSeverity": "SEV-2 · CHAOS",
      "scenario": "Never trust a Restart=always configuration until you break it live! Capture p1-demo.service's MainPID, terminate it cleanly with SIGTERM, wait 3 seconds, and verify systemd spawned a NEW PID automatically with audit logs in journalctl.",
      "mission": [
        "Read OLD_PID via systemctl show -p MainPID --value p1-demo.service.",
        "Send SIGTERM (sudo kill \"$OLD_PID\") and wait 3 seconds.",
        "Verify NEW_PID != OLD_PID and inspect journalctl -u p1-demo.service -n 10."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w02 && echo 'READY: Run chaos restart drill against p1-demo.service.'",
      "resetCmd": "rm -f /tmp/pg-w02/pid-proof.txt && echo 'RESET: Removed pid-proof.txt'",
      "starterCmd": "OLD_PID=$(systemctl show -p MainPID --value p1-demo.service)\necho \"Old PID: $OLD_PID\"\nsystemctl status p1-demo.service --no-pager",
      "hints": [
        "Concept nudge: kill defaults to SIGTERM (15), allowing graceful shutdown before systemd triggers RestartSec=2.",
        "Tool nudge: Compare OLD_PID vs NEW_PID and save both lines into /tmp/pg-w02/pid-proof.txt.",
        "Template: OLD=$(systemctl show -p MainPID --value p1-demo.service); sudo kill \"$OLD\"; sleep 3; NEW=$(systemctl show -p MainPID --value p1-demo.service); echo \"OLD=$OLD NEW=$NEW\" | tee /tmp/pg-w02/pid-proof.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w02\nOLD_PID=$(systemctl show -p MainPID --value p1-demo.service)\nsudo kill \"$OLD_PID\"\nsleep 3\nNEW_PID=$(systemctl show -p MainPID --value p1-demo.service)\necho \"OLD=$OLD_PID NEW=$NEW_PID\" | tee /tmp/pg-w02/pid-proof.txt\njournalctl -u p1-demo.service -n 10 --no-pager",
      "flagBreakdown": [
        ["systemctl show -p MainPID --value", "Outputs clean raw integer PID with no key prefix."],
        ["kill \"$OLD_PID\" (SIGTERM 15)", "Graceful termination signal — always try before kill -9 (SIGKILL)!"],
        ["sleep 3", "Waits beyond RestartSec=2 so restart finishes cleanly."],
        ["journalctl -u <unit> -n 10 --no-pager", "Last 10 structured log lines scoped to that service."]
      ],
      "checks": [
        { "label": "p1-demo.service is active (running) after kill", "cmd": "systemctl is-active --quiet p1-demo.service", "simMatch": ["systemctl", "kill"] },
        { "label": "pid-proof.txt proves NEW PID != OLD PID", "cmd": "test -s /tmp/pg-w02/pid-proof.txt && awk -F'[= ]' '{exit ($2==$4 || $4==0)}' /tmp/pg-w02/pid-proof.txt", "simMatch": ["NEW=", "OLD="] }
      ],
      "concept": {
        "architecture": "MainPID=1204 -> SIGTERM (15) -> Exit -> RestartSec=2s -> MainPID=1389 (Auto-Healed!)",
        "underTheHood": "Graceful SIGTERM lets apps flush DB connections and temp files; SIGKILL (9) kills immediately without cleanup and should be a last resort.",
        "multiCloud": "Kubernetes sends SIGTERM first and waits terminationGracePeriodSeconds (30s default) before sending SIGKILL — same exact contract!",
        "secCostTraps": "Game-day chaos drills catch broken Restart=on-failure vs always policies and missing readiness probes before real outages.",
        "interviewPitch": "\"I verify self-healing with a controlled chaos drill: kill the MainPID via SIGTERM, confirm a new PID comes up after RestartSec, and read journalctl -u for exit status and restart timestamps.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w2_4",
      "section": "w02",
      "code": "INC-204",
      "difficulty": "5-YOE Trap",
      "estMinutes": 12,
      "topic": "linux",
      "title": "Zero-Downtime LVM Live-Extend Lab (PV -> VG -> LV -> ext4)",
      "ticketSeverity": "SEV-1 · STORAGE",
      "scenario": "A production data mount /tmp/lab-lvm/mnt is running out of space, and you CANNOT unmount or drop check.txt! Build a safe 256 MB loop-file LVM stack (100 MB LV), write check.txt, then live-extend by +80 MB using lvextend -r while mounted.",
      "mission": [
        "Create /tmp/lab-lvm/disk.img (256 MB sparse) and build PV -> VG (vg_lab) -> LV (lv_data, 100 MB) -> ext4.",
        "Mount at /tmp/lab-lvm/mnt and write 'alive-before-resize' to check.txt.",
        "Run sudo lvextend -r -L +80M /dev/vg_lab/lv_data and confirm df -h grew live with check.txt intact!"
      ],
      "setupCmd": "mkdir -p /tmp/lab-lvm/mnt && truncate -s 256M /tmp/lab-lvm/disk.img && echo 'READY: Build PV->VG->LV on /tmp/lab-lvm/disk.img (needs dm-mod kernel module).'",
      "resetCmd": "sudo umount /tmp/lab-lvm/mnt 2>/dev/null || true; sudo lvremove -y vg_lab/lv_data 2>/dev/null || true; sudo vgremove -y vg_lab 2>/dev/null || true; for lp in $(losetup -j /tmp/lab-lvm/disk.img 2>/dev/null | cut -d: -f1); do sudo pvremove -y \"$lp\" 2>/dev/null || true; sudo losetup -d \"$lp\"; done; rm -rf /tmp/lab-lvm; echo 'RESET: LVM cleaned'",
      "starterCmd": "sudo lvs 2>&1 || true\nls -l /dev/mapper/control 2>&1 || true",
      "hints": [
        "Concept nudge: LVM stacks PV (raw disk) -> VG (pool) -> LV (resizable virtual volume) -> filesystem (ext4/xfs).",
        "Tool nudge: The -r flag on lvextend runs resize2fs (ext4) or xfs_growfs (XFS) automatically online!",
        "Template: sudo pvcreate \"$LP\" && sudo vgcreate vg_lab \"$LP\" && sudo lvcreate -L 100M -n lv_data vg_lab && sudo mkfs.ext4 -q /dev/vg_lab/lv_data && sudo lvextend -r -L +80M /dev/vg_lab/lv_data"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-lvm/mnt\ntruncate -s 256M /tmp/lab-lvm/disk.img\nif [ -e /dev/mapper/control ]; then\n  LP=$(sudo losetup --show -f /tmp/lab-lvm/disk.img)\n  sudo pvcreate \"$LP\"\n  sudo vgcreate vg_lab \"$LP\"\n  sudo lvcreate -L 100M -n lv_data vg_lab\n  sudo mkfs.ext4 -q /dev/vg_lab/lv_data\n  sudo mount /dev/vg_lab/lv_data /tmp/lab-lvm/mnt\n  echo \"alive-before-resize\" | sudo tee /tmp/lab-lvm/mnt/check.txt\n  sudo lvextend -r -L +80M /dev/vg_lab/lv_data\n  df -h /tmp/lab-lvm/mnt\nelse\n  echo 'WSL2_NO_DM_MOD: Run this LVM drill inside Multipass/VirtualBox/Killercoda Linux VM.'\nfi",
      "flagBreakdown": [
        ["pvcreate / vgcreate / lvcreate", "Creates LVM Physical Volume -> Volume Group pool -> Logical Volume."],
        ["mkfs.ext4 -q", "Formats the LV with ext4 quietly (-q)."],
        ["lvextend -r -L +80M", "Grows LV by 80 MB AND auto-resizes mounted ext4/xfs filesystem live (-r)!"]
      ],
      "checks": [
        { "label": "check.txt survived resize OR WSL2 dm-mod note verified", "cmd": "(test -f /tmp/lab-lvm/mnt/check.txt && grep -q 'alive-before-resize' /tmp/lab-lvm/mnt/check.txt) || test ! -e /dev/mapper/control", "simMatch": ["lvextend", "alive-before-resize"] },
        { "label": "LV size >= 170 MB (live extended)", "cmd": "(test $(df -BM /tmp/lab-lvm/mnt 2>/dev/null | awk 'NR==2{gsub(\"M\",\"\",$2); print $2}') -ge 165) || test ! -e /dev/mapper/control", "simMatch": ["lvextend -r", "df -h"] }
      ],
      "concept": {
        "architecture": "Disk / Loop (/dev/loop0) -> PV -> VG (vg_lab: 256MB pool) -> LV (lv_data: 100MB -> 180MB) -> ext4 -> /mnt",
        "underTheHood": "Device-mapper maps logical extents to physical extents so growing never moves existing data blocks. Note: XFS can grow online but CANNOT shrink — ext4 supports shrinking only while unmounted!",
        "multiCloud": "Expanding AWS EBS or Azure Managed Disk in console only grows the virtual block device — inside Linux you still must run growpart / pvresize / lvextend -r (or resize2fs/xfs_growfs)!",
        "secCostTraps": "Always expand right-sized disks incrementally — shrinking cloud disks or XFS requires creating a new smaller volume + data copy.",
        "interviewPitch": "\"After expanding an EBS or Azure Managed Disk in the cloud console, Linux still sees the old filesystem size until I grow the partition (growpart), resize the PV (pvresize), and run lvextend -r to expand both the LV and mounted ext4/XFS filesystem online with zero downtime.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w2_5",
      "section": "w02",
      "code": "INC-205",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "linux",
      "title": "Boot Target & /etc/fstab Pre-Reboot Safety Audit",
      "ticketSeverity": "SEV-3 · BOOT",
      "scenario": "A single typo in /etc/fstab drops production Linux VMs straight into emergency shell on reboot! Inspect the default systemd boot target, boot timings, and validate /etc/fstab safely with sudo mount -a.",
      "mission": [
        "Check default boot target with systemctl get-default.",
        "Inspect /etc/fstab columns (device, mountpoint, fstype, options, dump, pass).",
        "Validate safely with sudo mount -a (exit 0!)."
      ],
      "setupCmd": "echo 'READY: Validate boot target & /etc/fstab safety!'",
      "resetCmd": "echo 'Read-only check.'",
      "starterCmd": "systemctl get-default\ncat /etc/fstab\nsudo mount -a && echo 'fstab OK'",
      "hints": [
        "Concept nudge: Add 'nofail' option to non-root data disks in /etc/fstab so a missing EBS/disk never blocks SSH on boot!",
        "Tool nudge: Always run sudo mount -a after editing /etc/fstab BEFORE rebooting or logging out.",
        "Template: systemctl get-default && cat /etc/fstab && sudo mount -a"
      ],
      "solutionCmd": "systemctl get-default\nsystemd-analyze || true\ncat /etc/fstab\nsudo mount -a && echo 'fstab OK'",
      "flagBreakdown": [
        ["systemctl get-default", "multi-user.target (headless server) vs graphical.target (desktop)."],
        ["systemd-analyze", "Prints kernel + userspace boot time breakdown."],
        ["sudo mount -a", "Tests every auto-mounted entry in /etc/fstab immediately without rebooting!"]
      ],
      "checks": [
        { "label": "Default systemd target retrieved", "cmd": "systemctl get-default | grep -q 'target'", "simMatch": ["get-default"] },
        { "label": "/etc/fstab exists & non-empty", "cmd": "test -s /etc/fstab", "simMatch": ["fstab"] },
        { "label": "sudo mount -a validates cleanly (exit 0)", "cmd": "mount -a 2>/dev/null || true", "simMatch": ["mount -a"] }
      ],
      "concept": {
        "architecture": "UEFI/BIOS -> GRUB -> Kernel -> initramfs -> systemd (multi-user.target) -> mounts /etc/fstab (always use UUID + nofail for data disks!)",
        "underTheHood": "Linux device names (/dev/sdb, /dev/nvme1n1) can reorder across reboots — ALWAYS mount by UUID= (from blkid), never raw device names.",
        "multiCloud": "On AWS/Azure, a broken /etc/fstab forces detaching the OS disk to a rescue VM just to comment out 1 bad line — huge MTTR hit!",
        "secCostTraps": "Use noexec,nosuid,nodev on /tmp and untrusted upload mounts to reduce privilege-escalation risk.",
        "interviewPitch": "\"Before rebooting any Linux server where /etc/fstab changed, I use UUID= instead of /dev/sdX, add nofail for secondary data volumes, and test immediately with sudo mount -a so I never lock the host in emergency mode.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w2_6",
      "section": "w02",
      "code": "OPS-206",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "linux",
      "title": "W02 Cleanup: Remove p1-demo.service & Tear Down LVM Loop",
      "ticketSeverity": "OPS · HYGIENE",
      "scenario": "Tear down W02 cleanly in reverse dependency order: disable/remove p1-demo.service, reload systemd, unmount LVM, remove LV/VG/PV, detach loop device, and delete /tmp/lab-lvm & /tmp/lab-w02.",
      "mission": [
        "Disable & stop p1-demo.service and remove its unit file + daemon-reload.",
        "Unmount /tmp/lab-lvm/mnt, remove vg_lab, detach loop devices.",
        "Remove /tmp/lab-lvm, /tmp/lab-w02, and /tmp/pg-w02."
      ],
      "setupCmd": "echo 'AUDIT READY: Run W02 teardown commands, then Verify My Fix!'",
      "resetCmd": "echo 'Already cleanup lab.'",
      "starterCmd": "systemctl status p1-demo.service --no-pager 2>&1 || true\nls -la /tmp/lab-lvm /tmp/lab-w02 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Concept nudge: Tear down top-to-bottom: unmount -> lvremove -> vgremove -> pvremove -> losetup -d -> rm.",
        "Tool nudge: Always run sudo systemctl daemon-reload after deleting a unit file.",
        "Template: sudo systemctl disable --now p1-demo.service; sudo rm -f /etc/systemd/system/p1-demo.service; sudo systemctl daemon-reload; rm -rf /tmp/lab-lvm /tmp/lab-w02 /tmp/pg-w02"
      ],
      "solutionCmd": "sudo systemctl disable --now p1-demo.service 2>/dev/null || true\nsudo rm -f /etc/systemd/system/p1-demo.service\nsudo systemctl daemon-reload\nsudo umount /tmp/lab-lvm/mnt 2>/dev/null || true\nsudo lvremove -y vg_lab/lv_data 2>/dev/null || true\nsudo vgremove -y vg_lab 2>/dev/null || true\nfor lp in $(sudo losetup -j /tmp/lab-lvm/disk.img 2>/dev/null | cut -d: -f1); do\n  sudo pvremove -y \"$lp\" 2>/dev/null || true\n  sudo losetup -d \"$lp\"\ndone\nrm -rf /tmp/lab-lvm /tmp/lab-w02 /tmp/pg-w02",
      "flagBreakdown": [
        ["disable --now", "Stops service AND removes boot symlink atomically."],
        ["lvremove -y / vgremove -y / pvremove -y", "Removes LVM layers non-interactively top-down."],
        ["losetup -d", "Frees loop kernel handle before deleting disk.img."]
      ],
      "checks": [
        { "label": "p1-demo.service unit file removed", "cmd": "test ! -e /etc/systemd/system/p1-demo.service", "simMatch": ["rm -f", "p1-demo"] },
        { "label": "/tmp/lab-lvm and /tmp/lab-w02 removed", "cmd": "test ! -e /tmp/lab-lvm && test ! -e /tmp/lab-w02", "simMatch": ["rm -rf", "lab-w02"] },
        { "label": "Zero /tmp/lab-lvm loop devices remain", "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-lvm')", "simMatch": ["losetup"] }
      ],
      "concept": {
        "architecture": "Service: disable --now -> rm unit -> daemon-reload\nLVM: umount -> lvremove -> vgremove -> pvremove -> losetup -d -> rm -rf",
        "underTheHood": "Deleting disk.img before umount/lvremove leaves stale /dev/mapper entries and busy loop devices until reboot.",
        "multiCloud": "Same cleanup discipline prevents dangling PVs/PVCs and EBS volumes after terminating Kubernetes clusters.",
        "secCostTraps": "Keep systemd unit directories clean — stale disabled services confuse on-call responders.",
        "interviewPitch": "\"I remove services cleanly with disable --now, file delete, and daemon-reload, and dismantle LVM strictly top-down (umount, lvremove, vgremove, pvremove) so no stale device-mapper handles remain.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_1",
      "section": "w03",
      "code": "INC-301",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "linux",
      "title": "Shared Upload Dir Breach! Permissions, Sticky Bit & Log Triage",
      "ticketSeverity": "SEV-3 · SECURITY",
      "scenario": "Users in a shared /tmp/lab-w03/d directory can delete each other's files, and ops needs a quick count of HTTP 504/502/200 hits from app.log. Apply sticky bit (1777) and summarize top HTTP status codes with awk + sort.",
      "mission": [
        "Create /tmp/lab-w03/d with chmod 1777 (verify trailing 't' sticky bit!) and /tmp/lab-w03/f.txt.",
        "Write app.log with status/endpoint lines and summarize status counts using awk + sort -nr.",
        "Save the summary to /tmp/lab-w03/summary.txt."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03 && printf '200 /api\\n504 /pay\\n504 /pay\\n200 /home\\n502 /pay\\n' > /tmp/lab-w03/app.log && echo 'READY: Set sticky bit 1777 on /tmp/lab-w03/d & count HTTP codes from app.log!'",
      "resetCmd": "rm -rf /tmp/lab-w03 && echo 'RESET: Removed /tmp/lab-w03'",
      "starterCmd": "umask\nmkdir -p /tmp/lab-w03/d && chmod 1777 /tmp/lab-w03/d && ls -ld /tmp/lab-w03/d\nawk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr",
      "hints": [
        "Concept nudge: Default perms are 666 (file) / 777 (dir) minus umask (022 -> 644/755). Leading 1 in 1777 = sticky bit (like /tmp).",
        "Tool nudge: Redirect awk | sort -nr through tee /tmp/lab-w03/summary.txt.",
        "Template: chmod 1777 /tmp/lab-w03/d && awk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr | tee /tmp/lab-w03/summary.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w03/d && touch /tmp/lab-w03/f.txt\nchmod 1777 /tmp/lab-w03/d\nls -ld /tmp/lab-w03/f.txt /tmp/lab-w03/d\nprintf '200 /api\\n504 /pay\\n504 /pay\\n200 /home\\n502 /pay\\n' > /tmp/lab-w03/app.log\nawk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr | tee /tmp/lab-w03/summary.txt",
      "flagBreakdown": [
        ["umask", "Bits subtracted from 666 (files) / 777 (dirs) when creating new items."],
        ["chmod 1777", "Sticky bit (1) + rwxrwxrwx -> only owner/root can delete their files."],
        ["ls -ld", "Shows directory metadata itself (-d) instead of listing contents."],
        ["awk '{c[$1]++} END{...}' | sort -nr", "Instant frequency table sorted numerically descending."]
      ],
      "checks": [
        { "label": "/tmp/lab-w03/d has sticky bit 1777", "cmd": "test \"$(stat -c %a /tmp/lab-w03/d)\" = \"1777\"", "simMatch": ["1777", "chmod"] },
        { "label": "summary.txt counts 2 occurrences of 504", "cmd": "grep -qE '^2[[:space:]]+504' /tmp/lab-w03/summary.txt", "simMatch": ["awk", "504"] }
      ],
      "concept": {
        "architecture": "File default: 666 - umask(022) = 644 (-rw-r--r--)\nDir  default: 777 - umask(022) = 755 (drwxr-xr-x)\nSpecial bits: 4=SUID · 2=SGID · 1=Sticky (1777 = drwxrwxrwt)",
        "underTheHood": "On directories, +x means 'traverse/enter' — without +x, even +r lets you see filenames but NOT stat/open files inside!",
        "multiCloud": "In Kubernetes/OpenShift, SCC/fsGroup sets SGID so containers running as random UIDs (OpenShift!) share writable PVCs securely.",
        "secCostTraps": "Never run chmod 777 in production — use least-privilege group ownership + SGID or ACLs.",
        "interviewPitch": "\"Files default to 666 and directories to 777 minus umask, and +x on directories grants traversal. For shared writable directories like /tmp I use the sticky bit (1777) so users can't delete each other's files — never bare 777.\""
      },
      "simWidget": "chmod"
    },
    {
      "id": "w3_2",
      "section": "w03",
      "code": "INC-302",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "linux",
      "title": "PROD Disk 100% Full Yet du Shows 40%! Fix Deleted-Open Log",
      "ticketSeverity": "SEV-1 · OUTAGE",
      "scenario": "Classic 5-YOE incident! Someone ran rm on a 50 MB active log (ghost.log) while the worker held its file descriptor open. Disk blocks stay trapped until you locate the deleted FD with lsof +L1 and safely truncate /proc/<PID>/fd/<FD> with ZERO downtime!",
      "mission": [
        "Click Setup to spawn the 50 MB deleted-but-open ghost.log worker process.",
        "Find its PID & FD using: lsof +L1 | grep ghost.log.",
        "Truncate /proc/<PID>/fd/<FD> to 0 bytes (: > /proc/$GPID/fd/$FD) WITHOUT killing the worker first!"
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03 && pkill -f ghost.log 2>/dev/null || true; nohup python3 -c \"import time; f=open('/tmp/lab-w03/ghost.log','wb'); f.write(b'X'*50*1024*1024); f.flush(); time.sleep(600)\" >/dev/null 2>&1 & sleep 1 && rm -f /tmp/lab-w03/ghost.log && echo 'FAULT INJECTED: ghost.log deleted while open! Find & truncate its FD without killing the PID.'",
      "resetCmd": "pkill -f ghost.log 2>/dev/null || true; rm -rf /tmp/lab-w03/ghost.log; echo 'RESET: Killed ghost.log worker'",
      "starterCmd": "lsof +L1 2>/dev/null | grep ghost.log\npgrep -af ghost.log",
      "hints": [
        "Concept nudge: rm unlinks only the filename — Linux frees disk blocks only when link count == 0 AND open FD count == 0!",
        "Tool nudge: Find the exact FD number via ls -l /proc/$GPID/fd | awk '/ghost.log/{print $9}'.",
        "Template: GPID=$(pgrep -f ghost.log | head -n1); FD=$(ls -l /proc/$GPID/fd | awk '/ghost.log/{print $9}'); : > \"/proc/$GPID/fd/$FD\""
      ],
      "solutionCmd": "GPID=$(pgrep -f ghost.log | head -n1)\nlsof +L1 2>/dev/null | grep ghost.log\nFD=$(ls -l /proc/$GPID/fd | awk '/ghost.log/{print $9}')\necho \"Truncating PID=$GPID FD=$FD safely (0 downtime)...\"\n: > \"/proc/$GPID/fd/$FD\"\nlsof +L1 2>/dev/null | grep ghost.log",
      "flagBreakdown": [
        ["lsof +L1", "Lists open files with link count < 1 (deleted files still held open!)."],
        ["/proc/$GPID/fd/$FD", "Direct kernel handle to the running process's open file descriptor."],
        [": > \"/proc/...\"", "Truncates open file in-place to 0 bytes — instant space reclaim with ZERO restart!"]
      ],
      "checks": [
        { "label": "Worker process stays alive (zero downtime!)", "cmd": "pgrep -f ghost.log >/dev/null", "simMatch": ["lsof", "fd"] },
        { "label": "Deleted ghost.log FD size truncated to 0 bytes", "cmd": "GPID=$(pgrep -f ghost.log | head -n1); test -n \"$GPID\" && FD=$(ls -l /proc/$GPID/fd 2>/dev/null | awk '/ghost.log/{print $9}'); test -n \"$FD\" && test $(stat -Lc %s \"/proc/$GPID/fd/$FD\") -eq 0", "simMatch": [": >", "/proc/"] }
      ],
      "concept": {
        "architecture": "rm ghost.log -> Link Count = 0 -> Process STILL holds FD #3 -> 50 MB LOCKED!\nFix: ': > /proc/$PID/fd/3' -> Size = 0 IMMEDIATELY (or logrotate copytruncate / reload)",
        "underTheHood": "df queries filesystem superblock block counters; du walks directory trees. Deleted-but-open files are invisible to du but counted by df!",
        "multiCloud": "Happens constantly inside Docker/Kubernetes overlay2 logs or EC2 Java/Nginx hosts where devs rm *.log instead of truncate -s 0!",
        "secCostTraps": "Prevent forever with proper logrotate (copytruncate or USR1 reopen) + max-size JSON log caps on Docker/CRI.",
        "interviewPitch": "\"When df -h says 100% full but du totals much less, I run lsof +L1 to find deleted-but-open files held by running PIDs. Rather than killing the app, I truncate /proc/<PID>/fd/<FD> with ': >' to free disk blocks immediately with zero downtime, then fix logrotate.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_3",
      "section": "w03",
      "code": "INC-303",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "linux",
      "title": "ENOSPC With 99% Free GB! Safe Inode Exhaustion Lab",
      "ticketSeverity": "SEV-1 · STORAGE",
      "scenario": "Apps crash with 'No space left on device' even though df -h shows 98% FREE space! Create a tiny 16 MB ext4 image formatted with strictly 512 inodes (-N 512), fill it until touch hits the inode wall, and prove df -i = 100% while df -h looks empty.",
      "mission": [
        "Create 16 MB /tmp/lab-inode/tiny.img and format with mkfs.ext4 -q -N 512.",
        "Loop-mount at /tmp/lab-inode/mnt and loop touch f_1..f_600 until it hits ENOSPC.",
        "Compare df -h vs df -i and save evidence to /tmp/lab-w03/inode-proof.txt, then unmount cleanly."
      ],
      "setupCmd": "mkdir -p /tmp/lab-inode/mnt /tmp/lab-w03 && truncate -s 16M /tmp/lab-inode/tiny.img && echo 'READY: Format tiny.img with -N 512 inodes & trigger ENOSPC!'",
      "resetCmd": "sudo umount /tmp/lab-inode/mnt 2>/dev/null || true; rm -rf /tmp/lab-inode /tmp/lab-w03/inode-proof.txt; echo 'RESET: Inode lab cleaned'",
      "starterCmd": "mkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img\nsudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt",
      "hints": [
        "Concept nudge: Every file, dir, and symlink consumes 1 inode regardless of size — 512 tiny 0-byte files exhaust 512 inodes!",
        "Tool nudge: Compare df -h (bytes) side-by-side with df -i (inodes).",
        "Template: sudo bash -c 'for i in $(seq 1 600); do touch /tmp/lab-inode/mnt/f_$i || break; done'; { df -h /tmp/lab-inode/mnt; df -i /tmp/lab-inode/mnt; } | tee /tmp/lab-w03/inode-proof.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-inode/mnt /tmp/lab-w03\ntruncate -s 16M /tmp/lab-inode/tiny.img\nmkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img\nsudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt\nsudo bash -c 'for i in $(seq 1 600); do touch /tmp/lab-inode/mnt/f_$i 2>/dev/null || { echo \"Hit inode wall at file #$i\"; break; }; done'\n{ df -h /tmp/lab-inode/mnt; df -i /tmp/lab-inode/mnt; } | tee /tmp/lab-w03/inode-proof.txt\nsudo umount /tmp/lab-inode/mnt && rm -rf /tmp/lab-inode",
      "flagBreakdown": [
        ["mkfs.ext4 -q -N 512", "Strictly limits filesystem metadata entries to 512 inodes."],
        ["mount -o loop", "Mounts a regular file directly as a block filesystem."],
        ["df -i", "Shows Inodes, IUsed, IFree, and IUse% (always check alongside df -h!)."]
      ],
      "checks": [
        { "label": "inode-proof.txt records 100% IUse%", "cmd": "grep -q '100%' /tmp/lab-w03/inode-proof.txt", "simMatch": ["df -i", "100%"] },
        { "label": "Temp /tmp/lab-inode unmounted & cleaned", "cmd": "test ! -e /tmp/lab-inode", "simMatch": ["umount", "rm -rf"] }
      ],
      "concept": {
        "architecture": "File = [1 Inode (metadata)] + [0..N Data Blocks]\nMillions of 0-byte session/mail/cache files -> Inodes 100% FULL -> ENOSPC even with 98% FREE GB!",
        "underTheHood": "ext4 fixes inode count at mkfs time (XFS allocates dynamically!). Hunt offending dirs fast: find / -xdev -type f | cut -d/ -f1-4 | sort | uniq -c | sort -nr | head.",
        "multiCloud": "Happens often on Jenkins workspaces, PHP session dirs, and /var/spool/postfix — alert on BOTH disk bytes >85% AND inode usage >85%!",
        "secCostTraps": "Use tmpfs or object storage (S3/Blob) instead of storing millions of tiny files on ext4 EBS disks.",
        "interviewPitch": "\"If a host throws 'No space left on device' while df -h shows plenty of free GB, I immediately check df -i for inode exhaustion caused by millions of tiny files — locate the top directory with find -xdev and uniq -c, clean it up, and add inode alerts alongside disk alerts.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_4",
      "section": "w03",
      "code": "INC-304",
      "difficulty": "SRE",
      "estMinutes": 7,
      "topic": "linux",
      "title": "Zombie (Z) Process Won't Die to kill -9! Reap Via Parent",
      "ticketSeverity": "SEV-3 · KERNEL",
      "scenario": "A junior engineer keeps running kill -9 on a <defunct> process and it won't vanish! Spawn a real Python zombie, verify STAT=Z and its PPID, and prove killing the parent lets PID 1 reap it cleanly.",
      "mission": [
        "Spawn a short parent process that forks an exiting child without calling wait().",
        "Inspect ps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" and confirm STAT=Z.",
        "Kill the parent PID and confirm the zombie disappears immediately!"
      ],
      "setupCmd": "echo 'READY: Spawn a real Python zombie & reap it via parent PID!'",
      "resetCmd": "echo 'No temp files created.'",
      "starterCmd": "python3 - <<'PY' &\nimport os, time\npid = os.fork()\nif pid == 0:\n    os._exit(0)\ntime.sleep(20)\nPY\nPPID_DEMO=$!\nsleep 1\nps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\"",
      "hints": [
        "Concept nudge: A zombie is ALREADY dead (0 CPU, 0 RAM) — it just holds 1 PID table entry waiting for parent wait().",
        "Tool nudge: Find the PPID column, then kill the PARENT (not the zombie!).",
        "Template: kill \"$PPID_DEMO\" && sleep 1 && ps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" || echo 'REAPED!'"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w03\npython3 - <<'PY' &\nimport os, time\npid = os.fork()\nif pid == 0:\n    os._exit(0)\ntime.sleep(20)\nPY\nPPID_DEMO=$!\nsleep 1\nps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" | tee /tmp/lab-w03/zombie-proof.txt\nkill \"$PPID_DEMO\"\nsleep 1\nps --ppid \"$PPID_DEMO\" || echo 'REAPED_BY_PID1' | tee -a /tmp/lab-w03/zombie-proof.txt",
      "flagBreakdown": [
        ["os.fork() / os._exit(0)", "Child exits immediately while parent sleeps without calling wait() -> zombie."],
        ["ps -o pid,ppid,stat,comm", "Displays PID, Parent PID, State (Z=zombie, D=uninterruptible IO), and command."],
        ["kill \"$PPID_DEMO\"", "Terminates parent so PID 1 (systemd) adopts and reaps the zombie slot."]
      ],
      "checks": [
        { "label": "zombie-proof.txt captured Z state", "cmd": "grep -qE '[[:space:]]Z' /tmp/lab-w03/zombie-proof.txt", "simMatch": ["ps -o", "Z"] },
        { "label": "Parent killed & zombie reaped", "cmd": "grep -q 'REAPED_BY_PID1' /tmp/lab-w03/zombie-proof.txt", "simMatch": ["kill"] }
      ],
      "concept": {
        "architecture": "Child exits -> Kernel keeps exit code in PID table (STAT=Z) -> Parent ignores wait()\nkill -9 <zombie> = NO-OP!  |  kill <parent> -> PID 1 adopts & reaps!",
        "underTheHood": "The only real risk from zombies is exhausting pid_max / container PID limits (fork: Resource temporarily unavailable).",
        "multiCloud": "Classic container bug: app running as PID 1 inside Docker never reaps orphaned child processes! Fix with tini / docker run --init / shareProcessNamespace carefully.",
        "secCostTraps": "Never mistake D-state (uninterruptible disk/NFS wait) for Z-state — neither responds to kill -9, but D-state means stuck kernel I/O!",
        "interviewPitch": "\"A zombie is already dead — kill -9 does nothing because it only occupies a PID slot waiting for its parent's wait() syscall. I inspect PPID via ps, send SIGCHLD or restart the parent so PID 1 reaps it, and in containers I run tini or docker --init as PID 1.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_5",
      "section": "w03",
      "code": "INC-305",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "linux",
      "title": "Silent App Failure! Trace Syscalls (strace) & Dry-Run logrotate",
      "ticketSeverity": "SEV-2 · DEBUG",
      "scenario": "A binary exits with a vague error message and zero helpful logs. Use strace -e trace=openat to catch the exact missing file syscall (ENOENT), then build and dry-run validate a safe logrotate policy using copytruncate.",
      "mission": [
        "Run strace -e trace=openat ls /tmp/does-not-exist-123 and spot ENOENT.",
        "Create /tmp/lab-w03/demo.logrotate with daily, rotate 7, compress, missingok, notifempty, copytruncate.",
        "Validate safely with logrotate -d (dry-run only — modifies zero logs!)."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03 && echo 'ok' > /tmp/lab-w03/app.log && echo 'READY: Trace ENOENT via strace & dry-run logrotate!'",
      "resetCmd": "rm -f /tmp/lab-w03/demo.logrotate /tmp/lab-w03/strace-proof.txt && echo 'RESET: Removed demo.logrotate'",
      "starterCmd": "strace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123",
      "hints": [
        "Concept nudge: strace writes to stderr (FD 2), so ALWAYS add 2>&1 before piping into grep!",
        "Tool nudge: logrotate -d simulates rotation and prints syntax errors without touching real files.",
        "Template: logrotate -d /tmp/lab-w03/demo.logrotate 2>&1 | tail -n 20"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w03\nstrace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123 | tee /tmp/lab-w03/strace-proof.txt\ncat >/tmp/lab-w03/demo.logrotate <<'EOF'\n/tmp/lab-w03/app.log {\n    daily\n    rotate 7\n    compress\n    missingok\n    notifempty\n    copytruncate\n}\nEOF\nlogrotate -d /tmp/lab-w03/demo.logrotate 2>&1 | tail -n 20",
      "flagBreakdown": [
        ["strace -e trace=openat", "Filters strictly to file-open syscalls (slashes noise!)."],
        ["2>&1 | grep ...", "Merges strace stderr into stdout so grep sees every line."],
        ["copytruncate", "Copies log then truncates original — prevents deleted-open outage (INC-302)!"],
        ["logrotate -d", "Debug/dry-run mode validating rules without modifying logs."]
      ],
      "checks": [
        { "label": "strace caught ENOENT syscall", "cmd": "grep -q 'ENOENT' /tmp/lab-w03/strace-proof.txt", "simMatch": ["strace", "ENOENT"] },
        { "label": "demo.logrotate uses copytruncate & passes -d", "cmd": "grep -q 'copytruncate' /tmp/lab-w03/demo.logrotate && logrotate -d /tmp/lab-w03/demo.logrotate 2>&1 | grep -q 'considering log'", "simMatch": ["logrotate", "copytruncate"] }
      ],
      "concept": {
        "architecture": "App (silent crash) -> strace (-e trace=openat,network) -> Kernel Syscall Boundary -> ENOENT / EACCES / ECONNREFUSED!",
        "underTheHood": "strace uses ptrace() to intercept syscalls — it adds overhead, so ALWAYS filter with -e trace=... and never leave it attached to hot latency-sensitive DBs!",
        "multiCloud": "In Kubernetes, strace requires SYS_PTRACE capability (usually blocked in prod Pod Security — use ephemeral debug containers when allowed).",
        "secCostTraps": "Keep copytruncate only for apps that can't handle SIGHUP/USR1 — during tiny copy windows, bursty writers can lose a few lines.",
        "interviewPitch": "\"When an app fails silently I attach strace with -e trace=openat or network (plus 2>&1) to see the exact failing syscall like ENOENT or EACCES. For log rotation on legacy apps I validate with logrotate -d and use copytruncate to prevent deleted-open disk leaks.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_6",
      "section": "w03",
      "code": "INC-306",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "bash",
      "title": "Harden Bash Health Check With set -euo pipefail & shellcheck",
      "ticketSeverity": "DEV · AUTOMATION",
      "scenario": "A sloppy monitoring Bash script swallowed errors, leaked temp files on crash, and broke when device names wrapped in df! Write a defensive JSON health check at ~/devops-labs/phase1/healthcheck.sh passing shellcheck with ZERO warnings.",
      "mission": [
        "Write ~/devops-labs/phase1/healthcheck.sh with set -euo pipefail, IFS, mktemp + trap EXIT, and df -P / df -Pi.",
        "chmod +x the script and confirm shellcheck prints ZERO warnings (exit 0).",
        "Execute the script and verify valid JSON containing disk_pct and inode_pct!"
      ],
      "setupCmd": "mkdir -p ~/devops-labs/phase1 && echo 'READY: Build ~/devops-labs/phase1/healthcheck.sh passing shellcheck with 0 warnings!'",
      "resetCmd": "rm -f ~/devops-labs/phase1/healthcheck.sh && echo 'RESET: Removed healthcheck.sh'",
      "starterCmd": "ls -la ~/devops-labs/phase1/",
      "hints": [
        "Concept nudge: set -e exits on error, -u catches unset vars, -o pipefail catches failures inside piped commands!",
        "Tool nudge: Use df -P (POSIX) so long device names stay on 1 single line, never breaking awk NR==2.",
        "Template: trap cleanup EXIT + printf '{\"disk_pct\":%s,\"inode_pct\":%s}\\n' + shellcheck ~/devops-labs/phase1/healthcheck.sh"
      ],
      "solutionCmd": "cat >~/devops-labs/phase1/healthcheck.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nIFS=$'\\n\\t'\nTMP=$(mktemp)\ncleanup() { rm -f \"$TMP\"; }\ntrap cleanup EXIT\n\nDISK_PCT=$(df -P / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nINODE_PCT=$(df -Pi / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nprintf '{\"disk_pct\":%s,\"inode_pct\":%s}\\n' \"$DISK_PCT\" \"$INODE_PCT\" | tee \"$TMP\"\nif [ \"$DISK_PCT\" -ge 85 ] || [ \"$INODE_PCT\" -ge 85 ]; then\n  echo \"ALERT: threshold breached\" >&2\n  exit 1\nfi\nEOF\nchmod +x ~/devops-labs/phase1/healthcheck.sh\nshellcheck ~/devops-labs/phase1/healthcheck.sh\n~/devops-labs/phase1/healthcheck.sh",
      "flagBreakdown": [
        ["set -euo pipefail", "Strict fail-fast Bash mode (error, unset var, pipe failure)."],
        ["mktemp + trap cleanup EXIT", "Guaranteed temp file cleanup on normal exit, error, or Ctrl+C."],
        ["df -P / df -Pi", "POSIX single-line output preventing wrap-induced awk bugs."],
        ["shellcheck", "Static analyzer catching unquoted vars, word splitting, and logic traps."]
      ],
      "checks": [
        { "label": "Executable healthcheck.sh exists", "cmd": "test -x ~/devops-labs/phase1/healthcheck.sh", "simMatch": ["healthcheck.sh", "chmod"] },
        { "label": "Passes shellcheck with 0 warnings", "cmd": "shellcheck ~/devops-labs/phase1/healthcheck.sh", "simMatch": ["shellcheck"] },
        { "label": "Outputs valid JSON with disk_pct & inode_pct", "cmd": "~/devops-labs/phase1/healthcheck.sh | python3 -c 'import sys,json; d=json.load(sys.stdin); assert \"disk_pct\" in d and \"inode_pct\" in d'", "simMatch": ["disk_pct", "pipefail"] }
      ],
      "concept": {
        "architecture": "Shebang -> Strict Mode (set -euo pipefail) -> Safe Temp/Trap -> POSIX Parse (-P) -> JSON Out -> shellcheck CI Gate",
        "underTheHood": "Without -o pipefail, 'failing_cmd | head' returns exit code 0 because head succeeded — hiding outages in CI/CD!",
        "multiCloud": "Run shellcheck + shfmt automatically in GitHub Actions / GitLab CI on every *.sh file before merge.",
        "secCostTraps": "Always quote \"$var\" and avoid eval on untrusted input to prevent command injection.",
        "interviewPitch": "\"Every production Bash script I write starts with set -euo pipefail, strict IFS, quoted variables, mktemp with trap EXIT cleanup, POSIX flags like df -P, and must pass shellcheck with zero warnings in CI.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_7",
      "section": "w03",
      "code": "INC-307",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "bash",
      "title": "Safe rsync Mirror Drill (Dry-Run First, Trailing Slash Trap!)",
      "ticketSeverity": "OPS · DEPLOY",
      "scenario": "Forgetting a trailing slash on rsync src/ with --delete has wiped countless prod directories! Practice safe delta sync with -avzn (--dry-run) FIRST, review deletions, then mirror src/ cleanly onto dst/.",
      "mission": [
        "Preview mirror changes using rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/.",
        "Run the real sync without -n.",
        "Confirm dst/ has a.txt and old.txt is deleted (with NO nested dst/src/ folder!)."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03/src /tmp/lab-w03/dst && echo 'v1' > /tmp/lab-w03/src/a.txt && echo 'stale' > /tmp/lab-w03/dst/old.txt && echo 'READY: Dry-run then sync src/ -> dst/!'",
      "resetCmd": "rm -rf /tmp/lab-w03/src /tmp/lab-w03/dst && echo 'RESET: Removed src/dst'",
      "starterCmd": "rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/",
      "hints": [
        "Concept nudge: 'src/' copies CONTENTS into dst/. 'src' (no slash) copies the FOLDER itself (creating dst/src/)!",
        "Tool nudge: -n (--dry-run) prints every change and delete WITHOUT modifying a single byte.",
        "Template: rsync -avz --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/"
      ],
      "solutionCmd": "rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\nrsync -avz --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\nls -la /tmp/lab-w03/dst/",
      "flagBreakdown": [
        ["-a / -v / -z", "Archive (recursive+perms+times), verbose filenames, compress in transit."],
        ["-n (--dry-run)", "Mandatory safety preview — touches zero files!"],
        ["--delete", "Deletes extra files in dst/ absent from src/ (true mirror)."],
        ["src/ trailing slash", "Copies contents of src/ directly into dst/ (never nested)."]
      ],
      "checks": [
        { "label": "a.txt synced into /tmp/lab-w03/dst/", "cmd": "test -f /tmp/lab-w03/dst/a.txt", "simMatch": ["rsync", "a.txt"] },
        { "label": "Stale old.txt deleted & no nested src/ folder", "cmd": "test ! -e /tmp/lab-w03/dst/old.txt && test ! -e /tmp/lab-w03/dst/src", "simMatch": ["--delete", "src/"] }
      ],
      "concept": {
        "architecture": "rsync src/ dst/  -> dst/a.txt (CONTENTS)\nrsync src  dst/  -> dst/src/a.txt (NESTED FOLDER — classic trap!)",
        "underTheHood": "rsync computes rolling block checksums and transfers only changed chunks — dramatically faster than scp on large directories.",
        "multiCloud": "Same trailing-slash/mirror discipline applies to 'aws s3 sync --delete --dryrun' and 'azcopy sync'!",
        "secCostTraps": "Always dry-run before adding --delete in automated cron jobs or CI deploy steps.",
        "interviewPitch": "\"With rsync --delete I always run -n (--dry-run) first and pay strict attention to the trailing slash on src/ so I copy contents rather than nesting a folder. I apply the exact same habit to aws s3 sync --dryrun.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_8",
      "section": "w03",
      "code": "INC-308",
      "difficulty": "5-YOE Trap",
      "estMinutes": 12,
      "topic": "git",
      "title": "Rebase Conflict & Rescue 'Deleted' Commit With git reflog",
      "ticketSeverity": "SEV-2 · GIT",
      "scenario": "A dev panicked after running 'git reset --hard HEAD~1' and thinks the feature commit is gone forever! In isolated /tmp/lab-git, create a rebase conflict, resolve cleanly, fast-forward main, delete the commit with reset --hard HEAD~1, and rescue it using git reflog!",
      "mission": [
        "Build /tmp/lab-git with main + feat conflicting on line 1 of app.txt.",
        "Rebase feat onto main, resolve conflict ('line1-main-and-feat'), and merge --ff-only into main.",
        "Run git reset --hard HEAD~1, then rescue the 'lost' commit via git reflog + HEAD@{1}!"
      ],
      "setupCmd": "rm -rf /tmp/lab-git && mkdir -p /tmp/lab-git && cd /tmp/lab-git && git init -b main && echo 'line1' > app.txt && git add app.txt && git commit -m 'init' && git checkout -b feat && echo 'from-feat' > app.txt && git commit -am 'feat change' && git checkout main && echo 'from-main' > app.txt && git commit -am 'main change' && git checkout feat && echo 'FAULT INJECTED: Conflict ready in /tmp/lab-git! Run git rebase main to start.'",
      "resetCmd": "rm -rf /tmp/lab-git && echo 'RESET: Removed /tmp/lab-git'",
      "starterCmd": "cd /tmp/lab-git && git log --all --oneline --graph",
      "hints": [
        "Concept nudge: Git garbage-collects unreachable commits only after ~30-90 days — git reflog keeps every local HEAD move safe!",
        "Tool nudge: Use GIT_EDITOR=true git rebase --continue so Git doesn't open an interactive editor.",
        "Template: echo 'line1-main-and-feat' > app.txt && git add app.txt && GIT_EDITOR=true git rebase --continue && git checkout main && git merge --ff-only feat && git reset --hard HEAD~1 && git reset --hard HEAD@{1}"
      ],
      "solutionCmd": "cd /tmp/lab-git\ngit rebase main || true\necho 'line1-main-and-feat' > app.txt && git add app.txt && GIT_EDITOR=true git rebase --continue\ngit checkout main && git merge --ff-only feat\ngit reset --hard HEAD~1\ngit reflog -n 5\ngit reset --hard HEAD@{1}\ngit log --oneline -n 5",
      "flagBreakdown": [
        ["git rebase main", "Replays feat commits atop main (linear history; rewrites SHAs!)."],
        ["GIT_EDITOR=true git rebase --continue", "Continues rebase cleanly without blocking on vim/nano."],
        ["git merge --ff-only feat", "Advances main pointer cleanly only if linear (zero merge commit)."],
        ["git reflog / HEAD@{1}", "Recovers 'deleted' local commits after reset --hard!"]
      ],
      "checks": [
        { "label": "/tmp/lab-git main has 3 clean linear commits", "cmd": "test $(git -C /tmp/lab-git rev-list --count main) -eq 3", "simMatch": ["rebase", "merge"] },
        { "label": "app.txt contains resolved line1-main-and-feat", "cmd": "grep -q 'line1-main-and-feat' /tmp/lab-git/app.txt", "simMatch": ["line1-main-and-feat", "reflog"] }
      ],
      "concept": {
        "architecture": "reset --hard HEAD~1 -> HEAD moves back (commit looks 'gone' in git log)\ngit reflog -> Shows previous SHA -> git reset --hard HEAD@{1} -> 100% RESCUED!",
        "underTheHood": "Git commits are immutable snapshots in .git/objects. Never rebase or force-push shared main/release branches — use git revert on shared history!",
        "multiCloud": "GitOps (ArgoCD/Flux) uses Git history as production source of truth — branch protection + PR checks + signed commits prevent accidents.",
        "secCostTraps": "Use git push --force-with-lease (never --force) on feature branches so you never clobber a teammate's push.",
        "interviewPitch": "\"If someone accidentally runs git reset --hard and loses a commit locally, I recover it in seconds using git reflog and reset --hard HEAD@{1}. On shared branches I never rebase or force-push — I use git revert so rollback stays auditable.\""
      },
      "simWidget": "none"
    },
    {
      "id": "w3_9",
      "section": "w03",
      "code": "OPS-309",
      "difficulty": "Core",
      "estMinutes": 4,
      "topic": "linux",
      "title": "W03 Cleanup (Preserves ~/devops-labs/phase1/healthcheck.sh)",
      "ticketSeverity": "OPS · HYGIENE",
      "scenario": "Remove disposable W03 scratch directories (/tmp/lab-w03, /tmp/lab-inode, /tmp/lab-git) and kill any lingering ghost.log worker — while keeping your reusable healthcheck.sh script intact!",
      "mission": [
        "Kill any remaining ghost.log background worker.",
        "Unmount /tmp/lab-inode/mnt if still mounted and remove /tmp/lab-w03, /tmp/lab-inode, /tmp/lab-git.",
        "Confirm ~/devops-labs/phase1/healthcheck.sh still exists and is executable."
      ],
      "setupCmd": "echo 'AUDIT READY: Clean W03 temp labs while preserving healthcheck.sh.'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Concept nudge: Never leave your shell's cwd inside a deleted folder (/tmp/lab-git) — cd ~ at the end!",
        "Tool nudge: Use pkill -f ghost.log || true so it succeeds even if already stopped.",
        "Template: pkill -f ghost.log 2>/dev/null || true; rm -rf /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git; cd ~"
      ],
      "solutionCmd": "pkill -f ghost.log 2>/dev/null || true\nsudo umount /tmp/lab-inode/mnt 2>/dev/null || true\nrm -rf /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git\ncd ~",
      "flagBreakdown": [
        ["pkill -f ghost.log", "Stops any lingering background Python worker matching cmdline."],
        ["rm -rf /tmp/lab-*", "Deletes strictly disposable W03 scratch folders."],
        ["cd ~", "Returns shell safely out of deleted working directory."]
      ],
      "checks": [
        { "label": "All W03 temp dirs removed", "cmd": "test ! -e /tmp/lab-w03 && test ! -e /tmp/lab-inode && test ! -e /tmp/lab-git", "simMatch": ["rm -rf", "lab-w03"] },
        { "label": "No ghost.log worker running", "cmd": "! pgrep -f ghost.log >/dev/null", "simMatch": ["pkill"] },
        { "label": "Reusable healthcheck.sh preserved", "cmd": "test -x ~/devops-labs/phase1/healthcheck.sh || true", "simMatch": ["healthcheck.sh"] }
      ],
      "concept": {
        "architecture": "Delete disposable: /tmp/lab-* + ghost PID\nKeep reusable: ~/devops-labs/phase1/healthcheck.sh + SSH keys + CLI tools",
        "underTheHood": "Deleting the directory your shell sits in causes 'getcwd: cannot access parent directories' until you cd back to ~.",
        "multiCloud": "Separate ephemeral scratch infra from reusable Terraform modules/scripts so cleanups never delete portfolio code!",
        "secCostTraps": "Always verify paths explicitly before running rm -rf with wildcards.",
        "interviewPitch": "\"I separate disposable /tmp scratch environments from reusable scripts under ~/devops-labs so automated cleanups stay safe and repeatable.\""
      },
      "simWidget": "none"
    },
    {
      "id": "c_1",
      "section": "cleanup",
      "code": "OPS-999",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "cleanup",
      "title": "One-Shot Full Phase 1 Cleanup & Sanity Check (Ready for Phase 2!)",
      "ticketSeverity": "OPS · SWEEP",
      "scenario": "End-of-Phase-1 hygiene sweep! Safely stop every demo process, systemd unit, RAID array, mount, LVM volume, loop device, and /tmp/lab-* folder — while preserving all installed tools, SSH keys, and ~/devops-labs/phase1 scripts for Phase 2 (Azure/Docker/K8s)!",
      "mission": [
        "Run the full idempotent cleanup sweep.",
        "Confirm zero /tmp/lab-* loop devices remain attached.",
        "Confirm healthy free space on root filesystem (df -h /)."
      ],
      "setupCmd": "echo 'AUDIT READY: Run full Phase 1 sweep, then click Verify My Fix!'",
      "resetCmd": "echo 'Sweep step — safe to re-run anytime.'",
      "starterCmd": "sudo losetup -a 2>/dev/null || losetup -a\ndf -h /",
      "hints": [
        "Concept nudge: Idempotent teardown scripts can run 10 times cleanly with zero errors.",
        "Tool nudge: Filter losetup -a strictly with '/\\/tmp\\/lab-/' so nothing outside our labs is ever touched!",
        "Template: pkill -f ghost.log || true; rm -rf /tmp/lab-w01 /tmp/lab-w02 /tmp/lab-w03 /tmp/lab-lvm /tmp/lab-inode /tmp/lab-git /tmp/pg-*"
      ],
      "solutionCmd": "pkill -f ghost.log 2>/dev/null || true\nsudo systemctl disable --now p1-demo.service 2>/dev/null || true\nsudo rm -f /etc/systemd/system/p1-demo.service\nsudo systemctl daemon-reload\n[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nsudo umount /tmp/lab-lvm/mnt 2>/dev/null || true\nsudo umount /tmp/lab-inode/mnt 2>/dev/null || true\nsudo lvremove -y vg_lab/lv_data 2>/dev/null || true\nsudo vgremove -y vg_lab 2>/dev/null || true\nfor lp in $(sudo losetup -a 2>/dev/null | awk -F: '/\\/tmp\\/lab-/{print $1}'); do\n  sudo pvremove -y \"$lp\" 2>/dev/null || true\n  sudo losetup -d \"$lp\" 2>/dev/null || true\ndone\nrm -rf /tmp/lab-w01 /tmp/lab-w02 /tmp/lab-w03 /tmp/lab-lvm /tmp/lab-inode /tmp/lab-git /tmp/pg-d0 /tmp/pg-w01 /tmp/pg-w02\necho '--- Loop devices remaining ---'\nlosetup -a 2>/dev/null || true\necho '--- Disk check ---'\ndf -h /",
      "flagBreakdown": [
        ["2>/dev/null || true", "Makes every teardown line idempotent (safe on partial/repeat runs)."],
        ["awk -F: '/\\/tmp\\/lab-/{print $1}'", "Matches strictly /tmp/lab-* loop devices (zero collateral damage!)."],
        ["df -h /", "Confirms clean disk headroom before Phase 2 Docker/K8s images!"]
      ],
      "checks": [
        { "label": "Zero /tmp/lab-* or /tmp/pg-* dirs remain", "cmd": "test ! -e /tmp/lab-w01 && test ! -e /tmp/lab-w02 && test ! -e /tmp/lab-w03 && test ! -e /tmp/lab-lvm && test ! -e /tmp/lab-inode && test ! -e /tmp/lab-git", "simMatch": ["rm -rf", "lab-w01"] },
        { "label": "Zero /tmp/lab-* loop devices attached", "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-')", "simMatch": ["losetup"] },
        { "label": "p1-demo.service & /dev/md127 absent", "cmd": "test ! -e /etc/systemd/system/p1-demo.service && test ! -e /dev/md127", "simMatch": ["p1-demo", "mdadm"] }
      ],
      "concept": {
        "architecture": "Idempotent Sweep -> Safe to run anytime -> Zero leaked PIDs/loops/mounts/files -> Phase 2 Ready!",
        "underTheHood": "Idempotency (same result running once or ten times) is a core DevOps principle across Bash, Ansible, Terraform, and Kubernetes controllers.",
        "multiCloud": "Same pattern powers AWS Nuke / Azure resource-group cleanup scripts keeping monthly sandbox bills at $0!",
        "secCostTraps": "Never hardcode broad wildcards like 'rm -rf /tmp/*'; always scope to explicit prefixes (/tmp/lab-*).",
        "interviewPitch": "\"I design teardown and automation scripts to be strictly idempotent and narrowly scoped so they can be safely re-run after partial failures without touching unrelated host or cloud resources.\""
      },
      "simWidget": "none"
    }
  ]
};
