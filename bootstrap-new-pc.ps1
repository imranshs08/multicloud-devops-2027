<#
.SYNOPSIS
  1-Click Fresh Windows PC Disaster Recovery Bootstrap for Multi-Cloud & DevOps 2027.
  Run right after `git clone https://github.com/imranshs08/multicloud-devops-2027.git`.
#>
param(
  [switch]$SkipWslConfig,
  [switch]$SkipLaunch
)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $MyInvocation.MyCommand.Path
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "  Multi-Cloud & DevOps 2027 - Fresh Windows PC Recovery" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

# 1) Verify Git & .NET 4.x compiler
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "Built-in .NET Framework 4.x compiler missing at $csc" }
Write-Host "[1/6] .NET Framework 4.x compiler OK" -ForegroundColor Green

# 2) Write recommended %USERPROFILE%\.wslconfig (protects host RAM & CPU!)
if (-not $SkipWslConfig) {
  $wslCfg = Join-Path $env:USERPROFILE ".wslconfig"
  if (Test-Path $wslCfg) {
    Copy-Item $wslCfg ($wslCfg + ".bak") -Force
    Write-Host "[2/6] Backed up existing .wslconfig -> .wslconfig.bak" -ForegroundColor Yellow
  }
  $cfgBody = @"
[wsl2]
memory=8GB
processors=6
swap=2GB
localhostForwarding=true

[experimental]
autoMemoryReclaim=gradual
sparseVhd=true
"@
  [System.IO.File]::WriteAllText($wslCfg, $cfgBody, (New-Object System.Text.UTF8Encoding($false)))
  Write-Host "[2/6] Wrote recommended $wslCfg (8GB RAM, 6 vCPU, gradual reclaim)" -ForegroundColor Green
}

# 3) Check WSL2 Ubuntu-24.04 availability
$wslOk = $false
try {
  $list = (wsl.exe -l -q 2>$null) -join " "
  if ($list -match "Ubuntu-24\.04") { $wslOk = $true }
} catch {}
if ($wslOk) {
  Write-Host "[3/6] WSL2 Ubuntu-24.04 detected!" -ForegroundColor Green
} else {
  Write-Host "[3/6] WSL2 Ubuntu-24.04 not installed yet. Run in Admin PowerShell:" -ForegroundColor Yellow
  Write-Host "      wsl --install -d Ubuntu-24.04" -ForegroundColor White
  Write-Host "      (App still builds & launches cleanly; Sandbox & Labs unlock once Ubuntu-24.04 is installed.)" -ForegroundColor DarkGray
}

# 4) Download gitignored WebView2 + offline xterm.js vendor files
Write-Host "[4/6] Fetching WebView2 + offline xterm.js into desktop-app/vendor/..." -ForegroundColor Cyan
& powershell -ExecutionPolicy Bypass -File (Join-Path $repo "desktop-app\setup-terminal-vendor.ps1")

# 5) Compile DevOps2027Tracker.exe
Write-Host "[5/6] Compiling DevOps2027Tracker.exe..." -ForegroundColor Cyan
& powershell -ExecutionPolicy Bypass -File (Join-Path $repo "desktop-app\build.ps1")

# 6) Create Desktop shortcut & verify restored progress.json
$exe = Join-Path $repo "desktop-app\DevOps2027Tracker.exe"
$lnk = Join-Path ([Environment]::GetFolderPath("Desktop")) "DevOps 2027 Tracker.lnk"
try {
  $ws = New-Object -ComObject WScript.Shell
  $sc = $ws.CreateShortcut($lnk)
  $sc.TargetPath = $exe
  $sc.WorkingDirectory = (Join-Path $repo "desktop-app")
  $sc.IconLocation = (Join-Path $repo "desktop-app\app.ico")
  $sc.Description = "Multi-Cloud & DevOps 2027 Desktop Command Center"
  $sc.Save()
  Write-Host "[6/6] Desktop shortcut created: $lnk" -ForegroundColor Green
} catch {
  Write-Host "[6/6] Desktop shortcut skipped: $($_.Exception.Message)" -ForegroundColor Yellow
}

$progPath = Join-Path $repo "desktop-app\progress.json"
if (Test-Path $progPath) {
  $st = Get-Content $progPath -Raw | ConvertFrom-Json
  $vids = if ($st.WatchedVideos) { ($st.WatchedVideos.PSObject.Properties | Where-Object { $_.Value -eq $true }).Count } else { 0 }
  $qas  = if ($st.MasteredQAs)   { ($st.MasteredQAs.PSObject.Properties   | Where-Object { $_.Value -eq $true }).Count } else { 0 }
  $labs = if ($st.LabsDone)      { ($st.LabsDone.PSObject.Properties      | Where-Object { $_.Value -eq $true }).Count } else { 0 }
  $sess = if ($st.StudySessions) { $st.StudySessions.Count } else { 0 }
  Write-Host ""
  Write-Host "RESUMED PROGRESS VERIFIED:" -ForegroundColor Green
  Write-Host "  Videos Watched: $vids | Labs Done: $labs/106 | Q&As Mastered: $qas | Study Sessions: $sess" -ForegroundColor White
}

Write-Host ""
Write-Host "Next inside the app:" -ForegroundColor Cyan
Write-Host "  1. Open 'Sandbox Lab' -> click 'Install All CLIs + Docker' to restore all 18 DevOps CLIs in 1 click." -ForegroundColor White
Write-Host "  2. Open 'Notes & Git' -> confirm 'Auto-backup progress to GitHub every 30m & on exit' is checked." -ForegroundColor White

if (-not $SkipLaunch) {
  Start-Process -FilePath $exe
  Write-Host "Launched DevOps2027Tracker.exe!" -ForegroundColor Green
}
