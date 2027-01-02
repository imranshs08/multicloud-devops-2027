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
  (Join-Path $dir "WslConPtySession.cs"),
  (Join-Path $dir "XtermTerminalHost.cs"),
  (Join-Path $dir "CommandPalette.cs"),
  (Join-Path $dir "ExamSimulator.cs"),
  (Join-Path $dir "CheatSheetDrawer.cs"),
  (Join-Path $dir "CertReadiness.cs"),
  (Join-Path $dir "ResourceGuard.cs"),
  (Join-Path $dir "SystemDoctor.cs"),
  (Join-Path $dir "VoiceRecorder.cs"),
  (Join-Path $dir "StudyAnalytics.cs"),
  (Join-Path $dir "SandboxCatalog35.cs"),
  (Join-Path $dir "SandboxLabTab.cs")
)
$out = Join-Path $dir "DevOps2027Tracker.exe"
$ico = Join-Path $dir "app.ico"
$icoArgs = @()
if (Test-Path $ico) { $icoArgs = @("/win32icon:$ico") }

$vendorDir = Join-Path $dir "vendor"
$wv2Core = Join-Path $vendorDir "Microsoft.Web.WebView2.Core.dll"
$wv2Wpf  = Join-Path $vendorDir "Microsoft.Web.WebView2.Wpf.dll"
$wv2Args = @()
if ((Test-Path $wv2Core) -and (Test-Path $wv2Wpf)) {
  Write-Host "WebView2 + xterm.js vendor detected -> building with VS Code-grade ConPTY + xterm.js!" -ForegroundColor Green
  $wv2Args = @("/define:HAS_WEBVIEW2", "/reference:$wv2Core", "/reference:$wv2Wpf")
} else {
  Write-Host "Compiling DevOps2027Tracker.exe (conhost fallback - run setup-terminal-vendor.ps1 for xterm.js)..." -ForegroundColor Cyan
}

& $csc `
  /nologo `
  /target:winexe `
  /optimize+ `
  /platform:x64 `
  @icoArgs `
  @wv2Args `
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
