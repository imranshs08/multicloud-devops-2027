using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MediaBrush = System.Windows.Media.Brush;

namespace DevOps2027Tracker
{
    public class PaletteItem
    {
        public string Kind { get; set; }      // TAB, ACTION, LAB, SANDBOX, DOC, SKILL, QA
        public string BadgeColor { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string SearchKey { get; set; } // pre-lowercased combined text
        public int Priority { get; set; }     // tie-breaker: tabs/actions/labs/sandboxes above raw Q&As
        public Action Run { get; set; }
    }

    public static class CommandPalette
    {
        private static Window _openDlg = null;

        public static List<PaletteItem> BuildIndex(
            TrackerEngine eng,
            Action<string> switchTab,
            Action<string> openLab,
            Action<string> openSandbox,
            Action<string> openDoc,
            Action<string> searchQa,
            Action toggleTimer,
            Action refreshGit,
            Action trimRam,
            Action openExam,
            Action openCheatSheet)
        {
            List<PaletteItem> items = new List<PaletteItem>(1024);

            // 1) Navigation Tabs
            string[][] tabs = new string[][] {
                new string[] { "today", "Today's Work", "Daily videos, focus timer, labs, revision, English & 3-Q snap check" },
                new string[] { "analytics", "Time & Study Analytics", "14-day chart, category & topic hours, weekly/monthly totals & CSV export" },
                new string[] { "pace", "Pace & Drift Monitor", "Repo-wide schedule health, zero-skip catch-up queue & 16 self-tests" },
                new string[] { "overview", "Overview & Cert Readiness Matrix (AZ-104 / CKA / SAA-C03)", "Weighted cert domain readiness, exam countdown & phase breakdown" },
                new string[] { "skills", "35 Skills Matrix", "All 35 Multi-Cloud & DevOps skills with status & notes links" },
                new string[] { "weeks", "48-Week Study Plan", "Week-by-week syllabus & dates (Dec 2026 – Nov 2027)" },
                new string[] { "projects", "18 Portfolio Projects", "Hands-on production projects & capstones" },
                new string[] { "qa", "770 Q&A Interview Bank", "Senior 5-YOE interview questions with AI Prompt & Copy buttons" },
                new string[] { "career", "Job & Career Prep", "Mock interview timer, resume checklist & outreach tracker" },
                new string[] { "recap", "Spaced Recap (D+7 / D+30)", "Retention schedule & spaced review tracker" },
                new string[] { "labs", "Enterprise Labs Playground (P1–P12)", "106 incident labs with VS Code-grade xterm.js + ConPTY WSL2 terminal" },
                new string[] { "sandbox", "1-Click DevOps Sandbox Lab (39 Cards)", "All 35 tools + 4 combo stacks with Open Shell & RAM guardrails" },
                new string[] { "docs", "Docs & Visual Field Manuals", "In-app Markdown reader for all 35 deep 10-point SRE field manuals" },
                new string[] { "notes", "Notes, Backups, Health & Git Sync", "Commit & Push, 30-day restore picker, crash logs & ResourceGuard" }
            };
            for (int i = 0; i < tabs.Length; i++)
            {
                string tid = tabs[i][0];
                Add(items, "TAB", "#38BDF8", tabs[i][1], tabs[i][2], 95, delegate { switchTab(tid); });
            }

            // 2) Quick Actions
            Add(items, "ACTION", "#FBBF24", "Start Timed Cert / Interview Exam Simulator", "20-30 Qs under countdown timer, 70% pass bar & auto-SM-2 miss flagging", 94, openExam);
            Add(items, "ACTION", "#38BDF8", "Open Floating SRE Cheat-Sheet Drawer (Ctrl+H)", "CIDR, Linux/systemd, Git, Docker, K8s CKA, OpenShift 4, Terraform & PromQL", 93, openCheatSheet);
            Add(items, "ACTION", "#FBBF24", "Toggle Focus Timer (Start / Pause)", "Start or pause your active study timer block", 92, toggleTimer);
            Add(items, "ACTION", "#34D399", "Refresh Git & Repo Status", "Re-scan git status, commits & Markdown trackers", 90, refreshGit);
            Add(items, "ACTION", "#38BDF8", "Trim Idle RAM Now", "Run ResourceGuard.TrimIdleMemory() to free unused WorkingSet", 88, trimRam);
            Add(items, "ACTION", "#A78BFA", "Copy Weekly Retro & Portfolio Summary (Markdown)", "Generate live Markdown weekly scorecard + LinkedIn/GitHub blurb into clipboard", 87, delegate
            {
                try { Clipboard.SetText(StudyAnalyticsEngine.BuildWeeklyRetroMarkdown(eng)); } catch { }
            });

            // 3) 39 Sandbox Playgrounds
            List<SandboxCardSpec> sandboxes = SandboxCatalog35.BuildAll39();
            for (int i = 0; i < sandboxes.Count; i++)
            {
                SandboxCardSpec sb = sandboxes[i];
                string sbId = sb.Id;
                Add(items, "SANDBOX", "#34D399",
                    sb.Badge + " · " + sb.Title,
                    sb.Category + " · " + sb.Subtitle + " · " + sb.RamEst,
                    82,
                    delegate { openSandbox(sbId); });
            }

            // 4) 106 Playground Labs (P1-P12)
            List<LabPlaygroundUI.PhasePack> packs = LabPlaygroundUI.LoadAllPhases(eng.RepoRoot);
            for (int pi = 0; pi < packs.Count; pi++)
            {
                LabPlaygroundUI.PhasePack pk = packs[pi];
                for (int ci = 0; ci < pk.Challenges.Count; ci++)
                {
                    PgChallenge ch = pk.Challenges[ci];
                    string cid = ch.Id;
                    Add(items, "LAB", "#60A5FA",
                        ch.Code + " · " + ch.Title,
                        pk.ShortLabel + " · " + ch.Topic + " · " + ch.Difficulty + " · " + ch.EstMinutes + "m",
                        80,
                        delegate { openLab(cid); });
                }
            }

            // 5) 35 Skills + Visual Field Manuals
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                string noteRel = null;
                if (eng.Repo != null && eng.Repo.NotePathByTopic != null)
                    eng.Repo.NotePathByTopic.TryGetValue(sk.Slug, out noteRel);
                string capNote = noteRel;
                Add(items, "SKILL", "#A78BFA",
                    sk.Name + " (" + sk.Slug + ")",
                    sk.Category + " · " + sk.WeeksText + (string.IsNullOrEmpty(capNote) ? "" : " · Opens field manual"),
                    74,
                    delegate
                    {
                        if (!string.IsNullOrEmpty(capNote)) openDoc(capNote);
                        else switchTab("skills");
                    });
            }

            // 6) Visual Field Manuals & Docs (direct paths)
            if (eng.Repo != null && eng.Repo.NotePathByTopic != null)
            {
                HashSet<string> seenDocs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, string> kv in eng.Repo.NotePathByTopic)
                {
                    if (string.IsNullOrEmpty(kv.Value) || !seenDocs.Add(kv.Value)) continue;
                    string rel = kv.Value;
                    string file = System.IO.Path.GetFileName(rel);
                    Add(items, "DOC", "#38BDF8",
                        kv.Key.ToUpperInvariant() + " Field Manual · " + file,
                        rel,
                        72,
                        delegate { openDoc(rel); });
                }
            }

            // 7) 770 Q&A Bank Questions
            if (eng.Repo != null && eng.Repo.QaByTopic != null)
            {
                foreach (KeyValuePair<string, List<QaItem>> kv in eng.Repo.QaByTopic)
                {
                    List<QaItem> list = kv.Value;
                    if (list == null) continue;
                    for (int i = 0; i < list.Count; i++)
                    {
                        QaItem q = list[i];
                        string qText = q.Question ?? "";
                        string shortQ = qText.Length > 88 ? (qText.Substring(0, 88) + "...") : qText;
                        string qSearch = qText.Length > 36 ? qText.Substring(0, 36) : qText;
                        Add(items, "QA", "#C084FC",
                            shortQ,
                            q.Topic.ToUpperInvariant() + " · Q#" + (q.Index + 1) + " · Jump to Q&A Bank",
                            40,
                            delegate { searchQa(qSearch); });
                    }
                }
            }

            return items;
        }

        private static void Add(List<PaletteItem> list, string kind, string color, string title, string sub, int prio, Action run)
        {
            list.Add(new PaletteItem
            {
                Kind = kind,
                BadgeColor = color,
                Title = title ?? "",
                Subtitle = sub ?? "",
                SearchKey = ((kind ?? "") + " " + (title ?? "") + " " + (sub ?? "")).ToLowerInvariant(),
                Priority = prio,
                Run = run
            });
        }

        public static List<PaletteItem> Search(List<PaletteItem> all, string query, string kindFilter, int limit)
        {
            string q = (query ?? "").Trim().ToLowerInvariant();
            string[] tokens = q.Length == 0 ? new string[0] : q.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            List<KeyValuePair<int, PaletteItem>> scored = new List<KeyValuePair<int, PaletteItem>>();
            for (int i = 0; i < all.Count; i++)
            {
                PaletteItem it = all[i];
                if (!string.IsNullOrEmpty(kindFilter) && kindFilter != "ALL" && it.Kind != kindFilter) continue;

                if (tokens.Length == 0)
                {
                    if (it.Priority >= 70 || kindFilter != "ALL")
                        scored.Add(new KeyValuePair<int, PaletteItem>(it.Priority, it));
                    continue;
                }

                bool ok = true;
                for (int t = 0; t < tokens.Length; t++)
                {
                    if (!it.SearchKey.Contains(tokens[t])) { ok = false; break; }
                }
                if (!ok) continue;

                int score = it.Priority;
                string tl = it.Title.ToLowerInvariant();
                if (tl == q) score += 200;
                else if (tl.StartsWith(q)) score += 120;
                else if (tl.Contains(q)) score += 70;
                for (int t = 0; t < tokens.Length; t++)
                {
                    if (tl.Contains(tokens[t])) score += 25;
                }
                scored.Add(new KeyValuePair<int, PaletteItem>(score, it));
            }

            scored.Sort(delegate(KeyValuePair<int, PaletteItem> a, KeyValuePair<int, PaletteItem> b)
            {
                int cmp = b.Key.CompareTo(a.Key);
                return cmp != 0 ? cmp : string.Compare(a.Value.Title, b.Value.Title, StringComparison.OrdinalIgnoreCase);
            });

            List<PaletteItem> result = new List<PaletteItem>(Math.Min(limit, scored.Count));
            for (int i = 0; i < scored.Count && i < limit; i++) result.Add(scored[i].Value);
            return result;
        }

        public static void Show(Window owner, List<PaletteItem> index)
        {
            if (_openDlg != null)
            {
                try { _openDlg.Activate(); } catch { }
                return;
            }

            Window dlg = new Window
            {
                Title = "Quick Jump (Ctrl+K)",
                Width = 680,
                Height = 490,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false,
                Owner = owner,
                WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen
            };
            _openDlg = dlg;
            dlg.Closed += delegate { _openDlg = null; };
            dlg.Deactivated += delegate { try { dlg.Close(); } catch { } };

            Border outer = new Border
            {
                Background = Theme.BrushHex("#0B1221"),
                BorderBrush = Theme.Sky,
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 12, 14, 12)
            };
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Search input
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Kind pills
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Results
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer hints

            // Search Input Box
            Grid inpRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            inpRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inpRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBox searchTb = new TextBox
            {
                FontSize = 14,
                Height = 36,
                Padding = new Thickness(10, 6, 10, 6),
                Background = Theme.BrushHex("#04070F"),
                Foreground = Theme.Text,
                CaretBrush = Theme.Sky,
                BorderBrush = Theme.BlueBorder,
                BorderThickness = new Thickness(1),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            inpRow.Children.Add(searchTb);
            TextBlock countTxt = new TextBlock { Text = index.Count + " items", FontSize = 10.5, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 2, 0) };
            Grid.SetColumn(countTxt, 1);
            inpRow.Children.Add(countTxt);
            Grid.SetRow(inpRow, 0);
            g.Children.Add(inpRow);

            // Kind filter pills
            string activeKind = "ALL";
            WrapPanel kindBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
            string[][] kinds = new string[][] {
                new string[] { "ALL", "All" },
                new string[] { "LAB", "Labs (106)" },
                new string[] { "SANDBOX", "Sandboxes (39)" },
                new string[] { "DOC", "Docs (35)" },
                new string[] { "SKILL", "Skills" },
                new string[] { "QA", "Q&A (770)" },
                new string[] { "TAB", "Tabs" }
            };
            List<Button> kindBtns = new List<Button>();

            // Results list
            ListBox lb = new ListBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Center,
                Padding = new Thickness(0)
            };
            ScrollViewer.SetHorizontalScrollBarVisibility(lb, ScrollBarVisibility.Disabled);

            List<PaletteItem> currentMatches = new List<PaletteItem>();

            Action executeSelected = delegate
            {
                int idx = lb.SelectedIndex;
                if (idx < 0 || idx >= currentMatches.Count) return;
                Action act = currentMatches[idx].Run;
                try { dlg.Close(); } catch { }
                if (act != null) act();
            };

            Action refreshList = delegate
            {
                currentMatches = Search(index, searchTb.Text, activeKind, 30);
                lb.Items.Clear();
                for (int i = 0; i < currentMatches.Count; i++)
                {
                    PaletteItem it = currentMatches[i];
                    Border row = new Border
                    {
                        Background = Theme.PanelSoft,
                        BorderBrush = Theme.Border,
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(7),
                        Padding = new Thickness(9, 6, 9, 6),
                        Margin = new Thickness(0, 0, 0, 4),
                        Cursor = Cursors.Hand
                    };
                    Grid rg = new Grid();
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(74) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                    MediaBrush bCol = Theme.BrushHex(it.BadgeColor);
                    Border badge = Theme.Pill(it.Kind, Theme.Card, bCol, bCol, 8.8);
                    badge.HorizontalAlignment = HorizontalAlignment.Left;
                    badge.VerticalAlignment = VerticalAlignment.Center;
                    rg.Children.Add(badge);

                    StackPanel txtCol = new StackPanel { Margin = new Thickness(6, 0, 0, 0) };
                    txtCol.Children.Add(new TextBlock { Text = it.Title, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis });
                    txtCol.Children.Add(new TextBlock { Text = it.Subtitle, FontSize = 10, Foreground = Theme.Muted, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 1, 0, 0) });
                    Grid.SetColumn(txtCol, 1);
                    rg.Children.Add(txtCol);

                    row.Child = rg;
                    ListBoxItem lbi = new ListBoxItem { Content = row, Padding = new Thickness(0), Margin = new Thickness(0), Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
                    lbi.MouseLeftButtonUp += delegate { executeSelected(); };
                    lb.Items.Add(lbi);
                }
                countTxt.Text = currentMatches.Count + " shown / " + index.Count;
                if (lb.Items.Count > 0) lb.SelectedIndex = 0;
            };

            Action refreshKindPills = delegate
            {
                for (int i = 0; i < kindBtns.Count; i++)
                {
                    bool act = (kinds[i][0] == activeKind);
                    kindBtns[i].Background = act ? Theme.BlueBg : Theme.Card;
                    kindBtns[i].BorderBrush = act ? Theme.Sky : Theme.Border;
                    kindBtns[i].Foreground = act ? Theme.Sky : Theme.Muted;
                }
            };

            for (int ki = 0; ki < kinds.Length; ki++)
            {
                string kv = kinds[ki][0];
                Button kb = Theme.ActionButton(kinds[ki][1], Theme.Card, Theme.Border, Theme.Muted, 8, 3, 10);
                kb.Margin = new Thickness(0, 0, 5, 3);
                kb.Click += delegate { activeKind = kv; refreshKindPills(); refreshList(); searchTb.Focus(); };
                kindBtns.Add(kb);
                kindBar.Children.Add(kb);
            }
            refreshKindPills();
            Grid.SetRow(kindBar, 1);
            g.Children.Add(kindBar);

            Grid.SetRow(lb, 2);
            g.Children.Add(lb);

            TextBlock ftr = new TextBlock
            {
                Text = "Type to search (e.g. 'inc-105', 'jenkins', 'raid', 'nvme', 'terraform')  ·  ↑/↓ Navigate  ·  Enter Jump  ·  Esc Close",
                FontSize = 10,
                Foreground = Theme.Subtle,
                Margin = new Thickness(2, 7, 2, 0)
            };
            Grid.SetRow(ftr, 3);
            g.Children.Add(ftr);

            searchTb.TextChanged += delegate { refreshList(); };
            dlg.PreviewKeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) { e.Handled = true; dlg.Close(); }
                else if (e.Key == Key.Down)
                {
                    e.Handled = true;
                    if (lb.Items.Count > 0)
                    {
                        int nxt = (lb.SelectedIndex + 1) % lb.Items.Count;
                        lb.SelectedIndex = nxt;
                        lb.ScrollIntoView(lb.SelectedItem);
                    }
                }
                else if (e.Key == Key.Up)
                {
                    e.Handled = true;
                    if (lb.Items.Count > 0)
                    {
                        int prv = lb.SelectedIndex <= 0 ? (lb.Items.Count - 1) : (lb.SelectedIndex - 1);
                        lb.SelectedIndex = prv;
                        lb.ScrollIntoView(lb.SelectedItem);
                    }
                }
                else if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    executeSelected();
                }
            };

            outer.Child = g;
            dlg.Content = outer;
            dlg.Loaded += delegate { refreshList(); searchTb.Focus(); };
            dlg.Show();
        }
    }
}
