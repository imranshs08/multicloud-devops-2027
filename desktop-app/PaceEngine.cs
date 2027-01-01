using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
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
        public string ActionTarget { get; set; }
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
        public int TodayDueVideos { get; set; }
        public bool TodaySlotPassed { get; set; }
        public int OverdueWeeks { get; set; }
        public int OverduePillars { get; set; }
        public int OverdueTasks { get; set; }
        public int OverdueRecaps { get; set; }
        public int PendingLabsCount { get; set; }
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

        public static bool IsTodaySlotPassed(DateTime now)
        {
            bool isWknd = (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday);
            if (isWknd) return (now.Hour > 23 || (now.Hour == 23 && now.Minute >= 5));
            return (now.Hour > 10 || (now.Hour == 10 && now.Minute >= 5));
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
            return Evaluate(now, state, repo, getDayVideos, isVideoUrlWatched, unlockedQaTopics, totalQaMastered, totalQaUnlocked, null, 0, 0);
        }

        public static PaceReport Evaluate(
            DateTime now,
            ProgressState state,
            RepoData repo,
            Func<WeekDef, int, List<VideoItem>> getDayVideos,
            Func<string, bool> isVideoUrlWatched,
            List<string> unlockedQaTopics,
            int totalQaMastered,
            int totalQaUnlocked,
            List<LabStepItem> pendingLabs,
            int totalLabsUnlocked,
            int doneLabsUnlocked)
        {
            PaceReport r = new PaceReport();
            r.EvaluatedAt = now;
            DateTime today = now.Date;
            bool slotPassed = IsTodaySlotPassed(now);
            r.TodaySlotPassed = slotPassed;

            if (state == null) state = new ProgressState();
            if (repo == null) repo = new RepoData();
            if (unlockedQaTopics == null) unlockedQaTopics = new List<string>();
            if (pendingLabs == null) pendingLabs = new List<LabStepItem>();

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

            // 1. 48-Week Plan (only fully elapsed weeks whose Sunday END date < today)
            int expectedWeeks = 0;
            int doneWeeks = 0;
            List<WeekDef> overdueWkList = new List<WeekDef>();
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                WeekDef w = Catalog.Weeks[i];
                DateTime we = DateTime.Parse(w.StartIso).AddDays(6);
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
                    Summary = "W01 is still active (ends Sun Jan 03, 2027) — on schedule!",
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
                for (int i = 0; i < Math.Min(4, overdueWkList.Count); i++)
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

            // 2. Daily Videos (past days < today ALWAYS overdue; TODAY joins after 10:05 AM weekday / 23:05 weekend!)
            int overdueVids = 0;
            int dueTodayUnwatched = 0;
            List<KeyValuePair<string, VideoItem>> overdueList = new List<KeyValuePair<string, VideoItem>>();
            List<KeyValuePair<string, VideoItem>> todayList = new List<KeyValuePair<string, VideoItem>>();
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
                        string tag = dayDt.ToString("ddd MMM dd") + "|" + d;
                        if (dayDt < today)
                        {
                            overdueVids++;
                            if (overdueList.Count < 12) overdueList.Add(new KeyValuePair<string, VideoItem>(tag, v));
                        }
                        else
                        {
                            dueTodayUnwatched++;
                            if (todayList.Count < 12) todayList.Add(new KeyValuePair<string, VideoItem>(tag, v));
                        }
                    }
                }
            }
            r.OverdueVideos = overdueVids;
            r.TodayDueVideos = dueTodayUnwatched;

            int effectiveVidGap = overdueVids + (slotPassed ? dueTodayUnwatched : 0);
            if (effectiveVidGap == 0)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Videos",
                    Level = PaceLevel.OnTrack,
                    Metric = dueTodayUnwatched > 0 ? (dueTodayUnwatched + " due today") : "All caught up",
                    Summary = dueTodayUnwatched > 0 ? ("0 overdue! " + dueTodayUnwatched + " scheduled for today's slot.") : "Zero unwatched videos through today!",
                    ActionLabel = "Today's Queue",
                    ActionTarget = "app:today"
                });
            }
            else
            {
                PaceLevel vl = (overdueVids >= 4 || effectiveVidGap >= 5) ? PaceLevel.Behind : PaceLevel.AtRisk;
                int estMins = effectiveVidGap * 12;
                string vMetric = overdueVids > 0 && slotPassed && dueTodayUnwatched > 0
                    ? (overdueVids + " past + " + dueTodayUnwatched + " today")
                    : (overdueVids > 0 ? (overdueVids + " overdue") : (dueTodayUnwatched + " missed today"));
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Videos",
                    Level = vl,
                    Metric = vMetric,
                    Summary = effectiveVidGap + " unwatched video(s) (~" + estMins + "m est. catch-up)" + (slotPassed && dueTodayUnwatched > 0 ? " — today's slot passed." : "."),
                    ActionLabel = "Catch Up",
                    ActionTarget = overdueList.Count > 0 ? ("app:day:" + overdueList[0].Key.Split('|')[1]) : "app:today"
                });
                for (int i = 0; i < overdueList.Count; i++)
                {
                    string[] pts = overdueList[i].Key.Split('|');
                    VideoItem ov = overdueList[i].Value;
                    r.CatchUps.Add(new CatchUpItem
                    {
                        Severity = vl,
                        Category = "VIDEO · " + pts[0].ToUpperInvariant(),
                        Title = ov.Title,
                        Detail = ov.Topic.ToUpperInvariant() + " · " + ov.Label + " (overdue from " + pts[0] + ")",
                        ActionLabel = "Open " + pts[0].Split(' ')[0] + " →",
                        ActionTarget = "app:day:" + pts[1]
                    });
                }
                if (slotPassed)
                {
                    for (int i = 0; i < todayList.Count; i++)
                    {
                        string[] pts = todayList[i].Key.Split('|');
                        VideoItem tv = todayList[i].Value;
                        r.CatchUps.Add(new CatchUpItem
                        {
                            Severity = PaceLevel.AtRisk,
                            Category = "TODAY · SLOT PASSED",
                            Title = tv.Title,
                            Detail = tv.Topic.ToUpperInvariant() + " · " + tv.Label + " (morning slot ended — watch today!)",
                            ActionLabel = "Watch Today",
                            ActionTarget = "app:day:" + pts[1]
                        });
                    }
                }
            }

            // 3. Daily Pillars & Tasks (past days < today ALWAYS counted; TODAY joins after slot ends!)
            int missedPillars = 0;
            int missedTasks = 0;
            string missedSample = "";
            bool todayPillarsOpen = false;
            List<string> todayOpenList = new List<string>();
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
                            if (!dl.Tasks[ti].Done) missedTasks++;
                    }
                    if (miss.Count > 0 && string.IsNullOrEmpty(missedSample))
                        missedSample = d.ToString("MMM dd") + ": " + string.Join(", ", miss.ToArray());
                }

                DailyLog tLog;
                if (slotPassed && state.DailyLogs.TryGetValue(today.ToString("yyyy-MM-dd"), out tLog) && tLog != null)
                {
                    if (!tLog.LabDone) todayOpenList.Add("Lab");
                    if (!tLog.RevDone) todayOpenList.Add("Revision");
                    if (!tLog.EnglishDone) todayOpenList.Add("English");
                    todayPillarsOpen = (todayOpenList.Count > 0);
                }
            }
            r.OverduePillars = missedPillars;
            r.OverdueTasks = missedTasks;
            if (missedPillars == 0 && missedTasks == 0 && !todayPillarsOpen)
            {
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Pillars & Tasks",
                    Level = PaceLevel.OnTrack,
                    Metric = "0 missed",
                    Summary = "All due Lab, Revision, English & Tasks are complete!",
                    ActionLabel = "Open Today",
                    ActionTarget = "app:today"
                });
            }
            else
            {
                PaceLevel pl = (missedPillars >= 3 || missedTasks >= 3) ? PaceLevel.Behind : PaceLevel.AtRisk;
                int totP = missedPillars + missedTasks + todayOpenList.Count;
                string sum = missedPillars + " past pillar(s), " + missedTasks + " task(s)"
                    + (todayOpenList.Count > 0 ? (" + today open: " + string.Join(", ", todayOpenList.ToArray())) : "")
                    + (!string.IsNullOrEmpty(missedSample) ? (" (" + missedSample + ")") : "") + ".";
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Daily Pillars & Tasks",
                    Level = pl,
                    Metric = totP + " open",
                    Summary = sum,
                    ActionLabel = "Finish Now",
                    ActionTarget = "app:today"
                });
                r.CatchUps.Add(new CatchUpItem
                {
                    Severity = pl,
                    Category = "HABITS",
                    Title = totP + " pending habit/task item(s)",
                    Detail = sum,
                    ActionLabel = "Open Today",
                    ActionTarget = "app:today"
                });
            }

            // 4. Phase 1 Labs ($0) — surfaces Day-0 setup (d0_5/d0_6) & unlocked pending labs!
            r.PendingLabsCount = pendingLabs.Count;
            if (totalLabsUnlocked > 0)
            {
                List<LabStepItem> d0Pending = pendingLabs.Where(l => l.Id != null && l.Id.StartsWith("d0_")).ToList();
                PaceLevel ll = pendingLabs.Count == 0 ? PaceLevel.OnTrack : (d0Pending.Count > 0 ? PaceLevel.AtRisk : PaceLevel.OnTrack);
                string lSum = pendingLabs.Count == 0
                    ? "Every unlocked local lab & Day-0 setup step is complete!"
                    : (d0Pending.Count > 0
                        ? (d0Pending.Count + " Day-0 setup step(s) + " + (pendingLabs.Count - d0Pending.Count) + " unlocked lab(s) pending.")
                        : (pendingLabs.Count + " unlocked lab(s) ready to finish in active week."));
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Phase 1 Labs ($0)",
                    Level = ll,
                    Metric = doneLabsUnlocked + " / " + totalLabsUnlocked,
                    Summary = lSum,
                    ActionLabel = "Open Labs",
                    ActionTarget = "app:labs"
                });
                for (int i = 0; i < Math.Min(3, d0Pending.Count); i++)
                {
                    r.CatchUps.Add(new CatchUpItem
                    {
                        Severity = PaceLevel.AtRisk,
                        Category = "LAB SETUP",
                        Title = d0Pending[i].Title,
                        Detail = "Day-0 WSL2/tool setup step still unchecked in Phase 1 Labs.",
                        ActionLabel = "Open Labs",
                        ActionTarget = "app:labs"
                    });
                }
            }

            // 5. Visual Field Manuals Coverage (35/35!)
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

            // 6. Unlocked Q&A Mastery (only flag topics whose scheduled week has ENDED!)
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
                    ? (Math.Round(qaPct) + "% mastered · " + qaPending + " remaining (past scheduled week end).")
                    : (qaPending + " remaining · week open" + (nextDue != DateTime.MaxValue ? (" until " + nextDue.ToString("ddd MMM dd")) : "") + " — no delay yet!");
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

            // 7. Skills & Portfolio Projects (flags any whose target week already ended!)
            int skillsDone = 0, skillsOverdue = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                bool sDone = false;
                if (state.Topics != null) state.Topics.TryGetValue(sk.Slug, out sDone);
                if (sDone) { skillsDone++; continue; }
                DateTime latestEnd = DateTime.MinValue;
                for (int wi = 0; wi < sk.WeekIds.Length; wi++)
                {
                    WeekDef wd = Catalog.Weeks.FirstOrDefault(w => w.Id == sk.WeekIds[wi]);
                    if (wd != null) { DateTime we = DateTime.Parse(wd.StartIso).AddDays(6); if (we > latestEnd) latestEnd = we; }
                }
                if (latestEnd != DateTime.MinValue && latestEnd < today) skillsOverdue++;
            }
            int projDone = 0, projOverdue = 0;
            for (int i = 0; i < Catalog.Projects.Count; i++)
            {
                ProjectDef pr = Catalog.Projects[i];
                bool pDone = false;
                if (state.Projects != null) state.Projects.TryGetValue(pr.Id, out pDone);
                if (pDone) { projDone++; continue; }
                WeekDef wd = Catalog.Weeks.FirstOrDefault(w => w.Id == pr.Week);
                if (wd != null && DateTime.Parse(wd.StartIso).AddDays(6) < today) projOverdue++;
            }
            PaceLevel spLvl = (skillsOverdue >= 2 || projOverdue >= 2) ? PaceLevel.Behind : ((skillsOverdue > 0 || projOverdue > 0) ? PaceLevel.AtRisk : PaceLevel.OnTrack);
            r.Checks.Add(new PaceCheckRow
            {
                Pillar = "Skills & Projects",
                Level = spLvl,
                Metric = skillsDone + "/35 · " + projDone + "/18",
                Summary = (skillsOverdue == 0 && projOverdue == 0)
                    ? ((35 - skillsDone) + " skill(s) & " + (18 - projDone) + " project(s) upcoming — none overdue.")
                    : (skillsOverdue + " overdue skill(s) · " + projOverdue + " overdue project(s)!"),
                ActionLabel = skillsOverdue >= projOverdue ? "Open Skills" : "Open Projects",
                ActionTarget = skillsOverdue >= projOverdue ? "app:skills" : "app:projects"
            });

            // 8. Spaced Recap Due (elapsed weeks only!)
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

            // 9. Syllabus Tracker Checkboxes
            if (repo.SyllabusTotal > 0)
            {
                int sylLeft = Math.Max(0, repo.SyllabusTotal - repo.SyllabusDone);
                r.Checks.Add(new PaceCheckRow
                {
                    Pillar = "Syllabus Tracker",
                    Level = PaceLevel.OnTrack,
                    Metric = repo.SyllabusDone + " / " + repo.SyllabusTotal,
                    Summary = sylLeft + " checkbox(es) remaining across full 48-week syllabus.",
                    ActionLabel = "Read Tracker",
                    ActionTarget = "doc:01-Roadmap/syllabus-tracker.md"
                });
            }

            // 10. Certification Countdown Pressure
            AddCertReadinessCheck(r, today, state);

            // 11. GitHub Repo Sync Health (ProgressDirty excludes unrelated print/*.pdf!)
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
                r.Subtext = "Showing all overdue + missed-today items below — zero silent skips.";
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
                    : "Zero overdue videos, weeks, pillars, labs, or unpushed Git progress.";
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

            PaceReport r1 = Evaluate(new DateTime(2026, 12, 27, 10, 0, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => false, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "1. Pre-start date (Dec 27) has zero false delays", Passed = (r1.Overall == PaceLevel.PreStart && r1.DelayedCount == 0), Detail = "Got: " + r1.Overall + ", delayed=" + r1.DelayedCount });

            PaceReport r2 = Evaluate(new DateTime(2026, 12, 31, 0, 36, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => u == "https://yt/W01/0" || u == "https://yt/W01/1" || u == "https://yt/W01/2", new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "2. Midnight check treats today as DUE TODAY (not delayed)", Passed = (r2.Overall == PaceLevel.OnTrack && r2.OverdueVideos == 0), Detail = "Got: " + r2.Overall + ", overdueVids=" + r2.OverdueVideos });

            PaceReport r3 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => u == "https://yt/W01/0" || u == "https://yt/W01/1", new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "3. 1 past-day video missed triggers GETTING DELAYED", Passed = (r3.Overall == PaceLevel.AtRisk && r3.OverdueVideos == 1), Detail = "Got: " + r3.Overall + ", overdueVids=" + r3.OverdueVideos });

            PaceReport r4 = Evaluate(new DateTime(2027, 1, 2, 12, 0, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => false, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "4. 4+ overdue videos triggers BEHIND SCHEDULE", Passed = (r4.Overall == PaceLevel.Behind && r4.OverdueVideos >= 4), Detail = "Got: " + r4.Overall + ", overdueVids=" + r4.OverdueVideos });

            PaceReport r5 = Evaluate(new DateTime(2027, 1, 5, 9, 0, 0), new ProgressState(), mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "5. Elapsed W01 unchecked flags 1 overdue week", Passed = (r5.OverdueWeeks == 1 && r5.OverdueRecaps == 1), Detail = "Got: overdueWks=" + r5.OverdueWeeks + ", recaps=" + r5.OverdueRecaps });

            ProgressState s6 = new ProgressState();
            s6.Weeks["W01"] = true; s6.RecapDone["W01"] = true; s6.Topics["hardware"] = true; s6.Topics["networking"] = true;
            PaceReport r6 = Evaluate(new DateTime(2027, 1, 5, 9, 0, 0), s6, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "6. Elapsed W01 + Recap + Skills done returns ON TRACK", Passed = (r6.Overall == PaceLevel.OnTrack), Detail = "Got: " + r6.Overall });

            PaceReport r7 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(0, 2), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "7. 2 unpushed Git commits flagged in GitHub Sync", Passed = (r7.Overall == PaceLevel.AtRisk && r7.CatchUps.Any(c => c.Category == "GIT")), Detail = "Got: " + r7.Overall });

            RepoData pdfOnly = mkRepo(0, 0); pdfOnly.DirtyCount = 1;
            PaceReport r8 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), pdfOnly, (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "8. Pre-existing unrelated PDF dirty triggers zero false alarm", Passed = (r8.Overall == PaceLevel.OnTrack), Detail = "Got: " + r8.Overall });

            PaceReport r9 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(1, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "9. Uncommitted progress/notes flagged cleanly", Passed = (r9.Overall == PaceLevel.AtRisk), Detail = "Got: " + r9.Overall });

            ProgressState s10 = new ProgressState();
            for (int i = 0; i < Catalog.Weeks.Count; i++) { s10.Weeks[Catalog.Weeks[i].Id] = true; s10.RecapDone[Catalog.Weeks[i].Id] = true; }
            for (int i = 0; i < Catalog.Skills.Count; i++) s10.Topics[Catalog.Skills[i].Slug] = true;
            for (int i = 0; i < Catalog.Projects.Count; i++) s10.Projects[Catalog.Projects[i].Id] = true;
            PaceReport r10 = Evaluate(new DateTime(2028, 1, 10, 10, 0, 0), s10, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "10. Post-finish (2028) returns COMPLETE without error", Passed = (r10.Overall == PaceLevel.Complete), Detail = "Got: " + r10.Overall });

            ProgressState s11 = new ProgressState();
            s11.DailyLogs["2026-12-30"] = new DailyLog { LabDone = false, RevDone = true, EnglishDone = false, Tasks = new List<DailyTask> { new DailyTask { Id = "x", Text = "t", Done = false } } };
            PaceReport r11 = Evaluate(new DateTime(2026, 12, 31, 9, 0, 0), s11, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "11. Missed past pillars (2) & task (1) flagged", Passed = (r11.OverduePillars == 2 && r11.OverdueTasks == 1), Detail = "Got: pillars=" + r11.OverduePillars + ", tasks=" + r11.OverdueTasks });

            ProgressState s12 = new ProgressState();
            for (int i = 0; i < Catalog.Weeks.Count; i++) { s12.Weeks[Catalog.Weeks[i].Id] = true; s12.RecapDone[Catalog.Weeks[i].Id] = true; }
            for (int i = 0; i < Catalog.Skills.Count; i++) s12.Topics[Catalog.Skills[i].Slug] = true;
            s12.Topics["azure"] = false;
            for (int i = 0; i < Catalog.Projects.Count; i++) s12.Projects[Catalog.Projects[i].Id] = true;
            PaceReport r12 = Evaluate(new DateTime(2027, 2, 12, 10, 0, 0), s12, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "12. AZ-104 <= 14d away & Azure pending raises AT RISK", Passed = (r12.Overall == PaceLevel.AtRisk && r12.Checks.Any(c => c.Pillar == "Cert Readiness" && c.Level == PaceLevel.AtRisk)), Detail = "Got: " + r12.Overall });

            PaceReport r13 = Evaluate(new DateTime(2026, 12, 31, 10, 0, 0), new ProgressState(), mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string> { "hardware", "networking" }, 10, 44);
            res.Add(new PaceTestResult { Name = "13. Active W01 Q&As (23%) stay ON TRACK until Sun Jan 03", Passed = (r13.Overall == PaceLevel.OnTrack && r13.Checks.Any(c => c.Pillar == "Q&A Bank Mastery" && c.Level == PaceLevel.OnTrack)), Detail = "Got: " + r13.Overall });

            ProgressState s14 = new ProgressState(); s14.Weeks["W01"] = true; s14.RecapDone["W01"] = true; s14.Topics["hardware"] = true; s14.Topics["networking"] = true;
            PaceReport r14 = Evaluate(new DateTime(2027, 1, 5, 10, 0, 0), s14, mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string> { "hardware", "networking" }, 10, 44);
            res.Add(new PaceTestResult { Name = "14. Past-due W01 Q&As (23% on Jan 05) flag GETTING DELAYED", Passed = (r14.Overall == PaceLevel.AtRisk && r14.Checks.Any(c => c.Pillar == "Q&A Bank Mastery" && c.Level == PaceLevel.AtRisk)), Detail = "Got: " + r14.Overall });

            // 15. Afternoon after 10:05 AM slot flags today's unwatched video
            PaceReport r15 = Evaluate(new DateTime(2027, 1, 1, 18, 53, 0), new ProgressState(), mkRepo(0, 0), oneVidPerDay, u => u != "https://yt/W01/4", new List<string>(), 0, 0);
            res.Add(new PaceTestResult { Name = "15. After 10:05 AM slot, today's missed video appears in queue", Passed = (r15.TodaySlotPassed && r15.TodayDueVideos == 1 && r15.CatchUps.Any(c => c.Category.StartsWith("TODAY"))), Detail = "Got: " + r15.Overall + ", todayDue=" + r15.TodayDueVideos });

            // 16. Pending Day-0 lab setup step surfaced in Phase 1 Labs & queue
            List<LabStepItem> d0 = new List<LabStepItem> { new LabStepItem { Id = "d0_5", Title = "Install Docker CLI" } };
            PaceReport r16 = Evaluate(new DateTime(2027, 1, 1, 9, 0, 0), new ProgressState(), mkRepo(0, 0), (w, d) => new List<VideoItem>(), u => true, new List<string>(), 0, 0, d0, 10, 9);
            res.Add(new PaceTestResult { Name = "16. Unfinished Day-0 lab setup step flagged in Catch-Up Queue", Passed = (r16.PendingLabsCount == 1 && r16.CatchUps.Any(c => c.Category == "LAB SETUP")), Detail = "Got: " + r16.Overall + ", labs=" + r16.PendingLabsCount });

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
            Button tstBtn = Theme.ActionButton(showSelfTests ? "Hide Tests" : "Run 16 Tests", Theme.Card, Theme.Sky, Theme.Sky, 9, 4, 10.5);
            tstBtn.Margin = new Thickness(6, 0, 0, 0);
            tstBtn.Click += delegate { onToggleSelfTests(); };
            snoozeRow.Children.Add(tstBtn);
            hr.Children.Add(snoozeRow);

            Grid.SetColumn(hr, 1);
            hg.Children.Add(hr);
            hero.Child = hg;
            sp.Children.Add(hero);

            if (report.CatchUps.Count > 0)
            {
                Border qCard = Theme.SectionCard(new Thickness(16, 13, 16, 10), new Thickness(0, 0, 0, 12), Theme.Warn);
                StackPanel qs = new StackPanel();
                qs.Children.Add(new TextBlock { Text = "PRIORITY CATCH-UP QUEUE (" + report.CatchUps.Count + " — ALL OVERDUE, MISSED-TODAY & SETUP ITEMS)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(0, 0, 0, 8) });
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
                    Button ab = Theme.ActionButton(c.ActionLabel, LevelBg(c.Severity), LevelColor(c.Severity), LevelFg(c.Severity), 11, 5, 11);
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

            sp.Children.Add(new TextBlock { Text = "ALL-REPO HEALTH SCORECARD (" + report.Checks.Count + " PILLARS)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 8) });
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
