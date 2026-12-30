using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using MediaBrush = System.Windows.Media.Brush;

namespace DevOps2027Tracker
{
    public enum PaceLevel
    {
        OnTrack,
        AtRisk,
        Behind,
        PreStart,
        Complete
    }

    public class PaceCheckRow
    {
        public string Pillar { get; set; }
        public PaceLevel Level { get; set; }
        public string Metric { get; set; }
        public string Summary { get; set; }
        public string ActionLabel { get; set; }
        public string ActionTarget { get; set; } // app:today, app:weeks, app:skills, app:qa, app:labs, app:recap, app:notes
    }

    public class CatchUpItem
    {
        public PaceLevel Severity { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
        public string ActionLabel { get; set; }
        public string ActionTarget { get; set; }
    }

    public class PaceReport
    {
        public DateTime EvaluatedAt { get; set; }
        public PaceLevel Overall { get; set; }
        public string Headline { get; set; }
        public string Subtext { get; set; }
        public int DelayedCount { get; set; }
        public int CriticalCount { get; set; }
        public int OverdueVideos { get; set; }
        public int OverdueWeeks { get; set; }
        public int OverduePillars { get; set; }
        public int OverdueTasks { get; set; }
        public int OverdueRecaps { get; set; }
        public int UnlockedQaPending { get; set; }
        public List<PaceCheckRow> Checks { get; set; }
        public List<CatchUpItem> CatchUps { get; set; }

        public PaceReport()
        {
            Checks = new List<PaceCheckRow>();
            CatchUps = new List<CatchUpItem>();
        }
    }

    public class PaceTestResult
    {
        public string Name { get; set; }
        public bool Passed { get; set; }
        public string Detail { get; set; }
    }

    public static class PaceEngine
    {
        public static readonly DateTime CourseStart = new DateTime(2026, 12, 28);
        public static readonly DateTime CourseEnd = new DateTime(2027, 12, 26);

        public static string LevelBadge(PaceLevel lvl)
        {
            if (lvl == PaceLevel.OnTrack) return "ON TRACK";
            if (lvl == PaceLevel.AtRisk) return "GETTING DELAYED";
            if (lvl == PaceLevel.Behind) return "BEHIND SCHEDULE";
            if (lvl == PaceLevel.PreStart) return "READY TO LAUNCH";
            return "COMPLETE";
        }

        public static MediaBrush LevelColor(PaceLevel lvl)
        {
            if (lvl == PaceLevel.OnTrack || lvl == PaceLevel.Complete) return Theme.Green;
            if (lvl == PaceLevel.AtRisk) return Theme.Warn;
            if (lvl == PaceLevel.Behind) return Theme.Danger;
            return Theme.Sky;
        }

        public static MediaBrush LevelBg(PaceLevel lvl)
        {
            if (lvl == PaceLevel.OnTrack || lvl == PaceLevel.Complete) return Theme.GreenBg;
            if (lvl == PaceLevel.AtRisk) return Theme.WarnBg;
            if (lvl == PaceLevel.Behind) return Theme.DangerBg;
            return Theme.BlueBg;
        }

        public static MediaBrush LevelFg(PaceLevel lvl)
        {
            if (lvl == PaceLevel.OnTrack || lvl == PaceLevel.Complete) return Theme.GreenText;
            if (lvl == PaceLevel.AtRisk) return Theme.Warn;
            if (lvl == PaceLevel.Behind) return Theme.Danger;
            return Theme.BlueText;
        }

        public static PaceReport Evaluate(
            DateTime now,
            ProgressState state,
            RepoData repo,
            Func<WeekDef, int, List<VideoItem>> getDayVideos,
            Func<string, bool> isVideoUrlWatched,
            List<string> unlockedQaTopics,
            int totalQaMastered,
            int totalQaUnlocked)
        {
            PaceReport r = new PaceReport();
            r.EvaluatedAt = now;
            DateTime today = now.Date;

            if (state == null) state = new ProgressState();
            if (repo == null) repo = new RepoData();
            if (unlockedQaTopics == null) unlockedQaTopics = new List<string>();

            // Edge Case 1: Before course start date
            if (today < CourseStart)
            {
                r.Overall = PaceLevel.PreStart;
                int d = (CourseStart - today).Days;
                r.Headline = "Ready to Launch · Starts " + CourseStart.ToString("ddd MMM dd, yyyy");
                r.Subtext = d + " day(s) until W01 kicks off — zero delays!";
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Schedule Clock",
                    Level = PaceLevel.PreStart,
                    Metric = "T-" + d + "d",
                    Summary = "Roadmap starts Mon Dec 28, 2026 (no items overdue yet).",
                    ActionLabel = "Preview W01",
                    ActionTarget = "app:overview"
                });
                AddGitCheck(r, repo);
                return r;
            }

            // 1. Weeks Pace (only fully elapsed weeks whose Sunday END date < today!)
            int expectedWeeks = 0;
            int doneWeeks = 0;
            List<WeekDef> overdueWkList = new List<WeekDef>();
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                WeekDef w = Catalog.Weeks[i];
                DateTime ws = DateTime.Parse(w.StartIso);
                DateTime we = ws.AddDays(6);
                bool done = false;
                if (state.Weeks != null) state.Weeks.TryGetValue(w.Id, out done);
                if (done) doneWeeks++;
                if (we < today)
                {
                    expectedWeeks++;
                    if (!done) overdueWkList.Add(w);
                }
            }
            r.OverdueWeeks = overdueWkList.Count;
            if (expectedWeeks == 0)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "48-Week Plan",
                    Level = PaceLevel.OnTrack,
                    Metric = doneWeeks + " / 48",
                    Summary = "W01 is still in progress (ends Sun Jan 03, 2027) — on schedule!",
                    ActionLabel = "View Weeks",
                    ActionTarget = "app:weeks"
                });
            }
            else if (overdueWkList.Count == 0)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "48-Week Plan",
                    Level = PaceLevel.OnTrack,
                    Metric = doneWeeks + " / " + expectedWeeks + " due",
                    Summary = "Every elapsed week is marked completed!",
                    ActionLabel = "View Weeks",
                    ActionTarget = "app:weeks"
                });
            }
            else
            {
                PaceLevel wl = overdueWkList.Count >= 2 ? PaceLevel.Behind : PaceLevel.AtRisk;
                string wkIds = string.Join(", ", overdueWkList.Take(4).Select(w => w.Id).ToArray());
                if (overdueWkList.Count > 4) wkIds += "…";
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "48-Week Plan",
                    Level = wl,
                    Metric = overdueWkList.Count + " overdue",
                    Summary = "Past week(s) not checked done: " + wkIds + ".",
                    ActionLabel = "Open Weeks",
                    ActionTarget = "app:weeks"
                });
                for (int i = 0; i < Math.Min(3, overdueWkList.Count); i++)
                {
                    r.CatchUps.Add(new CatchUpItem
                    {
                        Severity = wl,
                        Category = "WEEK",
                        Title = overdueWkList[i].Id + " · " + overdueWkList[i].Title,
                        Detail = "Ended " + DateTime.Parse(overdueWkList[i].StartIso).AddDays(6).ToString("MMM dd") + " — verify exit gate & check off!",
                        ActionLabel = "Open Weeks",
                        ActionTarget = "app:weeks"
                    });
                }
            }

            // 2. Scheduled Videos Pace (strictly past days < today — NEVER blames before today's slot!)
            int overdueVids = 0;
            int dueTodayUnwatched = 0;
            List<VideoItem> firstOverdueVids = new List<VideoItem>();
            HashSet<string> seenVid = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int wi = 0; wi < Catalog.Weeks.Count; wi++)
            {
                WeekDef w = Catalog.Weeks[wi];
                DateTime ws = DateTime.Parse(w.StartIso);
                if (ws > today) break;
                for (int d = 0; d < 7; d++)
                {
                    DateTime dayDt = ws.AddDays(d);
                    if (dayDt > today) break;
                    List<VideoItem> list = getDayVideos != null ? getDayVideos(w, d) : new List<VideoItem>();
                    for (int vi = 0; vi < list.Count; vi++)
                    {
                        VideoItem v = list[vi];
                        if (!seenVid.Add(v.Url)) continue;
                        if (isVideoUrlWatched != null && isVideoUrlWatched(v.Url)) continue;
                        if (dayDt < today)
                        {
                            overdueVids++;
                            if (firstOverdueVids.Count < 4) firstOverdueVids.Add(v);
                        }
                        else
                        {
                            dueTodayUnwatched++;
                        }
                    }
                }
            }
            r.OverdueVideos = overdueVids;
            if (overdueVids == 0)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Videos",
                    Level = PaceLevel.OnTrack,
                    Metric = dueTodayUnwatched > 0 ? (dueTodayUnwatched + " due today") : "All caught up",
                    Summary = dueTodayUnwatched > 0 ? ("0 overdue from past days! " + dueTodayUnwatched + " scheduled for today.") : "Zero overdue videos across elapsed days!",
                    ActionLabel = "Today's Queue",
                    ActionTarget = "app:today"
                });
            }
            else
            {
                PaceLevel vl = overdueVids >= 4 ? PaceLevel.Behind : PaceLevel.AtRisk;
                int estMins = overdueVids * 12;
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Videos",
                    Level = vl,
                    Metric = overdueVids + " overdue",
                    Summary = overdueVids + " unwatched video(s) from earlier days (~" + estMins + "m est. catch-up).",
                    ActionLabel = "Catch Up",
                    ActionTarget = "app:today"
                });
                for (int i = 0; i < firstOverdueVids.Count; i++)
                {
                    r.CatchUps.Add(new CatchUpItem
                    {
                        Severity = vl,
                        Category = "VIDEO",
                        Title = firstOverdueVids[i].Title,
                        Detail = firstOverdueVids[i].Topic.ToUpperInvariant() + " · " + firstOverdueVids[i].Label + " (overdue from earlier day)",
                        ActionLabel = "Open Queue",
                        ActionTarget = "app:today"
                    });
                }
            }

            // 3. Past Daily Pillars & Tasks (only elapsed days >= CourseStart and < today with logs!)
            int missedPillars = 0;
            int missedTasks = 0;
            string missedSample = "";
            if (state.DailyLogs != null)
            {
                for (DateTime d = CourseStart; d < today; d = d.AddDays(1))
                {
                    string dk = d.ToString("yyyy-MM-dd");
                    DailyLog dl;
                    if (!state.DailyLogs.TryGetValue(dk, out dl) || dl == null) continue;
                    List<string> miss = new List<string>();
                    if (!dl.LabDone) { missedPillars++; miss.Add("Lab"); }
                    if (!dl.RevDone) { missedPillars++; miss.Add("Revision"); }
                    if (!dl.EnglishDone) { missedPillars++; miss.Add("English"); }
                    if (dl.Tasks != null)
                    {
                        for (int ti = 0; ti < dl.Tasks.Count; ti++)
                        {
                            if (!dl.Tasks[ti].Done) missedTasks++;
                        }
                    }
                    if (miss.Count > 0 && string.IsNullOrEmpty(missedSample))
                        missedSample = d.ToString("MMM dd") + ": " + string.Join(", ", miss.ToArray());
                }
            }
            r.OverduePillars = missedPillars;
            r.OverdueTasks = missedTasks;
            if (missedPillars == 0 && missedTasks == 0)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Pillars & Tasks",
                    Level = PaceLevel.OnTrack,
                    Metric = "0 missed",
                    Summary = "All logged past days finished Lab, Revision, English & Tasks!",
                    ActionLabel = "Open Today",
                    ActionTarget = "app:today"
                });
            }
            else
            {
                PaceLevel pl = (missedPillars >= 3 || missedTasks >= 3) ? PaceLevel.Behind : PaceLevel.AtRisk;
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Pillars & Tasks",
                    Level = pl,
                    Metric = (missedPillars + missedTasks) + " open",
                    Summary = missedPillars + " pillar(s) & " + missedTasks + " task(s) carried forward" + (!string.IsNullOrEmpty(missedSample) ? (" (" + missedSample + ")") : "") + ".",
                    ActionLabel = "Finish Now",
                    ActionTarget = "app:today"
                });
                r.CatchUps.Add(new CatchUpItem
                {
                    Severity = pl,
                    Category = "HABIT",
                    Title = missedPillars + " missed pillar(s) · " + missedTasks + " open task(s)",
                    Detail = !string.IsNullOrEmpty(missedSample) ? ("First gap: " + missedSample + " (zero-skip rule carries them forward).") : "Review carried tasks on Today's Work.",
                    ActionLabel = "Open Today",
                    ActionTarget = "app:today"
                });
            }

            // 4. Visual Field Manuals Coverage (35/35!)
            int manualsCount = repo.NotePathByTopic != null ? repo.NotePathByTopic.Count : 0;
            r.Checks.Add(new PaceCheckRow
            {
                Pillar = "Visual Field Manuals",
                Level = manualsCount >= 35 ? PaceLevel.OnTrack : PaceLevel.AtRisk,
                Metric = manualsCount + " / 35",
                Summary = manualsCount >= 35 ? "All 35 deep 10-point SRE manuals & diagrams ready!" : ((35 - manualsCount) + " topic field manual(s) still missing."),
                ActionLabel = "Open Docs",
                ActionTarget = "app:docs"
            });

            // 5. Unlocked Q&A Mastery (only flag topics whose scheduled week has ENDED!)
            int qaPending = Math.Max(0, totalQaUnlocked - totalQaMastered);
            r.UnlockedQaPending = qaPending;
            if (totalQaUnlocked == 0)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Q&A Bank Mastery",
                    Level = PaceLevel.OnTrack,
                    Metric = "0 unlocked",
                    Summary = "Start a topic to unlock its 22 Senior 5-YOE interview questions.",
                    ActionLabel = "Open Q&A",
                    ActionTarget = "app:qa"
                });
            }
            else
            {
                double qaPct = totalQaMastered * 100.0 / totalQaUnlocked;
                bool anyTopicPastDue = false;
                DateTime nextDue = DateTime.MaxValue;
                for (int i = 0; i < unlockedQaTopics.Count; i++)
                {
                    string slug = unlockedQaTopics[i];
                    SkillDef sk = Catalog.Skills.FirstOrDefault(s => string.Equals(s.Slug, slug, StringComparison.OrdinalIgnoreCase));
                    if (sk == null || sk.WeekIds == null || sk.WeekIds.Length == 0) continue;
                    DateTime latestEnd = DateTime.MinValue;
                    for (int wi = 0; wi < sk.WeekIds.Length; wi++)
                    {
                        WeekDef wd = Catalog.Weeks.FirstOrDefault(w => w.Id == sk.WeekIds[wi]);
                        if (wd == null) continue;
                        DateTime we = DateTime.Parse(wd.StartIso).AddDays(6);
                        if (we > latestEnd) latestEnd = we;
                    }
                    if (latestEnd != DateTime.MinValue)
                    {
                        if (latestEnd < today) anyTopicPastDue = true;
                        else if (latestEnd < nextDue) nextDue = latestEnd;
                    }
                }
                PaceLevel ql = (!anyTopicPastDue || qaPct >= 40) ? PaceLevel.OnTrack : PaceLevel.AtRisk;
                string qSum = anyTopicPastDue
                    ? (Math.Round(qaPct) + "% mastered across " + unlockedQaTopics.Count + " topic(s) (past scheduled week end).")
                    : (Math.Round(qaPct) + "% done · scheduled week still open" + (nextDue != DateTime.MaxValue ? (" until " + nextDue.ToString("ddd MMM dd")) : "") + " — no delay yet!");
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Q&A Bank Mastery",
                    Level = ql,
                    Metric = totalQaMastered + " / " + totalQaUnlocked,
                    Summary = qSum,
                    ActionLabel = "Drill Q&As",
                    ActionTarget = "app:qa"
                });
            }

            // 6. Spaced Recap Due (elapsed weeks only!)
            int recapDue = 0;
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                WeekDef w = Catalog.Weeks[i];
                DateTime we = DateTime.Parse(w.StartIso).AddDays(6);
                if (we < today)
                {
                    bool rd = false;
                    if (state.RecapDone != null) state.RecapDone.TryGetValue(w.Id, out rd);
                    if (!rd) recapDue++;
                }
            }
            r.OverdueRecaps = recapDue;
            r.Checks.Add(new PaceCheckRow
            {
                Pillar = "Spaced Recap",
                Level = recapDue == 0 ? PaceLevel.OnTrack : (recapDue >= 2 ? PaceLevel.Behind : PaceLevel.AtRisk),
                Metric = recapDue == 0 ? "Caught up" : (recapDue + " due"),
                Summary = recapDue == 0 ? "Zero overdue D+7 / D+30 week recaps." : (recapDue + " elapsed week recap(s) pending active recall."),
                ActionLabel = "Open Recap",
                ActionTarget = "app:recap"
            });

            // 7. Certification Countdown Pressure
            AddCertReadinessCheck(r, today, state);

            // 8. GitHub Repo Sync Health (ProgressDirty excludes unrelated print/*.pdf!)
            AddGitCheck(r, repo);

            // Aggregate overall level
            int behind = 0;
            int risk = 0;
            for (int i = 0; i < r.Checks.Count; i++)
            {
                if (r.Checks[i].Level == PaceLevel.Behind) behind++;
                else if (r.Checks[i].Level == PaceLevel.AtRisk) risk++;
            }
            r.CriticalCount = behind;
            r.DelayedCount = behind + risk;

            bool allWeeksComplete = (doneWeeks >= 48 && today > CourseEnd);
            if (allWeeksComplete && behind == 0 && risk == 0)
            {
                r.Overall = PaceLevel.Complete;
                r.Headline = "ALL 48 WEEKS COMPLETE — Zero Drift!";
                r.Subtext = "Every roadmap milestone, video & GitHub sync is clean.";
            }
            else if (behind > 0)
            {
                r.Overall = PaceLevel.Behind;
                r.Headline = "Behind Schedule · " + behind + " critical, " + risk + " at risk";
                r.Subtext = "Focus on the top Catch-Up Queue items below before starting new topics.";
            }
            else if (risk > 0)
            {
                r.Overall = PaceLevel.AtRisk;
                r.Headline = "Getting Delayed · " + risk + " area(s) need attention";
                r.Subtext = "Small drift detected — easy to recover right now in one focus block!";
            }
            else
            {
                r.Overall = PaceLevel.OnTrack;
                r.Headline = "You're On Track Across Every Repo Pillar!";
                r.Subtext = dueTodayUnwatched > 0
                    ? ("0 overdue items! " + dueTodayUnwatched + " video(s) scheduled for today's slot.")
                    : "Zero overdue videos, weeks, pillars, or unpushed Git progress.";
            }
            return r;
        }

        private static void AddCertReadinessCheck(PaceReport r, DateTime today, ProgressState state)
        {
            string[] names = new string[] { "AZ-104", "CKA", "AWS SAA" };
            string[] dates = new string[] { "2027-02-21", "2027-04-11", "2027-05-23" };
            string[] topic = new string[] { "azure", "kubernetes", "aws" };
            PaceLevel worst = PaceLevel.OnTrack;
            string note = "All cert deadlines have healthy runway.";
            string metric = (new DateTime(2027, 2, 21) - today).Days + "d AZ-104";

            for (int i = 0; i < names.Length; i++)
            {
                int left = (DateTime.Parse(dates[i]) - today).Days;
                bool done = false;
                if (state.Topics != null) state.Topics.TryGetValue(topic[i], out done);
                if (left < 0 && !done)
                {
                    worst = PaceLevel.Behind;
                    metric = names[i] + " past";
                    note = names[i] + " target passed and topic not yet marked Done!";
                    break;
                }
                if (left <= 14 && !done)
                {
                    worst = PaceLevel.AtRisk;
                    metric = left + "d left";
                    note = names[i] + " is only " + left + " day(s) away — prioritize mocks & labs!";
                    break;
                }
            }
            r.Checks.Add(new PaceCheckRow
            {
                Pillar = "Cert Readiness",
                Level = worst,
                Metric = metric,
                Summary = note,
                ActionLabel = "View Certs",
                ActionTarget = "app:overview"
            });
        }

        private static void AddGitCheck(PaceReport r, RepoData repo)
        {
            int progDirty = repo.ProgressDirtyCount;
            int ahead = repo.AheadCount;
            if (ahead > 0 || progDirty > 0)
            {
                List<string> parts = new List<string>();
                if (progDirty > 0) parts.Add(progDirty + " uncommitted");
                if (ahead > 0) parts.Add(ahead + " unpushed commit(s)");
                string msg = string.Join(" · ", parts.ToArray());
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "GitHub Repo Sync",
                    Level = (ahead >= 3 || progDirty >= 5) ? PaceLevel.Behind : PaceLevel.AtRisk,
                    Metric = msg,
                    Summary = "Local progress/notes not yet backed up to GitHub Pages.",
                    ActionLabel = "Sync Git",
                    ActionTarget = "app:notes"
                });
                r.CatchUps.Add(new CatchUpItem
                {
                    Severity = PaceLevel.AtRisk,
                    Category = "GIT",
                    Title = "GitHub backup pending (" + msg + ")",
                    Detail = "Push from Notes & Git so GitHub Pages & your backup stay in sync.",
                    ActionLabel = "Commit & Push",
                    ActionTarget = "app:notes"
                });
            }
            else
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "GitHub Repo Sync",
                    Level = PaceLevel.OnTrack,
                    Metric = "Synced",
                    Summary = "All progress & study notes are committed and pushed to GitHub!",
                    ActionLabel = "Notes & Git",
                    ActionTarget = "app:notes"
                });
            }
        }

        public static List<PaceTestResult> RunSelfTests()
        {
            List<PaceTestResult> res = new List<PaceTestResult>();

            // Helper dummy repo (clean + 35 manuals)
            Func<int, int, RepoData> mkRepo = delegate(int progDirty, int ahead)
            {
                RepoData rd = new RepoData { ProgressDirtyCount = progDirty, AheadCount = ahead };
                for (int i = 1; i <= 35; i++) rd.NotePathByTopic["t" + i] = "x";
                return rd;
            };
            Func<WeekDef, int, List<VideoItem>> oneVidPerDay = delegate(WeekDef w, int d)
            {
                return new List<VideoItem> { new VideoItem { Topic = "hardware", Label = "10:00", Title = w.Id + "-D" + d, Url = "https://yt/" + w.Id + "/" + d } };
            };

            // 1. Pre-start date
            PaceReport r1 = Evaluate(new DateTime(2026, 12, 27, 10, 0, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => false, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "1. Pre-start date (Dec 27) has zero false delays", Passed = (r1.Overall == PaceLevel.PreStart && r1.DelayedCount == 0), Detail = "Got: " + r1.Overall + ", delayed=" + r1.DelayedCount });

            // 2. Midnight before 08:00 AM slot (past days done, today NOT done)
            PaceReport r2 = Evaluate(new DateTime(2026, 12, 31, 0, 36, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => u == "https://yt/W01/0" || u == "https://yt/W01/1" || u == "https://yt/W01/2", new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "2. Midnight check treats today as DUE TODAY (not delayed)", Passed = (r2.Overall == PaceLevel.OnTrack && r2.OverdueVideos == 0), Detail = "Got: " + r2.Overall + ", overdueVids=" + r2.OverdueVideos });

            // 3. One past video missed
            PaceReport r3 = Evaluate(new DateTime(2026, 12, 31, 11, 0, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => u == "https://yt/W01/0" || u == "https://yt/W01/1", new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "3. 1 past-day video missed triggers GETTING DELAYED", Passed = (r3.Overall == PaceLevel.AtRisk && r3.OverdueVideos == 1), Detail = "Got: " + r3.Overall + ", overdueVids=" + r3.OverdueVideos });

            // 4. 4+ past videos missed triggers BEHIND
            PaceReport r4 = Evaluate(new DateTime(2027, 1, 2, 12, 0, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => false, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "4. 4+ overdue videos triggers BEHIND SCHEDULE", Passed = (r4.Overall == PaceLevel.Behind && r4.OverdueVideos >= 4), Detail = "Got: " + r4.Overall + ", overdueVids=" + r4.OverdueVideos });

            // 5. Elapsed week unchecked
            PaceReport r5 = Evaluate(new DateTime(2027, 1, 5, 9, 0, 0), new ProgressState(), mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "5. Elapsed W01 unchecked flags 1 overdue week", Passed = (r5.OverdueWeeks == 1 && r5.OverdueRecaps == 1), Detail = "Got: overdueWks=" + r5.OverdueWeeks + ", recaps=" + r5.OverdueRecaps });

            // 6. Elapsed week + recap checked = ON TRACK
            ProgressState s6 = new ProgressState();
            s6.Weeks["W01"] = true; s6.RecapDone["W01"] = true;
            PaceReport r6 = Evaluate(new DateTime(2027, 1, 5, 9, 0, 0), s6, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "6. Elapsed W01 + Recap checked returns ON TRACK", Passed = (r6.Overall == PaceLevel.OnTrack), Detail = "Got: " + r6.Overall });

            // 7. Unpushed local commits flagged
            PaceReport r7 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(0, 2), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "7. 2 unpushed Git commits flagged in GitHub Sync", Passed = (r7.Overall == PaceLevel.AtRisk && r7.CatchUps.Any(c => c.Category == "GIT")), Detail = "Got: " + r7.Overall });

            // 8. Unrelated PDF dirty only = NO false alarm
            RepoData pdfOnly = mkRepo(0, 0); pdfOnly.DirtyCount = 1;
            PaceReport r8 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), pdfOnly, (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "8. Pre-existing unrelated PDF dirty triggers zero false alarm", Passed = (r8.Overall == PaceLevel.OnTrack), Detail = "Got: " + r8.Overall });

            // 9. Uncommitted progress.json flagged
            PaceReport r9 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(1, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "9. Uncommitted progress/notes flagged cleanly", Passed = (r9.Overall == PaceLevel.AtRisk), Detail = "Got: " + r9.Overall });

            // 10. Post-course complete (all 48 weeks done)
            ProgressState s10 = new ProgressState();
            for (int i = 0; i < Catalog.Weeks.Count; i++) { s10.Weeks[Catalog.Weeks[i].Id] = true; s10.RecapDone[Catalog.Weeks[i].Id] = true; }
            s10.Topics["azure"] = true; s10.Topics["kubernetes"] = true; s10.Topics["aws"] = true;
            PaceReport r10 = Evaluate(new DateTime(2028, 1, 10, 10, 0, 0), s10, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "10. Post-finish (2028) returns COMPLETE without error", Passed = (r10.Overall == PaceLevel.Complete), Detail = "Got: " + r10.Overall });

            // 11. Past daily pillar / task carry-over detected
            ProgressState s11 = new ProgressState();
            s11.DailyLogs["2026-12-30"] = new DailyLog { LabDone = false, RevDone = true, EnglishDone = false, Tasks = new List<DailyTask> { new DailyTask { Id = "x", Text = "t", Done = false } } };
            PaceReport r11 = Evaluate(new DateTime(2026, 12, 31, 9, 0, 0), s11, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "11. Missed past pillars (2) & task (1) flagged", Passed = (r11.OverduePillars == 2 && r11.OverdueTasks == 1), Detail = "Got: pillars=" + r11.OverduePillars + ", tasks=" + r11.OverdueTasks });

            // 12. Cert deadline within 14 days & topic incomplete
            ProgressState s12 = new ProgressState();
            for (int i = 0; i < Catalog.Weeks.Count; i++) { s12.Weeks[Catalog.Weeks[i].Id] = true; s12.RecapDone[Catalog.Weeks[i].Id] = true; }
            PaceReport r12 = Evaluate(new DateTime(2027, 2, 12, 10, 0, 0), s12, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "12. AZ-104 <= 14d away & Azure pending raises AT RISK", Passed = (r12.Overall == PaceLevel.AtRisk && r12.Checks.Any(c => c.Pillar == "Cert Readiness" && c.Level == PaceLevel.AtRisk)), Detail = "Got: " + r12.Overall });

            // 13. Active W01 Q&As at 23% stay ON TRACK until W01 ends (Sun Jan 03)
            PaceReport r13 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string> { "hardware", "networking" }, 10, 44);
            res.Add(new PaceTestResult { Name = "13. Active W01 Q&As (23%) stay ON TRACK until Sun Jan 03", Passed = (r13.Overall == PaceLevel.OnTrack && r13.Checks.Any(c => c.Pillar == "Q&A Bank Mastery" && c.Level == PaceLevel.OnTrack)), Detail = "Got: " + r13.Overall });

            // 14. Same 23% Q&As after W01 ended (Jan 05) trigger GETTING DELAYED
            ProgressState s14 = new ProgressState(); s14.Weeks["W01"] = true; s14.RecapDone["W01"] = true;
            PaceReport r14 = Evaluate(new DateTime(2027, 1, 5, 10, 0, 0), s14, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string> { "hardware", "networking" }, 10, 44);
            res.Add(new PaceTestResult { Name = "14. Past-due W01 Q&As (23% on Jan 05) flag GETTING DELAYED", Passed = (r14.Overall == PaceLevel.AtRisk && r14.Checks.Any(c => c.Pillar == "Q&A Bank Mastery" && c.Level == PaceLevel.AtRisk)), Detail = "Got: " + r14.Overall });

            return res;
        }

        public static UIElement BuildPaceTab(
            TrackerEngine eng,
            PaceReport report,
            bool showSelfTests,
            Action<string> onNavigate,
            Action onToggleSelfTests,
            Action onSnooze2h,
            Action onClearSnooze)
        {
            StackPanel sp = new StackPanel();
            MediaBrush accent = LevelColor(report.Overall);
            MediaBrush bg = LevelBg(report.Overall);
            MediaBrush fg = LevelFg(report.Overall);

            // Hero Banner
            Border hero = Theme.SectionCard(new Thickness(20, 16, 20, 16), new Thickness(0, 0, 0, 12), accent);
            hero.Background = bg;
            Grid hg = new Grid();
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hl = new StackPanel();
            hl.Children.Add(new TextBlock { Text = "REPO-WIDE PACE & DRIFT MONITOR  ·  " + LevelBadge(report.Overall) + "  ·  " + report.EvaluatedAt.ToString("ddd MMM dd · HH:mm"), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = fg });
            hl.Children.Add(new TextBlock { Text = report.Headline, FontSize = 19, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 3) });
            hl.Children.Add(new TextBlock { Text = report.Subtext, FontSize = 12.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
            hg.Children.Add(hl);

            StackPanel hr = new StackPanel { Orientation = Orientation.Vertical, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
            bool isSnoozed = eng.IsDelayReminderSnoozed();
            CheckBox remCb = new CheckBox
            {
                Content = "Delay alerts on",
                IsChecked = eng.State.DelayReminders,
                Foreground = Theme.Text,
                FontSize = 11.5,
                Margin = new Thickness(0, 0, 0, 6)
            };
            remCb.Click += delegate { eng.State.DelayReminders = (remCb.IsChecked == true); eng.SaveState(); };
            hr.Children.Add(remCb);

            StackPanel snoozeRow = new StackPanel { Orientation = Orientation.Horizontal };
            if (isSnoozed)
            {
                Button clrBtn = Theme.ActionButton("Resume Alerts", Theme.Card, Theme.GreenBorder, Theme.GreenText, 9, 4, 10.5);
                clrBtn.Click += delegate { onClearSnooze(); };
                snoozeRow.Children.Add(clrBtn);
            }
            else
            {
                Button snzBtn = Theme.ActionButton("Snooze 2h", Theme.Card, Theme.BorderStrong, Theme.Muted, 9, 4, 10.5);
                snzBtn.Click += delegate { onSnooze2h(); };
                snoozeRow.Children.Add(snzBtn);
            }
            Button tstBtn = Theme.ActionButton(showSelfTests ? "Hide Tests" : "Run 14 Tests", Theme.Card, Theme.Sky, Theme.Sky, 9, 4, 10.5);
            tstBtn.Margin = new Thickness(6, 0, 0, 0);
            tstBtn.Click += delegate { onToggleSelfTests(); };
            snoozeRow.Children.Add(tstBtn);
            hr.Children.Add(snoozeRow);

            Grid.SetColumn(hr, 1);
            hg.Children.Add(hr);
            hero.Child = hg;
            sp.Children.Add(hero);

            // Actionable Catch-Up Queue (if anything delayed!)
            if (report.CatchUps.Count > 0)
            {
                Border qCard = Theme.SectionCard(new Thickness(16, 13, 16, 10), new Thickness(0, 0, 0, 12), Theme.Warn);
                StackPanel qs = new StackPanel();
                qs.Children.Add(new TextBlock { Text = "PRIORITY CATCH-UP QUEUE (" + report.CatchUps.Count + " — ZERO SKIP)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(0, 0, 0, 8) });
                for (int i = 0; i < report.CatchUps.Count; i++)
                {
                    CatchUpItem c = report.CatchUps[i];
                    Border row = new Border
                    {
                        Background = Theme.PanelSoft,
                        BorderBrush = LevelColor(c.Severity),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(9),
                        Padding = new Thickness(12, 8, 10, 8),
                        Margin = new Thickness(0, 0, 0, 6)
                    };
                    Grid rg = new Grid();
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    StackPanel rl = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                    rl.Children.Add(new TextBlock { Text = c.Category + "  ·  " + c.Title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap });
                    rl.Children.Add(new TextBlock { Text = c.Detail, FontSize = 11, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap });
                    rg.Children.Add(rl);

                    string capTarget = c.ActionTarget;
                    Button ab = Theme.ActionButton(c.ActionLabel + " →", LevelBg(c.Severity), LevelColor(c.Severity), LevelFg(c.Severity), 11, 5, 11);
                    ab.VerticalAlignment = VerticalAlignment.Center;
                    ab.Margin = new Thickness(10, 0, 0, 0);
                    ab.Click += delegate { onNavigate(capTarget); };
                    Grid.SetColumn(ab, 1);
                    rg.Children.Add(ab);
                    row.Child = rg;
                    qs.Children.Add(row);
                }
                qCard.Child = qs;
                sp.Children.Add(qCard);
            }

            // 8-Pillar Scorecard Grid
            sp.Children.Add(new TextBlock { Text = "ALL-REPO HEALTH SCORECARD (8 PILLARS)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 8) });
            WrapPanel grid = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            for (int i = 0; i < report.Checks.Count; i++)
            {
                PaceCheckRow ch = report.Checks[i];
                Border c = new Border
                {
                    Width = 285,
                    Margin = new Thickness(0, 0, 10, 10),
                    Background = LevelBg(ch.Level),
                    BorderBrush = LevelColor(ch.Level),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11),
                    Padding = new Thickness(14, 12, 14, 11)
                };
                StackPanel cs = new StackPanel();
                Grid chHead = new Grid();
                chHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                chHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                chHead.Children.Add(new TextBlock { Text = ch.Pillar.ToUpperInvariant(), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = LevelFg(ch.Level), VerticalAlignment = VerticalAlignment.Center });
                Border bp = Theme.Pill(LevelBadge(ch.Level), Theme.PanelSoft, LevelColor(ch.Level), LevelFg(ch.Level), 8.5);
                Grid.SetColumn(bp, 1); chHead.Children.Add(bp);
                cs.Children.Add(chHead);

                cs.Children.Add(new TextBlock { Text = ch.Metric, FontSize = 20, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 5, 0, 3) });
                cs.Children.Add(new TextBlock { Text = ch.Summary, FontSize = 11.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, MinHeight = 32, Margin = new Thickness(0, 0, 0, 8) });

                string capTgt = ch.ActionTarget;
                Button btn = Theme.ActionButton(ch.ActionLabel + " →", Theme.Card, Theme.BorderStrong, Theme.Text, 10, 4, 10.5);
                btn.HorizontalAlignment = HorizontalAlignment.Left;
                btn.Click += delegate { onNavigate(capTgt); };
                cs.Children.Add(btn);
                c.Child = cs;
                grid.Children.Add(c);
            }
            sp.Children.Add(grid);

            // Built-in 12 Edge-Case Self-Test Suite
            if (showSelfTests)
            {
                List<PaceTestResult> tests = RunSelfTests();
                int passed = tests.Count(t => t.Passed);
                Border tb = Theme.SectionCard(new Thickness(16, 13, 16, 12), new Thickness(0, 0, 0, 12), passed == tests.Count ? Theme.Green : Theme.Danger);
                StackPanel ts = new StackPanel();
                ts.Children.Add(new TextBlock
                {
                    Text = "EDGE-CASE SELF-TEST SUITE  ·  " + passed + " / " + tests.Count + " PASSED",
                    FontSize = 11, FontWeight = FontWeights.Bold,
                    Foreground = passed == tests.Count ? Theme.GreenText : Theme.Danger,
                    Margin = new Thickness(0, 0, 0, 8)
                });
                for (int i = 0; i < tests.Count; i++)
                {
                    PaceTestResult t = tests[i];
                    ts.Children.Add(new TextBlock
                    {
                        Text = (t.Passed ? "✅ " : "❌ ") + t.Name + "   (" + t.Detail + ")",
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = 11,
                        Foreground = t.Passed ? Theme.GreenText : Theme.Danger,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 2, 0, 2)
                    });
                }
                tb.Child = ts;
                sp.Children.Add(tb);
            }

            return sp;
        }
    }
}
