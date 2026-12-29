// Week-wise study notes & progress logs shown on detail.html?week=Wxx
// Add new entries as you create notes under 02-Foundations/, 03-AWS/, 04-Azure/, etc.
window.WEEK_NOTES = {
  "W01": [
    {
      type: "🛠️ Local Labs · $0",
      title: "Phase 1 Lab & Cleanup Commands (W01–W03)",
      url: "labs-phase1.html#w01"
    },
    {
      type: "✅ Progress Log · 9 / 11",
      title: "W01 Hardware & Networking Tracker",
      file: "02-Foundations/01-Hardware-and-Networking/README.md"
    },
    {
      type: "📝 SRE Study Notes",
      title: "Hardware & RAID Notes (9 Done · 2 Pending)",
      file: "02-Foundations/01-Hardware-and-Networking/hardware-notes.md"
    }
  ],
  "W02": [
    {
      type: "🛠️ Local Labs · $0",
      title: "Phase 1 Lab & Cleanup Commands (W02 Linux & LVM)",
      url: "labs-phase1.html#w02"
    }
  ],
  "W03": [
    {
      type: "🛠️ Local Labs · $0",
      title: "Phase 1 Lab & Cleanup Commands (W03 Debug, Bash & Git)",
      url: "labs-phase1.html#w03"
    }
  ]
};

// Repo-tracked topic status shown as green ("done") or amber ("in-progress") on index.html
// Change a topic to { status: "done" } once finished & committed so it shows green on every device!
window.TOPIC_STATUS = {
  "hardware": { status: "in-progress", label: "9/11" }
};
