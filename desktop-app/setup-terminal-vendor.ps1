$ErrorActionPreference = "Stop"
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$vendor = Join-Path $dir "vendor"
$xtermDir = Join-Path $vendor "xterm"
New-Item -ItemType Directory -Force -Path $vendor | Out-Null
New-Item -ItemType Directory -Force -Path $xtermDir | Out-Null

# 1) Official Microsoft.Web.WebView2 NuGet package (extract net462 + win-x64 WebView2Loader.dll)
$nupkg = Join-Path $vendor "webview2.nupkg"
$extract = Join-Path $vendor "_wv2_tmp"
Write-Host "Downloading Microsoft.Web.WebView2 NuGet package..." -ForegroundColor Cyan
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
Invoke-WebRequest -Uri "https://www.nuget.org/api/v2/package/Microsoft.Web.WebView2/1.0.2903.40" -OutFile $nupkg -UseBasicParsing

if (Test-Path $extract) { Remove-Item -Recurse -Force $extract }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::ExtractToDirectory($nupkg, $extract)

Copy-Item (Join-Path $extract "lib\net462\Microsoft.Web.WebView2.Core.dll") (Join-Path $vendor "Microsoft.Web.WebView2.Core.dll") -Force
Copy-Item (Join-Path $extract "lib\net462\Microsoft.Web.WebView2.Wpf.dll") (Join-Path $vendor "Microsoft.Web.WebView2.Wpf.dll") -Force
Copy-Item (Join-Path $extract "runtimes\win-x64\native\WebView2Loader.dll") (Join-Path $vendor "WebView2Loader.dll") -Force

Remove-Item -Recurse -Force $extract
Remove-Item -Force $nupkg

# 2) Official offline xterm.js + CSS + addon-fit from jsDelivr
Write-Host "Downloading offline xterm.js + xterm.css + addon-fit..." -ForegroundColor Cyan
Invoke-WebRequest -Uri "https://cdn.jsdelivr.net/npm/@xterm/xterm@5.5.0/lib/xterm.min.js" -OutFile (Join-Path $xtermDir "xterm.js") -UseBasicParsing
Invoke-WebRequest -Uri "https://cdn.jsdelivr.net/npm/@xterm/xterm@5.5.0/css/xterm.min.css" -OutFile (Join-Path $xtermDir "xterm.css") -UseBasicParsing
Invoke-WebRequest -Uri "https://cdn.jsdelivr.net/npm/@xterm/addon-fit@0.10.0/lib/addon-fit.min.js" -OutFile (Join-Path $xtermDir "addon-fit.js") -UseBasicParsing

Write-Host "SUCCESS: Vendor assets ready in $vendor" -ForegroundColor Green
Get-ChildItem $vendor -Recurse -File | Select-Object FullName, Length | Format-Table -AutoSize
