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
    // Timed Cert & Senior 5-YOE Interview Exam Simulator (AZ-104 / CKA / SAA-C03 / Full Bank).
    // Hides answers until reveal, grades against 70% pass bar & auto-flags misses as SM-2 Again (D+1)!
    public static class ExamSimulator
    {
        private static Window _openDlg = null;

        public static void Show(Window owner, TrackerEngine eng, Action onFinished)
        {
            if (_openDlg != null)
            {
                try { _openDlg.Activate(); } catch { }
                return;
            }

            Window dlg = new Window
            {
                Title = "Timed Cert & Interview Exam Simulator",
                Width = 820,
                Height = 610,
                MinWidth = 680,
                MinHeight = 500,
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
            List<QaItem> deck = new List<QaItem>();
            Dictionary<int, int> grades = new Dictionary<int, int>(); // 1=correct, -1=missed, 0=skipped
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

                Border hero = Theme.SectionCard(new Thickness(18, 16, 18, 16), new Thickness(0, 0, 0, 14), Theme.BlueBorder);
                StackPanel hs = new StackPanel();
                hs.Children.Add(new TextBlock { Text = "TIMED CERT & 5-YOE INTERVIEW EXAM SIMULATOR", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
                hs.Children.Add(new TextBlock { Text = "Practice Under Real Exam Pressure (70% Pass Threshold)", FontSize = 17, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 4) });
                hs.Children.Add(new TextBlock { Text = "Answers stay hidden until you speak/think through your answer and click Reveal. Every missed question is automatically scheduled as 'Again (D+1)' in your SM-2 Spaced-Repetition queue!", FontSize = 12, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap });
                hero.Child = hs;
                root.Children.Add(hero);

                Border cfg = Theme.SectionCard(new Thickness(18, 16, 18, 16), new Thickness(0, 0, 0, 12), Theme.Border);
                StackPanel cs = new StackPanel();

                List<string> unlocked = eng.GetUnlockedQaTopics();
                CheckBox unlockedOnlyCb = new CheckBox { Content = "Unlocked / Started topics only (" + unlocked.Count + "/35 topics)", IsChecked = unlocked.Count > 0, Foreground = Theme.GreenText, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 10), Cursor = Cursors.Hand };
                cs.Children.Add(unlockedOnlyCb);

                WrapPanel topicRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 12), VerticalAlignment = VerticalAlignment.Center };
                topicRow.Children.Add(new TextBlock { Text = "Topic Scope: ", FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
                ComboBox topicCb = new ComboBox { Width = 220, FontSize = 12 };
                topicCb.Items.Add("ALL");
                foreach (string k in eng.Repo.QaByTopic.Keys.OrderBy(x => x)) topicCb.Items.Add(k);
                topicCb.SelectedIndex = 0;
                topicRow.Children.Add(topicCb);
                cs.Children.Add(topicRow);

                cs.Children.Add(new TextBlock { Text = "PICK EXAM PRESET TO START IMMEDIATELY:", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 4, 0, 8) });

                WrapPanel presets = new WrapPanel();
                int[][] defs = new int[][] {
                    new int[] { 10, 10 },
                    new int[] { 20, 20 },
                    new int[] { 30, 30 }
                };
                string[] labels = new string[] {
                    "Quick Sprint · 10 Qs (10 min)",
                    "Standard Mock · 20 Qs (20 min)",
                    "Full Exam · 30 Qs (30 min)"
                };

                TextBlock errTb = new TextBlock { FontSize = 11.5, Foreground = Theme.Danger, Margin = new Thickness(0, 8, 0, 0), TextWrapping = TextWrapping.Wrap };

                for (int i = 0; i < defs.Length; i++)
                {
                    int qCount = defs[i][0];
                    int mins = defs[i][1];
                    Button pb = Theme.ActionButton(labels[i], i == 1 ? Theme.GreenBg : Theme.BlueBg, i == 1 ? Theme.GreenBorder : Theme.BlueBorder, i == 1 ? Theme.GreenText : Theme.BlueText, 14, 9, 12);
                    pb.Margin = new Thickness(0, 0, 8, 8);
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
                        // Fisher-Yates shuffle
                        Random rng = new Random();
                        for (int k = pool.Count - 1; k > 0; k--)
                        {
                            int j = rng.Next(k + 1);
                            QaItem tmp = pool[k]; pool[k] = pool[j]; pool[j] = tmp;
                        }
                        deck = pool.Take(Math.Min(qCount, pool.Count)).ToList();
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
                QaItem q = deck[curIdx];

                // Top Exam Bar
                Border bar = Theme.SectionCard(new Thickness(14, 10, 14, 10), new Thickness(0, 0, 0, 12), Theme.BorderStrong);
                Grid bg = new Grid();
                bg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                bg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel bl = new StackPanel();
                bl.Children.Add(new TextBlock { Text = "QUESTION " + (curIdx + 1) + " OF " + deck.Count + "  ·  " + q.Topic.ToUpperInvariant() + " Q#" + (q.Index + 1), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Sky });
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
                for (int i = 0; i < deck.Count; i++)
                {
                    int g = grades.ContainsKey(i) ? grades[i] : 0;
                    if (g == 1) correct++;
                    else if (g == -1) { missed++; missedItems.Add(deck[i]); }
                    else skipped++;
                }
                int pct = deck.Count > 0 ? (int)Math.Round(correct * 100.0 / deck.Count) : 0;
                bool passed = pct >= 70;
                int usedSec = Math.Max(0, totalSec - remSec);

                Border hero = Theme.SectionCard(new Thickness(18, 16, 18, 16), new Thickness(0, 0, 0, 14), passed ? Theme.GreenBorder : Theme.Danger);
                StackPanel hs = new StackPanel();
                hs.Children.Add(new TextBlock { Text = passed ? "EXAM RESULT · PASSED (>= 70%)" : "EXAM RESULT · NEEDS REVIEW (< 70%)", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = passed ? Theme.Green : Theme.Danger });
                hs.Children.Add(new TextBlock { Text = pct + "%  (" + correct + " / " + deck.Count + " Correct)", FontSize = 24, FontWeight = FontWeights.ExtraBold, Foreground = passed ? Theme.GreenText : Theme.Danger, Margin = new Thickness(0, 4, 0, 4) });
                hs.Children.Add(new TextBlock { Text = "Missed: " + missed + " (auto-queued as Again D+1 in SM-2!)  ·  Skipped: " + skipped + "  ·  Time Used: " + (usedSec / 60) + "m " + (usedSec % 60).ToString("00") + "s", FontSize = 12, Foreground = Theme.Muted });
                hero.Child = hs;
                root.Children.Add(hero);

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
                Button againBtn = Theme.ActionButton("New Exam", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 14, 8, 12);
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
