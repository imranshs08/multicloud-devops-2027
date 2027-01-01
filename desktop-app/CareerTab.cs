using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MediaBrush = System.Windows.Media.Brush;

namespace DevOps2027Tracker
{
    public class StarStory
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Prompt { get; set; }
        public string Situation { get; set; }
        public string Task { get; set; }
        public string Action { get; set; }
        public string Result { get; set; }
        public bool Ready { get; set; }
    }

    public class JobApplication
    {
        public string Id { get; set; }
        public string DateApplied { get; set; }
        public string Company { get; set; }
        public string Role { get; set; }
        public string StackMatch { get; set; }
        public bool Referral { get; set; }
        public string Stage { get; set; }
        public string NextAction { get; set; }
        public string Notes { get; set; }
    }

    public class CareerState
    {
        public Dictionary<string, StarStory> StarStories { get; set; }
        public Dictionary<string, bool> Milestones { get; set; }
        public Dictionary<string, bool> Drills { get; set; }
        public List<JobApplication> Applications { get; set; }

        public CareerState()
        {
            StarStories = new Dictionary<string, StarStory>();
            Milestones = new Dictionary<string, bool>();
            Drills = new Dictionary<string, bool>();
            Applications = new List<JobApplication>();
        }
    }

    public static class CareerTabUI
    {
        private static readonly string[][] StarDefs = new string[][] {
            new string[] { "outage", "1. Production Outage & RCA", "How you triaged, communicated, mitigated, and wrote the blameless postmortem." },
            new string[] { "automation", "2. Automation & Toil Reduction", "Manual operational toil eliminated with quantified hours/week or error reduction." },
            new string[] { "security", "3. Security Hardening / Zero-Trust", "Least privilege, secret rotation, CVE remediation, OIDC, or network lockdown." },
            new string[] { "cost", "4. Cloud Cost / FinOps Win", "Right-sizing, orphan EBS/IP cleanup, Spot/RIs, or budget alerts with $ saved." },
            new string[] { "conflict", "5. Cross-Team Disagreement", "Technical trade-off resolved calmly with metrics, SLOs, or a short POC." },
            new string[] { "deadline", "6. Tight Deadline / Fast Learning", "Shipping safely under ambiguity or mastering an unfamiliar cloud/tool fast." }
        };

        private static readonly string[][] MilestoneDefs = new string[][] {
            new string[] { "cert_az104", "AZ-104 Certified (Target: Sun Feb 21, 2027 · W08)", "Add Microsoft badge to LinkedIn & Resume" },
            new string[] { "cert_cka", "CKA Certified (Target: Sun Apr 11, 2027 · W15)", "7 full weeks before June target!" },
            new string[] { "cert_aws", "AWS SAA-C03 Certified (Optional · Sun May 23 · W21)", "Multi-cloud architecture credibility" },
            new string[] { "cert_ex280", "OpenShift EX280 Certified (Optional · W48)", "Enterprise banking/telco differentiator" },
            new string[] { "li_overhaul", "LinkedIn Overhaul (W29 · Jul 19–25, 2027)", "Headline, About, 30+ Skills, Top 3 Featured Repos" },
            new string[] { "gh_showcase", "Polish Top 3 Portfolio GitHub Repos", "Architecture PNG, README, Terraform/CI badges & cleanup steps" },
            new string[] { "resume_ats", "Lock Resume vFINAL (W40 · Single-Column ATS PDF)", "Metrics-first bullets (latency, $, uptime, toil saved)" },
            new string[] { "open_work", "Turn On 'Open to Work' (Recruiters Only · W40)", "Align title keywords: DevOps / Cloud / SRE / Platform" },
            new string[] { "warm_dms", "Send First 10 Warm Referral DMs (W40)", "Target hiring managers & seniors at target orgs" }
        };

        private static readonly string[][] DrillDefs = new string[][] {
            new string[] { "mock_1", "Recorded Tech Mock #1 · Linux, Net & Git (W41)", "Speak aloud 30–45m; review filler words & clarity" },
            new string[] { "mock_2", "Recorded Tech Mock #2 · AWS / Azure Multi-Cloud (W41)", "Compare IAM vs Entra, VPC vs VNet, EKS vs AKS" },
            new string[] { "mock_3", "Recorded Tech Mock #3 · CI/CD, Terraform & Sec (W41)", "State locking, drift, OIDC, Trivy/SBOM & Vault" },
            new string[] { "mock_4", "Recorded Tech Mock #4 · K8s, Obs & GenAI (W41)", "Troubleshooting, PromQL, Loki, OTel, RAG safety" },
            new string[] { "sd_1", "System Design #1 · 99.99% HA 3-Tier Multi-AZ + DR", "RPO < 15m, RTO < 1h, WAF, ALB, Multi-AZ RDS, backups" },
            new string[] { "sd_2", "System Design #2 · Zero-Downtime Multi-Cluster CI/CD", "Argo CD GitOps, Canary/Blue-Green, automated rollback" },
            new string[] { "sd_3", "System Design #3 · 3rd-Party API Outage Resilience", "Circuit breaker, Redis cache, SQS/DLQ, graceful fallback" },
            new string[] { "bf_1", "Blank-File Drill #1 · Multi-Stage Secure Dockerfile (W43)", "No Googling: non-root, pinned digest, healthcheck" },
            new string[] { "bf_2", "Blank-File Drill #2 · Terraform VPC + S3 Remote State (W43)", "Backend lock, least-priv SG, variables, outputs" },
            new string[] { "bf_3", "Blank-File Drill #3 · K8s Deploy + Probe + NetPol (W43)", "Requests/limits, liveness vs readiness, default-deny" }
        };

        private static readonly string[] Stages = new string[] {
            "Saved", "Applied", "Screening", "Tech Round", "System Design", "Final", "Offer", "Rejected"
        };

        private static readonly string[] TargetRoles = new string[] {
            "DevOps Engineer", "Cloud Engineer (AWS/Azure)", "Platform Engineer",
            "Site Reliability Engineer (SRE)", "Kubernetes Engineer", "OpenShift Engineer",
            "Terraform / IaC Engineer", "Multi-Cloud Engineer"
        };

        private static readonly object MockLock = new object();
        private static DispatcherTimer _mockTimer;
        private static int _mockSecs = 120;
        private static bool _mockRunning = false;
        private static List<QaItem> _mockQueue = new List<QaItem>();
        private static int _mockIdx = 0;
        private static int _mockScore = 0;
        private static bool _mockShowAns = false;
        private static bool _mockUseAll = false;
        private static string _mockPresetLabel = "2m Answer";
        private static TextBlock _mockTimeTxt;
        private static Button _mockToggleBtn;

        public static void EnsureDefaults(CareerState cs)
        {
            if (cs == null) return;
            if (cs.StarStories == null) cs.StarStories = new Dictionary<string, StarStory>();
            if (cs.Milestones == null) cs.Milestones = new Dictionary<string, bool>();
            if (cs.Drills == null) cs.Drills = new Dictionary<string, bool>();
            if (cs.Applications == null) cs.Applications = new List<JobApplication>();
            for (int i = 0; i < StarDefs.Length; i++)
            {
                string id = StarDefs[i][0];
                if (!cs.StarStories.ContainsKey(id) || cs.StarStories[id] == null)
                {
                    cs.StarStories[id] = new StarStory
                    {
                        Id = id, Title = StarDefs[i][1], Prompt = StarDefs[i][2],
                        Situation = "", Task = "", Action = "", Result = "", Ready = false
                    };
                }
            }
        }

        public static int ComputeReadinessPct(TrackerEngine eng, out string breakdown)
        {
            if (eng.State.Career == null) eng.State.Career = new CareerState();
            EnsureDefaults(eng.State.Career);
            CareerState cs = eng.State.Career;

            double skills = eng.DoneSkills() / 35.0 * 25.0;
            double projs = eng.DoneProjects() / 18.0 * 20.0;

            int certsDone = 0;
            string[] certKeys = new string[] { "cert_az104", "cert_cka", "cert_aws", "cert_ex280" };
            for (int i = 0; i < certKeys.Length; i++) { bool d; if (cs.Milestones.TryGetValue(certKeys[i], out d) && d) certsDone++; }
            double certs = Math.Min(1.0, certsDone / 2.0) * 20.0; // AZ-104 + CKA = 100% core cert score!

            int starReady = cs.StarStories.Values.Count(s => s != null && s.Ready);
            double stars = starReady / 6.0 * 15.0;

            int drillsDone = 0;
            for (int i = 0; i < DrillDefs.Length; i++) { bool d; if (cs.Drills.TryGetValue(DrillDefs[i][0], out d) && d) drillsDone++; }
            double drills = drillsDone / (double)DrillDefs.Length * 10.0;

            int totalQ = Math.Max(1, eng.TotalQaCount());
            double qa = Math.Min(1.0, eng.MasteredQaCount() / (totalQ * 0.50)) * 10.0; // 50% mastery = full baseline

            int pct = (int)Math.Round(skills + projs + certs + stars + drills + qa);
            breakdown = "Skills " + eng.DoneSkills() + "/35  ·  Projects " + eng.DoneProjects() + "/18  ·  Core Certs " + Math.Min(certsDone, 2) + "/2  ·  STAR " + starReady + "/6  ·  Drills " + drillsDone + "/" + DrillDefs.Length;
            return Math.Max(0, Math.Min(100, pct));
        }

        public static UIElement BuildCareerTab(
            TrackerEngine eng,
            string subTab,
            string appStageFilter,
            Action<string> onSubTab,
            Action<string> onStageFilter,
            Action<string> onOpenDoc,
            Action onRerender)
        {
            if (eng.State.Career == null) eng.State.Career = new CareerState();
            EnsureDefaults(eng.State.Career);
            StackPanel sp = new StackPanel();
            string breakdown;
            int readiness = ComputeReadinessPct(eng, out breakdown);
            CareerState cs = eng.State.Career;
            int starReady = cs.StarStories.Values.Count(s => s != null && s.Ready);
            int drillsDone = DrillDefs.Count(d => cs.Drills.ContainsKey(d[0]) && cs.Drills[d[0]]);
            int msDone = MilestoneDefs.Count(m => cs.Milestones.ContainsKey(m[0]) && cs.Milestones[m[0]]);
            int appsTotal = cs.Applications.Count;

            // Hero Readiness Banner
            Border hero = Theme.SectionCard(new Thickness(20, 15, 20, 14), new Thickness(0, 0, 0, 12), Theme.Indigo);
            hero.Background = Theme.BrushHex("#11172E");
            Grid hg = new Grid();
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hl = new StackPanel();
            hl.Children.Add(new TextBlock { Text = "DEVOPS, SRE & MULTI-CLOUD JOB PREPARATION  ·  5-YOE TARGET", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo });
            hl.Children.Add(new TextBlock { Text = "Job Readiness Score: " + readiness + "%", FontSize = 20, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 3, 0, 2) });
            hl.Children.Add(new TextBlock { Text = breakdown, FontSize = 11.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
            Border pb = Theme.ProgressBar(readiness, Theme.AccentGradient(), 7);
            pb.Margin = new Thickness(0, 9, 16, 0);
            hl.Children.Add(pb);
            hg.Children.Add(hl);

            Border scorePill = new Border
            {
                Background = readiness >= 75 ? Theme.GreenBg : (readiness >= 35 ? Theme.BlueBg : Theme.Card),
                BorderBrush = readiness >= 75 ? Theme.GreenBorder : (readiness >= 35 ? Theme.BlueBorder : Theme.BorderStrong),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16, 10, 16, 10),
                VerticalAlignment = VerticalAlignment.Center
            };
            StackPanel spBox = new StackPanel();
            spBox.Children.Add(new TextBlock { Text = appsTotal + " / 60+", FontSize = 16, FontWeight = FontWeights.ExtraBold, Foreground = Theme.BlueText, HorizontalAlignment = HorizontalAlignment.Center });
            spBox.Children.Add(new TextBlock { Text = "Applications Goal", FontSize = 9.5, Foreground = Theme.Muted, HorizontalAlignment = HorizontalAlignment.Center });
            scorePill.Child = spBox;
            Grid.SetColumn(scorePill, 1);
            hg.Children.Add(scorePill);
            hero.Child = hg;
            sp.Children.Add(hero);

            // Sub-Navigation Tabs
            WrapPanel subBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            string[][] tabs = new string[][] {
                new string[] { "overview", "Overview & Roadmap (" + msDone + "/" + MilestoneDefs.Length + ")" },
                new string[] { "star", "STAR Stories (" + starReady + "/6)" },
                new string[] { "mock", "Mock Interview Arena" },
                new string[] { "drills", "Mocks & System Design (" + drillsDone + "/" + DrillDefs.Length + ")" },
                new string[] { "jobs", "Job Tracker (" + appsTotal + ")" }
            };
            for (int i = 0; i < tabs.Length; i++)
            {
                string id = tabs[i][0];
                bool act = (subTab == id);
                Button b = Theme.ActionButton(tabs[i][1],
                    act ? Theme.BlueBg : Theme.Card,
                    act ? Theme.BlueBorder : Theme.Border,
                    act ? Theme.BlueText : Theme.Muted, 12, 6, 11.5);
                b.Margin = new Thickness(0, 0, 6, 6);
                b.Click += delegate { onSubTab(id); };
                subBar.Children.Add(b);
            }
            sp.Children.Add(subBar);

            if (subTab == "star") sp.Children.Add(BuildStarBuilder(eng, onRerender));
            else if (subTab == "mock") sp.Children.Add(BuildMockArena(eng, onRerender));
            else if (subTab == "drills") sp.Children.Add(BuildDrillsList(eng, onRerender));
            else if (subTab == "jobs") sp.Children.Add(BuildJobTracker(eng, appStageFilter, onStageFilter, onRerender));
            else sp.Children.Add(BuildCareerOverview(eng, onOpenDoc, onRerender));

            return sp;
        }

        private static UIElement BuildCareerOverview(TrackerEngine eng, Action<string> onOpenDoc, Action onRerender)
        {
            CareerState cs = eng.State.Career;
            StackPanel sp = new StackPanel();

            // Target Role Chips
            Border roleCard = Theme.SectionCard(new Thickness(15, 12, 15, 10), new Thickness(0, 0, 0, 12), Theme.Border);
            StackPanel rs = new StackPanel();
            rs.Children.Add(new TextBlock { Text = "TARGET 5-YOE ROLES", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 7) });
            WrapPanel rw = new WrapPanel();
            for (int i = 0; i < TargetRoles.Length; i++)
            {
                Border p = Theme.Pill(TargetRoles[i], Theme.PanelSoft, Theme.BorderStrong, Theme.Text, 10.5);
                p.Margin = new Thickness(0, 0, 6, 6);
                rw.Children.Add(p);
            }
            rs.Children.Add(rw);
            roleCard.Child = rs;
            sp.Children.Add(roleCard);

            // 2-col: Career Checklist | Quick Prep Docs
            Grid two = new Grid();
            two.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.45, GridUnitType.Star) });
            two.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            two.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

            Border msCard = Theme.SectionCard(new Thickness(16, 14, 16, 10), new Thickness(0), Theme.Border);
            StackPanel ms = new StackPanel();
            ms.Children.Add(new TextBlock { Text = "CERTIFICATIONS, LINKEDIN & RESUME CHECKLIST", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, Margin = new Thickness(0, 0, 0, 10) });
            for (int i = 0; i < MilestoneDefs.Length; i++)
            {
                string id = MilestoneDefs[i][0];
                string title = MilestoneDefs[i][1];
                string desc = MilestoneDefs[i][2];
                bool done = false;
                cs.Milestones.TryGetValue(id, out done);
                Border row = new Border
                {
                    Background = done ? Theme.GreenBg : Theme.PanelSoft,
                    BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(11, 8, 11, 8),
                    Margin = new Thickness(0, 0, 0, 6)
                };
                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                string capId = id; string capT = title;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(capT, target)) { cb.IsChecked = !target; return; }
                    cs.Milestones[capId] = target;
                    eng.SaveState();
                    onRerender();
                };
                rg.Children.Add(cb);
                StackPanel rl = new StackPanel();
                rl.Children.Add(new TextBlock { Text = title, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap });
                rl.Children.Add(new TextBlock { Text = desc, FontSize = 10.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                Grid.SetColumn(rl, 1); rg.Children.Add(rl);
                row.Child = rg;
                ms.Children.Add(row);
            }
            msCard.Child = ms;
            Grid.SetColumn(msCard, 0);
            two.Children.Add(msCard);

            StackPanel right = new StackPanel();
            Border docsCard = Theme.SectionCard(new Thickness(16, 14, 16, 12), new Thickness(0, 0, 0, 12), Theme.Border);
            StackPanel ds = new StackPanel();
            ds.Children.Add(new TextBlock { Text = "READ-IN-APP CAREER GUIDES", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 9) });
            AddDocLink(ds, "Interview Prep Hub (STAR + Designs)", "09-Interview-Prep/README.md", onOpenDoc);
            AddDocLink(ds, "Career & Job Tracker Template", "10-Career-and-SoftSkills/README.md", onOpenDoc);
            AddDocLink(ds, "50 Interview Memory Hooks", "01-Roadmap/interview-memory-short-notes.md", onOpenDoc);
            AddDocLink(ds, "18 Portfolio Projects Index", "07-Projects-Portfolio/README.md", onOpenDoc);
            AddDocLink(ds, "Certifications Hub (AZ-104/CKA/AWS)", "08-Certifications/README.md", onOpenDoc);
            docsCard.Child = ds;
            right.Children.Add(docsCard);

            Border tipCard = Theme.SectionCard(new Thickness(15, 13, 15, 13), new Thickness(0), Theme.Warn);
            StackPanel ts = new StackPanel();
            ts.Children.Add(new TextBlock { Text = "5-YOE HIRING RULE OF THUMB", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(0, 0, 0, 6) });
            ts.Children.Add(new TextBlock
            {
                Text = "Every resume bullet must follow:\nAction Verb + Tool + Quantified Impact.\n\nExample: \"Migrated 18 services to EKS + Argo CD GitOps with OIDC, cutting deploy time 45m → 6m and removing static AWS keys.\"\n\nPair every project with an architecture PNG, Terraform destroy steps & a 60s STAR pitch.",
                FontSize = 11.5, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, LineHeight = 18
            });
            tipCard.Child = ts;
            right.Children.Add(tipCard);
            Grid.SetColumn(right, 2);
            two.Children.Add(right);

            sp.Children.Add(two);
            return sp;
        }

        private static void AddDocLink(StackPanel host, string label, string relPath, Action<string> onOpenDoc)
        {
            Button b = Theme.ActionButton("📘 " + label, Theme.Card, Theme.Border, Theme.BlueText, 10, 6, 11);
            b.HorizontalContentAlignment = HorizontalAlignment.Left;
            b.Margin = new Thickness(0, 0, 0, 5);
            string cap = relPath;
            b.Click += delegate { onOpenDoc(cap); };
            host.Children.Add(b);
        }

        private static UIElement BuildStarBuilder(TrackerEngine eng, Action onRerender)
        {
            CareerState cs = eng.State.Career;
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = "Lock all 6 STAR stories by W41 (Oct 2027). Write real metrics in Result (latency, %, $, hours saved) and click Save Story.",
                FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 10), TextWrapping = TextWrapping.Wrap
            });

            for (int i = 0; i < StarDefs.Length; i++)
            {
                string id = StarDefs[i][0];
                StarStory st = cs.StarStories[id];
                Border card = Theme.SectionCard(new Thickness(15, 13, 15, 12), new Thickness(0, 0, 0, 10), st.Ready ? Theme.GreenBorder : Theme.Border);
                if (st.Ready) card.Background = Theme.GreenBg;
                StackPanel csPanel = new StackPanel();

                Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                StackPanel hl = new StackPanel();
                hl.Children.Add(new TextBlock { Text = st.Title, FontSize = 13.5, FontWeight = FontWeights.Bold, Foreground = st.Ready ? Theme.GreenText : Theme.Text });
                hl.Children.Add(new TextBlock { Text = st.Prompt, FontSize = 11, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                hdr.Children.Add(hl);

                CheckBox rcb = new CheckBox { Content = "Ready", IsChecked = st.Ready, VerticalAlignment = VerticalAlignment.Center, Foreground = Theme.GreenText, FontSize = 11.5 };
                StarStory capSt = st;
                rcb.Click += delegate
                {
                    capSt.Ready = (rcb.IsChecked == true);
                    eng.SaveState();
                    onRerender();
                };
                Grid.SetColumn(rcb, 1); hdr.Children.Add(rcb);
                csPanel.Children.Add(hdr);

                Grid fields = new Grid();
                fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
                fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                TextBox tbS = MakeStarBox("Situation (context & scale)", st.Situation);
                TextBox tbT = MakeStarBox("Task (your ownership)", st.Task);
                TextBox tbA = MakeStarBox("Action (exact tools, flags & trade-offs)", st.Action);
                TextBox tbR = MakeStarBox("Result (quantified %, $, uptime, MTTR)", st.Result);

                StackPanel colL = new StackPanel();
                colL.Children.Add(FieldLabel("S · SITUATION")); colL.Children.Add(tbS);
                colL.Children.Add(FieldLabel("A · ACTION")); colL.Children.Add(tbA);
                StackPanel colR = new StackPanel();
                colR.Children.Add(FieldLabel("T · TASK")); colR.Children.Add(tbT);
                colR.Children.Add(FieldLabel("R · RESULT (NUMBERS!)")); colR.Children.Add(tbR);
                Grid.SetColumn(colL, 0); Grid.SetColumn(colR, 2);
                fields.Children.Add(colL); fields.Children.Add(colR);
                csPanel.Children.Add(fields);

                StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
                TextBlock saved = new TextBlock { FontSize = 11, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
                Button saveBtn = Theme.ActionButton("Save Story", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 5, 11);
                saveBtn.Click += delegate
                {
                    capSt.Situation = tbS.Text.Trim();
                    capSt.Task = tbT.Text.Trim();
                    capSt.Action = tbA.Text.Trim();
                    capSt.Result = tbR.Text.Trim();
                    eng.SaveStateQuiet();
                    saved.Text = "Saved!";
                };
                Button copyBtn = Theme.ActionButton("Copy Full STAR", Theme.Card, Theme.BorderStrong, Theme.BlueText, 11, 5, 11);
                copyBtn.Margin = new Thickness(7, 0, 0, 0);
                copyBtn.Click += delegate
                {
                    string txt = capSt.Title + "\n"
                        + "Situation: " + tbS.Text.Trim() + "\n"
                        + "Task: " + tbT.Text.Trim() + "\n"
                        + "Action: " + tbA.Text.Trim() + "\n"
                        + "Result: " + tbR.Text.Trim();
                    try { Clipboard.SetText(txt); saved.Text = "Copied to clipboard!"; } catch { }
                };
                btnRow.Children.Add(saveBtn); btnRow.Children.Add(copyBtn); btnRow.Children.Add(saved);
                csPanel.Children.Add(btnRow);

                card.Child = csPanel;
                sp.Children.Add(card);
            }
            return sp;
        }

        private static TextBlock FieldLabel(string t)
        {
            return new TextBlock { Text = t, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(2, 4, 0, 3) };
        }

        private static TextBox MakeStarBox(string tip, string val)
        {
            return new TextBox
            {
                Text = val ?? "",
                ToolTip = tip,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalContentAlignment = VerticalAlignment.Top,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Height = 56,
                Padding = new Thickness(8, 6, 8, 6),
                FontSize = 11.5,
                Margin = new Thickness(0, 0, 0, 4)
            };
        }

        private static UIElement BuildDrillsList(TrackerEngine eng, Action onRerender)
        {
            CareerState cs = eng.State.Career;
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = "Complete 4 recorded mocks (W41), 3 system design whiteboards (W42), and 3 blank-file drills (W43) before final interviews.",
                FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 10), TextWrapping = TextWrapping.Wrap
            });
            for (int i = 0; i < DrillDefs.Length; i++)
            {
                string id = DrillDefs[i][0];
                string title = DrillDefs[i][1];
                string desc = DrillDefs[i][2];
                bool done = false;
                cs.Drills.TryGetValue(id, out done);
                Border row = new Border
                {
                    Background = done ? Theme.GreenBg : Theme.Panel,
                    BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(14, 10, 14, 10),
                    Margin = new Thickness(0, 0, 0, 7)
                };
                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
                string capId = id; string capT = title;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(capT, target)) { cb.IsChecked = !target; return; }
                    cs.Drills[capId] = target;
                    eng.SaveState();
                    onRerender();
                };
                rg.Children.Add(cb);
                StackPanel rl = new StackPanel();
                rl.Children.Add(new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = done ? Theme.GreenText : Theme.Text });
                rl.Children.Add(new TextBlock { Text = desc, FontSize = 11.5, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
                Grid.SetColumn(rl, 1); rg.Children.Add(rl);
                row.Child = rg;
                sp.Children.Add(row);
            }
            return sp;
        }

        private static void EnsureMockTimer(Action onTickUi)
        {
            lock (MockLock)
            {
                if (_mockTimer != null) return;
                _mockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                _mockTimer.Tick += delegate
                {
                    if (!_mockRunning) return;
                    _mockSecs--;
                    if (_mockSecs <= 0)
                    {
                        _mockSecs = 0;
                        _mockRunning = false;
                        _mockTimer.Stop();
                    }
                    if (_mockTimeTxt != null)
                    {
                        _mockTimeTxt.Text = (_mockSecs / 60).ToString("00") + ":" + (_mockSecs % 60).ToString("00");
                        _mockTimeTxt.Foreground = _mockSecs == 0 ? Theme.Danger : (_mockRunning ? Theme.Warn : Theme.BlueText);
                    }
                    if (_mockToggleBtn != null && !_mockRunning) _mockToggleBtn.Content = "▶ Start";
                };
            }
        }

        private static void StartMockRound(TrackerEngine eng, int count, int secsPerQ, string presetLbl)
        {
            List<QaItem> pool = new List<QaItem>();
            if (_mockUseAll)
            {
                foreach (KeyValuePair<string, List<QaItem>> kv in eng.Repo.QaByTopic) pool.AddRange(kv.Value);
            }
            else
            {
                List<string> un = eng.GetUnlockedQaTopics();
                for (int i = 0; i < un.Count; i++)
                    if (eng.Repo.QaByTopic.ContainsKey(un[i])) pool.AddRange(eng.Repo.QaByTopic[un[i]]);
            }
            Random rng = new Random();
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                QaItem tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
            }
            _mockQueue = pool.Take(Math.Min(count, pool.Count)).ToList();
            _mockIdx = 0;
            _mockScore = 0;
            _mockShowAns = false;
            _mockSecs = secsPerQ;
            _mockPresetLabel = presetLbl;
            _mockRunning = false;
            if (_mockTimer != null) _mockTimer.Stop();
        }

        private static UIElement BuildMockArena(TrackerEngine eng, Action onRerender)
        {
            EnsureMockTimer(onRerender);
            StackPanel sp = new StackPanel();

            Border ctrl = Theme.SectionCard(new Thickness(15, 12, 15, 12), new Thickness(0, 0, 0, 12), Theme.Border);
            WrapPanel cw = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            CheckBox allCb = new CheckBox { Content = "Include all 770 Q&As", IsChecked = _mockUseAll, Foreground = Theme.Text, FontSize = 11.5, Margin = new Thickness(0, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
            allCb.Click += delegate { _mockUseAll = (allCb.IsChecked == true); };
            cw.Children.Add(allCb);

            Button b3 = Theme.ActionButton("Start 3-Q Sprint (90s)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 11, 5, 11);
            b3.Margin = new Thickness(0, 0, 6, 0);
            b3.Click += delegate { StartMockRound(eng, 3, 90, "90s Sprint"); onRerender(); };
            cw.Children.Add(b3);

            Button b5 = Theme.ActionButton("Start 5-Q Mock (2m)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 11, 5, 11);
            b5.Margin = new Thickness(0, 0, 6, 0);
            b5.Click += delegate { StartMockRound(eng, 5, 120, "2m Answer"); onRerender(); };
            cw.Children.Add(b5);

            Button bSd = Theme.ActionButton("Start Deep Mock (3m)", Theme.Card, Theme.Indigo, Theme.Indigo, 11, 5, 11);
            bSd.Click += delegate { StartMockRound(eng, 5, 180, "3m Deep"); onRerender(); };
            cw.Children.Add(bSd);
            ctrl.Child = cw;
            sp.Children.Add(ctrl);

            if (_mockQueue.Count == 0)
            {
                Border emp = Theme.SectionCard(new Thickness(20, 22, 20, 22), new Thickness(0), Theme.Border);
                emp.Child = new TextBlock
                {
                    Text = "Click a Mock button above to draw random interview questions with a live spoken-answer timer.\nTip: Answer aloud using Situation → Architecture → Exact Flag/Metric → Trade-off!",
                    FontSize = 12.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, LineHeight = 20
                };
                sp.Children.Add(emp);
                return sp;
            }

            if (_mockIdx >= _mockQueue.Count)
            {
                Border fin = Theme.SectionCard(new Thickness(20, 20, 20, 20), new Thickness(0), Theme.Green);
                fin.Background = Theme.GreenBg;
                StackPanel fs = new StackPanel();
                fs.Children.Add(new TextBlock { Text = "MOCK ROUND COMPLETE!", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText });
                fs.Children.Add(new TextBlock { Text = "Score: " + _mockScore + " / " + _mockQueue.Count + " nailed cold", FontSize = 22, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 6) });
                fs.Children.Add(new TextBlock { Text = "Every 'Got It' question was marked Mastered in your Q&A Bank automatically.", FontSize = 12, Foreground = Theme.Muted });
                fin.Child = fs;
                sp.Children.Add(fin);
                return sp;
            }

            QaItem q = _mockQueue[_mockIdx];
            Border qCard = Theme.SectionCard(new Thickness(20, 16, 20, 16), new Thickness(0), Theme.Sky);
            StackPanel qs = new StackPanel();

            Grid qh = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            qh.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            qh.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            qs.Children.Add(qh);
            qh.Children.Add(new TextBlock { Text = "QUESTION " + (_mockIdx + 1) + " / " + _mockQueue.Count + "  ·  " + q.Topic.ToUpperInvariant() + "  ·  SCORE " + _mockScore + "  ·  " + _mockPresetLabel, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center });

            StackPanel tBox = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _mockTimeTxt = new TextBlock
            {
                Text = (_mockSecs / 60).ToString("00") + ":" + (_mockSecs % 60).ToString("00"),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = _mockRunning ? Theme.Warn : Theme.BlueText,
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            _mockToggleBtn = Theme.ActionButton(_mockRunning ? "⏸ Pause" : "▶ Start", _mockRunning ? Theme.WarnBg : Theme.GreenBg, _mockRunning ? Theme.Warn : Theme.GreenBorder, _mockRunning ? Theme.Warn : Theme.GreenText, 10, 5, 11);
            _mockToggleBtn.Click += delegate
            {
                _mockRunning = !_mockRunning;
                if (_mockRunning) _mockTimer.Start(); else _mockTimer.Stop();
                onRerender();
            };
            tBox.Children.Add(_mockTimeTxt); tBox.Children.Add(_mockToggleBtn);
            Grid.SetColumn(tBox, 1); qh.Children.Add(tBox);

            qs.Children.Add(new TextBlock { Text = q.Question, FontSize = 17, FontWeight = FontWeights.Bold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 14) });

            if (_mockShowAns)
            {
                Border ansBox = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.BorderStrong, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 11, 14, 11), Margin = new Thickness(0, 0, 0, 12) };
                ansBox.Child = new TextBlock { Text = q.Answer, FontSize = 13, Foreground = Theme.BlueText, TextWrapping = TextWrapping.Wrap, LineHeight = 20 };
                qs.Children.Add(ansBox);
            }

            StackPanel act = new StackPanel { Orientation = Orientation.Horizontal };
            Button revBtn = Theme.ActionButton(_mockShowAns ? "Hide Model Answer" : "Reveal Model Answer", Theme.Card, Theme.BorderStrong, Theme.Text, 12, 6, 11.5);
            revBtn.Margin = new Thickness(0, 0, 8, 0);
            revBtn.Click += delegate { _mockShowAns = !_mockShowAns; onRerender(); };
            act.Children.Add(revBtn);

            Button gotBtn = Theme.ActionButton("✓ Got It (Master + Next)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 6, 11.5);
            gotBtn.Margin = new Thickness(0, 0, 8, 0);
            gotBtn.Click += delegate
            {
                _mockScore++;
                eng.State.MasteredQAs[q.Key] = true;
                eng.SaveState();
                _mockIdx++; _mockShowAns = false; _mockRunning = false;
                if (_mockTimer != null) _mockTimer.Stop();
                _mockSecs = _mockPresetLabel.StartsWith("90") ? 90 : (_mockPresetLabel.StartsWith("3") ? 180 : 120);
                onRerender();
            };
            act.Children.Add(gotBtn);

            Button missBtn = Theme.ActionButton("Review Again →", Theme.WarnBg, Theme.Warn, Theme.Warn, 12, 6, 11.5);
            missBtn.Click += delegate
            {
                _mockIdx++; _mockShowAns = false; _mockRunning = false;
                if (_mockTimer != null) _mockTimer.Stop();
                _mockSecs = _mockPresetLabel.StartsWith("90") ? 90 : (_mockPresetLabel.StartsWith("3") ? 180 : 120);
                onRerender();
            };
            act.Children.Add(missBtn);
            qs.Children.Add(act);

            qCard.Child = qs;
            sp.Children.Add(qCard);
            return sp;
        }

        private static UIElement BuildJobTracker(TrackerEngine eng, string stageFilter, Action<string> onStageFilter, Action onRerender)
        {
            CareerState cs = eng.State.Career;
            StackPanel sp = new StackPanel();

            // Pipeline Funnel Metrics
            int total = cs.Applications.Count;
            int active = cs.Applications.Count(a => a.Stage != "Saved" && a.Stage != "Rejected");
            int interviews = cs.Applications.Count(a => a.Stage == "Screening" || a.Stage == "Tech Round" || a.Stage == "System Design" || a.Stage == "Final");
            int offers = cs.Applications.Count(a => a.Stage == "Offer");
            int refs = cs.Applications.Count(a => a.Referral);

            Grid kpi = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            for (int i = 0; i < 4; i++) kpi.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            kpi.Children.Add(MiniKpi("APPLIED / SAVED", total.ToString(), "Goal: 60–80 tailored", Theme.Sky, 0));
            kpi.Children.Add(MiniKpi("ACTIVE PIPELINE", active.ToString(), refs + " with referral", Theme.Indigo, 1));
            kpi.Children.Add(MiniKpi("INTERVIEWS", interviews.ToString(), "Screen → Final", Theme.Warn, 2));
            kpi.Children.Add(MiniKpi("OFFERS", offers.ToString(), "Target 5-YOE role!", Theme.Green, 3));
            sp.Children.Add(kpi);

            // Add Application Form
            Border form = Theme.SectionCard(new Thickness(14, 12, 14, 12), new Thickness(0, 0, 0, 12), Theme.BorderStrong);
            StackPanel fs = new StackPanel();
            fs.Children.Add(new TextBlock { Text = "ADD JOB APPLICATION", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 7) });
            Grid fg = new Grid();
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.3, GridUnitType.Star) });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBox tbCo = new TextBox { Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 6, 0), FontSize = 11.5, ToolTip = "Company name" };
            TextBox tbRole = new TextBox { Text = "DevOps Engineer", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 6, 0), FontSize = 11.5, ToolTip = "Role title" };
            TextBox tbMatch = new TextBox { Text = "85%", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 6, 0), FontSize = 11.5, ToolTip = "Stack match %" };
            TextBox tbNext = new TextBox { Text = "Follow up D+5", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 6, 0), FontSize = 11.5, ToolTip = "Next action" };
            CheckBox cbRef = new CheckBox { Content = "Ref", Foreground = Theme.Muted, FontSize = 11, Margin = new Thickness(2, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            Button addBtn = Theme.ActionButton("+ Add", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 5, 11.5);
            addBtn.Click += delegate
            {
                string co = tbCo.Text.Trim();
                if (string.IsNullOrEmpty(co)) return;
                cs.Applications.Insert(0, new JobApplication
                {
                    Id = Guid.NewGuid().ToString("N").Substring(0, 6),
                    DateApplied = DateTime.Today.ToString("yyyy-MM-dd"),
                    Company = co,
                    Role = string.IsNullOrWhiteSpace(tbRole.Text) ? "DevOps Engineer" : tbRole.Text.Trim(),
                    StackMatch = tbMatch.Text.Trim(),
                    Referral = (cbRef.IsChecked == true),
                    Stage = "Applied",
                    NextAction = tbNext.Text.Trim(),
                    Notes = ""
                });
                eng.SaveState();
                onRerender();
            };
            Grid.SetColumn(tbCo, 0); Grid.SetColumn(tbRole, 1); Grid.SetColumn(tbMatch, 2);
            Grid.SetColumn(tbNext, 3); Grid.SetColumn(cbRef, 4); Grid.SetColumn(addBtn, 5);
            fg.Children.Add(tbCo); fg.Children.Add(tbRole); fg.Children.Add(tbMatch);
            fg.Children.Add(tbNext); fg.Children.Add(cbRef); fg.Children.Add(addBtn);
            fs.Children.Add(fg);
            fs.Children.Add(new TextBlock { Text = "Columns: Company  ·  Role  ·  Match %  ·  Next Action  ·  Referral?", FontSize = 10, Foreground = Theme.Subtle, Margin = new Thickness(2, 5, 0, 0) });
            form.Child = fs;
            sp.Children.Add(form);

            // Filter Bar + Export to Markdown
            WrapPanel fBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            string[] flts = new string[] { "All", "Saved", "Applied", "Screening", "Tech Round", "System Design", "Final", "Offer", "Rejected" };
            for (int i = 0; i < flts.Length; i++)
            {
                string f = flts[i];
                bool act = (stageFilter == f);
                Button fb = Theme.ActionButton(f, act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 9, 4, 10.5);
                fb.Margin = new Thickness(0, 0, 5, 4);
                fb.Click += delegate { onStageFilter(f); };
                fBar.Children.Add(fb);
            }
            TextBlock expMsg = new TextBlock { FontSize = 11, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 4) };
            Button expBtn = Theme.ActionButton("Copy MD Table", Theme.Card, Theme.BorderStrong, Theme.Sky, 10, 4, 10.5);
            expBtn.Margin = new Thickness(6, 0, 0, 4);
            expBtn.ToolTip = "Copy formatted Markdown table for 10-Career-and-SoftSkills/README.md";
            expBtn.Click += delegate
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("| # | Date Applied | Company | Role | Stack Match | Referral? | Stage | Next Action |");
                sb.AppendLine("|---|--------------|---------|------|-------------|-----------|-------|-------------|");
                for (int i = 0; i < cs.Applications.Count; i++)
                {
                    JobApplication a = cs.Applications[i];
                    sb.AppendLine("| " + (i + 1) + " | " + a.DateApplied + " | " + a.Company + " | " + a.Role + " | " + a.StackMatch + " | " + (a.Referral ? "Yes" : "No") + " | " + a.Stage + " | " + a.NextAction + " |");
                }
                try { Clipboard.SetText(sb.ToString()); expMsg.Text = "Copied!"; } catch { }
            };
            fBar.Children.Add(expBtn); fBar.Children.Add(expMsg);
            sp.Children.Add(fBar);

            List<JobApplication> list = stageFilter == "All" ? cs.Applications : cs.Applications.Where(a => a.Stage == stageFilter).ToList();
            if (list.Count == 0)
            {
                sp.Children.Add(new TextBlock { Text = "No applications in this stage yet. Add one above when you start applying (W40+ target: 60–80 tailored apps)!", FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(4, 10, 0, 0) });
                return sp;
            }
            for (int i = 0; i < list.Count; i++)
            {
                JobApplication a = list[i];
                Border row = Theme.SectionCard(new Thickness(13, 9, 10, 9), new Thickness(0, 0, 0, 7), a.Stage == "Offer" ? Theme.GreenBorder : Theme.Border);
                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel rl = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                rl.Children.Add(new TextBlock { Text = a.Company + "  ·  " + a.Role + (a.Referral ? "  [Referral]" : ""), FontSize = 13, FontWeight = FontWeights.Bold, Foreground = a.Stage == "Offer" ? Theme.GreenText : Theme.Text });
                rl.Children.Add(new TextBlock { Text = a.DateApplied + "  ·  Match " + a.StackMatch + "  ·  Next: " + (string.IsNullOrEmpty(a.NextAction) ? "—" : a.NextAction), FontSize = 11, Foreground = Theme.Muted });
                rg.Children.Add(rl);

                Border stPill = Theme.Pill(a.Stage, a.Stage == "Offer" ? Theme.GreenBg : (a.Stage == "Rejected" ? Theme.DangerBg : Theme.BlueBg),
                    a.Stage == "Offer" ? Theme.GreenBorder : (a.Stage == "Rejected" ? Theme.Danger : Theme.BlueBorder),
                    a.Stage == "Offer" ? Theme.GreenText : (a.Stage == "Rejected" ? Theme.Danger : Theme.BlueText), 10);
                stPill.Margin = new Thickness(8, 0, 8, 0);
                Grid.SetColumn(stPill, 1); rg.Children.Add(stPill);

                JobApplication cap = a;
                Button advBtn = Theme.ActionButton("Stage →", Theme.Card, Theme.BorderStrong, Theme.Sky, 9, 4, 10.5);
                advBtn.Margin = new Thickness(0, 0, 5, 0);
                advBtn.Click += delegate
                {
                    int idx = Array.IndexOf(Stages, cap.Stage);
                    cap.Stage = Stages[(idx + 1) % Stages.Length];
                    eng.SaveState();
                    onRerender();
                };
                Grid.SetColumn(advBtn, 2); rg.Children.Add(advBtn);

                Button delBtn = Theme.ActionButton("✕", Theme.PanelSoft, Theme.Border, Theme.Muted, 7, 4, 10);
                delBtn.Click += delegate
                {
                    if (!Theme.ConfirmDelete(cap.Company + " — " + cap.Role)) return;
                    cs.Applications.Remove(cap);
                    eng.SaveState();
                    onRerender();
                };
                Grid.SetColumn(delBtn, 3); rg.Children.Add(delBtn);

                row.Child = rg;
                sp.Children.Add(row);
            }
            return sp;
        }

        private static Border MiniKpi(string label, string val, string sub, MediaBrush color, int col)
        {
            Border b = Theme.SectionCard(new Thickness(13, 10, 13, 10), new Thickness(col == 0 ? 0 : 4, 0, col == 3 ? 0 : 4, 0), Theme.Border);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Subtle });
            sp.Children.Add(new TextBlock { Text = val, FontSize = 21, FontWeight = FontWeights.ExtraBold, Foreground = color, Margin = new Thickness(0, 2, 0, 1) });
            sp.Children.Add(new TextBlock { Text = sub, FontSize = 10, Foreground = Theme.Muted });
            b.Child = sp;
            Grid.SetColumn(b, col);
            return b;
        }
    }
}
