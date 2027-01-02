using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using MediaBrush = System.Windows.Media.Brush;
using MediaFontFamily = System.Windows.Media.FontFamily;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class StudySession
    {
        public string Id { get; set; }
        public string DateIso { get; set; }      // yyyy-MM-dd
        public string WeekId { get; set; }       // W01..W48
        public string MonthKey { get; set; }     // yyyy-MM
        public string Category { get; set; }     // Video, Lab, Recall, English, Project, Mock, Revision
        public string Topic { get; set; }        // hardware, networking, linux...
        public int Seconds { get; set; }
        public string StartedUtcIso { get; set; }
        public string EndedUtcIso { get; set; }
        public string Note { get; set; }

        public StudySession()
        {
            Id = "";
            DateIso = "";
            WeekId = "W01";
            MonthKey = "";
            Category = "Lab";
            Topic = "general";
            StartedUtcIso = "";
            EndedUtcIso = "";
            Note = "";
        }
    }

    public class FocusTimerState
    {
        public string Label { get; set; }
        public string Category { get; set; }
        public string Topic { get; set; }
        public int PresetMins { get; set; }
        public int RemainingSec { get; set; }
        public bool WasRunning { get; set; }
        public string ActiveSessionId { get; set; }
        public string LastSavedUtcIso { get; set; }
        public string RecoveredNotice { get; set; }

        public FocusTimerState()
        {
            Label = "Hands-On Lab";
            Category = "Lab";
            Topic = "networking";
            PresetMins = 45;
            RemainingSec = 45 * 60;
            WasRunning = false;
            ActiveSessionId = "";
            LastSavedUtcIso = "";
            RecoveredNotice = "";
        }
    }

    public class CategoryPreset
    {
        public string Key { get; set; }
        public string Label { get; set; }
        public int DefaultMins { get; set; }
        public string ColorHex { get; set; }
    }

    public class StudySummary
    {
        public int TodaySec { get; set; }
        public int WeekSec { get; set; }
        public int MonthSec { get; set; }
        public int TotalSec { get; set; }
        public int AvgDaily7dSec { get; set; }
        public int BestDaySec { get; set; }
        public string BestDayIso { get; set; }
        public int StreakDays { get; set; }
        public int SessionCount { get; set; }
        public Dictionary<string, int> TodayByCat { get; set; }
        public Dictionary<string, int> TotalByCat { get; set; }
        public List<KeyValuePair<string, int>> TopicRanking { get; set; }
        public List<KeyValuePair<string, int>> Last14Days { get; set; }
        public List<KeyValuePair<string, int>> WeeklyTotals { get; set; }
        public List<KeyValuePair<string, int>> MonthlyTotals { get; set; }

        public StudySummary()
        {
            TodayByCat = new Dictionary<string, int>();
            TotalByCat = new Dictionary<string, int>();
            TopicRanking = new List<KeyValuePair<string, int>>();
            Last14Days = new List<KeyValuePair<string, int>>();
            WeeklyTotals = new List<KeyValuePair<string, int>>();
            MonthlyTotals = new List<KeyValuePair<string, int>>();
            BestDayIso = "";
        }
    }

    public static class StudyAnalyticsEngine
    {
        public static readonly CategoryPreset[] Presets = new CategoryPreset[] {
            new CategoryPreset { Key = "Video",    Label = "Video Block",  DefaultMins = 60, ColorHex = "#38BDF8" },
            new CategoryPreset { Key = "Lab",      Label = "Hands-On Lab", DefaultMins = 45, ColorHex = "#34D399" },
            new CategoryPreset { Key = "Recall",   Label = "D+1 Recall",   DefaultMins = 15, ColorHex = "#FBBF24" },
            new CategoryPreset { Key = "English",  Label = "English",      DefaultMins = 20, ColorHex = "#A78BFA" },
            new CategoryPreset { Key = "Project",  Label = "Project",      DefaultMins = 90, ColorHex = "#FB923C" },
            new CategoryPreset { Key = "Mock",     Label = "Mock Exam",    DefaultMins = 60, ColorHex = "#F87171" },
            new CategoryPreset { Key = "Revision", Label = "Revision",     DefaultMins = 30, ColorHex = "#60A5FA" }
        };

        public static CategoryPreset FindPreset(string cat)
        {
            for (int i = 0; i < Presets.Length; i++)
                if (string.Equals(Presets[i].Key, cat, StringComparison.OrdinalIgnoreCase)) return Presets[i];
            return Presets[1]; // Lab fallback
        }

        public static string FmtDuration(int seconds)
        {
            if (seconds < 0) seconds = 0;
            int h = seconds / 3600;
            int m = (seconds % 3600) / 60;
            int s = seconds % 60;
            if (h > 0) return h + "h " + m.ToString("00") + "m";
            if (m > 0) return m + "m " + (s > 0 && seconds < 300 ? (s + "s") : "");
            return s + "s";
        }

        public static string FmtCompact(int seconds)
        {
            if (seconds <= 0) return "0m";
            int h = seconds / 3600;
            int m = (seconds % 3600) / 60;
            if (h > 0) return h + "h" + m.ToString("00");
            return Math.Max(1, m) + "m";
        }

        public static void EnsureStateLists(ProgressState st)
        {
            if (st == null) return;
            if (st.StudySessions == null) st.StudySessions = new List<StudySession>();
            if (st.ActiveTimer == null) st.ActiveTimer = new FocusTimerState();
        }

        public static StudySession EnsureActiveSession(TrackerEngine eng, FocusTimerState t)
        {
            EnsureStateLists(eng.State);
            string todayIso = DateTime.Today.ToString("yyyy-MM-dd");
            if (!string.IsNullOrEmpty(t.ActiveSessionId))
            {
                StudySession existing = eng.State.StudySessions.FirstOrDefault(s => s.Id == t.ActiveSessionId);
                if (existing != null && existing.DateIso == todayIso && existing.Category == t.Category && existing.Topic == t.Topic)
                    return existing;
            }
            WeekDef wk = eng.CurrentWeek();
            StudySession fresh = new StudySession
            {
                Id = "s_" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
                DateIso = todayIso,
                WeekId = wk != null ? wk.Id : "W01",
                MonthKey = DateTime.Today.ToString("yyyy-MM"),
                Category = string.IsNullOrEmpty(t.Category) ? "Lab" : t.Category,
                Topic = string.IsNullOrEmpty(t.Topic) ? "general" : t.Topic,
                Seconds = 0,
                StartedUtcIso = DateTime.UtcNow.ToString("o"),
                EndedUtcIso = DateTime.UtcNow.ToString("o"),
                Note = t.Label
            };
            eng.State.StudySessions.Add(fresh);
            t.ActiveSessionId = fresh.Id;
            return fresh;
        }

        public static void AddManualSession(TrackerEngine eng, string category, string topic, int minutes, string dateIso, string note)
        {
            if (minutes <= 0) return;
            EnsureStateLists(eng.State);
            DateTime dt;
            if (!DateTime.TryParse(dateIso, out dt)) dt = DateTime.Today;
            WeekDef wk = eng.CurrentWeek();
            eng.State.StudySessions.Add(new StudySession
            {
                Id = "m_" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
                DateIso = dt.ToString("yyyy-MM-dd"),
                WeekId = wk != null ? wk.Id : "W01",
                MonthKey = dt.ToString("yyyy-MM"),
                Category = string.IsNullOrEmpty(category) ? "Lab" : category,
                Topic = string.IsNullOrEmpty(topic) ? "general" : topic,
                Seconds = minutes * 60,
                StartedUtcIso = dt.ToString("yyyy-MM-dd") + "T08:00:00Z",
                EndedUtcIso = dt.ToString("yyyy-MM-dd") + "T08:00:00Z",
                Note = string.IsNullOrEmpty(note) ? "Manual / offline log" : note
            });
            eng.SaveState();
        }

        public static void DeleteSession(TrackerEngine eng, string sessionId)
        {
            EnsureStateLists(eng.State);
            eng.State.StudySessions.RemoveAll(s => s.Id == sessionId);
            if (eng.State.ActiveTimer.ActiveSessionId == sessionId) eng.State.ActiveTimer.ActiveSessionId = "";
            eng.SaveState();
        }

        public static StudySummary ComputeSummary(TrackerEngine eng)
        {
            EnsureStateLists(eng.State);
            StudySummary sum = new StudySummary();
            List<StudySession> list = eng.State.StudySessions;
            sum.SessionCount = list.Count;
            string todayIso = DateTime.Today.ToString("yyyy-MM-dd");
            string monthKey = DateTime.Today.ToString("yyyy-MM");
            WeekDef curWk = eng.CurrentWeek();
            string wkId = curWk != null ? curWk.Id : "W01";

            Dictionary<string, int> byDay = new Dictionary<string, int>();
            Dictionary<string, int> byWeek = new Dictionary<string, int>();
            Dictionary<string, int> byMonth = new Dictionary<string, int>();
            Dictionary<string, int> byTopic = new Dictionary<string, int>();

            for (int i = 0; i < list.Count; i++)
            {
                StudySession s = list[i];
                if (s == null || s.Seconds <= 0) continue;
                sum.TotalSec += s.Seconds;

                if (!string.IsNullOrEmpty(s.DateIso))
                {
                    if (!byDay.ContainsKey(s.DateIso)) byDay[s.DateIso] = 0;
                    byDay[s.DateIso] += s.Seconds;
                }
                if (s.DateIso == todayIso)
                {
                    sum.TodaySec += s.Seconds;
                    string ck = string.IsNullOrEmpty(s.Category) ? "Lab" : s.Category;
                    if (!sum.TodayByCat.ContainsKey(ck)) sum.TodayByCat[ck] = 0;
                    sum.TodayByCat[ck] += s.Seconds;
                }
                if (s.WeekId == wkId) sum.WeekSec += s.Seconds;
                if (s.MonthKey == monthKey) sum.MonthSec += s.Seconds;

                string cat = string.IsNullOrEmpty(s.Category) ? "Lab" : s.Category;
                if (!sum.TotalByCat.ContainsKey(cat)) sum.TotalByCat[cat] = 0;
                sum.TotalByCat[cat] += s.Seconds;

                string tp = string.IsNullOrEmpty(s.Topic) ? "general" : s.Topic;
                if (!byTopic.ContainsKey(tp)) byTopic[tp] = 0;
                byTopic[tp] += s.Seconds;

                string wk = string.IsNullOrEmpty(s.WeekId) ? "W01" : s.WeekId;
                if (!byWeek.ContainsKey(wk)) byWeek[wk] = 0;
                byWeek[wk] += s.Seconds;

                string mk = string.IsNullOrEmpty(s.MonthKey) ? monthKey : s.MonthKey;
                if (!byMonth.ContainsKey(mk)) byMonth[mk] = 0;
                byMonth[mk] += s.Seconds;
            }

            // 14-day series & 7d avg
            int sum7 = 0;
            for (int d = 13; d >= 0; d--)
            {
                string iso = DateTime.Today.AddDays(-d).ToString("yyyy-MM-dd");
                int sec = byDay.ContainsKey(iso) ? byDay[iso] : 0;
                sum.Last14Days.Add(new KeyValuePair<string, int>(iso, sec));
                if (d < 7) sum7 += sec;
            }
            sum.AvgDaily7dSec = sum7 / 7;

            foreach (KeyValuePair<string, int> kv in byDay)
            {
                if (kv.Value > sum.BestDaySec) { sum.BestDaySec = kv.Value; sum.BestDayIso = kv.Key; }
            }

            // Focus streak (consecutive days >= 15 min logged, allowing today to still be in progress)
            int streak = 0;
            DateTime cursor = DateTime.Today;
            int todayS = byDay.ContainsKey(todayIso) ? byDay[todayIso] : 0;
            if (todayS < 900) cursor = cursor.AddDays(-1);
            for (int g = 0; g < 365; g++)
            {
                string iso = cursor.ToString("yyyy-MM-dd");
                if (byDay.ContainsKey(iso) && byDay[iso] >= 900) { streak++; cursor = cursor.AddDays(-1); }
                else break;
            }
            sum.StreakDays = streak;

            sum.TopicRanking = byTopic.OrderByDescending(kv => kv.Value).ToList();
            sum.WeeklyTotals = byWeek.OrderByDescending(kv => kv.Key).ToList();
            sum.MonthlyTotals = byMonth.OrderByDescending(kv => kv.Key).ToList();
            return sum;
        }

        public static string ExportCsv(TrackerEngine eng)
        {
            EnsureStateLists(eng.State);
            string outPath = IOPath.Combine(eng.RepoRoot, "desktop-app", "backups", "study-time-export-" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv");
            Directory.CreateDirectory(IOPath.GetDirectoryName(outPath));
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Date,Week,Month,Category,Topic,Seconds,Minutes,Note");
            List<StudySession> rows = eng.State.StudySessions.OrderByDescending(s => s.DateIso).ThenByDescending(s => s.StartedUtcIso).ToList();
            for (int i = 0; i < rows.Count; i++)
            {
                StudySession s = rows[i];
                string note = (s.Note ?? "").Replace("\"", "\"\"");
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5},{6:0.0},\"{7}\"",
                    s.DateIso, s.WeekId, s.MonthKey, s.Category, s.Topic, s.Seconds, s.Seconds / 60.0, note));
            }
            File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
            return outPath;
        }

        public static List<string> AvailableTopics()
        {
            List<string> topics = new List<string>();
            for (int i = 0; i < Catalog.Skills.Count; i++)
                topics.Add(Catalog.Skills[i].Slug);
            if (!topics.Contains("general")) topics.Add("general");
            return topics;
        }

        public static string BuildWeeklyRetroMarkdown(TrackerEngine eng)
        {
            EnsureStateLists(eng.State);
            StudySummary sum = ComputeSummary(eng);
            WeekDef wk = eng.CurrentWeek();
            PaceReport pace = eng.CurrentPace();

            int skillsDone = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                bool d;
                if (eng.State.Topics.TryGetValue(Catalog.Skills[i].Slug, out d) && d) skillsDone++;
            }
            int weeksDone = eng.State.Weeks.Values.Count(v => v);
            int projDone = eng.State.Projects.Values.Count(v => v);
            int qaMastered = eng.State.MasteredQAs.Values.Count(v => v);
            int qaDue = eng.DueQaCount(true);
            int labsDone = 0;
            HashSet<string> labIds = new HashSet<string>();
            if (eng.State.LabsDone != null)
                foreach (KeyValuePair<string, bool> kv in eng.State.LabsDone) if (kv.Value) labIds.Add(kv.Key);
            if (eng.State.LabsMastery != null)
                foreach (KeyValuePair<string, string> kv in eng.State.LabsMastery) if (!string.IsNullOrEmpty(kv.Value)) labIds.Add(kv.Key);
            labsDone = labIds.Count;
            int vidsDone = eng.State.WatchedVideos.Values.Count(v => v);

            StringBuilder md = new StringBuilder();
            md.AppendLine("# Multi-Cloud & DevOps 2027 — Weekly Retro & Portfolio Summary");
            md.AppendLine();
            md.AppendLine("- **Generated:** " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " | **Active Week:** `" + wk.Id + "` — " + wk.Title);
            md.AppendLine("- **Schedule Health:** `" + PaceEngine.LevelBadge(pace.Overall) + "` (" + (pace.Headline ?? "") + ")");
            md.AppendLine("- **Study Streak:** **" + sum.StreakDays + " day(s)** | **Sessions Logged:** " + sum.SessionCount);
            md.AppendLine();
            md.AppendLine("## 1. Curriculum & Hands-On Scorecard");
            md.AppendLine("| Metric | Completed | Target |");
            md.AppendLine("|---|---|---|");
            md.AppendLine("| Core Skills | **" + skillsDone + "** | 35 |");
            md.AppendLine("| Weekly Modules | **" + weeksDone + "** | 48 |");
            md.AppendLine("| Hands-On Labs (P1–P12) | **" + labsDone + "** | 106 |");
            md.AppendLine("| Portfolio Projects | **" + projDone + "** | 18 |");
            md.AppendLine("| Senior Q&As Mastered | **" + qaMastered + "** (" + qaDue + " due/weak) | " + eng.TotalQaCount() + " |");
            md.AppendLine("| Videos Watched | **" + vidsDone + "** | — |");
            md.AppendLine();
            md.AppendLine("## 2. Study Time Breakdown");
            md.AppendLine("- **Today:** " + FmtDuration(sum.TodaySec) + " | **This Week (7d):** " + FmtDuration(sum.WeekSec) + " | **This Month (30d):** " + FmtDuration(sum.MonthSec) + " | **All-Time:** " + FmtDuration(sum.TotalSec));
            if (sum.TotalByCat.Count > 0)
            {
                md.AppendLine();
                md.AppendLine("| Category | Total Time |");
                md.AppendLine("|---|---|");
                foreach (KeyValuePair<string, int> kv in sum.TotalByCat.OrderByDescending(x => x.Value))
                    md.AppendLine("| " + kv.Key + " | " + FmtDuration(kv.Value) + " |");
            }
            if (sum.TopicRanking.Count > 0)
            {
                md.AppendLine();
                md.AppendLine("### Top Topics Studied");
                for (int i = 0; i < Math.Min(6, sum.TopicRanking.Count); i++)
                    md.AppendLine((i + 1) + ". `" + sum.TopicRanking[i].Key + "` — " + FmtDuration(sum.TopicRanking[i].Value));
            }
            if (pace.CatchUps != null && pace.CatchUps.Count > 0)
            {
                md.AppendLine();
                md.AppendLine("## 3. Zero-Skip Catch-Up Priorities");
                for (int i = 0; i < Math.Min(5, pace.CatchUps.Count); i++)
                    md.AppendLine("- [" + pace.CatchUps[i].Category + "] **" + pace.CatchUps[i].Title + "** — " + pace.CatchUps[i].Detail);
            }
            md.AppendLine();
            md.AppendLine("## 4. LinkedIn / GitHub Progress Blurb");
            md.AppendLine("> Multi-Cloud & DevOps 2027 (" + wk.Id + "): Logged **" + FmtDuration(sum.WeekSec) + "** this week (" + FmtDuration(sum.TotalSec) + " total), completed **" + labsDone + "/106** live WSL2 SRE incident labs, **" + skillsDone + "/35** core skills, and mastered **" + qaMastered + "** senior interview Q&As. Repo: https://github.com/imranshs08/multicloud-devops-2027");
            return md.ToString();
        }

        public static string SaveWeeklyRetroMarkdown(TrackerEngine eng)
        {
            string dir = IOPath.Combine(eng.RepoRoot, "01-Roadmap", "weekly-retros");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string path = IOPath.Combine(dir, "retro-" + DateTime.Today.ToString("yyyy-MM-dd") + ".md");
            File.WriteAllText(path, BuildWeeklyRetroMarkdown(eng), new UTF8Encoding(false));
            return path;
        }

        private static string JsEsc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
        }

        // Public-repo-safe live stats mirror for GitHub Pages (index.html) & Android companion app!
        public static bool WriteLiveStatsJs(TrackerEngine eng)
        {
            try
            {
                EnsureStateLists(eng.State);
                StudySummary sum = ComputeSummary(eng);
                WeekDef wk = eng.CurrentWeek();
                PaceReport pace = eng.CurrentPace();

                int skillsDone = 0;
                for (int i = 0; i < Catalog.Skills.Count; i++)
                {
                    bool d;
                    if (eng.State.Topics.TryGetValue(Catalog.Skills[i].Slug, out d) && d) skillsDone++;
                }
                int weeksDone = eng.State.Weeks.Values.Count(v => v);
                int projDone = eng.State.Projects.Values.Count(v => v);
                int qaMastered = eng.State.MasteredQAs.Values.Count(v => v);
                int qaDue = eng.DueQaCount(true);
                HashSet<string> labIds = new HashSet<string>();
                if (eng.State.LabsDone != null)
                    foreach (KeyValuePair<string, bool> kv in eng.State.LabsDone) if (kv.Value) labIds.Add(kv.Key);
                if (eng.State.LabsMastery != null)
                    foreach (KeyValuePair<string, string> kv in eng.State.LabsMastery) if (!string.IsNullOrEmpty(kv.Value)) labIds.Add(kv.Key);
                int vidsDone = eng.State.WatchedVideos.Values.Count(v => v);

                StringBuilder js = new StringBuilder();
                js.AppendLine("// Auto-generated by DevOps2027Tracker (public study metrics only — zero secrets/paths).");
                js.AppendLine("window.LIVE_STATS = {");
                js.AppendLine("  updatedAt: \"" + JsEsc(DateTime.Now.ToString("yyyy-MM-dd HH:mm")) + "\",");
                js.AppendLine("  activeWeek: \"" + JsEsc(wk.Id) + "\",");
                js.AppendLine("  activeWeekTitle: \"" + JsEsc(wk.Title) + "\",");
                js.AppendLine("  paceLevel: \"" + JsEsc(PaceEngine.LevelBadge(pace.Overall)) + "\",");
                js.AppendLine("  skillsDone: " + skillsDone + ", skillsTotal: 35,");
                js.AppendLine("  weeksDone: " + weeksDone + ", weeksTotal: 48,");
                js.AppendLine("  projectsDone: " + projDone + ", projectsTotal: 18,");
                js.AppendLine("  labsDone: " + labIds.Count + ", labsTotal: 106,");
                js.AppendLine("  qaMastered: " + qaMastered + ", qaDue: " + qaDue + ", qaTotal: " + eng.TotalQaCount() + ",");
                js.AppendLine("  videosWatched: " + vidsDone + ",");
                js.AppendLine("  todayMinutes: " + (sum.TodaySec / 60) + ", weekMinutes: " + (sum.WeekSec / 60) + ", monthMinutes: " + (sum.MonthSec / 60) + ", totalMinutes: " + (sum.TotalSec / 60) + ",");
                js.AppendLine("  streakDays: " + sum.StreakDays + ", sessionCount: " + sum.SessionCount);
                js.AppendLine("};");

                string path = IOPath.Combine(eng.RepoRoot, "data", "live-stats.js");
                string dir = IOPath.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string nextContent = js.ToString();
                if (File.Exists(path) && File.ReadAllText(path, Encoding.UTF8) == nextContent) return false;
                File.WriteAllText(path, nextContent, new UTF8Encoding(false));
                return true;
            }
            catch { return false; }
        }
    }

    public static class StudyAnalyticsUI
    {
        public static UIElement BuildFocusTimerCard(
            TrackerEngine eng, AppHost host, Action onRefresh, Action onOpenAnalytics, out TextBlock readoutOut)
        {
            StudyAnalyticsEngine.EnsureStateLists(eng.State);
            FocusTimerState st = eng.State.ActiveTimer;
            StudySummary sum = StudyAnalyticsEngine.ComputeSummary(eng);
            CategoryPreset curP = StudyAnalyticsEngine.FindPreset(st.Category);
            MediaBrush catBrush = Theme.BrushHex(curP.ColorHex);
            bool isWknd = (DateTime.Today.DayOfWeek == DayOfWeek.Saturday || DateTime.Today.DayOfWeek == DayOfWeek.Sunday);
            int targetSec = (isWknd ? 5 : 2) * 3600;
            int totalPresetSec = Math.Max(60, st.PresetMins * 60);
            double timerPct = Math.Max(0, Math.Min(100, ((totalPresetSec - st.RemainingSec) * 100.0) / totalPresetSec));

            Border card = Theme.SectionCard(new Thickness(15, 13, 15, 13), new Thickness(0, 0, 0, 12), host.TimerRunning ? Theme.Warn : Theme.BorderStrong);
            StackPanel sp = new StackPanel();

            // Header
            Grid hdr = new Grid();
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hdr.Children.Add(new TextBlock
            {
                Text = "FOCUS TIMER  ·  " + st.Category.ToUpperInvariant() + "  ·  " + st.Topic.ToUpperInvariant(),
                FontSize = 9.8,
                FontWeight = FontWeights.Bold,
                Foreground = catBrush,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            });
            Border pill = Theme.Pill(host.TimerRunning ? "RUNNING" : (st.RemainingSec < totalPresetSec ? "PAUSED" : "READY"),
                host.TimerRunning ? Theme.WarnBg : Theme.Card,
                host.TimerRunning ? Theme.Warn : Theme.Border,
                host.TimerRunning ? Theme.Warn : Theme.Muted, 9);
            Grid.SetColumn(pill, 1); hdr.Children.Add(pill);
            sp.Children.Add(hdr);

            // Crash-recovery notice banner
            if (!string.IsNullOrEmpty(st.RecoveredNotice))
            {
                Border rec = new Border { Background = Theme.BrushArgb(255, 42, 33, 14), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 6, 0, 0) };
                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.Children.Add(new TextBlock { Text = st.RecoveredNotice, FontSize = 10.2, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
                Button dis = Theme.ActionButton("×", Theme.Card, Theme.Border, Theme.Muted, 6, 1, 10);
                dis.Click += delegate { st.RecoveredNotice = ""; eng.SaveStateQuiet(); onRefresh(); };
                Grid.SetColumn(dis, 1); rg.Children.Add(dis);
                rec.Child = rg;
                sp.Children.Add(rec);
            }

            // Countdown + Today Accumulated Total
            Grid mainRow = new Grid { Margin = new Thickness(0, 6, 0, 5) };
            mainRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            mainRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            TextBlock tRead = new TextBlock
            {
                Text = host.TimerText,
                FontFamily = new MediaFontFamily("Consolas"),
                FontSize = 34,
                FontWeight = FontWeights.Bold,
                Foreground = host.TimerRunning ? Theme.Warn : Theme.BlueText,
                VerticalAlignment = VerticalAlignment.Center
            };
            readoutOut = tRead;
            mainRow.Children.Add(tRead);

            StackPanel totRight = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            totRight.Children.Add(new TextBlock { Text = "TODAY STUDIED", FontSize = 8.8, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, HorizontalAlignment = HorizontalAlignment.Right });
            totRight.Children.Add(new TextBlock { Text = StudyAnalyticsEngine.FmtDuration(sum.TodaySec), FontSize = 15, FontWeight = FontWeights.ExtraBold, Foreground = sum.TodaySec >= targetSec ? Theme.Green : Theme.Sky, HorizontalAlignment = HorizontalAlignment.Right });
            totRight.Children.Add(new TextBlock { Text = "Target: " + (isWknd ? "5h" : "2h") + "  ·  Wk: " + StudyAnalyticsEngine.FmtCompact(sum.WeekSec), FontSize = 9.5, Foreground = Theme.Muted, HorizontalAlignment = HorizontalAlignment.Right });
            Grid.SetColumn(totRight, 1); mainRow.Children.Add(totRight);
            sp.Children.Add(mainRow);

            Border pBar = Theme.ProgressBar(timerPct, host.TimerRunning ? Theme.Warn : catBrush, 5);
            pBar.Margin = new Thickness(0, 0, 0, 8);
            sp.Children.Add(pBar);

            // Category Selector Pills
            WrapPanel catRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 7) };
            for (int i = 0; i < StudyAnalyticsEngine.Presets.Length; i++)
            {
                CategoryPreset cp = StudyAnalyticsEngine.Presets[i];
                bool act = string.Equals(st.Category, cp.Key, StringComparison.OrdinalIgnoreCase);
                MediaBrush cb = Theme.BrushHex(cp.ColorHex);
                Button b = Theme.ActionButton(cp.Key + " " + cp.DefaultMins + "m",
                    act ? Theme.BrushHex("#13233D") : Theme.Card,
                    act ? cb : Theme.Border,
                    act ? cb : Theme.Muted, 7, 3, 9.8);
                b.Margin = new Thickness(0, 0, 4, 4);
                b.Click += delegate
                {
                    host.SetTimerCategory(cp.Key, cp.DefaultMins, cp.Label, st.Topic);
                    onRefresh();
                };
                catRow.Children.Add(b);
            }
            sp.Children.Add(catRow);

            // Topic Picker + Analytics Jump
            Grid topRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topRow.Children.Add(new TextBlock { Text = "Topic: ", FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center });
            ComboBox topicCb = new ComboBox { Height = 25, FontSize = 10.8, Margin = new Thickness(4, 0, 6, 0) };
            List<string> topics = StudyAnalyticsEngine.AvailableTopics();
            for (int ti = 0; ti < topics.Count; ti++) topicCb.Items.Add(topics[ti]);
            topicCb.SelectedItem = topics.Contains(st.Topic) ? st.Topic : topics[0];
            topicCb.SelectionChanged += delegate
            {
                if (topicCb.SelectedItem == null) return;
                host.SetTimerTopic(topicCb.SelectedItem.ToString());
                onRefresh();
            };
            Grid.SetColumn(topicCb, 1); topRow.Children.Add(topicCb);

            Button statsBtn = Theme.ActionButton("Analytics →", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 3, 10);
            statsBtn.Click += delegate { if (onOpenAnalytics != null) onOpenAnalytics(); };
            Grid.SetColumn(statsBtn, 2); topRow.Children.Add(statsBtn);
            sp.Children.Add(topRow);

            // Main Timer Action Buttons
            Grid ctrls = new Grid();
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.65, GridUnitType.Star) });
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.75, GridUnitType.Star) });
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(5) });
            ctrls.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.8, GridUnitType.Star) });

            bool isPartial = (st.RemainingSec < totalPresetSec && st.RemainingSec > 0);
            string goTxt = host.TimerRunning ? "Pause" : (isPartial ? "Resume" : "Start");
            Button goBtn = Theme.ActionButton(goTxt, host.TimerRunning ? Theme.WarnBg : Theme.GreenBg, host.TimerRunning ? Theme.Warn : Theme.GreenBorder, host.TimerRunning ? Theme.Warn : Theme.GreenText, 8, 6, 11.2);
            goBtn.Click += delegate { host.ToggleTimer(); onRefresh(); };
            Button p5Btn = Theme.ActionButton("+5m", Theme.Card, Theme.Border, Theme.Sky, 4, 6, 10.5);
            p5Btn.Click += delegate { host.ExtendTimer(5); onRefresh(); };
            Button finBtn = Theme.ActionButton("Finish", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 4, 6, 10.5);
            finBtn.ToolTip = "Complete & lock current session, reset countdown cleanly";
            finBtn.Click += delegate { host.FinishCurrentBlock(); onRefresh(); };
            Button rstBtn = Theme.ActionButton("Reset", Theme.Card, Theme.Border, Theme.Muted, 4, 6, 10.5);
            rstBtn.Click += delegate { host.ResetTimer(); onRefresh(); };

            Grid.SetColumn(goBtn, 0); Grid.SetColumn(p5Btn, 2); Grid.SetColumn(finBtn, 4); Grid.SetColumn(rstBtn, 6);
            ctrls.Children.Add(goBtn); ctrls.Children.Add(p5Btn); ctrls.Children.Add(finBtn); ctrls.Children.Add(rstBtn);
            sp.Children.Add(ctrls);

            // Pomodoro Break Row (does NOT inflate logged study hours!)
            WrapPanel brkRow = new WrapPanel { Margin = new Thickness(0, 7, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            brkRow.Children.Add(new TextBlock { Text = host.IsBreakMode ? "BREAK ACTIVE: " : "POMODORO BREAK: ", FontSize = 9.2, FontWeight = FontWeights.Bold, Foreground = host.IsBreakMode ? Theme.Green : Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) });
            Button b5 = Theme.ActionButton("5m Break", host.IsBreakMode ? Theme.GreenBg : Theme.Card, host.IsBreakMode ? Theme.GreenBorder : Theme.Border, Theme.GreenText, 7, 2, 9.8);
            b5.Margin = new Thickness(0, 0, 4, 0);
            b5.ToolTip = "Start a 5-minute Pomodoro recharge countdown (never inflates study hours)";
            b5.Click += delegate { host.StartBreak(5); onRefresh(); };
            brkRow.Children.Add(b5);
            Button b10 = Theme.ActionButton("10m Break", Theme.Card, Theme.Border, Theme.Sky, 7, 2, 9.8);
            b10.ToolTip = "Start a 10-minute weekend sprint break countdown";
            b10.Click += delegate { host.StartBreak(10); onRefresh(); };
            brkRow.Children.Add(b10);
            sp.Children.Add(brkRow);

            // Live Today Category Chips
            if (sum.TodayByCat.Count > 0)
            {
                WrapPanel tc = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
                foreach (KeyValuePair<string, int> kv in sum.TodayByCat.OrderByDescending(x => x.Value))
                {
                    CategoryPreset cp = StudyAnalyticsEngine.FindPreset(kv.Key);
                    Border chip = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.BrushHex(cp.ColorHex), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 2, 6, 2), Margin = new Thickness(0, 0, 4, 3) };
                    chip.Child = new TextBlock { Text = kv.Key + ": " + StudyAnalyticsEngine.FmtCompact(kv.Value), FontSize = 9.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.BrushHex(cp.ColorHex) };
                    tc.Children.Add(chip);
                }
                sp.Children.Add(tc);
            }

            // Quick Offline Log Expander
            Expander manExp = new Expander
            {
                Header = "+ Log offline / mobile study minutes",
                FontSize = 10.2,
                Foreground = Theme.Muted,
                Margin = new Thickness(0, 6, 0, 0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            WrapPanel mw = new WrapPanel { Margin = new Thickness(0, 5, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            TextBox minsIn = new TextBox { Text = "30", Width = 44, FontSize = 11, Padding = new Thickness(5, 3, 5, 3), Margin = new Thickness(0, 0, 5, 3) };
            TextBox noteIn = new TextBox { Text = "Mobile / offline", Width = 128, FontSize = 11, Padding = new Thickness(5, 3, 5, 3), Margin = new Thickness(0, 0, 5, 3) };
            Button logBtn = Theme.ActionButton("Log", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 9, 3, 10.5);
            logBtn.Margin = new Thickness(0, 0, 0, 3);
            logBtn.Click += delegate
            {
                int mins;
                if (!int.TryParse(minsIn.Text.Trim(), out mins) || mins < 1) return;
                StudyAnalyticsEngine.AddManualSession(eng, st.Category, st.Topic, mins, DateTime.Today.ToString("yyyy-MM-dd"), noteIn.Text.Trim());
                onRefresh();
            };
            mw.Children.Add(new TextBlock { Text = "Min: ", FontSize = 10.2, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center });
            mw.Children.Add(minsIn);
            mw.Children.Add(noteIn);
            mw.Children.Add(logBtn);
            manExp.Content = mw;
            sp.Children.Add(manExp);

            card.Child = sp;
            return card;
        }

        public static UIElement BuildAnalyticsTab(TrackerEngine eng, Action onRefresh, Action<string> onOpenTopicDoc)
        {
            StudyAnalyticsEngine.EnsureStateLists(eng.State);
            StudySummary sum = StudyAnalyticsEngine.ComputeSummary(eng);
            StackPanel root = new StackPanel();
            bool isWknd = (DateTime.Today.DayOfWeek == DayOfWeek.Saturday || DateTime.Today.DayOfWeek == DayOfWeek.Sunday);
            int todayTarget = (isWknd ? 5 : 2) * 3600;

            // Header bar
            Border topBar = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 12, 16, 12), Margin = new Thickness(0, 0, 0, 12) };
            Grid tg = new Grid();
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel tl = new StackPanel();
            tl.Children.Add(new TextBlock { Text = "STUDY TIME & ENTERPRISE ANALYTICS  ·  CRASH-SAFE AUTO-TRACKING (5s FLUSH)", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
            tl.Children.Add(new TextBlock { Text = "Accumulates every focused second across Day, Week, Month, Category & Topic — survives abrupt closes & power loss!", FontSize = 11.2, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
            tg.Children.Add(tl);

            WrapPanel actBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };

            Button copyRetroBtn = Theme.ActionButton("Copy Weekly Retro (MD)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 11, 6, 11);
            copyRetroBtn.Margin = new Thickness(0, 0, 6, 0);
            copyRetroBtn.ToolTip = "Copies a ready-to-paste Markdown retro & LinkedIn/GitHub progress blurb to your clipboard";
            copyRetroBtn.Click += delegate
            {
                try
                {
                    Clipboard.SetText(StudyAnalyticsEngine.BuildWeeklyRetroMarkdown(eng));
                    copyRetroBtn.Content = "Copied Retro!";
                    System.Windows.Threading.DispatcherTimer rt = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1600) };
                    rt.Tick += delegate { rt.Stop(); copyRetroBtn.Content = "Copy Weekly Retro (MD)"; };
                    rt.Start();
                }
                catch { }
            };
            actBtns.Children.Add(copyRetroBtn);

            Button saveRetroBtn = Theme.ActionButton("Save Retro .md", Theme.Card, Theme.Indigo, Theme.Indigo, 11, 6, 11);
            saveRetroBtn.Margin = new Thickness(0, 0, 6, 0);
            saveRetroBtn.ToolTip = "Saves Markdown report to 01-Roadmap/weekly-retros/retro-YYYY-MM-DD.md";
            saveRetroBtn.Click += delegate
            {
                try
                {
                    string path = StudyAnalyticsEngine.SaveWeeklyRetroMarkdown(eng);
                    saveRetroBtn.Content = "Saved Retro!";
                    System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + path + "\"");
                }
                catch { }
            };
            actBtns.Children.Add(saveRetroBtn);

            Button csvBtn = Theme.ActionButton("Export CSV", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 6, 11);
            csvBtn.Click += delegate
            {
                try
                {
                    string path = StudyAnalyticsEngine.ExportCsv(eng);
                    csvBtn.Content = "Saved CSV!";
                    System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + path + "\"");
                }
                catch { }
            };
            actBtns.Children.Add(csvBtn);
            Grid.SetColumn(actBtns, 1); tg.Children.Add(actBtns);
            topBar.Child = tg;
            root.Children.Add(topBar);

            // 4 KPI Hero Cards
            UniformGrid kpis = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 12) };
            kpis.Children.Add(KpiCard("TODAY", StudyAnalyticsEngine.FmtDuration(sum.TodaySec), "Target: " + (isWknd ? "5h 00m" : "2h 00m"), Math.Min(100, sum.TodaySec * 100.0 / todayTarget), sum.TodaySec >= todayTarget ? Theme.Green : Theme.Sky));
            kpis.Children.Add(KpiCard("THIS WEEK", StudyAnalyticsEngine.FmtDuration(sum.WeekSec), "Target: 20h 00m", Math.Min(100, sum.WeekSec * 100.0 / (20 * 3600)), Theme.Indigo));
            kpis.Children.Add(KpiCard("THIS MONTH", StudyAnalyticsEngine.FmtDuration(sum.MonthSec), "Target: ~86h 00m", Math.Min(100, sum.MonthSec * 100.0 / (86 * 3600)), Theme.Warn));
            kpis.Children.Add(KpiCard("ALL-TIME TOTAL", StudyAnalyticsEngine.FmtDuration(sum.TotalSec), "Streak: " + sum.StreakDays + "d · Best: " + StudyAnalyticsEngine.FmtCompact(sum.BestDaySec), Math.Min(100, sum.TotalSec * 100.0 / (960 * 3600)), Theme.Green));
            root.Children.Add(kpis);

            // 14-Day Daily Bar Chart
            Border chartCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 12, 15, 12), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel chs = new StackPanel();
            chs.Children.Add(new TextBlock { Text = "LAST 14 DAYS — DAILY STUDY DURATION  (Green = hit target · Blue = in progress · Avg 7d: " + StudyAnalyticsEngine.FmtDuration(sum.AvgDaily7dSec) + ")", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 10) });
            int maxSec = Math.Max(5 * 3600, sum.Last14Days.Count > 0 ? sum.Last14Days.Max(x => x.Value) : 0);
            UniformGrid bars = new UniformGrid { Columns = 14, Height = 128 };
            for (int i = 0; i < sum.Last14Days.Count; i++)
            {
                KeyValuePair<string, int> d = sum.Last14Days[i];
                DateTime dt = DateTime.Parse(d.Key);
                bool wknd = (dt.DayOfWeek == DayOfWeek.Saturday || dt.DayOfWeek == DayOfWeek.Sunday);
                int tgt = (wknd ? 5 : 2) * 3600;
                double h = d.Value > 0 ? Math.Max(6, (d.Value * 86.0) / maxSec) : 3;
                MediaBrush col = d.Value >= tgt ? Theme.Green : (d.Value > 0 ? Theme.Sky : Theme.BrushHex("#1E293B"));

                StackPanel colSp = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(2, 0, 2, 0), ToolTip = d.Key + " (" + dt.ToString("ddd") + "): " + StudyAnalyticsEngine.FmtDuration(d.Value) + " / " + (wknd ? "5h" : "2h") };
                colSp.Children.Add(new TextBlock { Text = d.Value > 0 ? StudyAnalyticsEngine.FmtCompact(d.Value) : "", FontSize = 8.5, Foreground = Theme.Muted, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 2) });
                colSp.Children.Add(new Border { Height = h, Background = col, CornerRadius = new CornerRadius(4, 4, 0, 0) });
                colSp.Children.Add(new TextBlock { Text = dt.ToString("dd"), FontSize = 9, Foreground = d.Key == DateTime.Today.ToString("yyyy-MM-dd") ? Theme.Sky : Theme.Muted, FontWeight = d.Key == DateTime.Today.ToString("yyyy-MM-dd") ? FontWeights.Bold : FontWeights.Normal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 0) });
                colSp.Children.Add(new TextBlock { Text = dt.ToString("ddd").Substring(0, 1), FontSize = 8, Foreground = wknd ? Theme.Warn : Theme.Muted, HorizontalAlignment = HorizontalAlignment.Center });
                bars.Children.Add(colSp);
            }
            chs.Children.Add(bars);
            chartCard.Child = chs;
            root.Children.Add(chartCard);

            // 2-Column: Category Breakdown + Topic Leaderboard
            Grid mid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border catCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 12, 15, 12) };
            StackPanel catSp = new StackPanel();
            catSp.Children.Add(new TextBlock { Text = "CATEGORY BREAKDOWN (ALL-TIME)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 9) });
            for (int i = 0; i < StudyAnalyticsEngine.Presets.Length; i++)
            {
                CategoryPreset cp = StudyAnalyticsEngine.Presets[i];
                int sec = sum.TotalByCat.ContainsKey(cp.Key) ? sum.TotalByCat[cp.Key] : 0;
                double pct = sum.TotalSec > 0 ? (sec * 100.0 / sum.TotalSec) : 0;
                Grid r = new Grid { Margin = new Thickness(0, 0, 0, 7) };
                r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(82) });
                r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) });
                r.Children.Add(new TextBlock { Text = cp.Key, FontSize = 11.2, FontWeight = FontWeights.SemiBold, Foreground = Theme.BrushHex(cp.ColorHex), VerticalAlignment = VerticalAlignment.Center });
                Border bar = Theme.ProgressBar(pct, Theme.BrushHex(cp.ColorHex), 7);
                bar.Margin = new Thickness(4, 0, 8, 0);
                Grid.SetColumn(bar, 1); r.Children.Add(bar);
                TextBlock vt = new TextBlock { Text = StudyAnalyticsEngine.FmtDuration(sec) + " (" + pct.ToString("0") + "%)", FontSize = 10.8, Foreground = Theme.Text, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(vt, 2); r.Children.Add(vt);
                catSp.Children.Add(r);
            }
            catCard.Child = catSp;
            Grid.SetColumn(catCard, 0); mid.Children.Add(catCard);

            Border tpCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 12, 15, 12) };
            StackPanel tpSp = new StackPanel();
            tpSp.Children.Add(new TextBlock { Text = "TOPIC-WISE ACCUMULATED TIME (" + sum.TopicRanking.Count + " TOPICS)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Green, Margin = new Thickness(0, 0, 0, 9) });
            if (sum.TopicRanking.Count == 0)
            {
                tpSp.Children.Add(new TextBlock { Text = "Start the Focus Timer or log offline minutes to populate topic analytics!", FontSize = 11.2, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
            }
            else
            {
                int maxTp = sum.TopicRanking[0].Value;
                int lim = Math.Min(10, sum.TopicRanking.Count);
                for (int i = 0; i < lim; i++)
                {
                    KeyValuePair<string, int> kv = sum.TopicRanking[i];
                    Grid r = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                    r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                    r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(68) });
                    Button tBtn = Theme.ActionButton(kv.Key, Theme.Card, Theme.Border, Theme.Sky, 6, 2, 10.2);
                    string capTopic = kv.Key;
                    tBtn.Click += delegate { if (onOpenTopicDoc != null) onOpenTopicDoc(capTopic); };
                    r.Children.Add(tBtn);
                    Border bar = Theme.ProgressBar(maxTp > 0 ? (kv.Value * 100.0 / maxTp) : 0, Theme.Green, 6);
                    bar.Margin = new Thickness(6, 0, 6, 0);
                    Grid.SetColumn(bar, 1); r.Children.Add(bar);
                    TextBlock vt = new TextBlock { Text = StudyAnalyticsEngine.FmtDuration(kv.Value), FontSize = 10.8, Foreground = Theme.GreenText, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(vt, 2); r.Children.Add(vt);
                    tpSp.Children.Add(r);
                }
            }
            tpCard.Child = tpSp;
            Grid.SetColumn(tpCard, 2); mid.Children.Add(tpCard);
            root.Children.Add(mid);

            // Weekly & Monthly Accumulators
            Grid wm = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            wm.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            wm.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            wm.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            wm.Children.Add(AccumCard("WEEKLY ACCUMULATED TOTALS", sum.WeeklyTotals, 20 * 3600, Theme.Indigo));
            Border mCard = AccumCard("MONTHLY ACCUMULATED TOTALS", sum.MonthlyTotals, 86 * 3600, Theme.Warn);
            Grid.SetColumn(mCard, 2); wm.Children.Add(mCard);
            root.Children.Add(wm);

            // Recent Sessions + Delete
            Border logCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 12, 15, 12) };
            StackPanel lsp = new StackPanel();
            lsp.Children.Add(new TextBlock { Text = "RECENT STUDY SESSIONS (" + sum.SessionCount + " RECORDED)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 8) });
            List<StudySession> recent = eng.State.StudySessions.OrderByDescending(s => s.DateIso).ThenByDescending(s => s.StartedUtcIso).Take(20).ToList();
            if (recent.Count == 0)
            {
                lsp.Children.Add(new TextBlock { Text = "No sessions recorded yet — click Start in Today's Focus Timer!", FontSize = 11.2, Foreground = Theme.Muted });
            }
            else
            {
                for (int i = 0; i < recent.Count; i++)
                {
                    StudySession s = recent[i];
                    Border row = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 0, 0, 4) };
                    Grid rg = new Grid();
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(82) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(76) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    CategoryPreset cp = StudyAnalyticsEngine.FindPreset(s.Category);
                    rg.Children.Add(new TextBlock { Text = s.DateIso, FontSize = 10.8, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center });
                    TextBlock ct = new TextBlock { Text = s.Category, FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = Theme.BrushHex(cp.ColorHex), VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(ct, 1); rg.Children.Add(ct);
                    TextBlock tt = new TextBlock { Text = s.Topic, FontSize = 10.8, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(tt, 2); rg.Children.Add(tt);
                    TextBlock nt = new TextBlock { Text = s.Note ?? "", FontSize = 10.6, Foreground = Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(nt, 3); rg.Children.Add(nt);
                    TextBlock dt = new TextBlock { Text = StudyAnalyticsEngine.FmtDuration(s.Seconds), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(dt, 4); rg.Children.Add(dt);
                    Button del = Theme.ActionButton("Del", Theme.Card, Theme.Danger, Theme.Danger, 7, 2, 9.8);
                    string sid = s.Id;
                    del.Click += delegate
                    {
                        if (!Theme.ConfirmToggle("Delete session (" + s.DateIso + " · " + StudyAnalyticsEngine.FmtDuration(s.Seconds) + ")", false)) return;
                        StudyAnalyticsEngine.DeleteSession(eng, sid);
                        onRefresh();
                    };
                    Grid.SetColumn(del, 5); rg.Children.Add(del);
                    row.Child = rg;
                    lsp.Children.Add(row);
                }
            }
            logCard.Child = lsp;
            root.Children.Add(logCard);
            return root;
        }

        private static Border KpiCard(string title, string val, string sub, double pct, MediaBrush accent)
        {
            Border b = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(11), Padding = new Thickness(13, 10, 13, 10), Margin = new Thickness(0, 0, 6, 0) };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = title, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted });
            sp.Children.Add(new TextBlock { Text = val, FontSize = 20, FontWeight = FontWeights.ExtraBold, Foreground = accent, Margin = new Thickness(0, 2, 0, 2) });
            sp.Children.Add(new TextBlock { Text = sub, FontSize = 10, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 5) });
            sp.Children.Add(Theme.ProgressBar(pct, accent, 4));
            b.Child = sp;
            return b;
        }

        private static Border AccumCard(string title, List<KeyValuePair<string, int>> items, int targetSec, MediaBrush accent)
        {
            Border b = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 12, 15, 12) };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = title, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = accent, Margin = new Thickness(0, 0, 0, 8) });
            if (items.Count == 0)
            {
                sp.Children.Add(new TextBlock { Text = "No data yet.", FontSize = 11, Foreground = Theme.Muted });
            }
            else
            {
                int lim = Math.Min(8, items.Count);
                for (int i = 0; i < lim; i++)
                {
                    KeyValuePair<string, int> kv = items[i];
                    Grid r = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                    r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(76) });
                    r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    r.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(76) });
                    r.Children.Add(new TextBlock { Text = kv.Key, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Text, VerticalAlignment = VerticalAlignment.Center });
                    Border bar = Theme.ProgressBar(Math.Min(100, kv.Value * 100.0 / targetSec), accent, 6);
                    bar.Margin = new Thickness(4, 0, 8, 0);
                    Grid.SetColumn(bar, 1); r.Children.Add(bar);
                    TextBlock vt = new TextBlock { Text = StudyAnalyticsEngine.FmtDuration(kv.Value), FontSize = 10.8, Foreground = accent, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(vt, 2); r.Children.Add(vt);
                    sp.Children.Add(r);
                }
            }
            b.Child = sp;
            return b;
        }
    }
}
