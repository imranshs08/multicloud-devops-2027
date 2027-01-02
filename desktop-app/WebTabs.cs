using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MediaBrush = System.Windows.Media.Brush;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class AuditRow
    {
        public string Sort { get; set; }
        public string Kind { get; set; } // tool, exam, break, rev
        public string Label { get; set; }
        public string Dates { get; set; }
        public string Name { get; set; }
        public string Planned { get; set; }
        public string Needed { get; set; }
        public string Surplus { get; set; }
        public string Badge { get; set; }
        public string Note { get; set; }
    }

    public class RecapRow
    {
        public string Id { get; set; }
        public string Dates { get; set; }
        public string Topic { get; set; }
        public string D7 { get; set; }
        public string D30 { get; set; }
        public string Drill { get; set; }
        public bool IsMilestone { get; set; }
    }

    public class LabStepItem
    {
        public string SectionTitle { get; set; }
        public string Id { get; set; }
        public string Kind { get; set; }
        public string TagLabel { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public string Cmd { get; set; }
        public string Note { get; set; }
        public string Explain { get; set; }
        public string Work { get; set; }
        public string Flags { get; set; }
        public string Check { get; set; }
    }

    public static class WebDataParser
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };

        private static readonly Dictionary<string, string> WkStart = new Dictionary<string, string> {
            {"W01","2026-12-28"},{"W02","2027-01-04"},{"W03","2027-01-11"},{"W04","2027-01-18"},
            {"W05","2027-01-25"},{"W06","2027-02-01"},{"W07","2027-02-08"},{"W08","2027-02-15"},
            {"W09","2027-02-22"},{"W10","2027-03-01"},{"W11","2027-03-08"},{"W12","2027-03-15"},
            {"W13","2027-03-22"},{"W14","2027-03-29"},{"W15","2027-04-05"},{"W16","2027-04-12"},
            {"W17","2027-04-19"},{"W18","2027-04-26"},{"W19","2027-05-03"},{"W20","2027-05-10"},
            {"W21","2027-05-17"},{"W22","2027-05-24"},{"W23","2027-05-31"},{"W24","2027-06-07"},
            {"W25","2027-06-21"},{"W26","2027-06-28"},{"W27","2027-07-05"},{"W28","2027-07-12"},
            {"W29","2027-07-19"},{"W30","2027-08-02"},{"W31","2027-08-09"},{"W32","2027-08-16"},
            {"W33","2027-08-23"},{"W34","2027-08-30"},{"W35","2027-09-06"},{"W36","2027-09-13"},
            {"W37","2027-09-20"},{"W38","2027-09-27"},{"W39","2027-10-11"},{"W40","2027-10-18"},
            {"W41","2027-10-25"},{"W42","2027-11-01"},{"W43","2027-11-08"},{"W44","2027-11-22"},
            {"W45","2027-11-29"},{"W46","2027-12-06"},{"W47","2027-12-13"},{"W48","2027-12-20"}
        };

        private static string FormatWkRange(string wkLabel, string name)
        {
            if (name == "Hardware & RAID") return "Mon Dec 28 – Tue Dec 29, 2026 (2×2h)";
            if (name == "Networking & CIDR") return "Wed Dec 30 – Sun Jan 03, 2027 (3×2h + 2×5h)";
            string[] split = wkLabel.Split('·');
            string part = split.Length > 1 ? split[1] : wkLabel;
            string[] segs = part.Split(',');
            List<string> lines = new List<string>();
            for (int i = 0; i < segs.Length; i++)
            {
                Match m = Regex.Match(segs[i].Trim(), @"(W\d+)(?:\s*[–-]\s*(W\d+))?");
                if (!m.Success) continue;
                string w1 = m.Groups[1].Value;
                string w2 = m.Groups[2].Success ? m.Groups[2].Value : w1;
                if (!WkStart.ContainsKey(w1) || !WkStart.ContainsKey(w2)) continue;
                DateTime s = DateTime.Parse(WkStart[w1]);
                DateTime e = DateTime.Parse(WkStart[w2]).AddDays(6);
                lines.Add(s.ToString("MMM dd") + " – " + e.ToString("MMM dd, yyyy"));
            }
            return string.Join(" + ", lines.ToArray());
        }

        private static string FirstIso(string wkLabel)
        {
            Match m = Regex.Match(wkLabel, @"W\d+");
            if (m.Success && WkStart.ContainsKey(m.Value)) return WkStart[m.Value];
            return "2027-12-31";
        }

        public static List<AuditRow> LoadHoursAudit(string repoRoot)
        {
            List<AuditRow> list = new List<AuditRow>();
            try
            {
                string path = IOPath.Combine(repoRoot, "hours-audit.html");
                if (File.Exists(path))
                {
                    string html = File.ReadAllText(path, Encoding.UTF8);
                    Match m = Regex.Match(html, @"const DATA\s*=\s*(\[[\s\S]*?\]);");
                    if (m.Success)
                    {
                        ArrayList rows = Json.Deserialize<ArrayList>(m.Groups[1].Value);
                        for (int i = 0; i < rows.Count; i++)
                        {
                            ArrayList r = rows[i] as ArrayList;
                            if (r == null || r.Count < 7) continue;
                            string wk = Convert.ToString(r[0]);
                            string name = Convert.ToString(r[1]);
                            int pl = Convert.ToInt32(r[3]);
                            int rl = Convert.ToInt32(r[4]);
                            list.Add(new AuditRow
                            {
                                Sort = FirstIso(wk),
                                Kind = "tool",
                                Label = wk,
                                Dates = FormatWkRange(wk, name),
                                Name = name,
                                Planned = pl + " h",
                                Needed = rl + " h",
                                Surplus = "+" + (pl - rl) + " h",
                                Badge = "Enough",
                                Note = Convert.ToString(r[6])
                            });
                        }
                    }
                }
            }
            catch { }

            // Exams, Free/Recharge Periods & Revision / Optional Sprints
            list.Add(new AuditRow { Sort = "2026-12-28", Kind = "rev", Label = "Built-In · W01–W48", Dates = "Inside 960h (D+1/7/30/90 + Q&A)", Name = "Spaced Recap (Built-In Revision)", Planned = "144 h*", Needed = "Core", Surplus = "—", Badge = "Built-In", Note = "Already inside 960h core (not double-counted)." });
            list.Add(new AuditRow { Sort = "2027-02-21", Kind = "exam", Label = "Exam #1 · W08", Dates = "Sun Feb 21, 2027", Name = "Microsoft AZ-104 Exam", Planned = "0 h", Needed = "Exam", Surplus = "—", Badge = "Exam Day", Note = "Target: ≥85% mocks before booking. Nightly teardown keeps Azure $0." });
            list.Add(new AuditRow { Sort = "2027-04-11", Kind = "exam", Label = "Exam #2 · W15", Dates = "Sun Apr 11, 2027", Name = "CKA (Kubernetes Administrator)", Planned = "0 h", Needed = "Exam", Surplus = "—", Badge = "Exam Day", Note = "7 full weeks before June 1! killer.sh ≥85–90%, etcd restore <6 min." });
            list.Add(new AuditRow { Sort = "2027-04-12", Kind = "rev", Label = "Sprint R1 · Opt.", Dates = "After W15 (Mid Apr)", Name = "R1 · Foundations + AZ-104 + CKA", Planned = "+20 h", Needed = "Opt.", Surplus = "—", Badge = "Optional", Note = "Cross-stack drill: CIDR, lsof +L1, Entra RBAC, etcd restore & crictl." });
            list.Add(new AuditRow { Sort = "2027-05-23", Kind = "exam", Label = "Exam #3 · W21", Dates = "Sun May 23, 2027", Name = "AWS SAA-C03 Exam (Optional)", Planned = "0 h", Needed = "Exam", Surplus = "—", Badge = "Optional", Note = "All 3 cloud/K8s certs locked before June 1! W22 = buffer week." });
            list.Add(new AuditRow { Sort = "2027-05-30", Kind = "rev", Label = "Sprint R2 · Opt.", Dates = "After W22 (Late May)", Name = "R2 · AWS + DB Ops + Pre-June Lock", Planned = "+20 h", Needed = "Opt.", Surplus = "—", Badge = "Optional", Note = "Multi-AZ VPC + ALB + RDS restore drill + verify all 3 certs." });
            list.Add(new AuditRow { Sort = "2027-06-14", Kind = "break", Label = "Free · Break #1", Dates = "Mon Jun 14 – Sun Jun 20, 2027", Name = "Recharge Week #1 (Post-W24)", Planned = "0 h", Needed = "Rest", Surplus = "—", Badge = "7 Free Days", Note = "Guilt-free rest after Foundations + 3 Certs + Nginx + GitLab/Maven." });
            list.Add(new AuditRow { Sort = "2027-07-26", Kind = "break", Label = "Free · Break #2", Dates = "Mon Jul 26 – Sun Aug 01, 2027", Name = "Recharge Week #2 (Post-W29)", Planned = "0 h", Needed = "Rest", Surplus = "—", Badge = "7 Free Days", Note = "Rest after Terraform (40h), Jenkins, Trivy/cosign, OIDC & Ansible." });
            list.Add(new AuditRow { Sort = "2027-10-03", Kind = "rev", Label = "Sprint R3 · Opt.", Dates = "After W38 (Early Oct)", Name = "R3 · TF + OIDC + Vault + GitOps + Obs", Planned = "+20 h", Needed = "Opt.", Surplus = "—", Badge = "Optional", Note = "End-to-end TF via OIDC + Vault/ESO + Argo CD + Flask → OTel/Loki/Prom." });
            list.Add(new AuditRow { Sort = "2027-10-04", Kind = "break", Label = "Free · Break #3", Dates = "Mon Oct 04 – Sun Oct 10, 2027", Name = "Recharge Week #3 (Post-W38)", Planned = "0 h", Needed = "Rest", Surplus = "—", Badge = "7 Free Days", Note = "Rest after DevSecOps, Vault/ESO, GitOps, Python/Boto3 & Obs." });
            list.Add(new AuditRow { Sort = "2027-11-15", Kind = "break", Label = "Free · Break #4", Dates = "Mon Nov 15 – Sun Nov 21, 2027", Name = "Recharge Week #4 (Post-W43)", Planned = "0 h", Needed = "Rest", Surplus = "—", Badge = "7 Free Days", Note = "Rest after GenAI/RAG, 4 mocks, System Design & before OpenShift 4." });
            list.Add(new AuditRow { Sort = "2027-12-26", Kind = "exam", Label = "Exam #4 · W48", Dates = "Sun Dec 26, 2027+", Name = "Red Hat EX280 OpenShift 4 (Opt)", Planned = "0 h", Needed = "Exam", Surplus = "—", Badge = "Optional", Note = "EX280-ready after 5-week OpenShift sprint, OCP-1 & 2 timed mocks." });
            list.Add(new AuditRow { Sort = "2027-12-26", Kind = "rev", Label = "Sprint R4 · Opt.", Dates = "After W48 (Late Dec)", Name = "R4 · Grand All-Stack Simulation", Planned = "+20 h", Needed = "Opt.", Surplus = "—", Badge = "Optional", Note = "Timed 4-hr drill across all 35 skills + OpenShift Re-encrypt Route." });
            list.Add(new AuditRow { Sort = "2027-12-27", Kind = "break", Label = "Free · Finale", Dates = "Mon Dec 27 – Fri Dec 31, 2027", Name = "Year-End Celebration & Rest", Planned = "0 h", Needed = "Rest", Surplus = "—", Badge = "5 Free Days", Note = "Plan complete! 48 study wks (960h) + 33 free/celebration days." });

            return list.OrderBy(a => a.Sort).ThenBy(a => a.Kind == "tool" ? 0 : 1).ToList();
        }

        public static List<RecapRow> LoadRecapRows(string repoRoot)
        {
            List<RecapRow> list = new List<RecapRow>();
            try
            {
                string path = IOPath.Combine(repoRoot, "recap-plan.html");
                if (!File.Exists(path)) return list;
                string html = File.ReadAllText(path, Encoding.UTF8);
                Match m = Regex.Match(html, @"const ROWS\s*=\s*(\[[\s\S]*?\]);");
                if (!m.Success) return list;
                ArrayList rows = Json.Deserialize<ArrayList>(m.Groups[1].Value);
                for (int i = 0; i < rows.Count; i++)
                {
                    ArrayList r = rows[i] as ArrayList;
                    if (r == null || r.Count < 9) continue;
                    list.Add(new RecapRow
                    {
                        Id = Convert.ToString(r[0]),
                        Dates = Convert.ToString(r[1]),
                        Topic = Convert.ToString(r[2]),
                        D7 = Convert.ToString(r[3]),
                        D30 = Convert.ToString(r[5]),
                        Drill = Convert.ToString(r[7]),
                        IsMilestone = Convert.ToBoolean(r[8])
                    });
                }
            }
            catch { }
            return list;
        }

        public static List<LabStepItem> LoadPhase1Labs(string repoRoot)
        {
            List<LabStepItem> list = new List<LabStepItem>();
            try
            {
                string path = IOPath.Combine(repoRoot, "labs-phase1.html");
                if (!File.Exists(path)) return list;
                string html = File.ReadAllText(path, Encoding.UTF8);
                Match m = Regex.Match(html, @"const SECTIONS\s*=\s*(\[[\s\S]*?\]);\s*const KEY");
                if (!m.Success) return list;
                string src = m.Groups[1].Value;

                List<string> secObjs = SplitTopLevelJsObjects(src);
                for (int si = 0; si < secObjs.Count; si++)
                {
                    string secBody = secObjs[si];
                    string secTitle = ExtractJsField(secBody, "title");
                    int stepsKeyIdx = secBody.IndexOf("steps:");
                    if (stepsKeyIdx < 0) continue;
                    int arrStart = secBody.IndexOf('[', stepsKeyIdx);
                    if (arrStart < 0) continue;
                    string stepsArr = ExtractBalancedBracket(secBody, arrStart, '[', ']');
                    List<string> stepObjs = SplitTopLevelJsObjects(stepsArr);
                    for (int oi = 0; oi < stepObjs.Count; oi++)
                    {
                        string b = stepObjs[oi];
                        string id = ExtractJsField(b, "id");
                        if (string.IsNullOrEmpty(id)) continue;
                        list.Add(new LabStepItem
                        {
                            SectionTitle = secTitle,
                            Id = id,
                            Kind = ExtractJsField(b, "kind"),
                            TagLabel = ExtractJsField(b, "tagLabel"),
                            Title = ExtractJsField(b, "title"),
                            Desc = ExtractJsField(b, "desc"),
                            Cmd = ExtractJsField(b, "cmd"),
                            Note = ExtractJsField(b, "note"),
                            Explain = ExtractJsField(b, "explain"),
                            Work = ExtractJsField(b, "work"),
                            Flags = ExtractJsField(b, "flags"),
                            Check = ExtractJsField(b, "check")
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        private static string ExtractBalancedBracket(string src, int startIdx, char openCh, char closeCh)
        {
            int depth = 0;
            char quote = '\0';
            for (int i = startIdx; i < src.Length; i++)
            {
                char ch = src[i];
                if (quote != '\0')
                {
                    if (ch == '\\' && i + 1 < src.Length) { i++; continue; }
                    if (ch == quote) quote = '\0';
                    continue;
                }
                if (ch == '"' || ch == '\'' || ch == '`') { quote = ch; continue; }
                if (ch == openCh) depth++;
                else if (ch == closeCh)
                {
                    depth--;
                    if (depth == 0) return src.Substring(startIdx, i - startIdx + 1);
                }
            }
            return src.Substring(startIdx);
        }

        private static List<string> SplitTopLevelJsObjects(string arrayText)
        {
            List<string> result = new List<string>();
            int arrDepth = 0;
            int objDepth = 0;
            int objStart = -1;
            char quote = '\0';
            for (int i = 0; i < arrayText.Length; i++)
            {
                char ch = arrayText[i];
                if (quote != '\0')
                {
                    if (ch == '\\' && i + 1 < arrayText.Length) { i++; continue; }
                    if (ch == quote) quote = '\0';
                    continue;
                }
                if (ch == '"' || ch == '\'' || ch == '`') { quote = ch; continue; }
                if (ch == '[' && objDepth == 0) { arrDepth++; continue; }
                if (ch == ']' && objDepth == 0) { arrDepth--; continue; }
                if (arrDepth == 1 && ch == '{')
                {
                    if (objDepth == 0) objStart = i + 1;
                    objDepth++;
                }
                else if (objDepth > 0 && ch == '}')
                {
                    objDepth--;
                    if (objDepth == 0 && objStart >= 0)
                    {
                        result.Add(arrayText.Substring(objStart, i - objStart));
                        objStart = -1;
                    }
                }
            }
            return result;
        }

        private static string ExtractJsField(string objBody, string fieldName)
        {
            Match m = Regex.Match(objBody, @"(?:^|[,\s])" + Regex.Escape(fieldName) + @"\s*:\s*");
            if (!m.Success) return "";
            int idx = m.Index + m.Length;
            if (idx >= objBody.Length) return "";
            char q = objBody[idx];
            if (q != '"' && q != '\'' && q != '`') return "";
            StringBuilder sb = new StringBuilder();
            for (int i = idx + 1; i < objBody.Length; i++)
            {
                char ch = objBody[i];
                if (ch == '\\' && i + 1 < objBody.Length)
                {
                    char nx = objBody[i + 1];
                    if (nx == 'n') sb.Append('\n');
                    else if (nx == 'r') sb.Append('\r');
                    else if (nx == 't') sb.Append('\t');
                    else sb.Append(nx);
                    i++;
                    continue;
                }
                if (ch == q) break;
                sb.Append(ch);
            }
            return sb.ToString();
        }

        public static bool IsBreakDay(DateTime d)
        {
            string iso = d.ToString("yyyy-MM-dd");
            string[][] brks = new string[][] {
                new string[] { "2027-06-14", "2027-06-20" },
                new string[] { "2027-07-26", "2027-08-01" },
                new string[] { "2027-10-04", "2027-10-10" },
                new string[] { "2027-11-15", "2027-11-21" }
            };
            for (int i = 0; i < brks.Length; i++)
            {
                if (string.CompareOrdinal(iso, brks[i][0]) >= 0 && string.CompareOrdinal(iso, brks[i][1]) <= 0)
                    return true;
            }
            return false;
        }
    }

    public static class WebTabsUI
    {
        public static readonly string[][] DocsCatalog = new string[][] {
            new string[] { "01-Roadmap/5-month-master-plan.md", "48-Week Zero-Gap Plan" },
            new string[] { "01-Roadmap/weekly-must-know-concepts.md", "Weekly Must-Knows (W01–W48)" },
            new string[] { "01-Roadmap/35-topics-short-notes.md", "35-Topic Deep Short Notes" },
            new string[] { "01-Roadmap/interview-memory-short-notes.md", "50 Interview Memory Hooks" },
            new string[] { "01-Roadmap/course-resources-guide.md", "YouTube Watch / Skip Guide" },
            new string[] { "01-Roadmap/video-duration-audit.md", "Video Duration Audit (127)" },
            new string[] { "01-Roadmap/syllabus-tracker.md", "Full Syllabus Tracker" },
            new string[] { "01-Roadmap/daily-time-blocks.md", "Daily 2h/5h Blueprint" },
            new string[] { "01-Roadmap/spaced-recap-plan.md", "Spaced Recap Strategy" },
            new string[] { "02-Foundations/README.md", "02-Foundations Hub" },
            new string[] { "07-Projects-Portfolio/README.md", "18 Projects Index" },
            new string[] { "08-Certifications/README.md", "Certifications Hub" },
            new string[] { "09-Interview-Prep/README.md", "Interview Prep Hub" },
            new string[] { "10-Career-and-SoftSkills/README.md", "Career & Soft Skills" },
            new string[] { "11-OpenShift/README.md", "OpenShift 4 Hub" }
        };

        public static void OpenEdgeAppMode(string url)
        {
            string[] candidates = new string[] {
                @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Microsoft\Edge\Application\msedge.exe"
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
                    try { Process.Start(new ProcessStartInfo(candidates[i], "--app=" + url) { UseShellExecute = true }); return; } catch { }
                }
            }
            TrackerEngine.OpenUrl(url);
        }

        public static UIElement BuildHoursAudit(TrackerEngine eng, string filter, Action<string> onFilter)
        {
            StackPanel sp = new StackPanel();
            List<AuditRow> rows = WebDataParser.LoadHoursAudit(eng.RepoRoot);

            // Interactive Hours -> Finish Date Calculator
            Border calc = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 11) };
            WrapPanel cw = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            TextBox startIn = new TextBox { Text = "2026-12-28", Width = 104, Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(7, 5, 7, 5), FontSize = 12, Margin = new Thickness(0, 0, 10, 4) };
            TextBox hrsIn = new TextBox { Text = "960", Width = 68, Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(7, 5, 7, 5), FontSize = 12, Margin = new Thickness(0, 0, 10, 4) };
            CheckBox brkCb = new CheckBox { Content = " Skip 4 breaks ", IsChecked = true, Foreground = Theme.Text, FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 4) };
            CheckBox sprCb = new CheckBox { Content = " +80h R1–R4 ", IsChecked = false, Foreground = Theme.Text, FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 4) };
            TextBlock outTxt = new TextBlock { FontSize = 13, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 4) };

            Action recalc = delegate
            {
                DateTime cur;
                if (!DateTime.TryParse(startIn.Text.Trim(), out cur)) cur = new DateTime(2026, 12, 28);
                int hrs;
                if (!int.TryParse(hrsIn.Text.Trim(), out hrs) || hrs < 1) hrs = 960;
                if (sprCb.IsChecked == true) hrs += 80;
                int rem = hrs, days = 0, bdays = 0, guard = 0;
                while (rem > 0 && guard++ < 3650)
                {
                    if (brkCb.IsChecked == true && WebDataParser.IsBreakDay(cur)) bdays++;
                    else
                    {
                        int cap = (cur.DayOfWeek == DayOfWeek.Saturday || cur.DayOfWeek == DayOfWeek.Sunday) ? 5 : 2;
                        rem -= cap;
                        days++;
                    }
                    if (rem > 0) cur = cur.AddDays(1);
                }
                outTxt.Text = "Finish: " + cur.ToString("ddd MMM dd, yyyy") + "  (" + hrs + "h · " + days + " study days" + (bdays > 0 ? " · +" + bdays + " rest days" : "") + ")";
            };
            startIn.TextChanged += delegate { recalc(); };
            hrsIn.TextChanged += delegate { recalc(); };
            brkCb.Click += delegate { recalc(); };
            sprCb.Click += delegate { recalc(); };
            recalc();

            cw.Children.Add(new TextBlock { Text = "Start: ", FontSize = 11.5, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 4) });
            cw.Children.Add(startIn);
            cw.Children.Add(new TextBlock { Text = "Hours: ", FontSize = 11.5, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 4) });
            cw.Children.Add(hrsIn);
            cw.Children.Add(brkCb);
            cw.Children.Add(sprCb);
            cw.Children.Add(outTxt);
            calc.Child = cw;
            sp.Children.Add(calc);

            // Filter bar
            WrapPanel fb = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            string[][] opts = new string[][] {
                new string[] { "all", "All Timeline (" + rows.Count + ")" },
                new string[] { "tool", "Tools & Core (960h)" },
                new string[] { "exam", "Exams & Certs (4)" },
                new string[] { "break", "Free / Recharge (33d)" },
                new string[] { "rev", "Revision & Sprints" }
            };
            for (int i = 0; i < opts.Length; i++)
            {
                string fv = opts[i][0];
                bool act = (filter == fv);
                Button b = Theme.ActionButton(opts[i][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 10, 5, 11);
                b.Margin = new Thickness(0, 0, 6, 4);
                b.Click += delegate { onFilter(fv); };
                fb.Children.Add(b);
            }
            sp.Children.Add(fb);

            List<AuditRow> filtered = rows.Where(r => filter == "all" || r.Kind == filter).ToList();
            for (int i = 0; i < filtered.Count; i++)
            {
                AuditRow r = filtered[i];
                MediaBrush bg = r.Kind == "exam" ? Theme.BrushArgb(255, 45, 36, 15) : (r.Kind == "break" ? Theme.BrushArgb(255, 34, 26, 56) : (r.Kind == "rev" ? Theme.BlueBg : Theme.Panel));
                MediaBrush bd = r.Kind == "exam" ? Theme.Warn : (r.Kind == "break" ? Theme.Indigo : (r.Kind == "rev" ? Theme.BlueBorder : Theme.Border));
                MediaBrush fg = r.Kind == "exam" ? Theme.Warn : (r.Kind == "break" ? Theme.Indigo : (r.Kind == "rev" ? Theme.BlueText : Theme.GreenText));

                Border row = new Border { Background = bg, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 6) };
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(135) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(78) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) });

                TextBlock c0 = new TextBlock { Text = r.Label, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
                TextBlock c1 = new TextBlock { Text = r.Dates, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.BlueText, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                StackPanel c2 = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                c2.Children.Add(new TextBlock { Text = r.Name, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap });
                c2.Children.Add(new TextBlock { Text = r.Note, FontSize = 10.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                TextBlock c3 = new TextBlock { Text = r.Planned, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = fg, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                Border bdg = new Border { Background = Theme.PanelSoft, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(999), Padding = new Thickness(7, 2, 7, 2), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                bdg.Child = new TextBlock { Text = r.Badge, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = fg };

                Grid.SetColumn(c0, 0); Grid.SetColumn(c1, 1); Grid.SetColumn(c2, 2); Grid.SetColumn(c3, 3); Grid.SetColumn(bdg, 4);
                g.Children.Add(c0); g.Children.Add(c1); g.Children.Add(c2); g.Children.Add(c3); g.Children.Add(bdg);
                row.Child = g;
                sp.Children.Add(row);
            }
            return sp;
        }

        public static UIElement BuildSpacedRecap(TrackerEngine eng, string filter, Action<string> onFilter)
        {
            StackPanel sp = new StackPanel();
            List<RecapRow> rows = WebDataParser.LoadRecapRows(eng.RepoRoot);
            int doneCnt = rows.Count(r => { bool d; return eng.State.RecapDone != null && eng.State.RecapDone.TryGetValue(r.Id, out d) && d; });

            Border top = new Border { Background = Theme.Panel, BorderBrush = Theme.Indigo, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 10) };
            StackPanel ts = new StackPanel();
            ts.Children.Add(new TextBlock { Text = "SPACED RECAP & RETENTION MATRIX  ·  " + doneCnt + " / " + rows.Count + " WEEKS DONE  ·  144h Built-In + 4 Optional R1–R4 Sprints (+80h)", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo });
            Border pb = Theme.ProgressBar(rows.Count > 0 ? (doneCnt * 100.0 / rows.Count) : 0, Theme.Indigo, 6);
            pb.Margin = new Thickness(0, 7, 0, 0);
            ts.Children.Add(pb);
            top.Child = ts;
            sp.Children.Add(top);

            WrapPanel fb = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            string[][] opts = new string[][] {
                new string[] { "all", "All 48 Weeks" },
                new string[] { "todo", "Remaining" },
                new string[] { "done", "Completed" },
                new string[] { "mile", "Integration Milestones" }
            };
            for (int i = 0; i < opts.Length; i++)
            {
                string fv = opts[i][0];
                bool act = (filter == fv);
                Button b = Theme.ActionButton(opts[i][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 10, 5, 11);
                b.Margin = new Thickness(0, 0, 6, 4);
                b.Click += delegate { onFilter(fv); };
                fb.Children.Add(b);
            }
            sp.Children.Add(fb);

            for (int i = 0; i < rows.Count; i++)
            {
                RecapRow r = rows[i];
                bool done = false;
                if (eng.State.RecapDone != null) eng.State.RecapDone.TryGetValue(r.Id, out done);
                if (filter == "done" && !done) continue;
                if (filter == "todo" && done) continue;
                if (filter == "mile" && !r.IsMilestone) continue;

                Border row = new Border
                {
                    Background = done ? Theme.GreenBg : (r.IsMilestone ? Theme.BrushArgb(255, 42, 34, 16) : Theme.Panel),
                    BorderBrush = done ? Theme.GreenBorder : (r.IsMilestone ? Theme.Warn : Theme.Border),
                    BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 6)
                };
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0), Cursor = Cursors.Hand };
                RecapRow cap = r;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Id + " · " + cap.Topic, target)) { cb.IsChecked = !target; return; }
                    eng.State.RecapDone[cap.Id] = target;
                    eng.SaveState();
                };
                g.Children.Add(cb);

                StackPanel c1 = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                c1.Children.Add(new TextBlock { Text = r.Id + (r.IsMilestone ? "  ★ MILESTONE" : ""), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = r.IsMilestone ? Theme.Warn : Theme.Sky });
                c1.Children.Add(new TextBlock { Text = r.Dates, FontSize = 10, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                Grid.SetColumn(c1, 1); g.Children.Add(c1);

                StackPanel c2 = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                c2.Children.Add(new TextBlock { Text = r.Topic, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap });
                c2.Children.Add(new TextBlock { Text = "D+7: " + r.D7 + "  |  D+30: " + r.D30, FontSize = 10.5, Foreground = Theme.BlueText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
                Grid.SetColumn(c2, 2); g.Children.Add(c2);

                TextBlock c3 = new TextBlock { Text = "Drill: " + r.Drill, FontSize = 11, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(c3, 3); g.Children.Add(c3);

                row.Child = g;
                sp.Children.Add(row);
            }
            return sp;
        }

        private static string[] LabStepTopics(string stepId)
        {
            if (stepId == "w1_1" || stepId == "w1_2" || stepId == "w1_3" || stepId == "w1_6") return new string[] { "hardware" };
            if (stepId == "w1_4" || stepId == "w1_5") return new string[] { "networking" };
            if (stepId.StartsWith("w2_") || stepId == "w3_1" || stepId == "w3_2" || stepId == "w3_3" || stepId == "w3_4" || stepId == "w3_5") return new string[] { "linux" };
            if (stepId == "w3_6" || stepId == "w3_7") return new string[] { "bash" };
            if (stepId == "w3_8") return new string[] { "git" };
            if (stepId == "w3_9") return new string[] { "linux", "bash", "git" };
            // d0_1..d0_6 (Day-0 WSL2 setup) and c_1 (full safety cleanup) are always unlocked
            return new string[0];
        }

        public static bool IsLabStepUnlocked(TrackerEngine eng, LabStepItem st)
        {
            string[] topics = LabStepTopics(st.Id);
            if (topics.Length == 0) return true;
            for (int i = 0; i < topics.Length; i++)
            {
                if (eng.IsTopicUnlocked(topics[i])) return true;
            }
            return false;
        }

        public static List<LabStepItem> GetUnlockedPendingLabs(TrackerEngine eng, out int totalUnlocked, out int doneUnlocked)
        {
            List<LabStepItem> pending = new List<LabStepItem>();
            totalUnlocked = 0;
            doneUnlocked = 0;
            try
            {
                List<LabStepItem> all = WebDataParser.LoadPhase1Labs(eng.RepoRoot);
                for (int i = 0; i < all.Count; i++)
                {
                    LabStepItem st = all[i];
                    if (!IsLabStepUnlocked(eng, st)) continue;
                    totalUnlocked++;
                    bool done = false;
                    if (eng.State.LabsDone != null) eng.State.LabsDone.TryGetValue(st.Id, out done);
                    if (done) doneUnlocked++;
                    else pending.Add(st);
                }
            }
            catch { }
            return pending;
        }

        public static UIElement BuildPhase1Labs(TrackerEngine eng, string filter, bool completedOnly, Action<string> onFilter, Action<bool> onToggleCompletedOnly)
        {
            StackPanel sp = new StackPanel();
            List<LabStepItem> allSteps = WebDataParser.LoadPhase1Labs(eng.RepoRoot);
            List<LabStepItem> visibleByTopic = completedOnly ? allSteps.Where(s => IsLabStepUnlocked(eng, s)).ToList() : allSteps;
            int doneCnt = allSteps.Count(s => { bool d; return eng.State.LabsDone != null && eng.State.LabsDone.TryGetValue(s.Id, out d) && d; });
            string[] p1Topics = new string[] { "hardware", "networking", "linux", "bash", "git" };
            List<string> unlockedP1 = p1Topics.Where(t => eng.IsTopicUnlocked(t)).ToList();
            int hiddenCnt = allSteps.Count - visibleByTopic.Count;

            Border top = new Border { Background = Theme.Panel, BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 10) };
            StackPanel ts = new StackPanel();
            string unlockedLbl = unlockedP1.Count > 0 ? string.Join(", ", unlockedP1.ToArray()).ToUpperInvariant() : "NONE YET";
            ts.Children.Add(new TextBlock { Text = "PHASE 1 LOCAL LABS (WSL2 UBUNTU · $0 CLOUD COST)  ·  " + doneCnt + " / " + allSteps.Count + " STEPS DONE  ·  UNLOCKED: " + unlockedLbl, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.Green, TextWrapping = TextWrapping.Wrap });
            Border pb = Theme.ProgressBar(allSteps.Count > 0 ? (doneCnt * 100.0 / allSteps.Count) : 0, Theme.Green, 6);
            pb.Margin = new Thickness(0, 7, 0, 0);
            ts.Children.Add(pb);
            top.Child = ts;
            sp.Children.Add(top);

            Border boxInfo = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 10) };
            WrapPanel bi = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            bi.Children.Add(new TextBlock { Text = "LOCAL WSL2 SANDBOX:  Ubuntu-24.04  ·  user: imran_pc  ·  host: Imran-PC  ·  ~/devops-labs/phase1   ", FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.BlueText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 2) });
            Button launchWsl = Theme.ActionButton("Launch Ubuntu ↗", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 9, 3, 10.5);
            launchWsl.Click += delegate
            {
                try { Process.Start(new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 --cd ~") { UseShellExecute = true }); } catch { }
            };
            bi.Children.Add(launchWsl);
            boxInfo.Child = bi;
            sp.Children.Add(boxInfo);

            WrapPanel fb = new WrapPanel { Margin = new Thickness(0, 0, 0, 10), VerticalAlignment = VerticalAlignment.Center };
            CheckBox onlyCb = new CheckBox
            {
                Content = " Completed / Started topics only (" + unlockedP1.Count + " of 5" + (hiddenCnt > 0 ? " · " + hiddenCnt + " hidden" : "") + ")",
                IsChecked = completedOnly,
                Foreground = Theme.GreenText,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 4),
                Cursor = Cursors.Hand
            };
            onlyCb.Click += delegate { onToggleCompletedOnly(onlyCb.IsChecked == true); };
            fb.Children.Add(onlyCb);

            string[][] opts = new string[][] {
                new string[] { "all", "All Steps (" + visibleByTopic.Count + ")" },
                new string[] { "setup", "Setup" },
                new string[] { "lab", "Labs" },
                new string[] { "verify", "Verify" },
                new string[] { "cleanup", "Cleanup" }
            };
            for (int i = 0; i < opts.Length; i++)
            {
                string fv = opts[i][0];
                bool act = (filter == fv);
                Button b = Theme.ActionButton(opts[i][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 10, 5, 11);
                b.Margin = new Thickness(0, 0, 6, 4);
                b.Click += delegate { onFilter(fv); };
                fb.Children.Add(b);
            }
            List<Expander> allGuideExpanders = new List<Expander>();
            bool guidesExpanded = false;
            Button expandAllBtn = Theme.ActionButton("Expand All Guides", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 10, 5, 11);
            expandAllBtn.Margin = new Thickness(4, 0, 6, 4);
            expandAllBtn.Click += delegate
            {
                guidesExpanded = !guidesExpanded;
                for (int gi = 0; gi < allGuideExpanders.Count; gi++) allGuideExpanders[gi].IsExpanded = guidesExpanded;
                expandAllBtn.Content = guidesExpanded ? "Collapse All Guides" : "Expand All Guides";
            };
            fb.Children.Add(expandAllBtn);
            Button webLabsBtn = Theme.ActionButton("Web ↗", Theme.Card, Theme.Border, Theme.Sky, 10, 5, 11);
            webLabsBtn.Margin = new Thickness(0, 0, 6, 4);
            webLabsBtn.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "labs-phase1.html"); };
            fb.Children.Add(webLabsBtn);
            Button fixBtn = Theme.ActionButton("Install & Fixes ↗", Theme.Card, Theme.Warn, Theme.Warn, 10, 5, 11);
            fixBtn.Margin = new Thickness(0, 0, 0, 4);
            fixBtn.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "troubleshooting-guide.html"); };
            fb.Children.Add(fixBtn);
            sp.Children.Add(fb);

            string lastSec = "";
            for (int i = 0; i < visibleByTopic.Count; i++)
            {
                LabStepItem st = visibleByTopic[i];
                if (filter != "all" && st.Kind != filter) continue;
                if (st.SectionTitle != lastSec)
                {
                    lastSec = st.SectionTitle;
                    sp.Children.Add(new TextBlock { Text = lastSec, FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(2, 10, 0, 6) });
                }
                bool done = false;
                if (eng.State.LabsDone != null) eng.State.LabsDone.TryGetValue(st.Id, out done);
                MediaBrush bd = done ? Theme.GreenBorder : (st.Kind == "cleanup" ? Theme.Danger : (st.Kind == "setup" ? Theme.Green : Theme.Border));

                Border card = new Border { Background = done ? Theme.GreenBg : Theme.Panel, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(13, 10, 13, 10), Margin = new Thickness(0, 0, 0, 8) };
                StackPanel cs = new StackPanel();
                Grid hdr = new Grid();
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0), Cursor = Cursors.Hand };
                LabStepItem cap = st;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Title, target)) { cb.IsChecked = !target; return; }
                    eng.State.LabsDone[cap.Id] = target;
                    eng.SaveState();
                };
                hdr.Children.Add(cb);
                TextBlock ttl = new TextBlock { Text = st.Title + "   [" + st.TagLabel + "]", FontSize = 12.5, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(ttl, 1); hdr.Children.Add(ttl);
                Button copyBtn = Theme.ActionButton("Copy", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 10, 4, 11);
                copyBtn.Click += delegate
                {
                    try { Clipboard.SetText(cap.Cmd); copyBtn.Content = "Copied!"; } catch { }
                };
                Grid.SetColumn(copyBtn, 2); hdr.Children.Add(copyBtn);
                cs.Children.Add(hdr);

                if (!string.IsNullOrEmpty(st.Desc))
                    cs.Children.Add(new TextBlock { Text = st.Desc, FontSize = 11.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(26, 4, 0, 5) });

                Border cmdBox = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 2, 0, 0) };
                cmdBox.Child = new TextBox
                {
                    Text = st.Cmd,
                    IsReadOnly = true,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Foreground = Theme.Text,
                    FontFamily = new FontFamily("Consolas"),
                    FontSize = 11.5,
                    TextWrapping = TextWrapping.Wrap
                };
                cs.Children.Add(cmdBox);

                bool hasGuide = !string.IsNullOrEmpty(st.Explain) || !string.IsNullOrEmpty(st.Work) || !string.IsNullOrEmpty(st.Flags) || !string.IsNullOrEmpty(st.Check);
                if (hasGuide)
                {
                    int flagCnt = string.IsNullOrEmpty(st.Flags) ? 0 : st.Flags.Split('\n').Count(x => x.Trim().Length > 0);
                    int checkCnt = string.IsNullOrEmpty(st.Check) ? 0 : st.Check.Split('\n').Count(x => x.Trim().Length > 0);
                    Expander guide = new Expander
                    {
                        Header = "Detailed Lab Guide — Explain · What to Work · Command Flags (" + flagCnt + ") · Checks (" + checkCnt + ")",
                        IsExpanded = false,
                        Foreground = Theme.Sky,
                        FontSize = 11.5,
                        FontWeight = FontWeights.SemiBold,
                        Margin = new Thickness(0, 8, 0, 0),
                        Background = Theme.BrushHex("#070D19"),
                        BorderBrush = Theme.BlueBorder,
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(8, 5, 8, 8)
                    };
                    StackPanel gsp = new StackPanel { Margin = new Thickness(0, 6, 0, 0) };
                    if (!string.IsNullOrEmpty(st.Explain))
                    {
                        Border exCard = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Sky, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(6), Padding = new Thickness(10, 7, 10, 7), Margin = new Thickness(0, 0, 0, 6) };
                        StackPanel exs = new StackPanel();
                        exs.Children.Add(new TextBlock { Text = "WHY THIS LAB MATTERS (PLAIN-ENGLISH EXPLAIN)", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 3) });
                        exs.Children.Add(new TextBlock { Text = st.Explain, FontSize = 11.5, FontWeight = FontWeights.Normal, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, LineHeight = 17 });
                        exCard.Child = exs;
                        gsp.Children.Add(exCard);
                    }
                    if (!string.IsNullOrEmpty(st.Work) || !string.IsNullOrEmpty(st.Check))
                    {
                        Grid twoCol = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                        twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
                        twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        if (!string.IsNullOrEmpty(st.Work))
                        {
                            Border wc = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Indigo, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(6), Padding = new Thickness(10, 7, 10, 7) };
                            StackPanel ws = new StackPanel();
                            ws.Children.Add(new TextBlock { Text = "WHAT TO WORK ON (STEP-BY-STEP)", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, Margin = new Thickness(0, 0, 0, 3) });
                            string[] wlines = st.Work.Split('\n');
                            for (int wi = 0; wi < wlines.Length; wi++)
                            {
                                string wl = wlines[wi].Trim();
                                if (wl.Length == 0) continue;
                                ws.Children.Add(new TextBlock { Text = "• " + wl, FontSize = 11.2, FontWeight = FontWeights.Normal, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 2) });
                            }
                            wc.Child = ws;
                            Grid.SetColumn(wc, 0);
                            twoCol.Children.Add(wc);
                        }
                        if (!string.IsNullOrEmpty(st.Check))
                        {
                            Border cc = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Green, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(6), Padding = new Thickness(10, 7, 10, 7) };
                            StackPanel ccs = new StackPanel();
                            ccs.Children.Add(new TextBlock { Text = "WHAT TO CHECK (EXPECTED OUTPUT)", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Green, Margin = new Thickness(0, 0, 0, 3) });
                            string[] clines = st.Check.Split('\n');
                            for (int ci = 0; ci < clines.Length; ci++)
                            {
                                string cl = clines[ci].Trim();
                                if (cl.Length == 0) continue;
                                ccs.Children.Add(new TextBlock { Text = "✓ " + cl, FontSize = 11.2, FontWeight = FontWeights.Normal, Foreground = Theme.GreenText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 2) });
                            }
                            cc.Child = ccs;
                            Grid.SetColumn(cc, 2);
                            twoCol.Children.Add(cc);
                        }
                        gsp.Children.Add(twoCol);
                    }
                    if (!string.IsNullOrEmpty(st.Flags))
                    {
                        Border fc = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(3, 1, 1, 1), CornerRadius = new CornerRadius(6), Padding = new Thickness(10, 7, 10, 7) };
                        StackPanel fs = new StackPanel();
                        fs.Children.Add(new TextBlock { Text = "COMMAND & FLAG EXPLANATION", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.BlueText, Margin = new Thickness(0, 0, 0, 4) });
                        string[] flines = st.Flags.Split('\n');
                        for (int fi = 0; fi < flines.Length; fi++)
                        {
                            string fl = flines[fi].Trim();
                            if (fl.Length == 0) continue;
                            int sep = fl.IndexOf("::");
                            string tok = sep >= 0 ? fl.Substring(0, sep).Trim() : fl;
                            string dsc = sep >= 0 ? fl.Substring(sep + 2).Trim() : "";
                            Border fr = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5), Padding = new Thickness(7, 4, 7, 4), Margin = new Thickness(0, 0, 0, 4) };
                            Grid fg = new Grid();
                            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(240) });
                            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                            TextBlock ftok = new TextBlock { Text = tok, FontFamily = new FontFamily("Consolas"), FontSize = 10.8, FontWeight = FontWeights.SemiBold, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 8, 0) };
                            TextBlock fdesc = new TextBlock { Text = dsc, FontSize = 11, FontWeight = FontWeights.Normal, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap };
                            Grid.SetColumn(ftok, 0); Grid.SetColumn(fdesc, 1);
                            fg.Children.Add(ftok); fg.Children.Add(fdesc);
                            fr.Child = fg;
                            fs.Children.Add(fr);
                        }
                        fc.Child = fs;
                        gsp.Children.Add(fc);
                    }
                    guide.Content = gsp;
                    allGuideExpanders.Add(guide);
                    cs.Children.Add(guide);
                }

                if (!string.IsNullOrEmpty(st.Note))
                    cs.Children.Add(new TextBlock { Text = "Note: " + st.Note, FontSize = 11, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 6, 0, 0) });

                card.Child = cs;
                sp.Children.Add(card);
            }
            return sp;
        }

        public static UIElement BuildDocsReader(
            TrackerEngine eng, string selectedRel, double fontSize, bool maximized,
            string docFilter, string docFind, bool canBack, bool canFwd,
            Action<string> onSelect, Action onBack, Action onFwd,
            Action<string> onFilter, Action<string> onFind,
            Action<double> onZoom, Action onToggleMax)
        {
            Grid g = new Grid();
            List<KeyValuePair<string, Button>> sideItems = new List<KeyValuePair<string, Button>>();
            TextBlock otherHdr = null;
            List<Button> otherBtns = new List<Button>();

            if (!maximized)
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(252) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                Grid sideRoot = new Grid { Margin = new Thickness(0, 0, 10, 0) };
                sideRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                sideRoot.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

                // Sidebar filename filter box
                DockPanel fltBar = new DockPanel { Margin = new Thickness(0, 0, 4, 7) };
                Button fltClr = Theme.ActionButton("×", Theme.Card, Theme.Border, Theme.Muted, 7, 3, 11);
                fltClr.Margin = new Thickness(4, 0, 0, 0);
                fltClr.ToolTip = "Clear doc filter";
                DockPanel.SetDock(fltClr, Dock.Right);
                fltBar.Children.Add(fltClr);

                TextBox fltBox = new TextBox
                {
                    Text = docFilter ?? "",
                    Background = Theme.PanelSoft,
                    Foreground = Theme.Text,
                    CaretBrush = Theme.Text,
                    BorderBrush = Theme.Border,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8, 4, 8, 4),
                    FontSize = 11.5,
                    ToolTip = "Filter docs & .md filenames..."
                };
                fltBar.Children.Add(fltBox);
                Grid.SetRow(fltBar, 0);
                sideRoot.Children.Add(fltBar);

                ScrollViewer sideScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 0, 4, 0) };
                StackPanel side = new StackPanel();
                if (eng.State.PinnedDocs != null && eng.State.PinnedDocs.Count > 0)
                {
                    side.Children.Add(new TextBlock { Text = "★ PINNED DOCS (" + eng.State.PinnedDocs.Count + ")", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(2, 0, 0, 5) });
                    for (int pi = 0; pi < eng.State.PinnedDocs.Count; pi++)
                    {
                        string pRel = eng.State.PinnedDocs[pi].Replace('\\', '/');
                        bool pAct = string.Equals(selectedRel.Replace('\\', '/'), pRel, StringComparison.OrdinalIgnoreCase);
                        string pName = IOPath.GetFileName(pRel);
                        Button pb = Theme.ActionButton("★ " + pName, pAct ? Theme.BlueBg : Theme.WarnBg, pAct ? Theme.BlueBorder : Theme.Warn, pAct ? Theme.BlueText : Theme.Warn, 9, 4, 10.8);
                        pb.HorizontalContentAlignment = HorizontalAlignment.Left;
                        pb.Margin = new Thickness(0, 0, 0, 3);
                        pb.ToolTip = pRel;
                        string capP = pRel;
                        pb.Click += delegate { onSelect(capP); };
                        side.Children.Add(pb);
                        sideItems.Add(new KeyValuePair<string, Button>(("pinned " + pName + " " + pRel).ToLowerInvariant(), pb));
                    }
                    side.Children.Add(new Border { Height = 1, Background = Theme.Border, Margin = new Thickness(0, 5, 0, 7) });
                }
                side.Children.Add(new TextBlock { Text = "QUICK DOCS & NOTES", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 6) });
                HashSet<string> shown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < DocsCatalog.Length; i++)
                {
                    string rel = DocsCatalog[i][0];
                    string lbl = DocsCatalog[i][1];
                    shown.Add(rel.Replace('\\', '/'));
                    bool act = string.Equals(selectedRel.Replace('\\', '/'), rel.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase);
                    Button db = Theme.ActionButton(lbl, act ? Theme.BlueBg : Theme.Panel, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Text, 9, 5, 11);
                    db.HorizontalContentAlignment = HorizontalAlignment.Left;
                    db.Margin = new Thickness(0, 0, 0, 4);
                    db.ToolTip = rel;
                    string capRel = rel;
                    db.Click += delegate { onSelect(capRel); };
                    side.Children.Add(db);
                    sideItems.Add(new KeyValuePair<string, Button>((lbl + " " + rel).ToLowerInvariant(), db));
                }

                // Automatically group additional .md files: Visual Field Manuals vs Trackers vs Other
                TextBlock fmHdr = null;
                List<Button> fmBtns = new List<Button>();
                TextBlock trHdr = null;
                List<Button> trBtns = new List<Button>();
                try
                {
                    string[] allMd = Directory.GetFiles(eng.RepoRoot, "*.md", SearchOption.AllDirectories);
                    List<string> fieldManuals = new List<string>();
                    List<string> trackers = new List<string>();
                    List<string> extras = new List<string>();
                    for (int i = 0; i < allMd.Length; i++)
                    {
                        if (allMd[i].IndexOf(@"\.git\", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                        string rel = allMd[i].Substring(eng.RepoRoot.Length).TrimStart('\\', '/').Replace('\\', '/');
                        if (shown.Contains(rel)) continue;
                        string file = IOPath.GetFileName(rel);
                        if (file.EndsWith("-notes.md", StringComparison.OrdinalIgnoreCase) && !rel.StartsWith("01-Roadmap/"))
                            fieldManuals.Add(rel);
                        else if (string.Equals(file, "README.md", StringComparison.OrdinalIgnoreCase) && rel.IndexOf('/') >= 0)
                            trackers.Add(rel);
                        else
                            extras.Add(rel);
                    }
                    fieldManuals.Sort(StringComparer.OrdinalIgnoreCase);
                    trackers.Sort(StringComparer.OrdinalIgnoreCase);
                    extras.Sort(StringComparer.OrdinalIgnoreCase);

                    if (fieldManuals.Count > 0)
                    {
                        fmHdr = new TextBlock { Text = "VISUAL FIELD MANUALS (" + fieldManuals.Count + ")", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, Margin = new Thickness(2, 10, 0, 5) };
                        side.Children.Add(fmHdr);
                        for (int i = 0; i < fieldManuals.Count; i++)
                        {
                            string rel = fieldManuals[i];
                            string[] segs = rel.Split('/');
                            string folder = segs.Length >= 2 ? Regex.Replace(segs[segs.Length - 2], @"^\d+-", "").Replace('-', ' ') : IOPath.GetFileNameWithoutExtension(rel);
                            if (folder.Equals("Hardware and Networking", StringComparison.OrdinalIgnoreCase)) folder = "Hardware & RAID";
                            bool act = string.Equals(selectedRel.Replace('\\', '/'), rel, StringComparison.OrdinalIgnoreCase);
                            Button fb = Theme.ActionButton("📘 " + folder, act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Text, 8, 4, 10.5);
                            fb.HorizontalContentAlignment = HorizontalAlignment.Left;
                            fb.Margin = new Thickness(0, 0, 0, 3);
                            fb.ToolTip = rel;
                            string capRel = rel;
                            fb.Click += delegate { onSelect(capRel); };
                            side.Children.Add(fb);
                            sideItems.Add(new KeyValuePair<string, Button>((folder + " " + rel).ToLowerInvariant(), fb));
                            fmBtns.Add(fb);
                        }
                    }

                    if (trackers.Count > 0)
                    {
                        trHdr = new TextBlock { Text = "MODULE TRACKERS (" + trackers.Count + ")", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 10, 0, 5) };
                        side.Children.Add(trHdr);
                        for (int i = 0; i < trackers.Count; i++)
                        {
                            string rel = trackers[i];
                            string[] segs = rel.Split('/');
                            string folder = segs.Length >= 2 ? Regex.Replace(segs[segs.Length - 2], @"^\d+-", "").Replace('-', ' ') : rel;
                            if (folder.Equals("Hardware and Networking", StringComparison.OrdinalIgnoreCase)) folder = "Hardware & RAID";
                            bool act = string.Equals(selectedRel.Replace('\\', '/'), rel, StringComparison.OrdinalIgnoreCase);
                            Button tb = Theme.ActionButton("☐ " + folder, act ? Theme.BlueBg : Theme.PanelSoft, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 8, 4, 10);
                            tb.HorizontalContentAlignment = HorizontalAlignment.Left;
                            tb.Margin = new Thickness(0, 0, 0, 3);
                            tb.ToolTip = rel;
                            string capRel = rel;
                            tb.Click += delegate { onSelect(capRel); };
                            side.Children.Add(tb);
                            sideItems.Add(new KeyValuePair<string, Button>((folder + " readme " + rel).ToLowerInvariant(), tb));
                            trBtns.Add(tb);
                        }
                    }

                    if (extras.Count > 0)
                    {
                        otherHdr = new TextBlock { Text = "OTHER REPO .MD FILES (" + extras.Count + ")", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 10, 0, 5) };
                        side.Children.Add(otherHdr);
                        for (int i = 0; i < extras.Count; i++)
                        {
                            string rel = extras[i];
                            bool act = string.Equals(selectedRel.Replace('\\', '/'), rel, StringComparison.OrdinalIgnoreCase);
                            Button eb = Theme.ActionButton(rel, act ? Theme.BlueBg : Theme.PanelSoft, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 8, 4, 10);
                            eb.HorizontalContentAlignment = HorizontalAlignment.Left;
                            eb.Margin = new Thickness(0, 0, 0, 3);
                            string capRel = rel;
                            eb.Click += delegate { onSelect(capRel); };
                            side.Children.Add(eb);
                            sideItems.Add(new KeyValuePair<string, Button>(rel.ToLowerInvariant(), eb));
                            otherBtns.Add(eb);
                        }
                    }
                }
                catch { }

                side.Children.Add(new TextBlock { Text = "PRINTABLE PDFs", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 10, 0, 6) });
                AddPdfBtn(side, eng.RepoRoot, @"print\MultiCloud-DevOps-OpenShift-2027-Master-Workbook-BW.pdf", "Workbook PDF (180 pp)");
                AddPdfBtn(side, eng.RepoRoot, @"print\MultiCloud-DevOps-2027-Bookmark-Color.pdf", "Color Bookmarks PDF");
                AddPdfBtn(side, eng.RepoRoot, @"print\MultiCloud-DevOps-2027-Visual-Interview-Playbook.pdf", "Visual Playbook (12 pp)");
                sideScroll.Content = side;
                Grid.SetRow(sideScroll, 1);
                sideRoot.Children.Add(sideScroll);

                Action applySideFilter = delegate
                {
                    string q = (fltBox.Text ?? "").Trim().ToLowerInvariant();
                    onFilter(fltBox.Text ?? "");
                    for (int i = 0; i < sideItems.Count; i++)
                    {
                        bool match = string.IsNullOrEmpty(q) || sideItems[i].Key.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
                        sideItems[i].Value.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
                    }
                    if (fmHdr != null)
                    {
                        int vis = fmBtns.Count(b => b.Visibility == Visibility.Visible);
                        fmHdr.Visibility = vis > 0 ? Visibility.Visible : Visibility.Collapsed;
                        fmHdr.Text = "VISUAL FIELD MANUALS (" + vis + ")";
                    }
                    if (trHdr != null)
                    {
                        int vis = trBtns.Count(b => b.Visibility == Visibility.Visible);
                        trHdr.Visibility = vis > 0 ? Visibility.Visible : Visibility.Collapsed;
                        trHdr.Text = "MODULE TRACKERS (" + vis + ")";
                    }
                    if (otherHdr != null)
                    {
                        int vis = otherBtns.Count(b => b.Visibility == Visibility.Visible);
                        otherHdr.Visibility = vis > 0 ? Visibility.Visible : Visibility.Collapsed;
                        otherHdr.Text = "OTHER REPO .MD FILES (" + vis + ")";
                    }
                };
                fltBox.TextChanged += delegate { applySideFilter(); };
                fltClr.Click += delegate { fltBox.Text = ""; fltBox.Focus(); };
                if (!string.IsNullOrEmpty(docFilter)) applySideFilter();

                Grid.SetColumn(sideRoot, 0);
                g.Children.Add(sideRoot);
            }
            else
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            // Rich in-app Markdown reader pane (fills full height & width!)
            Border reader = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 10, 14, 10) };
            Grid rGrid = new Grid();
            rGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            WrapPanel rTop = new WrapPanel { Margin = new Thickness(0, 0, 0, 8), VerticalAlignment = VerticalAlignment.Center };

            // Back / Forward navigation buttons for internal .md links
            Button backBtn = Theme.ActionButton("←", canBack ? Theme.Card : Theme.PanelSoft, Theme.Border, canBack ? Theme.Text : Theme.Muted, 8, 3, 11);
            backBtn.IsEnabled = canBack;
            backBtn.Opacity = canBack ? 1.0 : 0.45;
            backBtn.Margin = new Thickness(0, 0, 4, 4);
            backBtn.ToolTip = "Back to previous doc";
            backBtn.Click += delegate { onBack(); };
            rTop.Children.Add(backBtn);

            Button fwdBtn = Theme.ActionButton("→", canFwd ? Theme.Card : Theme.PanelSoft, Theme.Border, canFwd ? Theme.Text : Theme.Muted, 8, 3, 11);
            fwdBtn.IsEnabled = canFwd;
            fwdBtn.Opacity = canFwd ? 1.0 : 0.45;
            fwdBtn.Margin = new Thickness(0, 0, 10, 4);
            fwdBtn.ToolTip = "Forward to next doc";
            fwdBtn.Click += delegate { onFwd(); };
            rTop.Children.Add(fwdBtn);

            rTop.Children.Add(new TextBlock { Text = selectedRel.Replace('\\', '/'), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 4) });

            // Find-in-document controls
            TextBox findBox = new TextBox
            {
                Text = docFind ?? "",
                Width = 135,
                Background = Theme.PanelSoft,
                Foreground = Theme.Text,
                CaretBrush = Theme.Text,
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(6, 3, 6, 3),
                FontSize = 11,
                Margin = new Thickness(0, 0, 4, 4),
                ToolTip = "Find in document (Ctrl+F, Enter = next)"
            };
            rTop.Children.Add(findBox);

            TextBlock findCount = new TextBlock { Text = "", FontSize = 10.5, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 4) };
            rTop.Children.Add(findCount);

            Button findPrev = Theme.ActionButton("↑", Theme.Card, Theme.Border, Theme.Text, 6, 3, 10.5);
            findPrev.Margin = new Thickness(0, 0, 3, 4);
            findPrev.ToolTip = "Previous match";
            rTop.Children.Add(findPrev);

            Button findNext = Theme.ActionButton("↓", Theme.Card, Theme.Border, Theme.Text, 6, 3, 10.5);
            findNext.Margin = new Thickness(0, 0, 4, 4);
            findNext.ToolTip = "Next match";
            rTop.Children.Add(findNext);

            Button findClr = Theme.ActionButton("×", Theme.Card, Theme.Border, Theme.Muted, 6, 3, 10.5);
            findClr.Margin = new Thickness(0, 0, 10, 4);
            findClr.ToolTip = "Clear find";
            rTop.Children.Add(findClr);

            Button zOut = Theme.ActionButton("A−", Theme.Card, Theme.Border, Theme.Text, 8, 3, 11);
            zOut.Margin = new Thickness(0, 0, 4, 4);
            zOut.ToolTip = "Decrease text size (keeps your scroll position!)";
            rTop.Children.Add(zOut);

            double initialZoom = Math.Max(70.0, Math.Min(240.0, Math.Round((fontSize / 13.5) * 100.0)));
            Button zReset = Theme.ActionButton(Math.Round(initialZoom) + "%", Theme.PanelSoft, Theme.Border, Theme.Muted, 7, 3, 10.5);
            zReset.Margin = new Thickness(0, 0, 4, 4);
            zReset.ToolTip = "Reset text size to 100%";
            rTop.Children.Add(zReset);

            Button zIn = Theme.ActionButton("A+", Theme.Card, Theme.Border, Theme.Text, 8, 3, 11);
            zIn.Margin = new Thickness(0, 0, 8, 4);
            zIn.ToolTip = "Increase text size (keeps your scroll position!)";
            rTop.Children.Add(zIn);

            Button maxBtn = Theme.ActionButton(maximized ? "Restore View" : "Maximize Reader",
                maximized ? Theme.GreenBg : Theme.BlueBg,
                maximized ? Theme.GreenBorder : Theme.BlueBorder,
                maximized ? Theme.GreenText : Theme.BlueText, 10, 3, 11);
            maxBtn.Margin = new Thickness(0, 0, 8, 4);
            rTop.Children.Add(maxBtn);

            string normRel = selectedRel.Replace('\\', '/').TrimStart('/');
            string fullPath = IOPath.Combine(eng.RepoRoot, normRel.Replace('/', IOPath.DirectorySeparatorChar));
            string content = File.Exists(fullPath) ? File.ReadAllText(fullPath, Encoding.UTF8) : ("File not found:\n" + fullPath);
            string baseDir = normRel.Contains("/") ? normRel.Substring(0, normRel.LastIndexOf('/') + 1) : "";

            // Pin / Bookmark current doc button
            if (eng.State.PinnedDocs == null) eng.State.PinnedDocs = new List<string>();
            bool isPinned = eng.State.PinnedDocs.Any(x => string.Equals(x.Replace('\\', '/'), normRel, StringComparison.OrdinalIgnoreCase));
            Button pinBtn = Theme.ActionButton(isPinned ? "★ Pinned" : "☆ Pin", isPinned ? Theme.WarnBg : Theme.Card, isPinned ? Theme.Warn : Theme.Border, isPinned ? Theme.Warn : Theme.Muted, 9, 3, 10.5);
            pinBtn.Margin = new Thickness(0, 0, 6, 4);
            pinBtn.ToolTip = isPinned ? "Remove from Pinned Docs" : "Pin this note to the top of Docs sidebar & Today's Resume strip";
            pinBtn.Click += delegate
            {
                if (eng.State.PinnedDocs == null) eng.State.PinnedDocs = new List<string>();
                int exIdx = eng.State.PinnedDocs.FindIndex(x => string.Equals(x.Replace('\\', '/'), normRel, StringComparison.OrdinalIgnoreCase));
                if (exIdx >= 0) eng.State.PinnedDocs.RemoveAt(exIdx);
                else eng.State.PinnedDocs.Insert(0, normRel);
                eng.SaveStateQuiet();
                onSelect(normRel);
            };
            rTop.Children.Add(pinBtn);

            // Render at base 13.5pt and apply smooth GPU vector Zoom so A+/A- never resets scroll!
            List<DocHeadingEntry> headings = new List<DocHeadingEntry>();
            FlowDocument fd = RenderMarkdownToFlowDoc(content, baseDir, eng.RepoRoot, 13.5, onSelect, headings);

            Button tocBtn = Theme.ActionButton(_docTocOpen ? "TOC (" + headings.Count + ") ▾" : "TOC (" + headings.Count + ")", _docTocOpen ? Theme.BlueBg : Theme.Card, _docTocOpen ? Theme.BlueBorder : Theme.Border, _docTocOpen ? Theme.BlueText : Theme.Muted, 9, 3, 10.5);
            tocBtn.Margin = new Thickness(0, 0, 6, 4);
            tocBtn.ToolTip = "Toggle clickable Table of Contents (H1/H2/H3 section jump drawer)";
            rTop.Children.Add(tocBtn);

            Button openWebBtn = Theme.ActionButton("Web ↗", Theme.Card, Theme.Border, Theme.Sky, 9, 3, 10.5);
            openWebBtn.Margin = new Thickness(0, 0, 6, 4);
            openWebBtn.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "viewer.html?file=" + Uri.EscapeDataString(selectedRel.Replace('\\', '/'))); };
            rTop.Children.Add(openWebBtn);

            Button editExtBtn = Theme.ActionButton("Edit", Theme.Card, Theme.Border, Theme.Muted, 9, 3, 10.5);
            editExtBtn.Margin = new Thickness(0, 0, 0, 4);
            editExtBtn.Click += delegate { TrackerEngine.OpenUrl(IOPath.Combine(eng.RepoRoot, selectedRel.Replace('/', IOPath.DirectorySeparatorChar))); };
            rTop.Children.Add(editExtBtn);

            Grid.SetRow(rTop, 0);
            rGrid.Children.Add(rTop);

            FlowDocumentScrollViewer viewer = new FlowDocumentScrollViewer
            {
                Document = fd,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = Theme.BrushHex("#080D18"),
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 6, 8, 6),
                IsToolBarVisible = false,
                Zoom = initialZoom,
                MinZoom = 70,
                MaxZoom = 240
            };

            double curZoom = initialZoom;
            Action<double> applyZoomInPlace = delegate(double nextZoom)
            {
                double clamped = Math.Max(70.0, Math.Min(240.0, Math.Round(nextZoom)));
                ScrollViewer innerSv = FindVisualScrollViewer(viewer);
                double ratio = 0.0;
                if (innerSv != null && innerSv.ScrollableHeight > 1.0)
                    ratio = innerSv.VerticalOffset / innerSv.ScrollableHeight;

                curZoom = clamped;
                viewer.Zoom = clamped;
                zReset.Content = Math.Round(clamped) + "%";
                onZoom(Math.Round(13.5 * clamped / 100.0, 2));

                if (ratio > 0.001)
                {
                    viewer.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate
                    {
                        ScrollViewer sv2 = FindVisualScrollViewer(viewer);
                        if (sv2 != null && sv2.ScrollableHeight > 1.0)
                            sv2.ScrollToVerticalOffset(ratio * sv2.ScrollableHeight);
                    }));
                }
            };

            zOut.Click += delegate { applyZoomInPlace(curZoom - 12.0); };
            zReset.Click += delegate { applyZoomInPlace(100.0); };
            zIn.Click += delegate { applyZoomInPlace(curZoom + 12.0); };

            if (!string.Equals(_lastDocRel, normRel, StringComparison.OrdinalIgnoreCase))
            {
                _lastDocRel = normRel;
                _savedDocScrollRatio = 0.0;
            }
            viewer.Loaded += delegate
            {
                if (_savedDocScrollRatio > 0.001)
                {
                    viewer.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate
                    {
                        ScrollViewer svLoad = FindVisualScrollViewer(viewer);
                        if (svLoad != null && svLoad.ScrollableHeight > 1.0)
                            svLoad.ScrollToVerticalOffset(_savedDocScrollRatio * svLoad.ScrollableHeight);
                    }));
                }
            };
            maxBtn.Click += delegate
            {
                ScrollViewer svNow = FindVisualScrollViewer(viewer);
                _savedDocScrollRatio = (svNow != null && svNow.ScrollableHeight > 1.0) ? (svNow.VerticalOffset / svNow.ScrollableHeight) : 0.0;
                onToggleMax();
            };

            List<TextRange> matches = new List<TextRange>();
            int matchIdx = -1;
            Action<int> focusMatch = delegate(int idx)
            {
                if (matches.Count == 0) { matchIdx = -1; findCount.Text = string.IsNullOrEmpty(findBox.Text.Trim()) ? "" : "0 matches"; return; }
                for (int i = 0; i < matches.Count; i++)
                {
                    matches[i].ApplyPropertyValue(TextElement.BackgroundProperty, Theme.BrushArgb(120, 251, 191, 36));
                    matches[i].ApplyPropertyValue(TextElement.ForegroundProperty, Theme.BrushHex("#0B1120"));
                }
                matchIdx = ((idx % matches.Count) + matches.Count) % matches.Count;
                TextRange cur = matches[matchIdx];
                cur.ApplyPropertyValue(TextElement.BackgroundProperty, Theme.Warn);
                cur.ApplyPropertyValue(TextElement.ForegroundProperty, Theme.BrushHex("#050811"));
                findCount.Text = (matchIdx + 1) + "/" + matches.Count;
                try
                {
                    FrameworkContentElement fce = cur.Start.Parent as FrameworkContentElement;
                    if (fce != null) fce.BringIntoView();
                }
                catch { }
            };

            // Collapsible Right-Side Table of Contents (H1/H2/H3 Jump Drawer)
            Grid bodyGrid = new Grid();
            ColumnDefinition docCol = new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) };
            ColumnDefinition tocCol = new ColumnDefinition { Width = (_docTocOpen && headings.Count > 1) ? new GridLength(228) : new GridLength(0) };
            bodyGrid.ColumnDefinitions.Add(docCol);
            bodyGrid.ColumnDefinitions.Add(tocCol);

            Border tocPane = new Border
            {
                Background = Theme.PanelSoft,
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(8, 0, 0, 0),
                Padding = new Thickness(8, 8, 6, 8),
                Visibility = (_docTocOpen && headings.Count > 1) ? Visibility.Visible : Visibility.Collapsed
            };
            Grid tocGrid = new Grid();
            tocGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            tocGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            tocGrid.Children.Add(new TextBlock { Text = "OUTLINE · JUMP TO SECTION", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(2, 0, 0, 6) });
            ScrollViewer tocSv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel tocStack = new StackPanel();
            tocSv.Content = tocStack;
            Grid.SetRow(tocSv, 1);
            tocGrid.Children.Add(tocSv);
            tocPane.Child = tocGrid;

            Action<List<DocHeadingEntry>> populateToc = delegate(List<DocHeadingEntry> list)
            {
                tocStack.Children.Clear();
                for (int hi = 0; hi < list.Count; hi++)
                {
                    DocHeadingEntry he = list[hi];
                    int indent = he.Level <= 1 ? 0 : (he.Level == 2 ? 4 : 12);
                    Button hb = new Button
                    {
                        Content = new TextBlock
                        {
                            Text = he.Title,
                            FontSize = he.Level <= 2 ? 10.6 : 10.0,
                            FontWeight = he.Level <= 2 ? FontWeights.SemiBold : FontWeights.Normal,
                            Foreground = he.Level == 1 ? Theme.Text : (he.Level == 2 ? Theme.BlueText : Theme.Muted),
                            TextWrapping = TextWrapping.Wrap
                        },
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        HorizontalContentAlignment = HorizontalAlignment.Left,
                        Padding = new Thickness(4 + indent, 3, 4, 3),
                        Margin = new Thickness(0, 0, 0, 2),
                        Cursor = Cursors.Hand
                    };
                    Paragraph targetBlock = he.Block;
                    hb.Click += delegate
                    {
                        try { if (targetBlock != null) targetBlock.BringIntoView(); } catch { }
                    };
                    tocStack.Children.Add(hb);
                }
            };
            populateToc(headings);

            tocBtn.Click += delegate
            {
                _docTocOpen = !_docTocOpen;
                bool show = _docTocOpen && headings.Count > 1;
                tocCol.Width = show ? new GridLength(228) : new GridLength(0);
                tocPane.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                tocBtn.Content = _docTocOpen ? ("TOC (" + headings.Count + ") ▾") : ("TOC (" + headings.Count + ")");
                tocBtn.Background = _docTocOpen ? Theme.BlueBg : Theme.Card;
                tocBtn.BorderBrush = _docTocOpen ? Theme.BlueBorder : Theme.Border;
                tocBtn.Foreground = _docTocOpen ? Theme.BlueText : Theme.Muted;
            };

            Action<bool> runFind = delegate(bool scrollFirst)
            {
                string q = (findBox.Text ?? "").Trim();
                onFind(findBox.Text ?? "");
                matches.Clear();
                matchIdx = -1;
                List<DocHeadingEntry> freshHeadings = new List<DocHeadingEntry>();
                FlowDocument fresh = RenderMarkdownToFlowDoc(content, baseDir, eng.RepoRoot, 13.5, onSelect, freshHeadings);
                headings = freshHeadings;
                populateToc(headings);
                viewer.Document = fresh;
                if (string.IsNullOrEmpty(q))
                {
                    findCount.Text = "";
                    return;
                }
                matches = FindAllTextRanges(fresh, q);
                findCount.Text = matches.Count > 0 ? ("1/" + matches.Count) : "0 matches";
                if (matches.Count > 0) focusMatch(scrollFirst ? 0 : 0);
            };

            findBox.TextChanged += delegate { runFind(true); };
            findBox.KeyDown += delegate(object s, KeyEventArgs ke)
            {
                if (ke.Key == Key.Enter)
                {
                    if (matches.Count > 0) focusMatch(matchIdx + (Keyboard.Modifiers == ModifierKeys.Shift ? -1 : 1));
                    ke.Handled = true;
                }
            };
            findNext.Click += delegate { if (matches.Count > 0) focusMatch(matchIdx + 1); };
            findPrev.Click += delegate { if (matches.Count > 0) focusMatch(matchIdx - 1); };
            findClr.Click += delegate { findBox.Text = ""; findBox.Focus(); };
            reader.PreviewKeyDown += delegate(object s, KeyEventArgs ke)
            {
                if (ke.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    findBox.Focus();
                    findBox.SelectAll();
                    ke.Handled = true;
                }
            };

            if (!string.IsNullOrEmpty((docFind ?? "").Trim()))
            {
                matches = FindAllTextRanges(fd, docFind.Trim());
                if (matches.Count > 0) focusMatch(0);
                else findCount.Text = "0 matches";
            }

            Grid.SetColumn(viewer, 0);
            bodyGrid.Children.Add(viewer);
            Grid.SetColumn(tocPane, 1);
            bodyGrid.Children.Add(tocPane);
            Grid.SetRow(bodyGrid, 1);
            rGrid.Children.Add(bodyGrid);
            reader.Child = rGrid;
            Grid.SetColumn(reader, maximized ? 0 : 1);
            g.Children.Add(reader);
            return g;
        }

        public class DocHeadingEntry
        {
            public int Level { get; set; }
            public string Title { get; set; }
            public Paragraph Block { get; set; }
        }

        private static bool _docTocOpen = true;
        private static string _lastDocRel = "";
        private static double _savedDocScrollRatio = 0.0;

        private static ScrollViewer FindVisualScrollViewer(DependencyObject root)
        {
            if (root == null) return null;
            if (root is ScrollViewer) return (ScrollViewer)root;
            int count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
            {
                ScrollViewer found = FindVisualScrollViewer(VisualTreeHelper.GetChild(root, i));
                if (found != null) return found;
            }
            return null;
        }

        private static List<TextRange> FindAllTextRanges(FlowDocument doc, string query)
        {
            List<TextRange> found = new List<TextRange>();
            if (doc == null || string.IsNullOrEmpty(query)) return found;
            TextPointer pos = doc.ContentStart;
            while (pos != null && pos.CompareTo(doc.ContentEnd) < 0)
            {
                if (pos.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string runTxt = pos.GetTextInRun(LogicalDirection.Forward);
                    int idx = 0;
                    while ((idx = runTxt.IndexOf(query, idx, StringComparison.OrdinalIgnoreCase)) >= 0)
                    {
                        TextPointer start = pos.GetPositionAtOffset(idx, LogicalDirection.Forward);
                        TextPointer end = pos.GetPositionAtOffset(idx + query.Length, LogicalDirection.Backward);
                        if (start != null && end != null && start.CompareTo(end) < 0)
                        {
                            found.Add(new TextRange(start, end));
                        }
                        idx += query.Length;
                        if (found.Count >= 400) return found;
                    }
                }
                pos = pos.GetNextContextPosition(LogicalDirection.Forward);
            }
            return found;
        }

        private static string ResolveRelPath(string baseDir, string rel)
        {
            string combined = baseDir + rel;
            string[] parts = combined.Replace('\\', '/').Split('/');
            List<string> outParts = new List<string>();
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i];
                if (string.IsNullOrEmpty(p) || p == ".") continue;
                if (p == "..") { if (outParts.Count > 0) outParts.RemoveAt(outParts.Count - 1); }
                else outParts.Add(p);
            }
            return string.Join("/", outParts.ToArray());
        }

        public static FlowDocument RenderMarkdownToFlowDoc(string md, string baseDir, string repoRoot, double fontSize, Action<string> onOpenMd)
        {
            return RenderMarkdownToFlowDoc(md, baseDir, repoRoot, fontSize, onOpenMd, null);
        }

        public static FlowDocument RenderMarkdownToFlowDoc(string md, string baseDir, string repoRoot, double fontSize, Action<string> onOpenMd, List<DocHeadingEntry> outHeadings)
        {
            FlowDocument doc = new FlowDocument();
            doc.Background = Theme.BrushHex("#080D18");
            doc.Foreground = Theme.Text;
            doc.FontFamily = Theme.Font;
            doc.FontSize = fontSize;
            doc.PagePadding = new Thickness(16, 12, 16, 18);

            string[] lines = md.Replace("\r\n", "\n").Split('\n');
            bool inCode = false;
            string codeLang = "";
            StringBuilder codeBuf = new StringBuilder();
            List<string[]> tableBuf = null;

            Action flushTable = delegate
            {
                if (tableBuf == null || tableBuf.Count == 0) { tableBuf = null; return; }
                Table tbl = new Table { CellSpacing = 0, Margin = new Thickness(0, 8, 0, 12), BorderBrush = Theme.Border, BorderThickness = new Thickness(1) };
                int maxCols = tableBuf.Max(r => r.Length);
                for (int c = 0; c < maxCols; c++) tbl.Columns.Add(new TableColumn());
                TableRowGroup trg = new TableRowGroup();
                for (int r = 0; r < tableBuf.Count; r++)
                {
                    if (r == 1 && tableBuf[r].All(cell => Regex.IsMatch(cell.Trim(), @"^:?-{2,}:?$"))) continue;
                    bool isHdr = (r == 0);
                    TableRow tr = new TableRow();
                    tr.Background = isHdr ? Theme.BrushHex("#18253C") : (r % 2 == 0 ? Theme.BrushHex("#0D1526") : Theme.BrushHex("#0A101D"));
                    for (int c = 0; c < maxCols; c++)
                    {
                        string cellTxt = c < tableBuf[r].Length ? tableBuf[r][c].Trim() : "";
                        Paragraph cp = new Paragraph { Margin = new Thickness(0), LineHeight = fontSize * 1.38 };
                        AddInlineMarkdown(cp.Inlines, cellTxt, baseDir, onOpenMd, isHdr, fontSize * 0.92);
                        TableCell tc = new TableCell(cp)
                        {
                            BorderBrush = Theme.Border,
                            BorderThickness = new Thickness(0, 0, 1, 1),
                            Padding = new Thickness(7, 5, 7, 5)
                        };
                        if (isHdr) tc.FontWeight = FontWeights.Bold;
                        tr.Cells.Add(tc);
                    }
                    trg.Rows.Add(tr);
                }
                tbl.RowGroups.Add(trg);
                doc.Blocks.Add(tbl);
                tableBuf = null;
            };

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.TrimStart().StartsWith("```"))
                {
                    flushTable();
                    if (!inCode)
                    {
                        inCode = true;
                        codeLang = line.TrimStart().Substring(3).Trim();
                        codeBuf.Clear();
                    }
                    else
                    {
                        inCode = false;
                        string rawCode = codeBuf.ToString().TrimEnd('\r', '\n');
                        Border codeCard = new Border
                        {
                            Background = Theme.BrushHex("#050811"),
                            BorderBrush = Theme.Border,
                            BorderThickness = new Thickness(1),
                            CornerRadius = new CornerRadius(8),
                            Padding = new Thickness(0),
                            Margin = new Thickness(0, 6, 0, 10)
                        };
                        Grid cg = new Grid();
                        cg.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                        cg.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                        DockPanel cHdr = new DockPanel { Background = Theme.BrushHex("#0B1221"), LastChildFill = false };
                        cHdr.Margin = new Thickness(0);
                        Border cHdrWrap = new Border { Background = Theme.BrushHex("#0B1221"), BorderBrush = Theme.Border, BorderThickness = new Thickness(0, 0, 0, 1), CornerRadius = new CornerRadius(7, 7, 0, 0), Padding = new Thickness(10, 4, 8, 4) };
                        string lbl = string.IsNullOrEmpty(codeLang) ? "code" : codeLang;
                        TextBlock langTxt = new TextBlock { Text = lbl, FontFamily = new FontFamily("Consolas"), FontSize = Math.Max(9.5, fontSize - 2.5), Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
                        DockPanel.SetDock(langTxt, Dock.Left);
                        cHdr.Children.Add(langTxt);

                        Button cpBtn = Theme.ActionButton("Copy", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 2, 10);
                        string capCode = rawCode;
                        cpBtn.Click += delegate
                        {
                            try
                            {
                                Clipboard.SetText(capCode);
                                cpBtn.Content = "Copied!";
                                DispatcherTimer rst = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
                                rst.Tick += delegate { cpBtn.Content = "Copy"; rst.Stop(); };
                                rst.Start();
                            }
                            catch { }
                        };
                        DockPanel.SetDock(cpBtn, Dock.Right);
                        cHdr.Children.Add(cpBtn);
                        cHdrWrap.Child = cHdr;
                        Grid.SetRow(cHdrWrap, 0);
                        cg.Children.Add(cHdrWrap);

                        TextBox codeTb = new TextBox
                        {
                            Text = rawCode,
                            IsReadOnly = true,
                            Background = Brushes.Transparent,
                            BorderThickness = new Thickness(0),
                            Foreground = Theme.BlueText,
                            FontFamily = new FontFamily("Consolas"),
                            FontSize = Math.Max(10, fontSize - 1.5),
                            Padding = new Thickness(12, 8, 12, 9),
                            TextWrapping = TextWrapping.NoWrap,
                            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
                        };
                        Grid.SetRow(codeTb, 1);
                        cg.Children.Add(codeTb);
                        codeCard.Child = cg;
                        doc.Blocks.Add(new BlockUIContainer(codeCard));
                    }
                    continue;
                }
                if (inCode) { codeBuf.AppendLine(line); continue; }

                string trimmed = line.Trim();
                if (trimmed.StartsWith("|") && trimmed.EndsWith("|"))
                {
                    string inner = trimmed.Trim('|');
                    if (tableBuf == null) tableBuf = new List<string[]>();
                    tableBuf.Add(inner.Split('|'));
                    continue;
                }
                flushTable();

                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                if (Regex.IsMatch(trimmed, @"^-{3,}$"))
                {
                    Border hr = new Border { Height = 1, Background = Theme.Border, Margin = new Thickness(0, 10, 0, 10) };
                    doc.Blocks.Add(new BlockUIContainer(hr));
                    continue;
                }

                // Inline Markdown image: ![Caption](relative/or/path.png)
                Match mImg = Regex.Match(trimmed, @"^!\[([^\]]*)\]\(([^)]+)\)$");
                if (mImg.Success)
                {
                    string alt = mImg.Groups[1].Value.Trim();
                    string src = mImg.Groups[2].Value.Trim();
                    string relImg = ResolveRelPath(baseDir, src);
                    string absImg = IOPath.Combine(repoRoot, relImg.Replace('/', IOPath.DirectorySeparatorChar));
                    if (File.Exists(absImg))
                    {
                        try
                        {
                            BitmapImage bi = new BitmapImage();
                            bi.BeginInit();
                            bi.CacheOption = BitmapCacheOption.OnLoad;
                            bi.UriSource = new Uri(absImg, UriKind.Absolute);
                            bi.EndInit();
                            bi.Freeze();

                            StackPanel imgWrap = new StackPanel { Margin = new Thickness(0, 8, 0, 12) };
                            Border frame = new Border
                            {
                                Background = Theme.BrushHex("#0B1120"),
                                BorderBrush = Theme.Border,
                                BorderThickness = new Thickness(1),
                                CornerRadius = new CornerRadius(10),
                                Padding = new Thickness(6),
                                HorizontalAlignment = HorizontalAlignment.Left
                            };
                            System.Windows.Controls.Image imgCtrl = new System.Windows.Controls.Image
                            {
                                Source = bi,
                                MaxWidth = 920,
                                Stretch = Stretch.Uniform
                            };
                            frame.Child = imgCtrl;
                            imgWrap.Children.Add(frame);
                            if (!string.IsNullOrEmpty(alt))
                            {
                                imgWrap.Children.Add(new TextBlock
                                {
                                    Text = alt,
                                    FontSize = Math.Max(10, fontSize - 2),
                                    FontStyle = FontStyles.Italic,
                                    Foreground = Theme.Muted,
                                    Margin = new Thickness(4, 4, 0, 0)
                                });
                            }
                            doc.Blocks.Add(new BlockUIContainer(imgWrap));
                            continue;
                        }
                        catch { }
                    }
                }

                Match mh = Regex.Match(trimmed, @"^(#{1,4})\s+(.*)$");
                if (mh.Success)
                {
                    int lvl = mh.Groups[1].Value.Length;
                    string htxt = Regex.Replace(mh.Groups[2].Value, @"<[^>]+>", "");
                    double hSize = lvl == 1 ? fontSize * 1.55 : (lvl == 2 ? fontSize * 1.28 : (lvl == 3 ? fontSize * 1.1 : fontSize));
                    Paragraph hp = new Paragraph
                    {
                        FontSize = hSize,
                        FontWeight = FontWeights.Bold,
                        Foreground = lvl == 1 ? Theme.Text : (lvl == 2 ? Theme.BlueText : Theme.Sky),
                        Margin = new Thickness(0, lvl == 1 ? 4 : 14, 0, lvl == 1 ? 8 : 5)
                    };
                    if (lvl <= 2) { hp.BorderBrush = Theme.Border; hp.BorderThickness = new Thickness(0, 0, 0, 1); hp.Padding = new Thickness(0, 0, 0, 4); }
                    AddInlineMarkdown(hp.Inlines, htxt, baseDir, onOpenMd, true, hSize);
                    doc.Blocks.Add(hp);
                    if (outHeadings != null && lvl <= 3)
                    {
                        string plainTitle = Regex.Replace(htxt, @"[\*`]", "").Trim();
                        outHeadings.Add(new DocHeadingEntry { Level = lvl, Title = plainTitle, Block = hp });
                    }
                    continue;
                }

                if (trimmed.StartsWith(">"))
                {
                    Paragraph bq = new Paragraph
                    {
                        Background = Theme.BrushArgb(55, 56, 189, 248),
                        BorderBrush = Theme.Sky,
                        BorderThickness = new Thickness(3, 0, 0, 0),
                        Padding = new Thickness(12, 7, 10, 7),
                        Margin = new Thickness(0, 6, 0, 8),
                        Foreground = Theme.BlueText,
                        LineHeight = fontSize * 1.48
                    };
                    AddInlineMarkdown(bq.Inlines, trimmed.TrimStart('>', ' '), baseDir, onOpenMd, false, fontSize);
                    doc.Blocks.Add(bq);
                    continue;
                }

                Match mChk = Regex.Match(line, @"^\s*[-*]\s+\[([xX ])\]\s+(.*)$");
                if (mChk.Success)
                {
                    bool chk = (mChk.Groups[1].Value.Trim().ToLowerInvariant() == "x");
                    Paragraph cp = new Paragraph { Margin = new Thickness(10, 2, 0, 3) };
                    cp.Inlines.Add(new Run(chk ? "☑ " : "☐ ") { Foreground = chk ? Theme.Green : Theme.Muted, FontWeight = FontWeights.Bold });
                    AddInlineMarkdown(cp.Inlines, mChk.Groups[2].Value, baseDir, onOpenMd, false, fontSize);
                    doc.Blocks.Add(cp);
                    continue;
                }

                Match mBul = Regex.Match(line, @"^(\s*)[-*]\s+(.*)$");
                if (mBul.Success)
                {
                    int indent = Math.Min(3, mBul.Groups[1].Value.Length / 2);
                    Paragraph bp = new Paragraph { Margin = new Thickness(12 + indent * 14, 2, 0, 3) };
                    bp.Inlines.Add(new Run("• ") { Foreground = Theme.Sky, FontWeight = FontWeights.Bold });
                    AddInlineMarkdown(bp.Inlines, mBul.Groups[2].Value, baseDir, onOpenMd, false, fontSize);
                    doc.Blocks.Add(bp);
                    continue;
                }

                Paragraph pp = new Paragraph { Margin = new Thickness(0, 3, 0, 6), LineHeight = fontSize * 1.48 };
                AddInlineMarkdown(pp.Inlines, trimmed, baseDir, onOpenMd, false, fontSize);
                doc.Blocks.Add(pp);
            }
            flushTable();
            return doc;
        }

        private static void AddInlineMarkdown(InlineCollection inlines, string text, string baseDir, Action<string> onOpenMd, bool isBoldCtx, double curSize)
        {
            // Recursive tokenizer handles **bold with `code` inside**, [links](url), `code`, and *italic*
            Regex rx = new Regex(@"(\[[^\]]+\]\([^)]+\)|\*\*[\s\S]+?\*\*|`[^`]+`|\*[^*\n]+\*)");
            int pos = 0;
            foreach (Match m in rx.Matches(text))
            {
                if (m.Index > pos)
                {
                    Run plain = new Run(text.Substring(pos, m.Index - pos));
                    if (isBoldCtx) plain.FontWeight = FontWeights.Bold;
                    inlines.Add(plain);
                }
                string tok = m.Value;
                if (tok.StartsWith("["))
                {
                    Match ml = Regex.Match(tok, @"^\[([^\]]+)\]\(([^)]+)\)$");
                    if (ml.Success)
                    {
                        string ltxt = ml.Groups[1].Value;
                        string lurl = ml.Groups[2].Value.Trim();
                        Hyperlink hl = new Hyperlink
                        {
                            Foreground = Theme.Sky,
                            TextDecorations = null,
                            Cursor = Cursors.Hand
                        };
                        AddInlineMarkdown(hl.Inlines, ltxt, baseDir, onOpenMd, isBoldCtx, curSize);
                        string capUrl = lurl;
                        hl.Click += delegate
                        {
                            if (capUrl.StartsWith("http://") || capUrl.StartsWith("https://"))
                            {
                                TrackerEngine.OpenUrl(capUrl);
                            }
                            else if (capUrl.Split('#')[0].EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                            {
                                string pathOnly = capUrl.Split('#')[0];
                                onOpenMd(ResolveRelPath(baseDir, pathOnly));
                            }
                            else if (capUrl.Split('#')[0].Split('?')[0].EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                            {
                                string beforeHash = capUrl.Split('#')[0];
                                string pathOnly = beforeHash.Split('?')[0];
                                string query = beforeHash.Contains("?") ? beforeHash.Substring(beforeHash.IndexOf('?')) : "";
                                TrackerEngine.OpenUrl(Catalog.WebBase + ResolveRelPath(baseDir, pathOnly) + query);
                            }
                        };
                        inlines.Add(hl);
                    }
                    else inlines.Add(new Run(tok));
                }
                else if (tok.StartsWith("`"))
                {
                    Run codeRun = new Run(tok.Trim('`'))
                    {
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = Math.Max(9.5, curSize - 1.0),
                        Foreground = Theme.BlueText,
                        Background = Theme.BrushHex("#132038")
                    };
                    if (isBoldCtx) codeRun.FontWeight = FontWeights.Bold;
                    inlines.Add(codeRun);
                }
                else if (tok.StartsWith("**"))
                {
                    // Recurse so nested `code`, links, and italic render cleanly with zero literal backticks!
                    AddInlineMarkdown(inlines, tok.Substring(2, tok.Length - 4), baseDir, onOpenMd, true, curSize);
                }
                else if (tok.StartsWith("*"))
                {
                    Run itRun = new Run(tok.Substring(1, tok.Length - 2)) { FontStyle = FontStyles.Italic, Foreground = Theme.Muted };
                    if (isBoldCtx) itRun.FontWeight = FontWeights.Bold;
                    inlines.Add(itRun);
                }
                pos = m.Index + m.Length;
            }
            if (pos < text.Length)
            {
                Run tail = new Run(text.Substring(pos));
                if (isBoldCtx) tail.FontWeight = FontWeights.Bold;
                inlines.Add(tail);
            }
        }

        private static void AddPdfBtn(StackPanel host, string repoRoot, string relPath, string label)
        {
            Button b = Theme.ActionButton(label + " ↗", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 5, 11);
            b.HorizontalContentAlignment = HorizontalAlignment.Left;
            b.Margin = new Thickness(0, 0, 0, 5);
            b.Click += delegate { TrackerEngine.OpenUrl(IOPath.Combine(repoRoot, relPath)); };
            host.Children.Add(b);
        }
    }
}
