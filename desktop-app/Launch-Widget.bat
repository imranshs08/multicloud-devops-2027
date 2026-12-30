@echo off
cd /d "%~dp0"
if not exist "DevOps2027Tracker.exe" (
  powershell -NoProfile -ExecutionPolicy Bypass -File "build.ps1" || pause && exit /b 1
)
start "" "DevOps2027Tracker.exe" --widget
