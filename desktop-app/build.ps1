$ErrorActionPreference = "Stop"
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$wpf = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
$fx  = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"

if (-not (Test-Path $csc)) {
  throw "Built-in .NET Framework 4.x compiler not found at $csc"
}

$src = @(
  (Join-Path $dir "Program.cs"),
  (Join-Path $dir "WebTabs.cs"),
  (Join-Path $dir "PaceEngine.cs"),
  (Join-Path $dir "CareerTab.cs"),
  (Join-Path $dir "LabPlaygroundTab.cs"),
  (Join-Path $dir "WslNativeTerminal.cs"),
  (Join-Path $dir "ResourceGuard.cs"),
  (Join-Path $dir "StudyAnalytics.cs"),
  (Join-Path $dir "SandboxCatalog35.cs"),
  (Join-Path $dir "SandboxLabTab.cs")
)
$out = Join-Path $dir "DevOps2027Tracker.exe"
$ico = Join-Path $dir "app.ico"
$icoArgs = @()
if (Test-Path $ico) { $icoArgs = @("/win32icon:$ico") }

Write-Host "Compiling DevOps2027Tracker.exe (native WPF, zero external deps)..." -ForegroundColor Cyan

& $csc `
  /nologo `
  /target:winexe `
  /optimize+ `
  /platform:anycpu `
  @icoArgs `
  /out:$out `
  /reference:"$wpf\PresentationCore.dll" `
  /reference:"$wpf\PresentationFramework.dll" `
  /reference:"$wpf\WindowsBase.dll" `
  /reference:"$fx\System.Xaml.dll" `
  /reference:"$fx\System.Windows.Forms.dll" `
  /reference:"$fx\System.Drawing.dll" `
  /reference:"$fx\System.Web.Extensions.dll" `
  $src

if ($LASTEXITCODE -ne 0) {
  throw "Compilation failed with exit code $LASTEXITCODE"
}

$info = Get-Item $out
Write-Host ("SUCCESS: Built {0} ({1:N1} KB)" -f $info.Name, ($info.Length / 1KB)) -ForegroundColor Green
