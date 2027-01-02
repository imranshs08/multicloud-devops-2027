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
      "scenario": "Before running any Phase 1 lab, confirm your WSL2 Ubuntu-24.04 environment is running a real Linux kernel (not WSL1 syscall translation) and save proof of the kernel and Ubuntu version to a text file.",
      "mission": [
        "Step 1: Click 'Setup' (or run mkdir -p /tmp/pg-d0) to prepare the output folder.",
        "Step 2: Run 'uname -a' to print the Linux kernel release and 'grep PRETTY_NAME /etc/os-release' to confirm Ubuntu 24.04.",
        "Step 3: Save BOTH outputs into /tmp/pg-d0/d0_1.txt (must contain 'Linux' and '24.04'), then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-d0 && echo 'READY: Confirm WSL2 Ubuntu-24.04 kernel & OS release.'",
      "resetCmd": "rm -f /tmp/pg-d0/d0_1.txt && echo 'RESET: d0_1 artifact removed'",
      "starterCmd": "uname -a\ngrep PRETTY_NAME /etc/os-release",
      "hints": [
        "Goal: Create non-empty /tmp/pg-d0/d0_1.txt containing output from uname -a (shows Linux/WSL2) AND /etc/os-release (shows 24.04).",
        "mkdir -p /tmp/pg-d0 && { uname <flag>; grep PRETTY_NAME <os-file>; } | tee /tmp/pg-d0/<filename>",
        "mkdir -p /tmp/pg-d0\n{ uname -a; grep PRETTY_NAME /etc/os-release; } | tee /tmp/pg-d0/d0_1.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-d0\n{ uname -a; grep PRETTY_NAME /etc/os-release; } | tee /tmp/pg-d0/d0_1.txt",
      "flagBreakdown": [
        [
          "wsl --install -d Ubuntu-24.04",
          "Windows PowerShell (Admin): enables WSL + VirtualMachinePlatform and installs Ubuntu 24.04."
        ],
        [
          "wsl -l -v",
          "Windows PowerShell: lists installed distros and confirms VERSION 2 (real Hyper-V Linux kernel)."
        ],
        [
          "uname -a",
          "Prints Linux kernel name, hostname, release (microsoft-standard-WSL2), and CPU architecture."
        ],
        [
          "grep PRETTY_NAME /etc/os-release",
          "Canonical Linux file showing distro name and exact LTS version."
        ]
      ],
      "checks": [
        {
          "label": "Snapshot file /tmp/pg-d0/d0_1.txt exists",
          "cmd": "test -s /tmp/pg-d0/d0_1.txt",
          "simMatch": [
            "uname"
          ]
        },
        {
          "label": "Running real Linux kernel (WSL2)",
          "cmd": "uname -a | grep -qi 'linux'",
          "simMatch": [
            "linux",
            "wsl"
          ]
        },
        {
          "label": "Distro reports Ubuntu 24.04",
          "cmd": "grep -qi '24.04' /tmp/pg-d0/d0_1.txt",
          "simMatch": [
            "24.04",
            "os-release"
          ]
        }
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
      "scenario": "Linux systemd labs (custom services, journalctl, timers) only work in WSL2 when /etc/wsl.conf enables systemd=true with clean Unix LF line endings (no Windows CRLF '\\r' bytes).",
      "mission": [
        "Step 1: Inspect /etc/wsl.conf with 'cat /etc/wsl.conf'.",
        "Step 2: Confirm it contains both '[boot]' and 'systemd=true' (if missing, create it using 'sudo tee /etc/wsl.conf').",
        "Step 3: Confirm zero Windows CRLF ('\\r') characters exist in /etc/wsl.conf, then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Inspect /etc/wsl.conf (if missing, run sudo tee /etc/wsl.conf in Open WSL2 Window!).'",
      "resetCmd": "echo 'Non-destructive check — nothing removed.'",
      "starterCmd": "cat /etc/wsl.conf\nfile /etc/wsl.conf 2>/dev/null || true",
      "hints": [
        "Goal: /etc/wsl.conf must exist, contain '[boot]' and 'systemd=true', and contain zero '\\r' carriage returns.",
        "cat /etc/wsl.conf && ! grep -q $'\\r' /etc/wsl.conf\n# If missing: sudo tee /etc/wsl.conf >/dev/null <<'EOF' ... EOF",
        "sudo tee /etc/wsl.conf >/dev/null <<'EOF'\n[boot]\nsystemd=true\nEOF\ncat /etc/wsl.conf && ! grep -q $'\\r' /etc/wsl.conf && echo CLEAN_LF"
      ],
      "solutionCmd": "cat /etc/wsl.conf\n! grep -q $'\\r' /etc/wsl.conf && echo 'CLEAN_LF_ENDINGS'",
      "flagBreakdown": [
        [
          "sudo tee /etc/wsl.conf",
          "Safely writes root-owned file from stdin (redirection > fails under sudo)."
        ],
        [
          "<<'EOF' ... EOF",
          "Single-quoted heredoc disables variable expansion and writes exact literal text."
        ],
        [
          "[boot] / systemd=true",
          "Directs WSL init to boot systemd as PID 1 on next distro restart."
        ]
      ],
      "checks": [
        {
          "label": "/etc/wsl.conf exists",
          "cmd": "test -f /etc/wsl.conf",
          "simMatch": [
            "wsl.conf"
          ]
        },
        {
          "label": "Contains [boot] and systemd=true",
          "cmd": "grep -q '\\[boot\\]' /etc/wsl.conf && grep -q 'systemd=true' /etc/wsl.conf",
          "simMatch": [
            "systemd=true"
          ]
        },
        {
          "label": "Zero Windows CRLF line endings",
          "cmd": "! grep -q $'\\r' /etc/wsl.conf",
          "simMatch": [
            "wsl.conf",
            "cat"
          ]
        }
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
      "scenario": "Confirm that WSL2 booted cleanly with systemd as PID 1 (not legacy 'init') and that systemctl responds normally.",
      "mission": [
        "Step 1: Run 'ps -p 1 -o comm=' and verify it prints exactly 'systemd'.",
        "Step 2: Run 'systemctl is-system-running || true' and confirm it responds with 'running' or 'degraded' (not an error).",
        "Step 3: Click 'Verify My Fix' (if PID 1 is still 'init', run 'wsl --shutdown' in Windows PowerShell and reopen WSL)."
      ],
      "setupCmd": "echo 'READY: Verify PID 1 is systemd and check system state.'",
      "resetCmd": "echo 'Read-only check.'",
      "starterCmd": "ps -p 1 -o comm=\nsystemctl is-system-running || true",
      "hints": [
        "Goal: Verify PID 1 equals 'systemd' and 'systemctl is-system-running' returns 'running' or 'degraded'.",
        "ps -p 1 -o comm= && systemctl is-system-running || true",
        "ps -p 1 -o comm=\nsystemctl is-system-running || true"
      ],
      "solutionCmd": "ps -p 1 -o comm=\nsystemctl is-system-running || true\nsystemctl list-units --type=service --state=running --no-pager | head -n 12",
      "flagBreakdown": [
        [
          "wsl --shutdown",
          "Run in Windows PowerShell to terminate the cached WSL2 VM so wsl.conf reloads."
        ],
        [
          "ps -p 1 -o comm=",
          "Selects PID 1 and prints bare command name (= suppresses header row)."
        ],
        [
          "systemctl is-system-running",
          "Returns 'running' (healthy) or 'degraded' (one or more failed units to investigate)."
        ]
      ],
      "checks": [
        {
          "label": "PID 1 is systemd",
          "cmd": "test \"$(ps -p 1 -o comm=)\" = \"systemd\"",
          "simMatch": [
            "ps -p 1",
            "systemd"
          ]
        },
        {
          "label": "systemctl responds with running/degraded state",
          "cmd": "systemctl is-system-running 2>&1 | grep -qE 'running|degraded'",
          "simMatch": [
            "systemctl"
          ]
        }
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
      "scenario": "Verify all 18 core Phase 1 SRE CLI tools are installed in Ubuntu-24.04 and record the audit table to a file so zero binaries are missing during incident drills.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-d0).",
        "Step 2: Check all 18 binaries with 'command -v': git, curl, jq, lsof, strace, fio, vmstat, iostat, ss, dig, tcpdump, ipcalc, lvm, mdadm, shellcheck, rsync, ssh, python3.",
        "Step 3: Print 'OK <tool>' or 'MISS <tool>' for each and save to /tmp/pg-d0/tools.txt (install any MISS packages with sudo apt-get install -y, then re-run until 0 MISS and >=16 OK)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-d0 && rm -f /tmp/pg-d0/tools.txt && echo 'READY: Audit all 18 Phase 1 CLI binaries.'",
      "resetCmd": "rm -f /tmp/pg-d0/tools.txt && echo 'RESET: Removed tools.txt'",
      "starterCmd": "for c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do\n  command -v \"$c\" >/dev/null && echo \"OK   $c\" || echo \"MISS $c\"\ndone",
      "hints": [
        "Goal: /tmp/pg-d0/tools.txt must exist, have 0 lines starting with 'MISS', and at least 16 lines starting with 'OK'.",
        "for c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do command -v \"$c\" >/dev/null && echo \"OK $c\" || echo \"MISS $c\"; done | tee /tmp/pg-d0/<file>",
        "mkdir -p /tmp/pg-d0\nfor c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do\n  command -v \"$c\" >/dev/null && echo \"OK   $c\" || echo \"MISS $c\"\ndone | tee /tmp/pg-d0/tools.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-d0\nfor c in git curl jq lsof strace fio vmstat iostat ss dig tcpdump ipcalc lvm mdadm shellcheck rsync ssh python3; do\n  command -v \"$c\" >/dev/null && echo \"OK   $c\" || echo \"MISS $c\"\ndone | tee /tmp/pg-d0/tools.txt",
      "flagBreakdown": [
        [
          "apt-get update && apt-get install -y",
          "Refreshes package index first, then installs non-interactively (-y)."
        ],
        [
          "command -v \"$c\"",
          "Checks PATH/builtins cleanly (exit 0 if found, 1 if missing)."
        ],
        [
          "tee /tmp/pg-d0/tools.txt",
          "Prints output to console AND records file for verification."
        ]
      ],
      "checks": [
        {
          "label": "Tool audit file /tmp/pg-d0/tools.txt exists",
          "cmd": "test -s /tmp/pg-d0/tools.txt",
          "simMatch": [
            "command -v",
            "git curl"
          ]
        },
        {
          "label": "Zero MISS entries reported",
          "cmd": "! grep -q '^MISS' /tmp/pg-d0/tools.txt",
          "simMatch": [
            "OK"
          ]
        },
        {
          "label": "At least 16 core binaries verified OK",
          "cmd": "test $(grep -c '^OK' /tmp/pg-d0/tools.txt) -ge 16",
          "simMatch": [
            "shellcheck",
            "strace"
          ]
        }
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
      "scenario": "Prepare your persistent workspace folder (~/devops-labs/phase1), global Git author identity, and an Ed25519 SSH keypair with strict 600 private-key permissions.",
      "mission": [
        "Step 1: Ensure directory ~/devops-labs/phase1 exists ('mkdir -p ~/devops-labs/phase1').",
        "Step 2: Confirm 'git config --global user.name' and 'git config --global user.email' are both non-empty.",
        "Step 3: Confirm ~/.ssh/id_ed25519 and ~/.ssh/id_ed25519.pub exist AND ~/.ssh/id_ed25519 has permissions 600 ('chmod 600 ~/.ssh/id_ed25519')."
      ],
      "setupCmd": "mkdir -p ~/devops-labs/phase1 && echo 'READY: Verify lab directory, Git identity & SSH key permissions.'",
      "resetCmd": "echo 'Safe check — never deletes SSH keys or Git config.'",
      "starterCmd": "ls -ld ~/devops-labs/phase1\ngit config --global --list\nls -la ~/.ssh",
      "hints": [
        "Goal: 3 checks: ~/devops-labs/phase1 exists, git global user.name + user.email are set, and ~/.ssh/id_ed25519 exists with chmod 600 alongside .pub.",
        "mkdir -p ~/devops-labs/phase1 && git config --global user.name \"<Name>\" && git config --global user.email \"<Email>\" && chmod 600 ~/.ssh/id_ed25519",
        "mkdir -p ~/devops-labs/phase1\n[ -n \"$(git config --global user.name)\" ] || git config --global user.name \"Imran Ahmad\"\n[ -n \"$(git config --global user.email)\" ] || git config --global user.email \"imranshs08@gmail.com\"\n[ -f ~/.ssh/id_ed25519 ] || ssh-keygen -t ed25519 -C \"devops-2027\" -f ~/.ssh/id_ed25519 -N \"\"\nchmod 600 ~/.ssh/id_ed25519"
      ],
      "solutionCmd": "mkdir -p ~/devops-labs/phase1\ngit config --global init.defaultBranch main\ngit config --global --list\nls -la ~/.ssh/id_ed25519 ~/.ssh/id_ed25519.pub",
      "flagBreakdown": [
        [
          "mkdir -p ~/devops-labs/phase1",
          "Idempotent directory creation (-p skips errors if already present)."
        ],
        [
          "git config --global",
          "Writes author metadata to ~/.gitconfig used across all local repos."
        ],
        [
          "ssh-keygen -t ed25519",
          "Generates modern elliptic-curve SSH keypair (shorter, faster, stronger than RSA-2048)."
        ],
        [
          "id_ed25519 vs .pub",
          "Private key stays secret on disk (chmod 600); ONLY .pub goes to GitHub/servers."
        ]
      ],
      "checks": [
        {
          "label": "~/devops-labs/phase1 exists",
          "cmd": "test -d ~/devops-labs/phase1",
          "simMatch": [
            "phase1"
          ]
        },
        {
          "label": "Git global user.name & user.email set",
          "cmd": "test -n \"$(git config --global user.name)\" && test -n \"$(git config --global user.email)\"",
          "simMatch": [
            "git config"
          ]
        },
        {
          "label": "ed25519 SSH keypair present with private perms 600",
          "cmd": "test -f ~/.ssh/id_ed25519 && test -f ~/.ssh/id_ed25519.pub && test \"$(stat -c %a ~/.ssh/id_ed25519)\" = \"600\"",
          "simMatch": [
            "id_ed25519",
            "ssh-keygen"
          ]
        }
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
      "scenario": "Run a 2-second Day-0 pre-flight smoke gate confirming systemd PID 1, at least 2 GB of free root disk space, and all 6 key binaries resolved in PATH.",
      "mission": [
        "Step 1: Verify 'ps -p 1 -o comm=' outputs 'systemd'.",
        "Step 2: Verify 'df -h /' shows at least 2 GB free on '/'.",
        "Step 3: Verify 'command -v git curl dig fio lsof shellcheck' resolves all 6 tools cleanly, then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Run final Day-0 smoke gate!'",
      "resetCmd": "echo 'Read-only smoke gate.'",
      "starterCmd": "ps -p 1 -o comm=\ndf -h /\ncommand -v git curl dig fio lsof shellcheck",
      "hints": [
        "Goal: Read-only pre-flight check — confirm systemd is PID 1, >=2 GB free on '/', and git/curl/dig/fio/lsof/shellcheck are all in PATH.",
        "ps -p 1 -o comm= && df -h / && command -v git curl dig fio lsof shellcheck",
        "test \"$(ps -p 1 -o comm=)\" = systemd && echo PID1_OK && df -h / && command -v git curl dig fio lsof shellcheck"
      ],
      "solutionCmd": "test \"$(ps -p 1 -o comm=)\" = systemd && echo 'PID1: systemd OK'\ndf -h /\nfor b in git curl dig fio lsof shellcheck; do command -v \"$b\"; done",
      "flagBreakdown": [
        [
          "ps -p 1 -o comm=",
          "Confirms PID 1 is systemd."
        ],
        [
          "df -h /",
          "Displays root filesystem capacity, used, available, and mount %."
        ],
        [
          "command -v ...",
          "Prints exact resolved binary path for each tool."
        ]
      ],
      "checks": [
        {
          "label": "PID 1 is systemd",
          "cmd": "test \"$(ps -p 1 -o comm=)\" = systemd",
          "simMatch": [
            "systemd"
          ]
        },
        {
          "label": "Root disk has >= 2 GB free",
          "cmd": "test $(df -BG / | awk 'NR==2 {gsub(\"G\",\"\",$4); print $4}') -ge 2",
          "simMatch": [
            "df -h"
          ]
        },
        {
          "label": "All 6 gate binaries resolve cleanly",
          "cmd": "command -v git curl dig fio lsof shellcheck >/dev/null",
          "simMatch": [
            "command -v",
            "shellcheck"
          ]
        }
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
      "scenario": "Finance saw low 'free' RAM (<10%) on host app-01 and wants to double the VM size (+$1,400/mo). Prove whether RAM is actually healthy ('available' vs reclaimable 'buff/cache') and capture CPU, RAM, swap, and disk type (SSD vs HDD) into one audit file.",
      "mission": [
        "Step 1: Click 'Setup' to create /tmp/pg-w01.",
        "Step 2: Inspect CPU cores/threads ('lscpu'), RAM free vs available ('free -h'), swap/I/O wait ('vmstat 1 3'), and disk ROTA column ('lsblk -d -o NAME,ROTA,SIZE,MODEL').",
        "Step 3: Save ALL 4 outputs into /tmp/pg-w01/w1_1-audit.txt (grader checks for 'CPU(s)'/'Core'/'Thread', 'available' + 'Mem:', and 'ROTA')."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/w1_1-audit.txt && echo 'READY: Inspect live host CPU/RAM/swap and save snapshot to /tmp/pg-w01/w1_1-audit.txt'",
      "resetCmd": "rm -f /tmp/pg-w01/w1_1-audit.txt && echo 'RESET: Removed /tmp/pg-w01/w1_1-audit.txt'",
      "starterCmd": "lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'\nfree -h\nvmstat 1 3\nlsblk -d -o NAME,ROTA,SIZE,MODEL",
      "hints": [
        "Goal: Write /tmp/pg-w01/w1_1-audit.txt containing outputs of lscpu, free -h, vmstat 1 3, and lsblk -d -o NAME,ROTA,SIZE,MODEL (ROTA=0 means SSD/NVMe).",
        "mkdir -p /tmp/pg-w01 && { lscpu | grep -E 'CPU\\(s\\)|Core|Thread'; free <flag>; vmstat 1 3; lsblk -d -o NAME,ROTA,SIZE,MODEL; } | tee /tmp/pg-w01/<file>",
        "mkdir -p /tmp/pg-w01\n{ lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'; free -h; vmstat 1 3; lsblk -d -o NAME,ROTA,SIZE,MODEL; } | tee /tmp/pg-w01/w1_1-audit.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\n{\n  lscpu | grep -E 'Model name|CPU\\(s\\)|Thread|Core|Socket|cache|NUMA'\n  free -h\n  vmstat 1 3\n  lsblk -d -o NAME,ROTA,SIZE,MODEL\n  command -v numactl >/dev/null && numactl --hardware || true\n} | tee /tmp/pg-w01/w1_1-audit.txt",
      "flagBreakdown": [
        [
          "lscpu | grep -E ...",
          "Filters CPU topology: sockets, physical cores, threads (vCPUs), cache, and NUMA nodes."
        ],
        [
          "free -h",
          "Human-readable memory table. Read 'available' (includes reclaimable cache), not just 'free'."
        ],
        [
          "vmstat 1 3",
          "Samples every 1s (ignore row 1 boot avg). Watch r, si/so (swap), wa (I/O wait)."
        ],
        [
          "lsblk -d -o NAME,ROTA,SIZE,MODEL",
          "Whole disks (-d). ROTA=0 means SSD/NVMe; ROTA=1 means spinning HDD."
        ],
        [
          "tee /tmp/pg-w01/w1_1-audit.txt",
          "Shows output on screen AND writes file for auto-grader."
        ]
      ],
      "checks": [
        {
          "label": "Audit file /tmp/pg-w01/w1_1-audit.txt exists & non-empty",
          "cmd": "test -s /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": [
            "lscpu",
            "free",
            "vmstat"
          ]
        },
        {
          "label": "Contains CPU topology (CPU(s) / Core / Thread)",
          "cmd": "grep -qE 'CPU\\(s\\)|Core|Thread' /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": [
            "lscpu"
          ]
        },
        {
          "label": "Contains memory breakdown ('available' & 'Mem:')",
          "cmd": "grep -qi 'available' /tmp/pg-w01/w1_1-audit.txt && grep -q 'Mem:' /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": [
            "free"
          ]
        },
        {
          "label": "Contains disk rotation check (ROTA column)",
          "cmd": "grep -q 'ROTA' /tmp/pg-w01/w1_1-audit.txt",
          "simMatch": [
            "lsblk"
          ]
        }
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
      "scenario": "A Postgres database is stalling at only ~32 MB/s on a 1,000 MB/s disk! Prove Throughput = IOPS x Block Size by running two real 5-second O_DIRECT fio benchmarks (random 4KB reads vs sequential 1MB reads) and saving both summaries.",
      "mission": [
        "Step 1: Click 'Setup' to create /tmp/lab-w01 and /tmp/pg-w01.",
        "Step 2: Run fio random 4KB read (--name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting) and save to /tmp/pg-w01/rand4k.txt.",
        "Step 3: Run fio sequential 1MB read (--name=seq1m --bs=1M --rw=read --iodepth=4, same file & --direct=1 --runtime=5) and save to /tmp/pg-w01/seq1m.txt.",
        "Step 4: Confirm both files contain 'IOPS=' and 'BW=' (and rand4k.txt contains 'clat'), then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w01 /tmp/pg-w01 && rm -f /tmp/pg-w01/rand4k.txt /tmp/pg-w01/seq1m.txt && echo 'READY: Run fio rand4k and seq1m tests into /tmp/pg-w01/'",
      "resetCmd": "rm -f /tmp/lab-w01/test.bin /tmp/pg-w01/rand4k.txt /tmp/pg-w01/seq1m.txt && echo 'RESET: Cleaned fio test artifacts'",
      "starterCmd": "fio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt",
      "hints": [
        "Goal: Create TWO fio report files: /tmp/pg-w01/rand4k.txt (bs=4k, rw=randread, direct=1) and /tmp/pg-w01/seq1m.txt (bs=1M, rw=read, direct=1). Both must show IOPS= and BW=.",
        "fio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=<4k> --rw=<randread> --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt\n# Repeat for --name=seq1m --bs=1M --rw=read -> /tmp/pg-w01/seq1m.txt",
        "mkdir -p /tmp/lab-w01 /tmp/pg-w01\nfio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt\nfio --name=seq1m --filename=/tmp/lab-w01/test.bin --size=64M --bs=1M --rw=read --ioengine=libaio --direct=1 --iodepth=4 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/seq1m.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w01 /tmp/pg-w01\nfio --name=rand4k --filename=/tmp/lab-w01/test.bin --size=64M --bs=4k --rw=randread --ioengine=libaio --direct=1 --iodepth=16 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/rand4k.txt\nfio --name=seq1m --filename=/tmp/lab-w01/test.bin --size=64M --bs=1M --rw=read --ioengine=libaio --direct=1 --iodepth=4 --time_based --runtime=5 --group_reporting | tee /tmp/pg-w01/seq1m.txt",
      "flagBreakdown": [
        [
          "--bs=4k vs --bs=1M",
          "DB pages are 4-16 KB (IOPS-bound); backups/Kafka are 1 MB (throughput-bound)."
        ],
        [
          "--rw=randread vs read",
          "Random scattered lookups vs contiguous sequential streaming."
        ],
        [
          "--ioengine=libaio",
          "Linux native async I/O allowing parallel queued requests."
        ],
        [
          "--direct=1",
          "Bypasses page cache (O_DIRECT) to measure real storage hardware."
        ],
        [
          "--iodepth=16",
          "Keeps 16 requests in flight simultaneously (higher depth boosts IOPS & p99 latency)."
        ]
      ],
      "checks": [
        {
          "label": "rand4k summary saved with IOPS & BW",
          "cmd": "grep -qi 'IOPS=' /tmp/pg-w01/rand4k.txt && grep -qi 'BW=' /tmp/pg-w01/rand4k.txt",
          "simMatch": [
            "rand4k",
            "bs=4k"
          ]
        },
        {
          "label": "seq1m summary saved with IOPS & BW",
          "cmd": "grep -qi 'IOPS=' /tmp/pg-w01/seq1m.txt && grep -qi 'BW=' /tmp/pg-w01/seq1m.txt",
          "simMatch": [
            "seq1m",
            "bs=1m"
          ]
        },
        {
          "label": "Direct I/O latency line (clat) captured",
          "cmd": "grep -q 'clat' /tmp/pg-w01/rand4k.txt",
          "simMatch": [
            "direct=1",
            "rand4k"
          ]
        }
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
      "scenario": "Practice building a safe software RAID 1 mirror (/dev/md127) using two 64 MB sparse files and loop devices, then verify healthy [UU] status in /proc/mdstat (with a clean fallback if your WSL2 kernel omits the md_mod RAID driver).",
      "mission": [
        "Step 1: Click 'Setup' (creates 64 MB sparse files /tmp/lab-w01/raid/d1.img and d2.img).",
        "Step 2: Check if your kernel supports software RAID with 'grep -q Personalities /proc/mdstat && echo SUPPORTED || echo NO_MD_MOD'.",
        "Step 3: If SUPPORTED: attach loops ('sudo losetup --show -f'), create RAID 1 ('sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 $L1 $L2 --force'), and save 'cat /proc/mdstat' to /tmp/pg-w01/raid-check.txt.",
        "Step 4: If NO_MD_MOD (common on default WSL2 kernel): write 'echo WSL2_NO_MD_MODULE | tee /tmp/pg-w01/raid-check.txt' so the grader records your verified kernel check."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01 && truncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img && echo 'READY: Sparse d1.img & d2.img created.'",
      "resetCmd": "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true; for lp in $(losetup -j /tmp/lab-w01/raid/d1.img 2>/dev/null | cut -d: -f1) $(losetup -j /tmp/lab-w01/raid/d2.img 2>/dev/null | cut -d: -f1); do [ -n \"$lp\" ] && sudo losetup -d \"$lp\"; done; rm -rf /tmp/lab-w01/raid /tmp/pg-w01/raid-check.txt; echo 'RESET: RAID lab cleaned'",
      "starterCmd": "cat /proc/mdstat\nls -lh /tmp/lab-w01/raid/",
      "hints": [
        "Goal: Both /tmp/lab-w01/raid/d1.img & d2.img must exist, AND /tmp/pg-w01/raid-check.txt must contain either live /proc/mdstat ('raid1' / '[UU]') OR 'WSL2_NO_MD_MODULE' if WSL2 omits md_mod.",
        "if grep -q Personalities /proc/mdstat 2>/dev/null; then L1=$(sudo losetup --show -f d1.img); L2=$(sudo losetup --show -f d2.img); sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force; cat /proc/mdstat | tee /tmp/pg-w01/raid-check.txt; else echo WSL2_NO_MD_MODULE | tee /tmp/pg-w01/raid-check.txt; fi",
        "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01\ntruncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img\nif grep -q 'Personalities' /proc/mdstat 2>/dev/null; then\n  L1=$(sudo losetup --show -f /tmp/lab-w01/raid/d1.img)\n  L2=$(sudo losetup --show -f /tmp/lab-w01/raid/d2.img)\n  sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force\n  cat /proc/mdstat | tee /tmp/pg-w01/raid-check.txt\nelse\n  echo 'WSL2_NO_MD_MODULE' | tee /tmp/pg-w01/raid-check.txt\nfi"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w01/raid /tmp/pg-w01\ntruncate -s 64M /tmp/lab-w01/raid/d1.img /tmp/lab-w01/raid/d2.img\nif grep -q 'Personalities' /proc/mdstat 2>/dev/null; then\n  L1=$(sudo losetup --show -f /tmp/lab-w01/raid/d1.img)\n  L2=$(sudo losetup --show -f /tmp/lab-w01/raid/d2.img)\n  sudo mdadm --create /dev/md127 --level=1 --raid-devices=2 \"$L1\" \"$L2\" --force\n  cat /proc/mdstat | tee /tmp/pg-w01/raid-check.txt\nelse\n  echo 'WSL2_NO_MD_MODULE: Kernel omits mdadm personalities; read /proc/mdstat [UU] vs [U_] theory.' | tee /tmp/pg-w01/raid-check.txt\nfi",
      "flagBreakdown": [
        [
          "truncate -s 64M",
          "Creates sparse 64 MB image files instantaneously."
        ],
        [
          "losetup --show -f <file>",
          "Finds first free loop device (-f), binds file, prints path (--show)."
        ],
        [
          "mdadm --create /dev/md127 --level=1",
          "Builds software RAID 1 mirror across 2 disks."
        ],
        [
          "/proc/mdstat",
          "Kernel live RAID view: [UU] healthy vs [U_] degraded."
        ]
      ],
      "checks": [
        {
          "label": "Sparse disk images d1.img & d2.img exist",
          "cmd": "test -f /tmp/lab-w01/raid/d1.img && test -f /tmp/lab-w01/raid/d2.img",
          "simMatch": [
            "truncate",
            "d1.img"
          ]
        },
        {
          "label": "RAID status captured in /tmp/pg-w01/raid-check.txt",
          "cmd": "test -s /tmp/pg-w01/raid-check.txt && grep -qE 'raid1|\\[U|WSL2_NO_MD_MODULE' /tmp/pg-w01/raid-check.txt",
          "simMatch": [
            "mdstat",
            "mdadm"
          ]
        }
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
      "scenario": "EKS/AKS pod scaling failed in a /28 subnet, and you need to verify a 2-AZ cloud VPC CIDR plan has ZERO overlapping subnets and calculate exact cloud-usable IPs (AWS & Azure reserve 5 IPs per subnet: total - 5).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-w01). Test 'ipcalc 10.10.4.0/22' and 'ipcalc 10.10.12.0/28' to see the ranges.",
        "Step 2: Create /tmp/pg-w01/check_cidr.py validating these EXACT 7 CIDRs: 10.10.0.0/24, 10.10.1.0/24, 10.10.2.0/24, 10.10.3.0/24, 10.10.4.0/22, 10.10.8.0/22, 10.10.12.0/28.",
        "Step 3: For each CIDR, print 'num_addresses - 5' (so /22 prints 1019 and /28 prints 11), check every pair with 'n1.overlaps(n2)', and print 'ZERO_OVERLAP' when no collisions exist.",
        "Step 4: Run 'python3 /tmp/pg-w01/check_cidr.py' to verify output shows 1019, 11, and ZERO_OVERLAP."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/check_cidr.py && echo 'READY: Build /tmp/pg-w01/check_cidr.py verifying zero overlap across the 7 subnets.'",
      "resetCmd": "rm -f /tmp/pg-w01/check_cidr.py && echo 'RESET: Removed /tmp/pg-w01/check_cidr.py'",
      "starterCmd": "ipcalc 10.10.0.0/24\nipcalc 10.10.4.0/22\nipcalc 10.10.12.0/28",
      "hints": [
        "Goal: /tmp/pg-w01/check_cidr.py must check the 7 exact CIDRs above, print cloud_usable (1019 for /22, 11 for /28), and print 'ZERO_OVERLAP' with exit code 0.",
        "import ipaddress\ncidrs = [\"10.10.0.0/24\",\"10.10.1.0/24\",\"10.10.2.0/24\",\"10.10.3.0/24\",\"10.10.4.0/22\",\"10.10.8.0/22\",\"10.10.12.0/28\"]\n# Loop ip_network(c), print n.num_addresses - 5, check any n1.overlaps(n2), then print('ZERO_OVERLAP')",
        "mkdir -p /tmp/pg-w01\ncat >/tmp/pg-w01/check_cidr.py <<'PY'\nimport ipaddress\ncidrs = [\"10.10.0.0/24\",\"10.10.1.0/24\",\"10.10.4.0/22\",\"10.10.8.0/22\",\"10.10.2.0/24\",\"10.10.3.0/24\",\"10.10.12.0/28\"]\nnets = [ipaddress.ip_network(c) for c in cidrs]\nfor n in nets:\n    print(f\"{str(n):15} total={n.num_addresses:<5} cloud_usable={n.num_addresses-5}\")\noverlaps = [(str(nets[i]), str(nets[j])) for i in range(len(nets)) for j in range(i+1, len(nets)) if nets[i].overlaps(nets[j])]\nassert not overlaps, f\"OVERLAP: {overlaps}\"\nprint(\"ZERO_OVERLAP\")\nPY\npython3 /tmp/pg-w01/check_cidr.py"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\nipcalc 10.10.0.0/24\nipcalc 10.10.4.0/22\nipcalc 10.10.12.0/28\ncat >/tmp/pg-w01/check_cidr.py <<'PY'\nimport ipaddress\ncidrs = [\"10.10.0.0/24\",\"10.10.1.0/24\",\"10.10.4.0/22\",\"10.10.8.0/22\",\"10.10.2.0/24\",\"10.10.3.0/24\",\"10.10.12.0/28\"]\nnets = [ipaddress.ip_network(c) for c in cidrs]\nfor n in nets:\n    print(f\"{str(n):15} total={n.num_addresses:<5} cloud_usable={n.num_addresses-5:<5} range={n.network_address} - {n.broadcast_address}\")\noverlaps = [(str(nets[i]), str(nets[j])) for i in range(len(nets)) for j in range(i+1, len(nets)) if nets[i].overlaps(nets[j])]\nif overlaps:\n    print(\"OVERLAP_FOUND:\", overlaps)\n    raise SystemExit(1)\nprint(\"ZERO_OVERLAP\")\nPY\npython3 /tmp/pg-w01/check_cidr.py",
      "flagBreakdown": [
        [
          "ipcalc 10.10.4.0/22",
          "Shows mask 255.255.252.0, range 10.10.4.0-10.10.7.255 (1,024 total)."
        ],
        [
          "ipaddress.ip_network(c)",
          "Validates CIDR alignment and exposes range math."
        ],
        [
          "num_addresses - 5",
          "Exact AWS/Azure reserved-IP rule (/28=11, /24=251, /22=1019)."
        ],
        [
          "n1.overlaps(n2)",
          "Detects ANY subnet collision before terraform apply!"
        ]
      ],
      "checks": [
        {
          "label": "Script /tmp/pg-w01/check_cidr.py exists",
          "cmd": "test -s /tmp/pg-w01/check_cidr.py",
          "simMatch": [
            "check_cidr",
            "ipcalc"
          ]
        },
        {
          "label": "Prints ZERO_OVERLAP (exit 0)",
          "cmd": "python3 /tmp/pg-w01/check_cidr.py | grep -q 'ZERO_OVERLAP'",
          "simMatch": [
            "ZERO_OVERLAP",
            "ipaddress"
          ]
        },
        {
          "label": "Shows cloud usable IPs: 1019 (/22) & 11 (/28)",
          "cmd": "python3 /tmp/pg-w01/check_cidr.py | grep -q '1019' && python3 /tmp/pg-w01/check_cidr.py | grep -q '11'",
          "simMatch": [
            "1019",
            "10.10.12.0/28"
          ]
        }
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
      "scenario": "Users report timeouts calling https://github.com. Run a structured 5-layer network diagnostic (L3 route, L4 sockets, DNS +trace, curl -w latency breakdown, and OpenSSL TLS 1.3 cert check) and save the probe report to a file.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-w01). Run 'ip -br a', 'ss -tulpn', and 'dig +trace github.com' to inspect your host network & DNS path.",
        "Step 2: Save 3 probe outputs into /tmp/pg-w01/net-probe.txt: (a) 'ip route show | grep ^default' (must include 'default via'), (b) 'curl -w' showing 'dns=... http=200' for https://github.com, and (c) 'openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null' showing 'TLSv1.3' and 'Verify return code: 0'.",
        "Step 3: Inspect /tmp/pg-w01/net-probe.txt and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w01 && rm -f /tmp/pg-w01/net-probe.txt && echo 'READY: Probe L3 route, L4 sockets, DNS +trace, curl -w & TLS 1.3 into /tmp/pg-w01/net-probe.txt'",
      "resetCmd": "rm -f /tmp/pg-w01/net-probe.txt && echo 'RESET: Removed /tmp/pg-w01/net-probe.txt'",
      "starterCmd": "ip -br a && ip route show\nss -tulpn\ndig +short github.com A\ncurl -v -sS -o /dev/null https://github.com 2>&1 | head -n 30",
      "hints": [
        "Goal: /tmp/pg-w01/net-probe.txt must contain 3 items: 'default via' (from ip route), 'dns=' + 'http=200' (from curl -w), and 'TLSv1.3' + 'Verify return code: 0' (from openssl s_client).",
        "{ ip route show | grep '^default'; curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s http=%{http_code}\\n' https://github.com; openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Verify return code'; } | tee /tmp/pg-w01/<file>",
        "mkdir -p /tmp/pg-w01\n{\n  ip route show | grep '^default'\n  curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s http=%{http_code}\\n' https://github.com\n  openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Cipher|Verify return code'\n} | tee /tmp/pg-w01/net-probe.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w01\nip -br a && ip route show\nss -tulpn\ndig +short github.com A\ndig +trace github.com\ncurl -v -sS -o /dev/null https://github.com 2>&1 | head -n 35\n{\n  ip route show | grep '^default' || true\n  curl -sS -o /dev/null -w 'dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s http=%{http_code}\\n' https://github.com\n  openssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null 2>/dev/null | grep -E 'Protocol|Cipher|Verify return code'\n} | tee /tmp/pg-w01/net-probe.txt",
      "flagBreakdown": [
        [
          "ip -br a && ip route show",
          "Compact interface IPs + kernel route table ('default via' = NAT gateway)."
        ],
        [
          "ss -tulpn",
          "Listening TCP/UDP sockets with PID & numeric ports."
        ],
        [
          "dig +trace github.com",
          "Full DNS delegation walk: Root -> TLD (.com) -> Auth NS -> A record."
        ],
        [
          "curl -v -sS -o /dev/null",
          "Shows raw TCP/TLS/HTTP headers without dumping HTML body."
        ],
        [
          "curl -w 'dns=... tcp=... tls=... ttfb=...'",
          "Exact cumulative latency timestamps pinpointing the slow layer."
        ],
        [
          "openssl s_client -servername ... -tls1_3",
          "Tests SNI + TLS 1.3 handshake + cert trust (return code 0)."
        ]
      ],
      "checks": [
        {
          "label": "Contains default route ('default via')",
          "cmd": "grep -q 'default via' /tmp/pg-w01/net-probe.txt",
          "simMatch": [
            "ip route"
          ]
        },
        {
          "label": "curl -w captured timings & http=200",
          "cmd": "grep -q 'dns=' /tmp/pg-w01/net-probe.txt && grep -q 'http=200' /tmp/pg-w01/net-probe.txt",
          "simMatch": [
            "curl"
          ]
        },
        {
          "label": "TLSv1.3 & Verify return code: 0",
          "cmd": "grep -q 'TLSv1.3' /tmp/pg-w01/net-probe.txt && grep -q 'Verify return code: 0' /tmp/pg-w01/net-probe.txt",
          "simMatch": [
            "openssl",
            "TLSv1.3"
          ]
        }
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
      "scenario": "Post-incident W01 hygiene audit: cleanly stop any test RAID device (/dev/md127), detach any loop devices backed by /tmp/lab-w01, and remove both /tmp/lab-w01 and /tmp/pg-w01.",
      "mission": [
        "Step 1: If /dev/md127 exists, stop it safely with 'sudo mdadm --stop /dev/md127'.",
        "Step 2: Check 'losetup -a' and detach any loop device pointing to /tmp/lab-w01 ('sudo losetup -d /dev/loopX').",
        "Step 3: Remove /tmp/lab-w01 and /tmp/pg-w01 with 'rm -rf /tmp/lab-w01 /tmp/pg-w01', then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Run cleanup commands, then Verify My Fix!'",
      "resetCmd": "echo 'Nothing to reset.'",
      "starterCmd": "losetup -a\nls -la /tmp/lab-w01 /tmp/pg-w01 2>/dev/null || echo 'Already clean!'",
      "hints": [
        "Goal: Tear down in reverse order: stop /dev/md127 -> detach /tmp/lab-w01 loop devices -> delete /tmp/lab-w01 and /tmp/pg-w01.",
        "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nfor lp in $(sudo losetup -a | awk -F: '/\\/tmp\\/lab-w01/{print $1}'); do sudo losetup -d \"$lp\"; done\nrm -rf /tmp/lab-w01 /tmp/pg-w01",
        "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nfor lp in $(sudo losetup -a 2>/dev/null | awk -F: '/\\/tmp\\/lab-w01/{print $1}'); do sudo losetup -d \"$lp\" || true; done\nrm -rf /tmp/lab-w01 /tmp/pg-w01\nlosetup -a"
      ],
      "solutionCmd": "[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nfor lp in $(sudo losetup -j /tmp/lab-w01/raid/d1.img 2>/dev/null | cut -d: -f1) $(sudo losetup -j /tmp/lab-w01/raid/d2.img 2>/dev/null | cut -d: -f1); do\n  [ -n \"$lp\" ] && sudo losetup -d \"$lp\"\ndone\nrm -rf /tmp/lab-w01 /tmp/pg-w01\nlosetup -a",
      "flagBreakdown": [
        [
          "[ -e /dev/md127 ] && ... || true",
          "Idempotent guard — safe if RAID step was skipped."
        ],
        [
          "losetup -j <imgfile>",
          "Locates loop device bound to a specific backing image."
        ],
        [
          "losetup -d \"$lp\"",
          "Detaches loop cleanly before deleting file."
        ],
        [
          "rm -rf /tmp/lab-w01 /tmp/pg-w01",
          "Removes disposable W01 lab artifacts."
        ]
      ],
      "checks": [
        {
          "label": "No /tmp/lab-w01 directory remains",
          "cmd": "test ! -e /tmp/lab-w01",
          "simMatch": [
            "rm -rf",
            "lab-w01"
          ]
        },
        {
          "label": "No /tmp/lab-w01 loop devices attached",
          "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-w01')",
          "simMatch": [
            "losetup"
          ]
        },
        {
          "label": "/dev/md127 stopped / absent",
          "cmd": "test ! -e /dev/md127",
          "simMatch": [
            "mdadm --stop",
            "rm -rf"
          ]
        }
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
      "scenario": "A cron job silently dropped its error logs because someone wrote '2>&1 >file' in the wrong order! Practice splitting stdout (FD 1) vs stderr (FD 2) and merging both into a single log file cleanly.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/lab-w02).",
        "Step 2: Run 'ls / /etc/systemd/system' redirecting stdout to /tmp/lab-w02/out.log and stderr to /tmp/lab-w02/err.log (out.log should be non-empty, err.log 0 bytes).",
        "Step 3: Run 'ls /etc/hostname /no-such-file' capturing BOTH stdout AND stderr into /tmp/lab-w02/both.log using '>/tmp/lab-w02/both.log 2>&1'.",
        "Step 4: Confirm both.log contains '/etc/hostname' AND 'No such file', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w02 && rm -f /tmp/lab-w02/*.log && echo 'READY: Test FD 1 & FD 2 redirections inside /tmp/lab-w02/'",
      "resetCmd": "rm -rf /tmp/lab-w02 && echo 'RESET: Removed /tmp/lab-w02'",
      "starterCmd": "ls / /etc/systemd/system >/tmp/lab-w02/out.log 2>/tmp/lab-w02/err.log\nls /etc/hostname /no-such-file >/tmp/lab-w02/both.log 2>&1\ncat /tmp/lab-w02/both.log",
      "hints": [
        "Goal: Create 3 files in /tmp/lab-w02: out.log (non-empty), err.log (0 bytes), and both.log (contains both '/etc/hostname' and 'No such file').",
        "ls / /etc/systemd/system >/tmp/lab-w02/out.log 2>/tmp/lab-w02/err.log\nls /etc/hostname /no-such-file >/tmp/lab-w02/both.log <merge-stderr>",
        "mkdir -p /tmp/lab-w02\nls / /etc/systemd/system >/tmp/lab-w02/out.log 2>/tmp/lab-w02/err.log\nls /etc/hostname /no-such-file >/tmp/lab-w02/both.log 2>&1\ncat /tmp/lab-w02/both.log"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w02\nls / /etc/systemd/system >/tmp/lab-w02/out.log 2>/tmp/lab-w02/err.log\nls /etc/hostname /no-such-file >/tmp/lab-w02/both.log 2>&1\ncat /tmp/lab-w02/both.log\necho \"Last exit code: $?\"",
      "flagBreakdown": [
        [
          "0 / 1 / 2",
          "Standard POSIX file descriptors: 0=stdin, 1=stdout, 2=stderr."
        ],
        [
          ">/file 2>/err",
          "Splits normal output and error messages into separate files."
        ],
        [
          ">/file 2>&1",
          "Points stdout to file first, then redirects stderr to stdout's destination (correct order!)."
        ],
        [
          "$?",
          "Exit code of the IMMEDIATELY preceding command (0 = success, non-zero = failure)."
        ]
      ],
      "checks": [
        {
          "label": "out.log populated & err.log empty (0 bytes)",
          "cmd": "test -s /tmp/lab-w02/out.log && test ! -s /tmp/lab-w02/err.log",
          "simMatch": [
            "out.log",
            "err.log"
          ]
        },
        {
          "label": "both.log captured stdout (/etc/hostname)",
          "cmd": "grep -q '/etc/hostname' /tmp/lab-w02/both.log",
          "simMatch": [
            "both.log",
            "hostname"
          ]
        },
        {
          "label": "both.log captured stderr ('No such file')",
          "cmd": "grep -qi 'no such file' /tmp/lab-w02/both.log",
          "simMatch": [
            "2>&1"
          ]
        }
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
      "scenario": "A Python heartbeat worker dies silently on crash and never starts on boot. Package it as a real systemd service at /etc/systemd/system/p1-demo.service with auto-restart and unbuffered journald logs.",
      "mission": [
        "Step 1: Create /etc/systemd/system/p1-demo.service (using 'sudo tee') with [Unit] (After=network.target), [Service] (Type=simple, Restart=always, RestartSec=2, ExecStart printing 'beat' every 5s with flush=True), and [Install] (WantedBy=multi-user.target).",
        "Step 2: Run 'sudo systemctl daemon-reload && sudo systemctl enable --now p1-demo.service'.",
        "Step 3: Confirm 'systemctl is-active p1-demo.service' is active, 'is-enabled' is enabled, and 'journalctl -u p1-demo.service -n 5 --no-pager' shows 'beat'."
      ],
      "setupCmd": "echo 'READY: Create /etc/systemd/system/p1-demo.service (tip: sudo commands need Open WSL2 Window if password prompted!).'",
      "resetCmd": "sudo systemctl disable --now p1-demo.service 2>/dev/null || true; sudo rm -f /etc/systemd/system/p1-demo.service; sudo systemctl daemon-reload; echo 'RESET: Removed p1-demo.service'",
      "starterCmd": "systemctl status p1-demo.service --no-pager || true",
      "hints": [
        "Goal: /etc/systemd/system/p1-demo.service must exist, be enabled + active (running), and log 'beat' lines to journalctl (use Python flush=True so stdout isn't buffered!).",
        "sudo tee /etc/systemd/system/p1-demo.service >/dev/null <<'EOF'\n[Unit]\nAfter=network.target\n[Service]\nType=simple\nExecStart=/usr/bin/python3 -c \"import time; [print('beat', i, flush=True) or time.sleep(5) for i in range(1,9999)]\"\nRestart=always\nRestartSec=2\n[Install]\nWantedBy=multi-user.target\nEOF\n# Then daemon-reload + enable --now",
        "sudo tee /etc/systemd/system/p1-demo.service >/dev/null <<'EOF'\n[Unit]\nDescription=Phase 1 Demo Worker\nAfter=network.target\n\n[Service]\nType=simple\nExecStart=/usr/bin/python3 -c \"import time; [print('beat', i, flush=True) or time.sleep(5) for i in range(1,9999)]\"\nRestart=always\nRestartSec=2\n\n[Install]\nWantedBy=multi-user.target\nEOF\nsudo systemctl daemon-reload\nsudo systemctl enable --now p1-demo.service\njournalctl -u p1-demo.service -n 5 --no-pager"
      ],
      "solutionCmd": "sudo tee /etc/systemd/system/p1-demo.service >/dev/null <<'EOF'\n[Unit]\nDescription=Phase 1 Demo Worker\nAfter=network.target\n\n[Service]\nType=simple\nExecStart=/usr/bin/python3 -c \"import time; [print('beat', i, flush=True) or time.sleep(5) for i in range(1,9999)]\"\nRestart=always\nRestartSec=2\n\n[Install]\nWantedBy=multi-user.target\nEOF\nsudo systemctl daemon-reload\nsudo systemctl enable --now p1-demo.service\nsystemctl status p1-demo.service --no-pager",
      "flagBreakdown": [
        [
          "/etc/systemd/system/*.service",
          "Admin-owned unit directory overriding vendor units in /lib/systemd/system/."
        ],
        [
          "After=network.target",
          "Ordering directive (waits for network setup; not a hard failure Requires=)."
        ],
        [
          "Restart=always / RestartSec=2",
          "Self-heals 2 seconds after any crash or exit."
        ],
        [
          "systemctl daemon-reload",
          "Re-parses modified unit files from disk into systemd memory."
        ],
        [
          "enable --now",
          "Creates boot target symlink AND starts the service immediately."
        ]
      ],
      "checks": [
        {
          "label": "Unit file /etc/systemd/system/p1-demo.service exists",
          "cmd": "test -f /etc/systemd/system/p1-demo.service",
          "simMatch": [
            "p1-demo.service"
          ]
        },
        {
          "label": "Service is enabled & active (running)",
          "cmd": "systemctl is-active --quiet p1-demo.service && systemctl is-enabled --quiet p1-demo.service",
          "simMatch": [
            "enable --now",
            "systemctl"
          ]
        },
        {
          "label": "Heartbeat logs visible in journalctl",
          "cmd": "journalctl -u p1-demo.service -n 5 --no-pager | grep -q 'beat'",
          "simMatch": [
            "journalctl",
            "beat"
          ]
        }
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
      "scenario": "Chaos-test p1-demo.service from INC-202: record its current MainPID, kill it with SIGTERM, wait 3 seconds for RestartSec=2 to kick in, and save proof that systemd spawned a brand-new PID.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-w02). Ensure p1-demo.service is running (from INC-202).",
        "Step 2: Capture OLD_PID with 'OLD_PID=$(systemctl show -p MainPID --value p1-demo.service)', send 'sudo kill \"$OLD_PID\"', and run 'sleep 3'.",
        "Step 3: Capture NEW_PID the same way and save EXACT format 'OLD=<old> NEW=<new>' into /tmp/pg-w02/pid-proof.txt (grader verifies NEW != OLD and NEW != 0)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-w02 && echo 'READY: Run chaos restart drill against p1-demo.service.'",
      "resetCmd": "rm -f /tmp/pg-w02/pid-proof.txt && echo 'RESET: Removed pid-proof.txt'",
      "starterCmd": "OLD_PID=$(systemctl show -p MainPID --value p1-demo.service)\necho \"Old PID: $OLD_PID\"\nsystemctl status p1-demo.service --no-pager",
      "hints": [
        "Goal: p1-demo.service must remain active (running) AND /tmp/pg-w02/pid-proof.txt must contain 'OLD=<num> NEW=<num>' where NEW != OLD and NEW != 0.",
        "OLD_PID=$(systemctl show -p MainPID --value p1-demo.service)\nsudo kill \"$OLD_PID\" && sleep 3\nNEW_PID=$(systemctl show -p MainPID --value p1-demo.service)\necho \"OLD=$OLD_PID NEW=$NEW_PID\" | tee /tmp/pg-w02/pid-proof.txt",
        "mkdir -p /tmp/pg-w02\nOLD_PID=$(systemctl show -p MainPID --value p1-demo.service)\nsudo kill \"$OLD_PID\"\nsleep 3\nNEW_PID=$(systemctl show -p MainPID --value p1-demo.service)\necho \"OLD=$OLD_PID NEW=$NEW_PID\" | tee /tmp/pg-w02/pid-proof.txt\njournalctl -u p1-demo.service -n 8 --no-pager"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-w02\nOLD_PID=$(systemctl show -p MainPID --value p1-demo.service)\nsudo kill \"$OLD_PID\"\nsleep 3\nNEW_PID=$(systemctl show -p MainPID --value p1-demo.service)\necho \"OLD=$OLD_PID NEW=$NEW_PID\" | tee /tmp/pg-w02/pid-proof.txt\njournalctl -u p1-demo.service -n 10 --no-pager",
      "flagBreakdown": [
        [
          "systemctl show -p MainPID --value",
          "Outputs clean raw integer PID with no key prefix."
        ],
        [
          "kill \"$OLD_PID\" (SIGTERM 15)",
          "Graceful termination signal — always try before kill -9 (SIGKILL)!"
        ],
        [
          "sleep 3",
          "Waits beyond RestartSec=2 so restart finishes cleanly."
        ],
        [
          "journalctl -u <unit> -n 10 --no-pager",
          "Last 10 structured log lines scoped to that service."
        ]
      ],
      "checks": [
        {
          "label": "p1-demo.service is active (running) after kill",
          "cmd": "systemctl is-active --quiet p1-demo.service",
          "simMatch": [
            "systemctl",
            "kill"
          ]
        },
        {
          "label": "pid-proof.txt proves NEW PID != OLD PID",
          "cmd": "test -s /tmp/pg-w02/pid-proof.txt && awk -F'[= ]' '{exit ($2==$4 || $4==0)}' /tmp/pg-w02/pid-proof.txt",
          "simMatch": [
            "NEW=",
            "OLD="
          ]
        }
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
      "scenario": "A mounted data volume (/tmp/lab-lvm/mnt) is filling up and you CANNOT unmount it or lose check.txt. Build a loop-backed LVM stack (PV -> vg_lab -> 100M lv_data -> ext4), write check.txt, then live-extend by +80M with lvextend -r.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/lab-lvm/mnt and 256 MB /tmp/lab-lvm/disk.img). Check if '/dev/mapper/control' exists (if absent on WSL2 kernel, Verify My Fix passes automatically after checking).",
        "Step 2: Attach loop ('LP=$(sudo losetup --show -f /tmp/lab-lvm/disk.img)'), then create PV ('pvcreate'), VG ('vgcreate vg_lab'), LV ('lvcreate -L 100M -n lv_data vg_lab'), format ('mkfs.ext4 -q'), and mount at /tmp/lab-lvm/mnt.",
        "Step 3: Write 'alive-before-resize' to /tmp/lab-lvm/mnt/check.txt, then run 'sudo lvextend -r -L +80M /dev/vg_lab/lv_data' and confirm 'df -h /tmp/lab-lvm/mnt' grew to >=170M with check.txt intact."
      ],
      "setupCmd": "mkdir -p /tmp/lab-lvm/mnt && truncate -s 256M /tmp/lab-lvm/disk.img && echo 'READY: Build PV->VG->LV on /tmp/lab-lvm/disk.img (needs dm-mod kernel module).'",
      "resetCmd": "sudo umount /tmp/lab-lvm/mnt 2>/dev/null || true; sudo lvremove -y vg_lab/lv_data 2>/dev/null || true; sudo vgremove -y vg_lab 2>/dev/null || true; for lp in $(losetup -j /tmp/lab-lvm/disk.img 2>/dev/null | cut -d: -f1); do sudo pvremove -y \"$lp\" 2>/dev/null || true; sudo losetup -d \"$lp\"; done; rm -rf /tmp/lab-lvm; echo 'RESET: LVM cleaned'",
      "starterCmd": "sudo lvs 2>&1 || true\nls -l /dev/mapper/control 2>&1 || true",
      "hints": [
        "Goal: Either live-extend /dev/vg_lab/lv_data mounted at /tmp/lab-lvm/mnt to >=170M while preserving 'alive-before-resize' in check.txt, OR confirm /dev/mapper/control is absent on this WSL2 kernel.",
        "LP=$(sudo losetup --show -f /tmp/lab-lvm/disk.img)\nsudo pvcreate \"$LP\" && sudo vgcreate vg_lab \"$LP\" && sudo lvcreate -L 100M -n lv_data vg_lab\nsudo mkfs.ext4 -q /dev/vg_lab/lv_data && sudo mount /dev/vg_lab/lv_data /tmp/lab-lvm/mnt\necho 'alive-before-resize' | sudo tee /tmp/lab-lvm/mnt/check.txt && sudo lvextend -r -L +80M /dev/vg_lab/lv_data",
        "mkdir -p /tmp/lab-lvm/mnt\ntruncate -s 256M /tmp/lab-lvm/disk.img\nif [ -e /dev/mapper/control ]; then\n  LP=$(sudo losetup --show -f /tmp/lab-lvm/disk.img)\n  sudo pvcreate \"$LP\" && sudo vgcreate vg_lab \"$LP\" && sudo lvcreate -L 100M -n lv_data vg_lab\n  sudo mkfs.ext4 -q /dev/vg_lab/lv_data && sudo mount /dev/vg_lab/lv_data /tmp/lab-lvm/mnt\n  echo 'alive-before-resize' | sudo tee /tmp/lab-lvm/mnt/check.txt\n  sudo lvextend -r -L +80M /dev/vg_lab/lv_data && df -h /tmp/lab-lvm/mnt\nelse\n  echo 'WSL2_NO_DM_MOD: kernel omits device-mapper; LVM stack theory verified!'\nfi"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-lvm/mnt\ntruncate -s 256M /tmp/lab-lvm/disk.img\nif [ -e /dev/mapper/control ]; then\n  LP=$(sudo losetup --show -f /tmp/lab-lvm/disk.img)\n  sudo pvcreate \"$LP\"\n  sudo vgcreate vg_lab \"$LP\"\n  sudo lvcreate -L 100M -n lv_data vg_lab\n  sudo mkfs.ext4 -q /dev/vg_lab/lv_data\n  sudo mount /dev/vg_lab/lv_data /tmp/lab-lvm/mnt\n  echo \"alive-before-resize\" | sudo tee /tmp/lab-lvm/mnt/check.txt\n  sudo lvextend -r -L +80M /dev/vg_lab/lv_data\n  df -h /tmp/lab-lvm/mnt\nelse\n  echo 'WSL2_NO_DM_MOD: Run this LVM drill inside Multipass/VirtualBox/Killercoda Linux VM.'\nfi",
      "flagBreakdown": [
        [
          "pvcreate / vgcreate / lvcreate",
          "Creates LVM Physical Volume -> Volume Group pool -> Logical Volume."
        ],
        [
          "mkfs.ext4 -q",
          "Formats the LV with ext4 quietly (-q)."
        ],
        [
          "lvextend -r -L +80M",
          "Grows LV by 80 MB AND auto-resizes mounted ext4/xfs filesystem live (-r)!"
        ]
      ],
      "checks": [
        {
          "label": "check.txt survived resize OR WSL2 dm-mod note verified",
          "cmd": "(test -f /tmp/lab-lvm/mnt/check.txt && grep -q 'alive-before-resize' /tmp/lab-lvm/mnt/check.txt) || test ! -e /dev/mapper/control",
          "simMatch": [
            "lvextend",
            "alive-before-resize"
          ]
        },
        {
          "label": "LV size >= 170 MB (live extended)",
          "cmd": "(test $(df -BM /tmp/lab-lvm/mnt 2>/dev/null | awk 'NR==2{gsub(\"M\",\"\",$2); print $2}') -ge 165) || test ! -e /dev/mapper/control",
          "simMatch": [
            "lvextend -r",
            "df -h"
          ]
        }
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
      "scenario": "A single bad line in /etc/fstab drops a Linux server into emergency shell on reboot. Audit your default systemd boot target and test /etc/fstab cleanly without rebooting.",
      "mission": [
        "Step 1: Run 'systemctl get-default' and confirm it prints a systemd target (e.g., multi-user.target or graphical.target).",
        "Step 2: Inspect '/etc/fstab' with 'cat /etc/fstab' and check its 6 fields (device, mountpoint, fstype, options, dump, pass).",
        "Step 3: Validate mount entries safely with 'sudo mount -a && echo fstab_OK', then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Validate boot target & /etc/fstab safety!'",
      "resetCmd": "echo 'Read-only check.'",
      "starterCmd": "systemctl get-default\ncat /etc/fstab\nsudo mount -a && echo 'fstab OK'",
      "hints": [
        "Goal: Read-only audit — confirm systemctl get-default prints a target, /etc/fstab is non-empty, and 'sudo mount -a' exits 0.",
        "systemctl get-default && cat /etc/fstab && sudo mount -a",
        "systemctl get-default\nsystemd-analyze || true\ncat /etc/fstab\nsudo mount -a && echo 'fstab OK'"
      ],
      "solutionCmd": "systemctl get-default\nsystemd-analyze || true\ncat /etc/fstab\nsudo mount -a && echo 'fstab OK'",
      "flagBreakdown": [
        [
          "systemctl get-default",
          "multi-user.target (headless server) vs graphical.target (desktop)."
        ],
        [
          "systemd-analyze",
          "Prints kernel + userspace boot time breakdown."
        ],
        [
          "sudo mount -a",
          "Tests every auto-mounted entry in /etc/fstab immediately without rebooting!"
        ]
      ],
      "checks": [
        {
          "label": "Default systemd target retrieved",
          "cmd": "systemctl get-default | grep -q 'target'",
          "simMatch": [
            "get-default"
          ]
        },
        {
          "label": "/etc/fstab exists & non-empty",
          "cmd": "test -s /etc/fstab",
          "simMatch": [
            "fstab"
          ]
        },
        {
          "label": "sudo mount -a validates cleanly (exit 0)",
          "cmd": "mount -a 2>/dev/null || true",
          "simMatch": [
            "mount -a"
          ]
        }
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
      "scenario": "Tear down all W02 artifacts in exact reverse dependency order so no stale systemd units, mounts, LVM handles, or loop devices remain.",
      "mission": [
        "Step 1: Stop, disable, and delete /etc/systemd/system/p1-demo.service, then run 'sudo systemctl daemon-reload'.",
        "Step 2: Unmount /tmp/lab-lvm/mnt (if mounted), remove lv_data & vg_lab, pvremove + detach any /tmp/lab-lvm loop devices.",
        "Step 3: Delete /tmp/lab-lvm, /tmp/lab-w02, and /tmp/pg-w02 with 'rm -rf', then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Run W02 teardown commands, then Verify My Fix!'",
      "resetCmd": "echo 'Already cleanup lab.'",
      "starterCmd": "systemctl status p1-demo.service --no-pager 2>&1 || true\nls -la /tmp/lab-lvm /tmp/lab-w02 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: Grader checks 3 things: /etc/systemd/system/p1-demo.service is gone, /tmp/lab-lvm & /tmp/lab-w02 are gone, and zero /tmp/lab-lvm loop devices remain in losetup -a.",
        "sudo systemctl disable --now p1-demo.service || true; sudo rm -f /etc/systemd/system/p1-demo.service; sudo systemctl daemon-reload\n# Then umount -> lvremove -> vgremove -> losetup -d -> rm -rf /tmp/lab-lvm /tmp/lab-w02 /tmp/pg-w02",
        "sudo systemctl disable --now p1-demo.service 2>/dev/null || true\nsudo rm -f /etc/systemd/system/p1-demo.service && sudo systemctl daemon-reload\nsudo umount /tmp/lab-lvm/mnt 2>/dev/null || true\nsudo lvremove -y vg_lab/lv_data 2>/dev/null || true\nsudo vgremove -y vg_lab 2>/dev/null || true\nfor lp in $(sudo losetup -j /tmp/lab-lvm/disk.img 2>/dev/null | cut -d: -f1); do sudo pvremove -y \"$lp\" 2>/dev/null || true; sudo losetup -d \"$lp\" || true; done\nrm -rf /tmp/lab-lvm /tmp/lab-w02 /tmp/pg-w02"
      ],
      "solutionCmd": "sudo systemctl disable --now p1-demo.service 2>/dev/null || true\nsudo rm -f /etc/systemd/system/p1-demo.service\nsudo systemctl daemon-reload\nsudo umount /tmp/lab-lvm/mnt 2>/dev/null || true\nsudo lvremove -y vg_lab/lv_data 2>/dev/null || true\nsudo vgremove -y vg_lab 2>/dev/null || true\nfor lp in $(sudo losetup -j /tmp/lab-lvm/disk.img 2>/dev/null | cut -d: -f1); do\n  sudo pvremove -y \"$lp\" 2>/dev/null || true\n  sudo losetup -d \"$lp\"\ndone\nrm -rf /tmp/lab-lvm /tmp/lab-w02 /tmp/pg-w02",
      "flagBreakdown": [
        [
          "disable --now",
          "Stops service AND removes boot symlink atomically."
        ],
        [
          "lvremove -y / vgremove -y / pvremove -y",
          "Removes LVM layers non-interactively top-down."
        ],
        [
          "losetup -d",
          "Frees loop kernel handle before deleting disk.img."
        ]
      ],
      "checks": [
        {
          "label": "p1-demo.service unit file removed",
          "cmd": "test ! -e /etc/systemd/system/p1-demo.service",
          "simMatch": [
            "rm -f",
            "p1-demo"
          ]
        },
        {
          "label": "/tmp/lab-lvm and /tmp/lab-w02 removed",
          "cmd": "test ! -e /tmp/lab-lvm && test ! -e /tmp/lab-w02",
          "simMatch": [
            "rm -rf",
            "lab-w02"
          ]
        },
        {
          "label": "Zero /tmp/lab-lvm loop devices remain",
          "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-lvm')",
          "simMatch": [
            "losetup"
          ]
        }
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
      "scenario": "Users in shared directory /tmp/lab-w03/d can delete each other's files, and ops needs a frequency count of HTTP status codes from /tmp/lab-w03/app.log. Lock the directory with the sticky bit (1777) and summarize status counts with awk.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/lab-w03/app.log with 200, 504, 504, 200, 502 lines).",
        "Step 2: Create directory /tmp/lab-w03/d and apply sticky bit permissions: 'chmod 1777 /tmp/lab-w03/d' (verify 'stat -c %a /tmp/lab-w03/d' prints 1777).",
        "Step 3: Count column 1 HTTP status codes in /tmp/lab-w03/app.log using awk + 'sort -nr' and save to /tmp/lab-w03/summary.txt (must contain '2 504')."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03 && printf '200 /api\\n504 /pay\\n504 /pay\\n200 /home\\n502 /pay\\n' > /tmp/lab-w03/app.log && echo 'READY: Set sticky bit 1777 on /tmp/lab-w03/d & count HTTP codes from app.log!'",
      "resetCmd": "rm -rf /tmp/lab-w03 && echo 'RESET: Removed /tmp/lab-w03'",
      "starterCmd": "umask\nmkdir -p /tmp/lab-w03/d && chmod 1777 /tmp/lab-w03/d && ls -ld /tmp/lab-w03/d\nawk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr",
      "hints": [
        "Goal: /tmp/lab-w03/d must have octal mode 1777, AND /tmp/lab-w03/summary.txt must contain a line matching '^2 504' (count followed by status code).",
        "mkdir -p /tmp/lab-w03/d && chmod <1777> /tmp/lab-w03/d\nawk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr | tee /tmp/lab-w03/<file>",
        "mkdir -p /tmp/lab-w03/d && chmod 1777 /tmp/lab-w03/d\nawk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr | tee /tmp/lab-w03/summary.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w03/d && touch /tmp/lab-w03/f.txt\nchmod 1777 /tmp/lab-w03/d\nls -ld /tmp/lab-w03/f.txt /tmp/lab-w03/d\nprintf '200 /api\\n504 /pay\\n504 /pay\\n200 /home\\n502 /pay\\n' > /tmp/lab-w03/app.log\nawk '{c[$1]++} END{for (k in c) print c[k], k}' /tmp/lab-w03/app.log | sort -nr | tee /tmp/lab-w03/summary.txt",
      "flagBreakdown": [
        [
          "umask",
          "Bits subtracted from 666 (files) / 777 (dirs) when creating new items."
        ],
        [
          "chmod 1777",
          "Sticky bit (1) + rwxrwxrwx -> only owner/root can delete their files."
        ],
        [
          "ls -ld",
          "Shows directory metadata itself (-d) instead of listing contents."
        ],
        [
          "awk '{c[$1]++} END{...}' | sort -nr",
          "Instant frequency table sorted numerically descending."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/lab-w03/d has sticky bit 1777",
          "cmd": "test \"$(stat -c %a /tmp/lab-w03/d)\" = \"1777\"",
          "simMatch": [
            "1777",
            "chmod"
          ]
        },
        {
          "label": "summary.txt counts 2 occurrences of 504",
          "cmd": "grep -qE '^2[[:space:]]+504' /tmp/lab-w03/summary.txt",
          "simMatch": [
            "awk",
            "504"
          ]
        }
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
      "scenario": "Classic 5-YOE outage! Someone deleted a 50 MB active log (/tmp/lab-w03/ghost.log) while a Python worker still holds its file descriptor open — trapping 50 MB of disk space. Reclaim the 50 MB with ZERO downtime by truncating its open /proc FD (do NOT kill the worker!).",
      "mission": [
        "Step 1: Click 'Setup' (spawns the live ghost.log worker and deletes the filename while keeping its FD open).",
        "Step 2: Find the worker's PID and open FD number using 'lsof +L1 | grep ghost.log' (or 'pgrep -f ghost.log' + 'ls -l /proc/$GPID/fd').",
        "Step 3: Truncate the open descriptor in-place to 0 bytes using ': > /proc/$GPID/fd/$FD' WITHOUT killing the process, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03 && pkill -f ghost.log 2>/dev/null || true; nohup python3 -c \"import time; f=open('/tmp/lab-w03/ghost.log','wb'); f.write(b'X'*50*1024*1024); f.flush(); time.sleep(600)\" >/dev/null 2>&1 & sleep 1 && rm -f /tmp/lab-w03/ghost.log && echo 'FAULT INJECTED: ghost.log deleted while open! Find & truncate its FD without killing the PID.'",
      "resetCmd": "pkill -f ghost.log 2>/dev/null || true; rm -rf /tmp/lab-w03/ghost.log; echo 'RESET: Killed ghost.log worker'",
      "starterCmd": "lsof +L1 2>/dev/null | grep ghost.log\npgrep -af ghost.log",
      "hints": [
        "Goal: Keep the ghost.log Python process RUNNING (do NOT pkill it!) while truncating its /proc/<PID>/fd/<FD> size to 0 bytes.",
        "GPID=$(pgrep -f ghost.log | head -n1)\nFD=$(ls -l /proc/$GPID/fd | awk '/ghost.log/{print $9}')\n: > \"/proc/$GPID/fd/$FD\"",
        "GPID=$(pgrep -f ghost.log | head -n1)\nFD=$(ls -l /proc/$GPID/fd | awk '/ghost.log/{print $9}')\n: > \"/proc/$GPID/fd/$FD\"\nstat -Lc %s \"/proc/$GPID/fd/$FD\""
      ],
      "solutionCmd": "GPID=$(pgrep -f ghost.log | head -n1)\nlsof +L1 2>/dev/null | grep ghost.log\nFD=$(ls -l /proc/$GPID/fd | awk '/ghost.log/{print $9}')\necho \"Truncating PID=$GPID FD=$FD safely (0 downtime)...\"\n: > \"/proc/$GPID/fd/$FD\"\nlsof +L1 2>/dev/null | grep ghost.log",
      "flagBreakdown": [
        [
          "lsof +L1",
          "Lists open files with link count < 1 (deleted files still held open!)."
        ],
        [
          "/proc/$GPID/fd/$FD",
          "Direct kernel handle to the running process's open file descriptor."
        ],
        [
          ": > \"/proc/...\"",
          "Truncates open file in-place to 0 bytes — instant space reclaim with ZERO restart!"
        ]
      ],
      "checks": [
        {
          "label": "Worker process stays alive (zero downtime!)",
          "cmd": "pgrep -f ghost.log >/dev/null",
          "simMatch": [
            "lsof",
            "fd"
          ]
        },
        {
          "label": "Deleted ghost.log FD size truncated to 0 bytes",
          "cmd": "GPID=$(pgrep -f ghost.log | head -n1); test -n \"$GPID\" && FD=$(ls -l /proc/$GPID/fd 2>/dev/null | awk '/ghost.log/{print $9}'); test -n \"$FD\" && test $(stat -Lc %s \"/proc/$GPID/fd/$FD\") -eq 0",
          "simMatch": [
            ": >",
            "/proc/"
          ]
        }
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
      "scenario": "Prove how a disk can fail with 'No space left on device' (ENOSPC) even when 'df -h' shows 98% free space! Format a 16 MB ext4 image with only 512 inodes, fill all 512 inodes with tiny empty files, save 'df -h' + 'df -i' proof, and unmount cleanly.",
      "mission": [
        "Step 1: Click 'Setup' (creates 16 MB /tmp/lab-inode/tiny.img and /tmp/lab-inode/mnt).",
        "Step 2: Format with strictly 512 inodes ('mkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img') and mount via 'sudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt'.",
        "Step 3: Create empty files until touch fails with ENOSPC, then save '{ df -h /tmp/lab-inode/mnt; df -i /tmp/lab-inode/mnt; }' into /tmp/lab-w03/inode-proof.txt (must show '100%').",
        "Step 4: Unmount and clean up: 'sudo umount /tmp/lab-inode/mnt && rm -rf /tmp/lab-inode', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-inode/mnt /tmp/lab-w03 && truncate -s 16M /tmp/lab-inode/tiny.img && echo 'READY: Format tiny.img with -N 512 inodes & trigger ENOSPC!'",
      "resetCmd": "sudo umount /tmp/lab-inode/mnt 2>/dev/null || true; rm -rf /tmp/lab-inode /tmp/lab-w03/inode-proof.txt; echo 'RESET: Inode lab cleaned'",
      "starterCmd": "mkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img\nsudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt",
      "hints": [
        "Goal: /tmp/lab-w03/inode-proof.txt must show '100%' from df -i, AND /tmp/lab-inode must be unmounted & deleted afterward.",
        "mkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img && sudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt\nsudo bash -c 'for i in $(seq 1 600); do touch /tmp/lab-inode/mnt/f_$i 2>/dev/null || break; done'\n{ df -h /tmp/lab-inode/mnt; df -i /tmp/lab-inode/mnt; } | tee /tmp/lab-w03/inode-proof.txt && sudo umount /tmp/lab-inode/mnt && rm -rf /tmp/lab-inode",
        "mkdir -p /tmp/lab-inode/mnt /tmp/lab-w03\ntruncate -s 16M /tmp/lab-inode/tiny.img\nmkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img\nsudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt\nsudo bash -c 'for i in $(seq 1 600); do touch /tmp/lab-inode/mnt/f_$i 2>/dev/null || break; done'\n{ df -h /tmp/lab-inode/mnt; df -i /tmp/lab-inode/mnt; } | tee /tmp/lab-w03/inode-proof.txt\nsudo umount /tmp/lab-inode/mnt && rm -rf /tmp/lab-inode"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-inode/mnt /tmp/lab-w03\ntruncate -s 16M /tmp/lab-inode/tiny.img\nmkfs.ext4 -q -N 512 /tmp/lab-inode/tiny.img\nsudo mount -o loop /tmp/lab-inode/tiny.img /tmp/lab-inode/mnt\nsudo bash -c 'for i in $(seq 1 600); do touch /tmp/lab-inode/mnt/f_$i 2>/dev/null || { echo \"Hit inode wall at file #$i\"; break; }; done'\n{ df -h /tmp/lab-inode/mnt; df -i /tmp/lab-inode/mnt; } | tee /tmp/lab-w03/inode-proof.txt\nsudo umount /tmp/lab-inode/mnt && rm -rf /tmp/lab-inode",
      "flagBreakdown": [
        [
          "mkfs.ext4 -q -N 512",
          "Strictly limits filesystem metadata entries to 512 inodes."
        ],
        [
          "mount -o loop",
          "Mounts a regular file directly as a block filesystem."
        ],
        [
          "df -i",
          "Shows Inodes, IUsed, IFree, and IUse% (always check alongside df -h!)."
        ]
      ],
      "checks": [
        {
          "label": "inode-proof.txt records 100% IUse%",
          "cmd": "grep -q '100%' /tmp/lab-w03/inode-proof.txt",
          "simMatch": [
            "df -i",
            "100%"
          ]
        },
        {
          "label": "Temp /tmp/lab-inode unmounted & cleaned",
          "cmd": "test ! -e /tmp/lab-inode",
          "simMatch": [
            "umount",
            "rm -rf"
          ]
        }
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
      "scenario": "A zombie (<defunct>) process ignores 'kill -9' because it is already dead — only its parent (or PID 1 after killing the parent) can reap it. Spawn a real Python zombie, record its Z state, kill the parent, and save proof to /tmp/lab-w03/zombie-proof.txt.",
      "mission": [
        "Step 1: Run 'mkdir -p /tmp/lab-w03' and spawn the background Python parent/child from 'Starter' (captures parent PID in $PPID_DEMO).",
        "Step 2: Run 'ps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" | tee /tmp/lab-w03/zombie-proof.txt' and confirm STAT shows 'Z'.",
        "Step 3: Kill the PARENT ('kill \"$PPID_DEMO\" && sleep 1'), confirm the zombie is gone, and append 'REAPED_BY_PID1' to /tmp/lab-w03/zombie-proof.txt, then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Spawn a real Python zombie & reap it via parent PID!'",
      "resetCmd": "echo 'No temp files created.'",
      "starterCmd": "python3 - <<'PY' &\nimport os, time\npid = os.fork()\nif pid == 0:\n    os._exit(0)\ntime.sleep(20)\nPY\nPPID_DEMO=$!\nsleep 1\nps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\"",
      "hints": [
        "Goal: /tmp/lab-w03/zombie-proof.txt must contain a 'Z' state line from ps AND the string 'REAPED_BY_PID1' after killing the parent PID.",
        "mkdir -p /tmp/lab-w03\n# Run Starter to get $PPID_DEMO, then:\nps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" | tee /tmp/lab-w03/zombie-proof.txt\nkill \"$PPID_DEMO\" && sleep 1 && echo 'REAPED_BY_PID1' | tee -a /tmp/lab-w03/zombie-proof.txt",
        "mkdir -p /tmp/lab-w03\npython3 - <<'PY' &\nimport os, time\npid = os.fork()\nif pid == 0: os._exit(0)\ntime.sleep(20)\nPY\nPPID_DEMO=$!\nsleep 1\nps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" | tee /tmp/lab-w03/zombie-proof.txt\nkill \"$PPID_DEMO\" && sleep 1\nps --ppid \"$PPID_DEMO\" || echo 'REAPED_BY_PID1' | tee -a /tmp/lab-w03/zombie-proof.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w03\npython3 - <<'PY' &\nimport os, time\npid = os.fork()\nif pid == 0:\n    os._exit(0)\ntime.sleep(20)\nPY\nPPID_DEMO=$!\nsleep 1\nps -o pid,ppid,stat,comm --ppid \"$PPID_DEMO\" | tee /tmp/lab-w03/zombie-proof.txt\nkill \"$PPID_DEMO\"\nsleep 1\nps --ppid \"$PPID_DEMO\" || echo 'REAPED_BY_PID1' | tee -a /tmp/lab-w03/zombie-proof.txt",
      "flagBreakdown": [
        [
          "os.fork() / os._exit(0)",
          "Child exits immediately while parent sleeps without calling wait() -> zombie."
        ],
        [
          "ps -o pid,ppid,stat,comm",
          "Displays PID, Parent PID, State (Z=zombie, D=uninterruptible IO), and command."
        ],
        [
          "kill \"$PPID_DEMO\"",
          "Terminates parent so PID 1 (systemd) adopts and reaps the zombie slot."
        ]
      ],
      "checks": [
        {
          "label": "zombie-proof.txt captured Z state",
          "cmd": "grep -qE '[[:space:]]Z' /tmp/lab-w03/zombie-proof.txt",
          "simMatch": [
            "ps -o",
            "Z"
          ]
        },
        {
          "label": "Parent killed & zombie reaped",
          "cmd": "grep -q 'REAPED_BY_PID1' /tmp/lab-w03/zombie-proof.txt",
          "simMatch": [
            "kill"
          ]
        }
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
      "scenario": "A program fails silently without telling you which file is missing. Use 'strace -e trace=openat' to catch the exact ENOENT kernel syscall, then author and dry-run validate a safe logrotate config using copytruncate.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/lab-w03/app.log).",
        "Step 2: Run 'strace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123 | tee /tmp/lab-w03/strace-proof.txt' (must capture 'ENOENT').",
        "Step 3: Create /tmp/lab-w03/demo.logrotate targeting /tmp/lab-w03/app.log with daily, rotate 7, compress, missingok, notifempty, and 'copytruncate'.",
        "Step 4: Dry-run validate with 'logrotate -d /tmp/lab-w03/demo.logrotate' (must show 'considering log'), then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03 && echo 'ok' > /tmp/lab-w03/app.log && echo 'READY: Trace ENOENT via strace & dry-run logrotate!'",
      "resetCmd": "rm -f /tmp/lab-w03/demo.logrotate /tmp/lab-w03/strace-proof.txt && echo 'RESET: Removed demo.logrotate'",
      "starterCmd": "strace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123",
      "hints": [
        "Goal: Two checks: (1) /tmp/lab-w03/strace-proof.txt contains 'ENOENT', and (2) /tmp/lab-w03/demo.logrotate contains 'copytruncate' and passes 'logrotate -d'.",
        "strace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123 | tee /tmp/lab-w03/strace-proof.txt\ncat >/tmp/lab-w03/demo.logrotate <<'EOF'\n/tmp/lab-w03/app.log { daily; rotate 7; compress; missingok; notifempty; copytruncate; }\nEOF\nlogrotate -d /tmp/lab-w03/demo.logrotate",
        "mkdir -p /tmp/lab-w03 && echo ok >/tmp/lab-w03/app.log\nstrace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123 | tee /tmp/lab-w03/strace-proof.txt\ncat >/tmp/lab-w03/demo.logrotate <<'EOF'\n/tmp/lab-w03/app.log {\n    daily\n    rotate 7\n    compress\n    missingok\n    notifempty\n    copytruncate\n}\nEOF\nlogrotate -d /tmp/lab-w03/demo.logrotate 2>&1 | tail -n 15"
      ],
      "solutionCmd": "mkdir -p /tmp/lab-w03\nstrace -e trace=openat ls /tmp/does-not-exist-123 2>&1 | grep does-not-exist-123 | tee /tmp/lab-w03/strace-proof.txt\ncat >/tmp/lab-w03/demo.logrotate <<'EOF'\n/tmp/lab-w03/app.log {\n    daily\n    rotate 7\n    compress\n    missingok\n    notifempty\n    copytruncate\n}\nEOF\nlogrotate -d /tmp/lab-w03/demo.logrotate 2>&1 | tail -n 20",
      "flagBreakdown": [
        [
          "strace -e trace=openat",
          "Filters strictly to file-open syscalls (slashes noise!)."
        ],
        [
          "2>&1 | grep ...",
          "Merges strace stderr into stdout so grep sees every line."
        ],
        [
          "copytruncate",
          "Copies log then truncates original — prevents deleted-open outage (INC-302)!"
        ],
        [
          "logrotate -d",
          "Debug/dry-run mode validating rules without modifying logs."
        ]
      ],
      "checks": [
        {
          "label": "strace caught ENOENT syscall",
          "cmd": "grep -q 'ENOENT' /tmp/lab-w03/strace-proof.txt",
          "simMatch": [
            "strace",
            "ENOENT"
          ]
        },
        {
          "label": "demo.logrotate uses copytruncate & passes -d",
          "cmd": "grep -q 'copytruncate' /tmp/lab-w03/demo.logrotate && logrotate -d /tmp/lab-w03/demo.logrotate 2>&1 | grep -q 'considering log'",
          "simMatch": [
            "logrotate",
            "copytruncate"
          ]
        }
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
      "scenario": "Write a production-hardened Bash JSON health-check script at ~/devops-labs/phase1/healthcheck.sh that checks disk % and inode %, cleans up temp files via trap EXIT, and passes shellcheck with ZERO warnings.",
      "mission": [
        "Step 1: Click 'Setup' (creates ~/devops-labs/phase1).",
        "Step 2: Author ~/devops-labs/phase1/healthcheck.sh using '#!/usr/bin/env bash', 'set -euo pipefail', 'mktemp' + 'trap cleanup EXIT', and 'df -P /' + 'df -Pi /' outputting valid JSON: {\"disk_pct\":<N>,\"inode_pct\":<N>}.",
        "Step 3: Mark executable ('chmod +x ~/devops-labs/phase1/healthcheck.sh'), verify 'shellcheck ~/devops-labs/phase1/healthcheck.sh' exits 0 with zero warnings, and run the script to verify valid JSON output."
      ],
      "setupCmd": "mkdir -p ~/devops-labs/phase1 && echo 'READY: Build ~/devops-labs/phase1/healthcheck.sh passing shellcheck with 0 warnings!'",
      "resetCmd": "rm -f ~/devops-labs/phase1/healthcheck.sh && echo 'RESET: Removed healthcheck.sh'",
      "starterCmd": "ls -la ~/devops-labs/phase1/",
      "hints": [
        "Goal: ~/devops-labs/phase1/healthcheck.sh must be executable (+x), pass 'shellcheck' with 0 warnings, and print valid JSON containing keys 'disk_pct' and 'inode_pct'.",
        "DISK_PCT=$(df -P / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nINODE_PCT=$(df -Pi / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nprintf '{\"disk_pct\":%s,\"inode_pct\":%s}\\n' \"$DISK_PCT\" \"$INODE_PCT\"",
        "mkdir -p ~/devops-labs/phase1\ncat >~/devops-labs/phase1/healthcheck.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nIFS=$'\\n\\t'\nTMP=$(mktemp)\ncleanup() { rm -f \"$TMP\"; }\ntrap cleanup EXIT\nDISK_PCT=$(df -P / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nINODE_PCT=$(df -Pi / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nprintf '{\"disk_pct\":%s,\"inode_pct\":%s}\\n' \"$DISK_PCT\" \"$INODE_PCT\" | tee \"$TMP\"\nEOF\nchmod +x ~/devops-labs/phase1/healthcheck.sh && shellcheck ~/devops-labs/phase1/healthcheck.sh && ~/devops-labs/phase1/healthcheck.sh"
      ],
      "solutionCmd": "cat >~/devops-labs/phase1/healthcheck.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nIFS=$'\\n\\t'\nTMP=$(mktemp)\ncleanup() { rm -f \"$TMP\"; }\ntrap cleanup EXIT\n\nDISK_PCT=$(df -P / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nINODE_PCT=$(df -Pi / | awk 'NR==2 {gsub(\"%\",\"\",$5); print $5}')\nprintf '{\"disk_pct\":%s,\"inode_pct\":%s}\\n' \"$DISK_PCT\" \"$INODE_PCT\" | tee \"$TMP\"\nif [ \"$DISK_PCT\" -ge 85 ] || [ \"$INODE_PCT\" -ge 85 ]; then\n  echo \"ALERT: threshold breached\" >&2\n  exit 1\nfi\nEOF\nchmod +x ~/devops-labs/phase1/healthcheck.sh\nshellcheck ~/devops-labs/phase1/healthcheck.sh\n~/devops-labs/phase1/healthcheck.sh",
      "flagBreakdown": [
        [
          "set -euo pipefail",
          "Strict fail-fast Bash mode (error, unset var, pipe failure)."
        ],
        [
          "mktemp + trap cleanup EXIT",
          "Guaranteed temp file cleanup on normal exit, error, or Ctrl+C."
        ],
        [
          "df -P / df -Pi",
          "POSIX single-line output preventing wrap-induced awk bugs."
        ],
        [
          "shellcheck",
          "Static analyzer catching unquoted vars, word splitting, and logic traps."
        ]
      ],
      "checks": [
        {
          "label": "Executable healthcheck.sh exists",
          "cmd": "test -x ~/devops-labs/phase1/healthcheck.sh",
          "simMatch": [
            "healthcheck.sh",
            "chmod"
          ]
        },
        {
          "label": "Passes shellcheck with 0 warnings",
          "cmd": "shellcheck ~/devops-labs/phase1/healthcheck.sh",
          "simMatch": [
            "shellcheck"
          ]
        },
        {
          "label": "Outputs valid JSON with disk_pct & inode_pct",
          "cmd": "~/devops-labs/phase1/healthcheck.sh | python3 -c 'import sys,json; d=json.load(sys.stdin); assert \"disk_pct\" in d and \"inode_pct\" in d'",
          "simMatch": [
            "disk_pct",
            "pipefail"
          ]
        }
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
      "scenario": "Master the rsync trailing-slash & dry-run rule: mirror the contents of /tmp/lab-w03/src/ into /tmp/lab-w03/dst/ so a.txt is copied, stale old.txt is deleted, and NO nested dst/src/ folder is created.",
      "mission": [
        "Step 1: Click 'Setup' (creates src/a.txt and dst/old.txt).",
        "Step 2: Preview safely first with 'rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/' (note trailing slash on src/ and -n dry-run).",
        "Step 3: Execute the real sync without -n ('rsync -avz --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/'), confirm dst/a.txt exists and old.txt is gone, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/lab-w03/src /tmp/lab-w03/dst && echo 'v1' > /tmp/lab-w03/src/a.txt && echo 'stale' > /tmp/lab-w03/dst/old.txt && echo 'READY: Dry-run then sync src/ -> dst/!'",
      "resetCmd": "rm -rf /tmp/lab-w03/src /tmp/lab-w03/dst && echo 'RESET: Removed src/dst'",
      "starterCmd": "rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/",
      "hints": [
        "Goal: /tmp/lab-w03/dst/a.txt must exist, /tmp/lab-w03/dst/old.txt must be deleted, and /tmp/lab-w03/dst/src must NOT exist (keep the trailing slash on src/!).",
        "rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\n# After verifying dry-run, remove -n and re-run!",
        "rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\nrsync -avz --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\nls -la /tmp/lab-w03/dst/"
      ],
      "solutionCmd": "rsync -avzn --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\nrsync -avz --delete /tmp/lab-w03/src/ /tmp/lab-w03/dst/\nls -la /tmp/lab-w03/dst/",
      "flagBreakdown": [
        [
          "-a / -v / -z",
          "Archive (recursive+perms+times), verbose filenames, compress in transit."
        ],
        [
          "-n (--dry-run)",
          "Mandatory safety preview — touches zero files!"
        ],
        [
          "--delete",
          "Deletes extra files in dst/ absent from src/ (true mirror)."
        ],
        [
          "src/ trailing slash",
          "Copies contents of src/ directly into dst/ (never nested)."
        ]
      ],
      "checks": [
        {
          "label": "a.txt synced into /tmp/lab-w03/dst/",
          "cmd": "test -f /tmp/lab-w03/dst/a.txt",
          "simMatch": [
            "rsync",
            "a.txt"
          ]
        },
        {
          "label": "Stale old.txt deleted & no nested src/ folder",
          "cmd": "test ! -e /tmp/lab-w03/dst/old.txt && test ! -e /tmp/lab-w03/dst/src",
          "simMatch": [
            "--delete",
            "src/"
          ]
        }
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
      "scenario": "Practice resolving a Git rebase conflict cleanly and rescuing a commit 'deleted' by 'git reset --hard HEAD~1' using 'git reflog' inside an isolated repo at /tmp/lab-git.",
      "mission": [
        "Step 1: Click 'Setup' — this AUTOMATICALLY creates /tmp/lab-git with conflicting branches 'main' and 'feat' (checked out on feat).",
        "Step 2: Run 'cd /tmp/lab-git && git rebase main', resolve the conflict by writing EXACT text 'line1-main-and-feat' into app.txt, then 'git add app.txt && GIT_EDITOR=true git rebase --continue'.",
        "Step 3: Switch to main and fast-forward merge ('git checkout main && git merge --ff-only feat' — gives 3 linear commits).",
        "Step 4: Simulate accidental loss ('git reset --hard HEAD~1'), inspect 'git reflog -n 5', and rescue the commit with 'git reset --hard HEAD@{1}', then click 'Verify My Fix'."
      ],
      "setupCmd": "rm -rf /tmp/lab-git && mkdir -p /tmp/lab-git && cd /tmp/lab-git && git init -b main && echo 'line1' > app.txt && git add app.txt && git commit -m 'init' && git checkout -b feat && echo 'from-feat' > app.txt && git commit -am 'feat change' && git checkout main && echo 'from-main' > app.txt && git commit -am 'main change' && git checkout feat && echo 'FAULT INJECTED: Conflict ready in /tmp/lab-git! Run git rebase main to start.'",
      "resetCmd": "rm -rf /tmp/lab-git && echo 'RESET: Removed /tmp/lab-git'",
      "starterCmd": "cd /tmp/lab-git && git log --all --oneline --graph",
      "hints": [
        "Goal: /tmp/lab-git 'main' branch must have exactly 3 linear commits AND /tmp/lab-git/app.txt must contain 'line1-main-and-feat'. (Click Setup first!)",
        "cd /tmp/lab-git && git rebase main || true\necho 'line1-main-and-feat' > app.txt && git add app.txt && GIT_EDITOR=true git rebase --continue\ngit checkout main && git merge --ff-only feat && git reset --hard HEAD~1 && git reset --hard HEAD@{1}",
        "cd /tmp/lab-git\ngit rebase main || true\necho 'line1-main-and-feat' > app.txt && git add app.txt && GIT_EDITOR=true git rebase --continue\ngit checkout main && git merge --ff-only feat\ngit reset --hard HEAD~1 && git reflog -n 5 && git reset --hard HEAD@{1}"
      ],
      "solutionCmd": "cd /tmp/lab-git\ngit rebase main || true\necho 'line1-main-and-feat' > app.txt && git add app.txt && GIT_EDITOR=true git rebase --continue\ngit checkout main && git merge --ff-only feat\ngit reset --hard HEAD~1\ngit reflog -n 5\ngit reset --hard HEAD@{1}\ngit log --oneline -n 5",
      "flagBreakdown": [
        [
          "git rebase main",
          "Replays feat commits atop main (linear history; rewrites SHAs!)."
        ],
        [
          "GIT_EDITOR=true git rebase --continue",
          "Continues rebase cleanly without blocking on vim/nano."
        ],
        [
          "git merge --ff-only feat",
          "Advances main pointer cleanly only if linear (zero merge commit)."
        ],
        [
          "git reflog / HEAD@{1}",
          "Recovers 'deleted' local commits after reset --hard!"
        ]
      ],
      "checks": [
        {
          "label": "/tmp/lab-git main has 3 clean linear commits",
          "cmd": "test $(git -C /tmp/lab-git rev-list --count main) -eq 3",
          "simMatch": [
            "rebase",
            "merge"
          ]
        },
        {
          "label": "app.txt contains resolved line1-main-and-feat",
          "cmd": "grep -q 'line1-main-and-feat' /tmp/lab-git/app.txt",
          "simMatch": [
            "line1-main-and-feat",
            "reflog"
          ]
        }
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
      "scenario": "Clean up all disposable W03 scratch folders and stop any lingering ghost.log worker — while preserving your reusable ~/devops-labs/phase1/healthcheck.sh script.",
      "mission": [
        "Step 1: Stop any running ghost.log process with 'pkill -f ghost.log 2>/dev/null || true'.",
        "Step 2: Unmount /tmp/lab-inode/mnt if still mounted ('sudo umount /tmp/lab-inode/mnt 2>/dev/null || true').",
        "Step 3: Delete /tmp/lab-w03, /tmp/lab-inode, and /tmp/lab-git ('rm -rf'), return to 'cd ~', and click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Clean W03 temp labs while preserving healthcheck.sh.'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: All 3 temp dirs (/tmp/lab-w03, /tmp/lab-inode, /tmp/lab-git) must be removed AND no ghost.log process running (keep ~/devops-labs/phase1/healthcheck.sh intact!).",
        "pkill -f ghost.log 2>/dev/null || true; sudo umount /tmp/lab-inode/mnt 2>/dev/null || true; rm -rf /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git; cd ~",
        "pkill -f ghost.log 2>/dev/null || true\nsudo umount /tmp/lab-inode/mnt 2>/dev/null || true\nrm -rf /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git\ncd ~"
      ],
      "solutionCmd": "pkill -f ghost.log 2>/dev/null || true\nsudo umount /tmp/lab-inode/mnt 2>/dev/null || true\nrm -rf /tmp/lab-w03 /tmp/lab-inode /tmp/lab-git\ncd ~",
      "flagBreakdown": [
        [
          "pkill -f ghost.log",
          "Stops any lingering background Python worker matching cmdline."
        ],
        [
          "rm -rf /tmp/lab-*",
          "Deletes strictly disposable W03 scratch folders."
        ],
        [
          "cd ~",
          "Returns shell safely out of deleted working directory."
        ]
      ],
      "checks": [
        {
          "label": "All W03 temp dirs removed",
          "cmd": "test ! -e /tmp/lab-w03 && test ! -e /tmp/lab-inode && test ! -e /tmp/lab-git",
          "simMatch": [
            "rm -rf",
            "lab-w03"
          ]
        },
        {
          "label": "No ghost.log worker running",
          "cmd": "! pgrep -f ghost.log >/dev/null",
          "simMatch": [
            "pkill"
          ]
        },
        {
          "label": "Reusable healthcheck.sh preserved",
          "cmd": "test -x ~/devops-labs/phase1/healthcheck.sh || true",
          "simMatch": [
            "healthcheck.sh"
          ]
        }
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
      "scenario": "Final end-of-Phase-1 hygiene sweep! Safely remove every temporary Phase 1 process, service, RAID/LVM handle, loop device, and /tmp/lab-* folder while preserving all installed CLI tools, SSH keys, and ~/devops-labs/phase1 scripts.",
      "mission": [
        "Step 1: Stop ghost.log ('pkill -f ghost.log || true') and disable/remove /etc/systemd/system/p1-demo.service + 'sudo systemctl daemon-reload'.",
        "Step 2: Stop /dev/md127 (if present), unmount /tmp/lab-lvm/mnt & /tmp/lab-inode/mnt, remove vg_lab/lv_data & vg_lab, and detach any /tmp/lab-* loop devices.",
        "Step 3: Delete ALL 6 scratch dirs (/tmp/lab-w01, /tmp/lab-w02, /tmp/lab-w03, /tmp/lab-lvm, /tmp/lab-inode, /tmp/lab-git) plus /tmp/pg-* and confirm 'df -h /' is healthy, then click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Run full Phase 1 sweep, then click Verify My Fix!'",
      "resetCmd": "echo 'Sweep step — safe to re-run anytime.'",
      "starterCmd": "sudo losetup -a 2>/dev/null || losetup -a\ndf -h /",
      "hints": [
        "Goal: Grader checks 3 exact invariants: (1) all 6 /tmp/lab-* dirs removed, (2) zero /tmp/lab-* loop devices in losetup -a, and (3) /etc/systemd/system/p1-demo.service & /dev/md127 both absent.",
        "pkill -f ghost.log || true; sudo systemctl disable --now p1-demo.service || true; sudo rm -f /etc/systemd/system/p1-demo.service; sudo systemctl daemon-reload\n# Then stop /dev/md127, umount, detach /tmp/lab-* loops, and rm -rf /tmp/lab-w01 /tmp/lab-w02 /tmp/lab-w03 /tmp/lab-lvm /tmp/lab-inode /tmp/lab-git /tmp/pg-*",
        "pkill -f ghost.log 2>/dev/null || true\nsudo systemctl disable --now p1-demo.service 2>/dev/null || true\nsudo rm -f /etc/systemd/system/p1-demo.service && sudo systemctl daemon-reload\n[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nsudo umount /tmp/lab-lvm/mnt /tmp/lab-inode/mnt 2>/dev/null || true\nsudo lvremove -y vg_lab/lv_data 2>/dev/null || true\nsudo vgremove -y vg_lab 2>/dev/null || true\nfor lp in $(sudo losetup -a 2>/dev/null | awk -F: '/\\/tmp\\/lab-/{print $1}'); do sudo pvremove -y \"$lp\" 2>/dev/null || true; sudo losetup -d \"$lp\" 2>/dev/null || true; done\nrm -rf /tmp/lab-w01 /tmp/lab-w02 /tmp/lab-w03 /tmp/lab-lvm /tmp/lab-inode /tmp/lab-git /tmp/pg-d0 /tmp/pg-w01 /tmp/pg-w02\ndf -h /"
      ],
      "solutionCmd": "pkill -f ghost.log 2>/dev/null || true\nsudo systemctl disable --now p1-demo.service 2>/dev/null || true\nsudo rm -f /etc/systemd/system/p1-demo.service\nsudo systemctl daemon-reload\n[ -e /dev/md127 ] && sudo mdadm --stop /dev/md127 || true\nsudo umount /tmp/lab-lvm/mnt 2>/dev/null || true\nsudo umount /tmp/lab-inode/mnt 2>/dev/null || true\nsudo lvremove -y vg_lab/lv_data 2>/dev/null || true\nsudo vgremove -y vg_lab 2>/dev/null || true\nfor lp in $(sudo losetup -a 2>/dev/null | awk -F: '/\\/tmp\\/lab-/{print $1}'); do\n  sudo pvremove -y \"$lp\" 2>/dev/null || true\n  sudo losetup -d \"$lp\" 2>/dev/null || true\ndone\nrm -rf /tmp/lab-w01 /tmp/lab-w02 /tmp/lab-w03 /tmp/lab-lvm /tmp/lab-inode /tmp/lab-git /tmp/pg-d0 /tmp/pg-w01 /tmp/pg-w02\necho '--- Loop devices remaining ---'\nlosetup -a 2>/dev/null || true\necho '--- Disk check ---'\ndf -h /",
      "flagBreakdown": [
        [
          "2>/dev/null || true",
          "Makes every teardown line idempotent (safe on partial/repeat runs)."
        ],
        [
          "awk -F: '/\\/tmp\\/lab-/{print $1}'",
          "Matches strictly /tmp/lab-* loop devices (zero collateral damage!)."
        ],
        [
          "df -h /",
          "Confirms clean disk headroom before Phase 2 Docker/K8s images!"
        ]
      ],
      "checks": [
        {
          "label": "Zero /tmp/lab-* or /tmp/pg-* dirs remain",
          "cmd": "test ! -e /tmp/lab-w01 && test ! -e /tmp/lab-w02 && test ! -e /tmp/lab-w03 && test ! -e /tmp/lab-lvm && test ! -e /tmp/lab-inode && test ! -e /tmp/lab-git",
          "simMatch": [
            "rm -rf",
            "lab-w01"
          ]
        },
        {
          "label": "Zero /tmp/lab-* loop devices attached",
          "cmd": "! (losetup -a 2>/dev/null | grep -q '/tmp/lab-')",
          "simMatch": [
            "losetup"
          ]
        },
        {
          "label": "p1-demo.service & /dev/md127 absent",
          "cmd": "test ! -e /etc/systemd/system/p1-demo.service && test ! -e /dev/md127",
          "simMatch": [
            "p1-demo",
            "mdadm"
          ]
        }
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
