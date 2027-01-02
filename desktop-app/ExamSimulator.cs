using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MediaBrush = System.Windows.Media.Brush;

namespace DevOps2027Tracker
{
    public class ExamDeckEntry
    {
        public QaItem Question { get; set; }
        public string DomainName { get; set; }
        public int DomainWeight { get; set; }
    }

    // Weighted Cert & Senior 5-YOE Interview Exam Simulator (AZ-104 / CKA / SAA-C03 / EX280 / Custom).
    // Draws proportionally by official exam domain weights, grades per-domain, logs ExamHistory & flags misses as SM-2 Again (D+1)!
    public static class ExamSimulator
    {
        private static Window _openDlg = null;

        private static List<CertExamSpec> AllMockSpecs()
        {
            List<CertExamSpec> list = CertReadinessEngine.BuildSpecs();
            list.Add(new CertExamSpec
            {
                Code = "EX280",
                Title = "Red Hat OpenShift 4 Administrator",
                TargetDate = "2027-12-26",
                ColorHex = "#F87171",
                Domains = new List<CertDomainSpec>
                {
                    new CertDomainSpec { Name = "OpenShift Arch, Operators & RHCOS", WeightPct = 25, Topics = new string[] { "openshift", "kubernetes" } },
                    new CertDomainSpec { Name = "SCC Security, RBAC & Auth", WeightPct = 25, Topics = new string[] { "openshift", "vault", "trivy" } },
                    new CertDomainSpec { Name = "Routes, Networking & Ingress", WeightPct = 20, Topics = new string[] { "openshift", "networking", "nginx" } },
                    new CertDomainSpec { Name = "Quotas, GitOps & Troubleshooting", WeightPct = 30, Topics = new string[] { "openshift", "argocd", "helm", "linux" } }
                }
            });
            return list;
        }

        private static List<ExamDeckEntry> BuildWeightedDeck(TrackerEngine eng, CertExamSpec spec, int totalCount)
        {
            Random rng = new Random();
            List<ExamDeckEntry> deck = new List<ExamDeckEntry>();
            HashSet<string> usedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Shuffle helper
            Action<List<QaItem>> shuffle = delegate(List<QaItem> items)
            {
                for (int k = items.Count - 1; k > 0; k--)
                {
                    int j = rng.Next(k + 1);
                    QaItem tmp = items[k]; items[k] = items[j]; items[j] = tmp;
                }
            };

            for (int di = 0; di < spec.Domains.Count; di++)
            {
                CertDomainSpec dom = spec.Domains[di];
                int quota = (int)Math.Max(1, Math.Round(totalCount * (dom.WeightPct / 100.0)));
                List<QaItem> domPool = new List<QaItem>();
                if (dom.Topics != null && eng.Repo != null && eng.Repo.QaByTopic != null)
                {
                    for (int ti = 0; ti < dom.Topics.Length; ti++)
                    {
                        List<QaItem> tq;
                        if (eng.Repo.QaByTopic.TryGetValue(dom.Topics[ti], out tq) && tq != null)
                        {
                            for (int qi = 0; qi < tq.Count; qi++)
                            {
                                if (!usedKeys.Contains(tq[qi].Key))
                                    domPool.Add(tq[qi]);
                            }
                        }
                    }
                }
                shuffle(domPool);
                int added = 0;
                for (int pi = 0; pi < domPool.Count && added < quota; pi++)
                {
                    if (usedKeys.Add(domPool[pi].Key))
                    {
                        deck.Add(new ExamDeckEntry { Question = domPool[pi], DomainName = dom.Name, DomainWeight = dom.WeightPct });
                        added++;
                    }
                }
            }

            // Trim or top up cleanly if rounding gave +/-1
            while (deck.Count > totalCount) deck.RemoveAt(deck.Count - 1);
            for (int k = deck.Count - 1; k > 0; k--)
            {
                int j = rng.Next(k + 1);
                ExamDeckEntry tmp = deck[k]; deck[k] = deck[j]; deck[j] = tmp;
            }
            return deck;
        }

        public static void Show(Window owner, TrackerEngine eng, Action onFinished)
        {
            if (_openDlg != null)
            {
                try { _openDlg.Activate(); } catch { }
                return;
            }

            Window dlg = new Window
            {
                Title = "Timed Weighted Cert & 5-YOE Exam Simulator",
                Width = 860,
                Height = 650,
                MinWidth = 700,
                MinHeight = 520,
                Background = Theme.Bg,
                Foreground = Theme.Text,
                FontFamily = Theme.Font,
                Owner = owner,
                WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
            };
            _openDlg = dlg;

            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            dlg.Closed += delegate { timer.Stop(); _openDlg = null; };

            ScrollViewer sc = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(18, 16, 18, 16) };
            StackPanel root = new StackPanel();
            sc.Content = root;
            dlg.Content = sc;

            // Exam State
            List<ExamDeckEntry> deck = new List<ExamDeckEntry>();
            Dictionary<int, int> grades = new Dictionary<int, int>(); // 1=correct, -1=missed, 0=skipped
            string activeExamCode = "CUSTOM";
            int curIdx = 0;
            bool answerRevealed = false;
            int remSec = 0;
            int totalSec = 0;
            TextBlock timerTb = null;

            Action renderScorecard = null;
            Action renderQuestion = null;

            Action renderSetup = delegate
            {
                timer.Stop();
                root.Children.Clear();

                Border hero = Theme.SectionCard(new Thickness(18, 15, 18, 15), new Thickness(0, 0, 0, 12), Theme.BlueBorder);
                StackPanel hs = new StackPanel();
                hs.Children.Add(new TextBlock { Text = "TIMED WEIGHTED CERT & 5-YOE INTERVIEW EXAM SIMULATOR", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
                hs.Children.Add(new TextBlock { Text = "Practice Under Official Domain Weights (70% Pass Threshold)", FontSize = 17, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 4) });
                hs.Children.Add(new TextBlock { Text = "Answers stay hidden until you speak/think through your answer and click Reveal. Domain scores are logged to your history, and every missed question is auto-scheduled as 'Again (D+1)' in SM-2 Spaced Repetition!", FontSize = 12, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                hero.Child = hs;
                root.Children.Add(hero);

                // Official Weighted Cert Mock Presets
                Border certBox = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0, 0, 0, 12), Theme.Indigo);
                StackPanel certSp = new StackPanel();
                certSp.Children.Add(new TextBlock { Text = "OFFICIAL WEIGHTED CERT MOCK EXAMS (PROPORTIONAL DOMAIN SAMPLING)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, Margin = new Thickness(0, 0, 0, 8) });
                TextBlock errTb = new TextBlock { FontSize = 11.5, Foreground = Theme.Danger, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap };

                List<CertExamSpec> specs = AllMockSpecs();
                int[] specQs = new int[] { 25, 20, 25, 20 };
                int[] specMins = new int[] { 30, 25, 30, 25 };
                WrapPanel certBtns = new WrapPanel();
                for (int si = 0; si < specs.Count; si++)
                {
                    CertExamSpec spItem = specs[si];
                    int qn = si < specQs.Length ? specQs[si] : 20;
                    int mn = si < specMins.Length ? specMins[si] : 25;
                    MediaBrush accent = Theme.BrushHex(spItem.ColorHex);
                    Button cb = Theme.ActionButton(spItem.Code + " Mock · " + qn + " Qs (" + mn + "m)", Theme.Card, accent, accent, 12, 8, 11.5);
                    cb.Margin = new Thickness(0, 0, 8, 8);
                    cb.ToolTip = spItem.Title + " — weighted across " + spItem.Domains.Count + " official exam domains";
                    cb.Click += delegate
                    {
                        List<ExamDeckEntry> built = BuildWeightedDeck(eng, spItem, qn);
                        if (built.Count == 0)
                        {
                            errTb.Text = "No Q&A items found for " + spItem.Code + " domains.";
                            return;
                        }
                        deck = built;
                        activeExamCode = spItem.Code;
                        grades.Clear();
                        curIdx = 0;
                        answerRevealed = false;
                        totalSec = mn * 60;
                        remSec = totalSec;
                        timer.Start();
                        renderQuestion();
                    };
                    certBtns.Children.Add(cb);
                }
                certSp.Children.Add(certBtns);
                certBox.Child = certSp;
                root.Children.Add(certBox);

                // Custom Topic / Unlocked Sprint Box
                Border cfg = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0, 0, 0, 12), Theme.Border);
                StackPanel cs = new StackPanel();
                cs.Children.Add(new TextBlock { Text = "CUSTOM TOPIC / INTERVIEW SPRINT", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 8) });

                List<string> unlocked = eng.GetUnlockedQaTopics();
                CheckBox unlockedOnlyCb = new CheckBox { Content = "Unlocked / Started topics only (" + unlocked.Count + "/35 topics)", IsChecked = unlocked.Count > 0, Foreground = Theme.GreenText, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 8), Cursor = Cursors.Hand };
                cs.Children.Add(unlockedOnlyCb);

                WrapPanel topicRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 10), VerticalAlignment = VerticalAlignment.Center };
                topicRow.Children.Add(new TextBlock { Text = "Topic Scope: ", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
                ComboBox topicCb = new ComboBox { Width = 220, FontSize = 12 };
                topicCb.Items.Add("ALL");
                foreach (string k in eng.Repo.QaByTopic.Keys.OrderBy(x => x)) topicCb.Items.Add(k);
                topicCb.SelectedIndex = 0;
                topicRow.Children.Add(topicCb);
                cs.Children.Add(topicRow);

                WrapPanel presets = new WrapPanel();
                int[][] defs = new int[][] {
                    new int[] { 10, 10 },
                    new int[] { 20, 20 },
                    new int[] { 30, 30 }
                };
                string[] labels = new string[] {
                    "Quick Sprint · 10 Qs (10m)",
                    "Standard Mock · 20 Qs (20m)",
                    "Full Sprint · 30 Qs (30m)"
                };

                for (int i = 0; i < defs.Length; i++)
                {
                    int qCount = defs[i][0];
                    int mins = defs[i][1];
                    Button pb = Theme.ActionButton(labels[i], i == 1 ? Theme.GreenBg : Theme.BlueBg, i == 1 ? Theme.GreenBorder : Theme.BlueBorder, i == 1 ? Theme.GreenText : Theme.BlueText, 13, 8, 11.5);
                    pb.Margin = new Thickness(0, 0, 8, 6);
                    pb.Click += delegate
                    {
                        bool onlyUnl = (unlockedOnlyCb.IsChecked == true);
                        string pickTopic = topicCb.SelectedItem != null ? topicCb.SelectedItem.ToString() : "ALL";
                        List<QaItem> pool = new List<QaItem>();
                        if (pickTopic != "ALL" && eng.Repo.QaByTopic.ContainsKey(pickTopic))
                        {
                            pool.AddRange(eng.Repo.QaByTopic[pickTopic]);
                        }
                        else
                        {
                            foreach (KeyValuePair<string, List<QaItem>> kv in eng.Repo.QaByTopic)
                            {
                                if (onlyUnl && unlocked.Count > 0 && !unlocked.Contains(kv.Key)) continue;
                                pool.AddRange(kv.Value);
                            }
                        }
                        if (pool.Count == 0)
                        {
                            errTb.Text = "No questions matched that filter — uncheck 'Unlocked only' or pick ALL topics.";
                            return;
                        }
                        Random rng = new Random();
                        for (int k = pool.Count - 1; k > 0; k--)
                        {
                            int j = rng.Next(k + 1);
                            QaItem tmp = pool[k]; pool[k] = pool[j]; pool[j] = tmp;
                        }
                        deck = pool.Take(Math.Min(qCount, pool.Count))
                            .Select(x => new ExamDeckEntry { Question = x, DomainName = x.Topic.ToUpperInvariant(), DomainWeight = 0 })
                            .ToList();
                        activeExamCode = pickTopic == "ALL" ? "SPRINT" : pickTopic.ToUpperInvariant();
                        grades.Clear();
                        curIdx = 0;
                        answerRevealed = false;
                        totalSec = mins * 60;
                        remSec = totalSec;
                        timer.Start();
                        renderQuestion();
                    };
                    presets.Children.Add(pb);
                }
                cs.Children.Add(presets);
                cs.Children.Add(errTb);
                cfg.Child = cs;
                root.Children.Add(cfg);

                // Recent Mock Exam Score History
                if (eng.State.ExamHistory != null && eng.State.ExamHistory.Count > 0)
                {
                    Border histBox = Theme.SectionCard(new Thickness(16, 12, 16, 12), new Thickness(0), Theme.Border);
                    StackPanel hsp = new StackPanel();
                    hsp.Children.Add(new TextBlock { Text = "RECENT MOCK EXAM HISTORY (" + eng.State.ExamHistory.Count + " ATTEMPTS)", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 6) });
                    int showN = Math.Min(5, eng.State.ExamHistory.Count);
                    for (int hi = 0; hi < showN; hi++)
                    {
                        ExamScoreRecord r = eng.State.ExamHistory[hi];
                        Border hr = new Border { Background = Theme.PanelSoft, BorderBrush = r.Passed ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 0, 0, 4) };
                        Grid hg = new Grid();
                        hg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        hg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        string weakTxt = string.IsNullOrEmpty(r.WeakestDomain) ? "" : ("  ·  Focus: " + r.WeakestDomain);
                        hg.Children.Add(new TextBlock { Text = r.DateIso + "  ·  " + r.ExamCode + "  ·  " + r.Correct + "/" + r.Total + weakTxt, FontSize = 11, Foreground = Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis });
                        TextBlock scTxt = new TextBlock { Text = r.Pct + "% " + (r.Passed ? "PASS" : "REVIEW"), FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = r.Passed ? Theme.GreenText : Theme.Warn };
                        Grid.SetColumn(scTxt, 1);
                        hg.Children.Add(scTxt);
                        hr.Child = hg;
                        hsp.Children.Add(hr);
                    }
                    histBox.Child = hsp;
                    root.Children.Add(histBox);
                }
            };

            timer.Tick += delegate
            {
                if (remSec > 0) remSec--;
                if (timerTb != null)
                {
                    timerTb.Text = "TIME LEFT " + (remSec / 60).ToString("00") + ":" + (remSec % 60).ToString("00");
                    timerTb.Foreground = remSec <= 120 ? Theme.Danger : Theme.Warn;
                }
                if (remSec <= 0)
                {
                    timer.Stop();
                    renderScorecard();
                }
            };

            renderQuestion = delegate
            {
                if (curIdx >= deck.Count)
                {
                    timer.Stop();
                    renderScorecard();
                    return;
                }
                root.Children.Clear();
                ExamDeckEntry entry = deck[curIdx];
                QaItem q = entry.Question;

                // Top Exam Bar
                Border bar = Theme.SectionCard(new Thickness(14, 10, 14, 10), new Thickness(0, 0, 0, 12), Theme.BorderStrong);
                Grid bg = new Grid();
                bg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                bg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel bl = new StackPanel();
                string domMeta = entry.DomainWeight > 0 ? ("  ·  " + entry.DomainName.ToUpperInvariant() + " (" + entry.DomainWeight + "%)") : ("  ·  " + q.Topic.ToUpperInvariant());
                bl.Children.Add(new TextBlock { Text = activeExamCode + "  ·  QUESTION " + (curIdx + 1) + " OF " + deck.Count + domMeta, FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap });
                Border prog = Theme.ProgressBar((curIdx + 1) * 100.0 / Math.Max(1, deck.Count), Theme.Sky, 5);
                prog.Margin = new Thickness(0, 6, 16, 0);
                bl.Children.Add(prog);
                bg.Children.Add(bl);

                StackPanel br = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                timerTb = new TextBlock { Text = "TIME LEFT " + (remSec / 60).ToString("00") + ":" + (remSec % 60).ToString("00"), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = remSec <= 120 ? Theme.Danger : Theme.Warn, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                br.Children.Add(timerTb);
                Button endBtn = Theme.ActionButton("Finish Exam", Theme.Card, Theme.Danger, Theme.Danger, 10, 5, 10.5);
                endBtn.Click += delegate { timer.Stop(); renderScorecard(); };
                br.Children.Add(endBtn);
                Grid.SetColumn(br, 1); bg.Children.Add(br);
                bar.Child = bg;
                root.Children.Add(bar);

                // Question Card
                Border qCard = Theme.SectionCard(new Thickness(18, 16, 18, 16), new Thickness(0, 0, 0, 12), Theme.Indigo);
                StackPanel qs = new StackPanel();
                qs.Children.Add(new TextBlock { Text = "SPEAK OR WRITE YOUR ANSWER ALOUD BEFORE REVEALING:", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, Margin = new Thickness(0, 0, 0, 6) });
                qs.Children.Add(LabPlaygroundUI.MakeSelectableText(q.Question, Theme.Text, 16, "Segoe UI", true));
                qCard.Child = qs;
                root.Children.Add(qCard);

                if (!answerRevealed)
                {
                    WrapPanel act = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
                    Button revBtn = Theme.ActionButton("Reveal Model Answer", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 16, 9, 12.5);
                    revBtn.Margin = new Thickness(0, 0, 8, 0);
                    revBtn.Click += delegate { answerRevealed = true; renderQuestion(); };
                    act.Children.Add(revBtn);

                    Button skipBtn = Theme.ActionButton("Skip Question →", Theme.Card, Theme.Border, Theme.Muted, 12, 9, 11.5);
                    skipBtn.Click += delegate { grades[curIdx] = 0; curIdx++; answerRevealed = false; renderQuestion(); };
                    act.Children.Add(skipBtn);
                    root.Children.Add(act);
                }
                else
                {
                    Border aCard = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0, 0, 0, 14), Theme.GreenBorder);
                    StackPanel ansP = new StackPanel();
                    ansP.Children.Add(new TextBlock { Text = "SENIOR 5-YOE MODEL ANSWER", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Green, Margin = new Thickness(0, 0, 0, 5) });
                    ansP.Children.Add(LabPlaygroundUI.MakeSelectableText(q.Answer, Theme.Text, 13, "Segoe UI", false));
                    aCard.Child = ansP;
                    root.Children.Add(aCard);

                    WrapPanel gradeBar = new WrapPanel();
                    Button gotBtn = Theme.ActionButton("✓ Got It Right (Good)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 14, 9, 12);
                    gotBtn.Margin = new Thickness(0, 0, 8, 0);
                    gotBtn.Click += delegate
                    {
                        grades[curIdx] = 1;
                        eng.RateQa(q, "good");
                        curIdx++; answerRevealed = false; renderQuestion();
                    };
                    gradeBar.Children.Add(gotBtn);

                    Button missBtn = Theme.ActionButton("✗ Missed It (Flag Again D+1)", Theme.BrushHex("#2A1215"), Theme.Danger, Theme.Danger, 14, 9, 12);
                    missBtn.Click += delegate
                    {
                        grades[curIdx] = -1;
                        eng.RateQa(q, "again");
                        curIdx++; answerRevealed = false; renderQuestion();
                    };
                    gradeBar.Children.Add(missBtn);
                    root.Children.Add(gradeBar);
                }
            };

            renderScorecard = delegate
            {
                root.Children.Clear();
                timerTb = null;
                int correct = 0, missed = 0, skipped = 0;
                List<QaItem> missedItems = new List<QaItem>();
                Dictionary<string, int> domTotal = new Dictionary<string, int>();
                Dictionary<string, int> domCorrect = new Dictionary<string, int>();

                for (int i = 0; i < deck.Count; i++)
                {
                    string dName = deck[i].DomainName ?? "General";
                    if (!domTotal.ContainsKey(dName)) { domTotal[dName] = 0; domCorrect[dName] = 0; }
                    domTotal[dName]++;
                    int g = grades.ContainsKey(i) ? grades[i] : 0;
                    if (g == 1) { correct++; domCorrect[dName]++; }
                    else if (g == -1) { missed++; missedItems.Add(deck[i].Question); }
                    else skipped++;
                }
                int pct = deck.Count > 0 ? (int)Math.Round(correct * 100.0 / deck.Count) : 0;
                bool passed = pct >= 70;
                int usedSec = Math.Max(0, totalSec - remSec);

                string weakestDom = "";
                double weakestPct = 101.0;
                foreach (KeyValuePair<string, int> kv in domTotal)
                {
                    double dp = kv.Value > 0 ? (domCorrect[kv.Key] * 100.0 / kv.Value) : 0.0;
                    if (dp < weakestPct) { weakestPct = dp; weakestDom = kv.Key; }
                }

                // Persist to ExamHistory
                if (deck.Count > 0)
                {
                    if (eng.State.ExamHistory == null) eng.State.ExamHistory = new List<ExamScoreRecord>();
                    eng.State.ExamHistory.Insert(0, new ExamScoreRecord
                    {
                        DateIso = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                        ExamCode = activeExamCode,
                        Correct = correct,
                        Total = deck.Count,
                        Pct = pct,
                        Passed = passed,
                        DurationSec = usedSec,
                        WeakestDomain = weakestDom
                    });
                    if (eng.State.ExamHistory.Count > 30)
                        eng.State.ExamHistory.RemoveRange(30, eng.State.ExamHistory.Count - 30);
                    eng.SaveState();
                }

                Border hero = Theme.SectionCard(new Thickness(18, 16, 18, 16), new Thickness(0, 0, 0, 12), passed ? Theme.GreenBorder : Theme.Danger);
                StackPanel hs = new StackPanel();
                hs.Children.Add(new TextBlock { Text = activeExamCode + (passed ? " · EXAM PASSED (>= 70%)" : " · NEEDS REVIEW (< 70%)"), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = passed ? Theme.Green : Theme.Danger });
                hs.Children.Add(new TextBlock { Text = pct + "%  (" + correct + " / " + deck.Count + " Correct)", FontSize = 24, FontWeight = FontWeights.ExtraBold, Foreground = passed ? Theme.GreenText : Theme.Danger, Margin = new Thickness(0, 4, 0, 4) });
                hs.Children.Add(new TextBlock { Text = "Missed: " + missed + " (auto-queued as Again D+1 in SM-2!)  ·  Skipped: " + skipped + "  ·  Time Used: " + (usedSec / 60) + "m " + (usedSec % 60).ToString("00") + "s", FontSize = 12, Foreground = Theme.Muted });
                hero.Child = hs;
                root.Children.Add(hero);

                // Per-Domain Breakdown
                if (domTotal.Count > 0)
                {
                    Border domCard = Theme.SectionCard(new Thickness(15, 12, 15, 12), new Thickness(0, 0, 0, 12), Theme.BorderStrong);
                    StackPanel dsp = new StackPanel();
                    dsp.Children.Add(new TextBlock { Text = "DOMAIN PERFORMANCE BREAKDOWN", FontSize = 10.2, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 8) });
                    foreach (KeyValuePair<string, int> kv in domTotal)
                    {
                        int dc = domCorrect[kv.Key];
                        int dt = kv.Value;
                        double dp = dt > 0 ? Math.Round(dc * 100.0 / dt, 0) : 0;
                        MediaBrush barCol = dp >= 70 ? Theme.Green : (dp >= 45 ? Theme.Warn : Theme.Danger);
                        StackPanel dr = new StackPanel { Margin = new Thickness(0, 0, 0, 7) };
                        Grid dh = new Grid();
                        dh.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                        dh.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                        dh.Children.Add(new TextBlock { Text = kv.Key + (kv.Key == weakestDom && dp < 70 ? "  ← WEAKEST" : ""), FontSize = 11.2, FontWeight = FontWeights.SemiBold, Foreground = kv.Key == weakestDom && dp < 70 ? Theme.Warn : Theme.Text });
                        TextBlock dScore = new TextBlock { Text = dc + "/" + dt + " (" + dp + "%)", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = barCol };
                        Grid.SetColumn(dScore, 1);
                        dh.Children.Add(dScore);
                        dr.Children.Add(dh);
                        Border dBar = Theme.ProgressBar(dp, barCol, 5);
                        dBar.Margin = new Thickness(0, 3, 0, 0);
                        dr.Children.Add(dBar);
                        dsp.Children.Add(dr);
                    }
                    domCard.Child = dsp;
                    root.Children.Add(domCard);
                }

                if (missedItems.Count > 0)
                {
                    root.Children.Add(new TextBlock { Text = "MISSED QUESTIONS (NOW PRIORITIZED IN DAILY SNAP CHECK):", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(2, 0, 0, 8) });
                    for (int i = 0; i < missedItems.Count; i++)
                    {
                        QaItem mq = missedItems[i];
                        Border mc = Theme.SectionCard(new Thickness(12, 9, 12, 9), new Thickness(0, 0, 0, 7), Theme.Danger);
                        StackPanel msp = new StackPanel();
                        msp.Children.Add(new TextBlock { Text = mq.Topic.ToUpperInvariant() + " · Q#" + (mq.Index + 1), FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn });
                        msp.Children.Add(LabPlaygroundUI.MakeSelectableText(mq.Question, Theme.Text, 12, "Segoe UI", true));
                        TextBox ans = LabPlaygroundUI.MakeSelectableText(mq.Answer, Theme.Muted, 11.2, "Segoe UI", false);
                        ans.Margin = new Thickness(0, 4, 0, 0);
                        msp.Children.Add(ans);
                        mc.Child = msp;
                        root.Children.Add(mc);
                    }
                }

                WrapPanel ftr = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
                Button againBtn = Theme.ActionButton("New Mock Exam", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 14, 8, 12);
                againBtn.Margin = new Thickness(0, 0, 8, 0);
                againBtn.Click += delegate { renderSetup(); };
                ftr.Children.Add(againBtn);

                Button closeBtn = Theme.ActionButton("Done & Close", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 14, 8, 12);
                closeBtn.Click += delegate { dlg.Close(); if (onFinished != null) onFinished(); };
                ftr.Children.Add(closeBtn);
                root.Children.Add(ftr);

                if (onFinished != null) onFinished();
            };

            renderSetup();
            dlg.Show();
        }
    }
}
