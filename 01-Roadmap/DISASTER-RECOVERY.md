# Disaster Recovery & Multi-PC Continuity Runbook (Multi-Cloud & DevOps 2027)

**Goal:** If your current Windows PC dies, gets wiped, or you switch laptops, resume from your exact last checkpoint in **< 10 minutes (`RTO <= 10m`, `RPO <= 30m`)** with zero lost progress and zero leaked secrets.

---

## 1. Automatic 3-Tier Backup Architecture

| Tier | Location | Frequency | What Is Saved |
|---|---|---|---|
| **Tier 1 (Atomic Local)** | `desktop-app/progress.json` | Every click / 5s active timer | Skills, 48 Weeks, Videos, 106 Labs, 770 Q&As + SM-2 ratings, Focus Timer sessions, Notes |
| **Tier 2 (30-Day Rolling Local)** | `desktop-app/backups/progress-YYYY-MM-DD.json` *(gitignored)* | Daily + before any restore | 30-day point-in-time recovery (in-app restore picker in **Notes & Git**) |
| **Tier 3 (Off-Site Cloud DR)** | GitHub `origin/main` | **Auto every 30m + on clean app exit** *(plus manual `Commit & Push`)* | `desktop-app/progress.json`, `data/week-notes.js`, `data/live-stats.js`, `01-Roadmap`..`11-OpenShift` |

### Strict Public-Repo Security Hygiene
The auto-backup engine uses a **strict allowlist** and **never** commits:
- Passwords, SSH keys (`id_ed25519`), AWS/Azure tokens, `.env` files, or WSL2 sudoers
- Compiled binaries (`desktop-app/*.exe`), downloaded vendor DLLs (`desktop-app/vendor/`), local rolling backups (`desktop-app/backups/`), or crash logs (`desktop-app/logs/`)

---

## 2. Full Recovery on a Brand-New Windows 10/11 PC (3 Commands)

1. Install **Git for Windows** and **WSL2 Ubuntu-24.04** (Admin PowerShell):
   ```powershell
   wsl --install -d Ubuntu-24.04
   ```
   *(Reboot if prompted, create your Linux user, and enable `systemd=true` in `/etc/wsl.conf`.)*

2. Clone your repo and run the 1-click bootstrap script:
   ```powershell
   git clone https://github.com/imranshs08/multicloud-devops-2027.git
   cd multicloud-devops-2027
   powershell -ExecutionPolicy Bypass -File .\bootstrap-new-pc.ps1
   ```
   **What `bootstrap-new-pc.ps1` does automatically:**
   - Writes recommended `%USERPROFILE%\.wslconfig` (`memory=8GB`, `processors=6`, `autoMemoryReclaim=gradual`, `sparseVhd=true`)
   - Downloads official `WebView2` (`net462`) + offline `xterm.js` into gitignored `desktop-app/vendor/`
   - Compiles `desktop-app/DevOps2027Tracker.exe` using built-in `.NET 4.x csc.exe`
   - Creates the Desktop shortcut (`DevOps 2027 Tracker.lnk`)
   - Verifies your restored `desktop-app/progress.json` counts and launches the app!

3. Restore Docker Engine & all 18 DevOps CLIs inside the app:
   - Open **Sandbox Lab** → click **`Install All CLIs + Docker`** (1 click restores Docker, `kubectl`, `helm`, `k3d`, `argocd`, `oc`, `terraform`, `ansible`, `trivy`, `gitleaks`, `vault`, `aws`, `az`, `gh`, `act`, `mvn`, and Python venv).

4. Sign in to Git on the new PC (`gh auth login` or Git Credential Manager) so 30-minute auto-backups to GitHub resume seamlessly!
