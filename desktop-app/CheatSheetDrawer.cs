using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DevOps2027Tracker
{
    // Floating Dark-Mode SRE Cheat-Sheet Drawer (Ctrl+H) — park beside Labs Playground!
    public static class CheatSheetDrawer
    {
        private static Window _openDlg = null;

        public class CheatSection
        {
            public string Key { get; set; }
            public string Title { get; set; }
            public string[][] Entries { get; set; } // [label, command/table]
        }

        public static List<CheatSection> BuildSections()
        {
            return new List<CheatSection>
            {
                new CheatSection
                {
                    Key = "cidr", Title = "CIDR & Net",
                    Entries = new string[][] {
                        new string[] { "Subnet Mask Quick Table (AWS reserves 5 IPs per subnet!)",
                            "/24 = 256 IPs (251 AWS)  |  /25 = 128 (123)  |  /26 = 64 (59)\n/27 = 32  IPs (27  AWS)  |  /28 = 16  (11)   |  /32 = 1 host\nRFC 1918: 10.0.0.0/8 · 172.16.0.0/12 · 192.168.0.0/16" },
                        new string[] { "5-Layer SRE Network Triage (< 60s)",
                            "ip -br a && ip route show\nss -tulpn\ndig +trace github.com\ncurl -sS -o /dev/null -w 'dns=%{time_namelookup} tcp=%{time_connect} tls=%{time_appconnect} ttfb=%{time_starttransfer} http=%{http_code}\\n' https://github.com\nopenssl s_client -connect github.com:443 -servername github.com -tls1_3 </dev/null" }
                    }
                },
                new CheatSection
                {
                    Key = "linux", Title = "Linux & systemd",
                    Entries = new string[][] {
                        new string[] { "CPU, Memory, I/O & Disk Health",
                            "lscpu | egrep 'Model name|Socket|Core|Thread|NUMA'\nfree -h && vmstat 1 5\niostat -xz 1 3\nlsblk -f && df -hT" },
                        new string[] { "systemd & journalctl Debugging",
                            "systemctl status <svc> --no-pager\njournalctl -u <svc> -n 100 --no-pager\njournalctl -u <svc> -f -p err\nsystemctl daemon-reload && systemctl restart <svc>" },
                        new string[] { "LVM & Loop / RAID Cleanup",
                            "pvs && vgs && lvs\nlosetup -a && sudo losetup -D\ncat /proc/mdstat && sudo mdadm --stop /dev/md127" }
                    }
                },
                new CheatSection
                {
                    Key = "git", Title = "Git Rescue",
                    Entries = new string[][] {
                        new string[] { "Undo & Recovery One-Liners",
                            "git reflog -n 15\ngit reset --soft HEAD~1        # undo commit, keep staged\ngit restore --staged <file>    # unstage file\ngit cherry-pick <sha>\ngit pull --rebase --autostash origin main" },
                        new string[] { "Clean History & Bisect",
                            "git log --oneline --graph --decorate -n 20\ngit rebase -i HEAD~3\ngit bisect start && git bisect bad && git bisect good <sha>" }
                    }
                },
                new CheatSection
                {
                    Key = "docker", Title = "Docker",
                    Entries = new string[][] {
                        new string[] { "Daily Container Ops & Live Stats",
                            "docker ps --format 'table {{.Names}}\\t{{.Status}}\\t{{.Ports}}'\ndocker stats --no-stream\ndocker logs -f --tail 100 <ctr>\ndocker exec -it <ctr> sh" },
                        new string[] { "Compose & Disk Cleanup",
                            "docker compose up -d --build\ndocker compose down -v\ndocker system df && docker image prune -f" }
                    }
                },
                new CheatSection
                {
                    Key = "k8s", Title = "Kubernetes (CKA)",
                    Entries = new string[][] {
                        new string[] { "Fast Imperative YAML Generators (CKA Speed!)",
                            "export do='--dry-run=client -o yaml'\nkubectl run pod1 --image=nginx:1.27-alpine $do > pod.yaml\nkubectl create deploy web --image=nginx:1.27-alpine --replicas=3 $do > dep.yaml\nkubectl expose deploy web --port=80 --target-port=80 $do > svc.yaml" },
                        new string[] { "Troubleshooting, Rollouts & Node Maintenance",
                            "kubectl get pods -A -o wide\nkubectl describe pod <p> -n <ns>\nkubectl logs <p> -c <ctr> --previous\nkubectl rollout status deploy/web && kubectl rollout undo deploy/web\nkubectl drain <node> --ignore-daemonsets --delete-emptydir-data" },
                        new string[] { "etcd Snapshot & Restore",
                            "ETCDCTL_API=3 etcdctl snapshot save /tmp/etcd.db --endpoints=https://127.0.0.1:2379 --cacert=... --cert=... --key=...\nETCDCTL_API=3 etcdctl snapshot status /tmp/etcd.db -w table" }
                    }
                },
                new CheatSection
                {
                    Key = "ocp", Title = "OpenShift 4",
                    Entries = new string[][] {
                        new string[] { "oc Daily Commands & Cluster Health",
                            "oc whoami && oc project\noc get co && oc get mcp && oc get nodes\noc new-project demo\noc expose svc/web && oc get route\noc adm must-gather" }
                    }
                },
                new CheatSection
                {
                    Key = "iac", Title = "Terraform & Ansible",
                    Entries = new string[][] {
                        new string[] { "Terraform Safe Workflow",
                            "terraform fmt -check -recursive && terraform validate\nterraform plan -out=tfplan\nterraform apply tfplan\nterraform state list && terraform state show <addr>" },
                        new string[] { "Ansible Safe Dry-Run & Limit",
                            "ansible-inventory --graph\nansible all -m ping\nansible-playbook site.yml --check --diff --limit web" }
                    }
                },
                new CheatSection
                {
                    Key = "obs", Title = "PromQL & LogQL",
                    Entries = new string[][] {
                        new string[] { "Golden Signals (PromQL)",
                            "# Request rate (RPS)\nsum(rate(http_requests_total[5m])) by (service)\n# 5xx Error Ratio\nsum(rate(http_requests_total{status=~\"5..\"}[5m])) / sum(rate(http_requests_total[5m]))\n# p99 Latency\nhistogram_quantile(0.99, sum(rate(http_request_duration_seconds_bucket[5m])) by (le))" },
                        new string[] { "Loki LogQL Filters",
                            "{app=\"checkout\", env=\"prod\"} |= \"timeout\" != \"healthcheck\" | json | status >= 500\nsum by (pod) (count_over_time({app=\"checkout\"} |= \"ERROR\" [5m]))" }
                    }
                }
            };
        }

        public static void Show(Window owner)
        {
            if (_openDlg != null)
            {
                try { _openDlg.Activate(); } catch { }
                return;
            }

            List<CheatSection> sections = BuildSections();
            string activeKey = sections[0].Key;

            Window dlg = new Window
            {
                Title = "SRE Quick Cheat-Sheet Drawer (Ctrl+H)",
                Width = 700,
                Height = 560,
                MinWidth = 520,
                MinHeight = 400,
                Background = Theme.Bg,
                Foreground = Theme.Text,
                FontFamily = Theme.Font,
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            _openDlg = dlg;
            dlg.Closed += delegate { _openDlg = null; };
            dlg.PreviewKeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) { e.Handled = true; dlg.Close(); } };

            Grid root = new Grid { Margin = new Thickness(14, 12, 14, 12) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            WrapPanel tabBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            ScrollViewer bodyScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel body = new StackPanel();
            bodyScroll.Content = body;
            List<Button> tabBtns = new List<Button>();

            Action renderBody = delegate
            {
                body.Children.Clear();
                CheatSection sec = sections[0];
                for (int i = 0; i < sections.Count; i++)
                {
                    bool act = (sections[i].Key == activeKey);
                    if (act) sec = sections[i];
                    tabBtns[i].Background = act ? Theme.BlueBg : Theme.Card;
                    tabBtns[i].BorderBrush = act ? Theme.Sky : Theme.Border;
                    tabBtns[i].Foreground = act ? Theme.Sky : Theme.Muted;
                }
                for (int i = 0; i < sec.Entries.Length; i++)
                {
                    string lbl = sec.Entries[i][0];
                    string code = sec.Entries[i][1];
                    Border card = Theme.SectionCard(new Thickness(12, 9, 12, 9), new Thickness(0, 0, 0, 9), Theme.BorderStrong);
                    StackPanel sp = new StackPanel();
                    Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                    hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    hdr.Children.Add(new TextBlock { Text = lbl, FontSize = 11.2, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center });
                    Button cp = LabPlaygroundUI.MakeCopyButton(code, "Copy");
                    Grid.SetColumn(cp, 1); hdr.Children.Add(cp);
                    sp.Children.Add(hdr);

                    Border codeBox = new Border { Background = Theme.BrushHex("#04070F"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(9, 7, 9, 7) };
                    codeBox.Child = LabPlaygroundUI.MakeSelectableText(code, Theme.GreenText, 11, "Consolas", false);
                    sp.Children.Add(codeBox);
                    card.Child = sp;
                    body.Children.Add(card);
                }
            };

            for (int i = 0; i < sections.Count; i++)
            {
                string k = sections[i].Key;
                Button tb = Theme.ActionButton(sections[i].Title, Theme.Card, Theme.Border, Theme.Muted, 9, 4, 10.5);
                tb.Margin = new Thickness(0, 0, 5, 4);
                tb.Click += delegate { activeKey = k; renderBody(); };
                tabBtns.Add(tb);
                tabBar.Children.Add(tb);
            }

            Grid.SetRow(tabBar, 0); root.Children.Add(tabBar);
            Grid.SetRow(bodyScroll, 1); root.Children.Add(bodyScroll);
            dlg.Content = root;
            renderBody();
            dlg.Show();
        }
    }
}
