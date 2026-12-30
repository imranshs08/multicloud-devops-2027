// Shared sync bridge between Desktop App (desktop-app/progress.json) and Browser localStorage
(function () {
  const KEYS = {
    state: "multicloud_devops_2027_state_v1",
    qa: "multicloud_devops_2027_qa_v1",
    recap: "multicloud_devops_2027_recap_v1",
    labs: "md2027_p1_labs_v1",
    watched: "md2027_watched_videos_v1"
  };

  function readLS(k) {
    try { return JSON.parse(localStorage.getItem(k) || "{}"); } catch (e) { return {}; }
  }
  function writeLS(k, obj) {
    try { localStorage.setItem(k, JSON.stringify(obj)); } catch (e) {}
  }

  function mergeFromDesktop(data) {
    if (!data || typeof data !== "object") return false;
    let changed = false;

    const st = readLS(KEYS.state);
    if (data.Weeks && typeof data.Weeks === "object") {
      Object.entries(data.Weeks).forEach(([k, v]) => {
        if (v === true && st["w_" + k] !== true) { st["w_" + k] = true; changed = true; }
      });
    }
    if (data.Topics && typeof data.Topics === "object") {
      Object.entries(data.Topics).forEach(([k, v]) => {
        if (v === true && st["t_" + k] !== true) { st["t_" + k] = true; changed = true; }
      });
    }
    if (data.Projects && typeof data.Projects === "object") {
      Object.entries(data.Projects).forEach(([k, v]) => {
        if (v === true && st["p_" + k] !== true) { st["p_" + k] = true; changed = true; }
      });
    }
    if (changed) writeLS(KEYS.state, st);

    let qaChanged = false;
    const qa = readLS(KEYS.qa);
    if (data.MasteredQAs && typeof data.MasteredQAs === "object") {
      Object.entries(data.MasteredQAs).forEach(([k, v]) => {
        if (v === true && qa[k] !== true) { qa[k] = true; qaChanged = true; }
      });
    }
    if (qaChanged) { writeLS(KEYS.qa, qa); changed = true; }

    let rcChanged = false;
    const rc = readLS(KEYS.recap);
    if (data.RecapDone && typeof data.RecapDone === "object") {
      Object.entries(data.RecapDone).forEach(([k, v]) => {
        if (v === true && rc[k] !== true) { rc[k] = true; rcChanged = true; }
      });
    }
    if (rcChanged) { writeLS(KEYS.recap, rc); changed = true; }

    let lbChanged = false;
    const lb = readLS(KEYS.labs);
    if (data.LabsDone && typeof data.LabsDone === "object") {
      Object.entries(data.LabsDone).forEach(([k, v]) => {
        if (v === true && lb[k] !== true) { lb[k] = true; lbChanged = true; }
      });
    }
    if (lbChanged) { writeLS(KEYS.labs, lb); changed = true; }

    let wvChanged = false;
    const wv = readLS(KEYS.watched);
    if (data.WatchedVideos && typeof data.WatchedVideos === "object") {
      Object.entries(data.WatchedVideos).forEach(([k, v]) => {
        if (v === true && wv[k] !== true) { wv[k] = true; wvChanged = true; }
      });
    }
    if (wvChanged) { writeLS(KEYS.watched, wv); changed = true; }

    return changed;
  }

  function exportDesktopJson() {
    const st = readLS(KEYS.state);
    const Weeks = {}, Topics = {}, Projects = {};
    Object.entries(st).forEach(([k, v]) => {
      if (k.startsWith("w_")) Weeks[k.slice(2)] = !!v;
      else if (k.startsWith("t_")) Topics[k.slice(2)] = !!v;
      else if (k.startsWith("p_")) Projects[k.slice(2)] = !!v;
    });
    const out = {
      Weeks,
      Topics,
      Projects,
      WatchedVideos: readLS(KEYS.watched),
      MasteredQAs: readLS(KEYS.qa),
      RecapDone: readLS(KEYS.recap),
      LabsDone: readLS(KEYS.labs),
      DailyLogs: {}
    };
    const blob = new Blob([JSON.stringify(out, null, 2)], { type: "application/json" });
    const a = document.createElement("a");
    a.href = URL.createObjectURL(blob);
    a.download = "progress.json";
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(a.href), 1500);
  }

  function attachSyncBar(statusMsg) {
    if (document.getElementById("syncBridgeBar")) return;
    const host = document.querySelector("footer") || document.body;
    const bar = document.createElement("div");
    bar.id = "syncBridgeBar";
    bar.style.cssText = "display:inline-flex;flex-wrap:wrap;gap:6px;align-items:center;justify-content:center;margin-top:8px;font-size:0.76rem;color:#94a3b8;";
    const pill = document.createElement("span");
    pill.id = "syncBridgeMsg";
    pill.textContent = statusMsg || "Desktop sync ready";
    pill.style.cssText = "padding:3px 9px;border-radius:999px;background:rgba(56,189,248,0.12);border:1px solid rgba(56,189,248,0.3);color:#bae6fd;";
    const btnStyle = "cursor:pointer;background:rgba(30,41,59,0.85);color:#e2e8f0;border:1px solid rgba(148,163,184,0.28);border-radius:7px;padding:3px 9px;font-size:0.74rem;font-family:inherit;";
    const expBtn = document.createElement("button");
    expBtn.type = "button";
    expBtn.textContent = "Export progress.json";
    expBtn.style.cssText = btnStyle;
    expBtn.onclick = exportDesktopJson;

    const impBtn = document.createElement("button");
    impBtn.type = "button";
    impBtn.textContent = "Import progress.json";
    impBtn.style.cssText = btnStyle;
    const fileIn = document.createElement("input");
    fileIn.type = "file";
    fileIn.accept = ".json,application/json";
    fileIn.style.display = "none";
    impBtn.onclick = () => fileIn.click();
    fileIn.onchange = () => {
      const f = fileIn.files && fileIn.files[0];
      if (!f) return;
      f.text().then(txt => {
        try {
          const data = JSON.parse(txt);
          mergeFromDesktop(data);
          pill.textContent = "Imported! Reloading…";
          setTimeout(() => location.reload(), 300);
        } catch (err) {
          pill.textContent = "Invalid JSON file";
        }
      });
    };

    bar.appendChild(pill);
    bar.appendChild(expBtn);
    bar.appendChild(impBtn);
    bar.appendChild(fileIn);
    if (host.tagName === "FOOTER") {
      host.appendChild(document.createElement("br"));
      host.appendChild(bar);
    } else {
      bar.style.cssText += "width:100%;padding:12px 0 24px;";
      host.appendChild(bar);
    }
  }

  window.PROGRESS_SYNC = { exportDesktopJson, mergeFromDesktop };

  async function init() {
    try {
      const r = await fetch("./desktop-app/progress.json?t=" + Date.now());
      if (!r.ok) { attachSyncBar("Desktop sync: no progress.json yet"); return; }
      const data = await r.json();
      const changed = mergeFromDesktop(data);
      const count =
        Object.values(data.Weeks || {}).filter(Boolean).length +
        Object.values(data.Topics || {}).filter(Boolean).length +
        Object.values(data.Projects || {}).filter(Boolean).length +
        Object.values(data.MasteredQAs || {}).filter(Boolean).length +
        Object.values(data.RecapDone || {}).filter(Boolean).length +
        Object.values(data.LabsDone || {}).filter(Boolean).length;
      if (changed && !sessionStorage.getItem("md2027_synced_reload")) {
        sessionStorage.setItem("md2027_synced_reload", "1");
        location.reload();
        return;
      }
      sessionStorage.removeItem("md2027_synced_reload");
      attachSyncBar(`Synced w/ Desktop App (${count} checks)`);
    } catch (e) {
      attachSyncBar("Desktop sync ready (offline)");
    }
  }

  if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", init);
  else init();
})();
