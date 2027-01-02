<#
.SYNOPSIS
  Tag & trigger an official versioned Windows GitHub Release via GitHub Actions.
  Example: powershell -ExecutionPolicy Bypass -File desktop-app/release.ps1 -Version v2.7.1
#>
param(
  [Parameter(Mandatory=$true)]
  [string]$Version,
  [string]$Message = ""
)

$ErrorActionPreference = "Stop"
if ($Version -notmatch '^v\d+\.\d+\.\d+$') {
  throw "Version must follow semantic versioning like v2.7.0 (got '$Version')."
}
if ([string]::IsNullOrWhiteSpace($Message)) {
  $Message = "Release $Version - DevOps 2027 Desktop Command Center (Windows x64)"
}

Write-Host "1) Verifying clean local build..." -ForegroundColor Cyan
powershell -ExecutionPolicy Bypass -File (Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) "build.ps1")

Write-Host "2) Creating annotated tag $Version..." -ForegroundColor Cyan
git -c user.name="Imran Ahmad" -c user.email="imranshs08@gmail.com" tag -a $Version -m $Message

Write-Host "3) Pushing tag $Version to GitHub (triggers Release Windows Desktop Tracker workflow)..." -ForegroundColor Cyan
git push origin $Version

Write-Host "SUCCESS: Tag $Version pushed! GitHub Actions is building & publishing your Release:" -ForegroundColor Green
Write-Host "  https://github.com/imranshs08/multicloud-devops-2027/releases/tag/$Version" -ForegroundColor White
