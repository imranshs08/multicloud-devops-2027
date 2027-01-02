using System;
using System.Collections.Generic;

namespace DevOps2027Tracker
{
    public class SandboxCardSpec
    {
        public string Id { get; set; }
        public string Category { get; set; } // Combos, Cloud, Foundations, SCM & CI/CD, IaC & Python, Containers & K8s, Obs & GenAI
        public string Badge { get; set; }
        public string ColorHex { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string RamEst { get; set; }
        public string PortUrl { get; set; }
        public string Mode { get; set; } // "compose", "k3d", "cli", "hosted"
        public string CheckCmd { get; set; }
        public string ComposeYaml { get; set; }
        public string StartCmd { get; set; }
        public string StopCmd { get; set; }
        public string DestroyCmd { get; set; }
        public string LogsCmd { get; set; }
        public string HelperLabel { get; set; }
        public string HelperCmd { get; set; }
        public string Guide { get; set; }
        public string LoginNote { get; set; }
        public string QuickCmd { get; set; }
    }

    public static class SandboxCatalog35
    {
        private static string CName(string id) { return "sb-" + id; }

        private static SandboxCardSpec SimpleCompose(
            string id, string cat, string badge, string color, string title, string sub, string ram,
            string portUrl, string yaml, string logsTarget, string helperLbl, string helperCmd,
            string guide, string login, string quick)
        {
            string dir = "~/devops-sandboxes/" + id;
            return new SandboxCardSpec
            {
                Id = id, Category = cat, Badge = badge, ColorHex = color, Title = title, Subtitle = sub,
                RamEst = ram, PortUrl = portUrl, Mode = "compose",
                CheckCmd = "docker ps --format '{{.Names}}' 2>/dev/null | grep -qx '" + logsTarget + "' && echo UP || (docker ps -a --format '{{.Names}}' 2>/dev/null | grep -qx '" + logsTarget + "' && echo STOPPED || echo OFF)",
                ComposeYaml = yaml,
                StartCmd = "docker compose -f " + dir + "/compose.yaml up -d",
                StopCmd = "docker compose -f " + dir + "/compose.yaml stop",
                DestroyCmd = "docker compose -f " + dir + "/compose.yaml down -v && rm -rf " + dir,
                LogsCmd = "docker logs --tail 50 " + logsTarget,
                HelperLabel = helperLbl, HelperCmd = helperCmd,
                Guide = guide, LoginNote = login, QuickCmd = quick
            };
        }

        private static SandboxCardSpec CliOrHosted(
            string id, string cat, string badge, string color, string title, string sub, string mode,
            string portUrl, string checkCmd, string startCmd, string helperLbl, string helperCmd,
            string guide, string login, string quick)
        {
            return new SandboxCardSpec
            {
                Id = id, Category = cat, Badge = badge, ColorHex = color, Title = title, Subtitle = sub,
                RamEst = mode == "hosted" ? "Hosted ($0)" : "0–50 MB",
                PortUrl = portUrl, Mode = mode,
                CheckCmd = checkCmd, StartCmd = startCmd,
                StopCmd = "echo 'No daemon to stop.'",
                DestroyCmd = "rm -rf ~/devops-sandboxes/" + id + " && echo 'Cleaned sandbox workspace.'",
                LogsCmd = checkCmd,
                HelperLabel = helperLbl, HelperCmd = helperCmd,
                Guide = guide, LoginNote = login, QuickCmd = quick
            };
        }

        public static List<SandboxCardSpec> BuildAll39()
        {
            List<SandboxCardSpec> list = new List<SandboxCardSpec>();

            // ===========================
            // 4 MULTI-TOOL COMBO STACKS
            // ===========================
            list.Add(new SandboxCardSpec
            {
                Id = "combo-cicd", Category = "Combos", Badge = "COMBO 1", ColorHex = "#FBBF24",
                Title = "Jenkins + Ansible + Terraform + k3d K8s",
                Subtitle = "Full CI/CD + IaC + Kubernetes lab wired together",
                RamEst = "~2.5–3.5 GB", PortUrl = "http://localhost:8080", Mode = "compose",
                CheckCmd = "(docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-c1-ops') && (k3d cluster list 2>/dev/null | grep -q 'devops-lab') && echo UP || echo OFF",
                ComposeYaml =
                    "services:\n" +
                    "  jenkins:\n    image: jenkins/jenkins:lts-jdk17\n    container_name: sb-c1-jenkins\n    ports: [\"127.0.0.1:8080:8080\",\"127.0.0.1:50000:50000\"]\n    volumes: [jenkins_home:/var/jenkins_home]\n    restart: \"no\"\n" +
                    "  ops-toolbox:\n    image: python:3.12-slim\n    container_name: sb-c1-ops\n    command: sleep infinity\n    working_dir: /workspace\n    volumes: [\"./workspace:/workspace\"]\n    restart: \"no\"\n" +
                    "volumes:\n  jenkins_home:\n",
                StartCmd = "mkdir -p ~/devops-sandboxes/combo-cicd/workspace && docker compose -f ~/devops-sandboxes/combo-cicd/compose.yaml up -d && (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster start devops-lab || k3d cluster create devops-lab --agents 1 -p '8081:80@loadbalancer') && k3d kubeconfig merge devops-lab --kubeconfig-switch-context",
                StopCmd = "docker compose -f ~/devops-sandboxes/combo-cicd/compose.yaml stop && (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster stop devops-lab || true)",
                DestroyCmd = "docker compose -f ~/devops-sandboxes/combo-cicd/compose.yaml down -v && (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster delete devops-lab || true) && rm -rf ~/devops-sandboxes/combo-cicd",
                LogsCmd = "docker ps --format 'table {{.Names}}\\t{{.Status}}\\t{{.Ports}}' && kubectl get nodes",
                HelperLabel = "Jenkins Pass", HelperCmd = "docker exec sb-c1-jenkins cat /var/jenkins_home/secrets/initialAdminPassword",
                Guide = "Spins up Jenkins LTS (8080), shared ops toolbox (/workspace), AND a real 2-node k3d Kubernetes cluster. Run Terraform, Ansible & kubectl together end-to-end!",
                LoginNote = "Click 'Jenkins Pass' once booted to retrieve the live initial admin token.",
                QuickCmd = "kubectl get nodes && terraform -version && ansible --version"
            });

            list.Add(new SandboxCardSpec
            {
                Id = "combo-gitops", Category = "Combos", Badge = "COMBO 2", ColorHex = "#A78BFA",
                Title = "k3d + Argo CD + HashiCorp Vault (GitOps)",
                Subtitle = "Pull-based GitOps delivery with Vault secrets",
                RamEst = "~2.5–3.2 GB", PortUrl = "http://localhost:8200", Mode = "compose",
                CheckCmd = "(docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-c2-vault') && (k3d cluster list 2>/dev/null | grep -q 'devops-lab') && echo UP || echo OFF",
                ComposeYaml =
                    "services:\n  vault:\n    image: hashicorp/vault:1.17\n    container_name: sb-c2-vault\n    ports: [\"127.0.0.1:8200:8200\"]\n    environment:\n      VAULT_DEV_ROOT_TOKEN_ID: local-dev-root\n      VAULT_DEV_LISTEN_ADDRESS: 0.0.0.0:8200\n    cap_add: [IPC_LOCK]\n    restart: \"no\"\n",
                StartCmd = "docker compose -f ~/devops-sandboxes/combo-gitops/compose.yaml up -d && (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster start devops-lab || k3d cluster create devops-lab --agents 1 -p '8081:80@loadbalancer') && k3d kubeconfig merge devops-lab --kubeconfig-switch-context",
                StopCmd = "docker compose -f ~/devops-sandboxes/combo-gitops/compose.yaml stop && (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster stop devops-lab || true)",
                DestroyCmd = "docker compose -f ~/devops-sandboxes/combo-gitops/compose.yaml down -v && rm -rf ~/devops-sandboxes/combo-gitops",
                LogsCmd = "docker logs --tail 40 sb-c2-vault && kubectl get pods -n argocd 2>/dev/null || echo 'Install Argo CD in k3d via helper cmd!'",
                HelperLabel = "Install ArgoCD", HelperCmd = "kubectl create namespace argocd 2>/dev/null || true; kubectl apply -n argocd -f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml",
                Guide = "Starts Vault dev server (8200) + k3d cluster. Click 'Install ArgoCD' to deploy Argo CD straight into the argocd namespace!",
                LoginNote = "Vault dev token is local-only (local-dev-root) on 127.0.0.1:8200 — never use dev mode in prod!",
                QuickCmd = "kubectl -n argocd get pods 2>/dev/null || true; VAULT_ADDR=http://127.0.0.1:8200 vault status"
            });

            list.Add(SimpleCompose(
                "combo-sec", "Combos", "COMBO 3", "#F87171",
                "SonarQube + Local Registry (DevSecOps Gate)", "SAST quality gate + private image registry + Trivy",
                "~2.5–3.2 GB", "http://localhost:9000",
                "services:\n  sonarqube:\n    image: sonarqube:lts-community\n    container_name: sb-c3-sonar\n    ports: [\"127.0.0.1:9000:9000\"]\n    environment:\n      SONAR_ES_BOOTSTRAP_CHECKS_DISABLE: \"true\"\n    volumes: [sonar_data:/opt/sonarqube/data]\n    restart: \"no\"\n  registry:\n    image: registry:2\n    container_name: sb-c3-registry\n    ports: [\"127.0.0.1:5000:5000\"]\n    restart: \"no\"\nvolumes:\n  sonar_data:\n",
                "sb-c3-sonar", "Check Registry", "curl -sS http://localhost:5000/v2/_catalog",
                "Spins up SonarQube Community (localhost:9000) + local Docker Registry (localhost:5000). Pair with local Trivy & Gitleaks CLIs!",
                "Default SonarQube first login: admin / admin (prompts to change on first sign-in).",
                "trivy image nginx:1.27-alpine --severity CRITICAL,HIGH"
            ));

            list.Add(SimpleCompose(
                "combo-obs", "Combos", "COMBO 4", "#38BDF8",
                "Prometheus + Grafana + Loki + Jaeger (Obs Stack)", "Full 3-pillar Metrics, Logs & Traces stack in 1 click!",
                "~1.4–2.0 GB", "http://localhost:3000",
                "services:\n  prometheus:\n    image: prom/prometheus:latest\n    container_name: sb-c4-prom\n    ports: [\"127.0.0.1:9090:9090\"]\n    restart: \"no\"\n  grafana:\n    image: grafana/grafana:latest\n    container_name: sb-c4-grafana\n    ports: [\"127.0.0.1:3000:3000\"]\n    restart: \"no\"\n  loki:\n    image: grafana/loki:3.1.0\n    container_name: sb-c4-loki\n    ports: [\"127.0.0.1:3100:3100\"]\n    restart: \"no\"\n  jaeger:\n    image: jaegertracing/all-in-one:latest\n    container_name: sb-c4-jaeger\n    ports: [\"127.0.0.1:16686:16686\",\"127.0.0.1:4317:4317\",\"127.0.0.1:4318:4318\"]\n    restart: \"no\"\n",
                "sb-c4-grafana", "Ports Health", "curl -sS -o /dev/null -w 'prom=%{http_code} ' http://localhost:9090/-/healthy; curl -sS -o /dev/null -w 'graf=%{http_code} ' http://localhost:3000/api/health; curl -sS -o /dev/null -w 'loki=%{http_code} ' http://localhost:3100/ready; curl -sS -o /dev/null -w 'jaeger=%{http_code}\\n' http://localhost:16686",
                "One-click 3-pillar stack: Grafana (3000), Prometheus (9090), Loki (3100), Jaeger UI (16686) with OTLP gRPC/HTTP (4317/4318)!",
                "Grafana default login: admin / admin (prompts to update locally).",
                "curl -sS -o /dev/null -w 'prom=%{http_code} ' http://localhost:9090/-/healthy; curl -sS -o /dev/null -w 'graf=%{http_code} ' http://localhost:3000/api/health; curl -sS -o /dev/null -w 'loki=%{http_code} ' http://localhost:3100/ready; curl -sS -o /dev/null -w 'jaeger=%{http_code}\\n' http://localhost:16686"
            ));

            // ===========================
            // 1. CLOUD (2)
            // ===========================
            list.Add(SimpleCompose(
                "aws", "Cloud", "AWS", "#FB923C",
                "AWS (LocalStack $0 Emulator + CLI Guide)", "S3 · SQS · SNS · DynamoDB · IAM · Lambda locally",
                "~550 MB", "http://localhost:4566/_localstack/health",
                "services:\n  localstack:\n    image: localstack/localstack:latest\n    container_name: sb-aws\n    ports: [\"127.0.0.1:4566:4566\"]\n    environment:\n      - SERVICES=s3,sqs,sns,dynamodb,iam,sts,lambda\n    restart: \"no\"\n",
                "sb-aws", "Test S3", "AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 s3 mb s3://demo && AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 s3 ls",
                "Real AWS emulator at localhost:4566! For a real AWS account: run 'aws configure sso' in WSL2 and set a $10 AWS Budget alert first.",
                "LocalStack uses dummy creds test/test strictly on 127.0.0.1:4566.",
                "AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 sqs create-queue --queue-name lab-q && AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 sqs list-queues"
            ));

            list.Add(SimpleCompose(
                "azure", "Cloud", "AZURE", "#38BDF8",
                "Microsoft Azure (Azurite $0 + az CLI Guide)", "Local Blob / Queue / Table storage emulator",
                "~120 MB", "http://127.0.0.1:10000",
                "services:\n  azurite:\n    image: mcr.microsoft.com/azure-storage/azurite:latest\n    container_name: sb-azure\n    ports: [\"127.0.0.1:10000:10000\",\"127.0.0.1:10001:10001\",\"127.0.0.1:10002:10002\"]\n    restart: \"no\"\n",
                "sb-azure", "az Login Info", "echo 'Real Azure: run az login --use-device-code in WSL2 terminal & set $10 Budget!' && az version 2>/dev/null || echo 'Install CLI Pack C first'",
                "Azurite emulates Azure Blob (10000), Queue (10001) & Table (10002) locally at $0! For real Azure VNets/RBAC/KV, run 'az login --use-device-code'.",
                "Zero cloud charges with Azurite. Always run 'az group delete' after real Azure labs.",
                "curl -sSI http://127.0.0.1:10000 | head -n 3; az account show --output table 2>/dev/null || echo 'Azurite ready on 127.0.0.1:10000 (run az login for real Azure)'"
            ));

            // ===========================
            // 2. FOUNDATIONS (6)
            // ===========================
            list.Add(SimpleCompose(
                "hardware", "Foundations", "HW", "#34D399",
                "Hardware, CPU & Storage IOPS Sandbox", "Isolated Ubuntu container w/ lscpu, fio & free",
                "~60 MB", "",
                "services:\n  hw:\n    image: ubuntu:24.04\n    container_name: sb-hardware\n    command: sleep infinity\n    restart: \"no\"\n",
                "sb-hardware", "CPU & RAM", "docker exec sb-hardware sh -c 'nproc; free -h 2>/dev/null || cat /proc/meminfo | head -n 3'",
                "Safe sandbox container for CPU/memory/IOPS experiments (zero risk to host!). Pair with Labs Playground INC-101..103.",
                "No auth required.",
                "docker exec sb-hardware sh -c 'lscpu 2>/dev/null | head -n 12 || nproc; free -h'"
            ));

            list.Add(SimpleCompose(
                "networking", "Foundations", "NET", "#38BDF8",
                "Networking & CIDR Multi-Subnet Lab (3 Nodes)", "Dual-subnet netshoot + live web & api targets (all 20+ tools)",
                "~120 MB", "",
                "services:\n" +
                "  net:\n" +
                "    image: nicolaka/netshoot:latest\n" +
                "    container_name: sb-networking\n" +
                "    command: sleep infinity\n" +
                "    cap_add: [NET_ADMIN, NET_RAW]\n" +
                "    networks:\n" +
                "      frontend:\n" +
                "        ipv4_address: 172.28.10.10\n" +
                "      backend:\n" +
                "        ipv4_address: 172.28.20.10\n" +
                "    restart: \"no\"\n" +
                "  web:\n" +
                "    image: nginx:1.27-alpine\n" +
                "    container_name: sb-net-web\n" +
                "    networks:\n" +
                "      frontend:\n" +
                "        ipv4_address: 172.28.10.20\n" +
                "    restart: \"no\"\n" +
                "  api:\n" +
                "    image: nginx:1.27-alpine\n" +
                "    container_name: sb-net-api\n" +
                "    networks:\n" +
                "      backend:\n" +
                "        ipv4_address: 172.28.20.30\n" +
                "    restart: \"no\"\n" +
                "networks:\n" +
                "  frontend:\n" +
                "    driver: bridge\n" +
                "    ipam:\n" +
                "      config: [{ subnet: 172.28.10.0/24 }]\n" +
                "  backend:\n" +
                "    driver: bridge\n" +
                "    ipam:\n" +
                "      config: [{ subnet: 172.28.20.0/24 }]\n",
                "sb-networking", "Verify Lab",
                "docker exec sb-networking sh -c 'echo \"=== TOOLS ===\"; for t in ip ss dig curl openssl tcpdump tshark nmap mtr iperf3 nc traceroute iptables; do command -v $t >/dev/null && printf \"OK:%s \" $t || printf \"MISS:%s \" $t; done; echo; echo \"=== SUBNETS ===\"; ip -br a; echo \"=== DNS & HTTP TARGETS ===\"; echo \"web=$(dig +short web) http=$(curl -s -o /dev/null -w %{http_code} http://web)\"; echo \"api=$(dig +short api) http=$(curl -s -o /dev/null -w %{http_code} http://api)\"'",
                "Full 3-node, 2-subnet SRE networking lab! sb-networking (172.28.10.10 & 172.28.20.10) has dig, tcpdump, tshark, nmap, mtr, iperf3, curl, openssl, ss, nc, iptables & traceroute preinstalled. Practice real DNS, HTTP, TLS, port scans & packet captures against live web (172.28.10.20) & api (172.28.20.30) targets!",
                "Zero risk to host! NET_ADMIN + NET_RAW scoped strictly inside container.",
                "docker exec sb-networking sh -c 'ip -br a && echo && dig +short web api && curl -sI http://web | head -n 2'"
            ));

            list.Add(SimpleCompose(
                "linux", "Foundations", "LINUX", "#34D399",
                "Clean Ubuntu 24.04 Linux Sandbox", "Break things safely inside disposable container!",
                "~45 MB", "",
                "services:\n  linux:\n    image: ubuntu:24.04\n    container_name: sb-linux\n    command: sleep infinity\n    restart: \"no\"\n",
                "sb-linux", "OS Info", "docker exec sb-linux cat /etc/os-release | head -n 4",
                "Disposable Ubuntu 24.04 playground — test chmod, awk, sed, cron, users, pipes & rm -rf drills safely!",
                "Destroy anytime to reset to factory-fresh state in 2 seconds.",
                "docker exec sb-linux sh -c 'uname -a && cat /etc/os-release | head -n 4 && df -h /'"
            ));

            list.Add(SimpleCompose(
                "nginx", "Foundations", "NGINX", "#34D399",
                "Nginx Reverse Proxy (localhost:8090)", "Live HTTP/TLS/rate-limit & header lab",
                "~25 MB", "http://localhost:8090",
                "services:\n  nginx:\n    image: nginx:1.27-alpine\n    container_name: sb-nginx\n    ports: [\"127.0.0.1:8090:80\"]\n    restart: \"no\"\n",
                "sb-nginx", "curl -I", "curl -sS -I http://localhost:8090",
                "Live Nginx 1.27 proxy on http://localhost:8090. Practice proxy_pass, limit_req_zone, server_tokens off & nginx -t!",
                "Bound to 127.0.0.1:8090.",
                "docker exec sb-nginx nginx -t && docker exec sb-nginx nginx -s reload"
            ));

            list.Add(CliOrHosted(
                "bash", "Foundations", "BASH", "#A78BFA",
                "Bash Scripting & shellcheck Sandbox", "Strict-mode scripts, traps & static linting", "cli", "",
                "command -v shellcheck >/dev/null && echo UP || echo MISS",
                "mkdir -p ~/devops-sandboxes/bash && ls -la ~/devops-sandboxes/bash",
                "Test Script", "mkdir -p ~/devops-sandboxes/bash && printf '#!/usr/bin/env bash\\nset -euo pipefail\\necho BASH_LAB_OK\\n' > ~/devops-sandboxes/bash/demo.sh && chmod +x ~/devops-sandboxes/bash/demo.sh && shellcheck ~/devops-sandboxes/bash/demo.sh && ~/devops-sandboxes/bash/demo.sh",
                "Uses your live WSL2 Bash + shellcheck! Write defensive scripts in ~/devops-sandboxes/bash/.",
                "100% local, zero overhead.",
                "mkdir -p ~/devops-sandboxes/bash && ([ -f ~/devops-sandboxes/bash/demo.sh ] && shellcheck ~/devops-sandboxes/bash/demo.sh || shellcheck --version)"
            ));

            list.Add(SimpleCompose(
                "db-ops", "Foundations", "DB", "#60A5FA",
                "PostgreSQL 16 + Adminer GUI (DB Ops)", "EXPLAIN ANALYZE, indexing, backups & restore",
                "~160 MB", "http://localhost:8082",
                "services:\n  postgres:\n    image: postgres:16-alpine\n    container_name: sb-postgres\n    environment:\n      POSTGRES_USER: sre\n      POSTGRES_PASSWORD: local-lab-only-change-me\n      POSTGRES_DB: appdb\n    ports: [\"127.0.0.1:5432:5432\"]\n    volumes: [pgdata:/var/lib/postgresql/data]\n    restart: \"no\"\n  adminer:\n    image: adminer:latest\n    container_name: sb-adminer\n    ports: [\"127.0.0.1:8082:8080\"]\n    depends_on: [postgres]\n    restart: \"no\"\nvolumes:\n  pgdata:\n",
                "sb-postgres", "DB Ready", "docker exec sb-postgres pg_isready -U sre -d appdb",
                "Postgres 16 (5432) + Adminer Web UI (8082). Login: System=PostgreSQL, Server=postgres, User=sre, DB=appdb.",
                "Local sandbox only — never reuse default password in prod.",
                "docker exec sb-postgres psql -U sre -d appdb -c 'SELECT version(), current_database(), now();'"
            ));

            // ===========================
            // 3. SCM & CI/CD (7)
            // ===========================
            list.Add(CliOrHosted(
                "git", "SCM & CI/CD", "GIT", "#FB923C",
                "Isolated Git Practice Repo", "Rebase, cherry-pick, bisect, stash & reflog", "cli", "",
                "command -v git >/dev/null && echo UP || echo MISS",
                "mkdir -p ~/devops-sandboxes/git && cd ~/devops-sandboxes/git && ([ -d .git ] || (git init -b main && echo hello > README.md && git add . && git commit -m 'init')) && git log --oneline -n 5",
                "Status", "git -C ~/devops-sandboxes/git status && git -C ~/devops-sandboxes/git log --oneline -n 5",
                "Creates a safe disposable Git repo inside ~/devops-sandboxes/git/ — zero risk to your portfolio repos!",
                "100% local.",
                "cd ~/devops-sandboxes/git && git log --graph --all --oneline"
            ));

            list.Add(CliOrHosted(
                "github", "SCM & CI/CD", "GH", "#CBD5E1",
                "GitHub CLI (gh) Sandbox & Auth Guide", "PRs, Issues, Releases, Secrets & Branch Rules", "cli", "https://github.com",
                "command -v gh >/dev/null && echo UP || echo MISS",
                "echo 'Run: gh auth login (browser device flow) inside WSL2 terminal!' && gh --version 2>/dev/null || echo 'Install CLI Pack C first'",
                "Auth Status", "gh auth status 2>&1 || true",
                "Manage PRs, Actions runs, Releases & repo settings straight from WSL2 using the official gh CLI.",
                "Login via 'gh auth login' locally — never commit tokens!",
                "gh --version && (gh auth status 2>&1 || true)"
            ));

            list.Add(CliOrHosted(
                "gitlab", "SCM & CI/CD", "GITLAB", "#FB923C",
                "GitLab CI/CD Sandbox (Free Cloud + Local Runner)", "Multi-stage .gitlab-ci.yml, cache & artifacts", "hosted", "https://gitlab.com",
                "echo HOSTED",
                "echo 'Full GitLab Omnibus needs 6-8 GB RAM — use free gitlab.com + local gitlab-runner container!'",
                "Validate YAML", "mkdir -p ~/devops-sandboxes/gitlab && echo 'Ready for .gitlab-ci.yml labs!'",
                "Best lightweight setup: create a free private project on gitlab.com, and practice pipelines/MR gates with zero 8 GB RAM overhead!",
                "Free GitLab.com account (no card required for basic CI minutes).",
                "mkdir -p ~/devops-sandboxes/gitlab && ls -la ~/devops-sandboxes/gitlab && echo 'Ready for .gitlab-ci.yml validation (use yamllint or gitlab.com CI Lint)'"
            ));

            list.Add(SimpleCompose(
                "maven", "SCM & CI/CD", "MVN", "#F87171",
                "Apache Maven Build Container (JDK 17)", "compile, test, package, dependency:tree",
                "~120 MB", "",
                "services:\n  maven:\n    image: maven:3.9-eclipse-temurin-17\n    container_name: sb-maven\n    command: sleep infinity\n    working_dir: /app\n    volumes: [\"./app:/app\"]\n    restart: \"no\"\n",
                "sb-maven", "mvn -v", "docker exec sb-maven mvn -version",
                "Isolated JDK 17 + Maven 3.9 build container mounting ~/devops-sandboxes/maven/app!",
                "No auth needed.",
                "docker exec sb-maven sh -c '[ -f pom.xml ] && mvn -B dependency:tree || mvn -version'"
            ));

            list.Add(SimpleCompose(
                "jenkins", "SCM & CI/CD", "JENKINS", "#F87171",
                "Jenkins LTS Controller (localhost:8080)", "Declarative pipelines, Shared Libs & plugins",
                "~900 MB", "http://localhost:8080",
                "services:\n  jenkins:\n    image: jenkins/jenkins:lts-jdk17\n    container_name: sb-jenkins\n    ports: [\"127.0.0.1:8080:8080\",\"127.0.0.1:50000:50000\"]\n    volumes: [jenkins_home:/var/jenkins_home]\n    restart: \"no\"\nvolumes:\n  jenkins_home:\n",
                "sb-jenkins", "Admin Pass", "docker exec sb-jenkins cat /var/jenkins_home/secrets/initialAdminPassword",
                "Click Start -> wait ~20s -> click 'Admin Pass' -> open http://localhost:8080 -> Install suggested plugins!",
                "Bound to 127.0.0.1:8080.",
                "docker logs --tail 40 sb-jenkins"
            ));

            list.Add(CliOrHosted(
                "github-actions", "SCM & CI/CD", "GHA", "#38BDF8",
                "GitHub Actions Local Runner (act)", "Run .github/workflows/*.yml locally in Docker!", "cli", "",
                "command -v act >/dev/null && echo UP || echo MISS",
                "act --version 2>/dev/null || echo 'Install CLI Pack C first!'",
                "Dry-Run", "act -l 2>&1 || echo 'Run inside any repo with .github/workflows!'",
                "Run real GitHub Actions workflows inside local Docker containers before pushing a single commit!",
                "Zero GitHub minutes consumed!",
                "act --version && (act -l 2>&1 || echo 'Run inside a repo containing .github/workflows/')"
            ));

            list.Add(CliOrHosted(
                "argocd", "SCM & CI/CD", "ARGO", "#FB923C",
                "Argo CD GitOps (Deploy on k3d)", "App-of-Apps, selfHeal, prune & Rollouts", "cli", "https://localhost:8443",
                "kubectl get ns argocd >/dev/null 2>&1 && echo UP || echo OFF",
                "(k3d cluster list 2>/dev/null | grep -q 'devops-lab' || k3d cluster create devops-lab --agents 1) && kubectl create namespace argocd 2>/dev/null || true; kubectl apply -n argocd -f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml",
                "Admin Pass", "kubectl -n argocd get secret argocd-initial-admin-secret -o jsonpath='{.data.password}' | base64 -d; echo",
                "Installs real Argo CD right onto your local k3d cluster! Port-forward with: kubectl port-forward svc/argocd-server -n argocd 8443:443",
                "Username: admin | Password via 'Admin Pass' button above.",
                "kubectl get pods,svc -n argocd -o wide"
            ));

            // ===========================
            // 4. IaC & PYTHON (4)
            // ===========================
            list.Add(SimpleCompose(
                "terraform", "IaC & Python", "TF", "#A78BFA",
                "Terraform 1.x Isolated Sandbox", "init, plan, apply, state, modules & LocalStack",
                "~50 MB", "",
                "services:\n  tf:\n    image: hashicorp/terraform:1.9\n    container_name: sb-terraform\n    entrypoint: [\"sleep\",\"infinity\"]\n    working_dir: /work\n    volumes: [\"./work:/work\"]\n    restart: \"no\"\n",
                "sb-terraform", "TF Version", "docker exec sb-terraform terraform -version",
                "Isolated Terraform 1.9 workspace at ~/devops-sandboxes/terraform/work — pair with LocalStack for $0 AWS plan/apply!",
                "Zero cloud charges with LocalStack.",
                "docker exec sb-terraform terraform fmt -check"
            ));

            list.Add(SimpleCompose(
                "ansible", "IaC & Python", "ANSIBLE", "#F87171",
                "Ansible Control + Managed Target Pair", "Test real playbooks & changed=0 safely!",
                "~110 MB", "",
                "services:\n  ansible-ctrl:\n    image: cytopia/ansible:latest\n    container_name: sb-ansible\n    entrypoint: [\"sleep\",\"infinity\"]\n    working_dir: /playbooks\n    volumes: [\"./playbooks:/playbooks\"]\n    restart: \"no\"\n  target-1:\n    image: ubuntu:24.04\n    container_name: sb-ansible-t1\n    command: sleep infinity\n    restart: \"no\"\n",
                "sb-ansible", "Ping Test", "docker exec sb-ansible ansible --version | head -n 3",
                "Runs Ansible controller + disposable Ubuntu target inside Docker! Test idempotency (changed=0) and --check --diff safely.",
                "No real servers touched.",
                "docker exec sb-ansible sh -c 'ansible --version | head -n 3 && ansible localhost -m ping'"
            ));

            list.Add(SimpleCompose(
                "python", "IaC & Python", "PY", "#38BDF8",
                "Python 3.12 SRE + Boto3 Sandbox", "Scripting, paginators, pytest & API clients",
                "~60 MB", "",
                "services:\n  py:\n    image: python:3.12-slim\n    container_name: sb-python\n    command: sleep infinity\n    working_dir: /code\n    volumes: [\"./code:/code\"]\n    restart: \"no\"\n",
                "sb-python", "Py Version", "docker exec sb-python python3 --version",
                "Clean Python 3.12 container mounting ~/devops-sandboxes/python/code. Pair with LocalStack to test boto3 paginators!",
                "Zero auth needed.",
                "docker exec sb-python python3 -c 'import sys, platform; print(sys.version, platform.platform())'"
            ));

            list.Add(SimpleCompose(
                "flask", "IaC & Python", "FLASK", "#34D399",
                "Flask + Gunicorn Live API (localhost:5050)", "Test /healthz, /readyz & REST JSON live",
                "~80 MB", "http://localhost:5050",
                "services:\n  flask:\n    image: python:3.12-slim\n    container_name: sb-flask\n    ports: [\"127.0.0.1:5050:8080\"]\n    volumes: [flask_pip_cache:/root/.cache/pip]\n    command: sh -c \"pip install --cache-dir /root/.cache/pip -q flask gunicorn && printf 'from flask import Flask,jsonify\\napp=Flask(__name__)\\n@app.route(\"/\")\\ndef i(): return jsonify(ok=True,service=\"devops-sandbox\")\\n' > /app.py && gunicorn -w 2 -b 0.0.0.0:8080 app:app\"\n    restart: \"no\"\nvolumes:\n  flask_pip_cache:\n",
                "sb-flask", "Test API", "curl -sS http://localhost:5050/",
                "Live Gunicorn-served Flask API returning JSON on http://localhost:5050! Uses persistent pip_cache volume for fast restarts.",
                "Bound to 127.0.0.1:5050.",
                "curl -sS http://localhost:5050/"
            ));

            // ===========================
            // 5. CONTAINERS & K8S (7)
            // ===========================
            list.Add(CliOrHosted(
                "docker", "Containers & K8s", "DOCKER", "#38BDF8",
                "Docker Engine Sandbox (Native WSL2)", "Multi-stage builds, layers, volumes & networks", "cli", "",
                "command -v docker >/dev/null && docker info >/dev/null 2>&1 && echo UP || echo OFF",
                "docker run --rm hello-world && docker system df",
                "Disk Usage", "docker system df && docker ps --format 'table {{.Names}}\\t{{.Status}}'",
                "Native Docker Engine running inside WSL2 (zero Docker Desktop license!).",
                "Runs cleanly inside Ubuntu-24.04.",
                "docker version --format 'Client={{.Client.Version}} Server={{.Server.Version}}' && docker system df"
            ));

            list.Add(CliOrHosted(
                "trivy", "Containers & K8s", "TRIVY", "#34D399",
                "Trivy CVE, IaC & SBOM Scanner", "Scan images, Dockerfiles & Terraform offline", "cli", "",
                "command -v trivy >/dev/null && echo UP || echo MISS",
                "trivy --version 2>/dev/null || echo 'Install CLI Pack B first!'",
                "Scan Alpine", "trivy image --severity CRITICAL alpine:3.20",
                "Scans container images, IaC configs, filesystems & generates CycloneDX SBOMs!",
                "100% free & open source.",
                "trivy image --format cyclonedx --output /tmp/sbom.json nginx:1.27-alpine && ls -lh /tmp/sbom.json"
            ));

            list.Add(SimpleCompose(
                "sonarqube", "Containers & K8s", "SONAR", "#60A5FA",
                "SonarQube Community SAST (localhost:9000)", "Code smells, bugs, vulns & Quality Gates",
                "~1.8 GB", "http://localhost:9000",
                "services:\n  sonarqube:\n    image: sonarqube:lts-community\n    container_name: sb-sonar\n    ports: [\"127.0.0.1:9000:9000\"]\n    environment:\n      SONAR_ES_BOOTSTRAP_CHECKS_DISABLE: \"true\"\n    volumes: [sonar_data:/opt/sonarqube/data]\n    restart: \"no\"\nvolumes:\n  sonar_data:\n",
                "sb-sonar", "Health", "curl -sS http://localhost:9000/api/system/status",
                "Full SonarQube Community Server on http://localhost:9000 (takes ~45s to finish initial boot).",
                "First login: admin / admin (change on login).",
                "curl -sS http://localhost:9000/api/system/status && echo"
            ));

            list.Add(SimpleCompose(
                "vault", "Containers & K8s", "VAULT", "#FBBF24",
                "HashiCorp Vault Dev Server (localhost:8200)", "KV v2, policies, K8s auth & dynamic secrets",
                "~120 MB", "http://localhost:8200",
                "services:\n  vault:\n    image: hashicorp/vault:1.17\n    container_name: sb-vault\n    ports: [\"127.0.0.1:8200:8200\"]\n    environment:\n      VAULT_DEV_ROOT_TOKEN_ID: local-dev-root\n      VAULT_DEV_LISTEN_ADDRESS: 0.0.0.0:8200\n    cap_add: [IPC_LOCK]\n    restart: \"no\"\n",
                "sb-vault", "KV Test", "VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault kv put secret/demo pass=s3cr3t && VAULT_ADDR=http://127.0.0.1:8200 VAULT_TOKEN=local-dev-root vault kv get secret/demo",
                "Real HashiCorp Vault UI at http://localhost:8200! Practice KV v2, dynamic DB secrets & ESO integration.",
                "Local dev token: local-dev-root (NEVER use dev mode in production!).",
                "VAULT_ADDR=http://127.0.0.1:8200 vault status"
            ));

            list.Add(new SandboxCardSpec
            {
                Id = "kubernetes", Category = "Containers & K8s", Badge = "K8S", ColorHex = "#38BDF8",
                Title = "Kubernetes 2-Node Cluster (k3d · CKA Drills)",
                Subtitle = "Real k3s server + agent + ingress LB in 15s",
                RamEst = "~700 MB", PortUrl = "", Mode = "k3d",
                CheckCmd = "k3d cluster list 2>/dev/null | grep -q 'devops-lab' && echo UP || echo OFF",
                StartCmd = "(k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster start devops-lab || k3d cluster create devops-lab --agents 1 -p '8081:80@loadbalancer') && k3d kubeconfig merge devops-lab --kubeconfig-switch-context",
                StopCmd = "k3d cluster stop devops-lab",
                DestroyCmd = "k3d cluster delete devops-lab",
                LogsCmd = "kubectl cluster-info && kubectl get nodes -o wide",
                HelperLabel = "Pods -A", HelperCmd = "kubectl get pods -A -o wide",
                Guide = "Creates a real 2-node Kubernetes cluster (k3d-devops-lab) & configures ~/.kube/config automatically!",
                LoginNote = "Ingress port 80 maps to http://localhost:8081.",
                QuickCmd = "kubectl get nodes -o wide && (kubectl get deploy web >/dev/null 2>&1 || kubectl create deploy web --image=nginx:1.27-alpine) && kubectl get pods -l app=web"
            });

            list.Add(CliOrHosted(
                "openshift", "Containers & K8s", "OCP 4", "#F87171",
                "Red Hat OpenShift 4 (oc CLI + Free Sandbox)", "Free 30-day real OCP 4 cluster (saves 12 GB RAM!)", "hosted", "https://developers.redhat.com/developer-sandbox",
                "command -v oc >/dev/null && echo UP || echo MISS",
                "echo 'Open https://developers.redhat.com/developer-sandbox -> copy oc login --token=... -> paste in WSL2!' && oc version --client 2>/dev/null || echo 'Install CLI Pack A first'",
                "oc Whoami", "oc whoami 2>&1 || true",
                "CRC local needs 10–14 GB RAM alone. Red Hat Developer Sandbox gives you a REAL OpenShift 4 cluster free in 2 minutes!",
                "Zero credit card required. Free 30-day renewable sandbox.",
                "oc version --client && (oc whoami 2>&1 || echo 'Log in at Red Hat Developer Sandbox first')"
            ));

            list.Add(CliOrHosted(
                "helm", "Containers & K8s", "HELM", "#60A5FA",
                "Helm 3 & Kustomize Chart Sandbox", "template, upgrade --atomic & rollback drills", "cli", "",
                "command -v helm >/dev/null && echo UP || echo MISS",
                "helm version && mkdir -p ~/devops-sandboxes/helm && echo 'Ready for chart labs!'",
                "Create Chart", "mkdir -p ~/devops-sandboxes/helm && helm create ~/devops-sandboxes/helm/demo-chart 2>/dev/null || true && helm template demo ~/devops-sandboxes/helm/demo-chart | head -n 30",
                "Scaffold, lint, template & deploy real Helm charts straight onto your local k3d cluster!",
                "100% local.",
                "mkdir -p ~/devops-sandboxes/helm && ([ -d ~/devops-sandboxes/helm/demo-chart ] || helm create ~/devops-sandboxes/helm/demo-chart >/dev/null) && helm lint ~/devops-sandboxes/helm/demo-chart"
            ));

            // ===========================
            // 6. OBS & GENAI (9)
            // ===========================
            list.Add(SimpleCompose(
                "prometheus", "Obs & GenAI", "PROM", "#FB923C",
                "Prometheus Metrics & PromQL (localhost:9090)", "Scrape metrics, test PromQL & burn rates",
                "~220 MB", "http://localhost:9090",
                "services:\n  prom:\n    image: prom/prometheus:latest\n    container_name: sb-prom\n    ports: [\"127.0.0.1:9090:9090\"]\n    restart: \"no\"\n",
                "sb-prom", "Healthy", "curl -sS http://localhost:9090/-/healthy",
                "Live Prometheus UI at http://localhost:9090 — self-scrapes localhost:9090/metrics immediately!",
                "No login required (127.0.0.1 only).",
                "curl -sSG http://localhost:9090/api/v1/query --data-urlencode 'query=up' | head -c 500; echo"
            ));

            list.Add(SimpleCompose(
                "grafana", "Obs & GenAI", "GRAFANA", "#FB923C",
                "Grafana + Loki LogQL (3000 / 3100)", "Dashboards-as-code + Loki structured logs",
                "~420 MB", "http://localhost:3000",
                "services:\n  grafana:\n    image: grafana/grafana:latest\n    container_name: sb-grafana\n    ports: [\"127.0.0.1:3000:3000\"]\n    restart: \"no\"\n  loki:\n    image: grafana/loki:3.1.0\n    container_name: sb-loki\n    ports: [\"127.0.0.1:3100:3100\"]\n    restart: \"no\"\n",
                "sb-grafana", "Ready", "curl -sS http://localhost:3000/api/health; echo; curl -sS http://localhost:3100/ready",
                "Grafana UI at http://localhost:3000 + Loki API at http://localhost:3100!",
                "Default login: admin / admin.",
                "curl -sS http://localhost:3000/api/health; echo; curl -sS http://localhost:3100/ready; echo"
            ));

            list.Add(SimpleCompose(
                "opentelemetry", "Obs & GenAI", "OTEL", "#A78BFA",
                "OpenTelemetry Collector (4319 / 4320)", "OTLP gRPC 4319 / HTTP 4320 (runs side-by-side w/ Jaeger!)",
                "~120 MB", "http://localhost:13133",
                "services:\n  otel:\n    image: otel/opentelemetry-collector-contrib:latest\n    container_name: sb-otel\n    ports: [\"127.0.0.1:4319:4317\",\"127.0.0.1:4320:4318\",\"127.0.0.1:13133:13133\"]\n    restart: \"no\"\n",
                "sb-otel", "Ports", "docker ps --filter name=sb-otel --format '{{.Ports}}'",
                "Real OTel Collector Contrib listening on 4319 (gRPC), 4320 (HTTP) & 13133 (health) — isolated from Jaeger's 4317/4318 so both can run side-by-side!",
                "No login required.",
                "curl -sS http://localhost:13133/ && echo && docker ps --filter name=sb-otel --format 'table {{.Names}}\\t{{.Status}}\\t{{.Ports}}'"
            ));

            list.Add(SimpleCompose(
                "jaeger", "Obs & GenAI", "JAEGER", "#38BDF8",
                "Jaeger Distributed Tracing (localhost:16686)", "Trace waterfalls, spans & OTLP ingest",
                "~180 MB", "http://localhost:16686",
                "services:\n  jaeger:\n    image: jaegertracing/all-in-one:latest\n    container_name: sb-jaeger\n    ports: [\"127.0.0.1:16686:16686\",\"127.0.0.1:4317:4317\",\"127.0.0.1:4318:4318\"]\n    restart: \"no\"\n",
                "sb-jaeger", "Check UI", "curl -sS -o /dev/null -w 'HTTP=%{http_code}\\n' http://localhost:16686",
                "Jaeger All-in-One UI at http://localhost:16686 with native OTLP trace receiver enabled!",
                "No login required.",
                "curl -sS -o /dev/null -w 'Jaeger UI HTTP=%{http_code}\\n' http://localhost:16686 && curl -sS http://localhost:16686/api/services; echo"
            ));

            list.Add(SimpleCompose(
                "rag", "Obs & GenAI", "RAG", "#A78BFA",
                "ChromaDB Vector DB for RAG (localhost:8000)", "Embeddings, hybrid search & runbook RAG",
                "~320 MB", "http://localhost:8000/api/v1/heartbeat",
                "services:\n  chroma:\n    image: chromadb/chroma:latest\n    container_name: sb-chroma\n    ports: [\"127.0.0.1:8000:8000\"]\n    volumes: [chroma_data:/chroma/chroma]\n    restart: \"no\"\nvolumes:\n  chroma_data:\n",
                "sb-chroma", "Heartbeat", "curl -sS http://localhost:8000/api/v1/heartbeat",
                "Local vector database at http://localhost:8000 powering your CAP-1 SRE Runbook RAG pipeline!",
                "Zero API keys required for local vector storage.",
                "curl -sS http://localhost:8000/api/v1/heartbeat && echo && \"$HOME/devops-sandboxes/pyvenv/bin/python\" -c 'import sys; print(\"venv ready:\", sys.executable)' 2>/dev/null || true"
            ));

            list.Add(CliOrHosted(
                "huggingface", "Obs & GenAI", "HF", "#FBBF24",
                "Hugging Face Python Sandbox", "Embeddings & lightweight open models", "cli", "https://huggingface.co",
                "[ -x \"$HOME/devops-sandboxes/pyvenv/bin/python\" ] && echo UP || echo MISS",
                "mkdir -p ~/devops-sandboxes/hf && echo 'Activate: source ~/devops-sandboxes/pyvenv/bin/activate && pip install huggingface_hub'",
                "Install Hub", "\"$HOME/devops-sandboxes/pyvenv/bin/pip\" install -q huggingface_hub",
                "Uses your isolated ~/devops-sandboxes/pyvenv for local embeddings & model downloads.",
                "Optional free HF read token kept strictly in ~/.cache/huggingface.",
                "\"$HOME/devops-sandboxes/pyvenv/bin/python\" -c 'import huggingface_hub; print(\"huggingface_hub:\", huggingface_hub.__version__)' 2>&1 || echo 'Click Install Hub first!'"
            ));

            list.Add(CliOrHosted(
                "claude", "Obs & GenAI", "CLAUDE", "#FB923C",
                "Claude AI SDK & MCP Sandbox", "Tool-use, structured output & MCP servers", "hosted", "https://console.anthropic.com",
                "[ -d \"$HOME/devops-sandboxes/claude\" ] && echo UP || echo OFF",
                "mkdir -p ~/devops-sandboxes/claude && echo 'Export ANTHROPIC_API_KEY locally in your shell (never commit to Git!)'",
                "Install SDK", "\"$HOME/devops-sandboxes/pyvenv/bin/pip\" install -q anthropic mcp",
                "Sets up Anthropic Python SDK + MCP SDK inside your isolated venv cleanly.",
                "Keep ANTHROPIC_API_KEY in local shell env only — NEVER commit keys!",
                "\"$HOME/devops-sandboxes/pyvenv/bin/python\" -c 'import anthropic, mcp; print(\"anthropic:\", anthropic.__version__)' 2>&1 || echo 'Click Install SDK first!'"
            ));

            list.Add(CliOrHosted(
                "gemini", "Obs & GenAI", "GEMINI", "#38BDF8",
                "Google Gemini SDK Sandbox", "Gemini API, embeddings & function calling", "hosted", "https://aistudio.google.com",
                "[ -d \"$HOME/devops-sandboxes/gemini\" ] && echo UP || echo OFF",
                "mkdir -p ~/devops-sandboxes/gemini && echo 'Export GEMINI_API_KEY locally in your shell (never commit to Git!)'",
                "Install SDK", "\"$HOME/devops-sandboxes/pyvenv/bin/pip\" install -q google-genai",
                "Installs official google-genai SDK inside your isolated venv cleanly.",
                "Keep GEMINI_API_KEY in local shell env only — NEVER commit keys!",
                "\"$HOME/devops-sandboxes/pyvenv/bin/python\" -c 'import google.genai; print(\"google-genai SDK ready\")' 2>&1 || echo 'Click Install SDK first!'"
            ));

            list.Add(SimpleCompose(
                "streamlit", "Obs & GenAI", "UI", "#F87171",
                "Streamlit Live Web App (localhost:8501)", "Build CAP-1 RAG UI dashboard live!",
                "~260 MB", "http://localhost:8501",
                "services:\n  streamlit:\n    image: python:3.12-slim\n    container_name: sb-streamlit\n    ports: [\"127.0.0.1:8501:8501\"]\n    volumes: [streamlit_pip_cache:/root/.cache/pip]\n    command: sh -c \"pip install --cache-dir /root/.cache/pip -q streamlit && printf 'import streamlit as st\\nst.title(\"DevOps 2027 CAP-1 Sandbox\")\\nst.success(\"Live Streamlit container running in WSL2!\")\\n' > /app.py && streamlit run /app.py --server.address=0.0.0.0 --server.headless=true\"\n    restart: \"no\"\nvolumes:\n  streamlit_pip_cache:\n",
                "sb-streamlit", "Check UI", "curl -sS -o /dev/null -w 'HTTP=%{http_code}\\n' http://localhost:8501",
                "Live Streamlit dashboard running at http://localhost:8501 — ready for your CAP-1 RAG chatbot demo! Uses persistent pip_cache volume for fast restarts.",
                "Bound strictly to 127.0.0.1:8501.",
                "curl -sS -o /dev/null -w 'Streamlit HTTP=%{http_code}\\n' http://localhost:8501 && curl -sS http://localhost:8501/_stcore/health; echo"
            ));

            return list;
        }
    }
}
