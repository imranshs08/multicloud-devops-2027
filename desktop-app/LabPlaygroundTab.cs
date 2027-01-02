using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MediaBrush = System.Windows.Media.Brush;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class PgCheckItem
    {
        public string Label { get; set; }
        public string Cmd { get; set; }
    }

    public class PgFlagItem
    {
        public string Token { get; set; }
        public string Desc { get; set; }
    }

    public class PgConcept
    {
        public string Architecture { get; set; }
        public string UnderTheHood { get; set; }
        public string MultiCloud { get; set; }
        public string SecCostTraps { get; set; }
        public string InterviewPitch { get; set; }
    }

    public class PgChallenge
    {
        public string Id { get; set; }
        public string Section { get; set; }
        public string Code { get; set; }
        public string Difficulty { get; set; }
        public int EstMinutes { get; set; }
        public string Topic { get; set; }
        public string Title { get; set; }
        public string TicketSeverity { get; set; }
        public string Scenario { get; set; }
        public List<string> Mission { get; set; }
        public string SetupCmd { get; set; }
        public string ResetCmd { get; set; }
        public string StarterCmd { get; set; }
        public List<string> Hints { get; set; }
        public string SolutionCmd { get; set; }
        public List<PgFlagItem> FlagBreakdown { get; set; }
        public List<PgCheckItem> Checks { get; set; }
        public PgConcept Concept { get; set; }

        public PgChallenge()
        {
            Mission = new List<string>();
            Hints = new List<string>();
            FlagBreakdown = new List<PgFlagItem>();
            Checks = new List<PgCheckItem>();
            Concept = new PgConcept();
        }
    }

    public class WslExecResult
    {
        public string Stdout { get; set; }
        public string Stderr { get; set; }
        public int ExitCode { get; set; }
        public long ElapsedMs { get; set; }
        public bool TimedOut { get; set; }
    }

    // Persistent live WSL2 bash session keeping cd, env vars, PIDs & history across commands!
    public class WslLiveShell
    {
        private const string MARKER = "__MD27_END__";
        private Process _proc = null;
        private readonly object _lock = new object();
        public bool IsAlive { get { return _proc != null && !_proc.HasExited; } }
        public bool IsBusy { get; private set; }
        public string Cwd { get; private set; }
        public int LastExit { get; private set; }

        public event Action<string> OnOutput;
        public event Action<int, string> OnPromptReady;

        public WslLiveShell()
        {
            Cwd = "~";
            LastExit = 0;
        }

        public void EnsureStarted()
        {
            lock (_lock)
            {
                if (_proc != null && !_proc.HasExited) return;
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 --cd ~ -- bash -s")
                    {
                        UseShellExecute = false,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        StandardOutputEncoding = Encoding.UTF8,
                        StandardErrorEncoding = Encoding.UTF8,
                        CreateNoWindow = true
                    };
                    psi.EnvironmentVariables["TERM"] = "xterm";
                    Process p = new Process { StartInfo = psi };
                    p.OutputDataReceived += HandleStdout;
                    p.ErrorDataReceived += HandleStderr;
                    p.Start();
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    _proc = p;
                    IsBusy = false;
                }
                catch (Exception ex)
                {
                    Emit("[WSL2 launch failed: " + ex.Message + "]\n");
                }
            }
        }

        private void HandleStdout(object sender, DataReceivedEventArgs e)
        {
            if (e.Data == null) return;
            string line = e.Data;
            int idx = line.IndexOf(MARKER + ":");
            if (idx >= 0)
            {
                if (idx > 0) Emit(line.Substring(0, idx) + "\n");
                string meta = line.Substring(idx + MARKER.Length + 1);
                string[] parts = meta.Split(new char[] { ':' }, 2);
                int ec = 0;
                if (parts.Length >= 1) int.TryParse(parts[0], out ec);
                string cwd = parts.Length >= 2 ? parts[1] : "~";
                LastExit = ec;
                Cwd = cwd;
                IsBusy = false;
                Action<int, string> cb = OnPromptReady;
                if (cb != null) cb(ec, cwd);
                return;
            }
            Emit(line + "\n");
        }

        private void HandleStderr(object sender, DataReceivedEventArgs e)
        {
            if (e.Data == null) return;
            string line = e.Data;
            if (line.IndexOf("a terminal is required", StringComparison.OrdinalIgnoreCase) >= 0)
                Emit(line + "\n[Tip] This command needs sudo password — click 'Open WSL2 Window' to run it interactively!\n");
            else
                Emit(line + "\n");
        }

        private void Emit(string txt)
        {
            Action<string> cb = OnOutput;
            if (cb != null) cb(txt);
        }

        public void SendCommand(string rawCmd)
        {
            EnsureStarted();
            lock (_lock)
            {
                if (_proc == null || _proc.HasExited) return;
                string lf = (rawCmd ?? "").Replace("\r\n", "\n").Replace("\r", "\n");
                IsBusy = true;
                try
                {
                    string wrapped = lf + "\n__rc=$?\nprintf '" + MARKER + ":%d:%s\\n' \"$__rc\" \"${PWD/#$HOME/~}\"\n";
                    byte[] bytes = Encoding.UTF8.GetBytes(wrapped);
                    _proc.StandardInput.BaseStream.Write(bytes, 0, bytes.Length);
                    _proc.StandardInput.BaseStream.Flush();
                }
                catch (Exception ex)
                {
                    IsBusy = false;
                    Emit("[Error writing to WSL2 shell: " + ex.Message + "]\n");
                    Action<int, string> cb = OnPromptReady;
                    if (cb != null) cb(-1, Cwd);
                }
            }
        }

        public void Restart()
        {
            lock (_lock)
            {
                try { if (_proc != null && !_proc.HasExited) _proc.Kill(); } catch { }
                _proc = null;
                IsBusy = false;
            }
            EnsureStarted();
        }

        public void DisposeQuiet()
        {
            lock (_lock)
            {
                try { if (_proc != null && !_proc.HasExited) _proc.Kill(); } catch { }
                _proc = null;
            }
        }
    }

    public static class LabPlaygroundUI
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };

        // Session UI state (persisted across tab refreshes)
        private static string _selectedPhase = "P1";
        private static string _selectedSec = "w01";
        private static string _selectedId = "w1_1";
        private static bool _blindMode = false;
        private static bool _consoleFull = false;
        private static double _leftSplitStar = 0.96;
        private static double _rightSplitStar = 1.14;
        private static double _termOutHeight = 400;
        private static int _hintLevel = 0;
        private static bool _solOpen = false;
        private static string _conceptTab = "architecture";
        private static bool _isGrading = false;
        private static int _timerSeconds = 0;
        private static DispatcherTimer _blindTimer = null;
        private static TextBlock _blindTimerText = null;
        private static Dictionary<string, List<bool>> _checkResults = new Dictionary<string, List<bool>>();
        private static Dictionary<string, string> _lastStatus = new Dictionary<string, string>();
        private static readonly HashSet<string> _setupDoneIds = new HashSet<string>();
        private static bool _toolboxOpen = true;
        private static string _searchQuery = "";
        private static string _masteryFilter = "all"; // "all" | "pending" | "peeked" | "solo"

        public static string CurrentLabId { get { return _selectedId; } }

        public static string LookupLabLabel(string repoRoot, string labId)
        {
            if (string.IsNullOrEmpty(labId)) return "";
            List<PhasePack> packs = LoadAllPhases(repoRoot);
            for (int i = 0; i < packs.Count; i++)
            {
                List<PgChallenge> list = packs[i].Challenges;
                for (int j = 0; j < list.Count; j++)
                {
                    if (list[j].Id == labId)
                    {
                        string t = list[j].Title;
                        if (t.Length > 34) t = t.Substring(0, 34) + "...";
                        return list[j].Code + " · " + t;
                    }
                }
            }
            return labId;
        }

        private static string ResolveNoteForTopic(TrackerEngine eng, string topic)
        {
            if (string.IsNullOrEmpty(topic)) return "01-Roadmap/interview-memory-short-notes.md";
            string t = topic.Trim().ToLowerInvariant();
            string found;
            if (eng != null && eng.Repo != null && eng.Repo.NotePathByTopic != null &&
                eng.Repo.NotePathByTopic.TryGetValue(t, out found) && !string.IsNullOrEmpty(found))
                return found;
            if (t == "hardware" || t == "raid") return "02-Foundations/01-Hardware-and-Networking/hardware-notes.md";
            if (t == "networking" || t == "dns" || t == "cidr") return "02-Foundations/01-Hardware-and-Networking/networking-notes.md";
            if (t == "linux" || t == "bash") return "02-Foundations/02-Linux-and-Bash/README.md";
            if (t == "git") return "02-Foundations/03-Git-and-GitHub/README.md";
            if (t == "azure") return "04-Azure/README.md";
            if (t == "docker" || t == "kubernetes" || t == "helm" || t == "argocd") return "05-DevOps-Tools/README.md";
            if (t == "aws" || t == "db-ops") return "03-AWS/README.md";
            if (t == "openshift") return "11-OpenShift/README.md";
            if (t == "rag-mcp") return "06-GenAI-AIOps/README.md";
            return "01-Roadmap/interview-memory-short-notes.md";
        }

        private static int MasteryRank(string mv)
        {
            if (mv == "solo") return 3;
            if (mv == "hints") return 2;
            if (mv == "peeked") return 1;
            return 0;
        }

        // #6: 15-Minute Timed CKA / SRE Incident Drill Mode (3 random labs + live Cert Readiness sync)
        private static bool _drillActive = false;
        private static bool _pendingStartDrill = false;
        private static List<string> _drillIds = new List<string>();
        private static HashSet<string> _drillPassed = new HashSet<string>();
        private static DateTime _drillStartUtc = DateTime.UtcNow;
        private static string _drillSummary = "";

        // Direct-typing persistent native WSL2 conhost.exe terminal state
        private static WslConhostHost _activeHost = null;
        private static TextBlock _activeStatusTb = null;
        private static Dispatcher _uiDisp = null;

        public static void SelectChallenge(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (id == "__DRILL__")
            {
                _pendingStartDrill = true;
                return;
            }
            _selectedId = id;
            if (id.StartsWith("p2_")) { _selectedPhase = "P2"; }
            else if (id.StartsWith("p3_")) { _selectedPhase = "P3"; }
            else if (id.StartsWith("p4_")) { _selectedPhase = "P4"; }
            else if (id.StartsWith("p5_")) { _selectedPhase = "P5"; }
            else if (id.StartsWith("p6_")) { _selectedPhase = "P6"; }
            else if (id.StartsWith("p7_")) { _selectedPhase = "P7"; }
            else if (id.StartsWith("p8_")) { _selectedPhase = "P8"; }
            else if (id.StartsWith("p9_")) { _selectedPhase = "P9"; }
            else if (id.StartsWith("p10_")) { _selectedPhase = "P10"; }
            else if (id.StartsWith("p11_")) { _selectedPhase = "P11"; }
            else if (id.StartsWith("p12_")) { _selectedPhase = "P12"; }
            else { _selectedPhase = "P1"; }
            if (id.StartsWith("d0_")) _selectedSec = "day0";
            else if (id.StartsWith("w1_")) _selectedSec = "w01";
            else if (id.StartsWith("w2_")) _selectedSec = "w02";
            else if (id.StartsWith("w3_")) _selectedSec = "w03";
            else if (id == "c_1") _selectedSec = "cleanup";
            else _selectedSec = "all";
            _hintLevel = 0;
            _solOpen = false;
        }

        private static bool _stateHooked = false;
        private static string _termStatusLabel = XtermTerminalHost.IsXtermActive ? "Connected (xterm.js + ConPTY)" : "Idle";
        private static void EnsureShell(Dispatcher disp)
        {
            _uiDisp = disp;
            if (!_stateHooked)
            {
                _stateHooked = true;
                XtermTerminalHost.OnStateChanged += delegate(string st)
                {
                    _termStatusLabel = st;
                    if (_uiDisp == null) return;
                    _uiDisp.BeginInvoke(new Action(delegate
                    {
                        if (_activeStatusTb != null)
                            _activeStatusTb.Text = "WSL2 xterm.js · " + st;
                    }));
                };
                WslConhostSession.OnStateChanged += delegate(string st)
                {
                    if (XtermTerminalHost.IsXtermActive || _uiDisp == null) return;
                    _termStatusLabel = st;
                    _uiDisp.BeginInvoke(new Action(delegate
                    {
                        if (_activeStatusTb != null)
                            _activeStatusTb.Text = "NATIVE WSL2 PTY · " + st;
                    }));
                };
            }
        }

        private static void InjectAndRun(string cmd, bool echoLine)
        {
            if (string.IsNullOrEmpty(cmd)) return;
            if (XtermTerminalHost.IsXtermActive) XtermTerminalHost.SendCommand(cmd, true);
            else WslConhostSession.SendTextAsync(cmd, true, _uiDisp);
        }

        private static void PasteClipboardToConhost()
        {
            if (XtermTerminalHost.IsXtermActive) { XtermTerminalHost.PasteClipboard(); return; }
            try
            {
                if (Clipboard.ContainsText())
                {
                    string raw = Clipboard.GetText() ?? "";
                    string cleaned = raw.Replace("\r\n", "\n").Replace("\r", "\n").Trim('\n');
                    if (cleaned.Contains("\n"))
                    {
                        string[] lines = cleaned.Split('\n');
                        List<string> nonEmpty = new List<string>();
                        for (int i = 0; i < lines.Length; i++)
                        {
                            string ln = lines[i].Trim();
                            if (ln.Length > 0) nonEmpty.Add(ln);
                        }
                        cleaned = string.Join(" ; ", nonEmpty.ToArray());
                    }
                    if (cleaned.Length > 0) WslConhostSession.SendTextAsync(cleaned, false, _uiDisp);
                }
            }
            catch { }
        }

        // Borderless, hover-free selectable text (drag-select, Ctrl+C, right-click Copy on dark cards!)
        private static ControlTemplate _selectableTpl = null;
        private static ControlTemplate SelectableTemplate()
        {
            if (_selectableTpl != null) return _selectableTpl;
            FrameworkElementFactory sv = new FrameworkElementFactory(typeof(ScrollViewer));
            sv.Name = "PART_ContentHost";
            sv.SetValue(Control.PaddingProperty, new Thickness(0));
            sv.SetValue(FrameworkElement.MarginProperty, new Thickness(0));
            ControlTemplate tpl = new ControlTemplate(typeof(TextBox));
            tpl.VisualTree = sv;
            _selectableTpl = tpl;
            return tpl;
        }

        public static TextBox MakeSelectableText(string text, MediaBrush fg, double fontSize, string fontFamilyName, bool bold)
        {
            return new TextBox
            {
                Text = text ?? "",
                IsReadOnly = true,
                IsReadOnlyCaretVisible = false,
                Template = SelectableTemplate(),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(0),
                Margin = new Thickness(0),
                Foreground = fg,
                SelectionBrush = Theme.BrushHex("#1D4ED8"),
                SelectionOpacity = 0.65,
                FontSize = fontSize,
                FontFamily = new FontFamily(string.IsNullOrEmpty(fontFamilyName) ? "Segoe UI" : fontFamilyName),
                FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Cursor = Cursors.IBeam,
                FocusVisualStyle = null
            };
        }

        public static Button MakeCopyButton(string textToCopy, string label)
        {
            Button b = Theme.ActionButton(label, Theme.PanelSoft, Theme.Border, Theme.Muted, 7, 1, 9.2);
            b.ToolTip = "Copy text to clipboard (or highlight & press Ctrl+C)";
            b.Click += delegate
            {
                try
                {
                    Clipboard.SetText(textToCopy ?? "");
                    b.Content = "Copied!";
                    DispatcherTimer resetT = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
                    resetT.Tick += delegate { resetT.Stop(); b.Content = label; };
                    resetT.Start();
                }
                catch { }
            };
            return b;
        }

        public class PhasePack
        {
            public string Phase { get; set; }
            public string ShortLabel { get; set; }
            public string Title { get; set; }
            public List<string[]> Sections { get; set; }
            public List<PgChallenge> Challenges { get; set; }
            public PhasePack() { Sections = new List<string[]>(); Challenges = new List<PgChallenge>(); }
        }

        private static readonly string[][] PhaseCatalog = new string[][] {
            new string[] { "P1", "P1 · Foundations", "labs-phase1-playground.js" },
            new string[] { "P2", "P2 · Azure AZ-104", "labs-phase2-playground.js" },
            new string[] { "P3", "P3 · Docker & K8s", "labs-phase3-playground.js" },
            new string[] { "P4", "P4 · CKA Sprint", "labs-phase4-playground.js" },
            new string[] { "P5", "P5 · AWS & DB Ops", "labs-phase5-playground.js" },
            new string[] { "P6", "P6 · Cert Buffer", "labs-phase6-playground.js" },
            new string[] { "P7", "P7 · Nginx/GitLab", "labs-phase7-playground.js" },
            new string[] { "P8", "P8 · TF/CI/Ansible", "labs-phase8-playground.js" },
            new string[] { "P9", "P9 · Vault/GitOps", "labs-phase9-playground.js" },
            new string[] { "P10", "P10 · Python/Obs", "labs-phase10-playground.js" },
            new string[] { "P11", "P11 · GenAI/Mocks", "labs-phase11-playground.js" },
            new string[] { "P12", "P12 · OpenShift 4", "labs-phase12-playground.js" }
        };

        public static List<PhasePack> LoadAllPhases(string repoRoot)
        {
            List<PhasePack> packs = new List<PhasePack>();
            for (int pi = 0; pi < PhaseCatalog.Length; pi++)
            {
                string code = PhaseCatalog[pi][0];
                string lbl = PhaseCatalog[pi][1];
                string file = PhaseCatalog[pi][2];
                string path = IOPath.Combine(repoRoot, "data", file);
                if (!File.Exists(path)) continue;
                try
                {
                    string raw = File.ReadAllText(path, Encoding.UTF8);
                    int eq = raw.IndexOf('=');
                    if (eq < 0) continue;
                    string json = raw.Substring(eq + 1).Trim();
                    if (json.EndsWith(";")) json = json.Substring(0, json.Length - 1).Trim();
                    Dictionary<string, object> root = Json.Deserialize<Dictionary<string, object>>(json);
                    if (root == null || !root.ContainsKey("challenges")) continue;

                    PhasePack pk = new PhasePack { Phase = code, ShortLabel = lbl, Title = GetStr(root, "title") };
                    ArrayList sArr = root.ContainsKey("sections") ? root["sections"] as ArrayList : null;
                    if (sArr != null)
                    {
                        foreach (object so in sArr)
                        {
                            ArrayList pair = so as ArrayList;
                            if (pair != null && pair.Count >= 2)
                                pk.Sections.Add(new string[] { Convert.ToString(pair[0]), Convert.ToString(pair[1]) });
                        }
                    }
                    else if (code == "P1")
                    {
                        pk.Sections.Add(new string[] { "day0", "Day-0" });
                        pk.Sections.Add(new string[] { "w01", "W01 Net & HW" });
                        pk.Sections.Add(new string[] { "w02", "W02 Linux & LVM" });
                        pk.Sections.Add(new string[] { "w03", "W03 Debug/Bash/Git" });
                        pk.Sections.Add(new string[] { "cleanup", "Cleanup" });
                    }
                    ArrayList arr = root["challenges"] as ArrayList;
                    if (arr != null)
                    {
                        for (int i = 0; i < arr.Count; i++)
                        {
                            Dictionary<string, object> d = arr[i] as Dictionary<string, object>;
                            if (d == null) continue;
                            pk.Challenges.Add(ParseChallenge(d));
                        }
                    }
                    if (pk.Challenges.Count > 0) packs.Add(pk);
                }
                catch { }
            }
            return packs;
        }

        private static PgChallenge ParseChallenge(Dictionary<string, object> d)
        {
            PgChallenge ch = new PgChallenge
            {
                Id = GetStr(d, "id"),
                Section = GetStr(d, "section"),
                Code = GetStr(d, "code"),
                Difficulty = GetStr(d, "difficulty"),
                EstMinutes = GetInt(d, "estMinutes", 10),
                Topic = GetStr(d, "topic"),
                Title = GetStr(d, "title"),
                TicketSeverity = GetStr(d, "ticketSeverity"),
                Scenario = GetStr(d, "scenario"),
                SetupCmd = GetStr(d, "setupCmd"),
                ResetCmd = GetStr(d, "resetCmd"),
                StarterCmd = GetStr(d, "starterCmd"),
                SolutionCmd = GetStr(d, "solutionCmd")
            };
            ArrayList ms = d.ContainsKey("mission") ? d["mission"] as ArrayList : null;
            if (ms != null) foreach (object o in ms) ch.Mission.Add(Convert.ToString(o));
            ArrayList hs = d.ContainsKey("hints") ? d["hints"] as ArrayList : null;
            if (hs != null) foreach (object o in hs) ch.Hints.Add(Convert.ToString(o));
            ArrayList fb = d.ContainsKey("flagBreakdown") ? d["flagBreakdown"] as ArrayList : null;
            if (fb != null)
            {
                foreach (object o in fb)
                {
                    ArrayList pair = o as ArrayList;
                    if (pair != null && pair.Count >= 2)
                        ch.FlagBreakdown.Add(new PgFlagItem { Token = Convert.ToString(pair[0]), Desc = Convert.ToString(pair[1]) });
                }
            }
            ArrayList cks = d.ContainsKey("checks") ? d["checks"] as ArrayList : null;
            if (cks != null)
            {
                foreach (object o in cks)
                {
                    Dictionary<string, object> cd = o as Dictionary<string, object>;
                    if (cd != null) ch.Checks.Add(new PgCheckItem { Label = GetStr(cd, "label"), Cmd = GetStr(cd, "cmd") });
                }
            }
            Dictionary<string, object> co = d.ContainsKey("concept") ? d["concept"] as Dictionary<string, object> : null;
            if (co != null)
            {
                ch.Concept = new PgConcept
                {
                    Architecture = GetStr(co, "architecture"),
                    UnderTheHood = GetStr(co, "underTheHood"),
                    MultiCloud = GetStr(co, "multiCloud"),
                    SecCostTraps = GetStr(co, "secCostTraps"),
                    InterviewPitch = GetStr(co, "interviewPitch")
                };
            }
            return ch;
        }

        public static List<PgChallenge> LoadChallenges(string repoRoot)
        {
            List<PgChallenge> all = new List<PgChallenge>();
            List<PhasePack> packs = LoadAllPhases(repoRoot);
            for (int i = 0; i < packs.Count; i++) all.AddRange(packs[i].Challenges);
            return all;
        }

        private static string RegexStripCount(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            int p = raw.IndexOf(" (");
            return p > 0 ? raw.Substring(0, p).Trim() : raw.Trim();
        }

        private static string GetStr(Dictionary<string, object> d, string k)
        {
            object v;
            return (d != null && d.TryGetValue(k, out v) && v != null) ? Convert.ToString(v) : "";
        }

        private static int GetInt(Dictionary<string, object> d, string k, int fallback)
        {
            object v;
            if (d != null && d.TryGetValue(k, out v) && v != null)
            {
                int r;
                if (int.TryParse(Convert.ToString(v), out r)) return r;
            }
            return fallback;
        }

        // Concurrency limiter (max 3 simultaneous background WSL2 jobs -> zero thundering herd / CPU spike!)
        private static readonly SemaphoreSlim _wslGate = new SemaphoreSlim(ResourceGuard.MaxConcurrentWslJobs, ResourceGuard.MaxConcurrentWslJobs);

        // Separate read-only execution for Auto-Grader & Sandbox checks (capped concurrency, Linux timeout -k, 256KB buffer cap, BelowNormal priority!)
        public static WslExecResult RunWslCommand(string bashScript, int timeoutMs)
        {
            WslExecResult res = new WslExecResult { ExitCode = -1, Stdout = "", Stderr = "" };
            Stopwatch sw = Stopwatch.StartNew();
            bool acquired = false;
            int waitMs = Math.Min(Math.Max(timeoutMs, 10000), 60000);
            int secTimeout = Math.Max(3, (timeoutMs + 999) / 1000);
            try
            {
                acquired = _wslGate.Wait(waitMs);
                if (!acquired)
                {
                    res.TimedOut = true;
                    res.ExitCode = 124;
                    res.Stderr = "WSL2 job queue busy (> " + ResourceGuard.MaxConcurrentWslJobs + " concurrent jobs). Retry shortly.";
                    return res;
                }
                ResourceGuard.WslJobEnter();
                string lf = (bashScript ?? "").Replace("\r\n", "\n").Replace("\r", "\n");
                // Wrap with Linux `timeout -k 3 <sec>` so runaway child processes inside WSL2 are cleanly SIGKILL'd!
                string args = "-d Ubuntu-24.04 -- timeout -k 3 " + secTimeout + " bash -s";
                ProcessStartInfo psi = new ProcessStartInfo(@"C:\Windows\System32\wsl.exe", args)
                {
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                    CreateNoWindow = true
                };
                using (Process p = new Process { StartInfo = psi })
                {
                    StringBuilder so = new StringBuilder();
                    StringBuilder se = new StringBuilder();
                    p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null && so.Length < ResourceGuard.MaxSubprocessOutputBytes) so.AppendLine(e.Data);
                    };
                    p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null && se.Length < ResourceGuard.MaxSubprocessOutputBytes) se.AppendLine(e.Data);
                    };
                    p.Start();
                    try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();

                    // Always include ~/.local/bin so non-interactive probes find user-installed CLIs (kubectl, oc, argocd, gitleaks)!
                byte[] bytes = Encoding.UTF8.GetBytes("export PATH=\"$HOME/.local/bin:$PATH\"\n" + lf + "\n");
                    p.StandardInput.BaseStream.Write(bytes, 0, bytes.Length);
                    p.StandardInput.BaseStream.Flush();
                    p.StandardInput.Close();

                    bool done = p.WaitForExit(timeoutMs + 4000);
                    if (!done)
                    {
                        try { p.Kill(); } catch { }
                        res.TimedOut = true;
                        res.ExitCode = 124;
                    }
                    else
                    {
                        p.WaitForExit();
                        res.ExitCode = p.ExitCode;
                        if (p.ExitCode == 124 || p.ExitCode == 137) res.TimedOut = true;
                    }
                    res.Stdout = so.ToString().TrimEnd('\r', '\n');
                    res.Stderr = se.ToString().TrimEnd('\r', '\n');
                }
            }
            catch (Exception ex)
            {
                res.Stderr = ex.Message;
                res.ExitCode = -1;
            }
            finally
            {
                sw.Stop();
                if (acquired)
                {
                    ResourceGuard.WslJobExit(sw.ElapsedMilliseconds, res.TimedOut);
                    _wslGate.Release();
                }
            }
            res.ElapsedMs = sw.ElapsedMilliseconds;
            return res;
        }

        private static string FormatTime(int sec)
        {
            return (sec / 60).ToString("00") + ":" + (sec % 60).ToString("00");
        }

        private static void StopBlindTimer()
        {
            if (_blindTimer != null) { _blindTimer.Stop(); _blindTimer = null; }
        }

        private static void StartBlindTimer(int mins)
        {
            StopBlindTimer();
            _timerSeconds = mins * 60;
            _blindTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _blindTimer.Tick += delegate
            {
                if (_timerSeconds > 0) _timerSeconds--;
                if (_blindTimerText != null) _blindTimerText.Text = "TIMER " + FormatTime(_timerSeconds);
                if (_timerSeconds == 0) StopBlindTimer();
            };
            _blindTimer.Start();
        }

        private static bool NeedsLabSetup(PgChallenge cur)
        {
            if (cur == null || string.IsNullOrEmpty(cur.SetupCmd)) return false;
            string s = cur.SetupCmd;
            return s.Contains("mkdir") || s.Contains("truncate") || s.Contains("nohup") || s.Contains("git init") || s.Contains("printf") || s.Contains("rm -f") || s.Contains("cat >");
        }

        private static string FormatFailDiagnostic(string checkCmd)
        {
            if (string.IsNullOrEmpty(checkCmd)) return "";
            string c = checkCmd.Trim();
            if (c.Length > 150) c = c.Substring(0, 150) + "...";
            return "Grader checked: " + c;
        }

        private static void BeginIncidentDrill(List<PgChallenge> phasePool, List<PgChallenge> grandPool, Func<string, bool> isLabDone)
        {
            List<PgChallenge> candidates = new List<PgChallenge>();
            for (int i = 0; i < phasePool.Count; i++)
                if (phasePool[i].Checks != null && phasePool[i].Checks.Count > 0 && !isLabDone(phasePool[i].Id))
                    candidates.Add(phasePool[i]);
            if (candidates.Count < 3)
            {
                for (int i = 0; i < phasePool.Count; i++)
                    if (phasePool[i].Checks != null && phasePool[i].Checks.Count > 0 && !candidates.Contains(phasePool[i]))
                        candidates.Add(phasePool[i]);
            }
            if (candidates.Count < 3)
            {
                for (int i = 0; i < grandPool.Count; i++)
                    if (grandPool[i].Checks != null && grandPool[i].Checks.Count > 0 && !candidates.Contains(grandPool[i]))
                        candidates.Add(grandPool[i]);
            }
            Random rng = new Random();
            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                PgChallenge tmp = candidates[i];
                candidates[i] = candidates[j];
                candidates[j] = tmp;
            }
            _drillIds.Clear();
            _drillPassed.Clear();
            int take = Math.Min(3, candidates.Count);
            for (int i = 0; i < take; i++) _drillIds.Add(candidates[i].Id);
            if (_drillIds.Count == 0) return;

            _drillActive = true;
            _drillSummary = "";
            _drillStartUtc = DateTime.UtcNow;
            _blindMode = true;
            _hintLevel = 0;
            _solOpen = false;
            SelectChallenge(_drillIds[0]);
            StartBlindTimer(15);
        }

        private static void FinishIncidentDrill(bool completedAll)
        {
            TimeSpan elapsed = DateTime.UtcNow - _drillStartUtc;
            int mins = (int)elapsed.TotalMinutes;
            int secs = elapsed.Seconds;
            int passed = _drillPassed.Count;
            int total = _drillIds.Count;
            _drillActive = false;
            _blindMode = false;
            StopBlindTimer();
            _drillSummary = (completedAll ? "🏆 15m INCIDENT DRILL COMPLETE" : "⏱ 15m INCIDENT DRILL ENDED") +
                "  ·  Score: " + passed + " / " + total + " Passed (" + mins + "m " + secs.ToString("00") + "s)" +
                "  ·  Passed labs auto-synced to Cert Exam Domain Readiness Matrix (AZ-104 · CKA · SAA-C03)!";
        }

        public static UIElement BuildPlayground(TrackerEngine eng, Dispatcher disp, Action refreshUi, bool isMaximized, Action onToggleMaximize, Action<string> onOpenNote)
        {
            EnsureShell(disp);
            StackPanel sp = new StackPanel();
            List<PhasePack> packs = LoadAllPhases(eng.RepoRoot);
            if (packs.Count == 0)
            {
                sp.Children.Add(new TextBlock { Text = "Could not load any data/labs-phase*-playground.js files.", Foreground = Theme.Danger, FontSize = 13, Margin = new Thickness(4) });
                return sp;
            }
            PhasePack curPack = packs.FirstOrDefault(p => p.Phase == _selectedPhase) ?? packs[0];
            _selectedPhase = curPack.Phase;
            List<PgChallenge> all = curPack.Challenges;
            List<PgChallenge> grandAll = new List<PgChallenge>();
            Dictionary<string, string> labToPhase = new Dictionary<string, string>();
            for (int pi = 0; pi < packs.Count; pi++)
            {
                for (int ci = 0; ci < packs[pi].Challenges.Count; ci++)
                {
                    grandAll.Add(packs[pi].Challenges[ci]);
                    labToPhase[packs[pi].Challenges[ci].Id] = packs[pi].Phase;
                }
            }

            if (eng.State.LabsDone == null) eng.State.LabsDone = new Dictionary<string, bool>();
            if (eng.State.LabsMastery == null) eng.State.LabsMastery = new Dictionary<string, string>();
            Func<string, bool> isLabDone = delegate(string lid)
            {
                bool d = false;
                if (eng.State.LabsDone.TryGetValue(lid, out d) && d) return true;
                string mv = "";
                return eng.State.LabsMastery.TryGetValue(lid, out mv) && !string.IsNullOrEmpty(mv);
            };
            Func<string, string> getMastery = delegate(string lid)
            {
                string mv = "";
                eng.State.LabsMastery.TryGetValue(lid, out mv);
                return mv ?? "";
            };

            string qTrim = (_searchQuery ?? "").Trim();
            bool isSearchActive = !string.IsNullOrEmpty(qTrim);
            List<PgChallenge> visible;
            if (isSearchActive)
            {
                string ql = qTrim.ToLowerInvariant();
                visible = grandAll.Where(c =>
                    (c.Code ?? "").ToLowerInvariant().Contains(ql) ||
                    (c.Title ?? "").ToLowerInvariant().Contains(ql) ||
                    (c.Topic ?? "").ToLowerInvariant().Contains(ql) ||
                    (c.Scenario ?? "").ToLowerInvariant().Contains(ql) ||
                    (c.SolutionCmd ?? "").ToLowerInvariant().Contains(ql)).ToList();
            }
            else
            {
                visible = _selectedSec == "all" ? all : all.Where(c => c.Section == _selectedSec).ToList();
                if (_masteryFilter == "pending") visible = visible.Where(c => !isLabDone(c.Id)).ToList();
                else if (_masteryFilter == "peeked") visible = visible.Where(c => getMastery(c.Id) == "peeked").ToList();
                else if (_masteryFilter == "solo") visible = visible.Where(c => getMastery(c.Id) == "solo").ToList();
            }
            PgChallenge cur = (visible.Count > 0 ? visible.FirstOrDefault(c => c.Id == _selectedId) : null)
                ?? all.FirstOrDefault(c => c.Id == _selectedId)
                ?? (visible.Count > 0 ? visible[0] : all[0]);
            _selectedId = cur.Id;
            if (!string.Equals(eng.State.LastLabId, cur.Id, StringComparison.Ordinal))
            {
                eng.State.LastLabId = cur.Id;
                eng.SaveStateQuiet();
            }
            if (_pendingStartDrill)
            {
                _pendingStartDrill = false;
                BeginIncidentDrill(all, grandAll, isLabDone);
                curPack = packs.FirstOrDefault(p => p.Phase == _selectedPhase) ?? packs[0];
                all = curPack.Challenges;
                visible = _selectedSec == "all" ? all : all.Where(c => c.Section == _selectedSec).ToList();
                if (visible.Count == 0) { _selectedSec = "all"; visible = all; }
                cur = visible.FirstOrDefault(c => c.Id == _selectedId) ?? all.FirstOrDefault(c => c.Id == _selectedId) ?? visible[0];
                _selectedId = cur.Id;
            }
            int doneCnt = all.Count(c => isLabDone(c.Id));
            int masteredCnt = all.Count(c => eng.State.LabsMastery.ContainsKey(c.Id) && !string.IsNullOrEmpty(eng.State.LabsMastery[c.Id]));
            int grandDone = grandAll.Count(c => isLabDone(c.Id));

            // Multi-Phase Selector Bar (auto-discovers P1..P12!)
            WrapPanel phaseBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 7) };
            for (int pi = 0; pi < packs.Count; pi++)
            {
                PhasePack pk = packs[pi];
                bool pAct = (pk.Phase == curPack.Phase);
                int pDone = pk.Challenges.Count(c => isLabDone(c.Id));
                bool pFull = (pk.Challenges.Count > 0 && pDone == pk.Challenges.Count);
                Button pBtn = Theme.ActionButton(pk.ShortLabel + " (" + pDone + "/" + pk.Challenges.Count + ")", pAct ? Theme.BlueBg : (pFull ? Theme.GreenBg : Theme.Card), pAct ? Theme.Sky : (pFull ? Theme.GreenBorder : Theme.Border), pAct ? Theme.Sky : (pFull ? Theme.GreenText : Theme.Muted), 10, 5, 10.8);
                pBtn.Margin = new Thickness(0, 0, 6, 4);
                string pkCode = pk.Phase;
                string pkFirstId = pk.Challenges[0].Id;
                pBtn.Click += delegate
                {
                    _selectedPhase = pkCode;
                    _selectedSec = "all";
                    _selectedId = pkFirstId;
                    _hintLevel = 0; _solOpen = false;
                    refreshUi();
                };
                phaseBar.Children.Add(pBtn);
            }
            sp.Children.Add(phaseBar);

            // Top Banner
            Border banner = new Border { Background = Theme.Panel, BorderBrush = doneCnt == all.Count ? Theme.GreenBorder : Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 8) };
            Grid bg = new Grid();
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel bLeft = new StackPanel();
            bLeft.Children.Add(new TextBlock { Text = curPack.ShortLabel.ToUpperInvariant() + " PLAYGROUND  ·  " + doneCnt + " / " + all.Count + " DONE (" + grandDone + "/" + grandAll.Count + " TOTAL)  ·  " + masteredCnt + " AUTO-GRADED", FontSize = 11.6, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap });
            Border pb = Theme.ProgressBar(all.Count > 0 ? (doneCnt * 100.0 / all.Count) : 0, Theme.Green, 5);
            pb.Margin = new Thickness(0, 6, 14, 0);
            bLeft.Children.Add(pb);
            bg.Children.Add(bLeft);

            WrapPanel bRight = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            if (_blindMode)
            {
                Border tPill = new Border { Background = Theme.BrushArgb(255, 45, 36, 15), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(999), Padding = new Thickness(9, 4, 9, 4), Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
                _blindTimerText = new TextBlock { Text = "TIMER " + FormatTime(_timerSeconds), FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = Theme.Warn };
                tPill.Child = _blindTimerText;
                bRight.Children.Add(tPill);
            }
            else _blindTimerText = null;

            Button drillBtn = Theme.ActionButton(_drillActive ? "End Drill" : "15m Incident Drill", _drillActive ? Theme.BrushArgb(255, 50, 22, 26) : Theme.BrushHex("#1A1838"), _drillActive ? Theme.Danger : Theme.Indigo, _drillActive ? Theme.Danger : Theme.Indigo, 10, 5, 10.8);
            drillBtn.Margin = new Thickness(0, 0, 6, 0);
            drillBtn.ToolTip = "15-Minute Timed CKA/SRE Exam Drill: draws 3 random incident labs in Blind Mode, auto-grades via live WSL2 & updates Cert Readiness!";
            drillBtn.Click += delegate
            {
                if (_drillActive) { FinishIncidentDrill(false); }
                else { BeginIncidentDrill(all, grandAll, isLabDone); }
                refreshUi();
            };
            bRight.Children.Add(drillBtn);

            Button blindBtn = Theme.ActionButton(_blindMode ? "Exit Blind" : "Exam Mode", _blindMode ? Theme.BrushArgb(255, 45, 36, 15) : Theme.Card, _blindMode ? Theme.Warn : Theme.Border, _blindMode ? Theme.Warn : Theme.Text, 10, 5, 10.8);
            blindBtn.Margin = new Thickness(0, 0, 6, 0);
            blindBtn.Click += delegate
            {
                _blindMode = !_blindMode;
                if (_blindMode) { _hintLevel = 0; _solOpen = false; StartBlindTimer(cur.EstMinutes); }
                else StopBlindTimer();
                refreshUi();
            };
            bRight.Children.Add(blindBtn);

            Button maxBtn = Theme.ActionButton(isMaximized ? "Restore (Esc)" : "Maximize", isMaximized ? Theme.GreenBg : Theme.BlueBg, isMaximized ? Theme.GreenBorder : Theme.BlueBorder, isMaximized ? Theme.GreenText : Theme.BlueText, 10, 5, 10.8);
            maxBtn.Margin = new Thickness(0, 0, 6, 0);
            maxBtn.Click += delegate { if (onToggleMaximize != null) onToggleMaximize(); };
            bRight.Children.Add(maxBtn);

            Button openWin = Theme.ActionButton("WSL2 Window", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 5, 10.8);
            openWin.ToolTip = "Open external Windows Terminal for sudo password or interactive vim/htop/less";
            openWin.Click += delegate { try { Process.Start(new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 --cd ~") { UseShellExecute = true }); } catch { } };
            bRight.Children.Add(openWin);
            Grid.SetColumn(bRight, 1); bg.Children.Add(bRight);
            banner.Child = bg;
            sp.Children.Add(banner);

            // Active 15m Incident Drill Scorecard Strip (or Final Drill Result Banner)
            if (_drillActive && _drillIds.Count > 0)
            {
                Border dBox = new Border
                {
                    Background = Theme.BrushHex("#12152E"),
                    BorderBrush = Theme.Indigo,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 8, 12, 8),
                    Margin = new Thickness(0, 0, 0, 8)
                };
                Grid dg = new Grid();
                dg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                dg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                dg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                dg.Children.Add(new TextBlock
                {
                    Text = "⚡ 15m TIMED INCIDENT DRILL  ·  " + _drillPassed.Count + "/" + _drillIds.Count + " PASSED  ",
                    FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center
                });

                WrapPanel dPills = new WrapPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 8, 0) };
                for (int di = 0; di < _drillIds.Count; di++)
                {
                    string did = _drillIds[di];
                    PgChallenge dCh = grandAll.FirstOrDefault(x => x.Id == did);
                    bool dPass = _drillPassed.Contains(did);
                    bool dCur = (did == _selectedId);
                    string lbl = "#" + (di + 1) + " " + (dCh != null ? dCh.Code : did) + (dPass ? " ✓" : (dCur ? " ●" : ""));
                    Button db = Theme.ActionButton(lbl, dPass ? Theme.GreenBg : (dCur ? Theme.BlueBg : Theme.Card), dPass ? Theme.GreenBorder : (dCur ? Theme.Sky : Theme.Border), dPass ? Theme.GreenText : (dCur ? Theme.Sky : Theme.Muted), 9, 3, 10.2);
                    db.Margin = new Thickness(0, 0, 5, 0);
                    db.ToolTip = dCh != null ? (dCh.Title + " — click to jump") : did;
                    string capDid = did;
                    db.Click += delegate { SelectChallenge(capDid); refreshUi(); };
                    dPills.Children.Add(db);
                }
                Grid.SetColumn(dPills, 1); dg.Children.Add(dPills);

                Button finBtn = Theme.ActionButton("Submit Drill", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 9, 3, 10);
                finBtn.Click += delegate { FinishIncidentDrill(_drillPassed.Count == _drillIds.Count); refreshUi(); };
                Grid.SetColumn(finBtn, 2); dg.Children.Add(finBtn);

                dBox.Child = dg;
                sp.Children.Add(dBox);
            }
            else if (!string.IsNullOrEmpty(_drillSummary))
            {
                Border dsBox = new Border
                {
                    Background = Theme.BrushHex("#0B2018"),
                    BorderBrush = Theme.GreenBorder,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 8, 12, 8),
                    Margin = new Thickness(0, 0, 0, 8)
                };
                Grid dsg = new Grid();
                dsg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                dsg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                dsg.Children.Add(new TextBlock { Text = _drillSummary, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.GreenText, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
                Button dimDs = Theme.ActionButton("✕", Theme.Card, Theme.Border, Theme.Muted, 7, 2, 9.6);
                dimDs.Click += delegate { _drillSummary = ""; refreshUi(); };
                Grid.SetColumn(dimDs, 1); dsg.Children.Add(dimDs);
                dsBox.Child = dsg;
                sp.Children.Add(dsBox);
            }

            // Dynamic Section Filter Pills + Global 106-Lab Search & Mastery Filter Bar
            Grid filterRow = new Grid { Margin = new Thickness(0, 0, 0, 7) };
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            WrapPanel secBar = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            List<string[]> secDefs = new List<string[]>(curPack.Sections);
            secDefs.Add(new string[] { "all", "All" });
            for (int si = 0; si < secDefs.Count; si++)
            {
                string sk = secDefs[si][0];
                bool sAct = (!isSearchActive && _selectedSec == sk);
                int sTotal = all.Count(c => sk == "all" || c.Section == sk);
                int sDone = all.Count(c => (sk == "all" || c.Section == sk) && isLabDone(c.Id));
                bool sFull = (sTotal > 0 && sDone == sTotal);
                MediaBrush sBg = sAct ? Theme.BlueBg : (sFull ? Theme.GreenBg : Theme.Card);
                MediaBrush sBd = sAct ? Theme.Sky : (sFull ? Theme.GreenBorder : Theme.Border);
                MediaBrush sFg = sAct ? Theme.Sky : (sFull ? Theme.GreenText : (sDone > 0 ? Theme.Green : Theme.Muted));
                string cleanLbl = RegexStripCount(secDefs[si][1]);
                Button sbBtn = Theme.ActionButton(cleanLbl + " (" + sDone + "/" + sTotal + ")", sBg, sBd, sFg, 10, 4, 10.6);
                sbBtn.Margin = new Thickness(0, 0, 5, 4);
                sbBtn.Click += delegate
                {
                    _searchQuery = "";
                    _selectedSec = sk;
                    PgChallenge first = sk == "all" ? all[0] : all.FirstOrDefault(c => c.Section == sk);
                    if (first != null) _selectedId = first.Id;
                    _hintLevel = 0; _solOpen = false;
                    refreshUi();
                };
                secBar.Children.Add(sbBtn);
            }

            // Mastery Status Filter Pills (Pending / Re-do PEEK / SOLO)
            int pendCnt = all.Count(c => !isLabDone(c.Id));
            int peekCnt = all.Count(c => getMastery(c.Id) == "peeked");
            int soloCnt = all.Count(c => getMastery(c.Id) == "solo");
            string[][] mPills = new string[][] {
                new string[] { "pending", "Unsolved (" + pendCnt + ")" },
                new string[] { "peeked", "Re-do PEEK (" + peekCnt + ")" },
                new string[] { "solo", "SOLO (" + soloCnt + ")" }
            };
            for (int mi = 0; mi < mPills.Length; mi++)
            {
                string mk = mPills[mi][0];
                bool mAct = (!isSearchActive && _masteryFilter == mk);
                MediaBrush mBg = mAct ? (mk == "peeked" ? Theme.BrushHex("#1E1B4B") : (mk == "solo" ? Theme.GreenBg : Theme.WarnBg)) : Theme.PanelSoft;
                MediaBrush mBd = mAct ? (mk == "peeked" ? Theme.Indigo : (mk == "solo" ? Theme.GreenBorder : Theme.Warn)) : Theme.Border;
                MediaBrush mFg = mAct ? (mk == "peeked" ? Theme.Indigo : (mk == "solo" ? Theme.GreenText : Theme.Warn)) : Theme.Muted;
                Button mb = Theme.ActionButton(mPills[mi][1], mBg, mBd, mFg, 8, 4, 10);
                mb.Margin = new Thickness(0, 0, 5, 4);
                mb.ToolTip = "Filter current phase labs by mastery status (click again to clear)";
                string capMk = mk;
                mb.Click += delegate
                {
                    _searchQuery = "";
                    _masteryFilter = (_masteryFilter == capMk) ? "all" : capMk;
                    refreshUi();
                };
                secBar.Children.Add(mb);
            }
            filterRow.Children.Add(secBar);

            // Global Search across ALL 106 Labs (P1-P12)
            StackPanel searchBar = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 4) };
            TextBox searchBox = new TextBox
            {
                Text = _searchQuery ?? "",
                Width = 190,
                Background = Theme.PanelSoft,
                Foreground = Theme.Text,
                CaretBrush = Theme.Sky,
                BorderBrush = isSearchActive ? Theme.Sky : Theme.BorderStrong,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 4, 8, 4),
                FontSize = 11,
                ToolTip = "Search ALL 106 labs across P1-P12 (e.g. OOM, CIDR, OIDC, SCC, Vault) & press Enter"
            };
            Button goSearch = Theme.ActionButton(isSearchActive ? "Search (" + visible.Count + ")" : "Search 106", isSearchActive ? Theme.BlueBg : Theme.Card, isSearchActive ? Theme.Sky : Theme.Border, isSearchActive ? Theme.Sky : Theme.Text, 9, 4, 10.2);
            goSearch.Margin = new Thickness(4, 0, 0, 0);
            goSearch.Click += delegate { _searchQuery = (searchBox.Text ?? "").Trim(); refreshUi(); };
            searchBox.KeyDown += delegate(object s, KeyEventArgs ke)
            {
                if (ke.Key == Key.Enter) { _searchQuery = (searchBox.Text ?? "").Trim(); refreshUi(); ke.Handled = true; }
                else if (ke.Key == Key.Escape) { _searchQuery = ""; refreshUi(); ke.Handled = true; }
            };
            searchBar.Children.Add(searchBox);
            searchBar.Children.Add(goSearch);
            if (isSearchActive || _masteryFilter != "all")
            {
                Button clrSearch = Theme.ActionButton("×", Theme.Card, Theme.Border, Theme.Muted, 7, 4, 10.5);
                clrSearch.Margin = new Thickness(4, 0, 0, 0);
                clrSearch.ToolTip = "Clear search & mastery filter";
                clrSearch.Click += delegate { _searchQuery = ""; _masteryFilter = "all"; refreshUi(); };
                searchBar.Children.Add(clrSearch);
            }
            Grid.SetColumn(searchBar, 1);
            filterRow.Children.Add(searchBar);
            sp.Children.Add(filterRow);

            // Challenge Picker Tiles (synced with BOTH LabsDone & LabsMastery!)
            WrapPanel picker = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
            if (visible.Count == 0)
            {
                Border emptyB = Theme.SectionCard(new Thickness(12, 8, 12, 8), new Thickness(0, 0, 0, 4), Theme.Border);
                emptyB.Child = new TextBlock { Text = isSearchActive ? ("No labs matched '" + qTrim + "' across P1-P12. Click × to clear search.") : "No labs match this filter in " + curPack.ShortLabel + " — click the filter pill again to view all.", FontSize = 11.2, Foreground = Theme.Muted };
                picker.Children.Add(emptyB);
            }
            for (int i = 0; i < visible.Count; i++)
            {
                PgChallenge c = visible[i];
                bool act = (c.Id == cur.Id);
                bool cDone = isLabDone(c.Id);
                string mv = "";
                eng.State.LabsMastery.TryGetValue(c.Id, out mv);
                MediaBrush tileBg = act ? (cDone ? Theme.BrushHex("#0F2A22") : Theme.BrushHex("#10203A")) : (cDone ? Theme.GreenBg : Theme.Panel);
                MediaBrush tileBd = act ? (cDone ? Theme.Green : Theme.Sky) : (cDone ? Theme.GreenBorder : Theme.Border);
                Border tile = new Border
                {
                    Background = tileBg,
                    BorderBrush = tileBd,
                    BorderThickness = new Thickness(act ? 2 : 1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 6, 10, 6),
                    Margin = new Thickness(0, 0, 6, 5),
                    Cursor = Cursors.Hand,
                    Width = (_selectedSec == "all" || isSearchActive) ? 168 : 186
                };
                StackPanel ts = new StackPanel();
                Grid tr = new Grid();
                tr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                tr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                string phPrefix = "";
                if (isSearchActive && labToPhase.ContainsKey(c.Id)) phPrefix = "[" + labToPhase[c.Id] + "] ";
                tr.Children.Add(new TextBlock { Text = (cDone ? "✓ " : "") + phPrefix + c.Code, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = cDone ? Theme.GreenText : Theme.Sky });
                string badgeLbl = mv == "solo" ? "SOLO" : (mv == "hints" ? "HINTS" : (mv == "peeked" ? "PEEK" : (cDone ? "DONE" : c.EstMinutes + "m")));
                MediaBrush badgeFg = (mv == "solo" || (cDone && string.IsNullOrEmpty(mv))) ? Theme.GreenText : (mv == "hints" ? Theme.Warn : (mv == "peeked" ? Theme.Indigo : Theme.Muted));
                TextBlock mt = new TextBlock { Text = badgeLbl, FontSize = 9, FontWeight = FontWeights.Bold, Foreground = badgeFg };
                Grid.SetColumn(mt, 1); tr.Children.Add(mt);
                ts.Children.Add(tr);
                string stTitle = c.Title.Split('!')[0].Split('?')[0];
                if (stTitle.Length > 26) stTitle = stTitle.Substring(0, 26) + "...";
                ts.Children.Add(new TextBlock { Text = stTitle, FontSize = 10.6, FontWeight = FontWeights.SemiBold, Foreground = cDone ? Theme.GreenText : Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 2, 0, 0) });
                tile.Child = ts;
                string pickId = c.Id;
                tile.MouseLeftButtonUp += delegate
                {
                    if (isSearchActive && labToPhase.ContainsKey(pickId))
                    {
                        _selectedPhase = labToPhase[pickId];
                        _selectedSec = "all";
                    }
                    _selectedId = pickId;
                    _hintLevel = 0; _solOpen = false;
                    if (_blindMode) StartBlindTimer(c.EstMinutes);
                    refreshUi();
                };
                picker.Children.Add(tile);
            }
            sp.Children.Add(picker);

            // Split Workspace with Draggable Vertical GridSplitter
            Grid split = new Grid();
            ColumnDefinition cLeft = new ColumnDefinition { Width = _consoleFull ? new GridLength(0) : new GridLength(_leftSplitStar, GridUnitType.Star), MinWidth = _consoleFull ? 0 : 280 };
            ColumnDefinition cMid = new ColumnDefinition { Width = _consoleFull ? new GridLength(0) : new GridLength(10) };
            ColumnDefinition cRight = new ColumnDefinition { Width = new GridLength(_consoleFull ? 1.0 : _rightSplitStar, GridUnitType.Star), MinWidth = 360 };
            split.ColumnDefinitions.Add(cLeft);
            split.ColumnDefinitions.Add(cMid);
            split.ColumnDefinitions.Add(cRight);

            if (!_consoleFull)
            {
                GridSplitter vSplit = new GridSplitter
                {
                    Width = 6,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    Background = Theme.BrushHex("#1E293B"),
                    Cursor = Cursors.SizeWE,
                    ShowsPreview = false,
                    ToolTip = "Drag left/right to resize Ticket & Terminal panes"
                };
                vSplit.DragCompleted += delegate
                {
                    if (cLeft.ActualWidth > 100 && cRight.ActualWidth > 100)
                    {
                        _leftSplitStar = cLeft.ActualWidth;
                        _rightSplitStar = cRight.ActualWidth;
                    }
                };
                Grid.SetColumn(vSplit, 1);
                split.Children.Add(vSplit);
            }

            // LEFT COLUMN: Ticket, Mission, Auto-Grader, Hints, Solution
            if (!_consoleFull)
            {
                bool curDone = isLabDone(cur.Id);
                string curMv = "";
                eng.State.LabsMastery.TryGetValue(cur.Id, out curMv);
                Border ticketCard = new Border { Background = curDone ? Theme.BrushHex("#0C1C18") : Theme.Panel, BorderBrush = curDone ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13, 11, 13, 11) };
                StackPanel tc = new StackPanel();
                Grid hdrRow = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                hdrRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                hdrRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                WrapPanel metaRow = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                MediaBrush sevFg = cur.TicketSeverity.Contains("OPS") ? Theme.Green : (cur.TicketSeverity.Contains("FINOPS") || cur.TicketSeverity.Contains("SETUP") ? Theme.Sky : Theme.Danger);
                Border sevB = new Border { Background = Theme.PanelSoft, BorderBrush = sevFg, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(7, 2, 7, 2), Margin = new Thickness(0, 0, 7, 2) };
                sevB.Child = new TextBlock { Text = cur.TicketSeverity, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = sevFg };
                metaRow.Children.Add(sevB);
                metaRow.Children.Add(new TextBlock { Text = cur.Code + "  ·  " + cur.Difficulty + "  ·  " + cur.EstMinutes + " min", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center });
                if (curDone)
                {
                    Border donePill = new Border { Background = Theme.GreenBg, BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(999), Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(7, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                    string dTxt = !string.IsNullOrEmpty(curMv) ? ("COMPLETED · " + curMv.ToUpperInvariant()) : "COMPLETED";
                    donePill.Child = new TextBlock { Text = "✓ " + dTxt, FontSize = 9.2, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText };
                    metaRow.Children.Add(donePill);
                }
                hdrRow.Children.Add(metaRow);

                // Right Header Actions: Notes ↗ + Prev / Next Lab + Manual Mark Done
                WrapPanel hdrRight = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                if (onOpenNote != null)
                {
                    string noteRel = ResolveNoteForTopic(eng, cur.Topic);
                    Button noteBtn = Theme.ActionButton("Notes ↗", Theme.Card, Theme.BorderStrong, Theme.BlueText, 8, 3, 10);
                    noteBtn.Margin = new Thickness(0, 0, 5, 0);
                    noteBtn.ToolTip = "Open matching SRE field manual in app: " + noteRel;
                    string capNote = noteRel;
                    noteBtn.Click += delegate { onOpenNote(capNote); };
                    hdrRight.Children.Add(noteBtn);
                }
                List<PgChallenge> navList = visible.Count > 0 ? visible : all;
                int curPos = navList.FindIndex(x => x.Id == cur.Id);
                Button prevLabBtn = Theme.ActionButton("←", Theme.Card, Theme.Border, curPos > 0 ? Theme.Text : Theme.Subtle, 7, 3, 10.5);
                prevLabBtn.IsEnabled = curPos > 0;
                prevLabBtn.Opacity = curPos > 0 ? 1.0 : 0.4;
                prevLabBtn.Margin = new Thickness(0, 0, 3, 0);
                prevLabBtn.ToolTip = "Previous lab";
                prevLabBtn.Click += delegate
                {
                    if (curPos > 0)
                    {
                        PgChallenge targetLab = navList[curPos - 1];
                        if (labToPhase.ContainsKey(targetLab.Id)) _selectedPhase = labToPhase[targetLab.Id];
                        _selectedId = targetLab.Id;
                        _hintLevel = 0; _solOpen = false;
                        if (_blindMode) StartBlindTimer(targetLab.EstMinutes);
                        refreshUi();
                    }
                };
                hdrRight.Children.Add(prevLabBtn);

                Button nextLabBtn = Theme.ActionButton("→", Theme.Card, Theme.Border, (curPos >= 0 && curPos < navList.Count - 1) ? Theme.Text : Theme.Subtle, 7, 3, 10.5);
                nextLabBtn.IsEnabled = (curPos >= 0 && curPos < navList.Count - 1);
                nextLabBtn.Opacity = nextLabBtn.IsEnabled ? 1.0 : 0.4;
                nextLabBtn.Margin = new Thickness(0, 0, 8, 0);
                nextLabBtn.ToolTip = "Next lab";
                nextLabBtn.Click += delegate
                {
                    if (curPos >= 0 && curPos < navList.Count - 1)
                    {
                        PgChallenge targetLab = navList[curPos + 1];
                        if (labToPhase.ContainsKey(targetLab.Id)) _selectedPhase = labToPhase[targetLab.Id];
                        _selectedId = targetLab.Id;
                        _hintLevel = 0; _solOpen = false;
                        if (_blindMode) StartBlindTimer(targetLab.EstMinutes);
                        refreshUi();
                    }
                };
                hdrRight.Children.Add(nextLabBtn);

                CheckBox doneCb = new CheckBox
                {
                    Content = curDone ? " Completed" : " Mark Done",
                    IsChecked = curDone,
                    Foreground = curDone ? Theme.GreenText : Theme.Muted,
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center,
                    Cursor = Cursors.Hand,
                    ToolTip = "Toggle completion manually (synced with Classic checklist & Pace monitor)"
                };
                PgChallenge curCap = cur;
                doneCb.Click += delegate
                {
                    bool target = (doneCb.IsChecked == true);
                    if (!Theme.ConfirmToggle(curCap.Code + " · " + curCap.Title, target))
                    {
                        doneCb.IsChecked = !target;
                        return;
                    }
                    eng.State.LabsDone[curCap.Id] = target;
                    if (!target && eng.State.LabsMastery.ContainsKey(curCap.Id))
                        eng.State.LabsMastery.Remove(curCap.Id);
                    eng.SaveState();
                    refreshUi();
                };
                hdrRight.Children.Add(doneCb);
                Grid.SetColumn(hdrRight, 1);
                hdrRow.Children.Add(hdrRight);
                tc.Children.Add(hdrRow);
                tc.Children.Add(new TextBlock { Text = cur.Title, FontSize = 14.5, FontWeight = FontWeights.Bold, Foreground = curDone ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 7) });

                Border scBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Sky, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 7, 10, 7), Margin = new Thickness(0, 0, 0, 7) };
                StackPanel scs = new StackPanel();
                Grid scHdr = new Grid { Margin = new Thickness(0, 0, 0, 3) };
                scHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                scHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                scHdr.Children.Add(new TextBlock { Text = "INCIDENT TICKET", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center });
                WrapPanel scBtns = new WrapPanel();
                string aiIncPrompt = "Act as a 5-YOE Senior DevOps/SRE mentor. Help me reason through this incident (NO direct copy-paste spoil — guide with architecture, exact Linux/cloud diagnostic flags, root-cause checklist & prevention): " + cur.Code + " - " + cur.Title + ". Scenario: " + cur.Scenario;
                Button scAi = MakeCopyButton(aiIncPrompt, "AI Prompt");
                scAi.Margin = new Thickness(0, 0, 4, 0);
                scBtns.Children.Add(scAi);
                Button scCopy = MakeCopyButton(cur.Scenario, "Copy");
                scBtns.Children.Add(scCopy);
                Grid.SetColumn(scBtns, 1); scHdr.Children.Add(scBtns);
                scs.Children.Add(scHdr);
                scs.Children.Add(MakeSelectableText(cur.Scenario, Theme.Text, 11.4, "Segoe UI", false));
                scBox.Child = scs;
                tc.Children.Add(scBox);

                Border msBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Indigo, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 7, 10, 7), Margin = new Thickness(0, 0, 0, 7) };
                StackPanel mss = new StackPanel();
                StringBuilder missionText = new StringBuilder();
                for (int mi = 0; mi < cur.Mission.Count; mi++)
                {
                    if (mi > 0) missionText.Append("\n");
                    missionText.Append("• " + cur.Mission[mi]);
                }
                Grid msHdr = new Grid { Margin = new Thickness(0, 0, 0, 3) };
                msHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                msHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                msHdr.Children.Add(new TextBlock { Text = "YOUR MISSION (STEP-BY-STEP SPEC)", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center });
                WrapPanel msBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                bool needsSetup = NeedsLabSetup(cur);
                bool setupDone = _setupDoneIds.Contains(cur.Id);
                if (needsSetup)
                {
                    Button msSetupBtn = Theme.ActionButton(setupDone ? "✓ Setup Ready" : "⚡ Step 0: Run Setup", setupDone ? Theme.GreenBg : Theme.BrushHex("#2B210B"), setupDone ? Theme.GreenBorder : Theme.Warn, setupDone ? Theme.GreenText : Theme.Warn, 7, 2, 9.4);
                    msSetupBtn.Margin = new Thickness(0, 0, 5, 0);
                    msSetupBtn.ToolTip = "Prepares the required folders / broken incident files in WSL2 before you begin";
                    msSetupBtn.Click += delegate { _setupDoneIds.Add(curCap.Id); InjectAndRun(curCap.SetupCmd, true); refreshUi(); };
                    msBtns.Children.Add(msSetupBtn);
                }
                Button msCopy = MakeCopyButton(string.Join("\n", cur.Mission.ToArray()), "Copy");
                msBtns.Children.Add(msCopy);
                Grid.SetColumn(msBtns, 1); msHdr.Children.Add(msBtns);
                mss.Children.Add(msHdr);
                mss.Children.Add(MakeSelectableText(missionText.ToString(), Theme.Text, 11.1, "Segoe UI", false));
                msBox.Child = mss;
                tc.Children.Add(msBox);

                // Guided Mode Commands & Flags Toolbox (No spoiler — does NOT mark PEEK! Hidden in Exam/Blind Mode)
                if (!_blindMode && cur.FlagBreakdown != null && cur.FlagBreakdown.Count > 0)
                {
                    Expander tbExp = new Expander
                    {
                        Header = "Commands & Flags Toolbox (" + cur.FlagBreakdown.Count + " tools · Guided Reference — zero penalty)",
                        IsExpanded = _toolboxOpen,
                        Foreground = Theme.Sky,
                        FontSize = 10.2,
                        FontWeight = FontWeights.SemiBold,
                        Background = Theme.BrushHex("#07101E"),
                        BorderBrush = Theme.BorderStrong,
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(8, 5, 8, 6),
                        Margin = new Thickness(0, 0, 0, 7)
                    };
                    tbExp.Expanded += delegate { _toolboxOpen = true; };
                    tbExp.Collapsed += delegate { _toolboxOpen = false; };
                    StackPanel tbSp = new StackPanel { Margin = new Thickness(0, 5, 0, 0) };
                    for (int fi = 0; fi < cur.FlagBreakdown.Count; fi++)
                    {
                        Border fr = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 3, 6, 3), Margin = new Thickness(0, 0, 0, 3) };
                        Grid fg = new Grid();
                        fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(168) });
                        fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        TextBox ftok = MakeSelectableText(cur.FlagBreakdown[fi].Token, Theme.Sky, 9.8, "Consolas", false);
                        ftok.Margin = new Thickness(0, 0, 6, 0);
                        TextBox fdsc = MakeSelectableText(cur.FlagBreakdown[fi].Desc, Theme.BrushHex("#CBD5E1"), 10.2, "Segoe UI", false);
                        Grid.SetColumn(ftok, 0); Grid.SetColumn(fdsc, 1);
                        fg.Children.Add(ftok); fg.Children.Add(fdsc);
                        fr.Child = fg;
                        tbSp.Children.Add(fr);
                    }
                    tbExp.Content = tbSp;
                    tc.Children.Add(tbExp);
                }

                // Live Auto-Grader Checks
                Border ckBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 7, 10, 7), Margin = new Thickness(0, 0, 0, 7) };
                StackPanel cksPanel = new StackPanel();
                Grid ckHdr = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                ckHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ckHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                ckHdr.Children.Add(new TextBlock { Text = "LIVE WSL2 AUTO-GRADER", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center });
                Button verifyBtn = Theme.ActionButton(_isGrading ? "Grading..." : "Verify My Fix", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 10.8);
                verifyBtn.IsEnabled = !_isGrading;
                verifyBtn.Click += delegate
                {
                    if (_isGrading) return;
                    _isGrading = true;
                    refreshUi();
                    PgChallenge chCap = cur;
                    Task.Run(delegate
                    {
                        List<bool> results = new List<bool>();
                        int passed = 0;
                        StringBuilder vlog = new StringBuilder();
                        vlog.AppendLine("\n=== AUTO-GRADER: " + chCap.Code + " ===");
                        for (int ci = 0; ci < chCap.Checks.Count; ci++)
                        {
                            WslExecResult cr = RunWslCommand(chCap.Checks[ci].Cmd, 15000);
                            bool ok = (cr.ExitCode == 0);
                            results.Add(ok);
                            if (ok) passed++;
                            vlog.AppendLine((ok ? "[PASS] " : "[FAIL] ") + chCap.Checks[ci].Label);
                        }
                        disp.BeginInvoke(new Action(delegate
                        {
                            _checkResults[chCap.Id] = results;
                            _lastStatus[chCap.Id] = "GRADED " + passed + "/" + chCap.Checks.Count + (passed == chCap.Checks.Count ? " · PASS" : "");
                            if (passed == chCap.Checks.Count && chCap.Checks.Count > 0)
                            {
                                string rank = _solOpen ? "peeked" : (_hintLevel > 0 ? "hints" : "solo");
                                string prev;
                                if (!eng.State.LabsMastery.TryGetValue(chCap.Id, out prev) || string.IsNullOrEmpty(prev) || MasteryRank(rank) > MasteryRank(prev))
                                    eng.State.LabsMastery[chCap.Id] = rank;
                                eng.State.LabsDone[chCap.Id] = true;
                                eng.SaveState();
                                if (_drillActive && _drillIds.Contains(chCap.Id))
                                {
                                    _drillPassed.Add(chCap.Id);
                                    if (_drillPassed.Count >= _drillIds.Count)
                                    {
                                        FinishIncidentDrill(true);
                                    }
                                    else
                                    {
                                        string nextPending = _drillIds.FirstOrDefault(x => !_drillPassed.Contains(x));
                                        if (!string.IsNullOrEmpty(nextPending)) SelectChallenge(nextPending);
                                    }
                                }
                            }
                            _isGrading = false;
                            refreshUi();
                        }));
                    });
                };
                Grid.SetColumn(verifyBtn, 1); ckHdr.Children.Add(verifyBtn);
                cksPanel.Children.Add(ckHdr);

                List<bool> curRes;
                _checkResults.TryGetValue(cur.Id, out curRes);
                for (int ci = 0; ci < cur.Checks.Count; ci++)
                {
                    bool hasR = (curRes != null && ci < curRes.Count);
                    bool ok = hasR && curRes[ci];
                    Border crow = new Border
                    {
                        Background = hasR ? (ok ? Theme.GreenBg : Theme.BrushHex("#2A1215")) : Theme.PanelSoft,
                        BorderBrush = hasR ? (ok ? Theme.GreenBorder : Theme.Danger) : Theme.Border,
                        BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5),
                        Padding = new Thickness(7, 4, 7, 4), Margin = new Thickness(0, 0, 0, 3)
                    };
                    StackPanel cSp = new StackPanel();
                    cSp.Children.Add(MakeSelectableText((hasR ? (ok ? "PASS  " : "FAIL  ") : "WAIT  ") + cur.Checks[ci].Label, hasR ? (ok ? Theme.GreenText : Theme.Danger) : Theme.Text, 10.8, "Segoe UI", true));
                    if (hasR && !ok && !_blindMode)
                    {
                        TextBox diagTb = MakeSelectableText(FormatFailDiagnostic(cur.Checks[ci].Cmd), Theme.BrushHex("#FCA5A5"), 9.5, "Consolas", false);
                        diagTb.Margin = new Thickness(34, 2, 0, 0);
                        cSp.Children.Add(diagTb);
                    }
                    crow.Child = cSp;
                    cksPanel.Children.Add(crow);
                }
                ckBox.Child = cksPanel;
                tc.Children.Add(ckBox);

                // Progressive Clues + Solution Bar
                WrapPanel helpBar = new WrapPanel { Margin = new Thickness(0, 1, 0, 5) };
                string nextClueLbl = _hintLevel == 0 ? "Clue 1/3 · Strategy" : (_hintLevel == 1 ? "Clue 2/3 · Skeleton" : (_hintLevel == 2 ? "Clue 3/3 · Walkthrough" : "All 3 Clues Shown"));
                Button hintBtn = Theme.ActionButton(nextClueLbl, Theme.Card, Theme.Warn, Theme.Warn, 9, 4, 10.4);
                hintBtn.IsEnabled = (!_blindMode && _hintLevel < cur.Hints.Count);
                hintBtn.Margin = new Thickness(0, 0, 5, 3);
                hintBtn.Click += delegate { if (_hintLevel < cur.Hints.Count) { _hintLevel++; refreshUi(); } };
                helpBar.Children.Add(hintBtn);
                Button solBtn = Theme.ActionButton(_solOpen ? "Hide Solution" : "Reveal Solution", Theme.Card, Theme.Indigo, Theme.Indigo, 9, 4, 10.4);
                solBtn.IsEnabled = !_blindMode;
                solBtn.Click += delegate { _solOpen = !_solOpen; refreshUi(); };
                helpBar.Children.Add(solBtn);
                tc.Children.Add(helpBar);

                if (_blindMode)
                    tc.Children.Add(new TextBlock { Text = "Exam / Blind Mode active — toolbox, clues, solution & brief locked.", FontSize = 10.8, Foreground = Theme.Warn });
                else
                {
                    string[] clueHeaders = new string[] { "CLUE 1/3 · STRATEGY & EXACT TARGETS", "CLUE 2/3 · COMMAND SKELETON (FILL IN THE BLANKS)", "CLUE 3/3 · COMPLETE VERIFIED WALKTHROUGH" };
                    MediaBrush[] clueBorders = new MediaBrush[] { Theme.Sky, Theme.Warn, Theme.GreenBorder };
                    MediaBrush[] clueBgs = new MediaBrush[] { Theme.BrushHex("#08192A"), Theme.BrushArgb(255, 38, 30, 12), Theme.BrushHex("#092118") };
                    MediaBrush[] clueFgs = new MediaBrush[] { Theme.Sky, Theme.Warn, Theme.GreenText };
                    for (int hi = 0; hi < _hintLevel && hi < cur.Hints.Count; hi++)
                    {
                        int cIdx = Math.Min(hi, 2);
                        Border hb = new Border { Background = clueBgs[cIdx], BorderBrush = clueBorders[cIdx], BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 0, 0, 5) };
                        StackPanel hsp = new StackPanel();
                        Grid hHdr = new Grid { Margin = new Thickness(0, 0, 0, 3) };
                        hHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        hHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        hHdr.Children.Add(new TextBlock { Text = clueHeaders[cIdx], FontSize = 9.0, FontWeight = FontWeights.Bold, Foreground = clueFgs[cIdx], VerticalAlignment = VerticalAlignment.Center });
                        if (hi >= 1)
                        {
                            Button hCp = MakeCopyButton(cur.Hints[hi], "Copy");
                            Grid.SetColumn(hCp, 1); hHdr.Children.Add(hCp);
                        }
                        hsp.Children.Add(hHdr);
                        hsp.Children.Add(MakeSelectableText(cur.Hints[hi], Theme.BrushHex("#E2E8F0"), hi >= 1 ? 10.2 : 10.6, hi >= 1 ? "Consolas" : "Segoe UI", false));
                        hb.Child = hsp;
                        tc.Children.Add(hb);
                    }
                    if (_solOpen)
                    {
                        Border sb = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Indigo, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(9, 7, 9, 7), Margin = new Thickness(0, 3, 0, 0) };
                        StackPanel ssp = new StackPanel();
                        Grid sh = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                        sh.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        sh.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        sh.Children.Add(new TextBlock { Text = "REFERENCE SOLUTION", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center });
                        WrapPanel swp = new WrapPanel();
                        Button cpBtn = Theme.ActionButton("Copy", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 3, 10);
                        cpBtn.Margin = new Thickness(0, 0, 4, 0);
                        cpBtn.Click += delegate { try { Clipboard.SetText(cur.SolutionCmd); cpBtn.Content = "Copied!"; } catch { } };
                        swp.Children.Add(cpBtn);
                        Button typeSolBtn = Theme.ActionButton("Run Live", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 8, 3, 10);
                        typeSolBtn.Click += delegate { InjectAndRun(cur.SolutionCmd, true); };
                        swp.Children.Add(typeSolBtn);
                        Grid.SetColumn(swp, 1); sh.Children.Add(swp);
                        ssp.Children.Add(sh);

                        ssp.Children.Add(new TextBox { Text = cur.SolutionCmd, IsReadOnly = true, Background = Theme.BrushHex("#04070F"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(7, 5, 7, 5), Foreground = Theme.Text, FontFamily = new FontFamily("Consolas"), FontSize = 10.6, TextWrapping = TextWrapping.Wrap });
                        for (int fi = 0; fi < cur.FlagBreakdown.Count; fi++)
                        {
                            Border fr = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 3, 6, 3), Margin = new Thickness(0, 3, 0, 0) };
                            Grid fg = new Grid();
                            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
                            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                            TextBox ftok = MakeSelectableText(cur.FlagBreakdown[fi].Token, Theme.Sky, 10, "Consolas", false);
                            ftok.Margin = new Thickness(0, 0, 6, 0);
                            TextBox fdsc = MakeSelectableText(cur.FlagBreakdown[fi].Desc, Theme.Text, 10.4, "Segoe UI", false);
                            Grid.SetColumn(ftok, 0); Grid.SetColumn(fdsc, 1);
                            fg.Children.Add(ftok); fg.Children.Add(fdsc);
                            fr.Child = fg;
                            ssp.Children.Add(fr);
                        }
                        sb.Child = ssp;
                        tc.Children.Add(sb);
                    }
                }

                ticketCard.Child = tc;
                Grid.SetColumn(ticketCard, 0);
                split.Children.Add(ticketCard);
            }

            // RIGHT COLUMN: SINGLE DIRECT-TYPING PERSISTENT LIVE WSL2 CONSOLE + CONCEPT BRIEF
            StackPanel right = new StackPanel();
            Border termCard = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 9) };
            StackPanel tcs = new StackPanel();

            Grid termHdr = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            termHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            termHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            string lastSt = _lastStatus.ContainsKey(cur.Id) ? ("  ·  " + _lastStatus[cur.Id]) : "";
            string statusLbl = (XtermTerminalHost.IsXtermActive ? "WSL2 xterm.js · " + _termStatusLabel : "NATIVE WSL2 PTY · Ubuntu-24.04") + lastSt;
            TextBlock stTb = new TextBlock { Text = statusLbl, FontSize = 10.3, FontWeight = FontWeights.Bold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center };
            _activeStatusTb = stTb;
            termHdr.Children.Add(stTb);

            WrapPanel tBtns = new WrapPanel();
            bool tNeedsSetup = NeedsLabSetup(cur) && !_setupDoneIds.Contains(cur.Id);
            Button setupBtn = Theme.ActionButton(tNeedsSetup ? "⚡ Setup" : "Setup", tNeedsSetup ? Theme.BrushHex("#2B210B") : Theme.BlueBg, tNeedsSetup ? Theme.Warn : Theme.BlueBorder, tNeedsSetup ? Theme.Warn : Theme.BlueText, 8, 3, 10.2);
            setupBtn.Margin = new Thickness(0, 0, 4, 0);
            setupBtn.ToolTip = "Run lab setup script in WSL2 to create required directories / inject broken state";
            PgChallenge curSetupCap = cur;
            setupBtn.Click += delegate { _setupDoneIds.Add(curSetupCap.Id); InjectAndRun(curSetupCap.SetupCmd, true); refreshUi(); };
            tBtns.Children.Add(setupBtn);

            Button starterBtn = Theme.ActionButton("Starter", Theme.Card, Theme.Border, Theme.Sky, 8, 3, 10.2);
            starterBtn.Margin = new Thickness(0, 0, 4, 0);
            starterBtn.ToolTip = "Types starter command onto your real bash prompt (press Enter to run)";
            starterBtn.Click += delegate
            {
                string st = (cur.StarterCmd ?? "").Replace("\n", " ; ");
                if (XtermTerminalHost.IsXtermActive) XtermTerminalHost.SendCommand(st, false);
                else WslConhostSession.SendTextAsync(st, false, disp);
            };
            tBtns.Children.Add(starterBtn);

            Button pasteBtn = Theme.ActionButton("Paste", Theme.Card, Theme.Sky, Theme.Sky, 8, 3, 10.2);
            pasteBtn.Margin = new Thickness(0, 0, 4, 0);
            pasteBtn.ToolTip = "Paste clipboard text right into the live bash prompt (or Ctrl+V / Right-click)";
            pasteBtn.Click += delegate { PasteClipboardToConhost(); };
            tBtns.Children.Add(pasteBtn);

            if (!XtermTerminalHost.IsXtermActive)
            {
                bool qeOn = WslConhostSession.QuickEditEnabled;
                Button selBtn = Theme.ActionButton(qeOn ? "Select: ON" : "Select", qeOn ? Theme.BrushArgb(255, 45, 36, 15) : Theme.Card, qeOn ? Theme.Warn : Theme.Border, qeOn ? Theme.Warn : Theme.Muted, 8, 3, 10.2);
                selBtn.Margin = new Thickness(0, 0, 4, 0);
                selBtn.ToolTip = "OFF by default so clicking NEVER freezes WSL2 output! Toggle ON only when dragging mouse to copy output.";
                selBtn.Click += delegate { WslConhostSession.SetQuickEdit(!WslConhostSession.QuickEditEnabled); refreshUi(); };
                tBtns.Children.Add(selBtn);
            }

            Button resetBtn = Theme.ActionButton("Reset Lab", Theme.Card, Theme.Danger, Theme.Danger, 8, 3, 10.2);
            resetBtn.Margin = new Thickness(0, 0, 4, 0);
            resetBtn.Click += delegate { InjectAndRun(cur.ResetCmd, true); };
            tBtns.Children.Add(resetBtn);

            Button clrBtn = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 8, 3, 10.2);
            clrBtn.Margin = new Thickness(0, 0, 4, 0);
            clrBtn.ToolTip = "Send Ctrl+L (clears screen, keeps cwd/env alive)";
            clrBtn.Click += delegate { if (XtermTerminalHost.IsXtermActive) XtermTerminalHost.SendCtrlL(); else WslConhostSession.SendCtrlL(disp); };
            tBtns.Children.Add(clrBtn);

            Button ctrlCBtn = Theme.ActionButton("Ctrl+C", Theme.Card, Theme.Warn, Theme.Warn, 8, 3, 10.2);
            ctrlCBtn.Margin = new Thickness(0, 0, 4, 0);
            ctrlCBtn.ToolTip = "Send real SIGINT (0x03) without killing bash";
            ctrlCBtn.Click += delegate { if (XtermTerminalHost.IsXtermActive) XtermTerminalHost.SendCtrlC(); else WslConhostSession.SendCtrlC(disp); };
            tBtns.Children.Add(ctrlCBtn);

            Button rstShellBtn = Theme.ActionButton("Restart", Theme.Card, Theme.Border, Theme.Muted, 8, 3, 10.2);
            rstShellBtn.Margin = new Thickness(0, 0, 4, 0);
            rstShellBtn.ToolTip = "Restart fresh WSL2 bash PTY session";
            rstShellBtn.Click += delegate
            {
                if (XtermTerminalHost.IsXtermActive) XtermTerminalHost.Restart();
                else
                {
                    int rw = _activeHost != null ? _activeHost.PixelWidth : 640;
                    int rh = _activeHost != null ? _activeHost.PixelHeight : 380;
                    WslConhostSession.RestartAsync(rw, rh, disp);
                }
            };
            tBtns.Children.Add(rstShellBtn);

            Button fullConBtn = Theme.ActionButton(_consoleFull ? "Split" : "Full", _consoleFull ? Theme.BlueBg : Theme.Card, _consoleFull ? Theme.Sky : Theme.Border, _consoleFull ? Theme.Sky : Theme.Text, 8, 3, 10.2);
            fullConBtn.Click += delegate { _consoleFull = !_consoleFull; refreshUi(); };
            tBtns.Children.Add(fullConBtn);
            Grid.SetColumn(tBtns, 1); termHdr.Children.Add(tBtns);
            tcs.Children.Add(termHdr);

            // VS CODE-GRADE OFFLINE XTERM.JS + CONPTY (with graceful conhost fallback if vendor/ missing!)
            double effTermH = _consoleFull ? Math.Max(_termOutHeight, 520) : (isMaximized ? Math.Max(_termOutHeight, 460) : _termOutHeight);
            Border termBorder = new Border { Background = Theme.BrushHex("#04070F"), BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(XtermTerminalHost.IsXtermActive ? 8 : 2), Padding = new Thickness(2), Margin = new Thickness(0, 0, 0, 2) };
            UIElement termEl = XtermTerminalHost.GetOrCreateElement(eng.RepoRoot, disp, effTermH);
            if (!XtermTerminalHost.IsXtermActive && termEl is WslConhostHost) _activeHost = (WslConhostHost)termEl;
            termBorder.Child = termEl;
            tcs.Children.Add(termBorder);

            Thumb hGrip = new Thumb
            {
                Height = 6,
                Cursor = Cursors.SizeNS,
                Background = Theme.BrushHex("#1E293B"),
                Margin = new Thickness(6, 0, 6, 4),
                ToolTip = "Drag up/down to resize live WSL2 terminal height"
            };
            hGrip.DragDelta += delegate(object s, DragDeltaEventArgs e)
            {
                double nextH = _termOutHeight + e.VerticalChange;
                if (nextH < 200) nextH = 200;
                if (nextH > 780) nextH = 780;
                _termOutHeight = nextH;
                if (XtermTerminalHost.IsXtermActive) XtermTerminalHost.SetHeight(nextH);
                else if (_activeHost != null) _activeHost.Height = nextH;
            };
            tcs.Children.Add(hGrip);

            tcs.Children.Add(new TextBlock
            {
                Text = XtermTerminalHost.IsXtermActive
                    ? "VS Code-grade xterm.js + ConPTY (WSL2) · Tab, Ctrl+A/E/W/U/K/R/D/Z, smart Ctrl+C (copy/SIGINT), Ctrl+V, Right-click paste, vim/htop/less/sudo & truecolor work natively!"
                    : "Real WSL2 bash PTY · Tab, Ctrl+A/E/W/U/K/R/D/Z, Ctrl+C (SIGINT), Ctrl+L, vim/htop/less/sudo & colors work natively! · Click 'Select' only when drag-copying; use 'Paste' or Shift+Insert.",
                FontSize = 10,
                Foreground = Theme.Muted,
                TextWrapping = TextWrapping.Wrap
            });

            termCard.Child = tcs;
            right.Children.Add(termCard);

            // Enterprise Concept Brief
            if (!_blindMode)
            {
                Border cCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 10, 12, 10) };
                StackPanel cs = new StackPanel();
                cs.Children.Add(new TextBlock { Text = "ENTERPRISE CONCEPT BRIEF", FontSize = 9.8, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 5) });
                WrapPanel ctRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
                string[][] cTabs = new string[][] {
                    new string[] { "architecture", "Architecture" },
                    new string[] { "underTheHood", "Under the Hood" },
                    new string[] { "multiCloud", "Multi-Cloud" },
                    new string[] { "secCostTraps", "Security & Cost" },
                    new string[] { "interviewPitch", "60s Interview" }
                };
                for (int ti = 0; ti < cTabs.Length; ti++)
                {
                    string tv = cTabs[ti][0];
                    bool act = (_conceptTab == tv);
                    Button tb = Theme.ActionButton(cTabs[ti][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 8, 3, 10.2);
                    tb.Margin = new Thickness(0, 0, 4, 3);
                    tb.Click += delegate { _conceptTab = tv; refreshUi(); };
                    ctRow.Children.Add(tb);
                }
                cs.Children.Add(ctRow);

                string body = cur.Concept.Architecture;
                if (_conceptTab == "underTheHood") body = cur.Concept.UnderTheHood;
                else if (_conceptTab == "multiCloud") body = cur.Concept.MultiCloud;
                else if (_conceptTab == "secCostTraps") body = cur.Concept.SecCostTraps;
                else if (_conceptTab == "interviewPitch") body = cur.Concept.InterviewPitch;

                Border cbBorder = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(9, 7, 9, 7) };
                cbBorder.Child = MakeSelectableText(body, _conceptTab == "architecture" ? Theme.Sky : Theme.Text, _conceptTab == "architecture" ? 10.8 : 11.4, _conceptTab == "architecture" ? "Consolas" : "Segoe UI", false);
                cs.Children.Add(cbBorder);
                cCard.Child = cs;
                right.Children.Add(cCard);
            }

            Grid.SetColumn(right, 2);
            split.Children.Add(right);
            sp.Children.Add(split);
            return sp;
        }
    }
}
