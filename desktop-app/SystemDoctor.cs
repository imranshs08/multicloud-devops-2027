using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using MediaBrush = System.Windows.Media.Brush;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class DoctorCheckItem
    {
        public string Name { get; set; }
        public string Status { get; set; } // "PASS" | "WARN" | "FAIL" | "WAIT"
        public string Detail { get; set; }
        public string FixLabel { get; set; }
        public string FixKey { get; set; }
    }

    // 1-Click Environment & Sync Doctor (zero idle background polling; runs asynchronously on demand - strict C# 5).
    public static class SystemDoctorUI
    {
        private static List<DoctorCheckItem> _lastResults = null;
        private static string _lastRunStamp = "";
        private static bool _running = false;

        private static string QuickWsl(string bashCmd, int timeoutMs, out int exitCode)
        {
            exitCode = -1;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 -- bash -lc \"" + bashCmd.Replace("\"", "\\\"") + "\"")
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return "";
                    string stdout = "";
                    string stderr = "";
                    Thread tOut = new Thread((ThreadStart)delegate { try { stdout = p.StandardOutput.ReadToEnd(); } catch { } });
                    Thread tErr = new Thread((ThreadStart)delegate { try { stderr = p.StandardError.ReadToEnd(); } catch { } });
                    tOut.IsBackground = true; tErr.IsBackground = true;
                    tOut.Start(); tErr.Start();
                    if (!p.WaitForExit(timeoutMs))
                    {
                        try { p.Kill(); } catch { }
                        return "Timed out (" + (timeoutMs / 1000) + "s)";
                    }
                    tOut.Join(400); tErr.Join(400);
                    exitCode = p.ExitCode;
                    string combined = (stdout ?? "").Trim();
                    if (string.IsNullOrEmpty(combined)) combined = (stderr ?? "").Trim();
                    return combined;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        private static List<DoctorCheckItem> RunAllChecks(TrackerEngine eng)
        {
            List<DoctorCheckItem> list = new List<DoctorCheckItem>();

            // 1. WSL2 Distro & systemd
            int ec1;
            string pid1 = QuickWsl("ps -p 1 -o comm= 2>/dev/null || echo unknown", 7000, out ec1);
            if (ec1 == 0 && pid1.IndexOf("systemd", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                list.Add(new DoctorCheckItem { Name = "WSL2 Ubuntu-24.04 & systemd", Status = "PASS", Detail = "PID 1 = systemd (ready for labs & services)" });
            }
            else if (ec1 == 0)
            {
                list.Add(new DoctorCheckItem { Name = "WSL2 Ubuntu-24.04 & systemd", Status = "WARN", Detail = "WSL2 reachable, PID 1 = '" + pid1 + "' (enable systemd=true in /etc/wsl.conf)" });
            }
            else
            {
                list.Add(new DoctorCheckItem { Name = "WSL2 Ubuntu-24.04 & systemd", Status = "FAIL", Detail = "WSL2 check failed: " + pid1 });
            }

            // 2. Docker Engine Daemon
            int ec2;
            string dkVer = QuickWsl("docker info --format '{{.ServerVersion}}' 2>/dev/null", 7000, out ec2);
            if (ec2 == 0 && !string.IsNullOrEmpty(dkVer) && dkVer.IndexOf("Cannot connect", StringComparison.OrdinalIgnoreCase) < 0)
            {
                list.Add(new DoctorCheckItem { Name = "Docker Engine Daemon", Status = "PASS", Detail = "Docker Engine v" + dkVer + " running inside WSL2" });
            }
            else
            {
                list.Add(new DoctorCheckItem { Name = "Docker Engine Daemon", Status = "WARN", Detail = "Docker daemon stopped or not responding", FixLabel = "Start Docker", FixKey = "start_docker" });
            }

            // 3. .wslconfig RAM Cap
            try
            {
                string wslCfg = IOPath.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".wslconfig");
                if (File.Exists(wslCfg))
                {
                    string txt = File.ReadAllText(wslCfg);
                    bool hasMem = txt.IndexOf("memory=", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (hasMem)
                        list.Add(new DoctorCheckItem { Name = ".wslconfig Memory Cap", Status = "PASS", Detail = "Memory ceiling configured in " + wslCfg });
                    else
                        list.Add(new DoctorCheckItem { Name = ".wslconfig Memory Cap", Status = "WARN", Detail = ".wslconfig exists but has no memory= limit", FixLabel = "Set 6GB Cap", FixKey = "cap_wsl" });
                }
                else
                {
                    list.Add(new DoctorCheckItem { Name = ".wslconfig Memory Cap", Status = "WARN", Detail = "No .wslconfig found — WSL2 may claim excess host RAM", FixLabel = "Create 6GB Cap", FixKey = "cap_wsl" });
                }
            }
            catch (Exception ex)
            {
                list.Add(new DoctorCheckItem { Name = ".wslconfig Memory Cap", Status = "WARN", Detail = ex.Message });
            }

            // 4. Free Disk Space (Repo Drive)
            try
            {
                string rootDrive = IOPath.GetPathRoot(eng.RepoRoot);
                if (string.IsNullOrEmpty(rootDrive)) rootDrive = "C:\\";
                DriveInfo di = new DriveInfo(rootDrive);
                double freeGb = di.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                double totalGb = di.TotalSize / (1024.0 * 1024.0 * 1024.0);
                string st = freeGb >= 25.0 ? "PASS" : (freeGb >= 10.0 ? "WARN" : "FAIL");
                list.Add(new DoctorCheckItem
                {
                    Name = "Host Disk Space (" + rootDrive.TrimEnd('\\') + ")",
                    Status = st,
                    Detail = freeGb.ToString("0.0") + " GB free / " + totalGb.ToString("0.0") + " GB total"
                });
            }
            catch (Exception ex)
            {
                list.Add(new DoctorCheckItem { Name = "Host Disk Space", Status = "WARN", Detail = ex.Message });
            }

            // 5. Git Sync & Working Tree
            try
            {
                int dirty = eng.Repo != null ? eng.Repo.ProgressDirtyCount : 0;
                int ahead = eng.Repo != null ? eng.Repo.AheadCount : 0;
                if (dirty == 0 && ahead == 0)
                {
                    list.Add(new DoctorCheckItem { Name = "Git Remote Sync (origin/main)", Status = "PASS", Detail = "Progress & trackers in sync with origin/main" });
                }
                else
                {
                    list.Add(new DoctorCheckItem
                    {
                        Name = "Git Remote Sync (origin/main)",
                        Status = "WARN",
                        Detail = dirty + " tracker file(s) modified, " + ahead + " commit(s) ahead of origin",
                        FixLabel = "Push Now",
                        FixKey = "git_push"
                    });
                }
            }
            catch (Exception ex)
            {
                list.Add(new DoctorCheckItem { Name = "Git Remote Sync", Status = "WARN", Detail = ex.Message });
            }

            // 6. Backup Freshness & progress.json Integrity
            try
            {
                int bCnt = eng.BackupCount();
                List<string> snaps = eng.ListBackupsNewestFirst();
                string drIso = eng.State != null ? (eng.State.LastGitBackupIso ?? "") : "";
                if (bCnt > 0 && snaps.Count > 0)
                {
                    string newestPath = IOPath.Combine(eng.BackupDir, snaps[0]);
                    TimeSpan age = File.Exists(newestPath) ? (DateTime.Now - File.GetLastWriteTime(newestPath)) : TimeSpan.FromDays(99);
                    string ageTxt = age.TotalHours < 1.0 ? ((int)Math.Max(1, age.TotalMinutes) + "m ago") : (age.TotalHours < 24.0 ? ((int)age.TotalHours + "h ago") : ((int)age.TotalDays + "d ago"));
                    string st = age.TotalHours <= 48.0 ? "PASS" : "WARN";
                    list.Add(new DoctorCheckItem
                    {
                        Name = "Local & Cloud Backups",
                        Status = st,
                        Detail = bCnt + " local snapshot(s) (latest: " + ageTxt + ")" + (string.IsNullOrEmpty(drIso) ? "" : (" · Cloud DR: " + drIso)),
                        FixLabel = st == "WARN" ? "Snapshot Now" : null,
                        FixKey = st == "WARN" ? "backup_now" : null
                    });
                }
                else
                {
                    list.Add(new DoctorCheckItem
                    {
                        Name = "Local & Cloud Backups",
                        Status = "WARN",
                        Detail = "No local progress.json backup snapshots yet",
                        FixLabel = "Snapshot Now",
                        FixKey = "backup_now"
                    });
                }
            }
            catch (Exception ex)
            {
                list.Add(new DoctorCheckItem { Name = "Local & Cloud Backups", Status = "WARN", Detail = ex.Message });
            }

            return list;
        }

        public static UIElement BuildDoctorCard(TrackerEngine eng, Dispatcher disp, Action onRefresh)
        {
            Border card = Theme.SectionCard(new Thickness(16, 13, 16, 13), new Thickness(0, 0, 0, 14), Theme.BlueBorder);
            StackPanel sp = new StackPanel();

            Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hl = new StackPanel();
            hl.Children.Add(new TextBlock { Text = "ENVIRONMENT & SYNC DOCTOR  ·  6-POINT SELF-CHECK", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
            string sub = _running ? "Running live WSL2, Docker, Disk, Git & Backup diagnostics..."
                : (_lastResults == null ? "Click 'Run Health Check' to verify WSL2 systemd, Docker, .wslconfig RAM cap, Disk, Git sync & Backups."
                : ("Last checked: " + _lastRunStamp + "  ·  " + _lastResults.Count(x => x.Status == "PASS") + "/" + _lastResults.Count + " Healthy"));
            hl.Children.Add(new TextBlock { Text = sub, FontSize = 11, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
            hdr.Children.Add(hl);

            Button runBtn = Theme.ActionButton(_running ? "Checking..." : "Run Health Check", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 12, 6, 11);
            runBtn.IsEnabled = !_running;
            runBtn.Click += delegate
            {
                if (_running) return;
                _running = true;
                if (onRefresh != null) onRefresh();
                ThreadPool.QueueUserWorkItem(delegate
                {
                    List<DoctorCheckItem> res = RunAllChecks(eng);
                    disp.BeginInvoke(new Action(delegate
                    {
                        _lastResults = res;
                        _lastRunStamp = DateTime.Now.ToString("HH:mm:ss");
                        _running = false;
                        if (onRefresh != null) onRefresh();
                    }));
                });
            };
            Grid.SetColumn(runBtn, 1);
            hdr.Children.Add(runBtn);
            sp.Children.Add(hdr);

            TextBlock fixMsg = new TextBlock { FontSize = 11, Foreground = Theme.GreenText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4), Visibility = Visibility.Collapsed };
            sp.Children.Add(fixMsg);

            if (_lastResults != null)
            {
                for (int i = 0; i < _lastResults.Count; i++)
                {
                    DoctorCheckItem it = _lastResults[i];
                    MediaBrush bg = it.Status == "PASS" ? Theme.GreenBg : (it.Status == "FAIL" ? Theme.DangerBg : Theme.WarnBg);
                    MediaBrush bd = it.Status == "PASS" ? Theme.GreenBorder : (it.Status == "FAIL" ? Theme.Danger : Theme.Warn);
                    MediaBrush fg = it.Status == "PASS" ? Theme.GreenText : (it.Status == "FAIL" ? Theme.Danger : Theme.Warn);

                    Border row = new Border { Background = Theme.PanelSoft, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 0, 0, 5) };
                    Grid rg = new Grid();
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(56) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    Border pill = new Border { Background = bg, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(4), Padding = new Thickness(5, 2, 5, 2), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    pill.Child = new TextBlock { Text = it.Status, FontSize = 9.2, FontWeight = FontWeights.Bold, Foreground = fg };
                    rg.Children.Add(pill);

                    StackPanel mid = new StackPanel { Margin = new Thickness(6, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
                    mid.Children.Add(new TextBlock { Text = it.Name, FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
                    mid.Children.Add(new TextBlock { Text = it.Detail, FontSize = 10.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                    Grid.SetColumn(mid, 1);
                    rg.Children.Add(mid);

                    if (!string.IsNullOrEmpty(it.FixLabel) && !string.IsNullOrEmpty(it.FixKey))
                    {
                        Button fb = Theme.ActionButton(it.FixLabel, Theme.Card, Theme.Sky, Theme.Sky, 9, 4, 10.2);
                        fb.VerticalAlignment = VerticalAlignment.Center;
                        string capKey = it.FixKey;
                        fb.Click += delegate
                        {
                            fb.IsEnabled = false;
                            fixMsg.Visibility = Visibility.Visible;
                            fixMsg.Text = "Applying auto-fix (" + capKey + ")...";
                            ThreadPool.QueueUserWorkItem(delegate
                            {
                                string msg = ApplyFix(eng, capKey);
                                List<DoctorCheckItem> refreshed = RunAllChecks(eng);
                                disp.BeginInvoke(new Action(delegate
                                {
                                    _lastResults = refreshed;
                                    _lastRunStamp = DateTime.Now.ToString("HH:mm:ss");
                                    fixMsg.Text = msg;
                                    if (onRefresh != null) onRefresh();
                                }));
                            });
                        };
                        Grid.SetColumn(fb, 2);
                        rg.Children.Add(fb);
                    }

                    row.Child = rg;
                    sp.Children.Add(row);
                }
            }

            card.Child = sp;
            return card;
        }

        private static string ApplyFix(TrackerEngine eng, string key)
        {
            try
            {
                if (key == "start_docker")
                {
                    int ec;
                    string res = QuickWsl("echo admin | sudo -S service docker start 2>&1 || systemctl start docker 2>&1", 12000, out ec);
                    return ec == 0 ? "Docker daemon started!" : ("Docker start output: " + res);
                }
                if (key == "cap_wsl")
                {
                    string wslCfg = IOPath.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".wslconfig");
                    string block = "[wsl2]\nmemory=6GB\nprocessors=4\nswap=2GB\nautoMemoryReclaim=gradual\n";
                    if (File.Exists(wslCfg))
                    {
                        string existing = File.ReadAllText(wslCfg);
                        if (existing.IndexOf("[wsl2]", StringComparison.OrdinalIgnoreCase) < 0)
                            File.AppendAllText(wslCfg, "\n" + block);
                        else if (existing.IndexOf("memory=", StringComparison.OrdinalIgnoreCase) < 0)
                            File.AppendAllText(wslCfg, "\nmemory=6GB\n");
                    }
                    else
                    {
                        File.WriteAllText(wslCfg, block);
                    }
                    return "Updated " + wslCfg + " with 6GB memory cap (applies on next wsl --shutdown).";
                }
                if (key == "git_push")
                {
                    return eng.SyncStudyNotesToGit();
                }
                if (key == "backup_now")
                {
                    eng.SaveState();
                    return "Created fresh local snapshot in desktop-app/backups/!";
                }
            }
            catch (Exception ex)
            {
                return "Fix failed: " + ex.Message;
            }
            return "Done.";
        }
    }
}
