# 🖥️ DevOps 2027 — Native Windows Desktop App & Widget

A lightweight, **zero-dependency native Windows WPF app + floating desktop widget** built with Windows' built-in `.NET Framework 4.x` (`csc.exe` — no Electron, Node, or Python needed!).

## Quick Start (2 Seconds!)
- **Full Dashboard + Desktop Widget:** Double-click **`Launch-Dashboard.bat`** (or the **`DevOps 2027 Tracker`** Desktop shortcut)
- **Desktop Widget Only (+ System Tray Icon):** Double-click **`Launch-Widget.bat`** (or the **`DevOps 2027 Widget`** Desktop shortcut)
- **Rebuild manually:** Run `powershell -ExecutionPolicy Bypass -File build.ps1`

## What You Get
### 1. Floating Desktop Widget
- Rounded dark translucent card docked in the **top-right corner** of your desktop (drag anywhere — position auto-saves!).
- Live **Study Slot indicator** (`IN STUDY SLOT` green dot vs `Next slot: ...`) plus live **Focus Timer readout** while a session timer is running.
- Active week skill pills (**Green = Done**, **Blue = In Progress w/ `9/11`**, **Dark = Pending**).
- Compact progress bars for **35 Skills**, **48 Weeks**, and **18 Projects**.
- Live countdowns for **`AZ-104`**, **`CKA`**, and **`AWS`**.
- **Pin** (Always-on-Top toggle), **Minimize to Tray** (`—`), and quick buttons (`App`, `Labs`, `Web ↗`, `↻`).

### 2. Full Desktop Command Center Window (All 11 Tabs)
1. **Today:** 5 daily pillars — day-wise YouTube queue with direct click-to-watch, Hands-On Lab, Spaced Revision, English/Duolingo + streak, Daily 3-Q Snap Check (gated to completed/started topics), custom checklist, 60s win log, and **Focus Timer** (`60m Video`, `45m Lab`, `15m Recall`, `25m Pomo`, `Start/Pause`, `Reset`).
2. **Overview:** Active Week card, 4 Cert countdown cards, live `syllabus-tracker.md` checkbox progress bar, and one-click web/repo launchers.
3. **35 Skills:** Filterable (`All` / `Done` / `In Progress` / `Pending`), click any card to toggle **Done (Green)**, click `↗` to open its web page.
4. **48 Weeks:** Searchable `W01–W48` checklist with exact dates (`Dec 28, 2026 – Dec 26, 2027`).
5. **18 Projects:** Click to track `AWS-1→8`, `AZ-1→8`, `CAP-1`, and `OCP-1`.
6. **Q&A Bank (770 Q&As):** All 35 topics parsed live from `data/q-*.js` — defaults to **`Completed/Started topics only`** so you only drill what you've already covered.
7. **Hours & Dates:** Interactive Hours → Finish Date calculator, 4 cert targets, 33 free/recharge days, built-in `144h` revision, and optional `R1–R4` sprints.
8. **Spaced Recap:** All 48 weekly retention rows with D+7/D+30 drills & checkboxes.
9. **Phase 1 Labs ($0):** Local WSL2 Ubuntu commands with one-click `Copy`, checkboxes, and filters (`Setup` / `Labs` / `Verify` / `Cleanup`).
10. **Docs & PDFs (Native Markdown Reader):**
    - Auto-discovers **all `.md` files** in the repo plus printable PDFs.
    - **`←` / `→` Back & Forward** history for internal `.md` links.
    - **Sidebar filename filter** box for instant lookup.
    - **Find-in-document** (`Ctrl+F`, Enter/↑/↓ to jump, yellow match highlights & count).
    - **Zoom (`A−` / `100%` / `A+`)** and **`Maximize Reader`** full-window toggle.
    - **One-click `Copy` button** on every fenced code block.
11. **Notes & Git:** Lists logged notes from `data/week-notes.js`, shows live `git log -1` + working tree status, **one-click `Commit & Push`**, **Study-slot tray reminders toggle** (`08:00`, `09:00`, `09:45`, `09:55`, weekends `20:00`/`22:30`), and a **`Start Widget automatically when Windows boots`** toggle.

## Two-Way Progress Sync (Desktop App ↔ Webpage)
- Desktop app progress saves to **`desktop-app/progress.json`** (plain JSON, no secrets — safe to commit to GitHub).
- **`data/progress-sync.js`** runs automatically on `index.html`, `detail.html`, `recap-plan.html`, and `labs-phase1.html`:
  - Merges completed `Weeks`, `Topics`, `Projects`, `MasteredQAs`, `RecapDone`, and `LabsDone` from `./desktop-app/progress.json` into browser `localStorage` without wiping existing browser checks.
  - Adds **`Export progress.json`** and **`Import progress.json`** buttons in the page footer so you can move checks either way anytime.
- Watches `data/week-notes.js`, `01-Roadmap/syllabus-tracker.md`, and git status live via `FileSystemWatcher`.
- Compiled `.exe` is excluded via `.gitignore` — `Launch-*.bat` builds it automatically on any Windows PC.
