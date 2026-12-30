# 🖥️ DevOps 2027 — Native Windows Desktop App & Widget

A lightweight, **zero-dependency native Windows WPF app + floating desktop widget** (~40 KB compiled `.exe`, built with Windows' built-in `.NET Framework 4.x` — no Electron, Node, or Python needed!).

## Quick Start (2 Seconds!)
- **Full Dashboard + Desktop Widget:** Double-click **`Launch-Dashboard.bat`**
- **Desktop Widget Only (+ System Tray Icon):** Double-click **`Launch-Widget.bat`**
- **Rebuild manually:** Run `powershell -ExecutionPolicy Bypass -File build.ps1`

## What You Get
### 1. Floating Desktop Widget
- Rounded dark translucent card docked in the **top-right corner** of your desktop (drag anywhere — position auto-saves!).
- Live **Study Slot indicator** (`IN STUDY SLOT` green dot vs `Next slot: ...`).
- Active week skill pills (**Green = Done**, **Blue = In Progress w/ `9/11`**, **Dark = Pending**).
- Compact progress bars for **35 Skills**, **48 Weeks**, and **18 Projects**.
- Live countdowns for **`AZ-104`**, **`CKA`**, and **`AWS`**.
- **Pin** (Always-on-Top toggle), **Minimize to Tray** (`—`), and quick buttons (`App`, `Labs`, `Web ↗`, `↻`).

### 2. Full Desktop Command Center Window
- **Overview Tab:** Active Week card, 4 Cert countdown cards, live `syllabus-tracker.md` checkbox progress bar, and one-click web/repo launchers.
- **35 Skills Tab:** Filterable (`All` / `Done` / `In Progress` / `Pending`), click any card to toggle **Done (Green)**, click `↗` to open its web page.
- **48 Weeks Tab:** Searchable `W01–W48` checklist with exact dates (`Dec 28, 2026 – Dec 26, 2027`).
- **18 Projects Tab:** Click to track `AWS-1→8`, `AZ-1→8`, `CAP-1`, and `OCP-1`.
- **Notes & Git Tab:** Lists logged notes from `data/week-notes.js`, shows live `git log -1` + working tree status, **one-click `Commit & Push Notes + Progress to GitHub`** (skips unrelated binaries like `print/*.pdf`), and a **`Start Widget automatically when Windows boots`** toggle.

## How Data Syncs
- Progress saves to `desktop-app/progress.json` (plain JSON, safe to commit to GitHub!).
- Reads live changes automatically via `FileSystemWatcher` from:
  - `data/week-notes.js` (`WEEK_NOTES` + `TOPIC_STATUS`)
  - `01-Roadmap/syllabus-tracker.md`
  - `git status` & `git log -1`
- Compiled `.exe` is excluded via `.gitignore` so the repo stays clean — `Launch-*.bat` builds it automatically on any Windows PC.
