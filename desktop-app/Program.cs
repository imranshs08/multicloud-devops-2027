using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;
using MediaColor = System.Windows.Media.Color;
using MediaBrush = System.Windows.Media.Brush;
using MediaSolidBrush = System.Windows.Media.SolidColorBrush;
using MediaFontFamily = System.Windows.Media.FontFamily;
using MediaPoint = System.Windows.Point;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class DailyTask
    {
        public string Id { get; set; }
        public string Slot { get; set; }
        public string Text { get; set; }
        public bool Done { get; set; }
    }

    public class DailyLog
    {
        public List<DailyTask> Tasks { get; set; }
        public string Note { get; set; }
        public bool LabDone { get; set; }
        public bool RevDone { get; set; }
        public bool EnglishDone { get; set; }

        public DailyLog()
        {
            Tasks = new List<DailyTask>();
            Note = "";
        }
    }

    public class DayExtras
    {
        public string LabSlot { get; set; }
        public string LabTitle { get; set; }
        public string LabTask { get; set; }
        public string LabUrl { get; set; }
        public string RevSlot { get; set; }
        public string RevTitle { get; set; }
        public string RevTask { get; set; }
        public string RevUrl { get; set; }
        public string RevQuizUrl { get; set; }
        public string EngPrompt { get; set; }
    }

    public class ProgressState
    {
        public Dictionary<string, bool> Weeks { get; set; }
        public Dictionary<string, bool> Topics { get; set; }
        public Dictionary<string, bool> Projects { get; set; }
        public Dictionary<string, bool> WatchedVideos { get; set; }
        public Dictionary<string, bool> MasteredQAs { get; set; }
        public Dictionary<string, bool> RecapDone { get; set; }
        public Dictionary<string, bool> LabsDone { get; set; }
        public Dictionary<string, DailyLog> DailyLogs { get; set; }
        public double WidgetLeft { get; set; }
        public double WidgetTop { get; set; }
        public bool WidgetTopmost { get; set; }
        public double DocFontSize { get; set; }
        public double UiScale { get; set; }
        public bool SlotReminders { get; set; }

        public ProgressState()
        {
            Weeks = new Dictionary<string, bool>();
            Topics = new Dictionary<string, bool>();
            Projects = new Dictionary<string, bool>();
            WatchedVideos = new Dictionary<string, bool>();
            MasteredQAs = new Dictionary<string, bool>();
            RecapDone = new Dictionary<string, bool>();
            LabsDone = new Dictionary<string, bool>();
            DailyLogs = new Dictionary<string, DailyLog>();
            WidgetLeft = -1;
            WidgetTop = -1;
            WidgetTopmost = false;
            DocFontSize = 13.5;
            UiScale = 1.20;
            SlotReminders = true;
        }
    }

    public class QaItem
    {
        public string Key { get; set; }
        public string Topic { get; set; }
        public int Index { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class VideoItem
    {
        public string Topic { get; set; }
        public int Index { get; set; }
        public string Label { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
    }

    public class SkillDef
    {
        public string Slug { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string WeeksText { get; set; }
        public string[] WeekIds { get; set; }
    }

    public class WeekDef
    {
        public string Id { get; set; }
        public string Phase { get; set; }
        public string Dates { get; set; }
        public string StartIso { get; set; }
        public string EndIso { get; set; }
        public string Title { get; set; }
        public string Gate { get; set; }
    }

    public class ProjectDef
    {
        public string Id { get; set; }
        public string Group { get; set; }
        public string Title { get; set; }
        public string Week { get; set; }
    }

    public class NoteEntry
    {
        public string Week { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Target { get; set; }
        public bool IsUrl { get; set; }
    }

    public class RepoTopicStatus
    {
        public string Status { get; set; }
        public string Label { get; set; }
    }

    public class RepoData
    {
        public Dictionary<string, RepoTopicStatus> TopicStatuses { get; set; }
        public Dictionary<string, List<VideoItem>> VideosByTopic { get; set; }
        public Dictionary<string, List<QaItem>> QaByTopic { get; set; }
        public List<NoteEntry> Notes { get; set; }
        public int SyllabusDone { get; set; }
        public int SyllabusTotal { get; set; }
        public string LastCommit { get; set; }
        public int DirtyCount { get; set; }
        public string GitSummary { get; set; }

        public RepoData()
        {
            TopicStatuses = new Dictionary<string, RepoTopicStatus>();
            VideosByTopic = new Dictionary<string, List<VideoItem>>();
            QaByTopic = new Dictionary<string, List<QaItem>>();
            Notes = new List<NoteEntry>();
            LastCommit = "Unavailable";
            GitSummary = "";
        }
    }

    public static class Theme
    {
        public static MediaBrush Bg = BrushHex("#070B14");
        public static MediaBrush Panel = BrushHex("#11192A");
        public static MediaBrush PanelSoft = BrushHex("#0D1526");
        public static MediaBrush Card = BrushHex("#152035");
        public static MediaBrush Border = BrushHex("#2A3950");
        public static MediaBrush Text = BrushHex("#E2E8F0");
        public static MediaBrush Muted = BrushHex("#94A3B8");
        public static MediaBrush Sky = BrushHex("#38BDF8");
        public static MediaBrush Indigo = BrushHex("#818CF8");
        public static MediaBrush Green = BrushHex("#34D399");
        public static MediaBrush GreenBg = BrushHex("#113A30");
        public static MediaBrush GreenBorder = BrushHex("#2FB989");
        public static MediaBrush BlueBg = BrushHex("#0E324D");
        public static MediaBrush BlueBorder = BrushHex("#38BDF8");
        public static MediaBrush BlueText = BrushHex("#BAE6FD");
        public static MediaBrush GreenText = BrushHex("#A7F3D0");
        public static MediaBrush Warn = BrushHex("#FBBF24");
        public static MediaBrush Danger = BrushHex("#F87171");
        public static MediaFontFamily Font = new MediaFontFamily("Segoe UI");

        public static MediaBrush BrushHex(string hex)
        {
            MediaColor c = (MediaColor)System.Windows.Media.ColorConverter.ConvertFromString(hex);
            MediaSolidBrush b = new MediaSolidBrush(c);
            b.Freeze();
            return b;
        }

        public static MediaBrush BrushArgb(byte a, byte r, byte g, byte b)
        {
            MediaSolidBrush br = new MediaSolidBrush(MediaColor.FromArgb(a, r, g, b));
            br.Freeze();
            return br;
        }

        public static System.Windows.Media.LinearGradientBrush AccentGradient()
        {
            System.Windows.Media.LinearGradientBrush g = new System.Windows.Media.LinearGradientBrush();
            g.StartPoint = new MediaPoint(0, 0);
            g.EndPoint = new MediaPoint(1, 0);
            g.GradientStops.Add(new GradientStop((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString("#38BDF8"), 0));
            g.GradientStops.Add(new GradientStop((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString("#818CF8"), 0.55));
            g.GradientStops.Add(new GradientStop((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString("#34D399"), 1));
            g.Freeze();
            return g;
        }

        public static bool ConfirmToggle(string itemLabel, bool markDone)
        {
            string action = markDone ? "mark as COMPLETED" : "REMOVE completion from";
            string msg = "Are you sure you want to " + action + ":\n\n" + itemLabel + "?";
            return MessageBox.Show(msg, markDone ? "Confirm Completion" : "Confirm Uncheck",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public static bool ConfirmDelete(string itemLabel)
        {
            string msg = "Are you sure you want to DELETE this task?\n\n" + itemLabel;
            return MessageBox.Show(msg, "Confirm Delete",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
        }

        public static Border ProgressBar(double pct, MediaBrush fill, double height)
        {
            if (pct < 0) pct = 0;
            if (pct > 100) pct = 100;
            Grid g = new Grid();
            g.Height = height;
            Border track = new Border();
            track.Background = BrushArgb(48, 148, 163, 184);
            track.CornerRadius = new CornerRadius(height / 2);
            g.Children.Add(track);

            if (pct > 0)
            {
                Grid inner = new Grid();
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pct, GridUnitType.Star) });
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0, 100 - pct), GridUnitType.Star) });
                Border bar = new Border();
                bar.Background = fill;
                bar.CornerRadius = new CornerRadius(height / 2);
                Grid.SetColumn(bar, 0);
                inner.Children.Add(bar);
                g.Children.Add(inner);
            }

            Border wrap = new Border();
            wrap.Child = g;
            return wrap;
        }

        public static Button ActionButton(string label, MediaBrush bg, MediaBrush border, MediaBrush fg, double padH, double padV, double fontSize)
        {
            Button btn = new Button();
            btn.Content = label;
            btn.Foreground = fg;
            btn.Background = bg;
            btn.BorderBrush = border;
            btn.BorderThickness = new Thickness(1);
            btn.FontFamily = Font;
            btn.FontSize = fontSize;
            btn.FontWeight = FontWeights.SemiBold;
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Thickness(padH, padV, padH, padV);

            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(System.Windows.Controls.Border));
            bd.Name = "bd";
            bd.SetValue(System.Windows.Controls.Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            bd.SetValue(System.Windows.Controls.Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            bd.SetValue(System.Windows.Controls.Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            bd.SetValue(System.Windows.Controls.Border.CornerRadiusProperty, new CornerRadius(8));
            bd.SetValue(System.Windows.Controls.Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger hover = new Trigger();
            hover.Property = Button.IsMouseOverProperty;
            hover.Value = true;
            hover.Setters.Add(new Setter(System.Windows.Controls.Border.OpacityProperty, 0.88, "bd"));
            tpl.Triggers.Add(hover);

            btn.Template = tpl;
            return btn;
        }
    }

    public static class Catalog
    {
        public static readonly string WebBase = "https://imranshs08.github.io/multicloud-devops-2027/";

        public static readonly List<SkillDef> Skills = BuildSkills();
        public static readonly List<WeekDef> Weeks = BuildWeeks();
        public static readonly List<ProjectDef> Projects = BuildProjects();

        private static string[] Expand(string range)
        {
            List<string> list = new List<string>();
            string[] parts = range.Split(',');
            for (int p = 0; p < parts.Length; p++)
            {
                string part = parts[p].Trim();
                if (part.Contains("–") || part.Contains("-"))
                {
                    string[] ab = part.Split(new char[] { '–', '-' });
                    if (ab.Length == 2)
                    {
                        int a = int.Parse(ab[0].Trim().Substring(1));
                        int b = int.Parse(ab[1].Trim().Substring(1));
                        for (int i = a; i <= b; i++) list.Add("W" + i.ToString("00"));
                    }
                }
                else if (part.StartsWith("W"))
                {
                    list.Add(part);
                }
            }
            return list.ToArray();
        }

        private static SkillDef S(string slug, string name, string cat, string wks)
        {
            SkillDef s = new SkillDef();
            s.Slug = slug; s.Name = name; s.Category = cat; s.WeeksText = wks; s.WeekIds = Expand(wks);
            return s;
        }

        private static List<SkillDef> BuildSkills()
        {
            return new List<SkillDef> {
                S("aws","AWS (30+ Services)","Cloud","W16–W19, W21–W22"),
                S("azure","Microsoft Azure","Cloud","W04–W08, W22"),
                S("hardware","Hardware & RAID","Foundations","W01"),
                S("networking","Networking & CIDR","Foundations","W01"),
                S("linux","Linux (70+ Cmds)","Foundations","W02–W03, W23"),
                S("nginx","Nginx Reverse Proxy","Foundations","W23"),
                S("bash","Bash Scripting","Foundations","W03, W23"),
                S("db-ops","DB Ops (RDS/PG)","Foundations","W20"),
                S("git","Git","SCM & CI/CD","W03"),
                S("github","GitHub","SCM & CI/CD","W03"),
                S("gitlab","GitLab CI/CD","SCM & CI/CD","W24"),
                S("maven","Apache Maven","SCM & CI/CD","W24"),
                S("jenkins","Jenkins","SCM & CI/CD","W27"),
                S("github-actions","GitHub Actions + OIDC","SCM & CI/CD","W28"),
                S("argocd","Argo CD (GitOps)","SCM & CI/CD","W33"),
                S("terraform","Terraform","IaC & Python","W25–W26"),
                S("ansible","Ansible","IaC & Python","W29"),
                S("python","Python & Boto3","IaC & Python","W34–W35"),
                S("flask","Flask REST APIs","IaC & Python","W35"),
                S("docker","Docker","Containers & K8s","W09, W28"),
                S("trivy","Trivy + SBOM/cosign","Containers & K8s","W27–W28"),
                S("sonarqube","SonarQube (SAST)","Containers & K8s","W30"),
                S("vault","Vault & ESO Secrets","Containers & K8s","W30–W31"),
                S("kubernetes","Kubernetes (CKA)","Containers & K8s","W10–W15, W22"),
                S("openshift","Red Hat OpenShift","Containers & K8s","W44–W48"),
                S("helm","Helm & Kustomize","Containers & K8s","W32"),
                S("prometheus","Prometheus","Obs & GenAI","W36"),
                S("grafana","Grafana & Loki","Obs & GenAI","W37"),
                S("opentelemetry","OpenTelemetry","Obs & GenAI","W38"),
                S("jaeger","Jaeger / Tempo","Obs & GenAI","W38"),
                S("rag","LLMs & RAG","Obs & GenAI","W39–W40"),
                S("huggingface","Hugging Face","Obs & GenAI","W39"),
                S("claude","Claude AI","Obs & GenAI","W40"),
                S("gemini","Google Gemini","Obs & GenAI","W40"),
                S("streamlit","Streamlit","Obs & GenAI","W40")
            };
        }

        private static WeekDef W(string id, string phase, string startIso, string endIso, string title, string gate)
        {
            DateTime s = DateTime.Parse(startIso);
            DateTime e = DateTime.Parse(endIso);
            WeekDef w = new WeekDef();
            w.Id = id; w.Phase = phase; w.StartIso = startIso; w.EndIso = endIso;
            w.Dates = s.ToString("MMM dd, yyyy") + " – " + e.ToString("MMM dd, yyyy");
            w.Title = title; w.Gate = gate;
            return w;
        }

        private static List<WeekDef> BuildWeeks()
        {
            return new List<WeekDef> {
                W("W01","P1","2026-12-28","2027-01-03","Hardware & Deep Networking / CIDR Mastery","Paper CIDR Split Drill"),
                W("W02","P1","2027-01-04","2027-01-10","Linux Core, FHS, systemd, Boot & Storage/LVM","Custom systemd + LVM Lab"),
                W("W03","P1","2027-01-11","2027-01-17","Linux Debug (lsof/inodes/strace), Bash & Git/GitHub","Health Script + Git Rebase"),
                W("W04","P2","2027-01-18","2027-01-24","Azure M01–M08: MG/Sub/RG, Entra ID, RBAC, MFA & KV","Project AZ-4"),
                W("W05","P2","2027-01-25","2027-01-31","Azure M09–M16: VMs, Storage, Disks, DNS, VMSS & AppSvc","Projects AZ-1 & AZ-2"),
                W("W06","P2","2027-02-01","2027-02-07","Azure M17–M23: VNet, Peering, NSG/ASG, NAT, FW & AppGW","Project AZ-3"),
                W("W07","P2","2027-02-08","2027-02-14","Azure M24–M30: Traffic Mgr, CDN, MySQL, Monitor/KQL","AZ-104 Mock #1 (≥78%)"),
                W("W08","P2","2027-02-15","2027-02-21","AZ-104 Timed Mocks, Weak-Spot Review & Exam Day!","🎯 AZ-104 Exam (Feb 21)"),
                W("W09","P3","2027-02-22","2027-02-28","Docker Deep Dive: Multi-Stage, Non-Root & Compose","Distroless <50MB Image"),
                W("W10","P3","2027-03-01","2027-03-07","Kubernetes Core 1/2: etcd, Pods, Deploy/STS/DS & Probes","Core K8s Manifests Cold"),
                W("W11","P3","2027-03-08","2027-03-14","Kubernetes Core 2/2: Services, Ingress, RBAC & NetPol","Multi-Tier K8s App"),
                W("W12","P4","2027-03-15","2027-03-21","CKA 1/4: kubeadm Init/Upgrade, etcd Backup/Restore","etcd Restore <6 Min"),
                W("W13","P4","2027-03-22","2027-03-28","CKA 2/4: Workloads, Scheduling, Affinity, QoS & Storage","Affinity + PVC Lab"),
                W("W14","P4","2027-03-29","2027-04-04","CKA 3/4: Gateway API, NetworkPolicy & crictl Debug","Break-Fix Node Lab"),
                W("W15","P4","2027-04-05","2027-04-11","CKA 4/4: Lightning Labs, Mocks, killer.sh & Exam!","🎯 CKA Exam (Apr 11!)"),
                W("W16","P5","2027-04-12","2027-04-18","AWS M01–M11: IAM/IMDSv2, EC2, S3, CLI, AMI/EBS/EFS","Project AWS-1"),
                W("W17","P5","2027-04-19","2027-04-25","AWS M12–M13: VPC, Subnets, Peering, TGW, NAT & NACL","Project AWS-2"),
                W("W18","P5","2027-04-26","2027-05-02","AWS M14–M18: ALB/NLB, ASG, Route 53, SNS & SQS","Project AWS-3"),
                W("W19","P5","2027-05-03","2027-05-09","AWS M19–M25: Lambda, CloudWatch, CloudTrail & CF","Project AWS-4"),
                W("W20","P5","2027-05-10","2027-05-16","DB Ops for SREs: RDS Multi-AZ, Proxy & Migrations","Restore Drill + Plan"),
                W("W21","P5","2027-05-17","2027-05-23","AWS M26–M32: WAF, KMS, SCPs, ECS/EKS & Matrix","🎯 AWS SAA (May 23?)"),
                W("W22","P6","2027-05-24","2027-05-30","Pre-June Cert Buffer: AZ-104 + CKA + AWS Lock-In!","All 3 Certs < June 1"),
                W("W23","P7","2027-05-31","2027-06-06","Nginx Reverse Proxy, Deep Linux/Bash Polish & Mock #1","Nginx 504/Rate-Limit"),
                W("W24","P7","2027-06-07","2027-06-13","GitLab CI/CD (12 Mods) & Apache Maven (6 Mods)","Multi-Stage .gitlab-ci"),
                W("W25","P8","2027-06-21","2027-06-27","Terraform 1/2: Core, State, Remote Lock & Import","Remote Backend + Drift"),
                W("W26","P8","2027-06-28","2027-07-04","Terraform 2/2: Reusable Modules, for_each & checkov","AWS-8 & AZ-8"),
                W("W27","P8","2027-07-05","2027-07-11","Jenkins Declarative + Shared Libs & Trivy/SBOM/cosign","Signed Distroless CI"),
                W("W28","P8","2027-07-12","2027-07-18","GitHub Actions, Reusable Workflows & Keyless OIDC","AWS-5/6 & AZ-5/6"),
                W("W29","P8","2027-07-19","2027-07-25","Ansible Mastery: Roles, Jinja2, Vault & Dyn Inv","changed=0 Playbook"),
                W("W30","P9","2027-08-02","2027-08-08","DevSecOps Gates: SonarQube, Gitleaks & Vault KV v2","PR Quality Gate"),
                W("W31","P9","2027-08-09","2027-08-15","HashiCorp Vault Dynamic Secrets, K8s Auth & ESO","Dynamic Creds + ESO"),
                W("W32","P9","2027-08-16","2027-08-22","Helm Charts & Kustomize Overlays (Dev/Stage/Prod)","Chart + Overlays"),
                W("W33","P9","2027-08-23","2027-08-29","Argo CD GitOps, App-of-Apps, Rollouts & EKS/AKS","AWS-7 & AZ-7"),
                W("W34","P10","2027-08-30","2027-09-05","Python 1/2: Core, OOP, argparse, subprocess & requests","Typed CLI Tool"),
                W("W35","P10","2027-09-06","2027-09-12","Python 2/2: Boto3 Paginators, Azure SDK, Flask & pytest","Orphan Cleaner"),
                W("W36","P10","2027-09-13","2027-09-19","Prometheus, PromQL Histograms & Alertmanager","SLO Burn-Rate Alerts"),
                W("W37","P10","2027-09-20","2027-09-26","Grafana Dashboards-as-Code, Loki + Fluent Bit & LogQL","Central Log Stack"),
                W("W38","P10","2027-09-27","2027-10-03","OpenTelemetry Collector, Jaeger/Tempo, SRE & FinOps","3-Pillar Trace"),
                W("W39","P11","2027-10-11","2027-10-17","GenAI, LLMs, Prompting, Embeddings, Vector DBs & RAG","RAG Ingest Pipeline"),
                W("W40","P11","2027-10-18","2027-10-24","AI Security, MCP, Claude/Gemini & Streamlit CAP-1","CAP-1 + Warm DMs"),
                W("W41","P11","2027-10-25","2027-10-31","4 Full Recorded 60-Min Tech Mocks & 6 STAR Stories","Mocks 4/4 + Apps"),
                W("W42","P11","2027-11-01","2027-11-07","System Design (3 Whiteboards), Mesh/eBPF & Freeze","Final GitHub Audit"),
                W("W43","P11","2027-11-08","2027-11-14","15-Min Blank-File Drills, Peer Mock & Negotiation","Zero-AI Drills OK"),
                W("W44","P12","2027-11-22","2027-11-28","OpenShift 1/5: Arch, RHCOS, CRI-O, OLM & oc CLI","Sandbox / CRC Ready"),
                W("W45","P12","2027-11-29","2027-12-05","OpenShift 2/5: OAuth/IdP, RBAC, SCCs & Routes","Non-Root Route"),
                W("W46","P12","2027-12-06","2027-12-12","OpenShift 3/5: BuildConfigs/S2I, Tekton & OCP GitOps","Tekton → Argo CD"),
                W("W47","P12","2027-12-13","2027-12-19","OpenShift 4/5: ODF Storage, MachineSets & must-gather","EX280 Storage Lab"),
                W("W48","P12","2027-12-20","2027-12-26","OpenShift 5/5: OCP-1 Capstone, 2 EX280 Mocks & Grad!","🏆 OCP-1 · EX280?")
            };
        }

        private static ProjectDef P(string id, string grp, string title, string wk)
        {
            return new ProjectDef { Id = id, Group = grp, Title = title, Week = wk };
        }

        private static List<ProjectDef> BuildProjects()
        {
            return new List<ProjectDef> {
                P("AWS-1","AWS","Static Site (S3 + CloudFront + Route 53)","W16"),
                P("AWS-2","AWS","Secure Multi-AZ VPC + NAT + NACL/SG","W17"),
                P("AWS-3","AWS","EC2 + ALB + Auto Scaling Group","W18"),
                P("AWS-4","AWS","3-Tier Multi-AZ App + RDS","W19"),
                P("AWS-5","AWS","Infra Provisioning w/ Jenkins","W28"),
                P("AWS-6","AWS","Python Docker CI/CD + SBOM/cosign","W28"),
                P("AWS-7","AWS","EKS + Terraform + Argo CD GitOps","W33"),
                P("AWS-8","AWS","Reusable Terraform Modules","W26"),
                P("AZ-1","Azure","VMs + AvSet + Advisor","W05"),
                P("AZ-2","Azure","HA VMSS + Load Balancer","W05"),
                P("AZ-3","Azure","Secure VNet + Global Peering + NSG","W06"),
                P("AZ-4","Azure","Entra IAM, RBAC, MFA & Key Vault","W04"),
                P("AZ-5","Azure","Python Docker CI/CD + SBOM/cosign","W28"),
                P("AZ-6","Azure","Infra w/ Jenkins + GitHub Actions","W28"),
                P("AZ-7","Azure","AKS + Terraform + Argo CD GitOps","W33"),
                P("AZ-8","Azure","Reusable Terraform Modules","W26"),
                P("CAP-1","AI","GenAI / RAG SRE Runbook Chatbot (Streamlit)","W40"),
                P("OCP-1","OpenShift","Enterprise 3-Tier OpenShift App (SCC + GitOps)","W48")
            };
        }
    }

    public class TrackerEngine
    {
        public string RepoRoot { get; private set; }
        public string StatePath { get; private set; }
        public string BackupDir { get; private set; }
        public ProgressState State { get; private set; }
        public RepoData Repo { get; private set; }
        public event Action Changed;

        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();

        public TrackerEngine()
        {
            RepoRoot = FindRepoRoot();
            string appDir = IOPath.Combine(RepoRoot, "desktop-app");
            if (!Directory.Exists(appDir)) Directory.CreateDirectory(appDir);
            StatePath = IOPath.Combine(appDir, "progress.json");
            BackupDir = IOPath.Combine(appDir, "backups");
            State = LoadState();
            Repo = new RepoData();
            RefreshRepo(false);
        }

        private static string FindRepoRoot()
        {
            string cur = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(cur); i++)
            {
                if (File.Exists(IOPath.Combine(cur, "data", "week-notes.js")) &&
                    File.Exists(IOPath.Combine(cur, "01-Roadmap", "syllabus-tracker.md")))
                {
                    return cur;
                }
                DirectoryInfo parent = Directory.GetParent(cur);
                cur = parent != null ? parent.FullName : null;
            }
            string fallback = @"c:\Users\Imran_PC\Downloads\multicloud-devops-2027\multicloud-devops-2027";
            return Directory.Exists(fallback) ? fallback : AppDomain.CurrentDomain.BaseDirectory;
        }

        private ProgressState TryDeserializeState(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string txt = File.ReadAllText(path, Encoding.UTF8);
                ProgressState st = _json.Deserialize<ProgressState>(txt);
                if (st == null) return null;
                if (st.Weeks == null) st.Weeks = new Dictionary<string, bool>();
                if (st.Topics == null) st.Topics = new Dictionary<string, bool>();
                if (st.Projects == null) st.Projects = new Dictionary<string, bool>();
                if (st.WatchedVideos == null) st.WatchedVideos = new Dictionary<string, bool>();
                if (st.MasteredQAs == null) st.MasteredQAs = new Dictionary<string, bool>();
                if (st.RecapDone == null) st.RecapDone = new Dictionary<string, bool>();
                if (st.LabsDone == null) st.LabsDone = new Dictionary<string, bool>();
                if (st.DailyLogs == null) st.DailyLogs = new Dictionary<string, DailyLog>();
                return st;
            }
            catch { return null; }
        }

        private ProgressState LoadState()
        {
            ProgressState st = TryDeserializeState(StatePath);
            if (st != null) return st;

            // Crash-recovery fallback: load newest valid rolling backup
            try
            {
                if (Directory.Exists(BackupDir))
                {
                    string[] baks = Directory.GetFiles(BackupDir, "progress-*.json");
                    Array.Sort(baks, StringComparer.OrdinalIgnoreCase);
                    for (int i = baks.Length - 1; i >= 0; i--)
                    {
                        ProgressState rec = TryDeserializeState(baks[i]);
                        if (rec != null)
                        {
                            try { File.Copy(baks[i], StatePath, true); } catch { }
                            return rec;
                        }
                    }
                }
            }
            catch { }
            return new ProgressState();
        }

        private readonly object _saveLock = new object();

        private void WriteStateAtomic(string raw)
        {
            lock (_saveLock)
            {
                string dir = IOPath.GetDirectoryName(StatePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string tmp = StatePath + ".tmp";

                // 1) Atomic write: write & flush temp file, then replace progress.json
                using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes(raw);
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Flush(true);
                }
                if (File.Exists(StatePath))
                {
                    try { File.Replace(tmp, StatePath, null); }
                    catch
                    {
                        File.Copy(tmp, StatePath, true);
                        try { File.Delete(tmp); } catch { }
                    }
                }
                else
                {
                    File.Move(tmp, StatePath);
                }

                // 2) Rolling daily backup (keeps last 30 days in desktop-app/backups/)
                try
                {
                    if (!Directory.Exists(BackupDir)) Directory.CreateDirectory(BackupDir);
                    string todayBak = IOPath.Combine(BackupDir, "progress-" + DateTime.Today.ToString("yyyy-MM-dd") + ".json");
                    File.Copy(StatePath, todayBak, true);

                    string[] all = Directory.GetFiles(BackupDir, "progress-*.json");
                    DateTime cutoff = DateTime.Today.AddDays(-30);
                    for (int i = 0; i < all.Length; i++)
                    {
                        string name = IOPath.GetFileNameWithoutExtension(all[i]);
                        if (name.Length == 19 && name.StartsWith("progress-"))
                        {
                            DateTime dt;
                            if (DateTime.TryParseExact(name.Substring(9), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt))
                            {
                                if (dt < cutoff) { try { File.Delete(all[i]); } catch { } }
                            }
                        }
                    }
                }
                catch { }
            }
        }

        public int BackupCount()
        {
            try
            {
                if (!Directory.Exists(BackupDir)) return 0;
                return Directory.GetFiles(BackupDir, "progress-*.json").Length;
            }
            catch { return 0; }
        }

        public void SaveState()
        {
            try
            {
                string raw = _json.Serialize(State);
                WriteStateAtomic(raw);
            }
            catch { }
            if (Changed != null) Changed();
        }

        public void RefreshRepo(bool raiseEvent)
        {
            RepoData rd = new RepoData();

            // 1. Parse data/week-notes.js
            try
            {
                string wnPath = IOPath.Combine(RepoRoot, "data", "week-notes.js");
                if (File.Exists(wnPath))
                {
                    string txt = File.ReadAllText(wnPath, Encoding.UTF8);

                    // Parse TOPIC_STATUS
                    Match mSt = Regex.Match(txt, @"window\.TOPIC_STATUS\s*=\s*(\{[\s\S]*?\})\s*;");
                    if (mSt.Success)
                    {
                        MatchCollection entries = Regex.Matches(mSt.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*\\{([^}]*)\\}");
                        foreach (Match e in entries)
                        {
                            string slug = e.Groups[1].Value;
                            string body = e.Groups[2].Value;
                            string status = Regex.Match(body, "status\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                            string label = Regex.Match(body, "label\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                            rd.TopicStatuses[slug] = new RepoTopicStatus { Status = status, Label = label };
                        }
                    }

                    // Parse WEEK_NOTES
                    Match mWn = Regex.Match(txt, @"window\.WEEK_NOTES\s*=\s*(\{[\s\S]*?\})\s*;");
                    if (mWn.Success)
                    {
                        MatchCollection wkBlocks = Regex.Matches(mWn.Groups[1].Value, "\"(W\\d+)\"\\s*:\\s*\\[([\\s\\S]*?)\\]");
                        foreach (Match wb in wkBlocks)
                        {
                            string wk = wb.Groups[1].Value;
                            MatchCollection objs = Regex.Matches(wb.Groups[2].Value, "\\{([^{}]*)\\}");
                            foreach (Match ob in objs)
                            {
                                string body = ob.Groups[1].Value;
                                string type = Regex.Match(body, "type\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                string title = Regex.Match(body, "title\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                string file = Regex.Match(body, "file\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                string url = Regex.Match(body, "url\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                if (!string.IsNullOrEmpty(title))
                                {
                                    NoteEntry ne = new NoteEntry();
                                    ne.Week = wk;
                                    ne.Type = type;
                                    ne.Title = title;
                                    ne.IsUrl = !string.IsNullOrEmpty(url);
                                    ne.Target = ne.IsUrl ? url : file;
                                    rd.Notes.Add(ne);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // 1b. Parse data/yt-resources.js (live video catalog across all 35 topics)
            try
            {
                string ytPath = IOPath.Combine(RepoRoot, "data", "yt-resources.js");
                if (File.Exists(ytPath))
                {
                    string ytTxt = File.ReadAllText(ytPath, Encoding.UTF8);
                    Match mYt = Regex.Match(ytTxt, @"window\.YT_PICKS\s*=\s*(\{[\s\S]*?\});\s*window\.YT_GUIDE");
                    if (mYt.Success)
                    {
                        _json.MaxJsonLength = 8 * 1024 * 1024;
                        Dictionary<string, object> dict = _json.Deserialize<Dictionary<string, object>>(mYt.Groups[1].Value);
                        if (dict != null)
                        {
                            foreach (KeyValuePair<string, object> kv in dict)
                            {
                                System.Collections.ArrayList arr = kv.Value as System.Collections.ArrayList;
                                if (arr == null) continue;
                                List<VideoItem> list = new List<VideoItem>();
                                for (int i = 0; i < arr.Count; i++)
                                {
                                    System.Collections.ArrayList row = arr[i] as System.Collections.ArrayList;
                                    if (row == null || row.Count < 3) continue;
                                    list.Add(new VideoItem
                                    {
                                        Topic = kv.Key,
                                        Index = i + 1,
                                        Label = Convert.ToString(row[0]),
                                        Title = Convert.ToString(row[1]),
                                        Url = Convert.ToString(row[2])
                                    });
                                }
                                rd.VideosByTopic[kv.Key] = list;
                            }
                        }
                    }
                }
            }
            catch { }

            // Auto-seed the 9 completed Hardware & RAID videos on first run
            if (State.WatchedVideos.Count == 0 && rd.VideosByTopic.ContainsKey("hardware"))
            {
                List<VideoItem> hw = rd.VideosByTopic["hardware"];
                for (int i = 0; i < Math.Min(9, hw.Count); i++)
                {
                    State.WatchedVideos[hw[i].Url] = true;
                }
                try
                {
                    WriteStateAtomic(_json.Serialize(State));
                }
                catch { }
            }

            // 1c. Parse all 4 data/q-*.js files (770 Senior 5-YOE Interview Q&As)
            try
            {
                string[] qFiles = new string[] {
                    "q-cloud-foundations.js", "q-cicd-iac.js", "q-containers-sec.js", "q-obs-ai.js"
                };
                _json.MaxJsonLength = 8 * 1024 * 1024;
                for (int f = 0; f < qFiles.Length; f++)
                {
                    string qp = IOPath.Combine(RepoRoot, "data", qFiles[f]);
                    if (!File.Exists(qp)) continue;
                    string qt = File.ReadAllText(qp, Encoding.UTF8);
                    Match mObj = Regex.Match(qt, @"Object\.assign\s*\(\s*window\.INTERVIEW_BANK\s*,\s*(\{[\s\S]*\})\s*\)\s*;");
                    if (!mObj.Success) continue;
                    Dictionary<string, object> dict = _json.Deserialize<Dictionary<string, object>>(mObj.Groups[1].Value);
                    if (dict == null) continue;
                    foreach (KeyValuePair<string, object> kv in dict)
                    {
                        System.Collections.ArrayList arr = kv.Value as System.Collections.ArrayList;
                        if (arr == null) continue;
                        List<QaItem> list = new List<QaItem>();
                        for (int i = 0; i < arr.Count; i++)
                        {
                            System.Collections.ArrayList pair = arr[i] as System.Collections.ArrayList;
                            if (pair == null || pair.Count < 2) continue;
                            list.Add(new QaItem
                            {
                                Key = kv.Key + "_" + i,
                                Topic = kv.Key,
                                Index = i,
                                Question = Convert.ToString(pair[0]),
                                Answer = Convert.ToString(pair[1])
                            });
                        }
                        rd.QaByTopic[kv.Key] = list;
                    }
                }
            }
            catch { }

            // 2. Count syllabus-tracker.md checkboxes
            try
            {
                string stPath = IOPath.Combine(RepoRoot, "01-Roadmap", "syllabus-tracker.md");
                if (File.Exists(stPath))
                {
                    string txt = File.ReadAllText(stPath, Encoding.UTF8);
                    rd.SyllabusDone = Regex.Matches(txt, @"\[[xX]\]").Count;
                    int open = Regex.Matches(txt, @"\[ \]").Count;
                    rd.SyllabusTotal = rd.SyllabusDone + open;
                }
            }
            catch { }

            // 3. Git info (best-effort, fast)
            try
            {
                string logOut = RunGit("log -1 --format=\"%h · %ar · %s\"");
                if (!string.IsNullOrWhiteSpace(logOut)) rd.LastCommit = logOut.Trim();
                string stOut = RunGit("status --porcelain");
                if (stOut != null)
                {
                    string[] lines = stOut.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    rd.DirtyCount = lines.Length;
                    rd.GitSummary = lines.Length == 0 ? "Clean working tree" : (lines.Length + " local file change(s)");
                }
            }
            catch { }

            Repo = rd;
            if (raiseEvent && Changed != null) Changed();
        }

        public string RunGit(string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "git";
            psi.Arguments = args;
            psi.WorkingDirectory = RepoRoot;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;
            using (Process p = Process.Start(psi))
            {
                string outStr = p.StandardOutput.ReadToEnd();
                string errStr = p.StandardError.ReadToEnd();
                p.WaitForExit(15000);
                return string.IsNullOrWhiteSpace(outStr) ? errStr : outStr;
            }
        }

        public string SyncMarkdownTrackersFromProgress()
        {
            int rowsUpdated = 0;
            int filesUpdated = 0;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string[] roots = new string[] {
                "02-Foundations", "03-AWS", "04-Azure",
                "05-DevOps-Tools", "06-GenAI-AIOps", "11-OpenShift"
            };

            // 1) Flip "⬜ Pending" -> "✅ Done" inside Markdown tracker tables for any watched YouTube URL
            for (int r = 0; r < roots.Length; r++)
            {
                string dir = IOPath.Combine(RepoRoot, roots[r]);
                if (!Directory.Exists(dir)) continue;
                string[] mdFiles;
                try { mdFiles = Directory.GetFiles(dir, "*.md", SearchOption.AllDirectories); }
                catch { continue; }

                for (int f = 0; f < mdFiles.Length; f++)
                {
                    string path = mdFiles[f];
                    string orig;
                    try { orig = File.ReadAllText(path, Encoding.UTF8); }
                    catch { continue; }
                    if (orig.IndexOf("youtube.com", StringComparison.OrdinalIgnoreCase) < 0) continue;

                    string[] lines = orig.Replace("\r\n", "\n").Split('\n');
                    int fileRows = 0;
                    int doneRows = 0;
                    int totalRows = 0;

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string ln = lines[i];
                        if (!ln.TrimStart().StartsWith("|")) continue;
                        Match mu = Regex.Match(ln, @"https://(?:www\.)?youtube\.com/(?:watch\?v=[A-Za-z0-9_-]+|playlist\?list=[A-Za-z0-9_-]+)");
                        if (!mu.Success) continue;

                        string url = mu.Value;
                        bool isDoneRow = (ln.IndexOf("✅ Done", StringComparison.Ordinal) >= 0);
                        bool isPendRow = (ln.IndexOf("⬜ Pending", StringComparison.Ordinal) >= 0);
                        if (!isDoneRow && !isPendRow) continue;

                        totalRows++;
                        bool watched = false;
                        if (State.WatchedVideos != null) State.WatchedVideos.TryGetValue(url, out watched);

                        if (isPendRow && watched)
                        {
                            string updated = ln.Replace("⬜ Pending", "✅ Done");
                            // Replace trailing date placeholder "— |" with today's date
                            updated = Regex.Replace(updated, @"\|\s*—\s*\|\s*$", "| " + today + " |");
                            lines[i] = updated;
                            fileRows++;
                            rowsUpdated++;
                            doneRows++;
                        }
                        else if (isDoneRow)
                        {
                            doneRows++;
                        }
                    }

                    if (fileRows > 0)
                    {
                        for (int i = 0; i < lines.Length; i++)
                        {
                            if (Regex.IsMatch(lines[i], @"Resource Tracker\s*\(\d+\s*/\s*\d+\s*Completed"))
                            {
                                string badge = (doneRows >= totalRows && totalRows > 0) ? " ✅" : "";
                                lines[i] = Regex.Replace(lines[i], @"Resource Tracker\s*\(\d+\s*/\s*\d+\s*Completed[^)]*\)",
                                    "Resource Tracker (" + doneRows + " / " + totalRows + " Completed" + badge + ")");
                            }
                        }
                        string eol = orig.Contains("\r\n") ? "\r\n" : "\n";
                        File.WriteAllText(path, string.Join(eol, lines), new UTF8Encoding(false));
                        filesUpdated++;
                    }
                }
            }

            // 2) Sync window.TOPIC_STATUS in data/week-notes.js from WatchedVideos + explicit Topics
            bool wnChanged = SyncWeekNotesTopicStatus();

            if (rowsUpdated == 0 && !wnChanged)
                return "Trackers already in sync with progress.json (0 changes).";
            return "Auto-synced " + rowsUpdated + " video row(s) across " + filesUpdated + " Markdown file(s)" + (wnChanged ? " + data/week-notes.js." : ".");
        }

        private bool SyncWeekNotesTopicStatus()
        {
            string wnPath = IOPath.Combine(RepoRoot, @"data\week-notes.js");
            if (!File.Exists(wnPath)) return false;
            string orig = File.ReadAllText(wnPath, Encoding.UTF8);
            Match mBlock = Regex.Match(orig, @"window\.TOPIC_STATUS\s*=\s*\{([\s\S]*?)\};");
            if (!mBlock.Success) return false;

            Dictionary<string, string[]> map = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            MatchCollection entries = Regex.Matches(mBlock.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*\\{\\s*status\\s*:\\s*\"([^\"]+)\"(?:\\s*,\\s*label\\s*:\\s*\"([^\"]+)\")?\\s*\\}");
            foreach (Match e in entries)
            {
                map[e.Groups[1].Value] = new string[] { e.Groups[2].Value, e.Groups[3].Value };
            }

            bool dirty = false;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                bool expDone = false;
                bool hasExp = State.Topics != null && State.Topics.TryGetValue(sk.Slug, out expDone);

                int total = 0, watched = 0;
                if (Repo.VideosByTopic.ContainsKey(sk.Slug))
                {
                    List<VideoItem> vids = Repo.VideosByTopic[sk.Slug];
                    total = vids.Count;
                    for (int v = 0; v < vids.Count; v++)
                    {
                        if (IsVideoWatched(vids[v])) watched++;
                    }
                }

                string newStatus = null;
                string newLabel = "";
                if (total > 0 && watched >= total) { newStatus = "done"; newLabel = watched + "/" + total; }
                else if (hasExp && expDone) { newStatus = "done"; newLabel = total > 0 ? (watched + "/" + total) : "Done"; }
                else if (watched > 0) { newStatus = "in-progress"; newLabel = watched + "/" + total; }

                if (newStatus != null)
                {
                    string[] cur;
                    if (!map.TryGetValue(sk.Slug, out cur) || cur[0] != newStatus || (cur[1] ?? "") != newLabel)
                    {
                        map[sk.Slug] = new string[] { newStatus, newLabel };
                        dirty = true;
                    }
                }
            }

            if (!dirty) return false;
            string eol = orig.Contains("\r\n") ? "\r\n" : "\n";
            List<string> keys = map.Keys.OrderBy(k => k).ToList();
            StringBuilder body = new StringBuilder();
            body.Append("window.TOPIC_STATUS = {").Append(eol);
            for (int i = 0; i < keys.Count; i++)
            {
                string k = keys[i];
                string st = map[k][0];
                string lbl = map[k][1];
                string comma = (i < keys.Count - 1) ? "," : "";
                if (!string.IsNullOrEmpty(lbl))
                    body.Append("  \"").Append(k).Append("\": { status: \"").Append(st).Append("\", label: \"").Append(lbl).Append("\" }").Append(comma).Append(eol);
                else
                    body.Append("  \"").Append(k).Append("\": { status: \"").Append(st).Append("\" }").Append(comma).Append(eol);
            }
            body.Append("};");
            string updated = orig.Substring(0, mBlock.Index) + body.ToString() + orig.Substring(mBlock.Index + mBlock.Length);
            File.WriteAllText(wnPath, updated, new UTF8Encoding(false));
            return true;
        }

        public string SyncStudyNotesToGit()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendLine(SyncMarkdownTrackersFromProgress());
            }
            catch (Exception ex)
            {
                sb.AppendLine("Tracker auto-sync skipped: " + ex.Message);
            }
            string[] allow = new string[] {
                "desktop-app/progress.json",
                "data/week-notes.js",
                "01-Roadmap", "02-Foundations", "03-AWS", "04-Azure",
                "05-DevOps-Tools", "06-GenAI-AIOps", "07-Projects-Portfolio",
                "08-Certifications", "09-Interview-Prep", "10-Career-and-SoftSkills", "11-OpenShift"
            };
            for (int i = 0; i < allow.Length; i++)
            {
                string full = IOPath.Combine(RepoRoot, allow[i].Replace('/', IOPath.DirectorySeparatorChar));
                if (File.Exists(full) || Directory.Exists(full))
                {
                    RunGit("add -- \"" + allow[i] + "\"");
                }
            }
            string staged = RunGit("diff --cached --name-only").Trim();
            if (string.IsNullOrEmpty(staged))
            {
                return "No new study-note or progress changes to commit.";
            }
            string msg = "docs(sync): desktop tracker update (" + DateTime.Now.ToString("yyyy-MM-dd") + ")";
            sb.AppendLine(RunGit("-c user.name=\"Imran Ahmad\" -c user.email=\"imranshs08@gmail.com\" commit -m \"" + msg + "\"").Trim());
            sb.AppendLine(RunGit("push origin main").Trim());
            RefreshRepo(true);
            return sb.ToString();
        }

        public string GetSkillState(SkillDef sk, out string label)
        {
            bool explicitVal;
            bool hasExplicit = State.Topics.TryGetValue(sk.Slug, out explicitVal);
            RepoTopicStatus repoSt;
            bool hasRepo = Repo.TopicStatuses.TryGetValue(sk.Slug, out repoSt);

            if (hasExplicit && !explicitVal)
            {
                if (hasRepo && repoSt.Status == "in-progress")
                {
                    label = string.IsNullOrEmpty(repoSt.Label) ? "Active" : repoSt.Label;
                    return "in-progress";
                }
                label = "";
                return "pending";
            }

            bool allWksDone = sk.WeekIds.Length > 0;
            for (int i = 0; i < sk.WeekIds.Length; i++)
            {
                bool wd;
                if (!State.Weeks.TryGetValue(sk.WeekIds[i], out wd) || !wd) { allWksDone = false; break; }
            }

            if ((hasExplicit && explicitVal) || allWksDone || (hasRepo && repoSt.Status == "done"))
            {
                label = "Done";
                return "done";
            }
            if (hasRepo && repoSt.Status == "in-progress")
            {
                label = string.IsNullOrEmpty(repoSt.Label) ? "Active" : repoSt.Label;
                return "in-progress";
            }
            label = "";
            return "pending";
        }

        public void ToggleSkill(SkillDef sk)
        {
            string lbl;
            string cur = GetSkillState(sk, out lbl);
            State.Topics[sk.Slug] = (cur != "done");
            SaveState();
        }

        public int DoneSkills()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                string l;
                if (GetSkillState(Catalog.Skills[i], out l) == "done") c++;
            }
            return c;
        }

        public int InProgressSkills()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                string l;
                if (GetSkillState(Catalog.Skills[i], out l) == "in-progress") c++;
            }
            return c;
        }

        public int DoneWeeks()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                bool d;
                if (State.Weeks.TryGetValue(Catalog.Weeks[i].Id, out d) && d) c++;
            }
            return c;
        }

        public int DoneProjects()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Projects.Count; i++)
            {
                bool d;
                if (State.Projects.TryGetValue(Catalog.Projects[i].Id, out d) && d) c++;
            }
            return c;
        }

        public static string TodayKey()
        {
            return DateTime.Today.ToString("yyyy-MM-dd");
        }

        public DailyLog EnsureLogForDate(DateTime date)
        {
            string key = date.ToString("yyyy-MM-dd");
            DailyLog log;
            if (State.DailyLogs.TryGetValue(key, out log) && log != null)
            {
                if (log.Tasks == null) log.Tasks = new List<DailyTask>();
                if (log.Note == null) log.Note = "";
                return log;
            }
            if (date.Date == DateTime.Today)
            {
                log = BuildDefaultTodayLog();
                CarryForwardTasksFromPreviousDays(date, log);
                State.DailyLogs[key] = log;
                try { WriteStateAtomic(_json.Serialize(State)); } catch { }
                return log;
            }
            log = new DailyLog();
            State.DailyLogs[key] = log;
            return log;
        }

        public DailyLog EnsureTodayLog()
        {
            return EnsureLogForDate(DateTime.Today);
        }

        public DayExtras GetDayExtras(WeekDef wk, int dayIdx)
        {
            DayExtras ex = new DayExtras();
            bool isSat = (dayIdx == 5);
            bool isSun = (dayIdx == 6);
            ex.LabSlot = isSat ? "20:00–22:30 (2.5h Sprint)" : (isSun ? "09:00–10:00 (Mock / Drill)" : "09:00–09:45 (45m Lab)");
            ex.RevSlot = isSun ? "08:00–09:00 (D+7 / D+30)" : (isSat ? "22:30–23:00 (Kill-Switch)" : "09:45–10:00 (15m D+1)");
            ex.RevUrl = "app:recap";
            ex.RevQuizUrl = "app:qa";

            if (wk.Id == "W01")
            {
                bool hwOk = IsTopicUnlocked("hardware");
                bool netOk = IsTopicUnlocked("networking");
                ex.LabUrl = "app:labs";
                ex.RevQuizUrl = "app:qa:" + ((dayIdx <= 1 || !netOk) ? "hardware" : "networking");
                if (dayIdx == 0)
                {
                    if (hwOk)
                    {
                        ex.LabTitle = "W01 Lab 1.1 · Hardware Inspection";
                        ex.LabTask = "Run lscpu, free -h, vmstat 1 5, lsblk & numactl inside WSL2 Ubuntu.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Hardware & RAID Lab";
                        ex.LabTask = "Start or complete Hardware & RAID videos first to unlock Labs 1.1–1.3 & 1.6.";
                    }
                    ex.RevTitle = "D+1 Recall · CPU & ECC";
                    ex.RevTask = "Answer aloud: vCPU vs physical core, Optimize CPUs & SECDED ECC RAM.";
                    ex.EngPrompt = "Explain in English (60s): 'Why does 1 vCPU on AWS x86 differ from Graviton ARM?'";
                }
                else if (dayIdx == 1)
                {
                    if (hwOk)
                    {
                        ex.LabTitle = "W01 Lab 1.2 · fio IOPS vs Throughput";
                        ex.LabTask = "Run 4KB random read vs 1MB sequential read in /tmp/lab-w01 & compare latency.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Storage IOPS Lab";
                        ex.LabTask = "Start or complete Hardware & RAID videos first to unlock Lab 1.2.";
                    }
                    ex.RevTitle = "D+1 Recall · Swap, NUMA & GPT";
                    ex.RevTask = "Explain OOMKilled (exit 137), NUMA remote access & UEFI/GPT vs BIOS/MBR.";
                    ex.EngPrompt = "Explain in English (60s): 'How does Linux handle memory pressure before killing a process?'";
                }
                else if (dayIdx == 2)
                {
                    if (hwOk && netOk)
                    {
                        ex.LabTitle = "W01 Lab 1.3 & 1.5 · RAID + Net/TLS Trace";
                        ex.LabTask = "Run safe loop-file RAID check (or read /proc/mdstat) + ip, ss -tulpn, dig, curl timings & TLS 1.3 check.";
                    }
                    else if (hwOk)
                    {
                        ex.LabTitle = "W01 Lab 1.3 · Safe Loop-File RAID 1 (mdadm)";
                        ex.LabTask = "Hardware & RAID lab only (Networking Lab 1.5 unlocks once you start/complete Networking & CIDR).";
                    }
                    else if (netOk)
                    {
                        ex.LabTitle = "W01 Lab 1.5 · Net & TLS 1.3 Trace";
                        ex.LabTask = "Networking lab only (Hardware RAID Lab 1.3 unlocks once you start/complete Hardware & RAID).";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Hardware / Networking Labs";
                        ex.LabTask = "Start or complete Hardware & RAID or Networking & CIDR to unlock today's labs.";
                    }
                    ex.RevTitle = netOk ? "D+1 Recall · IOPS, RAID & OSI" : "D+1 Recall · IOPS & RAID";
                    ex.RevTask = netOk ? "Explain IOPS vs MB/s, RAID 0/1/5/10 write penalty & OSI L2 vs L3 vs L4 vs L7 (3 Q&As cold!)." : "Explain IOPS vs MB/s & RAID 0/1/5/10 write penalty (3 Hardware Q&As cold!).";
                    ex.EngPrompt = "Explain in English (60s): 'Why can a DB choke on latency when disk MB/s throughput looks fine?'";
                }
                else if (dayIdx == 3)
                {
                    if (netOk)
                    {
                        ex.LabTitle = "W01 Lab 1.4 · Python CIDR Verifier";
                        ex.LabTask = "Run ipcalc + Python ipaddress script to split 10.10.0.0/16 w/ AWS/Azure -5 reserved IPs.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Networking & CIDR Lab 1.4";
                        ex.LabTask = "Unlocks once you start/complete Networking & CIDR (meanwhile practice Hardware Labs 1.1–1.3).";
                    }
                    ex.RevTitle = "D+1 Recall · Subnetting & TCP/UDP";
                    ex.RevTask = "Calculate usable IPs in /24, /26, /28 cold + explain TCP 3-way handshake vs UDP.";
                    ex.EngPrompt = "Explain in English (60s): 'Walk through what happens during curl https://api.example.com.'";
                }
                else if (dayIdx == 4)
                {
                    if (netOk)
                    {
                        ex.LabTitle = "W01 Lab · DNS, DHCP & NAT Trace";
                        ex.LabTask = "Run dig +trace, inspect default gateway/routes (ip route) & test HTTP status codes with curl -v.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Networking Lab 1.5 (DNS/NAT)";
                        ex.LabTask = "Unlocks once you start/complete Networking & CIDR (zero unfinished-topic labs shown).";
                    }
                    ex.RevTitle = "D+1 Recall · NAT, VLAN, DNS & NTP";
                    ex.RevTask = "Explain SNAT/DNAT/PAT, DHCP DORA, A vs CNAME vs ALIAS records & DNS TTL traps.";
                    ex.EngPrompt = "Explain in English (60s): 'What is the difference between SNAT, DNAT, and PAT in cloud VPCs?'";
                }
                else if (dayIdx == 5)
                {
                    if (netOk)
                    {
                        ex.LabTitle = "W01 Build Sprint & Lab 1.6 Cleanup";
                        ex.LabTask = "Design 2-AZ VPC CIDR on paper (0 overlap), run openssl TLS 1.3 check, then run W01 cleanup!";
                    }
                    else if (hwOk)
                    {
                        ex.LabTitle = "W01 Lab 1.6 · Hardware & RAID Cleanup";
                        ex.LabTask = "Clean up /tmp/lab-w01 fio & RAID loop files (Networking VPC CIDR sprint unlocks with Networking).";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · W01 Build & Cleanup";
                        ex.LabTask = "Start/complete Hardware & RAID or Networking & CIDR to unlock W01 labs.";
                    }
                    ex.RevTitle = "Saturday Audit · 502/503/504 & mTLS";
                    ex.RevTask = "Confirm /tmp/lab-w01 is removed + answer HTTP 502 vs 503 vs 504 & mTLS aloud.";
                    ex.EngPrompt = "Explain in English (60s): 'How do you troubleshoot a sudden HTTP 504 Gateway Timeout?'";
                }
                else
                {
                    if (netOk)
                    {
                        ex.LabTitle = "W01 Exit Drill · Paper CIDR Split Cold";
                        ex.LabTask = "Zero AI: split 10.10.0.0/16 into 2 pub /24, 2 app /22, 2 DB /24 + verify usable counts.";
                    }
                    else
                    {
                        ex.LabTitle = "W01 Drill · Hardware & RAID Check Cold";
                        ex.LabTask = "Zero AI: explain RAID 0/1/5/10, IOPS vs throughput & ECC/NUMA (CIDR drill unlocks w/ Networking).";
                    }
                    ex.RevTitle = "Sunday D+7 Spiral + 22-Q&A Bank";
                    ex.RevTask = "30m Technical Q&A (unlocked topics only) + 30m cold trace + update W01 Scorecard!";
                    ex.EngPrompt = "Give a 90s English weekly summary: what clicked in W01 & what feels weakest.";
                }
                return ex;
            }

            if (wk.Id == "W02" || wk.Id == "W03")
            {
                ex.LabUrl = "app:labs";
            }
            else
            {
                ex.LabUrl = Catalog.WebBase + "detail.html?week=" + wk.Id + "#checks";
            }

            ex.LabTitle = wk.Id + " Hands-On Lab (" + (isSat ? "Build Sprint" : (isSun ? "Mock / Break-Fix" : "Daily CLI")) + ")";
            ex.LabTask = isSat ? ("Complete " + wk.Gate + " & tear down any cloud resources ($0 bill!).")
                : (isSun ? ("30m blank-file drill from Recap Plan + verify " + wk.Gate + ".")
                : ("Type every command from today's " + wk.Id + " module (no copy-paste!) & commit notes."));
            ex.RevTitle = isSun ? "Sunday D+7 & D+30 Spiral Recap" : (isSat ? "Nightly $0 Teardown & Sanity Check" : "D+1 Daily Active Recall");
            ex.RevTask = isSun ? "Open Spaced Recap Plan: 30m Q&A (4 wks ago) + 30m blank-file drill + Scorecard."
                : (isSat ? "Verify zero idle cloud resources + review top 3 gotchas from this week."
                : "Close notes and explain 3 concepts from yesterday aloud without peeking.");
            ex.EngPrompt = "Explain today's main " + wk.Id + " concept aloud in English (60s, clear & simple structure).";
            return ex;
        }

        public int EnglishStreak()
        {
            int streak = 0;
            DateTime d = DateTime.Today;
            for (int i = 0; i < 365; i++)
            {
                string k = d.ToString("yyyy-MM-dd");
                DailyLog log;
                if (State.DailyLogs.TryGetValue(k, out log) && log != null && log.EnglishDone)
                {
                    streak++;
                    d = d.AddDays(-1);
                }
                else
                {
                    if (i == 0) { d = d.AddDays(-1); continue; }
                    break;
                }
            }
            return streak;
        }

        private DailyLog BuildDefaultTodayLog()
        {
            DailyLog log = new DailyLog();
            WeekDef wk = CurrentWeek();
            DayOfWeek dow = DateTime.Today.DayOfWeek;
            if (dow == DayOfWeek.Saturday)
            {
                log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–10:00", Text = "Morning Build Sprint: " + wk.Title });
                log.Tasks.Add(new DailyTask { Id = "t2", Slot = "20:00–22:30", Text = "Evening Hands-On Lab & Git Push (" + wk.Gate + ")" });
                log.Tasks.Add(new DailyTask { Id = "t3", Slot = "22:30–23:00", Text = "Cloud $0 Kill-Switch & Local Lab Cleanup" });
            }
            else if (dow == DayOfWeek.Sunday)
            {
                log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–09:00", Text = "D+7 / D+30 Spaced Recap (30m Q&A + 30m Blank-File Drill)" });
                log.Tasks.Add(new DailyTask { Id = "t2", Slot = "09:00–10:00", Text = "Break-Fix / Timed Mock Drill (" + wk.Id + ")" });
                log.Tasks.Add(new DailyTask { Id = "t3", Slot = "20:00–22:15", Text = "Weak-Spot Review & 22-Q&A Interview Snap Check" });
                log.Tasks.Add(new DailyTask { Id = "t4", Slot = "22:15–23:00", Text = "Weekly Scorecard, Update Tracker & Set Monday Goal" });
            }
            else
            {
                if (wk.Id == "W01" && InProgressSkills() > 0)
                {
                    log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–08:20", Text = "Finish Hardware & RAID last 2 videos (IOPS 13:07 + RAID 4:19)" });
                    log.Tasks.Add(new DailyTask { Id = "t2", Slot = "08:20–09:00", Text = "Start Networking & CIDR videos (Messer N10-009 zero-overlap)" });
                }
                else
                {
                    log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–09:00", Text = "Watch today's scoped video module (" + wk.Id + ": " + wk.Title + ")" });
                }
                log.Tasks.Add(new DailyTask { Id = "t3", Slot = "09:00–09:45", Text = "Hands-on lab — type every command & run cleanup" });
                log.Tasks.Add(new DailyTask { Id = "t4", Slot = "09:45–10:00", Text = "D+1 Active Recall (close notes, answer 3 Q&As aloud) & log notes" });
            }
            return log;
        }

        private void CarryForwardTasksFromPreviousDays(DateTime today, DailyLog todayLog)
        {
            if (State.DailyLogs == null || todayLog == null) return;
            if (todayLog.Tasks == null) todayLog.Tasks = new List<DailyTask>();
            HashSet<string> existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < todayLog.Tasks.Count; i++)
            {
                string norm = Regex.Replace(todayLog.Tasks[i].Text ?? "", @"^\[Carried[^\]]*\]\s*", "").Trim();
                existing.Add(norm);
            }

            // Look back up to 7 days for unfinished tasks — nothing is skipped!
            for (int back = 1; back <= 7; back++)
            {
                DateTime prev = today.AddDays(-back);
                string pk = prev.ToString("yyyy-MM-dd");
                DailyLog pLog;
                if (!State.DailyLogs.TryGetValue(pk, out pLog) || pLog == null || pLog.Tasks == null) continue;
                int added = 0;
                for (int i = 0; i < pLog.Tasks.Count; i++)
                {
                    DailyTask pt = pLog.Tasks[i];
                    if (pt.Done || string.IsNullOrWhiteSpace(pt.Text)) continue;
                    string clean = Regex.Replace(pt.Text, @"^\[Carried[^\]]*\]\s*", "").Trim();
                    if (existing.Contains(clean)) continue;
                    existing.Add(clean);
                    todayLog.Tasks.Insert(added++, new DailyTask
                    {
                        Id = "cf_" + pk + "_" + pt.Id,
                        Slot = "Carry-Over",
                        Text = "[Carried " + prev.ToString("MM/dd") + "] " + clean,
                        Done = false
                    });
                }
                if (added > 0) break; // Pull unfinished tasks from most recent incomplete day (avoids snowballing duplicates)
            }
        }

        public List<VideoItem> GetCarryOverVideos(WeekDef wk, int dayIdx)
        {
            List<VideoItem> carried = new List<VideoItem>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string dummy;

            // Include unwatched videos from earlier days of the current week
            for (int d = 0; d < dayIdx; d++)
            {
                List<VideoItem> earlier = GetVideosForDay(wk, d, out dummy);
                for (int i = 0; i < earlier.Count; i++)
                {
                    VideoItem v = earlier[i];
                    if (!IsVideoWatched(v) && seen.Add(v.Url)) carried.Add(v);
                }
            }

            // Include unwatched videos from any earlier weeks (only for topics already scheduled before wk)
            int wkIdx = Catalog.Weeks.FindIndex(w => w.Id == wk.Id);
            for (int w = 0; w < wkIdx; w++)
            {
                WeekDef pw = Catalog.Weeks[w];
                for (int d = 0; d < 7; d++)
                {
                    List<VideoItem> earlier = GetVideosForDay(pw, d, out dummy);
                    for (int i = 0; i < earlier.Count; i++)
                    {
                        VideoItem v = earlier[i];
                        if (!IsVideoWatched(v) && seen.Add(v.Url)) carried.Add(v);
                    }
                }
            }
            return carried;
        }

        public List<string> GetYesterdayOpenPillars(out string yestLabel)
        {
            List<string> open = new List<string>();
            DateTime y = DateTime.Today.AddDays(-1);
            yestLabel = y.ToString("ddd MMM dd");
            DailyLog yLog;
            if (State.DailyLogs == null || !State.DailyLogs.TryGetValue(y.ToString("yyyy-MM-dd"), out yLog) || yLog == null)
                return open;
            if (!yLog.LabDone) open.Add("Hands-On Lab");
            if (!yLog.RevDone) open.Add("Revision / Recall");
            if (!yLog.EnglishDone) open.Add("English & Speaking");
            return open;
        }

        public List<VideoItem> GetVideosForDay(WeekDef wk, int dayIdx, out string dayFocus)
        {
            List<VideoItem> outList = new List<VideoItem>();
            string[] names = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            string dName = (dayIdx >= 0 && dayIdx < 7) ? names[dayIdx] : "Today";

            // Exact curated day-by-day plan for W01 (Hardware & Networking)
            if (wk.Id == "W01")
            {
                List<VideoItem> hw = Repo.VideosByTopic.ContainsKey("hardware") ? Repo.VideosByTopic["hardware"] : new List<VideoItem>();
                List<VideoItem> net = Repo.VideosByTopic.ContainsKey("networking") ? Repo.VideosByTopic["networking"] : new List<VideoItem>();
                if (dayIdx == 0) { dayFocus = "Hardware #1–#5 · A+ 220-1201, Hyper-Threading, vCPU, Cache & ECC"; AddRange(outList, hw, 1, 5); return outList; }
                if (dayIdx == 1) { dayFocus = "Hardware #6–#9 · Swap/OOM, NUMA, UEFI/GPT & NVMe vs SATA vs HDD"; AddRange(outList, hw, 6, 9); return outList; }
                if (dayIdx == 2) { dayFocus = "Finish Hardware (17m 26s) + Start Networking (OSI, Devices, Ports)"; AddRange(outList, hw, 10, 11); AddRange(outList, net, 3, 5); return outList; }
                if (dayIdx == 3) { dayFocus = "Subnetting & TCP/UDP Deep Dive + Python CIDR Verifier Lab"; AddRange(outList, net, 6, 7); return outList; }
                if (dayIdx == 4) { dayFocus = "Core Cloud Services: NAT, VLANs, DHCP, DNS & Time Sync"; AddRange(outList, net, 8, 13); return outList; }
                if (dayIdx == 5) { dayFocus = "HTTP/1/2/3, 502/504, TLS 1.3, mTLS, CLI Tools + Full W01 Cleanup"; AddRange(outList, net, 14, 18); return outList; }
                dayFocus = "Optional Visual Subnetting Recap + D+7 Recall + Paper CIDR Drill";
                AddRange(outList, net, 1, 2);
                return outList;
            }

            // Automatic distribution across Mon–Sun for W02–W48
            List<VideoItem> pool = new List<VideoItem>();
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (sk.WeekIds.Contains(wk.Id) && Repo.VideosByTopic.ContainsKey(sk.Slug))
                {
                    pool.AddRange(Repo.VideosByTopic[sk.Slug]);
                }
            }
            if (pool.Count == 0)
            {
                dayFocus = dName + " · Execution, Mock & Lab Review (" + wk.Title + ")";
                return outList;
            }
            for (int i = 0; i < pool.Count; i++)
            {
                if (i % 7 == dayIdx) outList.Add(pool[i]);
            }
            dayFocus = dName + " · " + wk.Id + " Scheduled Queue (" + outList.Count + " of " + pool.Count + " links)";
            return outList;
        }

        private static void AddRange(List<VideoItem> dst, List<VideoItem> src, int from1Based, int to1Based)
        {
            for (int i = from1Based - 1; i <= to1Based - 1; i++)
            {
                if (i >= 0 && i < src.Count) dst.Add(src[i]);
            }
        }

        public static int TodayDayIndex(WeekDef wk)
        {
            DateTime start = DateTime.Parse(wk.StartIso);
            int idx = (int)(DateTime.Today - start).TotalDays;
            if (idx < 0) return 0;
            if (idx > 6) return 6;
            return idx;
        }

        public int TotalQaCount()
        {
            int c = 0;
            foreach (KeyValuePair<string, List<QaItem>> kv in Repo.QaByTopic) c += kv.Value.Count;
            return c;
        }

        public int MasteredQaCount()
        {
            int c = 0;
            foreach (KeyValuePair<string, List<QaItem>> kv in Repo.QaByTopic)
            {
                for (int i = 0; i < kv.Value.Count; i++)
                {
                    bool d;
                    if (State.MasteredQAs.TryGetValue(kv.Value[i].Key, out d) && d) c++;
                }
            }
            return c;
        }

        public bool IsQaMastered(QaItem q)
        {
            bool d;
            return State.MasteredQAs.TryGetValue(q.Key, out d) && d;
        }

        public void ToggleQa(QaItem q)
        {
            State.MasteredQAs[q.Key] = !IsQaMastered(q);
            SaveState();
        }

        public bool IsTopicUnlocked(string slug)
        {
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!string.Equals(sk.Slug, slug, StringComparison.OrdinalIgnoreCase)) continue;
                string lbl;
                string st = GetSkillState(sk, out lbl);
                if (st == "done" || st == "in-progress") return true;
                if (Repo.VideosByTopic.ContainsKey(sk.Slug))
                {
                    List<VideoItem> vids = Repo.VideosByTopic[sk.Slug];
                    for (int v = 0; v < vids.Count; v++)
                    {
                        if (IsVideoWatched(vids[v])) return true;
                    }
                }
                return false;
            }
            return false;
        }

        public List<string> GetUnlockedQaTopics()
        {
            List<string> unlocked = new List<string>();
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!Repo.QaByTopic.ContainsKey(sk.Slug)) continue;
                if (IsTopicUnlocked(sk.Slug)) unlocked.Add(sk.Slug);
            }
            return unlocked;
        }

        public List<QaItem> GetTodaySnapQuestions(WeekDef wk, int dayIdx, int count)
        {
            // Only show questions from topics already completed or actively started so far!
            List<string> unlocked = GetUnlockedQaTopics();
            List<QaItem> pool = new List<QaItem>();
            for (int i = 0; i < unlocked.Count; i++)
            {
                if (Repo.QaByTopic.ContainsKey(unlocked[i]))
                    pool.AddRange(Repo.QaByTopic[unlocked[i]]);
            }
            List<QaItem> res = new List<QaItem>();
            if (pool.Count == 0) return res;
            int start = (dayIdx * count) % pool.Count;
            for (int i = 0; i < Math.Min(count, pool.Count); i++)
            {
                res.Add(pool[(start + i) % pool.Count]);
            }
            return res;
        }

        public bool IsVideoWatched(VideoItem v)
        {
            bool d;
            return State.WatchedVideos.TryGetValue(v.Url, out d) && d;
        }

        public void ToggleVideo(VideoItem v)
        {
            State.WatchedVideos[v.Url] = !IsVideoWatched(v);
            SaveState();
        }

        public VideoItem NextUnwatchedVideoToday()
        {
            WeekDef wk = CurrentWeek();
            string dummy;
            int todayIdx = TodayDayIndex(wk);
            // Zero-skip: surface oldest carried-over unwatched video FIRST!
            List<VideoItem> carried = GetCarryOverVideos(wk, todayIdx);
            if (carried.Count > 0) return carried[0];
            List<VideoItem> list = GetVideosForDay(wk, todayIdx, out dummy);
            for (int i = 0; i < list.Count; i++)
            {
                if (!IsVideoWatched(list[i])) return list[i];
            }
            return null;
        }

        public void GetTodayCounts(out int done, out int total)
        {
            DailyLog log = EnsureTodayLog();
            WeekDef wk = CurrentWeek();
            string dummy;
            int tIdx = TodayDayIndex(wk);
            List<VideoItem> vids = GetVideosForDay(wk, tIdx, out dummy);
            List<VideoItem> carried = GetCarryOverVideos(wk, tIdx);
            total = vids.Count + carried.Count + 3 + log.Tasks.Count; // Videos + Carry-Over + Lab + Revision + English + Tasks
            done = 0;
            for (int i = 0; i < vids.Count; i++) if (IsVideoWatched(vids[i])) done++;
            if (log.LabDone) done++;
            if (log.RevDone) done++;
            if (log.EnglishDone) done++;
            for (int i = 0; i < log.Tasks.Count; i++) if (log.Tasks[i].Done) done++;
        }

        public int DailyStreak()
        {
            int streak = 0;
            DateTime d = DateTime.Today;
            for (int i = 0; i < 365; i++)
            {
                string k = d.ToString("yyyy-MM-dd");
                DailyLog log;
                bool active = State.DailyLogs.TryGetValue(k, out log) && log != null && (
                    log.LabDone || log.RevDone || log.EnglishDone ||
                    (log.Tasks != null && log.Tasks.Any(t => t.Done))
                );
                if (active)
                {
                    streak++;
                    d = d.AddDays(-1);
                }
                else
                {
                    if (i == 0) { d = d.AddDays(-1); continue; }
                    break;
                }
            }
            return streak;
        }

        public WeekDef CurrentWeek()
        {
            DateTime today = DateTime.Today;
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                DateTime e = DateTime.Parse(Catalog.Weeks[i].EndIso);
                if (today <= e) return Catalog.Weeks[i];
            }
            return Catalog.Weeks[Catalog.Weeks.Count - 1];
        }

        public static string StudySlotStatus(out bool inSlot)
        {
            DateTime now = DateTime.Now;
            bool isWeekend = (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday);
            int mins = now.Hour * 60 + now.Minute;
            if (mins >= 8 * 60 && mins < 10 * 60)
            {
                inSlot = true;
                return "IN STUDY SLOT · Morning (08:00–10:00)";
            }
            if (isWeekend && mins >= 20 * 60 && mins < 23 * 60)
            {
                inSlot = true;
                return "IN STUDY SLOT · Weekend (20:00–23:00)";
            }
            inSlot = false;
            if (mins < 8 * 60) return "Next slot: Today 08:00 AM";
            if (isWeekend && mins < 20 * 60) return "Next slot: Today 08:00 PM";
            return "Next slot: Tomorrow 08:00 AM";
        }

        public static int DaysUntil(string isoDate)
        {
            DateTime target = DateTime.Parse(isoDate);
            return (int)Math.Ceiling((target - DateTime.Today).TotalDays);
        }

        public static void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
        }

        public static string StartupShortcutPath()
        {
            return IOPath.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "DevOps2027Widget.lnk");
        }

        public static bool IsAutoStartEnabled()
        {
            return File.Exists(StartupShortcutPath());
        }

        public static void SetAutoStart(bool enable)
        {
            string lnk = StartupShortcutPath();
            if (!enable)
            {
                if (File.Exists(lnk)) File.Delete(lnk);
                return;
            }
            string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(t);
            object sc = t.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
            sc.GetType().InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { exe });
            sc.GetType().InvokeMember("Arguments", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { "--widget" });
            sc.GetType().InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { IOPath.GetDirectoryName(exe) });
            sc.GetType().InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { "DevOps 2027 Desktop Widget" });
            sc.GetType().InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, sc, null);
        }
    }

    public class WidgetWindow : Window
    {
        private readonly TrackerEngine _eng;
        private readonly AppHost _host;
        private readonly StackPanel _body;
        private Border _outer;
        private Button _pinBtn;

        public WidgetWindow(TrackerEngine eng, AppHost host)
        {
            _eng = eng;
            _host = host;

            Title = "DevOps 2027 Widget";
            SizeToContent = SizeToContent.WidthAndHeight;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Topmost = _eng.State.WidgetTopmost;

            Border outer = new Border();
            _outer = outer;
            outer.Width = 318;
            outer.Margin = new Thickness(10);
            outer.CornerRadius = new CornerRadius(16);
            outer.Background = Theme.BrushArgb(238, 13, 21, 38);
            outer.BorderBrush = Theme.BrushArgb(150, 56, 189, 248);
            outer.BorderThickness = new Thickness(1);
            outer.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 18, ShadowDepth = 4, Opacity = 0.55 };
            ApplyScale();
            outer.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    try { DragMove(); } catch { }
                    _eng.State.WidgetLeft = Left;
                    _eng.State.WidgetTop = Top;
                    _eng.SaveState();
                }
            };

            _body = new StackPanel();
            _body.Margin = new Thickness(14, 12, 14, 13);
            outer.Child = _body;
            Content = outer;

            Loaded += delegate
            {
                Rect work = SystemParameters.WorkArea;
                double w = ActualWidth > 0 ? ActualWidth : 380;
                if (_eng.State.WidgetLeft >= 0 && _eng.State.WidgetTop >= 0 &&
                    _eng.State.WidgetLeft < work.Right - 60 && _eng.State.WidgetTop < work.Bottom - 60)
                {
                    Left = _eng.State.WidgetLeft;
                    Top = _eng.State.WidgetTop;
                }
                else
                {
                    Left = work.Right - w - 16;
                    Top = work.Top + 16;
                }
            };

            Render();
        }

        public void ApplyScale()
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.20;
            // Keep widget slightly more compact than full dashboard at high zooms
            double ws = Math.Min(1.38, Math.Max(0.95, s * 0.96));
            if (_outer != null) _outer.LayoutTransform = new ScaleTransform(ws, ws);
        }

        public void Render()
        {
            _body.Children.Clear();
            WeekDef wk = _eng.CurrentWeek();
            bool inSlot;
            string slotText = TrackerEngine.StudySlotStatus(out inSlot);

            // Top bar
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Ellipse dot = new Ellipse { Width = 8, Height = 8, Fill = inSlot ? Theme.Green : Theme.Sky, Margin = new Thickness(0, 0, 7, 0) };
            TextBlock ttl = new TextBlock { Text = "DEVOPS 2027 · " + wk.Id, FontFamily = Theme.Font, FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = Theme.BlueText };
            titleRow.Children.Add(dot);
            titleRow.Children.Add(ttl);
            Grid.SetColumn(titleRow, 0);
            top.Children.Add(titleRow);

            StackPanel ctrls = new StackPanel { Orientation = Orientation.Horizontal };
            _pinBtn = Theme.ActionButton(Topmost ? "Pinned" : "Pin",
                Topmost ? Theme.BlueBg : Theme.BrushArgb(90, 30, 41, 59),
                Topmost ? Theme.BlueBorder : Theme.Border,
                Topmost ? Theme.BlueText : Theme.Muted, 7, 2, 10);
            _pinBtn.Margin = new Thickness(0, 0, 4, 0);
            _pinBtn.Click += delegate
            {
                Topmost = !Topmost;
                _eng.State.WidgetTopmost = Topmost;
                _eng.SaveState();
                Render();
            };
            Button hideBtn = Theme.ActionButton("—", Theme.BrushArgb(90, 30, 41, 59), Theme.Border, Theme.Muted, 7, 2, 10);
            hideBtn.Click += delegate { Hide(); };
            ctrls.Children.Add(_pinBtn);
            ctrls.Children.Add(hideBtn);
            Grid.SetColumn(ctrls, 1);
            top.Children.Add(ctrls);
            _body.Children.Add(top);

            // Live study slot line + timer readout
            string timerLine = _host.TimerRunning ? ("   ·   Timer: " + _host.TimerText + " (" + _host.TimerLabel + ")") : "";
            _body.Children.Add(new TextBlock
            {
                Text = slotText + timerLine,
                FontFamily = Theme.Font,
                FontSize = 10.5,
                Foreground = _host.TimerRunning ? Theme.Warn : (inSlot ? Theme.Green : Theme.Muted),
                Margin = new Thickness(0, 5, 0, 6)
            });

            // Active skill pill(s)
            WrapPanel pills = new WrapPanel { Margin = new Thickness(0, 0, 0, 9) };
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                bool matches = sk.WeekIds.Contains(wk.Id);
                if (!matches) continue;
                string lbl;
                string st = _eng.GetSkillState(sk, out lbl);
                Border p = new Border();
                p.CornerRadius = new CornerRadius(999);
                p.Padding = new Thickness(8, 2, 8, 2);
                p.Margin = new Thickness(0, 0, 5, 4);
                p.BorderThickness = new Thickness(1);
                if (st == "done")
                {
                    p.Background = Theme.GreenBg; p.BorderBrush = Theme.GreenBorder;
                }
                else if (st == "in-progress")
                {
                    p.Background = Theme.BlueBg; p.BorderBrush = Theme.BlueBorder;
                }
                else
                {
                    p.Background = Theme.Card; p.BorderBrush = Theme.Border;
                }
                string txt = sk.Name + (!string.IsNullOrEmpty(lbl) ? " (" + lbl + ")" : "");
                p.Child = new TextBlock { Text = txt, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = (st == "done") ? Theme.GreenText : (st == "in-progress" ? Theme.BlueText : Theme.Text) };
                pills.Children.Add(p);
            }
            _body.Children.Add(pills);

            // Compact progress bars
            int td, tt;
            _eng.GetTodayCounts(out td, out tt);
            int ds = _eng.DoneSkills(); int ip = _eng.InProgressSkills();
            int dw = _eng.DoneWeeks();
            int dp = _eng.DoneProjects();
            AddMiniBar("Today's Work", td + " / " + tt + " done", tt > 0 ? (td * 100.0 / tt) : 0, Theme.Warn);
            // 4 tiny today-pillar status pills
            DailyLog tLog = _eng.EnsureTodayLog();
            string dummyW;
            List<VideoItem> tVids = _eng.GetVideosForDay(wk, TrackerEngine.TodayDayIndex(wk), out dummyW);
            bool vidAllDone = tVids.Count > 0 && tVids.All(v => _eng.IsVideoWatched(v));
            UniformGrid pilRow = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 6) };
            pilRow.Children.Add(PillarPill("Vid", vidAllDone));
            pilRow.Children.Add(PillarPill("Lab", tLog.LabDone));
            pilRow.Children.Add(PillarPill("Rev", tLog.RevDone));
            pilRow.Children.Add(PillarPill("Eng", tLog.EnglishDone));
            _body.Children.Add(pilRow);
            AddMiniBar("Skills", ds + " / 35" + (ip > 0 ? "  ·  " + ip + " active" : ""), ds * 100.0 / 35.0, Theme.Green);
            AddMiniBar("Weeks", dw + " / 48", dw * 100.0 / 48.0, Theme.Sky);
            AddMiniBar("Projects", dp + " / 18", dp * 100.0 / 18.0, Theme.Indigo);

            VideoItem nextVid = _eng.NextUnwatchedVideoToday();
            if (nextVid != null)
            {
                string shortT = nextVid.Title.Length > 30 ? nextVid.Title.Substring(0, 29) + "…" : nextVid.Title;
                Button vBtn = Theme.ActionButton("▶ Next: " + shortT + " ↗", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 5, 10);
                vBtn.Margin = new Thickness(0, 0, 0, 7);
                vBtn.Click += delegate { TrackerEngine.OpenUrl(nextVid.Url); };
                _body.Children.Add(vBtn);
            }

            // Exam countdown strip
            Grid cd = new Grid { Margin = new Thickness(0, 7, 0, 9) };
            cd.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cd.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cd.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cd.Children.Add(MiniCountdown("AZ-104", TrackerEngine.DaysUntil("2027-02-21") + "d", Theme.Sky, 0));
            cd.Children.Add(MiniCountdown("CKA", TrackerEngine.DaysUntil("2027-04-11") + "d", Theme.Green, 1));
            cd.Children.Add(MiniCountdown("AWS", TrackerEngine.DaysUntil("2027-05-23") + "d", Theme.Warn, 2));
            _body.Children.Add(cd);

            // Quick actions
            UniformGrid btns = new UniformGrid { Columns = 4 };
            Button bDash = Theme.ActionButton("App", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 4, 5, 11);
            bDash.Margin = new Thickness(0, 0, 4, 0);
            bDash.Click += delegate { _host.ShowDashboard(); };
            Button bLabs = Theme.ActionButton("Labs", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 4, 5, 11);
            bLabs.Margin = new Thickness(0, 0, 4, 0);
            bLabs.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "labs-phase1.html"); };
            Button bWeb = Theme.ActionButton("Web ↗", Theme.Card, Theme.Border, Theme.Text, 4, 5, 11);
            bWeb.Margin = new Thickness(0, 0, 4, 0);
            bWeb.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase); };
            Button bRef = Theme.ActionButton("↻", Theme.Card, Theme.Border, Theme.Text, 4, 5, 11);
            bRef.Click += delegate { _eng.RefreshRepo(true); };
            btns.Children.Add(bDash);
            btns.Children.Add(bLabs);
            btns.Children.Add(bWeb);
            btns.Children.Add(bRef);
            _body.Children.Add(btns);
        }

        private Border PillarPill(string name, bool done)
        {
            Border b = new Border
            {
                Background = done ? Theme.GreenBg : Theme.PanelSoft,
                BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(2, 2, 2, 2),
                Margin = new Thickness(0, 0, 3, 0)
            };
            b.Child = new TextBlock
            {
                Text = (done ? "✓ " : "○ ") + name,
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                Foreground = done ? Theme.GreenText : Theme.Muted,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center
            };
            return b;
        }

        private void AddMiniBar(string label, string val, double pct, MediaBrush color)
        {
            Grid row = new Grid { Margin = new Thickness(0, 0, 0, 2) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(new TextBlock { Text = label, FontFamily = Theme.Font, FontSize = 10.5, Foreground = Theme.Muted });
            TextBlock tv = new TextBlock { Text = val, FontFamily = Theme.Font, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text };
            Grid.SetColumn(tv, 1);
            row.Children.Add(tv);
            _body.Children.Add(row);
            Border pb = Theme.ProgressBar(pct, color, 5);
            pb.Margin = new Thickness(0, 0, 0, 6);
            _body.Children.Add(pb);
        }

        private Border MiniCountdown(string lbl, string val, MediaBrush color, int col)
        {
            Border b = new Border();
            b.Background = Theme.PanelSoft;
            b.BorderBrush = Theme.Border;
            b.BorderThickness = new Thickness(1);
            b.CornerRadius = new CornerRadius(8);
            b.Padding = new Thickness(4, 5, 4, 5);
            b.Margin = new Thickness(col == 0 ? 0 : 3, 0, col == 2 ? 0 : 3, 0);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = lbl, FontFamily = Theme.Font, FontSize = 9.5, Foreground = Theme.Muted, HorizontalAlignment = System.Windows.HorizontalAlignment.Center });
            sp.Children.Add(new TextBlock { Text = val, FontFamily = Theme.Font, FontSize = 13, FontWeight = FontWeights.Bold, Foreground = color, HorizontalAlignment = System.Windows.HorizontalAlignment.Center });
            b.Child = sp;
            Grid.SetColumn(b, col);
            return b;
        }
    }

    public class DashboardWindow : Window
    {
        private readonly TrackerEngine _eng;
        private readonly AppHost _host;
        private string _activeTab = "today";
        private int _viewDayIdx = -1;
        private string _skillFilter = "all";
        private string _qaTopic = "all";
        private string _qaQuery = "";
        private bool _qaExpandAll = false;
        private bool _qaCompletedOnly = true;
        private List<QaItem> _qaOrder = null;
        private string _weekQuery = "";
        private string _auditFilter = "all";
        private string _recapFilter = "all";
        private string _labsFilter = "all";
        private bool _labsCompletedOnly = true;
        private string _docRel = "01-Roadmap/5-month-master-plan.md";
        private readonly List<string> _docHistory = new List<string> { "01-Roadmap/5-month-master-plan.md" };
        private int _docHistIdx = 0;
        private string _docFilter = "";
        private string _docFind = "";
        private bool _docMaximized = false;
        private Border _headerBox;
        private Grid _rootGrid;
        private Button _scalePctBtn;
        private ScrollViewer _bodyScroll;
        private readonly Grid _kpiRow = new Grid();
        private readonly WrapPanel _tabBar = new WrapPanel();
        private readonly ContentControl _content = new ContentControl();
        private TextBlock _slotBadge;
        private TextBlock _gitStatusTxt;
        private TextBlock _timerReadout;

        public DashboardWindow(TrackerEngine eng, AppHost host)
        {
            _eng = eng;
            _host = host;

            Title = "Multi-Cloud & DevOps 2027 — Desktop Command Center";
            Width = 1280;
            Height = 800;
            MinWidth = 860;
            MinHeight = 560;
            WindowState = WindowState.Maximized;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Theme.Bg;
            Foreground = Theme.Text;
            FontFamily = Theme.Font;

            Closing += delegate(object s, System.ComponentModel.CancelEventArgs e)
            {
                if (!_host.IsExiting)
                {
                    e.Cancel = true;
                    Hide();
                }
            };

            BuildShell();
            RefreshAll();
        }

        private void BuildShell()
        {
            Grid root = new Grid { Margin = new Thickness(16, 14, 16, 12) };
            _rootGrid = root;
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // KPIs
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Tabs
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Body
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer

            // Header
            Border hdr = new Border();
            hdr.Background = Theme.Panel;
            hdr.BorderBrush = Theme.Border;
            hdr.BorderThickness = new Thickness(1);
            hdr.CornerRadius = new CornerRadius(14);
            hdr.Padding = new Thickness(18, 13, 18, 13);
            hdr.Margin = new Thickness(0, 0, 0, 12);
            Grid hg = new Grid();
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hLeft = new StackPanel();
            StackPanel tRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            TextBlock tMain = new TextBlock { Text = "Multi-Cloud, DevOps & OpenShift 4", FontSize = 20, FontWeight = FontWeights.ExtraBold, Foreground = Theme.AccentGradient() };
            Border yr = new Border { Background = Theme.BlueBg, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(7, 1, 7, 1), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            yr.Child = new TextBlock { Text = "2027", FontSize = 11.5, FontWeight = FontWeights.ExtraBold, Foreground = Theme.BlueText };
            TextBlock tTail = new TextBlock { Text = "  Desktop Tracker", FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
            tRow.Children.Add(tMain);
            tRow.Children.Add(yr);
            tRow.Children.Add(tTail);
            hLeft.Children.Add(tRow);
            _slotBadge = new TextBlock { FontSize = 11.5, Foreground = Theme.Muted, Margin = new Thickness(0, 3, 0, 0) };
            hLeft.Children.Add(_slotBadge);
            Grid.SetColumn(hLeft, 0);
            hg.Children.Add(hLeft);

            StackPanel hRight = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button bZoomOut = Theme.ActionButton("A−", Theme.Card, Theme.Border, Theme.Text, 8, 5, 11.5);
            bZoomOut.Margin = new Thickness(0, 0, 3, 0);
            bZoomOut.ToolTip = "Decrease app UI size (Ctrl −)";
            bZoomOut.Click += delegate { ChangeUiScale(-0.10); };

            _scalePctBtn = Theme.ActionButton(GetScalePctText(), Theme.PanelSoft, Theme.Border, Theme.Muted, 7, 5, 11);
            _scalePctBtn.Margin = new Thickness(0, 0, 3, 0);
            _scalePctBtn.ToolTip = "Reset app UI size to 120% (Ctrl 0)";
            _scalePctBtn.Click += delegate { SetUiScale(1.20); };

            Button bZoomIn = Theme.ActionButton("A+", Theme.Card, Theme.Border, Theme.Text, 8, 5, 11.5);
            bZoomIn.Margin = new Thickness(0, 0, 10, 0);
            bZoomIn.ToolTip = "Increase app UI size (Ctrl +)";
            bZoomIn.Click += delegate { ChangeUiScale(0.10); };

            Button bWidget = Theme.ActionButton("📌 Show Widget", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 11, 6, 12);
            bWidget.Margin = new Thickness(0, 0, 7, 0);
            bWidget.Click += delegate { _host.ShowWidget(); };
            Button bWeb = Theme.ActionButton("🌐 Web App", Theme.Card, Theme.Border, Theme.Text, 11, 6, 12);
            bWeb.Margin = new Thickness(0, 0, 7, 0);
            bWeb.Click += delegate { WebTabsUI.OpenEdgeAppMode(Catalog.WebBase); };
            Button bRef = Theme.ActionButton("↻ Refresh", Theme.Card, Theme.Border, Theme.Text, 11, 6, 12);
            bRef.Click += delegate { _eng.RefreshRepo(true); };
            hRight.Children.Add(bZoomOut);
            hRight.Children.Add(_scalePctBtn);
            hRight.Children.Add(bZoomIn);
            hRight.Children.Add(bWidget);
            hRight.Children.Add(bWeb);
            hRight.Children.Add(bRef);
            Grid.SetColumn(hRight, 1);
            hg.Children.Add(hRight);
            hdr.Child = hg;
            _headerBox = hdr;
            Grid.SetRow(hdr, 0);
            root.Children.Add(hdr);

            // KPI row
            _kpiRow.Margin = new Thickness(0, 0, 0, 12);
            for (int i = 0; i < 5; i++) _kpiRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(_kpiRow, 1);
            root.Children.Add(_kpiRow);

            // Tabs
            _tabBar.Margin = new Thickness(0, 0, 0, 12);
            Grid.SetRow(_tabBar, 2);
            root.Children.Add(_tabBar);

            // Content scroll (docs reader fills full grid directly with its own scroll)
            _bodyScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Padding = new Thickness(0, 0, 4, 0) };
            _bodyScroll.Content = _content;
            Grid.SetRow(_bodyScroll, 3);
            root.Children.Add(_bodyScroll);

            // Footer
            Grid ftr = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            ftr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ftr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _gitStatusTxt = new TextBlock { FontSize = 11, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
            ftr.Children.Add(_gitStatusTxt);
            TextBlock pathTxt = new TextBlock { Text = _eng.RepoRoot, FontSize = 11, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(pathTxt, 1);
            ftr.Children.Add(pathTxt);
            Grid.SetRow(ftr, 4);
            root.Children.Add(ftr);

            Content = root;
            ApplyUiScale();

            PreviewKeyDown += delegate(object s, KeyEventArgs ke)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    if (ke.Key == Key.OemPlus || ke.Key == Key.Add) { ChangeUiScale(0.10); ke.Handled = true; }
                    else if (ke.Key == Key.OemMinus || ke.Key == Key.Subtract) { ChangeUiScale(-0.10); ke.Handled = true; }
                    else if (ke.Key == Key.D0 || ke.Key == Key.NumPad0) { SetUiScale(1.20); ke.Handled = true; }
                }
            };
        }

        private string GetScalePctText()
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.20;
            return Math.Round(s * 100) + "%";
        }

        private void ChangeUiScale(double delta)
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.20;
            SetUiScale(Math.Round((s + delta) * 100) / 100.0);
        }

        private void SetUiScale(double val)
        {
            _eng.State.UiScale = Math.Max(0.90, Math.Min(1.60, val));
            ApplyUiScale();
            _eng.SaveState();
        }

        public void ApplyUiScale()
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.20;
            if (_rootGrid != null) _rootGrid.LayoutTransform = new ScaleTransform(s, s);
            if (_scalePctBtn != null) _scalePctBtn.Content = Math.Round(s * 100) + "%";
            if (_host != null) _host.ApplyWidgetScale();
        }

        public void RefreshTimerOnly()
        {
            if (_activeTab != "today") return;
            if (_timerReadout != null)
            {
                _timerReadout.Text = _host.TimerText + "  (" + _host.TimerLabel + ")";
                _timerReadout.Foreground = _host.TimerRunning ? Theme.Warn : Theme.BlueText;
            }
            if (_host.TimerText == "00:00" && !_host.TimerRunning)
            {
                RenderActiveTab(_eng.CurrentWeek());
            }
        }

        public void RefreshClockOnly()
        {
            bool inSlot;
            string slotTxt = TrackerEngine.StudySlotStatus(out inSlot);
            WeekDef curWk = _eng.CurrentWeek();
            _slotBadge.Text = (inSlot ? "● " : "○ ") + slotTxt + "   ·   Active Week: " + curWk.Id + " (" + curWk.Dates + ")";
            _slotBadge.Foreground = inSlot ? Theme.Green : Theme.Muted;
            _gitStatusTxt.Text = "Git: " + _eng.Repo.GitSummary + "   |   Latest: " + _eng.Repo.LastCommit;
            RenderKpis(curWk);
        }

        public void RefreshAll()
        {
            bool inSlot;
            string slotTxt = TrackerEngine.StudySlotStatus(out inSlot);
            WeekDef curWk = _eng.CurrentWeek();
            _slotBadge.Text = (inSlot ? "● " : "○ ") + slotTxt + "   ·   Active Week: " + curWk.Id + " (" + curWk.Dates + ")";
            _slotBadge.Foreground = inSlot ? Theme.Green : Theme.Muted;
            _gitStatusTxt.Text = "Git: " + _eng.Repo.GitSummary + "   |   Latest: " + _eng.Repo.LastCommit;

            RenderKpis(curWk);
            RenderTabs();
            RenderActiveTab(curWk);
        }

        private void RenderKpis(WeekDef curWk)
        {
            _kpiRow.Children.Clear();
            int ds = _eng.DoneSkills(); int ip = _eng.InProgressSkills();
            int dw = _eng.DoneWeeks(); int dp = _eng.DoneProjects();
            AddKpi(0, "35 SKILLS", ds + " / 35", ip > 0 ? ip + " in progress (blue)" : "Click Skills tab to track", Theme.Green, ds * 100.0 / 35.0);
            AddKpi(1, "48 WEEKS (960H)", dw + " / 48", "Current: " + curWk.Id + " · " + curWk.Phase, Theme.Sky, dw * 100.0 / 48.0);
            AddKpi(2, "18 PROJECTS", dp + " / 18", "8 AWS · 8 AZ · CAP-1 · OCP-1", Theme.Indigo, dp * 100.0 / 18.0);
            int azD = TrackerEngine.DaysUntil("2027-02-21");
            AddKpi(3, "AZ-104 EXAM", azD > 0 ? azD + "d left" : "Due!", "Target: Sun Feb 21, 2027", Theme.Sky, -1);
            int ckaD = TrackerEngine.DaysUntil("2027-04-11");
            AddKpi(4, "CKA EXAM", ckaD > 0 ? ckaD + "d left" : "Due!", "Target: Sun Apr 11, 2027", Theme.Green, -1);
        }

        private void AddKpi(int col, string label, string val, string note, MediaBrush color, double pct)
        {
            Border c = new Border();
            c.Background = Theme.Panel;
            c.BorderBrush = Theme.Border;
            c.BorderThickness = new Thickness(1);
            c.CornerRadius = new CornerRadius(12);
            c.Padding = new Thickness(14, 11, 14, 11);
            c.Margin = new Thickness(col == 0 ? 0 : 5, 0, col == 4 ? 0 : 5, 0);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Muted });
            sp.Children.Add(new TextBlock { Text = val, FontSize = 22, FontWeight = FontWeights.ExtraBold, Foreground = color, Margin = new Thickness(0, 2, 0, 2) });
            if (pct >= 0)
            {
                Border pb = Theme.ProgressBar(pct, color, 6);
                pb.Margin = new Thickness(0, 4, 0, 4);
                sp.Children.Add(pb);
            }
            sp.Children.Add(new TextBlock { Text = note, FontSize = 10.5, Foreground = Theme.Muted });
            c.Child = sp;
            Grid.SetColumn(c, col);
            _kpiRow.Children.Add(c);
        }

        private void RenderTabs()
        {
            _tabBar.Children.Clear();
            int td, tt;
            _eng.GetTodayCounts(out td, out tt);
            string[][] tabs = new string[][] {
                new string[] { "today", "Today (" + td + "/" + tt + ")" },
                new string[] { "overview", "Overview" },
                new string[] { "skills", "35 Skills (" + _eng.DoneSkills() + "/35)" },
                new string[] { "weeks", "48 Weeks (" + _eng.DoneWeeks() + "/48)" },
                new string[] { "projects", "18 Projects (" + _eng.DoneProjects() + "/18)" },
                new string[] { "qa", "Q&A Bank (" + _eng.MasteredQaCount() + "/" + _eng.TotalQaCount() + ")" },
                new string[] { "audit", "Hours & Dates" },
                new string[] { "recap", "Spaced Recap" },
                new string[] { "labs", "Phase 1 Labs ($0)" },
                new string[] { "docs", "Docs & PDFs" },
                new string[] { "notes", "Notes & Git" }
            };
            for (int i = 0; i < tabs.Length; i++)
            {
                string id = tabs[i][0];
                bool act = (_activeTab == id);
                Button b = Theme.ActionButton(tabs[i][1],
                    act ? Theme.BlueBg : Theme.Panel,
                    act ? Theme.BlueBorder : Theme.Border,
                    act ? Theme.BlueText : Theme.Text, 11, 6, 11.5);
                b.Margin = new Thickness(0, 0, 6, 6);
                b.Click += delegate
                {
                    _activeTab = id;
                    RenderTabs();
                    RenderActiveTab(_eng.CurrentWeek());
                };
                _tabBar.Children.Add(b);
            }
        }

        private void NavigateDoc(string relPath)
        {
            string norm = relPath.Replace('\\', '/').TrimStart('/');
            if (string.Equals(_docRel, norm, StringComparison.OrdinalIgnoreCase)) return;
            if (_docHistIdx < _docHistory.Count - 1)
                _docHistory.RemoveRange(_docHistIdx + 1, _docHistory.Count - _docHistIdx - 1);
            _docHistory.Add(norm);
            _docHistIdx = _docHistory.Count - 1;
            _docRel = norm;
            RenderActiveTab(_eng.CurrentWeek());
        }

        private void OpenDocInApp(string relPath)
        {
            NavigateDoc(relPath);
            _activeTab = "docs";
            RenderTabs();
            RenderActiveTab(_eng.CurrentWeek());
        }

        private void RenderActiveTab(WeekDef curWk)
        {
            bool maxDoc = (_activeTab == "docs" && _docMaximized);
            if (_headerBox != null) _headerBox.Visibility = maxDoc ? Visibility.Collapsed : Visibility.Visible;
            _kpiRow.Visibility = maxDoc ? Visibility.Collapsed : Visibility.Visible;
            _tabBar.Visibility = maxDoc ? Visibility.Collapsed : Visibility.Visible;

            if (_activeTab == "docs")
            {
                _bodyScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
                double fSz = _eng.State.DocFontSize >= 10 ? _eng.State.DocFontSize : 13.5;
                _content.Content = WebTabsUI.BuildDocsReader(_eng, _docRel, fSz, _docMaximized,
                    _docFilter, _docFind, _docHistIdx > 0, _docHistIdx < _docHistory.Count - 1,
                    delegate(string r) { NavigateDoc(r); },
                    delegate { if (_docHistIdx > 0) { _docHistIdx--; _docRel = _docHistory[_docHistIdx]; RenderActiveTab(_eng.CurrentWeek()); } },
                    delegate { if (_docHistIdx < _docHistory.Count - 1) { _docHistIdx++; _docRel = _docHistory[_docHistIdx]; RenderActiveTab(_eng.CurrentWeek()); } },
                    delegate(string flt) { _docFilter = flt; },
                    delegate(string fnd) { _docFind = fnd; },
                    delegate(double sz) { _eng.State.DocFontSize = sz; _eng.SaveState(); },
                    delegate { _docMaximized = !_docMaximized; RenderActiveTab(_eng.CurrentWeek()); });
                return;
            }
            _bodyScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

            if (_activeTab == "today") _content.Content = BuildTodayWork(curWk);
            else if (_activeTab == "overview") _content.Content = BuildOverview(curWk);
            else if (_activeTab == "skills") _content.Content = BuildSkills();
            else if (_activeTab == "weeks") _content.Content = BuildWeeks();
            else if (_activeTab == "projects") _content.Content = BuildProjects();
            else if (_activeTab == "qa") _content.Content = BuildQaBank();
            else if (_activeTab == "audit") _content.Content = WebTabsUI.BuildHoursAudit(_eng, _auditFilter, delegate(string f) { _auditFilter = f; RenderActiveTab(_eng.CurrentWeek()); });
            else if (_activeTab == "recap") _content.Content = WebTabsUI.BuildSpacedRecap(_eng, _recapFilter, delegate(string f) { _recapFilter = f; RenderActiveTab(_eng.CurrentWeek()); });
            else if (_activeTab == "labs") _content.Content = WebTabsUI.BuildPhase1Labs(_eng, _labsFilter, _labsCompletedOnly,
                delegate(string f) { _labsFilter = f; RenderActiveTab(_eng.CurrentWeek()); },
                delegate(bool only) { _labsCompletedOnly = only; RenderActiveTab(_eng.CurrentWeek()); });
            else _content.Content = BuildNotesAndGit();
        }

        private UIElement BuildTodayWork(WeekDef wk)
        {
            DailyLog log = _eng.EnsureTodayLog();
            int td, tt;
            _eng.GetTodayCounts(out td, out tt);
            int streak = _eng.DailyStreak();
            bool inSlot;
            string slotTxt = TrackerEngine.StudySlotStatus(out inSlot);
            bool isWeekend = (DateTime.Today.DayOfWeek == DayOfWeek.Saturday || DateTime.Today.DayOfWeek == DayOfWeek.Sunday);
            int dayHrs = isWeekend ? 5 : 2;
            double pct = tt > 0 ? (td * 100.0 / tt) : 0;

            StackPanel sp = new StackPanel();

            // Today Header Hero
            Border hero = new Border();
            hero.Background = Theme.BrushArgb(255, 16, 30, 52);
            hero.BorderBrush = Theme.BlueBorder;
            hero.BorderThickness = new Thickness(1);
            hero.CornerRadius = new CornerRadius(14);
            hero.Padding = new Thickness(18, 15, 18, 15);
            hero.Margin = new Thickness(0, 0, 0, 12);

            StackPanel hs = new StackPanel();
            Grid hTop = new Grid();
            hTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hl = new StackPanel();
            hl.Children.Add(new TextBlock { Text = "TODAY'S WORK  ·  " + DateTime.Today.ToString("dddd, MMM dd, yyyy").ToUpperInvariant() + "  ·  " + wk.Id + " (" + wk.Phase + ")", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = inSlot ? Theme.Green : Theme.Sky });
            hl.Children.Add(new TextBlock { Text = wk.Title, FontSize = 18, FontWeight = FontWeights.Bold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 2) });
            hl.Children.Add(new TextBlock { Text = (inSlot ? "● " : "○ ") + slotTxt + "   ·   Target: " + dayHrs + " hrs today   ·   Exit Gate: " + wk.Gate, FontSize = 12, Foreground = Theme.Muted });
            hTop.Children.Add(hl);

            Border streakBadge = new Border { Background = Theme.GreenBg, BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 8, 14, 8), VerticalAlignment = VerticalAlignment.Center };
            StackPanel sbPanel = new StackPanel();
            sbPanel.Children.Add(new TextBlock { Text = td + " / " + tt + " DONE", FontSize = 14, FontWeight = FontWeights.ExtraBold, Foreground = Theme.GreenText, HorizontalAlignment = System.Windows.HorizontalAlignment.Center });
            sbPanel.Children.Add(new TextBlock { Text = "Streak: " + streak + " day" + (streak == 1 ? "" : "s"), FontSize = 10.5, Foreground = Theme.BlueText, HorizontalAlignment = System.Windows.HorizontalAlignment.Center });
            streakBadge.Child = sbPanel;
            Grid.SetColumn(streakBadge, 1);
            hTop.Children.Add(streakBadge);
            hs.Children.Add(hTop);

            Border pb = Theme.ProgressBar(pct, Theme.Green, 8);
            pb.Margin = new Thickness(0, 12, 0, 10);
            hs.Children.Add(pb);

            // Schedule time-block pills for today
            WrapPanel blocks = new WrapPanel();
            if (isWeekend)
            {
                blocks.Children.Add(TimeBlockPill("08:00–10:00 AM", "Morning Build / Recap (2h)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText));
                blocks.Children.Add(TimeBlockPill("08:00–10:30 PM", DateTime.Today.DayOfWeek == DayOfWeek.Sunday ? "Weak-Spot + 22 Q&A (2.5h)" : "Build Sprint & Push (2.5h)", Theme.Card, Theme.Indigo, Theme.Text));
                blocks.Children.Add(TimeBlockPill("10:30–11:00 PM", DateTime.Today.DayOfWeek == DayOfWeek.Sunday ? "Scorecard & Next Week (0.5h)" : "Cloud $0 Kill-Switch (0.5h)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText));
            }
            else
            {
                blocks.Children.Add(TimeBlockPill("08:00–09:00 AM", "YouTube Module (60m)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText));
                blocks.Children.Add(TimeBlockPill("09:00–09:45 AM", "Hands-On Lab (45m)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText));
                blocks.Children.Add(TimeBlockPill("09:45–10:00 AM", "D+1 Active Recall (15m)", Theme.Card, Theme.Warn, Theme.Warn));
            }
            hs.Children.Add(blocks);

            // Interactive Study-Slot Focus Timer bar
            Border tBar = new Border { Background = Theme.PanelSoft, BorderBrush = _host.TimerRunning ? Theme.Warn : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 10, 0, 0) };
            WrapPanel tw = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            tw.Children.Add(new TextBlock { Text = "FOCUS TIMER  ", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center });
            TextBlock tRead = new TextBlock { Text = _host.TimerText + "  (" + _host.TimerLabel + ")", FontSize = 14, FontWeight = FontWeights.ExtraBold, Foreground = _host.TimerRunning ? Theme.Warn : Theme.BlueText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            _timerReadout = tRead;
            tw.Children.Add(tRead);
            Button t60 = Theme.ActionButton("60m Video", Theme.Card, Theme.Border, Theme.BlueText, 9, 3, 10.5);
            t60.Margin = new Thickness(0, 0, 5, 0);
            t60.Click += delegate { _host.SetTimer(60, "Video Block"); RenderActiveTab(_eng.CurrentWeek()); };
            Button t45 = Theme.ActionButton("45m Lab", Theme.Card, Theme.Border, Theme.GreenText, 9, 3, 10.5);
            t45.Margin = new Thickness(0, 0, 5, 0);
            t45.Click += delegate { _host.SetTimer(45, "Hands-On Lab"); RenderActiveTab(_eng.CurrentWeek()); };
            Button t15 = Theme.ActionButton("15m Recall", Theme.Card, Theme.Border, Theme.Warn, 9, 3, 10.5);
            t15.Margin = new Thickness(0, 0, 5, 0);
            t15.Click += delegate { _host.SetTimer(15, "D+1 Recall"); RenderActiveTab(_eng.CurrentWeek()); };
            Button t25 = Theme.ActionButton("25m Pomo", Theme.Card, Theme.Border, Theme.Indigo, 9, 3, 10.5);
            t25.Margin = new Thickness(0, 0, 10, 0);
            t25.Click += delegate { _host.SetTimer(25, "Pomodoro"); RenderActiveTab(_eng.CurrentWeek()); };
            Button tGo = Theme.ActionButton(_host.TimerRunning ? "Pause" : "Start", _host.TimerRunning ? Theme.Card : Theme.GreenBg, _host.TimerRunning ? Theme.Warn : Theme.GreenBorder, _host.TimerRunning ? Theme.Warn : Theme.GreenText, 11, 3, 11);
            tGo.Margin = new Thickness(0, 0, 5, 0);
            tGo.Click += delegate { _host.ToggleTimer(); RenderActiveTab(_eng.CurrentWeek()); };
            Button tRst = Theme.ActionButton("Reset", Theme.Card, Theme.Border, Theme.Muted, 9, 3, 10.5);
            tRst.Click += delegate { _host.ResetTimer(); RenderActiveTab(_eng.CurrentWeek()); };
            tw.Children.Add(t60); tw.Children.Add(t45); tw.Children.Add(t15); tw.Children.Add(t25); tw.Children.Add(tGo); tw.Children.Add(tRst);
            tBar.Child = tw;
            hs.Children.Add(tBar);
            hero.Child = hs;
            sp.Children.Add(hero);

            // Day-Wise Videos & Direct Watch Queue Card
            int todayIdx = TrackerEngine.TodayDayIndex(wk);
            if (_viewDayIdx < 0 || _viewDayIdx > 6) _viewDayIdx = todayIdx;
            DateTime viewDate = DateTime.Parse(wk.StartIso).AddDays(_viewDayIdx);
            string dayFocus;
            List<VideoItem> dayVids = _eng.GetVideosForDay(wk, _viewDayIdx, out dayFocus);
            List<VideoItem> carriedVids = _eng.GetCarryOverVideos(wk, _viewDayIdx);
            int totalWithCarry = dayVids.Count + carriedVids.Count;
            int vDone = 0;
            for (int i = 0; i < dayVids.Count; i++) if (_eng.IsVideoWatched(dayVids[i])) vDone++;

            // Zero-skip carry-over banner for yesterday's unfinished pillars (when viewing Today)
            if (_viewDayIdx == todayIdx)
            {
                string yLbl;
                List<string> yOpen = _eng.GetYesterdayOpenPillars(out yLbl);
                if (yOpen.Count > 0)
                {
                    Border yBan = new Border { Background = Theme.BrushArgb(255, 45, 34, 14), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(13, 8, 13, 8), Margin = new Thickness(0, 0, 0, 10) };
                    yBan.Child = new TextBlock
                    {
                        Text = "↩ CARRIED FROM " + yLbl.ToUpperInvariant() + " (NO SKIP):  " + string.Join("  ·  ", yOpen.ToArray()) + " — finish these before marking today 100%!",
                        FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap
                    };
                    sp.Children.Add(yBan);
                }
            }

            Border vidBox = new Border { Background = Theme.Panel, BorderBrush = carriedVids.Count > 0 ? Theme.Warn : Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel vs = new StackPanel();

            Grid vHead = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            vHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            vHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel vhl = new StackPanel();
            string carrySuffix = carriedVids.Count > 0 ? ("  ·  +" + carriedVids.Count + " CARRIED") : "";
            vhl.Children.Add(new TextBlock { Text = "DAY-WISE YOUTUBE VIDEOS  ·  " + viewDate.ToString("ddd MMM dd").ToUpperInvariant() + (_viewDayIdx == todayIdx ? " (TODAY)" : "") + "  ·  " + vDone + " / " + totalWithCarry + " WATCHED" + carrySuffix, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = carriedVids.Count > 0 ? Theme.Warn : Theme.Sky });
            vhl.Children.Add(new TextBlock { Text = dayFocus, FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
            vHead.Children.Add(vhl);

            StackPanel dNav = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button prevD = Theme.ActionButton("← Prev", Theme.Card, Theme.Border, Theme.Text, 8, 4, 11);
            prevD.Margin = new Thickness(0, 0, 4, 0);
            prevD.IsEnabled = (_viewDayIdx > 0);
            prevD.Click += delegate { _viewDayIdx--; RenderActiveTab(_eng.CurrentWeek()); };
            Button todD = Theme.ActionButton("Today", _viewDayIdx == todayIdx ? Theme.BlueBg : Theme.Card, _viewDayIdx == todayIdx ? Theme.BlueBorder : Theme.Border, _viewDayIdx == todayIdx ? Theme.BlueText : Theme.Text, 8, 4, 11);
            todD.Margin = new Thickness(0, 0, 4, 0);
            todD.Click += delegate { _viewDayIdx = todayIdx; RenderActiveTab(_eng.CurrentWeek()); };
            Button nextD = Theme.ActionButton("Next →", Theme.Card, Theme.Border, Theme.Text, 8, 4, 11);
            nextD.IsEnabled = (_viewDayIdx < 6);
            nextD.Click += delegate { _viewDayIdx++; RenderActiveTab(_eng.CurrentWeek()); };
            dNav.Children.Add(prevD);
            dNav.Children.Add(todD);
            dNav.Children.Add(nextD);
            Grid.SetColumn(dNav, 1);
            vHead.Children.Add(dNav);
            vs.Children.Add(vHead);

            // Quick direct links for this week's labs & notes
            WrapPanel resRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            for (int i = 0; i < _eng.Repo.Notes.Count; i++)
            {
                NoteEntry ne = _eng.Repo.Notes[i];
                if (ne.Week != wk.Id) continue;
                Button rb = Theme.ActionButton(ne.Type + " ↗", Theme.Card, Theme.Border, Theme.BlueText, 9, 4, 10.5);
                rb.Margin = new Thickness(0, 0, 6, 4);
                NoteEntry capNe = ne;
                rb.Click += delegate
                {
                    if (capNe.IsUrl) TrackerEngine.OpenUrl(Catalog.WebBase + capNe.Target);
                    else OpenDocInApp(capNe.Target);
                };
                resRow.Children.Add(rb);
            }
            Button wkWebBtn = Theme.ActionButton("Full " + wk.Id + " Page ↗", Theme.Card, Theme.Border, Theme.Text, 9, 4, 10.5);
            wkWebBtn.Margin = new Thickness(0, 0, 6, 4);
            wkWebBtn.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "detail.html?week=" + wk.Id); };
            resRow.Children.Add(wkWebBtn);
            vs.Children.Add(resRow);

            if (carriedVids.Count > 0)
            {
                vs.Children.Add(new TextBlock { Text = "CARRIED FORWARD FROM EARLIER DAYS (" + carriedVids.Count + " — ZERO SKIP, WATCH FIRST!)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(0, 2, 0, 6) });
                for (int i = 0; i < carriedVids.Count; i++)
                {
                    VideoItem v = carriedVids[i];
                    Border vr = new Border { Background = Theme.BrushArgb(255, 42, 32, 14), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 10, 8), Margin = new Thickness(0, 0, 0, 6) };
                    Grid vg = new Grid();
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    CheckBox vcb = new CheckBox { IsChecked = false, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 11, 0), Cursor = Cursors.Hand };
                    VideoItem capV = v;
                    vcb.Click += delegate
                    {
                        bool target = (vcb.IsChecked == true);
                        if (!Theme.ConfirmToggle(capV.Title, target)) { vcb.IsChecked = !target; return; }
                        _eng.ToggleVideo(capV);
                    };
                    vg.Children.Add(vcb);

                    StackPanel vl = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
                    vl.Children.Add(new TextBlock { Text = "CARRIED  ·  " + v.Topic.ToUpperInvariant() + "  ·  " + v.Label, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn });
                    vl.Children.Add(new TextBlock { Text = v.Title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap });
                    vl.MouseLeftButtonUp += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    Grid.SetColumn(vl, 1);
                    vg.Children.Add(vl);

                    Button wBtn = Theme.ActionButton("Catch Up ↗", Theme.Card, Theme.Warn, Theme.Warn, 11, 5, 11);
                    wBtn.VerticalAlignment = VerticalAlignment.Center;
                    wBtn.Margin = new Thickness(8, 0, 0, 0);
                    wBtn.Click += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    Grid.SetColumn(wBtn, 2);
                    vg.Children.Add(wBtn);

                    vr.Child = vg;
                    vs.Children.Add(vr);
                }
                if (dayVids.Count > 0)
                    vs.Children.Add(new TextBlock { Text = "TODAY'S SCHEDULED QUEUE", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 6, 0, 5) });
            }

            if (dayVids.Count == 0 && carriedVids.Count == 0)
            {
                vs.Children.Add(new TextBlock { Text = "No videos scheduled for this day — focus on labs, mocks & review!", FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 4, 0, 2) });
            }
            else
            {
                for (int i = 0; i < dayVids.Count; i++)
                {
                    VideoItem v = dayVids[i];
                    bool watched = _eng.IsVideoWatched(v);
                    Border vr = new Border { Background = watched ? Theme.GreenBg : Theme.PanelSoft, BorderBrush = watched ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 10, 8), Margin = new Thickness(0, 0, 0, 6) };
                    Grid vg = new Grid();
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    CheckBox vcb = new CheckBox { IsChecked = watched, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 11, 0), Cursor = Cursors.Hand };
                    VideoItem capV = v;
                    vcb.Click += delegate
                    {
                        bool target = (vcb.IsChecked == true);
                        if (!Theme.ConfirmToggle(capV.Title, target)) { vcb.IsChecked = !target; return; }
                        _eng.ToggleVideo(capV);
                    };
                    vg.Children.Add(vcb);

                    StackPanel vl = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
                    vl.Children.Add(new TextBlock { Text = v.Topic.ToUpperInvariant() + "  ·  " + v.Label, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = watched ? Theme.GreenText : Theme.Muted });
                    vl.Children.Add(new TextBlock { Text = v.Title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = watched ? Theme.GreenText : Theme.BlueText, TextWrapping = TextWrapping.Wrap });
                    vl.MouseLeftButtonUp += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    Grid.SetColumn(vl, 1);
                    vg.Children.Add(vl);

                    Button wBtn = Theme.ActionButton(watched ? "Rewatch ↗" : "Watch ↗",
                        watched ? Theme.GreenBg : Theme.BlueBg,
                        watched ? Theme.GreenBorder : Theme.BlueBorder,
                        watched ? Theme.GreenText : Theme.BlueText, 11, 5, 11);
                    wBtn.VerticalAlignment = VerticalAlignment.Center;
                    wBtn.Margin = new Thickness(8, 0, 0, 0);
                    wBtn.Click += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    Grid.SetColumn(wBtn, 2);
                    vg.Children.Add(wBtn);

                    vr.Child = vg;
                    vs.Children.Add(vr);
                }
            }
            vidBox.Child = vs;
            sp.Children.Add(vidBox);

            // Day-Wise Pillars: Hands-On Lab | Revision | English & Speaking (Duolingo)
            DailyLog viewLog = _eng.EnsureLogForDate(viewDate);
            DayExtras ex = _eng.GetDayExtras(wk, _viewDayIdx);
            int engStreak = _eng.EnglishStreak();
            Grid pillars = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            pillars.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pillars.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pillars.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Card 1: Lab
            Border labCard = BuildPillarCard(
                "HANDS-ON LAB  ·  " + ex.LabSlot, ex.LabTitle, ex.LabTask, viewLog.LabDone, Theme.Sky,
                delegate(bool v) { viewLog.LabDone = v; _eng.SaveState(); },
                ex.LabUrl.StartsWith("app:") ? "Open Lab" : "Open Lab ↗", ex.LabUrl, null, null);
            labCard.Margin = new Thickness(0, 0, 6, 0);
            Grid.SetColumn(labCard, 0);
            pillars.Children.Add(labCard);

            // Card 2: Revision
            Border revCard = BuildPillarCard(
                "REVISION  ·  " + ex.RevSlot, ex.RevTitle, ex.RevTask, viewLog.RevDone, Theme.Indigo,
                delegate(bool v) { viewLog.RevDone = v; _eng.SaveState(); },
                "Q&A Bank", ex.RevQuizUrl, "Recap Plan", ex.RevUrl);
            revCard.Margin = new Thickness(3, 0, 3, 0);
            Grid.SetColumn(revCard, 1);
            pillars.Children.Add(revCard);

            // Card 3: English & Communication
            Border engCard = BuildPillarCard(
                "ENGLISH & SPEAKING  ·  STREAK: " + engStreak + "D", "15m Duolingo + 5m Explain Aloud", ex.EngPrompt, viewLog.EnglishDone, Theme.Warn,
                delegate(bool v) { viewLog.EnglishDone = v; _eng.SaveState(); },
                "Duolingo ↗", "https://www.duolingo.com/", "Interview Hooks", "doc:01-Roadmap/interview-memory-short-notes.md");
            engCard.Margin = new Thickness(6, 0, 0, 0);
            Grid.SetColumn(engCard, 2);
            pillars.Children.Add(engCard);
            sp.Children.Add(pillars);

            // Today's 3-Question Snap Check (direct from 770-Q&A Bank)
            List<QaItem> snapQs = _eng.GetTodaySnapQuestions(wk, _viewDayIdx, 3);
            if (snapQs.Count > 0)
            {
                Border qBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Indigo, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
                StackPanel qs = new StackPanel();
                Grid qh = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                qh.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                qh.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                qh.Children.Add(new TextBlock { Text = "DAILY 3-QUESTION SNAP CHECK  ·  FROM COMPLETED/STARTED TOPICS: " + string.Join(", ", _eng.GetUnlockedQaTopics().ToArray()).ToUpperInvariant(), FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
                Button allQaBtn = Theme.ActionButton("Open Full " + _eng.TotalQaCount() + " Q&A Bank →", Theme.Card, Theme.Border, Theme.Sky, 10, 4, 10.5);
                allQaBtn.Click += delegate { _activeTab = "qa"; RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); };
                Grid.SetColumn(allQaBtn, 1);
                qh.Children.Add(allQaBtn);
                qs.Children.Add(qh);

                for (int i = 0; i < snapQs.Count; i++)
                {
                    qs.Children.Add(BuildQaCard(snapQs[i], false));
                }
                qBox.Child = qs;
                sp.Children.Add(qBox);
            }

            // Task Checklist Card
            Border listBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel ls = new StackPanel();
            ls.Children.Add(new TextBlock { Text = "TODAY'S ACTION CHECKLIST (ZERO-SKIP · UNFINISHED TASKS CARRY FORWARD)", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 10) });

            for (int i = 0; i < log.Tasks.Count; i++)
            {
                DailyTask t = log.Tasks[i];
                Border row = new Border { Background = t.Done ? Theme.GreenBg : Theme.PanelSoft, BorderBrush = t.Done ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 9, 10, 9), Margin = new Thickness(0, 0, 0, 7) };
                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                CheckBox cb = new CheckBox { IsChecked = t.Done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 11, 0), Cursor = Cursors.Hand };
                DailyTask cap = t;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Text, target)) { cb.IsChecked = !target; return; }
                    cap.Done = target;
                    _eng.SaveState();
                };
                rg.Children.Add(cb);

                StackPanel tl = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                if (!string.IsNullOrEmpty(t.Slot))
                {
                    tl.Children.Add(new TextBlock { Text = t.Slot, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = t.Done ? Theme.GreenText : Theme.Sky });
                }
                tl.Children.Add(new TextBlock { Text = t.Text, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = t.Done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap, TextDecorations = t.Done ? TextDecorations.Strikethrough : null });
                Grid.SetColumn(tl, 1);
                rg.Children.Add(tl);

                Button del = Theme.ActionButton("✕", Theme.BrushArgb(70, 30, 41, 59), Theme.Border, Theme.Muted, 7, 3, 10.5);
                del.VerticalAlignment = VerticalAlignment.Center;
                del.Click += delegate
                {
                    if (!Theme.ConfirmDelete(cap.Text)) return;
                    log.Tasks.Remove(cap);
                    _eng.SaveState();
                };
                Grid.SetColumn(del, 2);
                rg.Children.Add(del);

                row.Child = rg;
                ls.Children.Add(row);
            }

            // Add custom task row
            Grid addRow = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBox slotIn = new TextBox { Text = "Extra", Background = Theme.PanelSoft, Foreground = Theme.Sky, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(8, 6, 8, 6), FontSize = 12, Margin = new Thickness(0, 0, 6, 0), CaretBrush = Theme.Sky };
            TextBox taskIn = new TextBox { Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(10, 6, 10, 6), FontSize = 12.5, Margin = new Thickness(0, 0, 7, 0), CaretBrush = Theme.Sky };
            Grid.SetColumn(taskIn, 1);
            Button addBtn = Theme.ActionButton("+ Add Task", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 12, 6, 12);
            addBtn.Click += delegate
            {
                string txt = taskIn.Text.Trim();
                if (string.IsNullOrEmpty(txt)) return;
                log.Tasks.Add(new DailyTask { Id = Guid.NewGuid().ToString("N").Substring(0, 6), Slot = slotIn.Text.Trim(), Text = txt, Done = false });
                _eng.SaveState();
            };
            taskIn.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) addBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            };
            Grid.SetColumn(addBtn, 2);
            addRow.Children.Add(slotIn);
            addRow.Children.Add(taskIn);
            addRow.Children.Add(addBtn);
            ls.Children.Add(addRow);
            listBox.Child = ls;
            sp.Children.Add(listBox);

            // Daily 60-Second Log Note
            Border noteBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel ns = new StackPanel();
            ns.Children.Add(new TextBlock { Text = "60-SECOND DAILY WIN / FOCUS LOG  (" + TrackerEngine.TodayKey() + ")", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 7) });
            TextBox noteIn = new TextBox { Text = log.Note, AcceptsReturn = true, Height = 64, TextWrapping = TextWrapping.Wrap, Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(10, 8, 10, 8), FontSize = 12.5, CaretBrush = Theme.Sky };
            ns.Children.Add(noteIn);
            StackPanel nBar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
            TextBlock savedLbl = new TextBlock { FontSize = 11.5, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            Button saveNoteBtn = Theme.ActionButton("Save Daily Log", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 6, 11.5);
            saveNoteBtn.Click += delegate
            {
                log.Note = noteIn.Text.Trim();
                _eng.SaveState();
                savedLbl.Text = "Saved to progress.json!";
            };
            nBar.Children.Add(saveNoteBtn);
            nBar.Children.Add(savedLbl);
            Button openLab = Theme.ActionButton("Open Phase 1 Labs", Theme.Card, Theme.Border, Theme.Sky, 12, 6, 11.5);
            openLab.Margin = new Thickness(8, 0, 0, 0);
            openLab.Click += delegate { HandleNavTarget("app:labs"); };
            nBar.Children.Add(openLab);
            ns.Children.Add(nBar);
            noteBox.Child = ns;
            sp.Children.Add(noteBox);

            return sp;
        }

        private Border BuildPillarCard(string eyebrow, string title, string desc, bool done, MediaBrush accent, Action<bool> onToggle, string btn1Txt, string btn1Url, string btn2Txt, string btn2Url)
        {
            Border b = new Border
            {
                Background = done ? Theme.GreenBg : Theme.Panel,
                BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12)
            };
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0), Cursor = Cursors.Hand };
            cb.Click += delegate
            {
                bool target = (cb.IsChecked == true);
                if (!Theme.ConfirmToggle(title, target)) { cb.IsChecked = !target; return; }
                onToggle(target);
            };
            top.Children.Add(cb);
            TextBlock eb = new TextBlock { Text = eyebrow, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : accent, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
            Grid.SetColumn(eb, 1);
            top.Children.Add(eb);
            Grid.SetRow(top, 0);
            g.Children.Add(top);

            StackPanel mid = new StackPanel { Margin = new Thickness(0, 7, 0, 10) };
            mid.Children.Add(new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap });
            mid.Children.Add(new TextBlock { Text = desc, FontSize = 11.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
            Grid.SetRow(mid, 1);
            g.Children.Add(mid);

            WrapPanel btns = new WrapPanel();
            Button b1 = Theme.ActionButton(btn1Txt, done ? Theme.GreenBg : Theme.BlueBg, done ? Theme.GreenBorder : Theme.BlueBorder, done ? Theme.GreenText : Theme.BlueText, 9, 4, 10.5);
            b1.Margin = new Thickness(0, 0, 6, 4);
            b1.Click += delegate { HandleNavTarget(btn1Url); };
            btns.Children.Add(b1);
            if (!string.IsNullOrEmpty(btn2Txt) && !string.IsNullOrEmpty(btn2Url))
            {
                Button b2 = Theme.ActionButton(btn2Txt, Theme.Card, Theme.Border, Theme.Text, 9, 4, 10.5);
                b2.Margin = new Thickness(0, 0, 0, 4);
                b2.Click += delegate { HandleNavTarget(btn2Url); };
                btns.Children.Add(b2);
            }
            Grid.SetRow(btns, 2);
            g.Children.Add(btns);

            b.Child = g;
            return b;
        }

        private Border TimeBlockPill(string time, string desc, MediaBrush bg, MediaBrush bd, MediaBrush fg)
        {
            Border b = new Border { Background = bg, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 0, 7, 5) };
            StackPanel p = new StackPanel();
            p.Children.Add(new TextBlock { Text = time, FontSize = 10, FontWeight = FontWeights.ExtraBold, Foreground = fg });
            p.Children.Add(new TextBlock { Text = desc, FontSize = 10.5, Foreground = Theme.Text });
            b.Child = p;
            return b;
        }

        private UIElement BuildOverview(WeekDef wk)
        {
            StackPanel sp = new StackPanel();

            // Active Week hero card
            Border aw = new Border();
            aw.Background = Theme.BrushArgb(255, 16, 30, 52);
            aw.BorderBrush = Theme.BlueBorder;
            aw.BorderThickness = new Thickness(1);
            aw.CornerRadius = new CornerRadius(14);
            aw.Padding = new Thickness(18, 15, 18, 15);
            aw.Margin = new Thickness(0, 0, 0, 12);

            StackPanel aws = new StackPanel();
            aws.Children.Add(new TextBlock { Text = "ACTIVE WEEK · " + wk.Id + " (" + wk.Phase + ")   ·   " + wk.Dates, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Green });
            aws.Children.Add(new TextBlock { Text = wk.Title, FontSize = 18, FontWeight = FontWeights.Bold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 2) });
            aws.Children.Add(new TextBlock { Text = "Exit Gate: " + wk.Gate + "   ·   Slots: Mon–Fri 08–10 AM · Sat–Sun 08–10 AM & 08–11 PM", FontSize = 12, Foreground = Theme.Muted });

            WrapPanel wkSkills = new WrapPanel { Margin = new Thickness(0, 11, 0, 12) };
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!sk.WeekIds.Contains(wk.Id)) continue;
                string lbl;
                string st = _eng.GetSkillState(sk, out lbl);
                Button chip = Theme.ActionButton(
                    sk.Name + (!string.IsNullOrEmpty(lbl) ? " (" + lbl + ")" : ""),
                    st == "done" ? Theme.GreenBg : (st == "in-progress" ? Theme.BlueBg : Theme.Card),
                    st == "done" ? Theme.GreenBorder : (st == "in-progress" ? Theme.BlueBorder : Theme.Border),
                    st == "done" ? Theme.GreenText : (st == "in-progress" ? Theme.BlueText : Theme.Text),
                    12, 6, 12);
                chip.Margin = new Thickness(0, 0, 8, 6);
                SkillDef cap = sk;
                chip.Click += delegate
                {
                    string curLbl;
                    bool markDone = (_eng.GetSkillState(cap, out curLbl) != "done");
                    if (!Theme.ConfirmToggle(cap.Name, markDone)) return;
                    _eng.ToggleSkill(cap);
                };
                wkSkills.Children.Add(chip);
            }
            aws.Children.Add(wkSkills);

            WrapPanel quick = new WrapPanel();
            AddQuickBtn(quick, "Open " + wk.Id + " Web ↗", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, Catalog.WebBase + "detail.html?week=" + wk.Id);
            AddQuickBtn(quick, "Phase 1 Local Labs ($0)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, "app:labs");
            AddQuickBtn(quick, "Install & Fixes ↗", Theme.Card, Theme.Danger, Theme.Danger, Catalog.WebBase + "troubleshooting-guide.html");
            AddQuickBtn(quick, "Hours & Dates Audit", Theme.Card, Theme.Warn, Theme.Warn, "app:audit");
            AddQuickBtn(quick, "Spaced Recap Plan", Theme.Card, Theme.Indigo, Theme.Indigo, "app:recap");
            AddQuickBtn(quick, "Video Audit (127)", Theme.Card, Theme.Border, Theme.Text, "doc:01-Roadmap/video-duration-audit.md");
            Button openDir = Theme.ActionButton("Open Repo Folder", Theme.Card, Theme.Border, Theme.Text, 11, 6, 11.5);
            openDir.Click += delegate { TrackerEngine.OpenUrl(_eng.RepoRoot); };
            quick.Children.Add(openDir);
            aws.Children.Add(quick);
            aw.Child = aws;
            sp.Children.Add(aw);

            // Certs + Syllabus tracker row
            Grid mid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border certBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 6, 0) };
            StackPanel cs = new StackPanel();
            cs.Children.Add(new TextBlock { Text = "CERTIFICATION TARGETS", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 10) });
            UniformGrid cg = new UniformGrid { Columns = 2 };
            cg.Children.Add(CertCard("Microsoft AZ-104", "Sun Feb 21, 2027 (W08)", TrackerEngine.DaysUntil("2027-02-21") + " days", Theme.Sky));
            cg.Children.Add(CertCard("CKA (Kubernetes)", "Sun Apr 11, 2027 (W15)", TrackerEngine.DaysUntil("2027-04-11") + " days", Theme.Green));
            cg.Children.Add(CertCard("AWS SAA-C03 (Opt)", "Sun May 23, 2027 (W21)", TrackerEngine.DaysUntil("2027-05-23") + " days", Theme.Warn));
            cg.Children.Add(CertCard("OpenShift EX280 (Opt)", "Sun Dec 26, 2027+ (W48)", TrackerEngine.DaysUntil("2027-12-26") + " days", Theme.Danger));
            cs.Children.Add(cg);
            certBox.Child = cs;
            Grid.SetColumn(certBox, 0);
            mid.Children.Add(certBox);

            Border sylBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(6, 0, 0, 0) };
            StackPanel ss = new StackPanel();
            ss.Children.Add(new TextBlock { Text = "LIVE REPO PROGRESS", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 8) });
            double sPct = _eng.Repo.SyllabusTotal > 0 ? (_eng.Repo.SyllabusDone * 100.0 / _eng.Repo.SyllabusTotal) : 0;
            ss.Children.Add(new TextBlock { Text = "Syllabus Checkboxes: " + _eng.Repo.SyllabusDone + " / " + _eng.Repo.SyllabusTotal, FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Theme.Text });
            Border spb = Theme.ProgressBar(sPct, Theme.Green, 8);
            spb.Margin = new Thickness(0, 6, 0, 10);
            ss.Children.Add(spb);
            ss.Children.Add(new TextBlock { Text = "Logged Notes & Trackers: " + _eng.Repo.Notes.Count, FontSize = 12.5, Foreground = Theme.BlueText });
            ss.Children.Add(new TextBlock { Text = "Git: " + _eng.Repo.GitSummary, FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 4, 0, 10) });
            Button openSyl = Theme.ActionButton("Read syllabus-tracker.md", Theme.Card, Theme.Border, Theme.Sky, 11, 6, 11.5);
            openSyl.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            openSyl.Click += delegate { OpenDocInApp("01-Roadmap/syllabus-tracker.md"); };
            ss.Children.Add(openSyl);
            sylBox.Child = ss;
            Grid.SetColumn(sylBox, 1);
            mid.Children.Add(sylBox);
            sp.Children.Add(mid);

            return sp;
        }

        private void HandleNavTarget(string target)
        {
            if (string.IsNullOrEmpty(target)) return;
            if (target.StartsWith("app:qa:"))
            {
                _qaTopic = target.Substring(7);
                _qaOrder = null;
                _activeTab = "qa";
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                return;
            }
            if (target.StartsWith("app:"))
            {
                _activeTab = target.Substring(4);
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                return;
            }
            if (target.StartsWith("doc:"))
            {
                OpenDocInApp(target.Substring(4));
                return;
            }
            TrackerEngine.OpenUrl(target);
        }

        private void AddQuickBtn(WrapPanel host, string text, MediaBrush bg, MediaBrush bd, MediaBrush fg, string url)
        {
            Button b = Theme.ActionButton(text, bg, bd, fg, 11, 6, 11.5);
            b.Margin = new Thickness(0, 0, 7, 6);
            b.Click += delegate { HandleNavTarget(url); };
            host.Children.Add(b);
        }

        private Border CertCard(string name, string dateTxt, string daysTxt, MediaBrush accent)
        {
            Border b = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(11, 9, 11, 9), Margin = new Thickness(0, 0, 7, 7) };
            StackPanel s = new StackPanel();
            s.Children.Add(new TextBlock { Text = name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
            s.Children.Add(new TextBlock { Text = daysTxt, FontSize = 17, FontWeight = FontWeights.ExtraBold, Foreground = accent, Margin = new Thickness(0, 2, 0, 1) });
            s.Children.Add(new TextBlock { Text = dateTxt, FontSize = 10.5, Foreground = Theme.Muted });
            b.Child = s;
            return b;
        }

        private UIElement BuildSkills()
        {
            StackPanel sp = new StackPanel();
            StackPanel filt = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            string[][] opts = new string[][] {
                new string[] { "all", "All (35)" },
                new string[] { "done", "Done (Green)" },
                new string[] { "in-progress", "In Progress (Blue)" },
                new string[] { "pending", "Pending" }
            };
            for (int i = 0; i < opts.Length; i++)
            {
                string fv = opts[i][0];
                bool act = (_skillFilter == fv);
                Button fb = Theme.ActionButton(opts[i][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 11, 5, 11.5);
                fb.Margin = new Thickness(0, 0, 6, 0);
                fb.Click += delegate { _skillFilter = fv; RenderActiveTab(_eng.CurrentWeek()); };
                filt.Children.Add(fb);
            }
            TextBlock hint = new TextBlock { Text = "  Click a card to toggle Done (Green). Click ↗ to open web page.", FontSize = 11.5, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
            filt.Children.Add(hint);
            sp.Children.Add(filt);

            WrapPanel grid = new WrapPanel();
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                string lbl;
                string st = _eng.GetSkillState(sk, out lbl);
                if (_skillFilter != "all" && st != _skillFilter) continue;

                Border card = new Border();
                card.Width = 255;
                card.Margin = new Thickness(0, 0, 9, 9);
                card.CornerRadius = new CornerRadius(11);
                card.BorderThickness = new Thickness(1);
                card.Padding = new Thickness(12, 10, 10, 10);
                card.Cursor = Cursors.Hand;
                if (st == "done") { card.Background = Theme.GreenBg; card.BorderBrush = Theme.GreenBorder; }
                else if (st == "in-progress") { card.Background = Theme.BlueBg; card.BorderBrush = Theme.BlueBorder; }
                else { card.Background = Theme.Panel; card.BorderBrush = Theme.Border; }

                Grid cg = new Grid();
                cg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                cg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel left = new StackPanel();
                string pill = !string.IsNullOrEmpty(lbl) ? "  [" + lbl + "]" : "";
                left.Children.Add(new TextBlock { Text = sk.Name + pill, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = (st == "done") ? Theme.GreenText : (st == "in-progress" ? Theme.BlueText : Theme.Text), TextWrapping = TextWrapping.Wrap });
                left.Children.Add(new TextBlock { Text = sk.Category + " · " + sk.WeeksText, FontSize = 10.5, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
                cg.Children.Add(left);

                Button webBtn = Theme.ActionButton("↗", Theme.BrushArgb(80, 7, 11, 20), Theme.Border, Theme.Sky, 7, 3, 11);
                webBtn.VerticalAlignment = VerticalAlignment.Center;
                SkillDef cap = sk;
                webBtn.Click += delegate(object s, RoutedEventArgs e)
                {
                    e.Handled = true;
                    TrackerEngine.OpenUrl(Catalog.WebBase + "detail.html?topic=" + cap.Slug);
                };
                Grid.SetColumn(webBtn, 1);
                cg.Children.Add(webBtn);

                card.Child = cg;
                card.MouseLeftButtonUp += delegate
                {
                    string curLbl;
                    bool markDone = (_eng.GetSkillState(cap, out curLbl) != "done");
                    if (!Theme.ConfirmToggle(cap.Name, markDone)) return;
                    _eng.ToggleSkill(cap);
                };
                grid.Children.Add(card);
            }
            sp.Children.Add(grid);
            return sp;
        }

        private UIElement BuildWeeks()
        {
            StackPanel sp = new StackPanel();
            TextBox search = new TextBox { Text = _weekQuery, Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(10, 7, 10, 7), FontSize = 12.5, Margin = new Thickness(0, 0, 0, 10), CaretBrush = Theme.Sky };
            search.TextChanged += delegate { _weekQuery = search.Text.Trim().ToLowerInvariant(); RenderActiveTab(_eng.CurrentWeek()); };
            // Put placeholder header
            StackPanel srow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            srow.Children.Add(new TextBlock { Text = "Filter weeks (e.g. W01, Azure, CKA, OpenShift):  ", FontSize = 12, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center });
            search.Width = 280; search.Margin = new Thickness(0);
            srow.Children.Add(search);
            sp.Children.Add(srow);

            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                WeekDef wk = Catalog.Weeks[i];
                string hay = (wk.Id + " " + wk.Phase + " " + wk.Title + " " + wk.Gate + " " + wk.Dates).ToLowerInvariant();
                if (!string.IsNullOrEmpty(_weekQuery) && !hay.Contains(_weekQuery)) continue;
                bool done = false;
                _eng.State.Weeks.TryGetValue(wk.Id, out done);

                Border row = new Border();
                row.Background = done ? Theme.GreenBg : Theme.Panel;
                row.BorderBrush = done ? Theme.GreenBorder : Theme.Border;
                row.BorderThickness = new Thickness(1);
                row.CornerRadius = new CornerRadius(10);
                row.Padding = new Thickness(12, 9, 12, 9);
                row.Margin = new Thickness(0, 0, 0, 6);

                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0), Cursor = Cursors.Hand };
                WeekDef cap = wk;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Id + " · " + cap.Title, target)) { cb.IsChecked = !target; return; }
                    _eng.State.Weeks[cap.Id] = target;
                    _eng.SaveState();
                };
                rg.Children.Add(cb);

                StackPanel info = new StackPanel();
                info.Children.Add(new TextBlock { Text = wk.Id + " (" + wk.Phase + ") · " + wk.Title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = done ? Theme.GreenText : Theme.Text });
                info.Children.Add(new TextBlock { Text = wk.Dates + "   ·   Gate: " + wk.Gate, FontSize = 11, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
                Grid.SetColumn(info, 1);
                rg.Children.Add(info);

                Button ob = Theme.ActionButton("Open " + wk.Id + " ↗", Theme.Card, Theme.Border, Theme.Sky, 10, 5, 11);
                ob.VerticalAlignment = VerticalAlignment.Center;
                ob.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "detail.html?week=" + cap.Id); };
                Grid.SetColumn(ob, 2);
                rg.Children.Add(ob);

                row.Child = rg;
                sp.Children.Add(row);
            }
            return sp;
        }

        private UIElement BuildProjects()
        {
            WrapPanel grid = new WrapPanel();
            for (int i = 0; i < Catalog.Projects.Count; i++)
            {
                ProjectDef pr = Catalog.Projects[i];
                bool done = false;
                _eng.State.Projects.TryGetValue(pr.Id, out done);

                Border card = new Border();
                card.Width = 340;
                card.Margin = new Thickness(0, 0, 10, 10);
                card.Background = done ? Theme.GreenBg : Theme.Panel;
                card.BorderBrush = done ? Theme.GreenBorder : Theme.Border;
                card.BorderThickness = new Thickness(1);
                card.CornerRadius = new CornerRadius(11);
                card.Padding = new Thickness(13, 11, 13, 11);
                card.Cursor = Cursors.Hand;

                StackPanel info = new StackPanel();
                info.Children.Add(new TextBlock { Text = (done ? "✓ " : "○ ") + pr.Id + " · " + pr.Group + " (" + pr.Week + ")", FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : Theme.Sky });
                info.Children.Add(new TextBlock { Text = pr.Title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, Margin = new Thickness(0, 3, 0, 0), TextWrapping = TextWrapping.Wrap });
                card.Child = info;
                ProjectDef cap = pr;
                card.MouseLeftButtonUp += delegate
                {
                    bool cur;
                    _eng.State.Projects.TryGetValue(cap.Id, out cur);
                    bool markDone = !cur;
                    if (!Theme.ConfirmToggle(cap.Id + " · " + cap.Title, markDone)) return;
                    _eng.State.Projects[cap.Id] = markDone;
                    _eng.SaveState();
                };
                grid.Children.Add(card);
            }
            return grid;
        }

        private Border BuildQaCard(QaItem q, bool startOpen)
        {
            bool mastered = _eng.IsQaMastered(q);
            Border card = new Border
            {
                Background = mastered ? Theme.GreenBg : Theme.PanelSoft,
                BorderBrush = mastered ? Theme.GreenBorder : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 0, 0, 7)
            };
            StackPanel cs = new StackPanel();
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            CheckBox cb = new CheckBox { IsChecked = mastered, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2, 10, 0), Cursor = Cursors.Hand, ToolTip = "Mark Mastered" };
            QaItem capQ = q;
            cb.Click += delegate
            {
                bool target = (cb.IsChecked == true);
                if (!Theme.ConfirmToggle(capQ.Topic.ToUpperInvariant() + " Q#" + (capQ.Index + 1) + ": " + capQ.Question, target)) { cb.IsChecked = !target; return; }
                _eng.ToggleQa(capQ);
            };
            top.Children.Add(cb);

            StackPanel ql = new StackPanel();
            ql.Children.Add(new TextBlock { Text = q.Topic.ToUpperInvariant() + "  ·  Q#" + (q.Index + 1) + (mastered ? "  ·  MASTERED" : ""), FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = mastered ? Theme.GreenText : Theme.Muted });
            ql.Children.Add(new TextBlock { Text = q.Question, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = mastered ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 1, 0, 0) });
            Grid.SetColumn(ql, 1);
            top.Children.Add(ql);

            Border ansBox = new Border
            {
                Visibility = startOpen ? Visibility.Visible : Visibility.Collapsed,
                Background = Theme.BrushArgb(90, 52, 211, 153),
                BorderBrush = Theme.Green,
                BorderThickness = new Thickness(3, 0, 0, 0),
                CornerRadius = new CornerRadius(0, 6, 6, 0),
                Padding = new Thickness(10, 7, 10, 7),
                Margin = new Thickness(26, 7, 0, 2)
            };
            ansBox.Child = new TextBlock { Text = q.Answer, FontSize = 12, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap };

            Button revBtn = Theme.ActionButton(startOpen ? "Hide" : "Answer", Theme.Card, Theme.Border, Theme.Sky, 9, 4, 10.5);
            revBtn.VerticalAlignment = VerticalAlignment.Top;
            revBtn.Margin = new Thickness(8, 0, 0, 0);
            revBtn.Click += delegate
            {
                bool open = (ansBox.Visibility == Visibility.Visible);
                ansBox.Visibility = open ? Visibility.Collapsed : Visibility.Visible;
                revBtn.Content = open ? "Answer" : "Hide";
            };
            Grid.SetColumn(revBtn, 2);
            top.Children.Add(revBtn);

            cs.Children.Add(top);
            cs.Children.Add(ansBox);
            card.Child = cs;
            return card;
        }

        private UIElement BuildQaBank()
        {
            StackPanel sp = new StackPanel();
            Border bar = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 11, 14, 11), Margin = new Thickness(0, 0, 0, 12) };
            WrapPanel wp = new WrapPanel();

            List<string> unlockedTopics = _eng.GetUnlockedQaTopics();
            CheckBox onlyDoneCb = new CheckBox { Content = " Completed / Started topics only (" + unlockedTopics.Count + " of 35)", IsChecked = _qaCompletedOnly, Foreground = Theme.GreenText, FontSize = 11.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 4), Cursor = Cursors.Hand };
            onlyDoneCb.Click += delegate
            {
                _qaCompletedOnly = (onlyDoneCb.IsChecked == true);
                _qaTopic = "all";
                _qaOrder = null;
                RenderActiveTab(_eng.CurrentWeek());
            };
            wp.Children.Add(onlyDoneCb);

            ComboBox topicBox = new ComboBox { Width = 165, Margin = new Thickness(0, 0, 8, 4), FontSize = 12 };
            topicBox.Items.Add("all");
            IEnumerable<string> topicKeys = _qaCompletedOnly ? unlockedTopics.OrderBy(k => k) : _eng.Repo.QaByTopic.Keys.OrderBy(k => k);
            foreach (string key in topicKeys) topicBox.Items.Add(key);
            if (!topicBox.Items.Contains(_qaTopic)) _qaTopic = "all";
            topicBox.SelectedItem = _qaTopic;
            topicBox.SelectionChanged += delegate
            {
                if (topicBox.SelectedItem != null)
                {
                    _qaTopic = topicBox.SelectedItem.ToString();
                    _qaOrder = null;
                    RenderActiveTab(_eng.CurrentWeek());
                }
            };
            wp.Children.Add(topicBox);

            TextBox srch = new TextBox { Text = _qaQuery, Width = 240, Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(9, 5, 9, 5), FontSize = 12, Margin = new Thickness(0, 0, 8, 4), CaretBrush = Theme.Sky };
            srch.TextChanged += delegate { _qaQuery = srch.Text.Trim().ToLowerInvariant(); RenderActiveTab(_eng.CurrentWeek()); };
            wp.Children.Add(srch);

            Button expBtn = Theme.ActionButton(_qaExpandAll ? "Hide All Answers" : "Reveal All Answers", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 10, 5, 11);
            expBtn.Margin = new Thickness(0, 0, 6, 4);
            expBtn.Click += delegate { _qaExpandAll = !_qaExpandAll; RenderActiveTab(_eng.CurrentWeek()); };
            wp.Children.Add(expBtn);

            Button shufBtn = Theme.ActionButton("Shuffle", Theme.Card, Theme.Border, Theme.Warn, 10, 5, 11);
            shufBtn.Margin = new Thickness(0, 0, 10, 4);
            shufBtn.Click += delegate
            {
                List<QaItem> pool = GetFilteredQaPool();
                Random rng = new Random();
                for (int i = pool.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    QaItem tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
                }
                _qaOrder = pool;
                RenderActiveTab(_eng.CurrentWeek());
            };
            wp.Children.Add(shufBtn);

            wp.Children.Add(new TextBlock { Text = "Mastered: " + _eng.MasteredQaCount() + " / " + _eng.TotalQaCount(), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 0, 4) });
            bar.Child = wp;
            sp.Children.Add(bar);

            List<QaItem> items = _qaOrder != null ? _qaOrder : GetFilteredQaPool();
            if (!string.IsNullOrEmpty(_qaQuery))
            {
                items = items.Where(q =>
                    q.Question.ToLowerInvariant().Contains(_qaQuery) ||
                    q.Answer.ToLowerInvariant().Contains(_qaQuery) ||
                    q.Topic.ToLowerInvariant().Contains(_qaQuery)
                ).ToList();
            }

            int showCap = Math.Min(items.Count, 80);
            string emptyMsg = (_qaCompletedOnly && items.Count == 0)
                ? "No questions unlocked yet — complete videos or mark a topic Done in 35 Skills to unlock its Q&As!"
                : ("Showing " + showCap + " of " + items.Count + " questions" + (_qaCompletedOnly ? " (unlocked from your completed/started topics)" : "") + (items.Count > 80 ? " — pick a topic or search to narrow down" : ""));
            sp.Children.Add(new TextBlock
            {
                Text = emptyMsg,
                FontSize = 11.5,
                Foreground = Theme.Muted,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2, 0, 0, 8)
            });
            for (int i = 0; i < showCap; i++)
            {
                sp.Children.Add(BuildQaCard(items[i], _qaExpandAll));
            }
            return sp;
        }

        private List<QaItem> GetFilteredQaPool()
        {
            List<QaItem> pool = new List<QaItem>();
            List<string> unlocked = _eng.GetUnlockedQaTopics();
            if (_qaTopic == "all")
            {
                if (_qaCompletedOnly)
                {
                    for (int i = 0; i < unlocked.Count; i++)
                    {
                        if (_eng.Repo.QaByTopic.ContainsKey(unlocked[i]))
                            pool.AddRange(_eng.Repo.QaByTopic[unlocked[i]]);
                    }
                }
                else
                {
                    foreach (KeyValuePair<string, List<QaItem>> kv in _eng.Repo.QaByTopic) pool.AddRange(kv.Value);
                }
            }
            else if (_eng.Repo.QaByTopic.ContainsKey(_qaTopic))
            {
                if (!_qaCompletedOnly || unlocked.Contains(_qaTopic))
                    pool.AddRange(_eng.Repo.QaByTopic[_qaTopic]);
            }
            return pool;
        }

        private UIElement BuildNotesAndGit()
        {
            StackPanel sp = new StackPanel();

            // Git Sync Card
            Border gc = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel gs = new StackPanel();
            gs.Children.Add(new TextBlock { Text = "GIT SYNC & WINDOWS STARTUP", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 6) });
            gs.Children.Add(new TextBlock { Text = "Latest Commit: " + _eng.Repo.LastCommit, FontSize = 12.5, Foreground = Theme.Text });
            gs.Children.Add(new TextBlock { Text = "Working Tree: " + _eng.Repo.GitSummary, FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 10) });

            TextBlock syncOut = new TextBlock { FontSize = 11.5, Foreground = Theme.GreenText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
            WrapPanel bar = new WrapPanel();
            Button syncBtn = Theme.ActionButton("Commit & Push Notes + Progress to GitHub", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 13, 7, 12);
            syncBtn.Margin = new Thickness(0, 0, 10, 6);
            syncBtn.Click += delegate
            {
                syncBtn.IsEnabled = false;
                syncOut.Text = "Syncing with GitHub…";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    string res = _eng.SyncStudyNotesToGit();
                    Dispatcher.Invoke(new Action(delegate
                    {
                        syncOut.Text = res;
                        syncBtn.IsEnabled = true;
                    }));
                });
            };
            bar.Children.Add(syncBtn);

            Button syncMdBtn = Theme.ActionButton("Sync Trackers Now", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 12, 7, 12);
            syncMdBtn.Margin = new Thickness(0, 0, 10, 6);
            syncMdBtn.ToolTip = "Update Markdown video tables (Pending → Done) & data/week-notes.js from progress.json without pushing";
            syncMdBtn.Click += delegate
            {
                string msg = _eng.SyncMarkdownTrackersFromProgress();
                _eng.RefreshRepo(true);
                syncOut.Text = msg;
            };
            bar.Children.Add(syncMdBtn);

            Button bakBtn = Theme.ActionButton("Backups (" + _eng.BackupCount() + ")", Theme.Card, Theme.Border, Theme.Sky, 11, 7, 11.5);
            bakBtn.Margin = new Thickness(0, 0, 10, 6);
            bakBtn.ToolTip = "Open local 30-day rolling backup folder (desktop-app/backups/)";
            bakBtn.Click += delegate
            {
                try
                {
                    if (!Directory.Exists(_eng.BackupDir)) Directory.CreateDirectory(_eng.BackupDir);
                    TrackerEngine.OpenUrl(_eng.BackupDir);
                }
                catch { }
            };
            bar.Children.Add(bakBtn);

            CheckBox autoCb = new CheckBox { Content = " Start Desktop Widget automatically when Windows boots", IsChecked = TrackerEngine.IsAutoStartEnabled(), Foreground = Theme.Text, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 6), Cursor = Cursors.Hand };
            autoCb.Click += delegate
            {
                try { TrackerEngine.SetAutoStart(autoCb.IsChecked == true); syncOut.Text = (autoCb.IsChecked == true) ? "Startup shortcut enabled!" : "Startup shortcut removed."; }
                catch (Exception ex) { syncOut.Text = "Startup shortcut error: " + ex.Message; }
            };
            bar.Children.Add(autoCb);

            CheckBox remCb = new CheckBox { Content = " Study-slot tray reminders (08:00 / 09:00 / 09:45 / 09:55 & weekends)", IsChecked = _eng.State.SlotReminders, Foreground = Theme.Text, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 6), Cursor = Cursors.Hand };
            remCb.Click += delegate { _eng.State.SlotReminders = (remCb.IsChecked == true); _eng.SaveState(); syncOut.Text = "Reminders " + (_eng.State.SlotReminders ? "enabled." : "muted."); };
            bar.Children.Add(remCb);
            gs.Children.Add(bar);
            gs.Children.Add(syncOut);
            gc.Child = gs;
            sp.Children.Add(gc);

            // Logged Notes List
            sp.Children.Add(new TextBlock { Text = "LOGGED NOTES & LAB LINKS (FROM data/week-notes.js)", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 8) });
            for (int i = 0; i < _eng.Repo.Notes.Count; i++)
            {
                NoteEntry ne = _eng.Repo.Notes[i];
                Border nb = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 7) };
                Grid ng = new Grid();
                ng.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ng.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                StackPanel nl = new StackPanel();
                nl.Children.Add(new TextBlock { Text = ne.Week + "  ·  " + ne.Type, FontSize = 10.5, Foreground = Theme.Sky, FontWeight = FontWeights.Bold });
                nl.Children.Add(new TextBlock { Text = ne.Title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, Margin = new Thickness(0, 2, 0, 0) });
                ng.Children.Add(nl);
                Button op = Theme.ActionButton(ne.IsUrl ? "Open" : "Read In App", Theme.Card, Theme.Border, Theme.Sky, 10, 5, 11);
                NoteEntry cap = ne;
                op.Click += delegate
                {
                    if (cap.IsUrl)
                    {
                        if (cap.Target.StartsWith("labs-phase1")) { _activeTab = "labs"; RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); }
                        else TrackerEngine.OpenUrl(Catalog.WebBase + cap.Target);
                    }
                    else OpenDocInApp(cap.Target);
                };
                Grid.SetColumn(op, 1);
                ng.Children.Add(op);
                nb.Child = ng;
                sp.Children.Add(nb);
            }
            return sp;
        }
    }

    public class AppHost : Application
    {
        public bool IsExiting { get; private set; }
        public bool TimerRunning { get; private set; }
        public string TimerLabel { get; private set; }
        private int _timerSeconds = 60 * 60;
        private int _timerPresetMins = 60;
        private string _lastNotifiedSlot = "";
        public string TimerText
        {
            get
            {
                int m = _timerSeconds / 60;
                int s = _timerSeconds % 60;
                return m.ToString("00") + ":" + s.ToString("00");
            }
        }
        private TrackerEngine _eng;
        private WidgetWindow _widget;
        private DashboardWindow _dash;
        private WinForms.NotifyIcon _tray;
        private FileSystemWatcher _watcher;
        private DispatcherTimer _clock;
        private DispatcherTimer _focusTick;
        private readonly bool _startWidgetOnly;

        public AppHost(bool startWidgetOnly)
        {
            _startWidgetOnly = startWidgetOnly;
            TimerLabel = "Video Block";
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
        }

        public void SetTimer(int mins, string label)
        {
            _timerPresetMins = mins;
            _timerSeconds = mins * 60;
            TimerLabel = label;
            TimerRunning = false;
            if (_widget != null) _widget.Render();
        }

        public void ToggleTimer()
        {
            if (_timerSeconds <= 0) _timerSeconds = _timerPresetMins * 60;
            TimerRunning = !TimerRunning;
            if (_focusTick != null) { if (TimerRunning) _focusTick.Start(); else _focusTick.Stop(); }
            if (_widget != null) _widget.Render();
        }

        public void ResetTimer()
        {
            TimerRunning = false;
            if (_focusTick != null) _focusTick.Stop();
            _timerSeconds = _timerPresetMins * 60;
            if (_widget != null) _widget.Render();
        }

        public void ApplyWidgetScale()
        {
            if (_widget != null) _widget.ApplyScale();
        }

        public void NotifyBalloon(string title, string text)
        {
            try
            {
                if (_tray != null) _tray.ShowBalloonTip(5000, title, text, WinForms.ToolTipIcon.Info);
            }
            catch { }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _eng = new TrackerEngine();
            _widget = new WidgetWindow(_eng, this);
            _dash = new DashboardWindow(_eng, this);

            _eng.Changed += delegate
            {
                Dispatcher.Invoke(new Action(delegate
                {
                    if (_widget != null) _widget.Render();
                    if (_dash != null && _dash.IsVisible) _dash.RefreshAll();
                }));
            };

            BuildTray();
            StartWatcher();

            _focusTick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _focusTick.Tick += delegate
            {
                if (!TimerRunning) return;
                _timerSeconds--;
                if (_timerSeconds <= 0)
                {
                    _timerSeconds = 0;
                    TimerRunning = false;
                    _focusTick.Stop();
                    NotifyBalloon("DevOps 2027 Timer Done!", TimerLabel + " complete — switch to your next block!");
                }
                if (_widget != null && _widget.IsVisible) _widget.Render();
                if (_dash != null && _dash.IsVisible) _dash.RefreshTimerOnly();
            };

            _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _clock.Tick += delegate
            {
                CheckSlotReminders();
                if (_widget != null && _widget.IsVisible) _widget.Render();
                if (_dash != null && _dash.IsVisible) _dash.RefreshClockOnly();
            };
            _clock.Start();

            ShowWidget();
            if (!_startWidgetOnly) ShowDashboard();
        }

        private Icon BuildTrayIcon()
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);
                using (System.Drawing.Drawing2D.LinearGradientBrush bg = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new System.Drawing.Rectangle(0, 0, 32, 32),
                    System.Drawing.Color.FromArgb(15, 23, 42),
                    System.Drawing.Color.FromArgb(30, 41, 59), 45f))
                {
                    g.FillEllipse(bg, 1, 1, 30, 30);
                }
                using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(56, 189, 248), 2.2f))
                {
                    g.DrawEllipse(pen, 2, 2, 28, 28);
                }
                using (System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold))
                using (System.Drawing.SolidBrush tb = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(52, 211, 153)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("27", f, tb, new RectangleF(0, 1, 32, 31), sf);
                }
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        private void BuildTray()
        {
            _tray = new WinForms.NotifyIcon();
            _tray.Icon = BuildTrayIcon();
            _tray.Text = "DevOps 2027 Tracker & Widget";
            _tray.Visible = true;
            _tray.DoubleClick += delegate { ShowDashboard(); };

            WinForms.ContextMenuStrip menu = new WinForms.ContextMenuStrip();
            menu.Items.Add("Open Full Dashboard", null, delegate { ShowDashboard(); });
            menu.Items.Add("Show / Hide Desktop Widget", null, delegate
            {
                if (_widget.IsVisible) _widget.Hide();
                else ShowWidget();
            });
            menu.Items.Add("Refresh Repo Data", null, delegate { _eng.RefreshRepo(true); });
            menu.Items.Add("Open Live Web UI", null, delegate { TrackerEngine.OpenUrl(Catalog.WebBase); });
            menu.Items.Add(new WinForms.ToolStripSeparator());
            menu.Items.Add("Exit Tracker", null, delegate { ExitApp(); });
            _tray.ContextMenuStrip = menu;
        }

        private void StartWatcher()
        {
            try
            {
                _watcher = new FileSystemWatcher(_eng.RepoRoot);
                _watcher.IncludeSubdirectories = true;
                _watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName;
                _watcher.Filter = "*.md";
                FileSystemEventHandler handler = delegate(object s, FileSystemEventArgs args)
                {
                    if (args.FullPath.IndexOf(".git", StringComparison.OrdinalIgnoreCase) >= 0) return;
                    ThreadPool.QueueUserWorkItem(delegate
                    {
                        Thread.Sleep(500);
                        _eng.RefreshRepo(true);
                    });
                };
                _watcher.Changed += handler;
                _watcher.Created += handler;
                _watcher.EnableRaisingEvents = true;
            }
            catch { }
        }

        public void ShowDashboard()
        {
            _dash.RefreshAll();
            if (!_dash.IsVisible) _dash.Show();
            if (_dash.WindowState == WindowState.Minimized) _dash.WindowState = WindowState.Normal;
            _dash.Activate();
        }

        public void ShowWidget()
        {
            _widget.Render();
            if (!_widget.IsVisible) _widget.Show();
            _widget.Activate();
        }

        private void CheckSlotReminders()
        {
            if (!_eng.State.SlotReminders) return;
            DateTime now = DateTime.Now;
            bool isWknd = (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday);
            string hm = now.ToString("HH:mm");
            string key = now.ToString("yyyy-MM-dd_") + hm;
            if (key == _lastNotifiedSlot) return;
            if (hm == "08:00") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 08:00 AM", "Morning study slot started! Open Today's Work."); }
            else if (!isWknd && hm == "09:00") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 09:00 AM", "Switch to Hands-On Lab (45m)!"); }
            else if (!isWknd && hm == "09:45") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 09:45 AM", "Switch to D+1 Active Recall (15m) & log today."); }
            else if (!isWknd && hm == "09:55") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 09:55 AM", "Teardown check: verify $0 cloud resources & lab cleanup!"); }
            else if (isWknd && hm == "20:00") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 08:00 PM", "Weekend evening build sprint started!"); }
            else if (isWknd && hm == "22:30") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 10:30 PM", "Cloud $0 Kill-Switch & Weekly Scorecard time!"); }
        }

        private void ExitApp()
        {
            IsExiting = true;
            if (_focusTick != null) _focusTick.Stop();
            if (_clock != null) _clock.Stop();
            if (_watcher != null) _watcher.Dispose();
            if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
            Shutdown();
        }
    }

    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "DevOps2027Tracker_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("DevOps 2027 Tracker is already running — check your System Tray (near the clock) or Desktop Widget!", "Already Running", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                bool widgetOnly = false;
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--widget", StringComparison.OrdinalIgnoreCase)) widgetOnly = true;
                }
                AppHost app = new AppHost(widgetOnly);
                app.Run();
            }
        }
    }
}
