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

    public static class LabPlaygroundUI
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };

        // Session UI state (kept alive across tab re-renders)
        private static string _selectedId = "w1_1";
        private static bool _blindMode = false;
        private static bool _consoleFull = false;
        private static double _leftSplitStar = 1.02;
        private static double _rightSplitStar = 1.08;
        private static double _termOutHeight = 260;
        private static int _hintLevel = 0;
        private static bool _solOpen = false;
        private static string _conceptTab = "architecture";
        private static bool _isRunning = false;
        private static int _timerSeconds = 0;
        private static DispatcherTimer _blindTimer = null;
        private static TextBlock _blindTimerText = null;
        private static Dictionary<string, StringBuilder> _logs = new Dictionary<string, StringBuilder>();
        private static Dictionary<string, List<string>> _history = new Dictionary<string, List<string>>();
        private static Dictionary<string, List<bool>> _checkResults = new Dictionary<string, List<bool>>();
        private static Dictionary<string, string> _lastStatus = new Dictionary<string, string>();
        private static Dictionary<string, string> _draftCmd = new Dictionary<string, string>();

        public static void SelectChallenge(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            _selectedId = id;
            _hintLevel = 0;
            _solOpen = false;
        }

        public static List<PgChallenge> LoadChallenges(string repoRoot)
        {
            List<PgChallenge> list = new List<PgChallenge>();
            try
            {
                string path = IOPath.Combine(repoRoot, "data", "labs-w01-playground.js");
                if (!File.Exists(path)) return list;
                string raw = File.ReadAllText(path, Encoding.UTF8);
                int eq = raw.IndexOf('=');
                if (eq < 0) return list;
                string json = raw.Substring(eq + 1).Trim();
                if (json.EndsWith(";")) json = json.Substring(0, json.Length - 1).Trim();

                Dictionary<string, object> root = Json.Deserialize<Dictionary<string, object>>(json);
                if (root == null || !root.ContainsKey("challenges")) return list;
                ArrayList arr = root["challenges"] as ArrayList;
                if (arr == null) return list;

                for (int i = 0; i < arr.Count; i++)
                {
                    Dictionary<string, object> d = arr[i] as Dictionary<string, object>;
                    if (d == null) continue;
                    PgChallenge ch = new PgChallenge
                    {
                        Id = GetStr(d, "id"),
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
                    list.Add(ch);
                }
            }
            catch { }
            return list;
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
                    se.AppendLine("[Timed out after " + (timeoutMs / 1000) + "s — interactive commands like vim/sudo need 'Open WSL2 Window']");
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
                res.Stderr = "Failed to launch wsl.exe: " + ex.Message;
                res.ExitCode = -1;
            }
            sw.Stop();
            res.ElapsedMs = sw.ElapsedMilliseconds;
            return res;
        }

        private static string FormatTime(int sec)
        {
            int m = sec / 60;
            int s = sec % 60;
            return m.ToString("00") + ":" + s.ToString("00");
        }

        private static void StopBlindTimer()
        {
            if (_blindTimer != null)
            {
                _blindTimer.Stop();
                _blindTimer = null;
            }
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

        private static StringBuilder GetLog(string id)
        {
            StringBuilder sb;
            if (!_logs.TryGetValue(id, out sb))
            {
                sb = new StringBuilder();
                sb.AppendLine("# Live WSL2 Ubuntu-24.04 Playground Ready.");
                sb.AppendLine("# Tip: Click 'Setup', type real Linux commands below, press Ctrl+Enter to run, then click 'Verify My Fix'.");
                _logs[id] = sb;
            }
            return sb;
        }

        private static void AppendLog(string id, string cmd, WslExecResult res)
        {
            StringBuilder sb = GetLog(id);
            sb.AppendLine();
            sb.AppendLine("$ " + cmd.Replace("\r\n", "\n").Replace("\n", "\n  "));
            if (!string.IsNullOrEmpty(res.Stdout)) sb.AppendLine(res.Stdout);
            if (!string.IsNullOrEmpty(res.Stderr)) sb.AppendLine("[stderr] " + res.Stderr);
            if (res.Stderr != null && res.Stderr.IndexOf("a terminal is required", StringComparison.OrdinalIgnoreCase) >= 0)
                sb.AppendLine("[Tip] That command needs sudo password — click 'Open WSL2 Window' to run it interactively!");
            sb.AppendLine("[EXIT " + res.ExitCode + " · " + res.ElapsedMs + " ms]");
            _lastStatus[id] = "EXIT " + res.ExitCode + " · " + res.ElapsedMs + " ms";
        }

        public static UIElement BuildPlayground(TrackerEngine eng, Dispatcher disp, Action refreshUi, bool isMaximized, Action onToggleMaximize)
        {
            StackPanel sp = new StackPanel();
            List<PgChallenge> all = LoadChallenges(eng.RepoRoot);
            if (all.Count == 0)
            {
                sp.Children.Add(new TextBlock { Text = "Could not load data/labs-w01-playground.js", Foreground = Theme.Danger, FontSize = 13, Margin = new Thickness(4) });
                return sp;
            }

            PgChallenge cur = all.FirstOrDefault(c => c.Id == _selectedId) ?? all[0];
            _selectedId = cur.Id;

            if (eng.State.LabsMastery == null) eng.State.LabsMastery = new Dictionary<string, string>();
            int masteredCnt = all.Count(c => eng.State.LabsMastery.ContainsKey(c.Id) && !string.IsNullOrEmpty(eng.State.LabsMastery[c.Id]));

            // Top Banner
            Border banner = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 11, 14, 11), Margin = new Thickness(0, 0, 0, 10) };
            Grid bg = new Grid();
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel bLeft = new StackPanel();
            bLeft.Children.Add(new TextBlock { Text = "W01 LIVE WSL2 ENTERPRISE PLAYGROUND (PILOT)  ·  " + masteredCnt + " / " + all.Count + " MASTERED  ·  $0 CLOUD COST", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap });
            bLeft.Children.Add(new TextBlock { Text = "Real Ubuntu-24.04 commands execute directly inside this app via wsl.exe with live stdout/stderr & automated PASS/FAIL grading.", FontSize = 11, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            Border pb = Theme.ProgressBar(all.Count > 0 ? (masteredCnt * 100.0 / all.Count) : 0, Theme.Green, 5);
            pb.Margin = new Thickness(0, 6, 14, 0);
            bLeft.Children.Add(pb);
            bg.Children.Add(bLeft);

            WrapPanel bRight = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            if (_blindMode)
            {
                Border tPill = new Border { Background = Theme.BrushArgb(255, 45, 36, 15), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(999), Padding = new Thickness(10, 4, 10, 4), Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
                _blindTimerText = new TextBlock { Text = "TIMER " + FormatTime(_timerSeconds), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Warn };
                tPill.Child = _blindTimerText;
                bRight.Children.Add(tPill);
            }
            else
            {
                _blindTimerText = null;
            }
            Button blindBtn = Theme.ActionButton(_blindMode ? "Exit Blind Mode" : "Exam / Blind Mode", _blindMode ? Theme.BrushArgb(255, 45, 36, 15) : Theme.Card, _blindMode ? Theme.Warn : Theme.Border, _blindMode ? Theme.Warn : Theme.Text, 11, 5, 11);
            blindBtn.Margin = new Thickness(0, 0, 6, 0);
            blindBtn.Click += delegate
            {
                _blindMode = !_blindMode;
                if (_blindMode) { _hintLevel = 0; _solOpen = false; StartBlindTimer(cur.EstMinutes); }
                else StopBlindTimer();
                refreshUi();
            };
            bRight.Children.Add(blindBtn);
            Button maxBtn = Theme.ActionButton(isMaximized ? "Restore Layout (Esc)" : "Maximize", isMaximized ? Theme.GreenBg : Theme.BlueBg, isMaximized ? Theme.GreenBorder : Theme.BlueBorder, isMaximized ? Theme.GreenText : Theme.BlueText, 11, 5, 11);
            maxBtn.Margin = new Thickness(0, 0, 6, 0);
            maxBtn.ToolTip = isMaximized ? "Return sidebar & top bar (or press Esc)" : "Hide sidebar & top bar to focus full-window on the Playground";
            maxBtn.Click += delegate { if (onToggleMaximize != null) onToggleMaximize(); };
            bRight.Children.Add(maxBtn);
            Button openWin = Theme.ActionButton("Open WSL2 Window", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 5, 11);
            openWin.Click += delegate
            {
                try { Process.Start(new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 --cd ~") { UseShellExecute = true }); } catch { }
            };
            bRight.Children.Add(openWin);
            Grid.SetColumn(bRight, 1);
            bg.Children.Add(bRight);
            banner.Child = bg;
            sp.Children.Add(banner);

            // 6-Tile Challenge Picker
            UniformGrid picker = new UniformGrid { Columns = 6, Margin = new Thickness(0, 0, 0, 10) };
            for (int i = 0; i < all.Count; i++)
            {
                PgChallenge c = all[i];
                bool act = (c.Id == cur.Id);
                string mv = "";
                eng.State.LabsMastery.TryGetValue(c.Id, out mv);
                MediaBrush tBg = act ? Theme.BrushHex("#10203A") : Theme.Panel;
                MediaBrush tBd = act ? Theme.Sky : (mv == "solo" ? Theme.GreenBorder : Theme.Border);

                Border tile = new Border { Background = tBg, BorderBrush = tBd, BorderThickness = new Thickness(act ? 2 : 1), CornerRadius = new CornerRadius(9), Padding = new Thickness(9, 8, 9, 8), Margin = new Thickness(0, 0, i < all.Count - 1 ? 6 : 0, 0), Cursor = Cursors.Hand };
                StackPanel ts = new StackPanel();
                Grid topR = new Grid();
                topR.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                topR.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                topR.Children.Add(new TextBlock { Text = c.Code, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
                TextBlock minsTb = new TextBlock { Text = c.EstMinutes + "m", FontSize = 9.5, Foreground = Theme.Muted };
                Grid.SetColumn(minsTb, 1); topR.Children.Add(minsTb);
                ts.Children.Add(topR);

                string shortT = c.Title.Split('!')[0].Split('?')[0];
                if (shortT.Length > 30) shortT = shortT.Substring(0, 30) + "...";
                ts.Children.Add(new TextBlock { Text = shortT, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 4) });

                string badgeTxt = mv == "solo" ? "SOLO" : (mv == "hints" ? "HINTS" : (mv == "peeked" ? "PEEKED" : c.Difficulty));
                MediaBrush badgeFg = mv == "solo" ? Theme.Green : (mv == "hints" ? Theme.Warn : (mv == "peeked" ? Theme.Indigo : Theme.Muted));
                ts.Children.Add(new TextBlock { Text = c.Topic.ToUpperInvariant() + "  ·  " + badgeTxt, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = badgeFg });

                tile.Child = ts;
                string pickId = c.Id;
                tile.MouseLeftButtonUp += delegate
                {
                    _selectedId = pickId;
                    _hintLevel = 0;
                    _solOpen = false;
                    if (_blindMode) StartBlindTimer(c.EstMinutes);
                    refreshUi();
                };
                picker.Children.Add(tile);
            }
            sp.Children.Add(picker);

            // Split 2-Column Playground Workspace with draggable GridSplitter
            Grid split = new Grid();
            ColumnDefinition cLeft = new ColumnDefinition { Width = _consoleFull ? new GridLength(0) : new GridLength(_leftSplitStar, GridUnitType.Star), MinWidth = _consoleFull ? 0 : 280 };
            ColumnDefinition cMid = new ColumnDefinition { Width = _consoleFull ? new GridLength(0) : new GridLength(10) };
            ColumnDefinition cRight = new ColumnDefinition { Width = new GridLength(_consoleFull ? 1.0 : _rightSplitStar, GridUnitType.Star), MinWidth = 340 };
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
                    ToolTip = "Drag left/right to resize panes"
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
            StackPanel left = new StackPanel();
            Border ticketCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 12, 14, 12) };
            StackPanel tc = new StackPanel();

            WrapPanel metaRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
            MediaBrush sevFg = cur.TicketSeverity.Contains("OPS") ? Theme.Green : (cur.TicketSeverity.Contains("FINOPS") ? Theme.Sky : Theme.Danger);
            Border sevB = new Border { Background = Theme.PanelSoft, BorderBrush = sevFg, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(7, 2, 7, 2), Margin = new Thickness(0, 0, 7, 2) };
            sevB.Child = new TextBlock { Text = cur.TicketSeverity, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = sevFg };
            metaRow.Children.Add(sevB);
            metaRow.Children.Add(new TextBlock { Text = cur.Code + "  ·  " + cur.Difficulty + "  ·  " + cur.EstMinutes + " min", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center });
            tc.Children.Add(metaRow);

            tc.Children.Add(new TextBlock { Text = cur.Title, FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) });

            // Scenario Box
            Border scBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Sky, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 0, 0, 8) };
            StackPanel scs = new StackPanel();
            scs.Children.Add(new TextBlock { Text = "INCIDENT TICKET", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 3) });
            scs.Children.Add(new TextBlock { Text = cur.Scenario, FontSize = 11.8, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, LineHeight = 17.5 });
            scBox.Child = scs;
            tc.Children.Add(scBox);

            // Mission List
            Border msBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Indigo, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 0, 0, 8) };
            StackPanel mss = new StackPanel();
            mss.Children.Add(new TextBlock { Text = "YOUR MISSION", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, Margin = new Thickness(0, 0, 0, 3) });
            for (int mi = 0; mi < cur.Mission.Count; mi++)
                mss.Children.Add(new TextBlock { Text = "• " + cur.Mission[mi], FontSize = 11.3, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 2) });
            msBox.Child = mss;
            tc.Children.Add(msBox);

            // Auto-Grader Checks
            Border ckBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 0, 0, 8) };
            StackPanel cksPanel = new StackPanel();
            Grid ckHdr = new Grid { Margin = new Thickness(0, 0, 0, 5) };
            ckHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ckHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            ckHdr.Children.Add(new TextBlock { Text = "LIVE WSL2 AUTO-GRADER CHECKS", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center });
            Button verifyBtn = Theme.ActionButton(_isRunning ? "Running..." : "Verify My Fix", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 11);
            verifyBtn.IsEnabled = !_isRunning;
            verifyBtn.Click += delegate
            {
                if (_isRunning) return;
                _isRunning = true;
                refreshUi();
                PgChallenge chCap = cur;
                Task.Run(delegate
                {
                    List<bool> results = new List<bool>();
                    int passed = 0;
                    StringBuilder vLog = new StringBuilder();
                    vLog.AppendLine("=== AUTO-GRADER: " + chCap.Code + " ===");
                    for (int ci = 0; ci < chCap.Checks.Count; ci++)
                    {
                        WslExecResult cr = RunWslCommand(chCap.Checks[ci].Cmd, 15000);
                        bool ok = (cr.ExitCode == 0);
                        results.Add(ok);
                        if (ok) passed++;
                        vLog.AppendLine((ok ? "[PASS] " : "[FAIL] ") + chCap.Checks[ci].Label);
                    }
                    disp.BeginInvoke(new Action(delegate
                    {
                        _checkResults[chCap.Id] = results;
                        GetLog(chCap.Id).AppendLine().Append(vLog.ToString().TrimEnd());
                        _lastStatus[chCap.Id] = "GRADED: " + passed + "/" + chCap.Checks.Count + " PASS";
                        if (passed == chCap.Checks.Count && chCap.Checks.Count > 0)
                        {
                            string rank = _solOpen ? "peeked" : (_hintLevel > 0 ? "hints" : "solo");
                            string prev;
                            if (!eng.State.LabsMastery.TryGetValue(chCap.Id, out prev) || string.IsNullOrEmpty(prev))
                                eng.State.LabsMastery[chCap.Id] = rank;
                            eng.State.LabsDone[chCap.Id] = true;
                            eng.SaveState();
                        }
                        _isRunning = false;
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
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(8, 4, 8, 4),
                    Margin = new Thickness(0, 0, 0, 4)
                };
                string pfx = hasR ? (ok ? "PASS  " : "FAIL  ") : "WAIT  ";
                crow.Child = new TextBlock { Text = pfx + cur.Checks[ci].Label, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = hasR ? (ok ? Theme.GreenText : Theme.Danger) : Theme.Text, TextWrapping = TextWrapping.Wrap };
                cksPanel.Children.Add(crow);
            }
            ckBox.Child = cksPanel;
            tc.Children.Add(ckBox);

            // Hint + Solution Buttons
            WrapPanel helpBar = new WrapPanel { Margin = new Thickness(0, 2, 0, 6) };
            Button hintBtn = Theme.ActionButton("Unlock Hint (" + _hintLevel + "/3)", Theme.Card, Theme.Warn, Theme.Warn, 10, 5, 11);
            hintBtn.IsEnabled = (!_blindMode && _hintLevel < cur.Hints.Count);
            hintBtn.Margin = new Thickness(0, 0, 6, 4);
            hintBtn.Click += delegate { if (_hintLevel < cur.Hints.Count) { _hintLevel++; refreshUi(); } };
            helpBar.Children.Add(hintBtn);

            Button solBtn = Theme.ActionButton(_solOpen ? "Hide Solution" : "Reveal Solution", Theme.Card, Theme.Indigo, Theme.Indigo, 10, 5, 11);
            solBtn.IsEnabled = !_blindMode;
            solBtn.Margin = new Thickness(0, 0, 6, 4);
            solBtn.Click += delegate { _solOpen = !_solOpen; refreshUi(); };
            helpBar.Children.Add(solBtn);
            tc.Children.Add(helpBar);

            if (_blindMode)
            {
                tc.Children.Add(new TextBlock { Text = "Exam / Blind Mode active — hints, solution & enterprise brief are locked.", FontSize = 11, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 0, 0, 4) });
            }
            else
            {
                for (int hi = 0; hi < _hintLevel && hi < cur.Hints.Count; hi++)
                {
                    Border hb = new Border { Background = Theme.BrushArgb(255, 38, 30, 12), BorderBrush = Theme.Warn, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(5), Padding = new Thickness(9, 6, 9, 6), Margin = new Thickness(0, 0, 0, 5) };
                    hb.Child = new TextBlock { Text = "Hint " + (hi + 1) + "/3: " + cur.Hints[hi], FontSize = 11.1, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap };
                    tc.Children.Add(hb);
                }

                if (_solOpen)
                {
                    Border sb = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Indigo, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 4, 0, 0) };
                    StackPanel ssp = new StackPanel();
                    Grid sh = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                    sh.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    sh.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    sh.Children.Add(new TextBlock { Text = "REFERENCE SOLUTION (marks peeked on pass)", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center });
                    WrapPanel swp = new WrapPanel();
                    Button cpBtn = Theme.ActionButton("Copy", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 3, 10);
                    cpBtn.Margin = new Thickness(0, 0, 5, 0);
                    cpBtn.Click += delegate { try { Clipboard.SetText(cur.SolutionCmd); cpBtn.Content = "Copied!"; } catch { } };
                    swp.Children.Add(cpBtn);
                    Button loadSolBtn = Theme.ActionButton("Load in Console", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 8, 3, 10);
                    loadSolBtn.Click += delegate { _draftCmd[cur.Id] = cur.SolutionCmd; refreshUi(); };
                    swp.Children.Add(loadSolBtn);
                    Grid.SetColumn(swp, 1); sh.Children.Add(swp);
                    ssp.Children.Add(sh);

                    ssp.Children.Add(new TextBox
                    {
                        Text = cur.SolutionCmd, IsReadOnly = true, Background = Theme.BrushHex("#04070F"),
                        BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(8, 6, 8, 6),
                        Foreground = Theme.Text, FontFamily = new FontFamily("Consolas"), FontSize = 11, TextWrapping = TextWrapping.Wrap
                    });
                    for (int fi = 0; fi < cur.FlagBreakdown.Count; fi++)
                    {
                        Border fr = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(7, 4, 7, 4), Margin = new Thickness(0, 4, 0, 0) };
                        Grid fg = new Grid();
                        fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(175) });
                        fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        TextBlock ftok = new TextBlock { Text = cur.FlagBreakdown[fi].Token, FontFamily = new FontFamily("Consolas"), FontSize = 10.2, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 6, 0) };
                        TextBlock fdsc = new TextBlock { Text = cur.FlagBreakdown[fi].Desc, FontSize = 10.6, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap };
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
            if (!_consoleFull)
            {
                left.Children.Add(ticketCard);
                Grid.SetColumn(left, 0);
                split.Children.Add(left);
            }

            // RIGHT COLUMN: Live WSL2 Terminal Console + Enterprise Concept Brief
            StackPanel right = new StackPanel();
            Border termCard = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13, 11, 13, 11), Margin = new Thickness(0, 0, 0, 10) };
            StackPanel tcs = new StackPanel();

            Grid termHdr = new Grid { Margin = new Thickness(0, 0, 0, 7) };
            termHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            termHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            string statStr;
            _lastStatus.TryGetValue(cur.Id, out statStr);
            termHdr.Children.Add(new TextBlock { Text = "LIVE WSL2 CONSOLE  ·  wsl://Ubuntu-24.04" + (!string.IsNullOrEmpty(statStr) ? "  ·  " + statStr : ""), FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center });

            WrapPanel tBtns = new WrapPanel();
            Action<string, string> runAction = delegate(string label, string script)
            {
                if (_isRunning) return;
                _isRunning = true;
                refreshUi();
                PgChallenge chCap = cur;
                Task.Run(delegate
                {
                    WslExecResult r = RunWslCommand(script, 30000);
                    disp.BeginInvoke(new Action(delegate
                    {
                        AppendLog(chCap.Id, "[" + label + "] " + script, r);
                        _isRunning = false;
                        refreshUi();
                    }));
                });
            };
            Button setupBtn = Theme.ActionButton("Setup", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 9, 3, 10.5);
            setupBtn.IsEnabled = !_isRunning;
            setupBtn.Margin = new Thickness(0, 0, 5, 0);
            setupBtn.Click += delegate { runAction("SETUP", cur.SetupCmd); };
            tBtns.Children.Add(setupBtn);

            Button resetBtn = Theme.ActionButton("Reset", Theme.Card, Theme.Danger, Theme.Danger, 9, 3, 10.5);
            resetBtn.IsEnabled = !_isRunning;
            resetBtn.Margin = new Thickness(0, 0, 5, 0);
            resetBtn.Click += delegate { runAction("RESET", cur.ResetCmd); };
            tBtns.Children.Add(resetBtn);

            Button clrBtn = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 9, 3, 10.5);
            clrBtn.Margin = new Thickness(0, 0, 5, 0);
            clrBtn.Click += delegate { _logs.Remove(cur.Id); _lastStatus[cur.Id] = "CLEARED"; refreshUi(); };
            tBtns.Children.Add(clrBtn);

            Button fullConBtn = Theme.ActionButton(_consoleFull ? "Split View" : "Full Console", _consoleFull ? Theme.BlueBg : Theme.Card, _consoleFull ? Theme.Sky : Theme.Border, _consoleFull ? Theme.Sky : Theme.Text, 9, 3, 10.5);
            fullConBtn.ToolTip = _consoleFull ? "Show ticket & console side-by-side" : "Expand live WSL2 console across the entire Playground width";
            fullConBtn.Click += delegate { _consoleFull = !_consoleFull; refreshUi(); };
            tBtns.Children.Add(fullConBtn);
            Grid.SetColumn(tBtns, 1); termHdr.Children.Add(tBtns);
            tcs.Children.Add(termHdr);

            // Terminal Output Scrollback (resizable via height handle below!)
            double effTermH = _consoleFull ? Math.Max(_termOutHeight, 440) : (isMaximized ? Math.Max(_termOutHeight, 360) : _termOutHeight);
            Border outBorder = new Border { Background = Theme.BrushHex("#04070F"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 0, 0, 2) };
            TextBox outBox = new TextBox
            {
                Text = GetLog(cur.Id).ToString(),
                IsReadOnly = true,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = Theme.BrushHex("#CBD5E1"),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.2,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Height = effTermH
            };
            outBox.Loaded += delegate { outBox.ScrollToEnd(); };
            outBorder.Child = outBox;
            tcs.Children.Add(outBorder);

            // Draggable horizontal resize bar for console output height
            Thumb hGrip = new Thumb
            {
                Height = 6,
                Cursor = Cursors.SizeNS,
                Background = Theme.BrushHex("#1E293B"),
                Margin = new Thickness(6, 0, 6, 7),
                ToolTip = "Drag up/down to resize console output height"
            };
            hGrip.DragDelta += delegate(object s, DragDeltaEventArgs e)
            {
                double nextH = outBox.Height + e.VerticalChange;
                if (nextH < 140) nextH = 140;
                if (nextH > 720) nextH = 720;
                outBox.Height = nextH;
                _termOutHeight = nextH;
            };
            tcs.Children.Add(hGrip);

            // Multi-line Command Input
            string draft = "";
            if (!_draftCmd.TryGetValue(cur.Id, out draft)) draft = cur.StarterCmd;
            tcs.Children.Add(new TextBlock { Text = "COMMAND INPUT (real bash inside WSL2 · Ctrl+Enter to run):", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 3) });
            TextBox cmdInput = new TextBox
            {
                Text = draft,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Height = 84,
                Background = Theme.BrushHex("#060A13"),
                Foreground = Theme.Text,
                CaretBrush = Theme.Sky,
                BorderBrush = Theme.BlueBorder,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(9, 7, 9, 7),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.5
            };
            cmdInput.TextChanged += delegate { _draftCmd[cur.Id] = cmdInput.Text; };

            Button runBtn = Theme.ActionButton(_isRunning ? "Executing in WSL2..." : "Run in WSL2 (Ctrl+Enter)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 6, 11.5);
            runBtn.IsEnabled = !_isRunning;
            Action execInput = delegate
            {
                if (_isRunning) return;
                string txt = cmdInput.Text.Trim();
                if (txt.Length == 0) return;
                _draftCmd[cur.Id] = txt;
                List<string> hist;
                if (!_history.TryGetValue(cur.Id, out hist)) { hist = new List<string>(); _history[cur.Id] = hist; }
                hist.Insert(0, txt);
                if (hist.Count > 10) hist.RemoveAt(hist.Count - 1);
                _isRunning = true;
                refreshUi();
                PgChallenge chCap = cur;
                Task.Run(delegate
                {
                    WslExecResult r = RunWslCommand(txt, 30000);
                    disp.BeginInvoke(new Action(delegate
                    {
                        AppendLog(chCap.Id, txt, r);
                        _isRunning = false;
                        refreshUi();
                    }));
                });
            };
            runBtn.Click += delegate { execInput(); };
            cmdInput.PreviewKeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    e.Handled = true;
                    execInput();
                }
            };
            tcs.Children.Add(cmdInput);

            WrapPanel runRow = new WrapPanel { Margin = new Thickness(0, 7, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            runRow.Children.Add(runBtn);
            Button loadStartBtn = Theme.ActionButton("Starter Cmd", Theme.Card, Theme.Border, Theme.Sky, 9, 6, 10.5);
            loadStartBtn.Margin = new Thickness(6, 0, 0, 0);
            loadStartBtn.Click += delegate { _draftCmd[cur.Id] = cur.StarterCmd; refreshUi(); };
            runRow.Children.Add(loadStartBtn);
            Button cpOutBtn = Theme.ActionButton("Copy Output", Theme.Card, Theme.Border, Theme.Muted, 9, 6, 10.5);
            cpOutBtn.Margin = new Thickness(6, 0, 0, 0);
            cpOutBtn.Click += delegate { try { Clipboard.SetText(GetLog(cur.Id).ToString()); cpOutBtn.Content = "Copied!"; } catch { } };
            runRow.Children.Add(cpOutBtn);
            tcs.Children.Add(runRow);

            termCard.Child = tcs;
            right.Children.Add(termCard);

            // Enterprise Concept Brief (hidden in Blind Mode)
            if (!_blindMode)
            {
                Border cCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13, 11, 13, 11) };
                StackPanel cs = new StackPanel();
                cs.Children.Add(new TextBlock { Text = "ENTERPRISE CONCEPT BRIEF", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 6) });
                WrapPanel ctRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 7) };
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
                    Button tb = Theme.ActionButton(cTabs[ti][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 9, 4, 10.5);
                    tb.Margin = new Thickness(0, 0, 5, 4);
                    tb.Click += delegate { _conceptTab = tv; refreshUi(); };
                    ctRow.Children.Add(tb);
                }
                cs.Children.Add(ctRow);

                string body = cur.Concept.Architecture;
                if (_conceptTab == "underTheHood") body = cur.Concept.UnderTheHood;
                else if (_conceptTab == "multiCloud") body = cur.Concept.MultiCloud;
                else if (_conceptTab == "secCostTraps") body = cur.Concept.SecCostTraps;
                else if (_conceptTab == "interviewPitch") body = cur.Concept.InterviewPitch;

                Border cbBorder = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 8, 10, 8) };
                cbBorder.Child = new TextBlock
                {
                    Text = body,
                    FontFamily = _conceptTab == "architecture" ? new FontFamily("Consolas") : new FontFamily("Segoe UI"),
                    FontSize = _conceptTab == "architecture" ? 11 : 11.6,
                    Foreground = _conceptTab == "architecture" ? Theme.Sky : Theme.Text,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 17.5
                };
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
