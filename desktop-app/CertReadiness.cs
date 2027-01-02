using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MediaBrush = System.Windows.Media.Brush;

namespace DevOps2027Tracker
{
    public class CertDomainSpec
    {
        public string Name { get; set; }
        public int WeightPct { get; set; }
        public string[] Topics { get; set; }
        public string[] LabIds { get; set; }
    }

    public class CertExamSpec
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string TargetDate { get; set; }
        public string ColorHex { get; set; }
        public List<CertDomainSpec> Domains { get; set; }
    }

    public class CertDomainResult
    {
        public CertDomainSpec Spec { get; set; }
        public int LabsDone { get; set; }
        public int LabsTotal { get; set; }
        public int QaDone { get; set; }
        public int QaTotal { get; set; }
        public double ReadinessPct { get; set; }
        public string FirstPendingLab { get; set; }
    }

    public class CertExamResult
    {
        public CertExamSpec Spec { get; set; }
        public int DaysLeft { get; set; }
        public double WeightedPct { get; set; }
        public string Verdict { get; set; }
        public string WeakestDomain { get; set; }
        public string NextLabId { get; set; }
        public List<CertDomainResult> Domains { get; set; }
        public CertExamResult() { Domains = new List<CertDomainResult>(); }
    }

    // Official exam domain weights mapped directly to live Q&A mastery & Playground lab completion (strict C# 5).
    public static class CertReadinessEngine
    {
        public static List<CertExamSpec> BuildSpecs()
        {
            return new List<CertExamSpec>
            {
                new CertExamSpec
                {
                    Code = "AZ-104", Title = "Microsoft Azure Administrator", TargetDate = "2027-02-21", ColorHex = "#38BDF8",
                    Domains = new List<CertDomainSpec>
                    {
                        new CertDomainSpec { Name = "Identities & Governance", WeightPct = 22, Topics = new string[] { "azure" }, LabIds = new string[] { "p2_az01", "p2_az02", "p2_az03" } },
                        new CertDomainSpec { Name = "Implement & Manage Storage", WeightPct = 18, Topics = new string[] { "azure", "hardware" }, LabIds = new string[] { "p2_az04", "p2_az05", "p2_az06" } },
                        new CertDomainSpec { Name = "Deploy & Manage Compute", WeightPct = 22, Topics = new string[] { "azure", "linux", "docker" }, LabIds = new string[] { "p2_az07", "p2_az11", "p2_az12" } },
                        new CertDomainSpec { Name = "Configure Virtual Networking", WeightPct = 20, Topics = new string[] { "networking", "azure" }, LabIds = new string[] { "w1_4", "w1_5", "p2_az08", "p2_az09", "p2_az10" } },
                        new CertDomainSpec { Name = "Monitor & Maintain Resources", WeightPct = 18, Topics = new string[] { "azure", "prometheus", "grafana" }, LabIds = new string[] { "p2_az13", "p2_az14", "p2_az15" } }
                    }
                },
                new CertExamSpec
                {
                    Code = "CKA", Title = "Certified Kubernetes Administrator", TargetDate = "2027-04-11", ColorHex = "#34D399",
                    Domains = new List<CertDomainSpec>
                    {
                        new CertDomainSpec { Name = "Cluster Architecture & Config", WeightPct = 25, Topics = new string[] { "kubernetes", "helm" }, LabIds = new string[] { "p3_dk06", "p3_dk07", "p4_cka01", "p4_cka02" } },
                        new CertDomainSpec { Name = "Workloads & Scheduling", WeightPct = 15, Topics = new string[] { "kubernetes", "docker" }, LabIds = new string[] { "p3_dk01", "p3_dk02", "p3_dk08", "p4_cka03" } },
                        new CertDomainSpec { Name = "Services & Networking", WeightPct = 20, Topics = new string[] { "kubernetes", "networking", "nginx" }, LabIds = new string[] { "p3_dk09", "p4_cka04", "p4_cka05" } },
                        new CertDomainSpec { Name = "Storage (PV / PVC / SC)", WeightPct = 10, Topics = new string[] { "kubernetes", "linux" }, LabIds = new string[] { "p3_dk03", "p4_cka06" } },
                        new CertDomainSpec { Name = "Troubleshooting", WeightPct = 30, Topics = new string[] { "kubernetes", "linux", "bash" }, LabIds = new string[] { "p3_dk10", "p4_cka07", "p4_cka08" } }
                    }
                },
                new CertExamSpec
                {
                    Code = "SAA-C03", Title = "AWS Solutions Architect Associate", TargetDate = "2027-06-20", ColorHex = "#FB923C",
                    Domains = new List<CertDomainSpec>
                    {
                        new CertDomainSpec { Name = "Design Secure Architectures", WeightPct = 30, Topics = new string[] { "aws", "vault", "trivy" }, LabIds = new string[] { "p5_aws01", "p5_aws02", "p5_aws03" } },
                        new CertDomainSpec { Name = "Design Resilient Architectures", WeightPct = 26, Topics = new string[] { "aws", "networking", "db-ops" }, LabIds = new string[] { "p5_aws04", "p5_aws05", "p5_aws06" } },
                        new CertDomainSpec { Name = "Design High-Performing Arch.", WeightPct = 24, Topics = new string[] { "aws", "hardware", "nginx" }, LabIds = new string[] { "w1_1", "w1_2", "p5_aws07", "p5_aws08" } },
                        new CertDomainSpec { Name = "Design Cost-Optimized Arch.", WeightPct = 20, Topics = new string[] { "aws", "terraform" }, LabIds = new string[] { "p5_aws09", "p5_aws10" } }
                    }
                }
            };
        }

        private static bool IsLabComplete(TrackerEngine eng, string labId)
        {
            bool d = false;
            if (eng.State.LabsDone != null && eng.State.LabsDone.TryGetValue(labId, out d) && d) return true;
            string mv = "";
            return eng.State.LabsMastery != null && eng.State.LabsMastery.TryGetValue(labId, out mv) && !string.IsNullOrEmpty(mv);
        }

        public static List<CertExamResult> EvaluateAll(TrackerEngine eng)
        {
            List<CertExamSpec> specs = BuildSpecs();
            List<CertExamResult> results = new List<CertExamResult>();

            for (int si = 0; si < specs.Count; si++)
            {
                CertExamSpec sp = specs[si];
                CertExamResult er = new CertExamResult
                {
                    Spec = sp,
                    DaysLeft = TrackerEngine.DaysUntil(sp.TargetDate)
                };

                double weightedSum = 0.0;
                double weightTotal = 0.0;
                double lowestScore = 999.0;
                string weakestName = "";
                string firstLab = "";

                for (int di = 0; di < sp.Domains.Count; di++)
                {
                    CertDomainSpec d = sp.Domains[di];
                    int labsDone = 0;
                    int labsTotal = d.LabIds != null ? d.LabIds.Length : 0;
                    string domPendingLab = "";
                    for (int li = 0; li < labsTotal; li++)
                    {
                        if (IsLabComplete(eng, d.LabIds[li])) labsDone++;
                        else if (string.IsNullOrEmpty(domPendingLab)) domPendingLab = d.LabIds[li];
                    }

                    int qaDone = 0;
                    int qaTotal = 0;
                    if (d.Topics != null && eng.Repo != null && eng.Repo.QaByTopic != null)
                    {
                        for (int ti = 0; ti < d.Topics.Length; ti++)
                        {
                            List<QaItem> list;
                            if (!eng.Repo.QaByTopic.TryGetValue(d.Topics[ti], out list) || list == null) continue;
                            qaTotal += list.Count;
                            for (int qi = 0; qi < list.Count; qi++)
                                if (eng.IsQaMastered(list[qi])) qaDone++;
                        }
                    }

                    double labPct = labsTotal > 0 ? (labsDone * 100.0 / labsTotal) : 0.0;
                    double qaPct = qaTotal > 0 ? (qaDone * 100.0 / qaTotal) : 0.0;
                    double domScore = (labsTotal > 0 && qaTotal > 0) ? (labPct * 0.5 + qaPct * 0.5) : (labsTotal > 0 ? labPct : qaPct);

                    if (domScore < lowestScore)
                    {
                        lowestScore = domScore;
                        weakestName = d.Name;
                        if (!string.IsNullOrEmpty(domPendingLab)) firstLab = domPendingLab;
                    }
                    if (string.IsNullOrEmpty(firstLab) && !string.IsNullOrEmpty(domPendingLab))
                        firstLab = domPendingLab;

                    weightedSum += domScore * d.WeightPct;
                    weightTotal += d.WeightPct;

                    er.Domains.Add(new CertDomainResult
                    {
                        Spec = d,
                        LabsDone = labsDone,
                        LabsTotal = labsTotal,
                        QaDone = qaDone,
                        QaTotal = qaTotal,
                        ReadinessPct = Math.Round(domScore, 1),
                        FirstPendingLab = domPendingLab
                    });
                }

                er.WeightedPct = weightTotal > 0 ? Math.Round(weightedSum / weightTotal, 1) : 0.0;
                er.Verdict = er.WeightedPct >= 75.0 ? "BOOK READY" : (er.WeightedPct >= 45.0 ? "IN PROGRESS" : "NEEDS WORK");
                er.WeakestDomain = weakestName;
                er.NextLabId = firstLab;
                results.Add(er);
            }
            return results;
        }
    }

    public static class CertReadinessUI
    {
        public static UIElement BuildMatrixSection(TrackerEngine eng, Action<string> onOpenLab, Action onOpenExam)
        {
            List<CertExamResult> exams = CertReadinessEngine.EvaluateAll(eng);

            Border wrap = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0, 0, 0, 12), Theme.BorderStrong);
            StackPanel sp = new StackPanel();

            Grid top = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel tl = new StackPanel();
            tl.Children.Add(new TextBlock { Text = "CERT EXAM DOMAIN READINESS MATRIX  ·  AZ-104 · CKA · SAA-C03", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
            tl.Children.Add(new TextBlock { Text = "Official exam domain weights computed live from your 50% Playground Labs + 50% Q&A Bank mastery (target >= 75% before booking).", FontSize = 11, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            top.Children.Add(tl);

            WrapPanel topBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            Button drillBtn = Theme.ActionButton("15m Incident Drill →", Theme.BrushHex("#1A1838"), Theme.Indigo, Theme.Indigo, 10, 5, 10.6);
            drillBtn.Margin = new Thickness(0, 0, 6, 0);
            drillBtn.ToolTip = "Launch a 15-minute 3-incident timed live WSL2 drill (auto-updates this readiness matrix!)";
            drillBtn.Click += delegate { if (onOpenLab != null) onOpenLab("__DRILL__"); };
            topBtns.Children.Add(drillBtn);

            Button simBtn = Theme.ActionButton("Run Timed Mock Exam →", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 5, 10.8);
            simBtn.Click += delegate { if (onOpenExam != null) onOpenExam(); };
            topBtns.Children.Add(simBtn);
            Grid.SetColumn(topBtns, 1); top.Children.Add(topBtns);
            sp.Children.Add(top);

            Grid cols = new Grid();
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int i = 0; i < exams.Count && i < 3; i++)
            {
                CertExamResult er = exams[i];
                MediaBrush accent = Theme.BrushHex(er.Spec.ColorHex);
                MediaBrush vCol = er.WeightedPct >= 75.0 ? Theme.GreenText : (er.WeightedPct >= 45.0 ? Theme.Warn : Theme.Danger);

                Border card = new Border
                {
                    Background = Theme.PanelSoft,
                    BorderBrush = er.WeightedPct >= 75.0 ? Theme.GreenBorder : Theme.Border,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11),
                    Padding = new Thickness(13, 11, 13, 11)
                };
                StackPanel cs = new StackPanel();
                cs.Children.Add(new Border { Height = 3, Background = accent, CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 0, 0, 8) });

                Grid ch = new Grid();
                ch.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ch.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                StackPanel chl = new StackPanel();
                chl.Children.Add(new TextBlock { Text = er.Spec.Code + "  ·  " + (er.DaysLeft > 0 ? (er.DaysLeft + "d left") : "Due"), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = accent });
                chl.Children.Add(new TextBlock { Text = er.Spec.Title, FontSize = 12.2, FontWeight = FontWeights.Bold, Foreground = Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis });
                ch.Children.Add(chl);

                StackPanel chr = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right };
                chr.Children.Add(new TextBlock { Text = er.WeightedPct.ToString("0.0") + "%", FontSize = 16, FontWeight = FontWeights.ExtraBold, Foreground = vCol, HorizontalAlignment = HorizontalAlignment.Right });
                chr.Children.Add(new TextBlock { Text = er.Verdict, FontSize = 8.5, FontWeight = FontWeights.Bold, Foreground = vCol, HorizontalAlignment = HorizontalAlignment.Right });
                Grid.SetColumn(chr, 1); ch.Children.Add(chr);
                cs.Children.Add(ch);

                Border mainPb = Theme.ProgressBar(er.WeightedPct, vCol, 5);
                mainPb.Margin = new Thickness(0, 7, 0, 9);
                cs.Children.Add(mainPb);

                for (int di = 0; di < er.Domains.Count; di++)
                {
                    CertDomainResult dr = er.Domains[di];
                    MediaBrush dCol = dr.ReadinessPct >= 75.0 ? Theme.Green : (dr.ReadinessPct >= 45.0 ? Theme.Warn : Theme.Danger);
                    Grid dg = new Grid { Margin = new Thickness(0, 0, 0, 2) };
                    dg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    dg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    dg.Children.Add(new TextBlock { Text = dr.Spec.Name + " (" + dr.Spec.WeightPct + "%)", FontSize = 10.3, Foreground = Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis });
                    TextBlock pctTb = new TextBlock { Text = dr.ReadinessPct.ToString("0") + "%  ·  L " + dr.LabsDone + "/" + dr.LabsTotal + "  Q " + dr.QaDone + "/" + dr.QaTotal, FontSize = 9.5, Foreground = dCol, FontWeight = FontWeights.SemiBold };
                    Grid.SetColumn(pctTb, 1); dg.Children.Add(pctTb);
                    cs.Children.Add(dg);

                    Border dPb = Theme.ProgressBar(dr.ReadinessPct, dCol, 3.5);
                    dPb.Margin = new Thickness(0, 0, 0, 6);
                    cs.Children.Add(dPb);
                }

                if (!string.IsNullOrEmpty(er.WeakestDomain))
                {
                    cs.Children.Add(new TextBlock { Text = "Weakest: " + er.WeakestDomain, FontSize = 10, Foreground = Theme.Warn, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 2, 0, 6), TextTrimming = TextTrimming.CharacterEllipsis });
                }

                if (!string.IsNullOrEmpty(er.NextLabId))
                {
                    string capLab = er.NextLabId;
                    Button labBtn = Theme.ActionButton("Open Next Pending Lab (" + capLab + ") →", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 9, 4, 10);
                    labBtn.HorizontalAlignment = HorizontalAlignment.Left;
                    labBtn.Click += delegate { if (onOpenLab != null) onOpenLab(capLab); };
                    cs.Children.Add(labBtn);
                }

                card.Child = cs;
                Grid.SetColumn(card, i * 2);
                cols.Children.Add(card);
            }

            sp.Children.Add(cols);
            wrap.Child = sp;
            return wrap;
        }
    }
}
