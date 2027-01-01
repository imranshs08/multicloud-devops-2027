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

        // Direct-typing persistent live WSL2 terminal state
        private static WslLiveShell _shell = null;
        private static StringBuilder _termBuffer = new StringBuilder();
        private static int _promptEnd = 0;
        private static bool _suppressEdit = false;
        private static List<string> _cmdHistory = new List<string>();
        private static int _histIdx = -1;
        private static TextBox _activeTermBox = null;
        private static TextBlock _activeStatusTb = null;
        private static Dispatcher _uiDisp = null;

        public static void SelectChallenge(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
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

        private static string PromptText()
        {
            string cwd = (_shell != null && !string.IsNullOrEmpty(_shell.Cwd)) ? _shell.Cwd : "~";
            return "imran_pc@Imran-PC:" + cwd + "$ ";
        }

        private static void EnsureShell(Dispatcher disp)
        {
            _uiDisp = disp;
            if (_shell != null) return;
            _shell = new WslLiveShell();
            _termBuffer.Clear();
            _termBuffer.AppendLine("Live WSL2 Ubuntu-24.04 shell connected. Type commands directly below and press Enter!");
            _termBuffer.AppendLine("Shortcuts: Enter = Run | Up/Down = History | Ctrl+C = Stop/Reset | Ctrl+L = Clear");
            _termBuffer.AppendLine("(Full-screen TUIs like vim/htop/less need 'Open WSL2 Window'.)");
            _termBuffer.AppendLine();
            _termBuffer.Append(PromptText());
            _promptEnd = _termBuffer.Length;

            _shell.OnOutput += delegate(string chunk)
            {
                if (_uiDisp == null) return;
                _uiDisp.BeginInvoke(new Action(delegate
                {
                    _termBuffer.Append(chunk);
                    if (_termBuffer.Length > 60000)
                        _termBuffer.Remove(0, _termBuffer.Length - 45000);
                    SyncTermBox(false);
                }));
            };
            _shell.OnPromptReady += delegate(int exitCode, string cwd)
            {
                if (_uiDisp == null) return;
                _uiDisp.BeginInvoke(new Action(delegate
                {
                    if (exitCode != 0) _termBuffer.Append("[exit " + exitCode + "]\n");
                    _termBuffer.Append(PromptText());
                    _promptEnd = _termBuffer.Length;
                    _lastStatus[_selectedId] = "EXIT " + exitCode + " · " + cwd;
                    if (_activeStatusTb != null) _activeStatusTb.Text = "LIVE WSL2  ·  " + cwd + "  ·  EXIT " + exitCode;
                    SyncTermBox(true);
                }));
            };
            _shell.EnsureStarted();
        }

        private static void SyncTermBox(bool updatePromptEnd)
        {
            if (_activeTermBox == null) return;
            _suppressEdit = true;
            _activeTermBox.Text = _termBuffer.ToString();
            if (updatePromptEnd) _promptEnd = _activeTermBox.Text.Length;
            _activeTermBox.CaretIndex = _activeTermBox.Text.Length;
            _activeTermBox.ScrollToEnd();
            _suppressEdit = false;
        }

        private static void InjectAndRun(string cmd, bool echoLine)
        {
            if (_shell == null || string.IsNullOrEmpty(cmd)) return;
            if (echoLine)
            {
                string currentTyped = "";
                if (_activeTermBox != null && _activeTermBox.Text.Length >= _promptEnd)
                {
                    currentTyped = _activeTermBox.Text.Substring(_promptEnd);
                    if (currentTyped.Length > 0) _termBuffer.Append("\n");
                }
                _termBuffer.Append(cmd.Replace("\r\n", "\n") + "\n");
                SyncTermBox(false);
            }
            if (_cmdHistory.Count == 0 || _cmdHistory[_cmdHistory.Count - 1] != cmd)
            {
                _cmdHistory.Add(cmd);
                if (_cmdHistory.Count > 50) _cmdHistory.RemoveAt(0);
            }
            _histIdx = _cmdHistory.Count;
            if (_activeStatusTb != null) _activeStatusTb.Text = "RUNNING IN WSL2...";
            _shell.SendCommand(cmd);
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

        private static TextBox MakeSelectableText(string text, MediaBrush fg, double fontSize, string fontFamilyName, bool bold)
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

        private static Button MakeCopyButton(string textToCopy, string label)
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

        private static void InsertTextIntoPrompt(TextBox termBox, string raw)
        {
            if (termBox == null || string.IsNullOrEmpty(raw)) return;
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
            if (cleaned.Length == 0) return;
            if (termBox.Text.Length < _promptEnd) SyncTermBox(true);
            if (termBox.SelectionStart < _promptEnd || termBox.CaretIndex < _promptEnd)
            {
                termBox.SelectionLength = 0;
                termBox.CaretIndex = termBox.Text.Length;
            }
            int pos = termBox.SelectionStart;
            int len = termBox.SelectionLength;
            if (pos < _promptEnd) { pos = termBox.Text.Length; len = 0; }
            _suppressEdit = true;
            string before = termBox.Text.Substring(0, pos);
            string after = (pos + len <= termBox.Text.Length) ? termBox.Text.Substring(pos + len) : "";
            termBox.Text = before + cleaned + after;
            termBox.CaretIndex = pos + cleaned.Length;
            termBox.ScrollToEnd();
            _suppressEdit = false;
        }

        private static void PasteClipboardIntoTerminal(TextBox termBox)
        {
            try
            {
                if (Clipboard.ContainsText())
                    InsertTextIntoPrompt(termBox, Clipboard.GetText());
            }
            catch { }
        }

        private static void ReplacePromptInput(string newInput)
        {
            if (_activeTermBox == null) return;
            _suppressEdit = true;
            string head = _activeTermBox.Text.Length >= _promptEnd ? _activeTermBox.Text.Substring(0, _promptEnd) : _termBuffer.ToString();
            _activeTermBox.Text = head + (newInput ?? "");
            _activeTermBox.CaretIndex = _activeTermBox.Text.Length;
            _activeTermBox.ScrollToEnd();
            _suppressEdit = false;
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

        // Separate read-only execution for Auto-Grader checks (never disturbs live shell state!)
        public static WslExecResult RunWslCommand(string bashScript, int timeoutMs)
        {
            WslExecResult res = new WslExecResult { ExitCode = -1, Stdout = "", Stderr = "" };
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                string lf = (bashScript ?? "").Replace("\r\n", "\n").Replace("\r", "\n");
                ProcessStartInfo psi = new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 -- bash -s")
                {
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                    CreateNoWindow = true
                };
                Process p = new Process { StartInfo = psi };
                StringBuilder so = new StringBuilder();
                StringBuilder se = new StringBuilder();
                p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) so.AppendLine(e.Data); };
                p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) se.AppendLine(e.Data); };
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();

                byte[] bytes = Encoding.UTF8.GetBytes(lf + "\n");
                p.StandardInput.BaseStream.Write(bytes, 0, bytes.Length);
                p.StandardInput.BaseStream.Flush();
                p.StandardInput.Close();

                bool done = p.WaitForExit(timeoutMs);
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
                }
                res.Stdout = so.ToString().TrimEnd('\r', '\n');
                res.Stderr = se.ToString().TrimEnd('\r', '\n');
            }
            catch (Exception ex)
            {
                res.Stderr = ex.Message;
                res.ExitCode = -1;
            }
            sw.Stop();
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

        public static UIElement BuildPlayground(TrackerEngine eng, Dispatcher disp, Action refreshUi, bool isMaximized, Action onToggleMaximize)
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
            for (int pi = 0; pi < packs.Count; pi++) grandAll.AddRange(packs[pi].Challenges);

            List<PgChallenge> visible = _selectedSec == "all" ? all : all.Where(c => c.Section == _selectedSec).ToList();
            if (visible.Count == 0) { _selectedSec = "all"; visible = all; }
            PgChallenge cur = visible.FirstOrDefault(c => c.Id == _selectedId) ?? all.FirstOrDefault(c => c.Id == _selectedId) ?? visible[0];
            _selectedId = cur.Id;

            if (eng.State.LabsDone == null) eng.State.LabsDone = new Dictionary<string, bool>();
            if (eng.State.LabsMastery == null) eng.State.LabsMastery = new Dictionary<string, string>();
            Func<string, bool> isLabDone = delegate(string lid)
            {
                bool d = false;
                if (eng.State.LabsDone.TryGetValue(lid, out d) && d) return true;
                string mv = "";
                return eng.State.LabsMastery.TryGetValue(lid, out mv) && !string.IsNullOrEmpty(mv);
            };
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

            // Dynamic Section Filter Pills for Active Phase
            WrapPanel secBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 7) };
            List<string[]> secDefs = new List<string[]>(curPack.Sections);
            secDefs.Add(new string[] { "all", "All" });
            for (int si = 0; si < secDefs.Count; si++)
            {
                string sk = secDefs[si][0];
                bool sAct = (_selectedSec == sk);
                int sTotal = all.Count(c => sk == "all" || c.Section == sk);
                int sDone = all.Count(c => (sk == "all" || c.Section == sk) && isLabDone(c.Id));
                bool sFull = (sTotal > 0 && sDone == sTotal);
                MediaBrush sBg = sAct ? Theme.BlueBg : (sFull ? Theme.GreenBg : Theme.Card);
                MediaBrush sBd = sAct ? Theme.Sky : (sFull ? Theme.GreenBorder : Theme.Border);
                MediaBrush sFg = sAct ? Theme.Sky : (sFull ? Theme.GreenText : (sDone > 0 ? Theme.Green : Theme.Muted));
                string cleanLbl = RegexStripCount(secDefs[si][1]);
                Button sbBtn = Theme.ActionButton(cleanLbl + " (" + sDone + "/" + sTotal + ")", sBg, sBd, sFg, 10, 4, 10.8);
                sbBtn.Margin = new Thickness(0, 0, 6, 4);
                sbBtn.Click += delegate
                {
                    _selectedSec = sk;
                    PgChallenge first = sk == "all" ? all[0] : all.FirstOrDefault(c => c.Section == sk);
                    if (first != null) _selectedId = first.Id;
                    _hintLevel = 0; _solOpen = false;
                    refreshUi();
                };
                secBar.Children.Add(sbBtn);
            }
            sp.Children.Add(secBar);

            // Challenge Picker Tiles (synced with BOTH LabsDone & LabsMastery!)
            WrapPanel picker = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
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
                    Width = _selectedSec == "all" ? 168 : 186
                };
                StackPanel ts = new StackPanel();
                Grid tr = new Grid();
                tr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                tr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                tr.Children.Add(new TextBlock { Text = (cDone ? "✓ " : "") + c.Code, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = cDone ? Theme.GreenText : Theme.Sky });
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

                // Manual Mark Done / Undo Checkbox (synced with Classic LabsDone + Pace!)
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
                Grid.SetColumn(doneCb, 1);
                hdrRow.Children.Add(doneCb);
                tc.Children.Add(hdrRow);
                tc.Children.Add(new TextBlock { Text = cur.Title, FontSize = 14.5, FontWeight = FontWeights.Bold, Foreground = curDone ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 7) });

                Border scBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Sky, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 7, 10, 7), Margin = new Thickness(0, 0, 0, 7) };
                StackPanel scs = new StackPanel();
                Grid scHdr = new Grid { Margin = new Thickness(0, 0, 0, 3) };
                scHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                scHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                scHdr.Children.Add(new TextBlock { Text = "INCIDENT TICKET", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center });
                Button scCopy = MakeCopyButton(cur.Scenario, "Copy");
                Grid.SetColumn(scCopy, 1); scHdr.Children.Add(scCopy);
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
                msHdr.Children.Add(new TextBlock { Text = "YOUR MISSION", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center });
                Button msCopy = MakeCopyButton(string.Join("\n", cur.Mission.ToArray()), "Copy");
                Grid.SetColumn(msCopy, 1); msHdr.Children.Add(msCopy);
                mss.Children.Add(msHdr);
                mss.Children.Add(MakeSelectableText(missionText.ToString(), Theme.Text, 11.1, "Segoe UI", false));
                msBox.Child = mss;
                tc.Children.Add(msBox);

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
                            _termBuffer.Append(vlog.ToString());
                            _termBuffer.Append(PromptText());
                            _promptEnd = _termBuffer.Length;
                            _lastStatus[chCap.Id] = "GRADED " + passed + "/" + chCap.Checks.Count;
                            if (passed == chCap.Checks.Count && chCap.Checks.Count > 0)
                            {
                                string rank = _solOpen ? "peeked" : (_hintLevel > 0 ? "hints" : "solo");
                                string prev;
                                if (!eng.State.LabsMastery.TryGetValue(chCap.Id, out prev) || string.IsNullOrEmpty(prev))
                                    eng.State.LabsMastery[chCap.Id] = rank;
                                eng.State.LabsDone[chCap.Id] = true;
                                eng.SaveState();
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
                    crow.Child = MakeSelectableText((hasR ? (ok ? "PASS  " : "FAIL  ") : "WAIT  ") + cur.Checks[ci].Label, hasR ? (ok ? Theme.GreenText : Theme.Danger) : Theme.Text, 10.8, "Segoe UI", true);
                    cksPanel.Children.Add(crow);
                }
                ckBox.Child = cksPanel;
                tc.Children.Add(ckBox);

                // Hints + Solution Bar
                WrapPanel helpBar = new WrapPanel { Margin = new Thickness(0, 1, 0, 5) };
                Button hintBtn = Theme.ActionButton("Hint (" + _hintLevel + "/3)", Theme.Card, Theme.Warn, Theme.Warn, 9, 4, 10.6);
                hintBtn.IsEnabled = (!_blindMode && _hintLevel < cur.Hints.Count);
                hintBtn.Margin = new Thickness(0, 0, 5, 3);
                hintBtn.Click += delegate { if (_hintLevel < cur.Hints.Count) { _hintLevel++; refreshUi(); } };
                helpBar.Children.Add(hintBtn);
                Button solBtn = Theme.ActionButton(_solOpen ? "Hide Solution" : "Reveal Solution", Theme.Card, Theme.Indigo, Theme.Indigo, 9, 4, 10.6);
                solBtn.IsEnabled = !_blindMode;
                solBtn.Click += delegate { _solOpen = !_solOpen; refreshUi(); };
                helpBar.Children.Add(solBtn);
                tc.Children.Add(helpBar);

                if (_blindMode)
                    tc.Children.Add(new TextBlock { Text = "Exam / Blind Mode active — hints, solution & brief locked.", FontSize = 10.8, Foreground = Theme.Warn });
                else
                {
                    for (int hi = 0; hi < _hintLevel && hi < cur.Hints.Count; hi++)
                    {
                        Border hb = new Border { Background = Theme.BrushArgb(255, 38, 30, 12), BorderBrush = Theme.Warn, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(5), Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 0, 4) };
                        hb.Child = MakeSelectableText("Hint " + (hi + 1) + "/3: " + cur.Hints[hi], Theme.Warn, 10.8, "Segoe UI", false);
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
            string statusLbl = "LIVE WSL2  ·  " + (_shell != null ? _shell.Cwd : "~") + "  ·  Direct Interactive Terminal";
            TextBlock stTb = new TextBlock { Text = statusLbl, FontSize = 10.3, FontWeight = FontWeights.Bold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center };
            _activeStatusTb = stTb;
            termHdr.Children.Add(stTb);

            WrapPanel tBtns = new WrapPanel();
            Button setupBtn = Theme.ActionButton("Setup", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 3, 10.2);
            setupBtn.Margin = new Thickness(0, 0, 4, 0);
            setupBtn.Click += delegate { InjectAndRun(cur.SetupCmd, true); if (_activeTermBox != null) _activeTermBox.Focus(); };
            tBtns.Children.Add(setupBtn);

            Button starterBtn = Theme.ActionButton("Paste Starter", Theme.Card, Theme.Border, Theme.Sky, 8, 3, 10.2);
            starterBtn.Margin = new Thickness(0, 0, 4, 0);
            starterBtn.ToolTip = "Types starter command directly onto your prompt line (press Enter to run)";
            starterBtn.Click += delegate { ReplacePromptInput(cur.StarterCmd.Replace("\n", " ; ")); if (_activeTermBox != null) _activeTermBox.Focus(); };
            tBtns.Children.Add(starterBtn);

            Button resetBtn = Theme.ActionButton("Reset Lab", Theme.Card, Theme.Danger, Theme.Danger, 8, 3, 10.2);
            resetBtn.Margin = new Thickness(0, 0, 4, 0);
            resetBtn.Click += delegate { InjectAndRun(cur.ResetCmd, true); if (_activeTermBox != null) _activeTermBox.Focus(); };
            tBtns.Children.Add(resetBtn);

            Button clrBtn = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 8, 3, 10.2);
            clrBtn.Margin = new Thickness(0, 0, 4, 0);
            clrBtn.Click += delegate { _termBuffer.Clear(); _termBuffer.Append(PromptText()); _promptEnd = _termBuffer.Length; SyncTermBox(true); if (_activeTermBox != null) _activeTermBox.Focus(); };
            tBtns.Children.Add(clrBtn);

            Button rstShellBtn = Theme.ActionButton("Ctrl+C", Theme.Card, Theme.Warn, Theme.Warn, 8, 3, 10.2);
            rstShellBtn.Margin = new Thickness(0, 0, 4, 0);
            rstShellBtn.ToolTip = "Interrupt stuck command & restart persistent WSL2 shell";
            rstShellBtn.Click += delegate
            {
                if (_shell != null) _shell.Restart();
                _termBuffer.Append("^C\n[Shell restarted]\n" + PromptText());
                _promptEnd = _termBuffer.Length;
                SyncTermBox(true);
                if (_activeTermBox != null) _activeTermBox.Focus();
            };
            tBtns.Children.Add(rstShellBtn);

            Button fullConBtn = Theme.ActionButton(_consoleFull ? "Split" : "Full", _consoleFull ? Theme.BlueBg : Theme.Card, _consoleFull ? Theme.Sky : Theme.Border, _consoleFull ? Theme.Sky : Theme.Text, 8, 3, 10.2);
            fullConBtn.Click += delegate { _consoleFull = !_consoleFull; refreshUi(); };
            tBtns.Children.Add(fullConBtn);
            Grid.SetColumn(tBtns, 1); termHdr.Children.Add(tBtns);
            tcs.Children.Add(termHdr);

            // THE REAL DIRECT-TYPING INTERACTIVE TERMINAL!
            double effTermH = _consoleFull ? Math.Max(_termOutHeight, 520) : (isMaximized ? Math.Max(_termOutHeight, 440) : _termOutHeight);
            Border termBorder = new Border { Background = Theme.BrushHex("#04070F"), BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 0, 0, 2) };
            TextBox termBox = new TextBox
            {
                Text = _termBuffer.ToString(),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = Theme.BrushHex("#6EE7B7"),
                CaretBrush = Theme.BrushHex("#38BDF8"),
                SelectionBrush = Theme.BrushHex("#1D4ED8"),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.8,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = false,
                VerticalContentAlignment = VerticalAlignment.Top,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Height = effTermH
            };
            _activeTermBox = termBox;
            termBox.Loaded += delegate
            {
                _promptEnd = _termBuffer.Length;
                termBox.CaretIndex = termBox.Text.Length;
                termBox.ScrollToEnd();
            };
            DataObject.AddPastingHandler(termBox, delegate(object s, DataObjectPastingEventArgs e)
            {
                e.CancelCommand();
                if (e.DataObject != null && e.DataObject.GetDataPresent(DataFormats.Text))
                {
                    string clip = Convert.ToString(e.DataObject.GetData(DataFormats.Text));
                    InsertTextIntoPrompt(termBox, clip);
                }
            });
            termBox.PreviewKeyDown += delegate(object s, KeyEventArgs e)
            {
                // Ctrl+V safely pastes at the live prompt (never corrupts scrollback!)
                if (e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    e.Handled = true;
                    PasteClipboardIntoTerminal(termBox);
                    return;
                }
                // Ctrl+L clears screen (keeps shell cwd/vars alive!)
                if (e.Key == Key.L && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    e.Handled = true;
                    _termBuffer.Clear();
                    _termBuffer.Append(PromptText());
                    _promptEnd = _termBuffer.Length;
                    SyncTermBox(true);
                    return;
                }
                // Ctrl+C interrupts if nothing selected (keeps Ctrl+C copy when text IS selected!)
                if (e.Key == Key.C && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && termBox.SelectionLength == 0)
                {
                    e.Handled = true;
                    if (_shell != null && _shell.IsBusy) _shell.Restart();
                    _termBuffer.Append("^C\n" + PromptText());
                    _promptEnd = _termBuffer.Length;
                    SyncTermBox(true);
                    return;
                }
                // History Up / Down
                if (e.Key == Key.Up)
                {
                    e.Handled = true;
                    if (_cmdHistory.Count > 0)
                    {
                        if (_histIdx > 0) _histIdx--;
                        ReplacePromptInput(_cmdHistory[_histIdx]);
                    }
                    return;
                }
                if (e.Key == Key.Down)
                {
                    e.Handled = true;
                    if (_cmdHistory.Count > 0)
                    {
                        if (_histIdx < _cmdHistory.Count - 1) { _histIdx++; ReplacePromptInput(_cmdHistory[_histIdx]); }
                        else { _histIdx = _cmdHistory.Count; ReplacePromptInput(""); }
                    }
                    return;
                }
                // Protect scrollback from Backspace / Left before prompt
                if (e.Key == Key.Back && termBox.CaretIndex <= _promptEnd && termBox.SelectionLength == 0)
                {
                    e.Handled = true;
                    return;
                }
                if (e.Key == Key.Home)
                {
                    e.Handled = true;
                    termBox.CaretIndex = _promptEnd;
                    return;
                }
                if (e.Key == Key.Left && termBox.CaretIndex <= _promptEnd)
                {
                    e.Handled = true;
                    return;
                }
                // Execute directly on Enter!
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    string typed = termBox.Text.Length >= _promptEnd ? termBox.Text.Substring(_promptEnd) : "";
                    _termBuffer.Append(typed + "\n");
                    string trimmed = typed.Trim();
                    if (trimmed.Length == 0)
                    {
                        _termBuffer.Append(PromptText());
                        _promptEnd = _termBuffer.Length;
                        SyncTermBox(true);
                        return;
                    }
                    if (trimmed == "clear")
                    {
                        _termBuffer.Clear();
                        _termBuffer.Append(PromptText());
                        _promptEnd = _termBuffer.Length;
                        SyncTermBox(true);
                        return;
                    }
                    SyncTermBox(false);
                    InjectAndRun(typed, false);
                    return;
                }
                // Allow Ctrl+A / Ctrl+C / Ctrl+V; jump typing into prompt area if user clicked scrollback
                bool isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                if (!isCtrl && termBox.CaretIndex < _promptEnd)
                {
                    termBox.CaretIndex = termBox.Text.Length;
                }
            };
            termBox.TextChanged += delegate
            {
                if (_suppressEdit) return;
                if (termBox.Text.Length < _promptEnd)
                {
                    _suppressEdit = true;
                    termBox.Text = _termBuffer.ToString();
                    termBox.CaretIndex = termBox.Text.Length;
                    _suppressEdit = false;
                }
            };
            termBorder.Child = termBox;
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
                double nextH = termBox.Height + e.VerticalChange;
                if (nextH < 180) nextH = 180;
                if (nextH > 760) nextH = 760;
                termBox.Height = nextH;
                _termOutHeight = nextH;
            };
            tcs.Children.Add(hGrip);

            tcs.Children.Add(new TextBlock
            {
                Text = "Type directly at the prompt above & press Enter  ·  Select & Ctrl+C from Ticket/Mission, Ctrl+V to paste  ·  Up/Down = history  ·  Ctrl+L = clear  ·  Ctrl+C = interrupt",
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
