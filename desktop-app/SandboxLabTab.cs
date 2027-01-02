using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MediaBrush = System.Windows.Media.Brush;
using MediaFontFamily = System.Windows.Media.FontFamily;

namespace DevOps2027Tracker
{
    public class SandboxItem
    {
        public string Id { get; set; }
        public string Kind { get; set; } // "engine", "cli"
        public string Title { get; set; }
        public string Tools { get; set; }
        public string CheckCmd { get; set; }
        public string ScriptBody { get; set; }
    }

    public static class SandboxCatalog
    {
        public static List<SandboxItem> BuildPrereqs()
        {
            return new List<SandboxItem>
            {
                new SandboxItem
                {
                    Id = "docker-engine", Kind = "engine",
                    Title = "Docker Engine + Compose v2", Tools = "docker · compose · containerd",
                    CheckCmd = "command -v docker >/dev/null && docker compose version >/dev/null && echo UP || echo MISS",
                    ScriptBody =
                        "#!/usr/bin/env bash\nset -euo pipefail\n" +
                        "sudo apt-get update && sudo apt-get install -y ca-certificates curl gnupg lsb-release\n" +
                        "sudo install -m 0755 -d /etc/apt/keyrings\n" +
                        "[ -f /etc/apt/keyrings/docker.gpg ] || (curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /etc/apt/keyrings/docker.gpg && sudo chmod a+r /etc/apt/keyrings/docker.gpg)\n" +
                        "echo \"deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo \"$VERSION_CODENAME\") stable\" | sudo tee /etc/apt/sources.list.d/docker.list >/dev/null\n" +
                        "sudo apt-get update && sudo apt-get install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin\n" +
                        "sudo systemctl enable --now docker && sudo usermod -aG docker \"$USER\"\n" +
                        "sudo docker --version && sudo docker compose version\n"
                },
                new SandboxItem
                {
                    Id = "cli-k8s", Kind = "cli",
                    Title = "CLI Pack A · K8s & OpenShift", Tools = "kubectl · helm · k3d · argocd · oc",
                    CheckCmd = "MISS=''; for c in kubectl helm k3d argocd oc; do command -v $c >/dev/null || MISS=\"$MISS $c\"; done; [ -z \"$MISS\" ] && echo UP || echo \"MISS:$MISS\"",
                    ScriptBody =
                        "#!/usr/bin/env bash\nset -euo pipefail\nmkdir -p \"$HOME/.local/bin\"\n" +
                        "KVER=$(curl -fsSL https://dl.k8s.io/release/stable.txt)\n" +
                        "curl -fsSL \"https://dl.k8s.io/release/${KVER}/bin/linux/amd64/kubectl\" -o \"$HOME/.local/bin/kubectl\" && chmod +x \"$HOME/.local/bin/kubectl\"\n" +
                        "curl -fsSL https://raw.githubusercontent.com/helm/helm/main/scripts/get-helm-3 | bash\n" +
                        "curl -fsSL https://raw.githubusercontent.com/k3d-io/k3d/main/install.sh | bash\n" +
                        "curl -fsSL https://github.com/argoproj/argo-cd/releases/latest/download/argocd-linux-amd64 -o \"$HOME/.local/bin/argocd\" && chmod +x \"$HOME/.local/bin/argocd\"\n" +
                        "curl -fsSL https://mirror.openshift.com/pub/openshift-v4/clients/ocp/stable/openshift-client-linux.tar.gz | tar -xz -C /tmp oc && mv /tmp/oc \"$HOME/.local/bin/oc\" && chmod +x \"$HOME/.local/bin/oc\"\n" +
                        "sudo ln -sf \"$HOME/.local/bin/kubectl\" \"$HOME/.local/bin/argocd\" \"$HOME/.local/bin/oc\" /usr/local/bin/\n" +
                        "grep -q '.local/bin' \"$HOME/.bashrc\" || echo 'export PATH=\"$HOME/.local/bin:$PATH\"' >> \"$HOME/.bashrc\"\n"
                },
                new SandboxItem
                {
                    Id = "cli-iac-sec", Kind = "cli",
                    Title = "CLI Pack B · IaC & Security", Tools = "terraform · ansible · trivy · gitleaks · vault",
                    CheckCmd = "MISS=''; for c in terraform ansible trivy gitleaks vault; do command -v $c >/dev/null || MISS=\"$MISS $c\"; done; [ -z \"$MISS\" ] && echo UP || echo \"MISS:$MISS\"",
                    ScriptBody =
                        "#!/usr/bin/env bash\nset -euo pipefail\n" +
                        "sudo apt-get update && sudo apt-get install -y gnupg software-properties-common unzip ansible\n" +
                        "wget -qO- https://apt.releases.hashicorp.com/gpg | sudo gpg --dearmor --yes -o /usr/share/keyrings/hashicorp-archive-keyring.gpg\n" +
                        "echo \"deb [signed-by=/usr/share/keyrings/hashicorp-archive-keyring.gpg] https://apt.releases.hashicorp.com $(lsb_release -cs) main\" | sudo tee /etc/apt/sources.list.d/hashicorp.list >/dev/null\n" +
                        "wget -qO- https://aquasecurity.github.io/trivy-repo/deb/public.key | sudo gpg --dearmor --yes -o /usr/share/keyrings/trivy.gpg\n" +
                        "echo \"deb [signed-by=/usr/share/keyrings/trivy.gpg] https://aquasecurity.github.io/trivy-repo/deb generic main\" | sudo tee /etc/apt/sources.list.d/trivy.list >/dev/null\n" +
                        "sudo apt-get update && sudo apt-get install -y terraform vault trivy\n" +
                        "GLVER=$(curl -fsSL https://api.github.com/repos/gitleaks/gitleaks/releases/latest | jq -r '.tag_name' | tr -d v)\n" +
                        "curl -fsSL \"https://github.com/gitleaks/gitleaks/releases/download/v${GLVER}/gitleaks_${GLVER}_linux_x64.tar.gz\" | tar -xz -C /tmp gitleaks && mkdir -p \"$HOME/.local/bin\" && mv /tmp/gitleaks \"$HOME/.local/bin/gitleaks\" && chmod +x \"$HOME/.local/bin/gitleaks\"\n" +
                        "sudo ln -sf \"$HOME/.local/bin/gitleaks\" /usr/local/bin/\n"
                },
                new SandboxItem
                {
                    Id = "cli-cloud", Kind = "cli",
                    Title = "CLI Pack C · Cloud & GitHub", Tools = "aws · az · gh · act",
                    CheckCmd = "MISS=''; for c in aws az gh act; do command -v $c >/dev/null || MISS=\"$MISS $c\"; done; [ -z \"$MISS\" ] && echo UP || echo \"MISS:$MISS\"",
                    ScriptBody =
                        "#!/usr/bin/env bash\nset -euo pipefail\nsudo apt-get update && sudo apt-get install -y curl unzip ca-certificates\n" +
                        "command -v aws >/dev/null || (curl -fsSL https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip -o /tmp/awscliv2.zip && unzip -q -o /tmp/awscliv2.zip -d /tmp && sudo /tmp/aws/install --update && rm -rf /tmp/aws /tmp/awscliv2.zip)\n" +
                        "command -v az >/dev/null || (curl -fsSL https://aka.ms/InstallAzureCLIDeb | sudo bash)\n" +
                        "command -v gh >/dev/null || sudo apt-get install -y gh\n" +
                        "command -v act >/dev/null || (curl -fsSL https://raw.githubusercontent.com/nektos/act/master/install.sh | sudo bash -s -- -b /usr/local/bin)\n"
                },
                new SandboxItem
                {
                    Id = "cli-py-mvn", Kind = "cli",
                    Title = "CLI Pack D · Python & Maven", Tools = "mvn · boto3 · flask · pytest",
                    CheckCmd = "[ -x \"$HOME/devops-sandboxes/pyvenv/bin/pytest\" ] && command -v mvn >/dev/null && echo UP || echo MISS",
                    ScriptBody =
                        "#!/usr/bin/env bash\nset -euo pipefail\nsudo apt-get update && sudo apt-get install -y maven python3-venv python3-pip\n" +
                        "mkdir -p \"$HOME/devops-sandboxes\" && python3 -m venv \"$HOME/devops-sandboxes/pyvenv\"\n" +
                        "\"$HOME/devops-sandboxes/pyvenv/bin/pip\" install --upgrade pip boto3 flask gunicorn pytest requests\n"
                }
            };
        }
    }

    public static class SandboxLabUI
    {
        private static readonly Dictionary<string, string> _status = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> _ctrMem = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> _ctrFull = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> _ctrUptime = new Dictionary<string, string>();
        private static readonly Dictionary<string, DateTime> _startedAtUtc = new Dictionary<string, DateTime>();
        private static readonly Dictionary<string, string> _uiReady = new Dictionary<string, string>();     // "BOOTING", "READY", "TIMEOUT"
        private static readonly Dictionary<string, string> _uiHttpInfo = new Dictionary<string, string>();  // e.g. "HTTP 200 · 3.4s"
        private static readonly HashSet<string> _busyIds = new HashSet<string>();
        private static readonly Dictionary<string, string> _busyAction = new Dictionary<string, string>();
        private static readonly object _logLock = new object();
        private static readonly StringBuilder _console = new StringBuilder();
        private static bool _busy = false;
        private static bool _autoProbedOnce = false;
        private static string _catFilter = "All";
        private static string _searchText = "";
        private static string _hostSummary = "Click 'Refresh Status' to probe Docker, CLIs & all 39 playgrounds.";
        private static string _dockerCacheSummary = "";
        private static int _availRamMb = -1;
        private static bool _k3dUp = false;
        private static string _kubeCtx = "";
        private static int _autoStopMinutes = 60; // KodeKloud-style RAM guard: 60 -> 120 -> 0 (OFF)
        private static DispatcherTimer _autoStopTimer = null;
        private static Action _lastRefreshUi = null;
        private static string _rightPaneMode = "logs"; // "logs" or "pty" (embedded xterm.js ConPTY!)
        private static bool _liveStatsAuto = true;
        private static bool _liveStatsBusy = false;
        private static DispatcherTimer _liveStatsTimer = null;
        public static bool IsSandboxTabActive = false;

        // Standardized Lifecycle Banner state (works uniformly for all 39 existing + any future sandboxes)
        private static string _opKind = "";       // "", "working", "provisioned", "stopped", "destroyed", "installed", "error", "info"
        private static string _opTitle = "";
        private static string _opDetails = "";
        private static string _opShortTag = "";   // Shown in global top header blade while an action is in-flight
        private static SandboxCardSpec _opCard = null;
        private static bool _showConsolePane = true;
        private static bool _consoleWrap = false;
        private static bool _consoleWide = false;
        private static double _consoleFontSize = 10.6;
        private static string _quickCmdInput = "";
        private static bool _cmdRunning = false;
        private static readonly List<string> _cmdHistory = new List<string>();
        private static int _cmdHistIdx = -1;

        public static void FocusSandbox(string idOrQuery)
        {
            _catFilter = "All";
            _searchText = idOrQuery ?? "";
        }

        private static string InjectResourceLimits(string yaml, string sandboxId, string ramEst)
        {
            if (string.IsNullOrEmpty(yaml)) return yaml;
            string low = (ramEst ?? "").ToLowerInvariant();
            string memLim = "512m";
            string pidsLim = "256";
            if (low.Contains("2.5") || low.Contains("1.8") || low.Contains("3.2") || low.Contains("3.5")) { memLim = "2048m"; pidsLim = "512"; }
            else if (low.Contains("1.4") || low.Contains("900") || low.Contains("700") || low.Contains("550")) { memLim = "1024m"; pidsLim = "512"; }
            else if (low.Contains("60 mb") || low.Contains("50 mb") || low.Contains("45 mb") || low.Contains("25 mb") || low.Contains("80 mb")) { memLim = "256m"; pidsLim = "256"; }

            bool hasMem = yaml.Contains("mem_limit:");
            bool hasLbl = yaml.Contains("com.devops2027.sandbox=");
            string[] lines = yaml.Replace("\r\n", "\n").Split('\n');
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i];
                if (ln.TrimStart().StartsWith("restart:") && ln.Contains("unless-stopped"))
                {
                    string rIndent = ln.Substring(0, ln.Length - ln.TrimStart().Length);
                    ln = rIndent + "restart: \"no\"";
                }
                sb.AppendLine(ln);
                if (ln.TrimStart().StartsWith("container_name:"))
                {
                    string indent = ln.Substring(0, ln.Length - ln.TrimStart().Length);
                    if (!hasMem)
                    {
                        sb.AppendLine(indent + "mem_limit: " + memLim);
                        sb.AppendLine(indent + "pids_limit: " + pidsLim);
                    }
                    if (!hasLbl && !string.IsNullOrEmpty(sandboxId))
                    {
                        sb.AppendLine(indent + "labels: [\"com.devops2027.sandbox=" + sandboxId + "\"]");
                    }
                }
            }
            return sb.ToString();
        }

        private static List<string> ExtractPublishedHostPorts(string composeYaml)
        {
            List<string> ports = new List<string>();
            if (string.IsNullOrEmpty(composeYaml)) return ports;
            System.Text.RegularExpressions.MatchCollection ms = System.Text.RegularExpressions.Regex.Matches(composeYaml, "127\\.0\\.0\\.1:(\\d+):");
            for (int i = 0; i < ms.Count; i++)
            {
                string p = ms[i].Groups[1].Value;
                if (!ports.Contains(p)) ports.Add(p);
            }
            return ports;
        }

        private static List<string> ExtractContainerNames(string composeYaml)
        {
            List<string> names = new List<string>();
            if (string.IsNullOrEmpty(composeYaml)) return names;
            System.Text.RegularExpressions.MatchCollection ms = System.Text.RegularExpressions.Regex.Matches(composeYaml, "container_name:\\s*([A-Za-z0-9_.-]+)");
            for (int i = 0; i < ms.Count; i++)
            {
                string nm = ms[i].Groups[1].Value;
                if (!names.Contains(nm)) names.Add(nm);
            }
            return names;
        }

        // Standard Pre-Start Port Conflict Guard for all 39 existing + any future compose sandboxes
        private static string CheckHostPortConflicts(SandboxCardSpec c)
        {
            if (c == null || c.Mode != "compose" || string.IsNullOrEmpty(c.ComposeYaml)) return "";
            List<string> wantedPorts = ExtractPublishedHostPorts(c.ComposeYaml);
            if (wantedPorts.Count == 0) return "";
            List<string> ownCtrs = ExtractContainerNames(c.ComposeYaml);

            WslExecResult ps = LabPlaygroundUI.RunWslCommand("docker ps --format '{{.Names}}|{{.Label \"com.devops2027.sandbox\"}}|{{.Ports}}' 2>/dev/null || true", 8000);
            List<string> conflicts = new List<string>();
            string[] lines = (ps.Stdout ?? "").Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i].Trim();
                if (ln.Length == 0 || !ln.Contains("|")) continue;
                string[] sp = ln.Split('|');
                string ctrName = sp.Length > 0 ? sp[0].Trim() : "";
                string ctrLabel = sp.Length > 1 ? sp[1].Trim() : "";
                string ctrPorts = sp.Length > 2 ? sp[2].Trim() : "";
                if (string.IsNullOrEmpty(ctrPorts)) continue;
                if (ownCtrs.Contains(ctrName) || (!string.IsNullOrEmpty(ctrLabel) && ctrLabel == c.Id)) continue;

                for (int pi = 0; pi < wantedPorts.Count; pi++)
                {
                    string p = wantedPorts[pi];
                    if (ctrPorts.Contains(":" + p + "->"))
                    {
                        string owner = !string.IsNullOrEmpty(ctrLabel) ? (ctrName + " (sandbox: " + ctrLabel + ")") : ctrName;
                        string line = "• Host port " + p + " is already bound by running container '" + owner + "'";
                        if (!conflicts.Contains(line)) conflicts.Add(line);
                    }
                }
            }
            return string.Join("\n", conflicts.ToArray());
        }

        private static string WriteRecommendedWslConfig()
        {
            try
            {
                string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string path = System.IO.Path.Combine(home, ".wslconfig");
                if (System.IO.File.Exists(path))
                    System.IO.File.Copy(path, path + ".bak", true);
                string content =
                    "[wsl2]\r\n" +
                    "memory=8GB\r\n" +
                    "processors=6\r\n" +
                    "swap=2GB\r\n" +
                    "localhostForwarding=true\r\n" +
                    "\r\n[experimental]\r\n" +
                    "autoMemoryReclaim=gradual\r\n" +
                    "sparseVhd=true\r\n";
                System.IO.File.WriteAllText(path, content, new UTF8Encoding(false));
                return "Wrote " + path + " (8GB RAM, 6 vCPU, gradual reclaim). Run 'wsl --shutdown' in PowerShell when ready to apply!";
            }
            catch (Exception ex) { return "Failed to write .wslconfig: " + ex.Message; }
        }

        private static string ContainerForCard(SandboxCardSpec c)
        {
            if (c == null) return "";
            if (c.Id == "combo-cicd") return "sb-c1-ops";
            if (c.Id == "combo-gitops") return "sb-c2-vault";
            if (c.Id == "combo-sec") return "sb-c3-sonar";
            if (c.Id == "combo-obs") return "sb-c4-grafana";
            if (c.Id == "db-ops") return "sb-postgres";
            if (c.Id == "rag") return "sb-chroma";
            if (c.Id == "grafana") return "sb-grafana";
            if (c.Id == "prometheus") return "sb-prom";
            if (c.Id == "opentelemetry") return "sb-otel";
            if (c.Id == "sonarqube") return "sb-sonar";
            return "sb-" + c.Id;
        }

        private static void OpenInteractiveShell(SandboxCardSpec c)
        {
            try
            {
                string args;
                if (c.Mode == "compose")
                {
                    string ctr = ContainerForCard(c);
                    // Prefer bash if installed inside container, gracefully fall back to sh!
                    args = "-d Ubuntu-24.04 -- bash -lc \"echo '=== Connected to " + c.Title.Replace("\"", "") + " (" + ctr + ") ==='; docker exec -it " + ctr + " sh -c 'command -v bash >/dev/null 2>&1 && exec bash || exec sh'; echo; read -p 'Session ended — press Enter to close...'\"";
                }
                else if (c.Mode == "k3d")
                {
                    args = "-d Ubuntu-24.04 -- bash -lc \"echo '=== Kubernetes (k3d-devops-lab) Interactive Shell ==='; kubectl get nodes; exec bash\"";
                }
                else
                {
                    args = "-d Ubuntu-24.04 --cd ~/devops-sandboxes/" + c.Id + " -- bash -lc \"mkdir -p ~/devops-sandboxes/" + c.Id + " && cd ~/devops-sandboxes/" + c.Id + " && echo '=== Local Sandbox: " + c.Title.Replace("\"", "") + " ===' && exec bash\"";
                }
                Process.Start(new ProcessStartInfo("wsl.exe", args) { UseShellExecute = true });
            }
            catch { }
        }

        private static bool IsCardRunning(SandboxCardSpec c)
        {
            if (c == null) return false;
            string st;
            return _status.TryGetValue(c.Id, out st) && st == "UP" && (c.Mode == "compose" || c.Mode == "k3d");
        }

        public static List<SandboxCardSpec> RunningCards()
        {
            List<SandboxCardSpec> all = SandboxCatalog35.BuildAll39();
            List<SandboxCardSpec> up = new List<SandboxCardSpec>();
            for (int i = 0; i < all.Count; i++)
            {
                if (IsCardRunning(all[i])) up.Add(all[i]);
            }
            return up;
        }

        public static int RunningCount()
        {
            return RunningCards().Count;
        }

        public static string GetLiveMem(SandboxCardSpec c)
        {
            if (c == null) return "";
            string statCtr = c.Mode == "k3d" ? "k3d-devops-lab-server-0" : ContainerForCard(c);
            string m = "";
            if (!string.IsNullOrEmpty(statCtr)) _ctrMem.TryGetValue(statCtr, out m);
            return m ?? "";
        }

        public static string GetLiveStatsTip(SandboxCardSpec c)
        {
            if (c == null) return "";
            string statCtr = c.Mode == "k3d" ? "k3d-devops-lab-server-0" : ContainerForCard(c);
            string t = "";
            if (!string.IsNullOrEmpty(statCtr)) _ctrFull.TryGetValue(statCtr, out t);
            return t ?? "";
        }

        private static string ShortenRunningFor(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = raw.Trim().ToLowerInvariant();
            if (s.Contains("less than") || s.Contains("second")) return "<1m";
            string[] parts = s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int num = 1;
            for (int i = 0; i < parts.Length; i++)
            {
                int v;
                if (int.TryParse(parts[i], out v)) { num = v; break; }
            }
            if (s.Contains("minute")) return num + "m";
            if (s.Contains("hour")) return num + "h";
            if (s.Contains("day")) return num + "d";
            if (s.Contains("week")) return num + "w";
            return raw.Trim();
        }

        private static double EstimateMinutesFromRunningFor(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return 0;
            string s = raw.Trim().ToLowerInvariant();
            if (s.Contains("less than") || s.Contains("second")) return 0.2;
            string[] parts = s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int num = 1;
            for (int i = 0; i < parts.Length; i++)
            {
                int v;
                if (int.TryParse(parts[i], out v)) { num = v; break; }
            }
            if (s.Contains("minute")) return num;
            if (s.Contains("hour")) return num * 60.0;
            if (s.Contains("day")) return num * 1440.0;
            if (s.Contains("week")) return num * 10080.0;
            return 0;
        }

        public static string GetLiveUptime(SandboxCardSpec c)
        {
            if (c == null) return "";
            DateTime dt;
            if (_startedAtUtc.TryGetValue(c.Id, out dt))
            {
                TimeSpan ts = DateTime.UtcNow - dt;
                if (ts.TotalMinutes < 1) return "<1m";
                if (ts.TotalHours < 1) return ((int)ts.TotalMinutes) + "m";
                return ((int)ts.TotalHours) + "h" + (ts.Minutes > 0 ? (ts.Minutes + "m") : "");
            }
            string statCtr = c.Mode == "k3d" ? "k3d-devops-lab-server-0" : ContainerForCard(c);
            string u = "";
            if (!string.IsNullOrEmpty(statCtr)) _ctrUptime.TryGetValue(statCtr, out u);
            return u ?? "";
        }

        private static string FormatRunningPillText(SandboxCardSpec c, bool isBusy)
        {
            if (isBusy) return GetBusyVerb(c.Id);
            string up = GetLiveUptime(c);
            string mem = GetLiveMem(c);
            List<string> segs = new List<string>();
            segs.Add("UP");
            if (!string.IsNullOrEmpty(up)) segs.Add(up);
            if (!string.IsNullOrEmpty(mem)) segs.Add(mem);
            return segs.Count == 1 ? "RUNNING" : string.Join(" · ", segs.ToArray());
        }

        private static void EnsureAutoStopTimer(Dispatcher disp, Action refreshUi)
        {
            _lastRefreshUi = refreshUi;
            if (_autoStopTimer != null || disp == null) return;
            _autoStopTimer = new DispatcherTimer(TimeSpan.FromMinutes(1), DispatcherPriority.Background, delegate
            {
                if (_autoStopMinutes <= 0) return;
                List<SandboxCardSpec> up = RunningCards();
                if (up.Count == 0) return;
                bool anyTriggered = false;
                for (int i = 0; i < up.Count; i++)
                {
                    SandboxCardSpec c = up[i];
                    if (c.Mode != "compose" && c.Mode != "k3d") continue;
                    bool bsy;
                    lock (_busyIds) { bsy = _busyIds.Contains(c.Id); }
                    if (bsy) continue;
                    DateTime started;
                    if (!_startedAtUtc.TryGetValue(c.Id, out started))
                    {
                        _startedAtUtc[c.Id] = DateTime.UtcNow;
                        continue;
                    }
                    double mins = (DateTime.UtcNow - started).TotalMinutes;
                    if (mins >= _autoStopMinutes)
                    {
                        anyTriggered = true;
                        AppendLineRaw("\n[" + DateTime.Now.ToString("HH:mm:ss") + "] ⏱ AUTO-STOP GUARD (" + _autoStopMinutes + "m limit reached) -> gracefully stopping [" + c.Badge + "] " + c.Title + " (volumes preserved)...");
                        RunCardCmdAsync(c, "STOP", c.StopCmd, false, disp, _lastRefreshUi ?? delegate { });
                    }
                }
                if (!anyTriggered && _lastRefreshUi != null) _lastRefreshUi();
            }, disp);
            _autoStopTimer.Start();
        }

        private static string ResolveNotePath(TrackerEngine eng, SandboxCardSpec c)
        {
            if (eng == null || eng.Repo == null || eng.Repo.NotePathByTopic == null || c == null) return "";
            string key = c.Id;
            if (key == "combo-cicd") key = "jenkins";
            else if (key == "combo-gitops") key = "argocd";
            else if (key == "combo-sec") key = "trivy";
            else if (key == "combo-obs") key = "prometheus";
            string rel;
            if (eng.Repo.NotePathByTopic.TryGetValue(key, out rel) && !string.IsNullOrEmpty(rel)) return rel;
            return "";
        }

        // Standard 3 Clickable Runnable Mini-Drills for every sandbox (all 39 + smart defaults for future labs!)
        private static string[,] GetMiniDrills(SandboxCardSpec c)
        {
            if (c == null) return new string[0, 2];
            switch (c.Id)
            {
                case "networking":
                    return new string[,]
                    {
                        { "1. Inspect 2 Subnets & Routes", "docker exec sb-networking sh -c 'ip -br a && echo && ip route'" },
                        { "2. DNS + HTTP Dual-Subnet Check", "docker exec sb-networking sh -c 'dig +short web api && echo && curl -sI http://web | head -n 3 && curl -sI http://api | head -n 3'" },
                        { "3. Nmap Port Scan (web & api)", "docker exec sb-networking nmap -Pn -p 80,443 172.28.10.20 172.28.20.30" }
                    };
                case "hardware":
                    return new string[,]
                    {
                        { "1. CPU Topology & Flags", "docker exec sb-hardware sh -c 'lscpu 2>/dev/null | head -n 16 || nproc'" },
                        { "2. Memory & Page Cache Split", "docker exec sb-hardware free -h" },
                        { "3. Disk Block & Mount Check", "docker exec sb-hardware df -hT" }
                    };
                case "linux":
                    return new string[,]
                    {
                        { "1. Kernel, OS & Uptime", "docker exec sb-linux sh -c 'uname -a && cat /etc/os-release | head -n 4 && uptime'" },
                        { "2. Process Tree & Memory", "docker exec sb-linux sh -c 'ps aux && echo && free -h'" },
                        { "3. File Perms & Inodes", "docker exec sb-linux sh -c 'df -ih / && ls -la /etc/passwd /etc/shadow'" }
                    };
                case "nginx":
                    return new string[,]
                    {
                        { "1. Validate Config Syntax", "docker exec sb-nginx nginx -t" },
                        { "2. Inspect Response Headers", "curl -sSI http://localhost:8090" },
                        { "3. Zero-Downtime Reload", "docker exec sb-nginx nginx -s reload && curl -sS -o /dev/null -w 'HTTP=%{http_code}\\n' http://localhost:8090" }
                    };
                case "db-ops":
                    return new string[,]
                    {
                        { "1. Check Postgres Version & DB", "docker exec sb-postgres psql -U sre -d appdb -c 'SELECT version(), current_database(), now();'" },
                        { "2. List Active Connections", "docker exec sb-postgres psql -U sre -d appdb -c 'SELECT pid, usename, state, query FROM pg_stat_activity;'" },
                        { "3. Run EXPLAIN ANALYZE Drill", "docker exec sb-postgres psql -U sre -d appdb -c 'EXPLAIN ANALYZE SELECT generate_series(1,1000);'" }
                    };
                case "aws":
                    return new string[,]
                    {
                        { "1. Check LocalStack Health", "curl -sS http://localhost:4566/_localstack/health" },
                        { "2. Create & List S3 Bucket", "AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 s3 mb s3://lab-demo 2>/dev/null || true; AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 s3 ls" },
                        { "3. STS Caller Identity", "AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 sts get-caller-identity" }
                    };
                case "azure":
                    return new string[,]
                    {
                        { "1. Probe Azurite Blob/Queue/Table", "curl -sSI http://127.0.0.1:10000 | head -n 3; curl -sSI http://127.0.0.1:10001 | head -n 3" },
                        { "2. Check Azure CLI Version", "az version --output table 2>/dev/null | head -n 10 || echo 'Install CLI Pack C first'" },
                        { "3. Check Active Subscription", "az account show --output table 2>/dev/null || echo 'Not signed into real Azure (Azurite local is $0!)'" }
                    };
                case "kubernetes":
                    return new string[,]
                    {
                        { "1. Nodes & Cluster Info", "kubectl get nodes -o wide && kubectl cluster-info" },
                        { "2. All Namespaces & Pods", "kubectl get pods -A -o wide" },
                        { "3. Deploy & Expose Nginx Test", "(kubectl get deploy web >/dev/null 2>&1 || kubectl create deploy web --image=nginx:1.27-alpine) && kubectl get deploy,po -l app=web" }
                    };
                case "terraform":
                    return new string[,]
                    {
                        { "1. Check Terraform Version", "docker exec sb-terraform terraform version" },
                        { "2. Check Format in /work", "docker exec sb-terraform terraform fmt -check -recursive || true" },
                        { "3. List Workspace Files", "ls -la ~/devops-sandboxes/terraform/work" }
                    };
                case "ansible":
                    return new string[,]
                    {
                        { "1. Ansible Version & Config", "docker exec sb-ansible ansible --version" },
                        { "2. Localhost Ping Module", "docker exec sb-ansible ansible localhost -m ping" },
                        { "3. Gather Local Facts (OS/CPU)", "docker exec sb-ansible ansible localhost -m setup -a 'filter=ansible_os_family,ansible_processor_vcpus'" }
                    };
                case "vault":
                    return new string[,]
                    {
                        { "1. Vault Seal & Version Status", "VAULT_ADDR=http://127.0.0.1:8200 vault status" },
                        { "2. Write & Read KV v2 Secret", "VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault kv put secret/sre-test api_key=demo123 && VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault kv get secret/sre-test" },
                        { "3. List Enabled Secret Engines", "VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault secrets list" }
                    };
                case "jenkins":
                    return new string[,]
                    {
                        { "1. Retrieve Initial Admin Pass", "docker exec sb-jenkins cat /var/jenkins_home/secrets/initialAdminPassword" },
                        { "2. Check Jenkins HTTP & Version", "curl -sSI http://localhost:8080/login | grep -iE 'HTTP/|X-Jenkins'" },
                        { "3. Tail Latest 30 Log Lines", "docker logs --tail 30 sb-jenkins" }
                    };
                case "prometheus":
                    return new string[,]
                    {
                        { "1. Check Readiness & Health", "curl -sS http://localhost:9090/-/healthy && echo && curl -sS http://localhost:9090/-/ready" },
                        { "2. Query PromQL 'up' Targets", "curl -sSG http://localhost:9090/api/v1/query --data-urlencode 'query=up'" },
                        { "3. Inspect Scrape Targets", "curl -sS http://localhost:9090/api/v1/targets | head -c 500; echo" }
                    };
                case "grafana":
                    return new string[,]
                    {
                        { "1. Grafana API Health", "curl -sS http://localhost:3000/api/health; echo" },
                        { "2. Loki Readiness Check", "curl -sS http://localhost:3100/ready; echo" },
                        { "3. Loki Build Info", "curl -sS http://localhost:3100/loki/api/v1/status/buildinfo; echo" }
                    };
                case "jaeger":
                    return new string[,]
                    {
                        { "1. Check Jaeger UI Status", "curl -sS -o /dev/null -w 'HTTP=%{http_code}\\n' http://localhost:16686" },
                        { "2. List Traced Services", "curl -sS http://localhost:16686/api/services; echo" },
                        { "3. Verify OTLP Ports Bound", "docker ps --filter name=sb-jaeger --format 'table {{.Names}}\\t{{.Status}}\\t{{.Ports}}'" }
                    };
                case "opentelemetry":
                    return new string[,]
                    {
                        { "1. Collector Health Endpoint", "curl -sS http://localhost:13133/; echo" },
                        { "2. Verify Isolated 4319/4320 Ports", "docker ps --filter name=sb-otel --format 'table {{.Names}}\\t{{.Status}}\\t{{.Ports}}'" },
                        { "3. Tail Collector Pipeline Logs", "docker logs --tail 25 sb-otel" }
                    };
                case "combo-obs":
                    return new string[,]
                    {
                        { "1. Probe All 4 Pillars Health", "curl -sS -o /dev/null -w 'prom=%{http_code} ' http://localhost:9090/-/healthy; curl -sS -o /dev/null -w 'graf=%{http_code} ' http://localhost:3000/api/health; curl -sS -o /dev/null -w 'loki=%{http_code} ' http://localhost:3100/ready; curl -sS -o /dev/null -w 'jaeger=%{http_code}\\n' http://localhost:16686" },
                        { "2. Query Prometheus 'up'", "curl -sSG http://localhost:9090/api/v1/query --data-urlencode 'query=up'" },
                        { "3. Inspect All 4 Stack Containers", "docker ps --filter label=com.devops2027.sandbox=combo-obs --format 'table {{.Names}}\\t{{.Image}}\\t{{.Status}}\\t{{.Ports}}'" }
                    };
                case "combo-cicd":
                    return new string[,]
                    {
                        { "1. Check Jenkins, K8s & CLIs", "kubectl get nodes -o wide && terraform version | head -n1 && ansible --version | head -n1" },
                        { "2. Get Jenkins Initial Password", "docker exec sb-c1-jenkins cat /var/jenkins_home/secrets/initialAdminPassword" },
                        { "3. Inspect Shared /workspace", "docker exec sb-c1-ops ls -la /workspace" }
                    };
                case "combo-gitops":
                    return new string[,]
                    {
                        { "1. Check Vault & k3d Nodes", "VAULT_ADDR=http://127.0.0.1:8200 vault status && kubectl get nodes" },
                        { "2. Check Argo CD Namespace Pods", "kubectl get pods,svc -n argocd 2>/dev/null || echo 'Click Install ArgoCD first!'" },
                        { "3. Test Vault KV v2 Write/Read", "VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault kv put secret/gitops env=lab && VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault kv get secret/gitops" }
                    };
                case "combo-sec":
                    return new string[,]
                    {
                        { "1. SonarQube System Status", "curl -sS http://localhost:9000/api/system/status; echo" },
                        { "2. Local Registry Catalog", "curl -sS http://localhost:5000/v2/_catalog; echo" },
                        { "3. Trivy Critical Scan Drill", "trivy image --severity CRITICAL nginx:1.27-alpine" }
                    };
                default:
                    if (c.Mode == "compose")
                    {
                        string cn = ContainerForCard(c);
                        return new string[,]
                        {
                            { "1. Verify Container & Ports", "docker ps --filter name=" + cn + " --format 'table {{.Names}}\\t{{.Image}}\\t{{.Status}}\\t{{.Ports}}'" },
                            { "2. Live RAM & CPU Snapshot", "docker stats --no-stream --format 'table {{.Name}}\\t{{.CPUPerc}}\\t{{.MemUsage}}' " + cn },
                            { "3. Tail Latest 25 Log Lines", "docker logs --tail 25 " + cn }
                        };
                    }
                    return new string[,]
                    {
                        { "1. Run Sandbox Quick Check", c.QuickCmd },
                        { "2. Inspect Local Workspace", "mkdir -p ~/devops-sandboxes/" + c.Id + " && ls -la ~/devops-sandboxes/" + c.Id },
                        { "3. Check Host Tool Status", c.CheckCmd }
                    };
            }
        }

        public static string TopBladeSummary(out string tooltip, out bool isBusyOp)
        {
            isBusyOp = (_opKind == "working" && !string.IsNullOrEmpty(_opShortTag));
            List<SandboxCardSpec> up = RunningCards();
            if (isBusyOp)
            {
                tooltip = _opTitle + "\n" + _opDetails + "\nClick to view live progress in Sandbox Lab.";
                return _opShortTag;
            }
            if (up.Count == 0)
            {
                tooltip = "";
                return "";
            }
            StringBuilder tip = new StringBuilder();
            tip.AppendLine("Active Running Sandboxes (" + up.Count + " UP):");
            for (int i = 0; i < up.Count; i++)
            {
                SandboxCardSpec c = up[i];
                string mem = GetLiveMem(c);
                tip.Append("• " + c.Badge + " — " + c.Title);
                if (!string.IsNullOrEmpty(mem)) tip.Append("  [" + mem + "]");
                if (!string.IsNullOrEmpty(c.PortUrl)) tip.Append("  (" + c.PortUrl + ")");
                tip.AppendLine();
            }
            tip.Append("Click to jump to Sandbox Lab & manage live containers.");
            tooltip = tip.ToString();

            if (up.Count == 1)
            {
                string m0 = GetLiveMem(up[0]);
                return "● 1 LAB UP · " + up[0].Badge + (!string.IsNullOrEmpty(m0) ? (" (" + m0 + ")") : "");
            }
            if (up.Count == 2)
                return "● 2 LABS UP · " + up[0].Badge + ", " + up[1].Badge;
            return "● " + up.Count + " LABS UP · " + up[0].Badge + ", " + up[1].Badge + " +" + (up.Count - 2);
        }

        private static string GetBusyVerb(string cardId)
        {
            lock (_busyIds)
            {
                string v;
                if (_busyAction.TryGetValue(cardId, out v) && !string.IsNullOrEmpty(v)) return v;
                return "BUSY...";
            }
        }

        private static string StripAnsi(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return System.Text.RegularExpressions.Regex.Replace(s, "\x1B\\[[0-9;?]*[ -/]*[@-~]", "");
        }

        private static void AppendLineRaw(string text)
        {
            lock (_logLock)
            {
                _console.AppendLine(StripAnsi(text));
                if (_console.Length > 45000) _console.Remove(0, _console.Length - 32000);
            }
        }

        private static void OpenWslHostShell()
        {
            try
            {
                Process.Start(new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 -- bash -lc \"echo '=== WSL2 Ubuntu-24.04 Interactive DevOps Shell ==='; docker ps --format 'table {{.Names}}\\t{{.Image}}\\t{{.Status}}' 2>/dev/null || true; exec bash\"") { UseShellExecute = true });
            }
            catch { }
        }

        private static void AttachToEmbeddedPty(SandboxCardSpec c, Dispatcher disp, Action refreshUi)
        {
            if (c == null) return;
            _showConsolePane = true;
            _rightPaneMode = "pty";
            if (refreshUi != null) refreshUi();
            string cmd;
            if (c.Mode == "compose")
            {
                string ctr = ContainerForCard(c);
                cmd = "docker exec -it " + ctr + " sh -c 'command -v bash >/dev/null 2>&1 && exec bash || exec sh'";
            }
            else if (c.Mode == "k3d")
            {
                cmd = "kubectl config current-context && kubectl get nodes -o wide";
            }
            else
            {
                cmd = "mkdir -p ~/devops-sandboxes/" + c.Id + " && cd ~/devops-sandboxes/" + c.Id + " && pwd";
            }
            // Delay slightly so WebView2/ConPTY finishes mounting/focusing before sending attach command
            Task.Run(delegate
            {
                System.Threading.Thread.Sleep(350);
                if (disp != null) disp.BeginInvoke(new Action(delegate { XtermTerminalHost.SendCommand(cmd, true); }));
            });
        }

        private static void OpenSandboxFolder(SandboxCardSpec c, Dispatcher disp, Action refreshUi)
        {
            if (c == null) return;
            Task.Run(delegate
            {
                WslExecResult r = LabPlaygroundUI.RunWslCommand("mkdir -p ~/devops-sandboxes/" + c.Id + " && wslpath -w ~/devops-sandboxes/" + c.Id, 8000);
                string winPath = (r.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "";
                disp.BeginInvoke(new Action(delegate
                {
                    if (!string.IsNullOrEmpty(winPath))
                    {
                        AppendLineRaw("[" + DateTime.Now.ToString("HH:mm:ss") + "] 📂 Opened workspace folder: " + winPath);
                        TrackerEngine.OpenUrl(winPath);
                    }
                    else
                    {
                        AppendLineRaw("[" + DateTime.Now.ToString("HH:mm:ss") + "] ⚠ Could not resolve WSL folder path for " + c.Id);
                    }
                    if (refreshUi != null) refreshUi();
                }));
            });
        }

        private static void InspectComposeYaml(SandboxCardSpec c, Action refreshUi)
        {
            if (c == null || string.IsNullOrEmpty(c.ComposeYaml)) return;
            string hardened = InjectResourceLimits(c.ComposeYaml, c.Id, c.RamEst);
            _showConsolePane = true;
            _rightPaneMode = "logs";
            AppendLineRaw("\n══════════════════════════════════════════════════════════════════");
            AppendLineRaw("[" + DateTime.Now.ToString("HH:mm:ss") + "] 📄 HARDENED COMPOSE YAML · [" + c.Badge + "] ~/devops-sandboxes/" + c.Id + "/compose.yaml");
            AppendLineRaw("──────────────────────────────────────────────────────────────────");
            AppendLineRaw(hardened.TrimEnd());
            AppendLineRaw("══════════════════════════════════════════════════════════════════");
            if (refreshUi != null) refreshUi();
        }

        // #4 Portfolio Project 1-Click Validator (runs $0 terraform fmt/validate/test + trivy + gitleaks + yamllint)
        public static void RunPortfolioValidation(string projId, string relFolder, string repoRoot, Dispatcher disp, Action refreshUi)
        {
            if (_busy || string.IsNullOrEmpty(relFolder)) return;
            string norm = relFolder.Replace('\\', '/').Trim('/');
            string subProj = norm.StartsWith("07-Projects-Portfolio/") ? norm.Substring("07-Projects-Portfolio/".Length) : norm;
            _busy = true;
            _showConsolePane = true;
            _rightPaneMode = "logs";
            _opKind = "working";
            _opCard = null;
            _opShortTag = "⚙ VALIDATING · " + projId;
            _opTitle = "⚙ VALIDATING PORTFOLIO PROJECT · [" + projId + "] " + subProj + "...";
            _opDetails = "Running 'make -C 07-Projects-Portfolio check-all PROJECT=" + subProj + "' (terraform fmt/validate/test mocks + trivy + gitleaks + yamllint)...";
            AppendLineRaw("\n[" + DateTime.Now.ToString("HH:mm:ss") + "] ⚙ PORTFOLIO CI CHECK · [" + projId + "] " + subProj + "...");
            if (refreshUi != null) refreshUi();

            Task.Run(delegate
            {
                string winRepo = (repoRoot ?? "").Replace("\\", "\\\\").Replace("'", "");
                string cmd = "REPO=$(wslpath -u '" + winRepo + "') && cd \"$REPO\" && make -C 07-Projects-Portfolio check-all PROJECT=" + subProj;
                WslExecResult r = LabPlaygroundUI.RunWslCommand(cmd, 180000);
                string sec = (r.ElapsedMs / 1000.0).ToString("0.0") + "s";
                bool ok = (r.ExitCode == 0);
                disp.BeginInvoke(new Action(delegate
                {
                    string hdr = (ok ? "✅ PORTFOLIO CHECK PASSED" : "❌ PORTFOLIO CHECK FAILED") + " · [" + projId + "] " + subProj + " · " + sec;
                    string det = ok
                        ? "All gates passed ($0 Terraform fmt/validate/mock tests + Trivy IaC + Gitleaks + YAML/Shell checks). Full report logged in console."
                        : "One or more gates failed (Exit " + r.ExitCode + "). Inspect the right-side console logs for exact findings.";
                    AppendLineRaw("══════════════════════════════════════════════════════════════════\n[" + DateTime.Now.ToString("HH:mm:ss") + "] " + hdr + "\n" + det + "\n══════════════════════════════════════════════════════════════════");
                    AppendOut("PORTFOLIO CI · " + projId, r);
                    _opKind = ok ? "provisioned" : "error";
                    _opTitle = hdr;
                    _opDetails = det;
                    _opShortTag = "";
                    _opCard = null;
                    _busy = false;
                    if (refreshUi != null) refreshUi();
                }));
            });
        }

        // #3 Zero-Idle-Cost Live Stats Auto-Poll (runs ONLY when runningCount > 0 AND user is viewing Sandbox Lab!)
        private static void EnsureLiveStatsTimer(Dispatcher disp)
        {
            if (_liveStatsTimer != null || disp == null) return;
            _liveStatsTimer = new DispatcherTimer(TimeSpan.FromSeconds(15), DispatcherPriority.Background, delegate
            {
                if (!_liveStatsAuto || !IsSandboxTabActive || _busy || _liveStatsBusy) return;
                if (RunningCount() == 0) return;
                _liveStatsBusy = true;
                Task.Run(delegate
                {
                    string q =
                        "free -h | awk 'NR==2{print \"HRAM=RAM \" $3 \"/\" $2 \" (avail \" $7 \")\"}'; " +
                        "free -m | awk 'NR==2{print \"AVAIL=\" $7}'; " +
                        "df -h / | awk 'NR==2{print \"HDISK=Disk \" $4 \" free\"}'; " +
                        "docker ps --format 'UPTIME_{{.Name}}={{.RunningFor}}' 2>/dev/null || true; " +
                        "docker stats --no-stream --format 'STAT_{{.Name}}={{.MemUsage}}|{{.CPUPerc}}' 2>/dev/null || true";
                    WslExecResult r = LabPlaygroundUI.RunWslCommand(q, 10000);
                    disp.BeginInvoke(new Action(delegate
                    {
                        string hRam = "";
                        string hDisk = "";
                        string[] ls = (r.Stdout ?? "").Replace("\r\n", "\n").Split('\n');
                        for (int i = 0; i < ls.Length; i++)
                        {
                            string ln = ls[i].Trim();
                            int eq = ln.IndexOf('=');
                            if (eq < 0) continue;
                            string k = ln.Substring(0, eq);
                            string v = ln.Substring(eq + 1).Trim();
                            if (k == "HRAM") hRam = v;
                            else if (k == "HDISK") hDisk = v;
                            else if (k == "AVAIL") { int amb; if (int.TryParse(v, out amb)) _availRamMb = amb; }
                            else if (k.StartsWith("UPTIME_")) _ctrUptime[k.Substring(7)] = ShortenRunningFor(v);
                            else if (k.StartsWith("STAT_"))
                            {
                                string cn = k.Substring(5);
                                string[] sp2 = v.Split('|');
                                string mp = sp2.Length > 0 ? sp2[0].Split('/')[0].Trim() : "";
                                string cp = sp2.Length > 1 ? sp2[1].Trim() : "";
                                if (mp.Length > 0) _ctrMem[cn] = mp;
                                _ctrFull[cn] = "Live Docker Stats: RAM " + (sp2.Length > 0 ? sp2[0].Trim() : "") + (cp.Length > 0 ? (" · CPU " + cp) : "");
                            }
                        }
                        if (hRam.Length > 0 && hDisk.Length > 0) _hostSummary = hRam + "  ·  " + hDisk;
                        _liveStatsBusy = false;
                        if (IsSandboxTabActive && _lastRefreshUi != null) _lastRefreshUi();
                    }));
                });
            }, disp);
            _liveStatsTimer.Start();
        }

        private static void RunQuickCmdAsync(string rawCmd, Dispatcher disp, Action refreshUi)
        {
            string cmd = (rawCmd ?? "").Trim();
            if (cmd.Length == 0 || _cmdRunning) return;
            string low = cmd.ToLowerInvariant();
            if (low == "clear" || low == "cls")
            {
                lock (_logLock) { _console.Clear(); }
                _quickCmdInput = "";
                refreshUi();
                return;
            }
            if (_cmdHistory.Count == 0 || _cmdHistory[_cmdHistory.Count - 1] != cmd)
            {
                _cmdHistory.Add(cmd);
                if (_cmdHistory.Count > 50) _cmdHistory.RemoveAt(0);
            }
            _cmdHistIdx = _cmdHistory.Count;
            _quickCmdInput = "";
            _cmdRunning = true;
            _showConsolePane = true;
            AppendLineRaw("\n[" + DateTime.Now.ToString("HH:mm:ss") + "] $ " + cmd);
            if (cmd.Contains(" -it ") || cmd.Contains(" -ti "))
            {
                AppendLineRaw("[TIP] Interactive '-it' requires a real PTY — click 'WSL ↗' above or a card's 'Open Shell' button, or drop '-it' (e.g. docker exec sb-networking ip -br a).");
            }
            if (cmd.Contains("logs -f") || cmd.Contains("port-forward") || cmd.StartsWith("watch ") || cmd.Contains("tail -f"))
            {
                AppendLineRaw("[TIP] Streaming commands (logs -f / port-forward / tail -f / watch) run indefinitely — use 'WSL ↗' for live streams, or '--tail 40' here.");
            }
            refreshUi();
            Task.Run(delegate
            {
                WslExecResult r = LabPlaygroundUI.RunWslCommand(cmd, 90000);
                disp.BeginInvoke(new Action(delegate
                {
                    AppendOut("$ " + cmd, r);
                    _cmdRunning = false;
                    refreshUi();
                }));
            });
        }

        private static bool IsLocalHttpUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return url.StartsWith("http://localhost", StringComparison.OrdinalIgnoreCase) ||
                   url.StartsWith("http://127.0.0.1", StringComparison.OrdinalIgnoreCase);
        }

        private static Button MakeOpenUiButton(SandboxCardSpec c, double fontSize)
        {
            string rd = "";
            string info = "";
            _uiReady.TryGetValue(c.Id, out rd);
            _uiHttpInfo.TryGetValue(c.Id, out info);
            bool isBoot = (rd == "BOOTING");
            bool isReady = (rd == "READY");
            string lbl = isBoot ? "UI Booting..." : (isReady ? "Open UI ✓" : "Open UI");
            MediaBrush bg = isBoot ? Theme.BrushHex("#241B0E") : (isReady ? Theme.GreenBg : Theme.BlueBg);
            MediaBrush bd = isBoot ? Theme.Warn : (isReady ? Theme.GreenBorder : Theme.BlueBorder);
            MediaBrush fg = isBoot ? Theme.Warn : (isReady ? Theme.GreenText : Theme.BlueText);
            Button btn = Theme.ActionButton(lbl, bg, bd, fg, 8, 3, fontSize);
            btn.ToolTip = isBoot
                ? ("Polling " + c.PortUrl + " until HTTP responds (still clickable)")
                : (isReady
                    ? ("UI Ready (" + info + ") — click to open " + c.PortUrl)
                    : ("Open " + c.PortUrl));
            SandboxCardSpec capC = c;
            btn.Click += delegate { TrackerEngine.OpenUrl(capC.PortUrl); };
            return btn;
        }

        // Standard background HTTP readiness poller for all localhost web-UI sandboxes (prevents ERR_CONNECTION_REFUSED)
        private static void PollHttpReadinessAsync(SandboxCardSpec c, Dispatcher disp, Action refreshUi)
        {
            if (c == null || !IsLocalHttpUrl(c.PortUrl)) return;
            _uiReady[c.Id] = "BOOTING";
            _uiHttpInfo[c.Id] = "Polling...";
            Task.Run(delegate
            {
                Stopwatch sw = Stopwatch.StartNew();
                // Single fast WSL2 loop polling curl up to 45s (30 x 1.5s); accepts HTTP 100..499 (covers 200, 302, 400 Azurite, 401/403 Jenkins)
                string pollCmd =
                    "for i in $(seq 1 30); do " +
                    "code=$(curl -sS -o /dev/null -w '%{http_code}' --max-time 2 '" + c.PortUrl.Replace("'", "") + "' 2>/dev/null || echo 000); " +
                    "if [ \"$code\" != \"000\" ] && [ \"$code\" != \"502\" ] && [ \"$code\" != \"503\" ] && [ \"$code\" != \"504\" ]; then " +
                    "echo \"READY:$code\"; exit 0; " +
                    "fi; sleep 1.5; done; echo \"TIMEOUT:$code\"";
                WslExecResult res = LabPlaygroundUI.RunWslCommand(pollCmd, 55000);
                sw.Stop();
                string line = (res.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "TIMEOUT:000";
                string sec = (sw.ElapsedMilliseconds / 1000.0).ToString("0.0") + "s";
                bool ok = line.StartsWith("READY:");
                string code = line.Contains(":") ? line.Substring(line.IndexOf(':') + 1).Trim() : "000";
                disp.BeginInvoke(new Action(delegate
                {
                    string curSt;
                    if (!_status.TryGetValue(c.Id, out curSt) || curSt != "UP")
                    {
                        _uiReady.Remove(c.Id);
                        _uiHttpInfo.Remove(c.Id);
                        return;
                    }
                    if (ok)
                    {
                        _uiReady[c.Id] = "READY";
                        _uiHttpInfo[c.Id] = "HTTP " + code + " · " + sec;
                        string msg = "✅ UI READY · [" + c.Badge + "] " + c.PortUrl + " responded HTTP " + code + " (" + sec + ") — safe to click Open UI!";
                        AppendLineRaw("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + msg);
                        if (_opCard != null && _opCard.Id == c.Id && _opKind == "provisioned")
                        {
                            if (!_opDetails.Contains("UI Readiness:"))
                                _opDetails = _opDetails + "\nUI Readiness: ✅ READY (HTTP " + code + " in " + sec + ") — click 'Open UI ✓'!";
                        }
                    }
                    else
                    {
                        _uiReady[c.Id] = "TIMEOUT";
                        _uiHttpInfo[c.Id] = "Last HTTP " + code + " after " + sec;
                        AppendLineRaw("[" + DateTime.Now.ToString("HH:mm:ss") + "] ⏳ UI STILL BOOTING · [" + c.Badge + "] " + c.PortUrl + " (last HTTP " + code + " after " + sec + ") — check Logs or retry Open UI shortly.");
                    }
                    refreshUi();
                }));
            });
        }

        private static string ProbeHostRamLine()
        {
            WslExecResult mem = LabPlaygroundUI.RunWslCommand("free -h | awk 'NR==2{print \"RAM \" $3 \"/\" $2 \" (avail \" $7 \")\"}'; free -m | awk 'NR==2{print \"AVAIL_MB=\" $7}'", 6000);
            string ramLine = "";
            string[] lines = (mem.Stdout ?? "").Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i].Trim();
                if (ln.StartsWith("AVAIL_MB="))
                {
                    int amb;
                    if (int.TryParse(ln.Substring(9), out amb)) _availRamMb = amb;
                }
                else if (ln.Length > 0) ramLine = ln;
            }
            return ramLine;
        }

        // Standard version + runtime introspection probe for ANY sandbox (compose, k3d, cli, hosted)
        private static void ProbeProvisionedDetails(SandboxCardSpec c, string statCtr, out string containersText, out string versionsText, out string liveMemVal, out string liveFullVal, out string hostRamLine)
        {
            containersText = "";
            versionsText = "";
            liveMemVal = "";
            liveFullVal = "";
            hostRamLine = "";

            StringBuilder script = new StringBuilder();
            script.AppendLine("echo \"HOSTRAM=$(free -h | awk 'NR==2{print \"RAM \" $3 \"/\" $2 \" (avail \" $7 \")\"}')\"");
            script.AppendLine("echo \"AVAILMB=$(free -m | awk 'NR==2{print $7}')\"");
            if (c.Mode == "compose")
            {
                script.AppendLine("if [ -f \"$HOME/devops-sandboxes/" + c.Id + "/compose.yaml\" ]; then");
                script.AppendLine("  docker compose -f \"$HOME/devops-sandboxes/" + c.Id + "/compose.yaml\" ps --format 'CTR={{.Name}}|{{.Image}}|{{.Status}}|{{.Ports}}' 2>/dev/null || true");
                script.AppendLine("fi");
                if (!string.IsNullOrEmpty(statCtr))
                {
                    script.AppendLine("docker stats --no-stream --format 'STAT={{.MemUsage}}|{{.CPUPerc}}' " + statCtr + " 2>/dev/null || true");
                    script.AppendLine("VER=$(docker exec " + statCtr + " sh -c '" +
                        "V=\"\"; " +
                        "for p in \"terraform:terraform version | head -n1\" \"ansible:ansible --version | head -n1\" \"kubectl:kubectl version --client 2>/dev/null | head -n1\" \"helm:helm version --short\" \"nginx:nginx -v 2>&1\" \"python3:python3 --version\" \"psql:psql --version\" \"vault:vault --version\" \"git:git --version\" \"mvn:mvn -v | head -n1\" \"trivy:trivy --version | head -n1\" \"prometheus:prometheus --version 2>&1 | head -n1\" \"grafana:grafana-server -v 2>&1 | head -n1\" \"java:java -version 2>&1 | head -n1\" \"curl:curl --version | head -n1\"; do " +
                        "b=${p%%:*}; cmd=${p#*:}; " +
                        "if command -v \"$b\" >/dev/null 2>&1; then o=$(eval \"$cmd\" 2>/dev/null | head -n1 | tr -d \"\\r\"); [ -n \"$o\" ] && V=\"${V}${V:+ | }${o}\"; fi; " +
                        "done; " +
                        "[ -z \"$V\" ] && [ -f /etc/os-release ] && V=$(grep \"^PRETTY_NAME=\" /etc/os-release | cut -d= -f2 | tr -d \"\\\"\"); " +
                        "echo \"$V\"' 2>/dev/null || true)");
                    script.AppendLine("echo \"VER=$VER\"");
                }
            }
            else if (c.Mode == "k3d")
            {
                script.AppendLine("kubectl get nodes --no-headers -o custom-columns='NAME:.metadata.name,STATUS:.status.conditions[-1].type,VER:.status.nodeInfo.kubeletVersion' 2>/dev/null | sed 's/^/NODE=/' || true");
                script.AppendLine("echo \"VER=$(k3d version 2>/dev/null | head -n1 | tr -d '\\r') | $(kubectl version --client 2>/dev/null | head -n1 | tr -d '\\r') | ctx: $(kubectl config current-context 2>/dev/null || echo none)\"");
                script.AppendLine("docker stats --no-stream --format 'STAT={{.MemUsage}}|{{.CPUPerc}}' k3d-devops-lab-server-0 2>/dev/null || true");
            }
            else
            {
                script.AppendLine("V=\"\"; for p in \"aws:aws --version 2>&1\" \"az:az version --output tsv 2>/dev/null | head -n1\" \"gh:gh --version | head -n1\" \"act:act --version\" \"oc:oc version --client 2>/dev/null | head -n1\" \"argocd:argocd version --client --short 2>/dev/null\" \"terraform:terraform version | head -n1\" \"ansible:ansible --version | head -n1\" \"kubectl:kubectl version --client 2>/dev/null | head -n1\" \"helm:helm version --short\" \"mvn:mvn -v | head -n1\" \"python3:python3 --version\"; do b=${p%%:*}; cmd=${p#*:}; if command -v \"$b\" >/dev/null 2>&1; then o=$(eval \"$cmd\" 2>/dev/null | head -n1 | tr -d '\\r'); [ -n \"$o\" ] && V=\"${V}${V:+ | }${o}\"; fi; done; echo \"VER=$V\"");
            }

            WslExecResult pr = LabPlaygroundUI.RunWslCommand(script.ToString(), 12000);
            List<string> ctrs = new List<string>();
            string[] lines = (pr.Stdout ?? "").Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i].Trim();
                if (ln.StartsWith("HOSTRAM=")) hostRamLine = ln.Substring(8).Trim();
                else if (ln.StartsWith("AVAILMB=")) { int amb; if (int.TryParse(ln.Substring(8).Trim(), out amb)) _availRamMb = amb; }
                else if (ln.StartsWith("CTR="))
                {
                    string[] sp = ln.Substring(4).Split('|');
                    string nm = sp.Length > 0 ? sp[0].Trim() : "";
                    string im = sp.Length > 1 ? sp[1].Trim() : "";
                    string st2 = sp.Length > 2 ? sp[2].Trim() : "";
                    string pt = sp.Length > 3 ? sp[3].Trim() : "";
                    string entry = "• " + nm + "  [" + im + "]  —  " + st2 + (pt.Length > 0 ? ("  (" + pt + ")") : "");
                    ctrs.Add(entry);
                }
                else if (ln.StartsWith("NODE="))
                {
                    ctrs.Add("• k3d node: " + ln.Substring(5).Trim());
                }
                else if (ln.StartsWith("STAT="))
                {
                    string[] sp2 = ln.Substring(5).Split('|');
                    liveMemVal = sp2.Length > 0 ? sp2[0].Split('/')[0].Trim() : "";
                    string cpuPart = sp2.Length > 1 ? sp2[1].Trim() : "";
                    liveFullVal = "RAM " + (sp2.Length > 0 ? sp2[0].Trim() : "") + (cpuPart.Length > 0 ? (" · CPU " + cpuPart) : "");
                }
                else if (ln.StartsWith("VER="))
                {
                    string v = ln.Substring(4).Trim();
                    if (v.Length > 220) v = v.Substring(0, 220) + "...";
                    versionsText = v;
                }
            }
            containersText = string.Join("\n", ctrs.ToArray());
        }

        private static string ProbePrereqVersions(SandboxItem item)
        {
            string cmd = "";
            if (item.Id == "docker-engine") cmd = "docker --version 2>/dev/null; docker compose version 2>/dev/null";
            else if (item.Id == "cli-k8s") cmd = "kubectl version --client 2>/dev/null | head -n1; helm version --short 2>/dev/null; k3d version 2>/dev/null | head -n1; argocd version --client --short 2>/dev/null; oc version --client 2>/dev/null | head -n1";
            else if (item.Id == "cli-iac-sec") cmd = "terraform version 2>/dev/null | head -n1; ansible --version 2>/dev/null | head -n1; trivy --version 2>/dev/null | head -n1; gitleaks version 2>/dev/null; vault --version 2>/dev/null";
            else if (item.Id == "cli-cloud") cmd = "aws --version 2>&1; az version --output tsv 2>/dev/null | head -n1; gh --version 2>/dev/null | head -n1; act --version 2>/dev/null";
            else if (item.Id == "cli-py-mvn") cmd = "mvn -v 2>/dev/null | head -n1; \"$HOME/devops-sandboxes/pyvenv/bin/python\" --version 2>/dev/null; \"$HOME/devops-sandboxes/pyvenv/bin/pytest\" --version 2>/dev/null";
            else return "";
            WslExecResult vr = LabPlaygroundUI.RunWslCommand(cmd, 10000);
            string[] ls = (vr.Stdout ?? "").Replace("\r\n", "\n").Split('\n');
            List<string> clean = new List<string>();
            for (int i = 0; i < ls.Length; i++) { string s = ls[i].Trim(); if (s.Length > 0) clean.Add(s); }
            return string.Join("  |  ", clean.ToArray());
        }

        public static void ProbeOnStartupAsync(Dispatcher disp, Action onDone)
        {
            if (_autoProbedOnce || _busy || disp == null) return;
            _autoProbedOnce = true;
            _hostSummary = "Probing WSL2, Docker & all 39 sandboxes...";
            RefreshAllAsync(SandboxCatalog.BuildPrereqs(), SandboxCatalog35.BuildAll39(), disp, onDone ?? delegate { });
        }

        private static void AppendOut(string header, WslExecResult res)
        {
            lock (_logLock)
            {
                _console.AppendLine();
                _console.AppendLine("=== " + StripAnsi(header) + " ===");
                string so = StripAnsi(res.Stdout);
                string se = StripAnsi(res.Stderr);
                if (!string.IsNullOrEmpty(so)) _console.AppendLine(so);
                if (!string.IsNullOrEmpty(se)) _console.AppendLine("[stderr] " + se);
                _console.AppendLine("[EXIT " + res.ExitCode + " · " + res.ElapsedMs + " ms]");
                if (_console.Length > 45000) _console.Remove(0, _console.Length - 32000);
            }
        }

        private static void WriteScript(SandboxItem item)
        {
            string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(item.ScriptBody.Replace("\r\n", "\n")));
            string cmd = "mkdir -p ~/devops-sandboxes/scripts && printf '%s' '" + b64 + "' | base64 -d > ~/devops-sandboxes/scripts/" + item.Id + ".sh && chmod +x ~/devops-sandboxes/scripts/" + item.Id + ".sh";
            LabPlaygroundUI.RunWslCommand(cmd, 15000);
        }

        private static void WriteCompose(SandboxCardSpec c)
        {
            if (string.IsNullOrEmpty(c.ComposeYaml)) return;
            string hardened = InjectResourceLimits(c.ComposeYaml, c.Id, c.RamEst);
            string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(hardened.Replace("\r\n", "\n")));
            string cmd = "mkdir -p ~/devops-sandboxes/" + c.Id + " && printf '%s' '" + b64 + "' | base64 -d > ~/devops-sandboxes/" + c.Id + "/compose.yaml";
            LabPlaygroundUI.RunWslCommand(cmd, 15000);
        }

        private static void RefreshAllAsync(List<SandboxItem> prereqs, List<SandboxCardSpec> cards, Dispatcher disp, Action refreshUi)
        {
            if (_busy) return;
            _busy = true;
            refreshUi();
            Task.Run(delegate
            {
                WslExecResult mem = LabPlaygroundUI.RunWslCommand("free -h | awk 'NR==2{print \"RAM \" $3 \"/\" $2 \" (avail \" $7 \")\"}'; free -m | awk 'NR==2{print \"AVAIL_MB=\" $7}'; df -h / | awk 'NR==2{print \"Disk \" $4 \" free\"}'", 10000);
                // Probe running containers & CLIs cleanly in ONE fast WSL2 call!
                StringBuilder probe = new StringBuilder();
                for (int i = 0; i < prereqs.Count; i++)
                    probe.AppendLine("echo \"PR_" + prereqs[i].Id + "=$(" + prereqs[i].CheckCmd + ")\"");
                probe.AppendLine("echo \"RUNNING_CTRS=$(docker ps --format '{{.Names}}' 2>/dev/null | tr '\\n' ' ')\"");
                probe.AppendLine("echo \"ALL_CTRS=$(docker ps -a --format '{{.Names}}' 2>/dev/null | tr '\\n' ' ')\"");
                probe.AppendLine("docker ps --format 'UPTIME_{{.Name}}={{.RunningFor}}' 2>/dev/null || true");
                probe.AppendLine("docker system df --format 'DF_{{.Type}}={{.TotalCount}}|{{.Size}}|{{.Reclaimable}}' 2>/dev/null || true");
                probe.AppendLine("echo \"K3D_UP=$(k3d cluster list 2>/dev/null | grep -q 'devops-lab' && echo 1 || echo 0)\"");
                probe.AppendLine("echo \"KUBE_CTX=$([ -s \"$HOME/.kube/config\" ] && kubectl config current-context 2>/dev/null || echo NONE)\"");
                probe.AppendLine("docker stats --no-stream --format 'STAT_{{.Name}}={{.MemUsage}}|{{.CPUPerc}}' 2>/dev/null || true");
                WslExecResult pr = LabPlaygroundUI.RunWslCommand(probe.ToString(), 20000);

                Dictionary<string, string> next = new Dictionary<string, string>();
                Dictionary<string, string> nextMem = new Dictionary<string, string>();
                Dictionary<string, string> nextFull = new Dictionary<string, string>();
                Dictionary<string, string> nextUptime = new Dictionary<string, string>();
                Dictionary<string, double> nextMins = new Dictionary<string, double>();
                string nextCacheSum = "";
                string runningCtrs = "";
                string allCtrs = "";
                bool k3dUp = false;
                string kubeCtx = "NONE";
                string[] lines = (pr.Stdout ?? "").Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    string ln = lines[i].Trim();
                    int eq = ln.IndexOf('=');
                    if (eq < 0) continue;
                    string k = ln.Substring(0, eq);
                    string v = ln.Substring(eq + 1).Trim();
                    if (k.StartsWith("PR_")) next[k.Substring(3)] = v.Length > 22 ? v.Substring(0, 22) : v;
                    else if (k.StartsWith("STAT_"))
                    {
                        string ctrName = k.Substring(5);
                        string[] sp2 = v.Split('|');
                        string memPart = sp2.Length > 0 ? sp2[0].Split('/')[0].Trim() : "";
                        string cpuPart = sp2.Length > 1 ? sp2[1].Trim() : "";
                        if (memPart.Length > 0) nextMem[ctrName] = memPart;
                        nextFull[ctrName] = "Live Docker Stats: RAM " + (sp2.Length > 0 ? sp2[0].Trim() : "") + (cpuPart.Length > 0 ? (" · CPU " + cpuPart) : "");
                    }
                    else if (k.StartsWith("UPTIME_"))
                    {
                        string ctrName = k.Substring(7);
                        nextUptime[ctrName] = ShortenRunningFor(v);
                        nextMins[ctrName] = EstimateMinutesFromRunningFor(v);
                    }
                    else if (k == "DF_Images")
                    {
                        string[] spD = v.Split('|');
                        if (spD.Length >= 2)
                            nextCacheSum = "Docker Cache: " + spD[0].Trim() + " imgs (" + spD[1].Trim() + ")";
                    }
                    else if (k == "RUNNING_CTRS") runningCtrs = " " + v + " ";
                    else if (k == "ALL_CTRS") allCtrs = " " + v + " ";
                    else if (k == "K3D_UP") k3dUp = (v == "1");
                    else if (k == "KUBE_CTX") kubeCtx = v;
                }
                for (int i = 0; i < cards.Count; i++)
                {
                    SandboxCardSpec c = cards[i];
                    if (c.Mode == "k3d") next[c.Id] = k3dUp ? "UP" : "OFF";
                    else if (c.Id == "combo-cicd") next[c.Id] = (runningCtrs.Contains(" sb-c1-ops ") && k3dUp) ? "UP" : "OFF";
                    else if (c.Id == "combo-gitops") next[c.Id] = (runningCtrs.Contains(" sb-c2-vault ") && k3dUp) ? "UP" : "OFF";
                    else if (c.Mode == "compose")
                    {
                        string cn = ContainerForCard(c);
                        if (runningCtrs.Contains(" " + cn + " ")) next[c.Id] = "UP";
                        else if (allCtrs.Contains(" " + cn + " ")) next[c.Id] = "STOPPED";
                        else next[c.Id] = "OFF";
                    }
                    else
                    {
                        next[c.Id] = c.Mode == "hosted" ? "HOSTED" : "READY";
                    }
                }
                disp.BeginInvoke(new Action(delegate
                {
                    _status.Clear();
                    foreach (KeyValuePair<string, string> kv in next) _status[kv.Key] = kv.Value;
                    _ctrMem.Clear();
                    foreach (KeyValuePair<string, string> kv in nextMem) _ctrMem[kv.Key] = kv.Value;
                    _ctrFull.Clear();
                    foreach (KeyValuePair<string, string> kv in nextFull) _ctrFull[kv.Key] = kv.Value;
                    _ctrUptime.Clear();
                    foreach (KeyValuePair<string, string> kv in nextUptime) _ctrUptime[kv.Key] = kv.Value;
                    for (int ci = 0; ci < cards.Count; ci++)
                    {
                        SandboxCardSpec c = cards[ci];
                        if (next.ContainsKey(c.Id) && next[c.Id] == "UP" && (c.Mode == "compose" || c.Mode == "k3d"))
                        {
                            if (!_startedAtUtc.ContainsKey(c.Id))
                            {
                                string statCtr = c.Mode == "k3d" ? "k3d-devops-lab-server-0" : ContainerForCard(c);
                                double estM = 0;
                                if (!string.IsNullOrEmpty(statCtr) && nextMins.TryGetValue(statCtr, out estM))
                                    _startedAtUtc[c.Id] = DateTime.UtcNow.AddMinutes(-estM);
                                else
                                    _startedAtUtc[c.Id] = DateTime.UtcNow;
                            }
                        }
                        else
                        {
                            _startedAtUtc.Remove(c.Id);
                        }
                    }
                    _k3dUp = k3dUp;
                    _kubeCtx = kubeCtx;
                    _dockerCacheSummary = nextCacheSum;
                    List<string> sumParts = new List<string>();
                    _availRamMb = -1;
                    string[] mLines = (mem.Stdout ?? "").Replace("\r\n", "\n").Split('\n');
                    for (int mi = 0; mi < mLines.Length; mi++)
                    {
                        string ml = mLines[mi].Trim();
                        if (ml.StartsWith("AVAIL_MB=")) { int amb; if (int.TryParse(ml.Substring(9), out amb)) _availRamMb = amb; }
                        else if (ml.Length > 0) sumParts.Add(ml);
                    }
                    _hostSummary = string.Join("  ·  ", sumParts.ToArray());
                    _busy = false;
                    refreshUi();
                }));
            });
        }

        private static void RunCardCmdAsync(SandboxCardSpec c, string label, string cmd, bool writeYaml, Dispatcher disp, Action refreshUi)
        {
            if (string.IsNullOrEmpty(cmd)) return;
            string verb = label == "START" ? "PROVISIONING..." : (label == "DESTROY" ? "KILLING..." : (label == "STOP" ? "STOPPING..." : (label == "LOGS" ? "LOGS..." : "RUNNING...")));
            lock (_busyIds)
            {
                if (_busyIds.Contains(c.Id)) return;
                _busyIds.Add(c.Id);
                _busyAction[c.Id] = verb;
            }

            // Immediate live lifecycle feedback in BOTH top banner & console (works for all 39 + future sandboxes!)
            string nowTs = DateTime.Now.ToString("HH:mm:ss");
            _opKind = "working";
            _opCard = c;
            if (label == "START")
            {
                _opShortTag = "⚙ PROVISIONING · " + c.Badge;
                _opTitle = "⚙ PROVISIONING LAB · [" + c.Badge + "] " + c.Title + "...";
                _opDetails = "Applying mem_limit/pids_limit, pulling/starting " + c.Mode + " runtime & probing versions/ports (workspace: ~/devops-sandboxes/" + c.Id + ")...";
                AppendLineRaw("\n[" + nowTs + "] ⚙ PROVISIONING [" + c.Badge + "] " + c.Title + " (mode=" + c.Mode + ")...");
            }
            else if (label == "DESTROY")
            {
                _opShortTag = "🔥 KILLING · " + c.Badge;
                _opTitle = "🔥 KILLING & DESTROYING LAB · [" + c.Badge + "] " + c.Title + "...";
                _opDetails = "Force-stopping containers, removing Docker networks/volumes & cleaning ~/devops-sandboxes/" + c.Id + "...";
                AppendLineRaw("\n[" + nowTs + "] 🔥 KILLING & DESTROYING [" + c.Badge + "] " + c.Title + "...");
            }
            else if (label == "STOP")
            {
                _opShortTag = "⏹ STOPPING · " + c.Badge;
                _opTitle = "⏹ STOPPING LAB · [" + c.Badge + "] " + c.Title + "...";
                _opDetails = "Gracefully halting containers (volumes & workspace preserved for fast resume)...";
                AppendLineRaw("\n[" + nowTs + "] ⏹ STOPPING [" + c.Badge + "] " + c.Title + "...");
            }
            else
            {
                _opShortTag = "⚙ " + label + " · " + c.Badge;
                _opTitle = "⚙ RUNNING " + label + " · [" + c.Badge + "] " + c.Title + "...";
                _opDetails = "Executing sandbox action in WSL2 Ubuntu-24.04...";
                AppendLineRaw("\n[" + nowTs + "] ⚙ " + label + " [" + c.Badge + "] " + c.Title + "...");
            }
            refreshUi();

            Task.Run(delegate
            {
                if (label == "START" && c.Mode == "compose")
                {
                    string portConflicts = CheckHostPortConflicts(c);
                    if (!string.IsNullOrEmpty(portConflicts))
                    {
                        string cTitle = "⚠ PORT CONFLICT · [" + c.Badge + "] " + c.Title + " cannot start";
                        string cDet = portConflicts + "\nAction: Stop or Destroy the conflicting sandbox in the Active Running tray above, then click Start again.";
                        disp.BeginInvoke(new Action(delegate
                        {
                            AppendLineRaw("══════════════════════════════════════════════════════════════════\n[" + DateTime.Now.ToString("HH:mm:ss") + "] " + cTitle + "\n" + cDet + "\n══════════════════════════════════════════════════════════════════");
                            _opKind = "error";
                            _opTitle = cTitle;
                            _opDetails = cDet;
                            _opShortTag = "";
                            _opCard = c;
                            lock (_busyIds)
                            {
                                _busyIds.Remove(c.Id);
                                _busyAction.Remove(c.Id);
                            }
                            refreshUi();
                        }));
                        return;
                    }
                }
                if (writeYaml) WriteCompose(c);
                WslExecResult r = LabPlaygroundUI.RunWslCommand(cmd, 180000);
                WslExecResult st = LabPlaygroundUI.RunWslCommand(c.CheckCmd, 10000);
                string sv = (st.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "OFF";
                string statCtr = c.Mode == "k3d" ? "k3d-devops-lab-server-0" : ContainerForCard(c);
                string liveMemVal = "";
                string liveFullVal = "";
                string ctrsText = "";
                string versText = "";
                string hostRam = "";

                if (label == "START" && (r.ExitCode == 0 || sv == "UP"))
                {
                    ProbeProvisionedDetails(c, statCtr, out ctrsText, out versText, out liveMemVal, out liveFullVal, out hostRam);
                }
                else if (label == "STOP" || label == "DESTROY")
                {
                    hostRam = ProbeHostRamLine();
                }

                string secStr = (r.ElapsedMs / 1000.0).ToString("0.0") + "s";
                string doneTs = DateTime.Now.ToString("HH:mm:ss");
                StringBuilder summary = new StringBuilder();
                string nextKind = "info";
                string nextTitle = "";

                if (r.ExitCode != 0 && !(label == "START" && sv == "UP"))
                {
                    nextKind = "error";
                    nextTitle = "❌ " + label + " FAILED · [" + c.Badge + "] " + c.Title + " · " + secStr + " (Exit " + r.ExitCode + ")";
                    string errSnip = !string.IsNullOrEmpty(r.Stderr) ? r.Stderr.Trim() : (r.Stdout ?? "").Trim();
                    if (errSnip.Length > 320) errSnip = errSnip.Substring(0, 320) + "...";
                    summary.AppendLine("Status: " + sv + "  |  Workspace: ~/devops-sandboxes/" + c.Id);
                    if (errSnip.Length > 0) summary.AppendLine("Error: " + errSnip);
                }
                else if (label == "START")
                {
                    nextKind = "provisioned";
                    nextTitle = "✅ LAB PROVISIONED · [" + c.Badge + "] " + c.Title + "  ·  " + secStr + "  ·  Status: " + sv;
                    summary.AppendLine("Workspace: ~/devops-sandboxes/" + c.Id + "  |  Mode: " + c.Mode + "  |  Resource Guard: mem_limit + pids_limit active");
                    if (!string.IsNullOrEmpty(ctrsText)) summary.AppendLine("Running Runtime:\n" + ctrsText);
                    if (!string.IsNullOrEmpty(versText)) summary.AppendLine("Detected Versions: " + versText);
                    if (!string.IsNullOrEmpty(c.PortUrl)) summary.AppendLine("Access URL: " + c.PortUrl + " (localhost-only 127.0.0.1)");
                    if (!string.IsNullOrEmpty(liveFullVal) || !string.IsNullOrEmpty(hostRam))
                        summary.AppendLine("Resources: " + (!string.IsNullOrEmpty(liveFullVal) ? (liveFullVal + "  |  ") : "") + (!string.IsNullOrEmpty(hostRam) ? ("Host " + hostRam) : ""));
                    if (!string.IsNullOrEmpty(c.LoginNote)) summary.AppendLine("Auth / Credentials: " + c.LoginNote);
                    if (!string.IsNullOrEmpty(c.QuickCmd)) summary.AppendLine("Quick Command: " + c.QuickCmd);
                }
                else if (label == "STOP")
                {
                    nextKind = "stopped";
                    nextTitle = "⏹ LAB STOPPED · [" + c.Badge + "] " + c.Title + "  ·  " + secStr + "  ·  Status: " + sv;
                    summary.AppendLine("Containers gracefully halted. Volumes & workspace preserved at ~/devops-sandboxes/" + c.Id + " (click 'Start' to resume).");
                    if (!string.IsNullOrEmpty(hostRam)) summary.AppendLine("WSL2 Host: " + hostRam);
                }
                else if (label == "DESTROY")
                {
                    nextKind = "destroyed";
                    nextTitle = "🗑 LAB DESTROYED & CLEANED · [" + c.Badge + "] " + c.Title + "  ·  " + secStr + "  ·  Status: " + sv;
                    summary.AppendLine("Killed containers, removed networks/volumes & deleted ~/devops-sandboxes/" + c.Id + " cleanly.");
                    if (!string.IsNullOrEmpty(hostRam)) summary.AppendLine("Memory Reclaimed · WSL2 Host: " + hostRam);
                }
                else
                {
                    nextKind = "info";
                    nextTitle = "✓ " + label + " COMPLETE · [" + c.Badge + "] " + c.Title + "  ·  " + secStr;
                    string snip = (r.Stdout ?? "").Trim();
                    if (snip.Length > 260) snip = snip.Substring(0, 260) + "...";
                    summary.AppendLine(snip.Length > 0 ? snip : "Completed with exit code 0 (see live console below for full output).");
                }

                string reportBody = summary.ToString().TrimEnd();
                StringBuilder logBlock = new StringBuilder();
                logBlock.AppendLine("══════════════════════════════════════════════════════════════════");
                logBlock.AppendLine("[" + doneTs + "] " + nextTitle);
                if (reportBody.Length > 0) logBlock.AppendLine(reportBody);
                logBlock.AppendLine("══════════════════════════════════════════════════════════════════");

                disp.BeginInvoke(new Action(delegate
                {
                    AppendLineRaw(logBlock.ToString());
                    AppendOut(c.Badge + " · " + label + " RAW OUTPUT", r);
                    _status[c.Id] = sv.Length > 22 ? sv.Substring(0, 22) : sv;
                    if (!string.IsNullOrEmpty(statCtr))
                    {
                        if (sv == "UP" && liveMemVal.Length > 0)
                        {
                            _ctrMem[statCtr] = liveMemVal;
                            _ctrFull[statCtr] = "Live Docker Stats: " + liveFullVal;
                        }
                        else if (sv != "UP")
                        {
                            _ctrMem.Remove(statCtr);
                            _ctrFull.Remove(statCtr);
                        }
                    }
                    if (sv != "UP")
                    {
                        _uiReady.Remove(c.Id);
                        _uiHttpInfo.Remove(c.Id);
                        _startedAtUtc.Remove(c.Id);
                        if (!string.IsNullOrEmpty(statCtr)) _ctrUptime.Remove(statCtr);
                    }
                    else if (label == "START")
                    {
                        _startedAtUtc[c.Id] = DateTime.UtcNow;
                        if (!string.IsNullOrEmpty(statCtr)) _ctrUptime[statCtr] = "<1m";
                        if (IsLocalHttpUrl(c.PortUrl)) PollHttpReadinessAsync(c, disp, refreshUi);
                    }
                    if (!string.IsNullOrEmpty(hostRam)) _hostSummary = hostRam;
                    _opKind = nextKind;
                    _opTitle = nextTitle;
                    _opDetails = reportBody;
                    _opShortTag = "";
                    _opCard = c;
                    lock (_busyIds)
                    {
                        _busyIds.Remove(c.Id);
                        _busyAction.Remove(c.Id);
                    }
                    refreshUi();
                }));
            });
        }

        public static UIElement BuildTab(TrackerEngine eng, Dispatcher disp, Action refreshUi, Action<string> openDoc)
        {
            EnsureAutoStopTimer(disp, refreshUi);
            EnsureLiveStatsTimer(disp);
            List<SandboxItem> prereqs = SandboxCatalog.BuildPrereqs();
            List<SandboxCardSpec> allCards = SandboxCatalog35.BuildAll39();
            StackPanel root = new StackPanel();

            // Auto-probe Docker, CLIs & running containers once per app launch so 5/5 prereqs turn green automatically!
            if (!_autoProbedOnce && !_busy)
            {
                _autoProbedOnce = true;
                _hostSummary = "Probing WSL2, Docker & all 39 sandboxes...";
                disp.BeginInvoke(new Action(delegate { RefreshAllAsync(prereqs, allCards, disp, refreshUi); }));
            }

            List<SandboxCardSpec> runningCards = RunningCards();
            int upCnt = runningCards.Count;
            int preOk = prereqs.Count(p => _status.ContainsKey(p.Id) && _status[p.Id] == "UP");

            // Top Hero Banner (KodeKloud Playgrounds Vibe!)
            Border banner = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 11, 15, 11), Margin = new Thickness(0, 0, 0, 9) };
            Grid bg = new Grid();
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel bl = new StackPanel();
            bl.Children.Add(new TextBlock { Text = "KODEKLOUD-STYLE PLAYGROUNDS  ·  ALL 35 TOOLS + 4 COMBOS (39 SANDBOXES)  ·  " + upCnt + " RUNNING  ·  " + preOk + "/5 PREREQS", FontSize = 11.4, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap });
            string cacheSeg = !string.IsNullOrEmpty(_dockerCacheSummary) ? ("  ·  " + _dockerCacheSummary) : "";
            bl.Children.Add(new TextBlock { Text = _hostSummary + cacheSeg + "  ·  127.0.0.1-only · restart:no", FontSize = 10.4, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 12, 0) });
            bg.Children.Add(bl);

            WrapPanel br = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            Button refBtn = Theme.ActionButton(_busy ? "Working..." : "Refresh Status", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 10, 5, 10.8);
            refBtn.IsEnabled = !_busy; refBtn.Margin = new Thickness(0, 0, 5, 0);
            refBtn.Click += delegate { RefreshAllAsync(prereqs, allCards, disp, refreshUi); };
            br.Children.Add(refBtn);

            Button instAll = Theme.ActionButton("Install All CLIs + Docker", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 5, 10.8);
            instAll.IsEnabled = !_busy; instAll.Margin = new Thickness(0, 0, 5, 0);
            instAll.Click += delegate
            {
                if (_busy) return;
                _busy = true;
                _opKind = "working";
                _opCard = null;
                _opShortTag = "⬇ INSTALLING ALL CLIS";
                _opTitle = "⬇ INSTALLING ALL 5 PREREQUISITE PACKS (Docker + K8s + IaC + Cloud + Python/Maven)...";
                _opDetails = "Running 1-click WSL2 setup scripts sequentially and verifying binary versions...";
                AppendLineRaw("\n[" + DateTime.Now.ToString("HH:mm:ss") + "] ⬇ INSTALLING ALL 5 PREREQUISITE PACKS...");
                refreshUi();
                Task.Run(delegate
                {
                    List<string> installedSummary = new List<string>();
                    for (int pi = 0; pi < prereqs.Count; pi++)
                    {
                        SandboxItem pItem = prereqs[pi];
                        disp.BeginInvoke(new Action(delegate
                        {
                            _opTitle = "⬇ INSTALLING (" + (pi + 1) + "/5) · " + pItem.Title + "...";
                            _opDetails = "Tools: " + pItem.Tools;
                            refreshUi();
                        }));
                        WriteScript(pItem);
                        WslExecResult r = LabPlaygroundUI.RunWslCommand("bash ~/devops-sandboxes/scripts/" + pItem.Id + ".sh", 300000);
                        WslExecResult sr = LabPlaygroundUI.RunWslCommand(pItem.CheckCmd, 10000);
                        string sv = (sr.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "MISS";
                        string vers = ProbePrereqVersions(pItem);
                        installedSummary.Add((sv == "UP" ? "✓ " : "✗ ") + pItem.Title + (vers.Length > 0 ? (": " + vers) : ""));
                        disp.BeginInvoke(new Action(delegate
                        {
                            AppendLineRaw("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + (sv == "UP" ? "✅ INSTALLED" : "⚠ CHECK") + " · " + pItem.Title + (vers.Length > 0 ? (" — " + vers) : ""));
                            AppendOut("INSTALL · " + pItem.Title, r);
                            _status[pItem.Id] = sv.Length > 22 ? sv.Substring(0, 22) : sv;
                            refreshUi();
                        }));
                    }
                    string allSum = string.Join("\n", installedSummary.ToArray());
                    disp.BeginInvoke(new Action(delegate
                    {
                        _opKind = "installed";
                        _opTitle = "✅ ALL PREREQUISITE PACKS COMPLETED";
                        _opDetails = allSum;
                        _opShortTag = "";
                        _busy = false;
                        refreshUi();
                    }));
                });
            };
            br.Children.Add(instAll);

            Button wslCfgBtn = Theme.ActionButton("Cap WSL2 RAM", Theme.Card, Theme.BorderStrong, Theme.Sky, 10, 5, 10.8);
            wslCfgBtn.Margin = new Thickness(0, 0, 5, 0);
            wslCfgBtn.ToolTip = "Write recommended %USERPROFILE%\\.wslconfig (8GB RAM, 6 vCPU, gradual reclaim, sparseVhd) — backs up existing file first";
            wslCfgBtn.Click += delegate
            {
                if (!Theme.ConfirmToggle("Write recommended .wslconfig (8GB RAM · 6 vCPU · autoMemoryReclaim=gradual · sparseVhd=true)", true)) return;
                string msg = WriteRecommendedWslConfig();
                AppendOut(".WSLCONFIG GUARDRAIL", new WslExecResult { Stdout = msg, Stderr = "", ExitCode = msg.StartsWith("Wrote") ? 0 : 1, ElapsedMs = 1 });
                refreshUi();
            };
            br.Children.Add(wslCfgBtn);

            Button logPaneBtn = Theme.ActionButton(_showConsolePane ? "Logs Pane: ON" : "Show Logs Pane", _showConsolePane ? Theme.GreenBg : Theme.Card, _showConsolePane ? Theme.GreenBorder : Theme.BorderStrong, _showConsolePane ? Theme.GreenText : Theme.Sky, 10, 5, 10.8);
            logPaneBtn.Margin = new Thickness(0, 0, 5, 0);
            logPaneBtn.ToolTip = "Toggle docked right-side Execution Console & Quick WSL2 Command runner";
            logPaneBtn.Click += delegate { _showConsolePane = !_showConsolePane; refreshUi(); };
            br.Children.Add(logPaneBtn);

            string autoLbl = _autoStopMinutes > 0 ? ("Auto-Stop: " + _autoStopMinutes + "m") : "Auto-Stop: OFF";
            Button autoStopBtn = Theme.ActionButton(autoLbl, _autoStopMinutes > 0 ? Theme.BrushHex("#172033") : Theme.Card, _autoStopMinutes > 0 ? Theme.Warn : Theme.Border, _autoStopMinutes > 0 ? Theme.Warn : Theme.Muted, 9, 5, 10.4);
            autoStopBtn.Margin = new Thickness(0, 0, 5, 0);
            autoStopBtn.ToolTip = "KodeKloud-style RAM Guard: click to cycle 60m -> 120m -> OFF. Gracefully stops idle containers (volumes preserved) so heavy labs never eat RAM overnight.";
            autoStopBtn.Click += delegate
            {
                _autoStopMinutes = _autoStopMinutes == 60 ? 120 : (_autoStopMinutes == 120 ? 0 : 60);
                refreshUi();
            };
            br.Children.Add(autoStopBtn);

            Button liveStatsBtn = Theme.ActionButton(_liveStatsAuto ? "Live Stats: 15s" : "Live Stats: OFF", _liveStatsAuto ? Theme.GreenBg : Theme.Card, _liveStatsAuto ? Theme.GreenBorder : Theme.Border, _liveStatsAuto ? Theme.GreenText : Theme.Muted, 9, 5, 10.4);
            liveStatsBtn.Margin = new Thickness(0, 0, 5, 0);
            liveStatsBtn.ToolTip = "Auto-poll live container RAM/CPU/Uptime every 15s ONLY while sandboxes are running & this tab is open (0% CPU when idle)";
            liveStatsBtn.Click += delegate { _liveStatsAuto = !_liveStatsAuto; refreshUi(); };
            br.Children.Add(liveStatsBtn);

            Button killAll = Theme.ActionButton("Destroy All", Theme.Card, Theme.Danger, Theme.Danger, 10, 5, 10.8);
            killAll.IsEnabled = !_busy;
            killAll.Click += delegate
            {
                if (!Theme.ConfirmToggle("Destroy ALL running sandboxes & k3d cluster (frees RAM & volumes)", false)) return;
                _busy = true;
                _opKind = "working";
                _opCard = null;
                _opShortTag = "🔥 KILLING ALL LABS";
                _opTitle = "🔥 KILLING & DESTROYING ALL RUNNING SANDBOXES + K3D CLUSTER...";
                _opDetails = "Running 'docker compose down -v' across ~/devops-sandboxes/* and deleting k3d-devops-lab...";
                AppendLineRaw("\n[" + DateTime.Now.ToString("HH:mm:ss") + "] 🔥 KILLING & DESTROYING ALL RUNNING SANDBOXES...");
                refreshUi();
                Task.Run(delegate
                {
                    WslExecResult r = LabPlaygroundUI.RunWslCommand("for f in ~/devops-sandboxes/*/compose.yaml; do [ -f \"$f\" ] && docker compose -f \"$f\" down -v || true; done; (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster delete devops-lab || true); echo 'ALL_DESTROYED'", 120000);
                    string hostRam = ProbeHostRamLine();
                    string secStr = (r.ElapsedMs / 1000.0).ToString("0.0") + "s";
                    disp.BeginInvoke(new Action(delegate
                    {
                        AppendLineRaw("══════════════════════════════════════════════════════════════════\n[" + DateTime.Now.ToString("HH:mm:ss") + "] 🗑 ALL SANDBOXES DESTROYED & CLEANED (" + secStr + ") · " + hostRam + "\n══════════════════════════════════════════════════════════════════");
                        AppendOut("DESTROY ALL SANDBOXES", r);
                        for (int ci = 0; ci < allCards.Count; ci++)
                        {
                            SandboxCardSpec sc = allCards[ci];
                            if (sc.Mode == "compose" || sc.Mode == "k3d") _status[sc.Id] = "OFF";
                        }
                        _ctrMem.Clear();
                        _ctrFull.Clear();
                        _ctrUptime.Clear();
                        _startedAtUtc.Clear();
                        _uiReady.Clear();
                        _uiHttpInfo.Clear();
                        _k3dUp = false;
                        if (!string.IsNullOrEmpty(hostRam)) _hostSummary = hostRam;
                        _opKind = "destroyed";
                        _opTitle = "🗑 ALL SANDBOXES DESTROYED & CLEANED · " + secStr;
                        _opDetails = "Stopped & removed all compose stacks, volumes & k3d cluster.\nMemory Reclaimed · WSL2 Host: " + hostRam;
                        _opShortTag = "";
                        _busy = false;
                        refreshUi();
                    }));
                });
            };
            br.Children.Add(killAll);
            Grid.SetColumn(br, 1); bg.Children.Add(br);
            banner.Child = bg;
            root.Children.Add(banner);

            // STANDARD LIFECYCLE ACTIVITY & PROVISIONED/DESTROYED REPORT BANNER (All 39 + future sandboxes!)
            if (!string.IsNullOrEmpty(_opKind) && !string.IsNullOrEmpty(_opTitle))
            {
                bool isWork = (_opKind == "working");
                bool isOk = (_opKind == "provisioned" || _opKind == "installed");
                bool isDest = (_opKind == "destroyed");
                bool isErr = (_opKind == "error");
                MediaBrush opBg = isWork ? Theme.BrushHex("#132036") : (isOk ? Theme.BrushHex("#0A2018") : (isDest ? Theme.BrushHex("#241219") : (isErr ? Theme.BrushHex("#2A1115") : Theme.PanelSoft)));
                MediaBrush opBd = isWork ? Theme.Sky : (isOk ? Theme.GreenBorder : (isDest ? Theme.Danger : (isErr ? Theme.Danger : Theme.Warn)));
                MediaBrush opFg = isWork ? Theme.Sky : (isOk ? Theme.GreenText : (isDest ? Theme.BrushHex("#FDA4AF") : (isErr ? Theme.Danger : Theme.Warn)));

                Border opBanner = new Border
                {
                    Background = opBg, BorderBrush = opBd, BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11), Padding = new Thickness(13, 9, 13, 9),
                    Margin = new Thickness(0, 0, 0, 9)
                };
                StackPanel opSp = new StackPanel();
                Grid opHdr = new Grid();
                opHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                opHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                opHdr.Children.Add(new TextBlock { Text = _opTitle, FontSize = 11.4, FontWeight = FontWeights.Bold, Foreground = opFg, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });

                WrapPanel opBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                if (_opKind == "provisioned" && _opCard != null)
                {
                    SandboxCardSpec capOpCard = _opCard;
                    Button opSh = Theme.ActionButton("Open Shell", Theme.BrushHex("#132A4A"), Theme.Sky, Theme.Sky, 8, 3, 9.8);
                    opSh.Margin = new Thickness(6, 0, 4, 0);
                    opSh.Click += delegate { OpenInteractiveShell(capOpCard); };
                    opBtns.Children.Add(opSh);
                    if (!string.IsNullOrEmpty(capOpCard.PortUrl))
                    {
                        Button opUi = MakeOpenUiButton(capOpCard, 9.8);
                        opUi.Margin = new Thickness(0, 0, 4, 0);
                        opBtns.Children.Add(opUi);
                    }
                    if (!string.IsNullOrEmpty(capOpCard.QuickCmd))
                    {
                        Button opCpCmd = LabPlaygroundUI.MakeCopyButton(capOpCard.QuickCmd, "Copy Quick Cmd");
                        opCpCmd.Margin = new Thickness(0, 0, 4, 0);
                        opBtns.Children.Add(opCpCmd);
                    }
                }
                if (!isWork)
                {
                    Button opCp = LabPlaygroundUI.MakeCopyButton(_opTitle + "\n" + _opDetails, "Copy Details");
                    opCp.Margin = new Thickness(4, 0, 4, 0);
                    opBtns.Children.Add(opCp);
                    Button opDim = Theme.ActionButton("✕", Theme.Card, Theme.Border, Theme.Muted, 7, 2, 9.6);
                    opDim.ToolTip = "Dismiss status report";
                    opDim.Click += delegate { _opKind = ""; _opTitle = ""; _opDetails = ""; _opCard = null; refreshUi(); };
                    opBtns.Children.Add(opDim);
                }
                Grid.SetColumn(opBtns, 1);
                opHdr.Children.Add(opBtns);
                opSp.Children.Add(opHdr);

                if (!string.IsNullOrEmpty(_opDetails))
                {
                    TextBox detTb = LabPlaygroundUI.MakeSelectableText(_opDetails, Theme.BrushHex("#E2E8F0"), 10.4, "Consolas", false);
                    detTb.Margin = new Thickness(0, 6, 0, 0);
                    opSp.Children.Add(detTb);
                }
                opBanner.Child = opSp;
                root.Children.Add(opBanner);
            }

            // ACTIVE RUNNING SANDBOXES TOP BLADE — Instant visibility & 1-click controls without scrolling!
            if (runningCards.Count > 0)
            {
                Border activeBlade = new Border
                {
                    Background = Theme.BrushHex("#091C16"),
                    BorderBrush = Theme.GreenBorder,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11),
                    Padding = new Thickness(13, 9, 13, 9),
                    Margin = new Thickness(0, 0, 0, 9)
                };
                StackPanel abSp = new StackPanel();
                Grid abHdr = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                abHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                abHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                abHdr.Children.Add(new TextBlock
                {
                    Text = "● ACTIVE RUNNING SANDBOXES (" + runningCards.Count + " UP)  ·  " + (_autoStopMinutes > 0 ? ("Auto-Stop Guard: " + _autoStopMinutes + "m") : "Auto-Stop: OFF") + "  ·  Pinned at top",
                    FontSize = 10.8,
                    FontWeight = FontWeights.Bold,
                    Foreground = Theme.GreenText,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                });
                bool showingOnlyRun = (_catFilter == "Running");
                Button onlyRunBtn = Theme.ActionButton(showingOnlyRun ? "Show All 39 Cards" : "Filter: Running Only", showingOnlyRun ? Theme.BlueBg : Theme.Card, showingOnlyRun ? Theme.Sky : Theme.GreenBorder, showingOnlyRun ? Theme.Sky : Theme.GreenText, 9, 3, 9.8);
                onlyRunBtn.Click += delegate { _catFilter = showingOnlyRun ? "All" : "Running"; refreshUi(); };
                Grid.SetColumn(onlyRunBtn, 1);
                abHdr.Children.Add(onlyRunBtn);
                abSp.Children.Add(abHdr);

                for (int ri = 0; ri < runningCards.Count; ri++)
                {
                    SandboxCardSpec rc = runningCards[ri];
                    bool rcBusy;
                    lock (_busyIds) { rcBusy = _busyIds.Contains(rc.Id); }
                    MediaBrush rcAccent = Theme.BrushHex(rc.ColorHex);
                    string rcMem = GetLiveMem(rc);
                    string rcTip = GetLiveStatsTip(rc);

                    Border rowCard = new Border
                    {
                        Background = Theme.BrushHex("#0E251E"),
                        BorderBrush = Theme.BrushHex("#1F5442"),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(8),
                        Padding = new Thickness(10, 6, 10, 6),
                        Margin = new Thickness(0, 0, 0, ri == runningCards.Count - 1 ? 0 : 5)
                    };
                    Grid rg = new Grid();
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    WrapPanel rLeft = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                    Border rBadge = Theme.Pill(rc.Badge, Theme.PanelSoft, rcAccent, rcAccent, 8.6);
                    rBadge.Margin = new Thickness(0, 0, 7, 0);
                    rLeft.Children.Add(rBadge);
                    rLeft.Children.Add(new TextBlock { Text = rc.Title, FontSize = 11.4, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });

                    Border rMemPill = Theme.Pill(FormatRunningPillText(rc, rcBusy), Theme.PanelSoft, rcBusy ? Theme.Warn : Theme.GreenText, rcBusy ? Theme.Warn : Theme.GreenText, 8.5);
                    if (!string.IsNullOrEmpty(rcTip)) rMemPill.ToolTip = rcTip;
                    rMemPill.Margin = new Thickness(0, 0, 8, 0);
                    rLeft.Children.Add(rMemPill);

                    if (!string.IsNullOrEmpty(rc.PortUrl))
                        rLeft.Children.Add(new TextBlock { Text = rc.PortUrl, FontSize = 10, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
                    rg.Children.Add(rLeft);

                    WrapPanel rBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                    SandboxCardSpec capRc = rc;
                    Button rPty = Theme.ActionButton("Attach PTY", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 7, 3, 9.6);
                    rPty.Margin = new Thickness(0, 0, 4, 0);
                    rPty.ToolTip = "Attach directly inside this running sandbox in the embedded right-side Live PTY terminal (no external window!)";
                    rPty.Click += delegate { AttachToEmbeddedPty(capRc, disp, refreshUi); };
                    rBtns.Children.Add(rPty);

                    Button rSh = Theme.ActionButton("Pop Shell", Theme.BrushHex("#132A4A"), Theme.Sky, Theme.Sky, 7, 3, 9.6);
                    rSh.Margin = new Thickness(0, 0, 4, 0);
                    rSh.ToolTip = "Open an external WSL2 terminal window attached to this sandbox";
                    rSh.Click += delegate { OpenInteractiveShell(capRc); };
                    rBtns.Children.Add(rSh);

                    Button rFld = Theme.ActionButton("Folder", Theme.Card, Theme.Border, Theme.Muted, 7, 3, 9.6);
                    rFld.Margin = new Thickness(0, 0, 4, 0);
                    rFld.ToolTip = "Open ~/devops-sandboxes/" + capRc.Id + " in Windows File Explorer";
                    rFld.Click += delegate { OpenSandboxFolder(capRc, disp, refreshUi); };
                    rBtns.Children.Add(rFld);

                    string rcNoteRel = ResolveNotePath(eng, rc);
                    if (!string.IsNullOrEmpty(rcNoteRel) && openDoc != null)
                    {
                        string capNote = rcNoteRel;
                        Button rNotes = Theme.ActionButton("Notes", Theme.Card, Theme.BorderStrong, Theme.Indigo, 7, 3, 9.6);
                        rNotes.Margin = new Thickness(0, 0, 4, 0);
                        rNotes.ToolTip = "Open matching in-app deep SRE study notes (" + capNote + ")";
                        rNotes.Click += delegate { openDoc(capNote); };
                        rBtns.Children.Add(rNotes);
                    }

                    if (!string.IsNullOrEmpty(rc.PortUrl))
                    {
                        Button rUi = MakeOpenUiButton(capRc, 9.8);
                        rUi.Margin = new Thickness(0, 0, 4, 0);
                        rBtns.Children.Add(rUi);
                    }
                    if (!string.IsNullOrEmpty(rc.HelperLabel))
                    {
                        Button rHl = Theme.ActionButton(rc.HelperLabel, Theme.Card, Theme.Warn, Theme.Warn, 8, 3, 9.6);
                        rHl.IsEnabled = !rcBusy; rHl.Margin = new Thickness(0, 0, 4, 0);
                        rHl.Click += delegate { RunCardCmdAsync(capRc, capRc.HelperLabel.ToUpperInvariant(), capRc.HelperCmd, false, disp, refreshUi); };
                        rBtns.Children.Add(rHl);
                    }
                    Button rLog = Theme.ActionButton("Logs", Theme.Card, Theme.Border, Theme.Sky, 7, 3, 9.6);
                    rLog.IsEnabled = !rcBusy; rLog.Margin = new Thickness(0, 0, 4, 0);
                    rLog.Click += delegate { RunCardCmdAsync(capRc, "LOGS", capRc.LogsCmd, false, disp, refreshUi); };
                    rBtns.Children.Add(rLog);

                    Button rStop = Theme.ActionButton("Stop", Theme.Card, Theme.Border, Theme.Muted, 7, 3, 9.6);
                    rStop.IsEnabled = !rcBusy; rStop.Margin = new Thickness(0, 0, 4, 0);
                    rStop.Click += delegate { RunCardCmdAsync(capRc, "STOP", capRc.StopCmd, false, disp, refreshUi); };
                    rBtns.Children.Add(rStop);

                    Button rDel = Theme.ActionButton("Destroy", Theme.Card, Theme.Danger, Theme.Danger, 7, 3, 9.6);
                    rDel.IsEnabled = !rcBusy;
                    rDel.Click += delegate
                    {
                        if (!Theme.ConfirmToggle("Destroy '" + capRc.Title + "' & delete its lab volumes", false)) return;
                        RunCardCmdAsync(capRc, "DESTROY", capRc.DestroyCmd, false, disp, refreshUi);
                    };
                    rBtns.Children.Add(rDel);

                    Grid.SetColumn(rBtns, 1);
                    rg.Children.Add(rBtns);
                    rowCard.Child = rg;
                    abSp.Children.Add(rowCard);
                }

                activeBlade.Child = abSp;
                root.Children.Add(activeBlade);
            }

            if (_availRamMb > 0 && _availRamMb < 2048)
            {
                Border warnRam = new Border { Background = Theme.BrushArgb(255, 50, 32, 10), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 9) };
                warnRam.Child = new TextBlock { Text = "LOW WSL2 RAM WARNING: Only " + _availRamMb + " MB free (< 2 GB). Stop or Destroy idle containers before spinning up heavy stacks (Jenkins/SonarQube/k3d). All compose containers auto-enforce mem_limit & pids_limit.", FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap };
                root.Children.Add(warnRam);
            }

            if (_k3dUp && _kubeCtx != "k3d-devops-lab")
            {
                Border warnKube = new Border { Background = Theme.BrushArgb(255, 45, 28, 14), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 9) };
                Grid kg = new Grid();
                kg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                kg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                kg.Children.Add(new TextBlock { Text = "KUBECONFIG GUARD: k3d cluster 'devops-lab' is running, but current kubectl context is '" + (string.IsNullOrEmpty(_kubeCtx) ? "NONE" : _kubeCtx) + "' — kubectl may hit localhost:8080 (Jenkins) until merged!", FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center });
                Button fixKubeBtn = Theme.ActionButton("Fix Kubeconfig", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 10.5);
                fixKubeBtn.Margin = new Thickness(10, 0, 0, 0);
                fixKubeBtn.Click += delegate
                {
                    Task.Run(delegate
                    {
                        WslExecResult r = LabPlaygroundUI.RunWslCommand("k3d kubeconfig merge devops-lab --kubeconfig-switch-context && kubectl config current-context && kubectl get nodes", 15000);
                        disp.BeginInvoke(new Action(delegate
                        {
                            AppendOut("FIX KUBECONFIG", r);
                            if (r.ExitCode == 0) _kubeCtx = "k3d-devops-lab";
                            refreshUi();
                        }));
                    });
                };
                Grid.SetColumn(fixKubeBtn, 1); kg.Children.Add(fixKubeBtn);
                warnKube.Child = kg;
                root.Children.Add(warnKube);
            }

            // Collapsible Prerequisites Strip (5 1-Click Installers — stays collapsed while probing or once 5/5 Ready!)
            Expander preExp = new Expander
            {
                Header = "One-Time Prerequisites (" + preOk + "/5 Ready) — Docker Engine + CLI Packs (kubectl, helm, k3d, oc, terraform, ansible, trivy, aws, az, gh, act, maven, venv)",
                IsExpanded = (!_busy && preOk < 5),
                Foreground = Theme.GreenText,
                FontSize = 10.8,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 9),
                Background = Theme.PanelSoft,
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 6, 10, 8)
            };
            WrapPanel preRow = new WrapPanel { Margin = new Thickness(0, 7, 0, 0) };
            for (int pi = 0; pi < prereqs.Count; pi++)
            {
                SandboxItem it = prereqs[pi];
                bool ok = _status.ContainsKey(it.Id) && _status[it.Id] == "UP";
                Border pc = new Border { Background = ok ? Theme.GreenBg : Theme.Card, BorderBrush = ok ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(9, 6, 9, 6), Margin = new Thickness(0, 0, 6, 5) };
                WrapPanel pw = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                pw.Children.Add(new TextBlock { Text = (ok ? "✓ " : "") + it.Title + "  ", FontSize = 10.4, FontWeight = FontWeights.Bold, Foreground = ok ? Theme.GreenText : Theme.Text, VerticalAlignment = VerticalAlignment.Center });
                Button ib = Theme.ActionButton(ok ? "Reinstall" : "1-Click Install", ok ? Theme.Card : Theme.GreenBg, ok ? Theme.Border : Theme.GreenBorder, ok ? Theme.Muted : Theme.GreenText, 8, 2, 9.8);
                ib.IsEnabled = !_busy;
                SandboxItem capIt = it;
                ib.Click += delegate
                {
                    if (_busy) return;
                    _busy = true;
                    _opKind = "working";
                    _opCard = null;
                    _opShortTag = "⬇ INSTALLING · " + capIt.Id;
                    _opTitle = "⬇ INSTALLING PREREQUISITE · " + capIt.Title + "...";
                    _opDetails = "Tools: " + capIt.Tools + " — running 1-click WSL2 setup script & verifying binary versions...";
                    AppendLineRaw("\n[" + DateTime.Now.ToString("HH:mm:ss") + "] ⬇ INSTALLING " + capIt.Title + " (" + capIt.Tools + ")...");
                    refreshUi();
                    Task.Run(delegate
                    {
                        WriteScript(capIt);
                        WslExecResult r = LabPlaygroundUI.RunWslCommand("bash ~/devops-sandboxes/scripts/" + capIt.Id + ".sh", 300000);
                        WslExecResult sr = LabPlaygroundUI.RunWslCommand(capIt.CheckCmd, 10000);
                        string sv = (sr.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "MISS";
                        string vers = ProbePrereqVersions(capIt);
                        string secStr = (r.ElapsedMs / 1000.0).ToString("0.0") + "s";
                        disp.BeginInvoke(new Action(delegate
                        {
                            string hdrLine = (sv == "UP" ? "✅ INSTALLED · " : "⚠ CHECK INSTALL · ") + capIt.Title + " · " + secStr;
                            string detLine = "Tools: " + capIt.Tools + "\nStatus: " + sv + (vers.Length > 0 ? ("\nInstalled Versions: " + vers) : "");
                            AppendLineRaw("══════════════════════════════════════════════════════════════════\n[" + DateTime.Now.ToString("HH:mm:ss") + "] " + hdrLine + "\n" + detLine + "\n══════════════════════════════════════════════════════════════════");
                            AppendOut("INSTALL · " + capIt.Title + " RAW OUTPUT", r);
                            _status[capIt.Id] = sv.Length > 22 ? sv.Substring(0, 22) : sv;
                            _opKind = sv == "UP" ? "installed" : "error";
                            _opTitle = hdrLine;
                            _opDetails = detLine;
                            _opShortTag = "";
                            _busy = false;
                            refreshUi();
                        }));
                    });
                };
                pw.Children.Add(ib);
                pc.Child = pw;
                preRow.Children.Add(pc);
            }
            preExp.Content = preRow;
            root.Children.Add(preExp);

            // Filter Pills + Live Focus-Safe Search Box (pinned cleanly inside width)
            Grid fBar = new Grid { Margin = new Thickness(0, 0, 0, 9) };
            fBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
            WrapPanel pills = new WrapPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            string[] cats = new string[] { "All", "Running", "Combos", "Cloud", "Foundations", "SCM & CI/CD", "IaC & Python", "Containers & K8s", "Obs & GenAI" };
            Panel gridHost = new WrapPanel(); // replaced inside filterCards

            Action renderCards = delegate
            {
                gridHost.Children.Clear();
                string q = (_searchText ?? "").Trim().ToLowerInvariant();
                List<SandboxCardSpec> filtered = allCards.Where(c =>
                    (_catFilter == "All" || (_catFilter == "Running" ? IsCardRunning(c) : c.Category == _catFilter)) &&
                    (q.Length == 0 || c.Title.ToLowerInvariant().Contains(q) || c.Subtitle.ToLowerInvariant().Contains(q) || c.Badge.ToLowerInvariant().Contains(q) || c.Id.ToLowerInvariant().Contains(q))
                ).OrderByDescending(c => IsCardRunning(c) ? 1 : 0).ToList();
                for (int i = 0; i < filtered.Count; i++)
                    gridHost.Children.Add(BuildPlaygroundCard(filtered[i], eng, disp, refreshUi, openDoc));
                if (filtered.Count == 0)
                    gridHost.Children.Add(new TextBlock { Text = _catFilter == "Running" ? "No sandboxes are currently running. Start any sandbox below!" : "No matching sandbox cards.", Foreground = Theme.Muted, FontSize = 12, Margin = new Thickness(6, 12, 0, 12) });
            };

            for (int ci = 0; ci < cats.Length; ci++)
            {
                string ck = cats[ci];
                int cnt = ck == "All" ? allCards.Count : (ck == "Running" ? upCnt : allCards.Count(x => x.Category == ck));
                bool act = (_catFilter == ck);
                bool runHi = (ck == "Running" && upCnt > 0);
                MediaBrush cBg = act ? (runHi ? Theme.GreenBg : Theme.BlueBg) : (runHi ? Theme.BrushHex("#0C241C") : Theme.Card);
                MediaBrush cBd = act ? (runHi ? Theme.GreenBorder : Theme.Sky) : (runHi ? Theme.GreenBorder : Theme.Border);
                MediaBrush cFg = act ? (runHi ? Theme.GreenText : Theme.Sky) : (runHi ? Theme.GreenText : Theme.Muted);
                string cLbl = (runHi ? "● " : "") + ck + " (" + cnt + ")";
                Button cb = Theme.ActionButton(cLbl, cBg, cBd, cFg, 9, 4, 10.2);
                cb.Margin = new Thickness(0, 0, 5, 4);
                cb.Click += delegate { _catFilter = ck; refreshUi(); };
                pills.Children.Add(cb);
            }
            fBar.Children.Add(pills);

            TextBox srch = new TextBox { Text = _searchText, Height = 28, FontSize = 11.2, Padding = new Thickness(8, 4, 8, 4), HorizontalAlignment = HorizontalAlignment.Stretch, ToolTip = "Search all 39 sandboxes (e.g. jenkins, vault, aws, loki, ocp)" };
            srch.TextChanged += delegate { _searchText = srch.Text; renderCards(); };
            Grid.SetColumn(srch, 1); fBar.Children.Add(srch);
            root.Children.Add(fBar);

            renderCards();
            root.Children.Add(gridHost);

            // Split Viewport Layout: Independently scrollable Sandbox Catalog (Left) + Docked Live Console & Command Runner (Right)
            Grid shellGrid = new Grid();
            shellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 420 });

            ScrollViewer leftScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(0, 0, _showConsolePane ? 6 : 0, 8),
                Content = root
            };
            Grid.SetColumn(leftScroll, 0);
            shellGrid.Children.Add(leftScroll);

            if (_showConsolePane)
            {
                shellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
                shellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(_consoleWide ? 650 : 470), MinWidth = 320 });

                GridSplitter splitter = new GridSplitter
                {
                    Width = 4,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    ResizeDirection = GridResizeDirection.Columns,
                    ResizeBehavior = GridResizeBehavior.PreviousAndNext,
                    Background = Theme.Border,
                    ToolTip = "Drag to resize Sandbox Console pane"
                };
                Grid.SetColumn(splitter, 1);
                shellGrid.Children.Add(splitter);

                Border conCard = new Border
                {
                    Background = Theme.Panel,
                    BorderBrush = Theme.BorderStrong,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(11, 9, 11, 9),
                    Margin = new Thickness(4, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Stretch
                };
                Grid cGrid = new Grid();
                cGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
                cGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Quick Inspect + Cleanup Chips
                cGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Full-Height Live Logs
                cGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Quick Command Input + Hints

                // Row 0: Header Mode Switcher (Logs & Cmd | Live PTY) + View Controls
                Grid ch = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                ch.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ch.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                WrapPanel modeTabs = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                bool isPtyMode = (_rightPaneMode == "pty");
                Button tabLogs = Theme.ActionButton(_cmdRunning ? "● Running..." : "Logs & Cmd", !isPtyMode ? Theme.BlueBg : Theme.Card, !isPtyMode ? Theme.Sky : Theme.Border, !isPtyMode ? Theme.Sky : Theme.Muted, 8, 3, 9.6);
                tabLogs.Margin = new Thickness(0, 0, 4, 0);
                tabLogs.Click += delegate { _rightPaneMode = "logs"; refreshUi(); };
                modeTabs.Children.Add(tabLogs);

                Button tabPty = Theme.ActionButton("Live PTY (xterm)", isPtyMode ? Theme.GreenBg : Theme.Card, isPtyMode ? Theme.GreenBorder : Theme.Border, isPtyMode ? Theme.GreenText : Theme.Muted, 8, 3, 9.6);
                tabPty.ToolTip = "VS Code-grade interactive WSL2 terminal (ConPTY + xterm.js) right inside Sandbox Lab — Tab, Ctrl+C, vim, tcpdump & docker exec -it work natively!";
                tabPty.Click += delegate { _rightPaneMode = "pty"; refreshUi(); };
                modeTabs.Children.Add(tabPty);
                ch.Children.Add(modeTabs);

                WrapPanel cBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                if (!isPtyMode)
                {
                    Button wrapBtn = Theme.ActionButton(_consoleWrap ? "Wrap: ON" : "Wrap: OFF", _consoleWrap ? Theme.BlueBg : Theme.Card, _consoleWrap ? Theme.Sky : Theme.Border, _consoleWrap ? Theme.Sky : Theme.Muted, 6, 2, 9.2);
                    wrapBtn.Margin = new Thickness(0, 0, 3, 0);
                    wrapBtn.ToolTip = "Keep OFF for crisp unbroken Docker/kubectl tables (horizontal scroll); turn ON to wrap long lines";
                    wrapBtn.Click += delegate { _consoleWrap = !_consoleWrap; refreshUi(); };
                    cBtns.Children.Add(wrapBtn);

                    Button fMinus = Theme.ActionButton("A−", Theme.Card, Theme.Border, Theme.Muted, 5, 2, 9.2);
                    fMinus.Margin = new Thickness(0, 0, 2, 0);
                    fMinus.ToolTip = "Decrease console font size";
                    fMinus.Click += delegate { _consoleFontSize = Math.Max(8.8, _consoleFontSize - 0.8); refreshUi(); };
                    cBtns.Children.Add(fMinus);

                    Button fPlus = Theme.ActionButton("A+", Theme.Card, Theme.Border, Theme.Muted, 5, 2, 9.2);
                    fPlus.Margin = new Thickness(0, 0, 3, 0);
                    fPlus.ToolTip = "Increase console font size";
                    fPlus.Click += delegate { _consoleFontSize = Math.Min(15.0, _consoleFontSize + 0.8); refreshUi(); };
                    cBtns.Children.Add(fPlus);

                    Button cpLog = LabPlaygroundUI.MakeCopyButton(_console.ToString(), "Copy");
                    cpLog.Margin = new Thickness(0, 0, 3, 0);
                    cBtns.Children.Add(cpLog);

                    Button clr = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 6, 2, 9.2);
                    clr.Margin = new Thickness(0, 0, 3, 0);
                    clr.Click += delegate { lock (_logLock) { _console.Clear(); } refreshUi(); };
                    cBtns.Children.Add(clr);
                }

                Button wideBtn = Theme.ActionButton(_consoleWide ? "Normal" : "Wide", _consoleWide ? Theme.BlueBg : Theme.Card, _consoleWide ? Theme.Sky : Theme.Border, _consoleWide ? Theme.Sky : Theme.Muted, 6, 2, 9.2);
                wideBtn.Margin = new Thickness(0, 0, 3, 0);
                wideBtn.ToolTip = "Toggle wider right pane (470px ↔ 650px) — you can also drag the splitter";
                wideBtn.Click += delegate { _consoleWide = !_consoleWide; refreshUi(); };
                cBtns.Children.Add(wideBtn);

                Button wslBtn = Theme.ActionButton("WSL ↗", Theme.BrushHex("#132A4A"), Theme.Sky, Theme.Sky, 6, 2, 9.2);
                wslBtn.Margin = new Thickness(0, 0, 3, 0);
                wslBtn.ToolTip = "Pop out an external WSL2 Ubuntu-24.04 shell window";
                wslBtn.Click += delegate { OpenWslHostShell(); };
                cBtns.Children.Add(wslBtn);

                Button hideBtn = Theme.ActionButton("✕", Theme.Card, Theme.Border, Theme.Muted, 6, 2, 9.2);
                hideBtn.ToolTip = "Collapse right-side pane (re-open via 'Show Logs Pane' button)";
                hideBtn.Click += delegate { _showConsolePane = false; refreshUi(); };
                cBtns.Children.Add(hideBtn);

                Grid.SetColumn(cBtns, 1); ch.Children.Add(cBtns);
                Grid.SetRow(ch, 0); cGrid.Children.Add(ch);

                if (isPtyMode)
                {
                    // Row 1: Live PTY Quick Controls + 1-Click Attach Chips for Running Sandboxes
                    WrapPanel ptyBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
                    Button pPaste = Theme.ActionButton("Paste", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 7, 2, 9.4);
                    pPaste.Margin = new Thickness(0, 0, 4, 4);
                    pPaste.Click += delegate { XtermTerminalHost.PasteClipboard(); };
                    ptyBar.Children.Add(pPaste);

                    Button pCtrlC = Theme.ActionButton("Ctrl+C", Theme.Card, Theme.Warn, Theme.Warn, 7, 2, 9.4);
                    pCtrlC.Margin = new Thickness(0, 0, 4, 4);
                    pCtrlC.Click += delegate { XtermTerminalHost.SendCtrlC(); };
                    ptyBar.Children.Add(pCtrlC);

                    Button pClear = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 7, 2, 9.4);
                    pClear.Margin = new Thickness(0, 0, 4, 4);
                    pClear.Click += delegate { XtermTerminalHost.SendCtrlL(); };
                    ptyBar.Children.Add(pClear);

                    Button pRestart = Theme.ActionButton("Restart PTY", Theme.Card, Theme.Border, Theme.Muted, 7, 2, 9.4);
                    pRestart.Margin = new Thickness(0, 0, 6, 4);
                    pRestart.Click += delegate { XtermTerminalHost.Restart(); };
                    ptyBar.Children.Add(pRestart);

                    for (int ri = 0; ri < runningCards.Count; ri++)
                    {
                        SandboxCardSpec capR = runningCards[ri];
                        Button attB = Theme.ActionButton("Attach: " + capR.Badge, Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 7, 2, 9.2);
                        attB.Margin = new Thickness(0, 0, 4, 4);
                        attB.ToolTip = "Run docker exec -it into " + capR.Title + " inside this PTY";
                        attB.Click += delegate { AttachToEmbeddedPty(capR, disp, null); };
                        ptyBar.Children.Add(attB);
                    }
                    Grid.SetRow(ptyBar, 1); cGrid.Children.Add(ptyBar);

                    // Row 2: Full-Height Embedded xterm.js ConPTY Terminal
                    Border ptyWrap = new Border
                    {
                        Background = Theme.BrushHex("#04070F"),
                        BorderBrush = Theme.GreenBorder,
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(6),
                        VerticalAlignment = VerticalAlignment.Stretch
                    };
                    ptyWrap.Child = XtermTerminalHost.GetOrCreateElement(eng.RepoRoot, disp, double.NaN);
                    Grid.SetRow(ptyWrap, 2); cGrid.Children.Add(ptyWrap);

                    // Row 3: PTY Hint Bar
                    TextBlock ptyHint = new TextBlock
                    {
                        Text = "Full interactive WSL2 PTY (xterm.js + ConPTY)  ·  Tab, Ctrl+C, vim, htop, tcpdump & docker exec -it work natively!",
                        FontSize = 9.2,
                        Foreground = Theme.Subtle,
                        Margin = new Thickness(2, 6, 0, 0),
                        TextTrimming = TextTrimming.CharacterEllipsis
                    };
                    Grid.SetRow(ptyHint, 3); cGrid.Children.Add(ptyHint);
                }
                else
                {
                // Row 1: 1-Click Inspect + Docker Cache Cleanup Chips
                StackPanel chipStack = new StackPanel { Margin = new Thickness(0, 0, 0, 6) };
                WrapPanel qChips = new WrapPanel();
                string[,] diagCmds = new string[,]
                {
                    { "docker ps -a", "docker ps -a --format 'table {{.Names}}\\t{{.Image}}\\t{{.Status}}\\t{{.Ports}}'" },
                    { "docker images", "docker images --format 'table {{.Repository}}:{{.Tag}}\\t{{.Size}}\\t{{.CreatedSince}}'" },
                    { "docker df", "docker system df" },
                    { "docker stats", "docker stats --no-stream --format 'table {{.Name}}\\t{{.CPUPerc}}\\t{{.MemUsage}}'" },
                    { "docker net", "docker network ls --format 'table {{.Name}}\\t{{.Driver}}\\t{{.Scope}}'" },
                    { "k3d list", "k3d cluster list" },
                    { "kubectl", "kubectl get nodes -o wide" },
                    { "free -h", "free -h && echo && df -h /" }
                };
                for (int di = 0; di < diagCmds.GetLength(0); di++)
                {
                    string dLbl = diagCmds[di, 0];
                    string dCmd = diagCmds[di, 1];
                    Button db = Theme.ActionButton(dLbl, Theme.Card, Theme.Border, Theme.Sky, 6, 2, 9.2);
                    db.IsEnabled = !_cmdRunning;
                    db.Margin = new Thickness(0, 0, 4, 4);
                    db.ToolTip = "Run: " + dCmd;
                    db.Click += delegate { RunQuickCmdAsync(dCmd, disp, refreshUi); };
                    qChips.Children.Add(db);
                }

                Button pruneImgBtn = Theme.ActionButton("Prune Unused Images", Theme.BrushHex("#241B0E"), Theme.Warn, Theme.Warn, 7, 2, 9.2);
                pruneImgBtn.IsEnabled = !_cmdRunning;
                pruneImgBtn.Margin = new Thickness(0, 0, 4, 4);
                pruneImgBtn.ToolTip = "Remove all cached Docker images not used by any running container (frees GBs of disk; images will re-pull on next Start)";
                pruneImgBtn.Click += delegate
                {
                    if (!Theme.ConfirmToggle("Prune ALL unused cached Docker images (reclaims disk space; future sandbox starts will re-pull images)", false)) return;
                    RunQuickCmdAsync("docker image prune -a -f && echo && docker system df", disp, delegate { RefreshAllAsync(prereqs, allCards, disp, refreshUi); });
                };
                qChips.Children.Add(pruneImgBtn);

                Button pruneAllBtn = Theme.ActionButton("Prune System + Vols", Theme.BrushHex("#261216"), Theme.Danger, Theme.Danger, 7, 2, 9.2);
                pruneAllBtn.IsEnabled = !_cmdRunning;
                pruneAllBtn.Margin = new Thickness(0, 0, 4, 4);
                pruneAllBtn.ToolTip = "Full Docker cleanup: remove stopped containers, unused networks, unused images, build cache & dangling volumes";
                pruneAllBtn.Click += delegate
                {
                    if (!Theme.ConfirmToggle("Run full 'docker system prune -af --volumes' (removes all stopped containers, unused images, build cache & dangling volumes)", false)) return;
                    RunQuickCmdAsync("docker system prune -af --volumes && echo && docker system df", disp, delegate { RefreshAllAsync(prereqs, allCards, disp, refreshUi); });
                };
                qChips.Children.Add(pruneAllBtn);

                chipStack.Children.Add(qChips);
                Grid.SetRow(chipStack, 1); cGrid.Children.Add(chipStack);

                // Row 2: Full-Height Live Output Console (Unbroken aligned tables by default!)
                TextBox outTb = new TextBox
                {
                    Text = _console.Length > 0 ? _console.ToString() : "Click 'Start', 'Stop', 'Destroy', or any Quick Chip above — live lifecycle reports, detected versions & crisp command tables stream right here!",
                    IsReadOnly = true,
                    Background = Theme.BrushHex("#04070F"), Foreground = Theme.BrushHex("#CBD5E1"),
                    BorderBrush = Theme.Border, BorderThickness = new Thickness(1),
                    FontFamily = new MediaFontFamily("Consolas"), FontSize = _consoleFontSize,
                    TextWrapping = _consoleWrap ? TextWrapping.Wrap : TextWrapping.NoWrap,
                    VerticalContentAlignment = VerticalAlignment.Top,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = _consoleWrap ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto,
                    Padding = new Thickness(8, 7, 8, 7)
                };
                outTb.Loaded += delegate { outTb.ScrollToEnd(); };
                Grid.SetRow(outTb, 2); cGrid.Children.Add(outTb);

                // Row 3: Interactive Quick WSL2 Command Runner + Keyboard Hints
                StackPanel cmdWrap = new StackPanel { Margin = new Thickness(0, 7, 0, 0) };
                Grid cmdRow = new Grid();
                cmdRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                cmdRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                cmdRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                cmdRow.Children.Add(new TextBlock { Text = "$ ", FontFamily = new MediaFontFamily("Consolas"), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center });

                TextBox cmdTb = new TextBox
                {
                    Text = _quickCmdInput,
                    Height = 29,
                    Background = Theme.BrushHex("#060B16"),
                    Foreground = Theme.Text,
                    CaretBrush = Theme.Sky,
                    BorderBrush = Theme.BorderStrong,
                    BorderThickness = new Thickness(1),
                    FontFamily = new MediaFontFamily("Consolas"),
                    FontSize = 10.8,
                    Padding = new Thickness(7, 4, 7, 4),
                    VerticalContentAlignment = VerticalAlignment.Center,
                    ToolTip = "Type any WSL2 command (Enter=Run · ↑/↓=History · Esc=Clear input · 'clear'=Wipe logs)"
                };
                cmdTb.TextChanged += delegate { _quickCmdInput = cmdTb.Text; };
                cmdTb.PreviewKeyDown += delegate(object ks, KeyEventArgs ke)
                {
                    if (ke.Key == Key.Enter && !_cmdRunning)
                    {
                        string toRun = cmdTb.Text;
                        ke.Handled = true;
                        RunQuickCmdAsync(toRun, disp, refreshUi);
                    }
                    else if (ke.Key == Key.Up && _cmdHistory.Count > 0)
                    {
                        if (_cmdHistIdx <= 0) _cmdHistIdx = 0;
                        else _cmdHistIdx--;
                        cmdTb.Text = _cmdHistory[_cmdHistIdx];
                        cmdTb.CaretIndex = cmdTb.Text.Length;
                        ke.Handled = true;
                    }
                    else if (ke.Key == Key.Down && _cmdHistory.Count > 0)
                    {
                        if (_cmdHistIdx < _cmdHistory.Count - 1)
                        {
                            _cmdHistIdx++;
                            cmdTb.Text = _cmdHistory[_cmdHistIdx];
                            cmdTb.CaretIndex = cmdTb.Text.Length;
                        }
                        else
                        {
                            _cmdHistIdx = _cmdHistory.Count;
                            cmdTb.Text = "";
                        }
                        ke.Handled = true;
                    }
                    else if (ke.Key == Key.Escape)
                    {
                        cmdTb.Text = "";
                        ke.Handled = true;
                    }
                };
                Grid.SetColumn(cmdTb, 1); cmdRow.Children.Add(cmdTb);

                Button runBtn = Theme.ActionButton(_cmdRunning ? "..." : "Run", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 11, 4, 10.2);
                runBtn.IsEnabled = !_cmdRunning;
                runBtn.Margin = new Thickness(5, 0, 0, 0);
                runBtn.Click += delegate { RunQuickCmdAsync(cmdTb.Text, disp, refreshUi); };
                Grid.SetColumn(runBtn, 2); cmdRow.Children.Add(runBtn);
                cmdWrap.Children.Add(cmdRow);

                cmdWrap.Children.Add(new TextBlock
                {
                    Text = "Enter: Run  ·  ↑/↓: History (" + _cmdHistory.Count + ")  ·  Type 'clear' to wipe  ·  Switch to 'Live PTY' for interactive -it shells",
                    FontSize = 9.2,
                    Foreground = Theme.Subtle,
                    Margin = new Thickness(16, 4, 0, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });

                Grid.SetRow(cmdWrap, 3); cGrid.Children.Add(cmdWrap);
                }
                conCard.Child = cGrid;
                Grid.SetColumn(conCard, 2);
                shellGrid.Children.Add(conCard);
            }

            return shellGrid;
        }

        private static Border BuildPlaygroundCard(SandboxCardSpec c, TrackerEngine eng, Dispatcher disp, Action refreshUi, Action<string> openDoc)
        {
            string st = _status.ContainsKey(c.Id) ? _status[c.Id] : (c.Mode == "hosted" ? "HOSTED" : "READY");
            bool isUp = (st == "UP");
            bool cardBusy;
            lock (_busyIds) { cardBusy = _busyIds.Contains(c.Id); }
            MediaBrush accent = Theme.BrushHex(c.ColorHex);
            MediaBrush bd = isUp ? Theme.GreenBorder : (c.Category == "Combos" ? Theme.Warn : Theme.Border);
            MediaBrush bg = isUp ? Theme.BrushHex("#0C1E19") : Theme.Panel;
            MediaBrush stFg = cardBusy ? Theme.Warn : (isUp ? Theme.GreenText : (st == "MISS" ? Theme.Warn : (st == "HOSTED" ? Theme.Indigo : Theme.Muted)));

            Border card = new Border
            {
                Background = bg, BorderBrush = bd, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11), Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 8, 8), Width = 390
            };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new Border { Height = 3, Background = accent, CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 0, 0, 7) });

            Grid hdr = new Grid();
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border tag = Theme.Pill(c.Badge, Theme.PanelSoft, accent, accent, 8.8);
            tag.Margin = new Thickness(0, 0, 7, 0);
            hdr.Children.Add(tag);
            TextBlock ttl = new TextBlock { Text = c.Title, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = isUp ? Theme.GreenText : Theme.Text, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(ttl, 1); hdr.Children.Add(ttl);
            string statCtr = c.Mode == "k3d" ? "k3d-devops-lab-server-0" : ContainerForCard(c);
            string liveTip = "";
            if (isUp && !string.IsNullOrEmpty(statCtr))
                _ctrFull.TryGetValue(statCtr, out liveTip);
            string pillText = cardBusy ? GetBusyVerb(c.Id) : (isUp ? FormatRunningPillText(c, false) : st);
            Border sb = Theme.Pill(pillText, Theme.PanelSoft, stFg, stFg, 8.5);
            if (!string.IsNullOrEmpty(liveTip)) sb.ToolTip = liveTip;
            sb.Margin = new Thickness(6, 0, 0, 0);
            Grid.SetColumn(sb, 2); hdr.Children.Add(sb);
            sp.Children.Add(hdr);

            sp.Children.Add(new TextBlock { Text = c.Subtitle, FontSize = 10.6, Foreground = Theme.Muted, Margin = new Thickness(0, 4, 0, 2), TextWrapping = TextWrapping.Wrap });
            sp.Children.Add(new TextBlock { Text = c.Category + "  ·  " + c.RamEst + (!string.IsNullOrEmpty(c.PortUrl) ? "  ·  " + c.PortUrl : ""), FontSize = 9.8, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 7), TextTrimming = TextTrimming.CharacterEllipsis });

            WrapPanel btns = new WrapPanel();
            Button startB = Theme.ActionButton(c.Mode == "hosted" ? "Setup Guide" : (c.Mode == "cli" ? "Run / Init" : "Start"), Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 9, 3, 10.2);
            startB.IsEnabled = !cardBusy; startB.Margin = new Thickness(0, 0, 4, 3);
            startB.Click += delegate { RunCardCmdAsync(c, "START", c.StartCmd, c.Mode == "compose", disp, refreshUi); };
            btns.Children.Add(startB);

            // 1-Click Open Interactive Shell Session (supports unlimited parallel terminal windows!)
            Button shB = Theme.ActionButton("Open Shell", Theme.BrushHex("#132A4A"), Theme.Sky, Theme.Sky, 8, 3, 10);
            shB.Margin = new Thickness(0, 0, 4, 3);
            shB.ToolTip = "Open a new live interactive bash/sh terminal window directly inside this sandbox (run multiple sessions side-by-side!)";
            shB.Click += delegate { OpenInteractiveShell(c); };
            btns.Children.Add(shB);

            if (!string.IsNullOrEmpty(c.PortUrl))
            {
                Button openB = MakeOpenUiButton(c, 10);
                openB.Margin = new Thickness(0, 0, 4, 3);
                btns.Children.Add(openB);
            }
            if (!string.IsNullOrEmpty(c.HelperLabel))
            {
                Button hb = Theme.ActionButton(c.HelperLabel, Theme.Card, Theme.Warn, Theme.Warn, 8, 3, 9.8);
                hb.IsEnabled = !cardBusy; hb.Margin = new Thickness(0, 0, 4, 3);
                hb.Click += delegate { RunCardCmdAsync(c, c.HelperLabel.ToUpperInvariant(), c.HelperCmd, false, disp, refreshUi); };
                btns.Children.Add(hb);
            }
            if (c.Mode == "compose" || c.Mode == "k3d")
            {
                Button logB = Theme.ActionButton("Logs", Theme.Card, Theme.Border, Theme.Sky, 7, 3, 9.8);
                logB.IsEnabled = !cardBusy; logB.Margin = new Thickness(0, 0, 4, 3);
                logB.Click += delegate { RunCardCmdAsync(c, "LOGS", c.LogsCmd, false, disp, refreshUi); };
                btns.Children.Add(logB);

                Button stopB = Theme.ActionButton("Stop", Theme.Card, Theme.Border, Theme.Muted, 7, 3, 9.8);
                stopB.IsEnabled = !cardBusy; stopB.Margin = new Thickness(0, 0, 4, 3);
                stopB.Click += delegate { RunCardCmdAsync(c, "STOP", c.StopCmd, false, disp, refreshUi); };
                btns.Children.Add(stopB);

                Button delB = Theme.ActionButton("Destroy", Theme.Card, Theme.Danger, Theme.Danger, 7, 3, 9.8);
                delB.IsEnabled = !cardBusy; delB.Margin = new Thickness(0, 0, 4, 3);
                delB.Click += delegate
                {
                    if (!Theme.ConfirmToggle("Destroy '" + c.Title + "' & delete its lab volumes", false)) return;
                    RunCardCmdAsync(c, "DESTROY", c.DestroyCmd, false, disp, refreshUi);
                };
                btns.Children.Add(delB);
            }

            string cardNoteRel = ResolveNotePath(eng, c);
            if (!string.IsNullOrEmpty(cardNoteRel) && openDoc != null)
            {
                string capCardNote = cardNoteRel;
                Button notesB = Theme.ActionButton("Notes", Theme.Card, Theme.BorderStrong, Theme.Indigo, 7, 3, 9.8);
                notesB.Margin = new Thickness(0, 0, 0, 3);
                notesB.ToolTip = "Open matching in-app deep SRE notes (" + capCardNote + ")";
                notesB.Click += delegate { openDoc(capCardNote); };
                btns.Children.Add(notesB);
            }
            sp.Children.Add(btns);

            Expander exp = new Expander { Header = "Guide, Quick Cmd & 3 Practice Drills", FontSize = 10, Foreground = Theme.Sky, Margin = new Thickness(0, 4, 0, 0), Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
            Border gb = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 6, 8, 6), Margin = new Thickness(0, 4, 0, 0) };
            StackPanel gsp = new StackPanel();
            gsp.Children.Add(LabPlaygroundUI.MakeSelectableText(c.Guide, Theme.Text, 10.4, "Segoe UI", false));
            if (!string.IsNullOrEmpty(c.LoginNote))
            {
                TextBox lnTb = LabPlaygroundUI.MakeSelectableText("Auth/Note: " + c.LoginNote, Theme.Warn, 10, "Segoe UI", false);
                lnTb.Margin = new Thickness(0, 4, 0, 0);
                gsp.Children.Add(lnTb);
            }
            if (!string.IsNullOrEmpty(c.QuickCmd))
            {
                Grid qcRow = new Grid { Margin = new Thickness(0, 5, 0, 0) };
                qcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                qcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                TextBox qcTb = LabPlaygroundUI.MakeSelectableText("$ " + c.QuickCmd, Theme.GreenText, 9.8, "Consolas", false);
                qcTb.VerticalAlignment = VerticalAlignment.Center;
                qcRow.Children.Add(qcTb);
                WrapPanel qcBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                Button runQc = Theme.ActionButton("Run", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 7, 2, 9.4);
                runQc.IsEnabled = !_cmdRunning;
                runQc.Margin = new Thickness(6, 0, 4, 0);
                runQc.ToolTip = "Run this quick command directly in the right-side Sandbox Console";
                string capQCmd = c.QuickCmd;
                runQc.Click += delegate { _quickCmdInput = capQCmd; RunQuickCmdAsync(capQCmd, disp, refreshUi); };
                qcBtns.Children.Add(runQc);
                Button cpCmd = LabPlaygroundUI.MakeCopyButton(c.QuickCmd, "Copy");
                cpCmd.VerticalAlignment = VerticalAlignment.Center;
                qcBtns.Children.Add(cpCmd);
                Grid.SetColumn(qcBtns, 1); qcRow.Children.Add(qcBtns);
                gsp.Children.Add(qcRow);
            }

            // 3 Clickable Runnable Mini-Drills (Standard across all 39 + future sandboxes!)
            string[,] drills = GetMiniDrills(c);
            if (drills.GetLength(0) > 0)
            {
                gsp.Children.Add(new TextBlock { Text = "3 PRACTICE DRILLS (1-CLICK RUN IN CONSOLE)", FontSize = 9.2, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 7, 0, 3) });
                for (int di = 0; di < drills.GetLength(0); di++)
                {
                    string dTitle = drills[di, 0];
                    string dCmd = drills[di, 1];
                    Grid dRow = new Grid { Margin = new Thickness(0, 2, 0, 2) };
                    dRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    dRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    TextBlock dLbl = new TextBlock { Text = dTitle, FontSize = 9.8, Foreground = Theme.BrushHex("#CBD5E1"), VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = "$ " + dCmd };
                    dRow.Children.Add(dLbl);
                    WrapPanel dBtns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                    Button dRun = Theme.ActionButton("Run", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 6, 1, 9.0);
                    dRun.IsEnabled = !_cmdRunning;
                    dRun.Margin = new Thickness(5, 0, 3, 0);
                    dRun.ToolTip = "$ " + dCmd;
                    dRun.Click += delegate { _quickCmdInput = dCmd; RunQuickCmdAsync(dCmd, disp, refreshUi); };
                    dBtns.Children.Add(dRun);
                    Button dCp = LabPlaygroundUI.MakeCopyButton(dCmd, "Copy");
                    dBtns.Children.Add(dCp);
                    Grid.SetColumn(dBtns, 1); dRow.Children.Add(dBtns);
                    gsp.Children.Add(dRow);
                }
            }
            WrapPanel gBtns = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            string fullGuide = c.Guide + (!string.IsNullOrEmpty(c.LoginNote) ? "\nAuth/Note: " + c.LoginNote : "");
            Button cpGuide = LabPlaygroundUI.MakeCopyButton(fullGuide, "Copy Guide");
            cpGuide.Margin = new Thickness(0, 0, 4, 0);
            gBtns.Children.Add(cpGuide);

            Button ptyAttB = Theme.ActionButton("Attach PTY", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 7, 2, 9.2);
            ptyAttB.Margin = new Thickness(0, 0, 4, 0);
            ptyAttB.ToolTip = "Attach inside this sandbox in the right-side embedded xterm.js terminal";
            ptyAttB.Click += delegate { AttachToEmbeddedPty(c, disp, refreshUi); };
            gBtns.Children.Add(ptyAttB);

            Button fldB = Theme.ActionButton("Open Folder", Theme.Card, Theme.Border, Theme.Sky, 7, 2, 9.2);
            fldB.Margin = new Thickness(0, 0, 4, 0);
            fldB.ToolTip = "Open ~/devops-sandboxes/" + c.Id + " in Windows File Explorer";
            fldB.Click += delegate { OpenSandboxFolder(c, disp, refreshUi); };
            gBtns.Children.Add(fldB);

            if (!string.IsNullOrEmpty(c.ComposeYaml))
            {
                Button ymlB = Theme.ActionButton("View YAML", Theme.Card, Theme.Border, Theme.Muted, 7, 2, 9.2);
                ymlB.ToolTip = "Print hardened compose.yaml (with mem_limit, pids_limit, labels & restart:no) into the right console";
                ymlB.Click += delegate { InspectComposeYaml(c, refreshUi); };
                gBtns.Children.Add(ymlB);
            }
            gsp.Children.Add(gBtns);
            gb.Child = gsp;
            exp.Content = gb;
            sp.Children.Add(exp);

            card.Child = sp;
            return card;
        }
    }
}
