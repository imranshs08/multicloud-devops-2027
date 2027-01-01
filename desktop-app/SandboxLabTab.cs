using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class SandboxItem
    {
        public string Id { get; set; }
        public string Kind { get; set; }       // "engine", "cli", "stack", "combo"
        public string Title { get; set; }
        public string Tools { get; set; }
        public string RamEst { get; set; }
        public string PortUrl { get; set; }
        public string CheckCmd { get; set; }
        public string ScriptBody { get; set; } // for engine/cli (writes ~/devops-sandboxes/scripts/<id>.sh)
        public string ComposeYaml { get; set; }
        public string StartCmd { get; set; }
        public string StopCmd { get; set; }
        public string DestroyCmd { get; set; }
        public string LogsCmd { get; set; }
        public string HelperBtnLabel { get; set; }
        public string HelperCmd { get; set; }
        public string GuideSteps { get; set; }
        public string LoginNotes { get; set; }
        public string PracticeTasks { get; set; }
    }

    public static class SandboxCatalog
    {
        public static List<SandboxItem> BuildPhaseA()
        {
            return new List<SandboxItem>
            {
                // 1. BASE ENGINE
                new SandboxItem
                {
                    Id = "docker-engine",
                    Kind = "engine",
                    Title = "Base Engine · Docker Engine + Compose v2 (Native WSL2)",
                    Tools = "docker · docker compose · containerd",
                    RamEst = "~180 MB idle",
                    CheckCmd = "command -v docker >/dev/null && docker compose version >/dev/null && echo UP || echo MISS",
                    ScriptBody =
                        "#!/usr/bin/env bash\n" +
                        "set -euo pipefail\n" +
                        "echo '=== Installing Docker Engine + Compose v2 in WSL2 Ubuntu ==='\n" +
                        "sudo apt-get update\n" +
                        "sudo apt-get install -y ca-certificates curl gnupg lsb-release\n" +
                        "sudo install -m 0755 -d /etc/apt/keyrings\n" +
                        "if [ ! -f /etc/apt/keyrings/docker.gpg ]; then\n" +
                        "  curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /etc/apt/keyrings/docker.gpg\n" +
                        "  sudo chmod a+r /etc/apt/keyrings/docker.gpg\n" +
                        "fi\n" +
                        "echo \"deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo \"$VERSION_CODENAME\") stable\" | sudo tee /etc/apt/sources.list.d/docker.list >/dev/null\n" +
                        "sudo apt-get update\n" +
                        "sudo apt-get install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin\n" +
                        "sudo systemctl enable --now docker\n" +
                        "sudo usermod -aG docker \"$USER\"\n" +
                        "echo '=== DONE! Run: wsl --shutdown in PowerShell once so docker group activates without sudo! ==='\n" +
                        "sudo docker --version && sudo docker compose version\n",
                    GuideSteps =
                        "1. Click 'Install (WSL2 Window)' once — enter your sudo password when prompted.\n" +
                        "2. After it finishes, run 'wsl --shutdown' once in PowerShell (or restart WSL2) so your user gets passwordless docker access!\n" +
                        "3. Return here and click 'Refresh Status' — badge turns green INSTALLED.",
                    LoginNotes = "No Docker Desktop license needed! Runs natively on WSL2 systemd with ~180 MB idle RAM.",
                    PracticeTasks = "docker run --rm hello-world | docker system df | docker compose version"
                },

                // 2. CLI TOOL PACKS
                new SandboxItem
                {
                    Id = "cli-k8s",
                    Kind = "cli",
                    Title = "CLI Pack A · Kubernetes, Helm, k3d, Argo CD & OpenShift (oc)",
                    Tools = "kubectl · helm · k3d · argocd · oc",
                    RamEst = "0 MB (CLI only)",
                    CheckCmd = "MISS=''; for c in kubectl helm k3d argocd oc; do command -v $c >/dev/null || MISS=\"$MISS $c\"; done; [ -z \"$MISS\" ] && echo UP || echo \"MISS:$MISS\"",
                    ScriptBody =
                        "#!/usr/bin/env bash\n" +
                        "set -euo pipefail\n" +
                        "mkdir -p \"$HOME/.local/bin\"\n" +
                        "echo '=== Installing kubectl ==='\n" +
                        "KVER=$(curl -fsSL https://dl.k8s.io/release/stable.txt)\n" +
                        "curl -fsSL \"https://dl.k8s.io/release/${KVER}/bin/linux/amd64/kubectl\" -o \"$HOME/.local/bin/kubectl\"\n" +
                        "chmod +x \"$HOME/.local/bin/kubectl\"\n" +
                        "echo '=== Installing helm ==='\n" +
                        "curl -fsSL https://raw.githubusercontent.com/helm/helm/main/scripts/get-helm-3 | bash\n" +
                        "echo '=== Installing k3d ==='\n" +
                        "curl -fsSL https://raw.githubusercontent.com/k3d-io/k3d/main/install.sh | bash\n" +
                        "echo '=== Installing argocd CLI ==='\n" +
                        "curl -fsSL https://github.com/argoproj/argo-cd/releases/latest/download/argocd-linux-amd64 -o \"$HOME/.local/bin/argocd\"\n" +
                        "chmod +x \"$HOME/.local/bin/argocd\"\n" +
                        "echo '=== Installing OpenShift oc CLI ==='\n" +
                        "curl -fsSL https://mirror.openshift.com/pub/openshift-v4/clients/ocp/stable/openshift-client-linux.tar.gz | tar -xz -C /tmp oc\n" +
                        "mv /tmp/oc \"$HOME/.local/bin/oc\" && chmod +x \"$HOME/.local/bin/oc\"\n" +
                        "grep -q '.local/bin' \"$HOME/.bashrc\" || echo 'export PATH=\"$HOME/.local/bin:$PATH\"' >> \"$HOME/.bashrc\"\n" +
                        "echo '=== ALL DONE: kubectl helm k3d argocd oc ==='\n",
                    GuideSteps =
                        "1. Click 'Install (WSL2 Window)' to download official binaries into ~/.local/bin (or /usr/local/bin).\n" +
                        "2. Open a fresh shell or run: source ~/.bashrc\n" +
                        "3. For OpenShift 4 (CRC needs 10-14 GB RAM), sign up for the FREE 30-day Red Hat Developer Sandbox and paste its `oc login --token=...` command!",
                    LoginNotes = "Red Hat Developer Sandbox (free real OpenShift 4!): https://developers.redhat.com/developer-sandbox",
                    PracticeTasks = "kubectl version --client | helm version | k3d --version | oc version --client"
                },
                new SandboxItem
                {
                    Id = "cli-iac-sec",
                    Kind = "cli",
                    Title = "CLI Pack B · Terraform, Ansible, Trivy, Gitleaks & Vault",
                    Tools = "terraform · ansible · trivy · gitleaks · vault",
                    RamEst = "0 MB (CLI only)",
                    CheckCmd = "MISS=''; for c in terraform ansible trivy gitleaks vault; do command -v $c >/dev/null || MISS=\"$MISS $c\"; done; [ -z \"$MISS\" ] && echo UP || echo \"MISS:$MISS\"",
                    ScriptBody =
                        "#!/usr/bin/env bash\n" +
                        "set -euo pipefail\n" +
                        "sudo apt-get update && sudo apt-get install -y gnupg software-properties-common unzip ansible\n" +
                        "echo '=== Adding HashiCorp repo (terraform + vault) ==='\n" +
                        "wget -qO- https://apt.releases.hashicorp.com/gpg | sudo gpg --dearmor --yes -o /usr/share/keyrings/hashicorp-archive-keyring.gpg\n" +
                        "echo \"deb [signed-by=/usr/share/keyrings/hashicorp-archive-keyring.gpg] https://apt.releases.hashicorp.com $(lsb_release -cs) main\" | sudo tee /etc/apt/sources.list.d/hashicorp.list >/dev/null\n" +
                        "echo '=== Adding Aqua Trivy repo ==='\n" +
                        "wget -qO- https://aquasecurity.github.io/trivy-repo/deb/public.key | sudo gpg --dearmor --yes -o /usr/share/keyrings/trivy.gpg\n" +
                        "echo \"deb [signed-by=/usr/share/keyrings/trivy.gpg] https://aquasecurity.github.io/trivy-repo/deb generic main\" | sudo tee /etc/apt/sources.list.d/trivy.list >/dev/null\n" +
                        "sudo apt-get update && sudo apt-get install -y terraform vault trivy\n" +
                        "echo '=== Installing Gitleaks ==='\n" +
                        "GLVER=$(curl -fsSL https://api.github.com/repos/gitleaks/gitleaks/releases/latest | jq -r '.tag_name' | tr -d v)\n" +
                        "curl -fsSL \"https://github.com/gitleaks/gitleaks/releases/download/v${GLVER}/gitleaks_${GLVER}_linux_x64.tar.gz\" | tar -xz -C /tmp gitleaks\n" +
                        "mkdir -p \"$HOME/.local/bin\" && mv /tmp/gitleaks \"$HOME/.local/bin/gitleaks\" && chmod +x \"$HOME/.local/bin/gitleaks\"\n" +
                        "echo '=== ALL DONE: terraform ansible trivy gitleaks vault ==='\n",
                    GuideSteps =
                        "1. Click 'Install (WSL2 Window)' — uses official HashiCorp, Aqua Security & Ubuntu apt repos.\n" +
                        "2. Zero background daemons start — pure fast CLIs!\n" +
                        "3. Pair Terraform with LocalStack (below) for $0 local AWS IaC testing.",
                    LoginNotes = "All 5 tools run 100% offline/locally with zero cloud account required!",
                    PracticeTasks = "terraform -version | ansible --version | trivy --version | gitleaks version | vault --version"
                },
                new SandboxItem
                {
                    Id = "cli-cloud",
                    Kind = "cli",
                    Title = "CLI Pack C · AWS CLI v2, Azure CLI (az), GitHub CLI (gh) & act",
                    Tools = "aws · az · gh · act (local GHA!)",
                    RamEst = "0 MB (CLI only)",
                    CheckCmd = "MISS=''; for c in aws az gh act; do command -v $c >/dev/null || MISS=\"$MISS $c\"; done; [ -z \"$MISS\" ] && echo UP || echo \"MISS:$MISS\"",
                    ScriptBody =
                        "#!/usr/bin/env bash\n" +
                        "set -euo pipefail\n" +
                        "sudo apt-get update && sudo apt-get install -y curl unzip ca-certificates\n" +
                        "if ! command -v aws >/dev/null; then\n" +
                        "  echo '=== Installing AWS CLI v2 ==='\n" +
                        "  curl -fsSL https://awscli.amazonaws.com/awscli-exe-linux-x86_64.zip -o /tmp/awscliv2.zip\n" +
                        "  unzip -q -o /tmp/awscliv2.zip -d /tmp && sudo /tmp/aws/install --update && rm -rf /tmp/aws /tmp/awscliv2.zip\n" +
                        "fi\n" +
                        "if ! command -v az >/dev/null; then\n" +
                        "  echo '=== Installing Azure CLI ==='\n" +
                        "  curl -fsSL https://aka.ms/InstallAzureCLIDeb | sudo bash\n" +
                        "fi\n" +
                        "if ! command -v gh >/dev/null; then\n" +
                        "  echo '=== Installing GitHub CLI (gh) ==='\n" +
                        "  sudo apt-get install -y gh\n" +
                        "fi\n" +
                        "if ! command -v act >/dev/null; then\n" +
                        "  echo '=== Installing act (run GitHub Actions locally!) ==='\n" +
                        "  curl -fsSL https://raw.githubusercontent.com/nektos/act/master/install.sh | sudo bash -s -- -b /usr/local/bin\n" +
                        "fi\n" +
                        "echo '=== ALL DONE: aws az gh act ==='\n",
                    GuideSteps =
                        "1. Install CLIs once via 'Install (WSL2 Window)'.\n" +
                        "2. AWS login (real account): run `aws configure sso` (recommended!) OR `aws configure` — SET A $10 BUDGET ALARM FIRST!\n" +
                        "   AWS $0 Emulator: start the LocalStack card below and run `aws --endpoint-url=http://localhost:4566 s3 ls`!\n" +
                        "3. Azure login (real account): run `az login --use-device-code` -> `az account set --subscription <ID>` — SET A $10 BUDGET FIRST!\n" +
                        "4. GitHub login: run `gh auth login` (browser device flow).",
                    LoginNotes = "Never paste AWS keys, Azure secrets, or GitHub PATs into this repo! Use SSO/device-code locally.",
                    PracticeTasks = "aws --version | az version | gh --version | act --version"
                },
                new SandboxItem
                {
                    Id = "cli-py-mvn",
                    Kind = "cli",
                    Title = "CLI Pack D · Python SRE Venv (boto3, Flask, pytest) & Maven",
                    Tools = "mvn · python3 · boto3 · flask · pytest",
                    RamEst = "0 MB (CLI only)",
                    CheckCmd = "[ -x \"$HOME/devops-sandboxes/pyvenv/bin/pytest\" ] && command -v mvn >/dev/null && echo UP || echo MISS",
                    ScriptBody =
                        "#!/usr/bin/env bash\n" +
                        "set -euo pipefail\n" +
                        "sudo apt-get update && sudo apt-get install -y maven python3-venv python3-pip\n" +
                        "mkdir -p \"$HOME/devops-sandboxes\"\n" +
                        "python3 -m venv \"$HOME/devops-sandboxes/pyvenv\"\n" +
                        "\"$HOME/devops-sandboxes/pyvenv/bin/pip\" install --upgrade pip boto3 flask gunicorn pytest requests\n" +
                        "echo '=== Activate anytime: source ~/devops-sandboxes/pyvenv/bin/activate ==='\n",
                    GuideSteps =
                        "1. Installs Maven + an isolated Python venv (never pollutes system Python!).\n" +
                        "2. Activate anytime inside WSL2 with: source ~/devops-sandboxes/pyvenv/bin/activate",
                    LoginNotes = "Works 100% locally — test boto3 against LocalStack http://localhost:4566 at $0!",
                    PracticeTasks = "mvn -version | source ~/devops-sandboxes/pyvenv/bin/activate && python3 -c 'import boto3, flask; print(\"OK\")'"
                },

                // 3. 1-CLICK DOCKER COMPOSE & COMBO STACKS
                new SandboxItem
                {
                    Id = "jenkins",
                    Kind = "stack",
                    Title = "Jenkins LTS Controller (CI/CD Server)",
                    Tools = "jenkins/jenkins:lts-jdk17",
                    RamEst = "~900 MB",
                    PortUrl = "http://localhost:8080",
                    CheckCmd = "docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-jenkins' && echo UP || (docker ps -a --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-jenkins' && echo STOPPED || echo OFF)",
                    ComposeYaml =
                        "services:\n" +
                        "  jenkins:\n" +
                        "    image: jenkins/jenkins:lts-jdk17\n" +
                        "    container_name: sb-jenkins\n" +
                        "    ports:\n" +
                        "      - \"127.0.0.1:8080:8080\"\n" +
                        "      - \"127.0.0.1:50000:50000\"\n" +
                        "    volumes:\n" +
                        "      - jenkins_home:/var/jenkins_home\n" +
                        "    restart: unless-stopped\n" +
                        "volumes:\n" +
                        "  jenkins_home:\n",
                    StartCmd = "docker compose -f ~/devops-sandboxes/jenkins/compose.yaml up -d",
                    StopCmd = "docker compose -f ~/devops-sandboxes/jenkins/compose.yaml stop",
                    DestroyCmd = "docker compose -f ~/devops-sandboxes/jenkins/compose.yaml down -v && rm -rf ~/devops-sandboxes/jenkins",
                    LogsCmd = "docker logs --tail 60 sb-jenkins",
                    HelperBtnLabel = "Get Admin Password",
                    HelperCmd = "docker exec sb-jenkins cat /var/jenkins_home/secrets/initialAdminPassword",
                    GuideSteps =
                        "1. Click 'Start' (first image pull takes ~30-60s).\n" +
                        "2. Wait ~20s, then click 'Get Admin Password' to print the live initial token in the console below.\n" +
                        "3. Click 'Open UI' (http://localhost:8080) -> paste token -> 'Install suggested plugins'.\n" +
                        "4. Click 'Stop' to keep your jobs/plugins, or 'Destroy' to wipe clean!",
                    LoginNotes = "Bound strictly to 127.0.0.1:8080 (never exposed to LAN/internet!).",
                    PracticeTasks = "Create a Declarative Pipeline job using Jenkinsfile with timeout() + post { always { cleanWs() } }."
                },
                new SandboxItem
                {
                    Id = "k3d-k8s",
                    Kind = "stack",
                    Title = "Local Kubernetes Cluster (k3d · 1 Server + 1 Agent)",
                    Tools = "k3d · k3s · kubectl",
                    RamEst = "~700 MB",
                    PortUrl = "",
                    CheckCmd = "k3d cluster list 2>/dev/null | grep -q 'devops-lab' && echo UP || echo OFF",
                    StartCmd = "k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster start devops-lab || k3d cluster create devops-lab --agents 1 -p '8081:80@loadbalancer'",
                    StopCmd = "k3d cluster stop devops-lab",
                    DestroyCmd = "k3d cluster delete devops-lab",
                    LogsCmd = "kubectl cluster-info && kubectl get nodes -o wide && kubectl get pods -A",
                    HelperBtnLabel = "Cluster Health",
                    HelperCmd = "kubectl get nodes -o wide && kubectl get pods -A",
                    GuideSteps =
                        "1. Requires Docker Engine + CLI Pack A (kubectl + k3d).\n" +
                        "2. Click 'Start' — boots a real 2-node Kubernetes cluster in ~15 seconds!\n" +
                        "3. Ingress port 80 is mapped to http://localhost:8081 on Windows.\n" +
                        "4. Click 'Destroy' when done to free ~700 MB RAM immediately.",
                    LoginNotes = "k3d automatically updates your ~/.kube/config context to k3d-devops-lab!",
                    PracticeTasks = "Deploy nginx Deployment, expose Service, test readinessProbe, NetworkPolicy & Helm upgrade --atomic!"
                },
                new SandboxItem
                {
                    Id = "combo-cicd",
                    Kind = "combo",
                    Title = "COMBO · Jenkins + Ansible + Terraform + k3d Kubernetes",
                    Tools = "Jenkins · Ansible · Terraform · k3d K8s · kubectl · helm",
                    RamEst = "~2.5–3.5 GB",
                    PortUrl = "http://localhost:8080",
                    CheckCmd = "(docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-combo-ops') && (k3d cluster list 2>/dev/null | grep -q 'devops-lab') && echo UP || echo OFF",
                    ComposeYaml =
                        "services:\n" +
                        "  jenkins:\n" +
                        "    image: jenkins/jenkins:lts-jdk17\n" +
                        "    container_name: sb-jenkins\n" +
                        "    ports:\n" +
                        "      - \"127.0.0.1:8080:8080\"\n" +
                        "      - \"127.0.0.1:50000:50000\"\n" +
                        "    volumes:\n" +
                        "      - jenkins_home:/var/jenkins_home\n" +
                        "    restart: unless-stopped\n" +
                        "  ops-toolbox:\n" +
                        "    image: python:3.12-slim\n" +
                        "    container_name: sb-combo-ops\n" +
                        "    command: sleep infinity\n" +
                        "    working_dir: /workspace\n" +
                        "    volumes:\n" +
                        "      - ./workspace:/workspace\n" +
                        "    restart: unless-stopped\n" +
                        "volumes:\n" +
                        "  jenkins_home:\n",
                    StartCmd =
                        "mkdir -p ~/devops-sandboxes/combo-cicd/workspace && " +
                        "docker compose -f ~/devops-sandboxes/combo-cicd/compose.yaml up -d && " +
                        "(k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster start devops-lab || k3d cluster create devops-lab --agents 1 -p '8081:80@loadbalancer')",
                    StopCmd =
                        "docker compose -f ~/devops-sandboxes/combo-cicd/compose.yaml stop && " +
                        "(k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster stop devops-lab || true)",
                    DestroyCmd =
                        "docker compose -f ~/devops-sandboxes/combo-cicd/compose.yaml down -v && " +
                        "(k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster delete devops-lab || true) && " +
                        "rm -rf ~/devops-sandboxes/combo-cicd",
                    LogsCmd = "docker ps --format 'table {{.Names}}\\t{{.Status}}\\t{{.Ports}}' && kubectl get nodes",
                    HelperBtnLabel = "Jenkins Password",
                    HelperCmd = "docker exec sb-jenkins cat /var/jenkins_home/secrets/initialAdminPassword",
                    GuideSteps =
                        "1. One-click launches Jenkins LTS (localhost:8080) + shared /workspace ops-toolbox + live 2-node k3d Kubernetes cluster!\n" +
                        "2. From WSL2, your local terraform + ansible + kubectl + helm talk directly to k3d-devops-lab AND ~/devops-sandboxes/combo-cicd/workspace.\n" +
                        "3. Practice end-to-end: Terraform deploys namespace/resources -> Ansible validates -> Jenkins builds -> kubectl rolls out!\n" +
                        "4. Click 'Destroy' when done to tear down Jenkins, toolbox, AND k3d in 1 click.",
                    LoginNotes = "Use 'Jenkins Password' button above to unlock http://localhost:8080.",
                    PracticeTasks = "1. terraform init && apply k8s provider -> 2. ansible-playbook check -> 3. kubectl get pods -A -> 4. Destroy clean!"
                },
                new SandboxItem
                {
                    Id = "localstack",
                    Kind = "stack",
                    Title = "LocalStack · Local AWS Cloud Emulator ($0 Forever!)",
                    Tools = "S3 · SQS · SNS · DynamoDB · IAM · Lambda",
                    RamEst = "~550 MB",
                    PortUrl = "http://localhost:4566/_localstack/health",
                    CheckCmd = "docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-localstack' && echo UP || (docker ps -a --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-localstack' && echo STOPPED || echo OFF)",
                    ComposeYaml =
                        "services:\n" +
                        "  localstack:\n" +
                        "    image: localstack/localstack:latest\n" +
                        "    container_name: sb-localstack\n" +
                        "    ports:\n" +
                        "      - \"127.0.0.1:4566:4566\"\n" +
                        "    environment:\n" +
                        "      - SERVICES=s3,sqs,sns,dynamodb,iam,sts,lambda\n" +
                        "      - DEBUG=0\n" +
                        "    restart: unless-stopped\n",
                    StartCmd = "docker compose -f ~/devops-sandboxes/localstack/compose.yaml up -d",
                    StopCmd = "docker compose -f ~/devops-sandboxes/localstack/compose.yaml stop",
                    DestroyCmd = "docker compose -f ~/devops-sandboxes/localstack/compose.yaml down -v && rm -rf ~/devops-sandboxes/localstack",
                    LogsCmd = "docker logs --tail 50 sb-localstack",
                    HelperBtnLabel = "Test S3 Bucket",
                    HelperCmd = "AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 s3 mb s3://lab-bucket && AWS_ACCESS_KEY_ID=test AWS_SECRET_ACCESS_KEY=test AWS_DEFAULT_REGION=us-east-1 aws --endpoint-url=http://localhost:4566 s3 ls",
                    GuideSteps =
                        "1. Click 'Start' — emulates core AWS services at http://localhost:4566 with ZERO AWS credit card needed!\n" +
                        "2. Click 'Test S3 Bucket' to create & list s3://lab-bucket using real AWS CLI v2.\n" +
                        "3. Works with Terraform (endpoints block) AND Python boto3 (endpoint_url='http://localhost:4566')!",
                    LoginNotes = "Dummy creds only: AWS_ACCESS_KEY_ID=test / AWS_SECRET_ACCESS_KEY=test (strictly local!).",
                    PracticeTasks = "Create S3 + SQS queue + DLQ + test Python boto3 paginator cleaner locally!"
                },
                new SandboxItem
                {
                    Id = "postgres",
                    Kind = "stack",
                    Title = "PostgreSQL 16 + Adminer Web GUI (DB Ops & SQL Drills)",
                    Tools = "postgres:16-alpine · adminer",
                    RamEst = "~160 MB",
                    PortUrl = "http://localhost:8082",
                    CheckCmd = "docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-postgres' && echo UP || (docker ps -a --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-postgres' && echo STOPPED || echo OFF)",
                    ComposeYaml =
                        "services:\n" +
                        "  postgres:\n" +
                        "    image: postgres:16-alpine\n" +
                        "    container_name: sb-postgres\n" +
                        "    environment:\n" +
                        "      POSTGRES_USER: sre\n" +
                        "      POSTGRES_PASSWORD: local-lab-only-change-me\n" +
                        "      POSTGRES_DB: appdb\n" +
                        "    ports:\n" +
                        "      - \"127.0.0.1:5432:5432\"\n" +
                        "    volumes:\n" +
                        "      - pgdata:/var/lib/postgresql/data\n" +
                        "    restart: unless-stopped\n" +
                        "  adminer:\n" +
                        "    image: adminer:latest\n" +
                        "    container_name: sb-adminer\n" +
                        "    ports:\n" +
                        "      - \"127.0.0.1:8082:8080\"\n" +
                        "    depends_on: [postgres]\n" +
                        "    restart: unless-stopped\n" +
                        "volumes:\n" +
                        "  pgdata:\n",
                    StartCmd = "docker compose -f ~/devops-sandboxes/postgres/compose.yaml up -d",
                    StopCmd = "docker compose -f ~/devops-sandboxes/postgres/compose.yaml stop",
                    DestroyCmd = "docker compose -f ~/devops-sandboxes/postgres/compose.yaml down -v && rm -rf ~/devops-sandboxes/postgres",
                    LogsCmd = "docker logs --tail 40 sb-postgres",
                    HelperBtnLabel = "Check DB Ready",
                    HelperCmd = "docker exec sb-postgres pg_isready -U sre -d appdb",
                    GuideSteps =
                        "1. Click 'Start' — boots PostgreSQL 16 (127.0.0.1:5432) + Adminer GUI (http://localhost:8082).\n" +
                        "2. Local sandbox credentials: System=PostgreSQL, Server=postgres, User=sre, DB=appdb (password in local compose.yaml).",
                    LoginNotes = "Bound strictly to 127.0.0.1 — never use sandbox defaults in production!",
                    PracticeTasks = "Run EXPLAIN (ANALYZE, BUFFERS), test pg_stat_activity, practice pg_dump & pg_restore drill!"
                },
                new SandboxItem
                {
                    Id = "nginx-demo",
                    Kind = "stack",
                    Title = "Nginx Reverse Proxy Sandbox (localhost:8090)",
                    Tools = "nginx:1.27-alpine",
                    RamEst = "~25 MB",
                    PortUrl = "http://localhost:8090",
                    CheckCmd = "docker ps --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-nginx' && echo UP || (docker ps -a --format '{{.Names}}' 2>/dev/null | grep -qx 'sb-nginx' && echo STOPPED || echo OFF)",
                    ComposeYaml =
                        "services:\n" +
                        "  nginx:\n" +
                        "    image: nginx:1.27-alpine\n" +
                        "    container_name: sb-nginx\n" +
                        "    ports:\n" +
                        "      - \"127.0.0.1:8090:80\"\n" +
                        "    restart: unless-stopped\n",
                    StartCmd = "docker compose -f ~/devops-sandboxes/nginx-demo/compose.yaml up -d",
                    StopCmd = "docker compose -f ~/devops-sandboxes/nginx-demo/compose.yaml stop",
                    DestroyCmd = "docker compose -f ~/devops-sandboxes/nginx-demo/compose.yaml down -v && rm -rf ~/devops-sandboxes/nginx-demo",
                    LogsCmd = "docker logs --tail 40 sb-nginx",
                    HelperBtnLabel = "curl -I Check",
                    HelperCmd = "curl -sS -I http://localhost:8090",
                    GuideSteps =
                        "1. Instant 25 MB Nginx sandbox for HTTP header, curl -v, proxy & rate-limit testing.\n" +
                        "2. Click 'curl -I Check' to inspect live Server headers and status code.",
                    LoginNotes = "No auth needed — bound strictly to 127.0.0.1:8090.",
                    PracticeTasks = "Test curl -v http://localhost:8090, inspect nginx -t, harden with server_tokens off!"
                }
            };
        }
    }

    public static class SandboxLabUI
    {
        private static readonly Dictionary<string, string> _status = new Dictionary<string, string>();
        private static readonly StringBuilder _console = new StringBuilder();
        private static bool _busy = false;
        private static string _hostSummary = "Click 'Refresh Status' to probe Docker, CLIs & running sandboxes.";

        private static string WinToBashScriptPath(string id)
        {
            return "~/devops-sandboxes/scripts/" + id + ".sh";
        }

        private static void WriteFilesInWsl(SandboxItem item)
        {
            if (!string.IsNullOrEmpty(item.ScriptBody))
            {
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(item.ScriptBody.Replace("\r\n", "\n")));
                string cmd = "mkdir -p ~/devops-sandboxes/scripts && printf '%s' '" + b64 + "' | base64 -d > ~/devops-sandboxes/scripts/" + item.Id + ".sh && chmod +x ~/devops-sandboxes/scripts/" + item.Id + ".sh";
                LabPlaygroundUI.RunWslCommand(cmd, 15000);
            }
            if (!string.IsNullOrEmpty(item.ComposeYaml))
            {
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(item.ComposeYaml.Replace("\r\n", "\n")));
                string cmd = "mkdir -p ~/devops-sandboxes/" + item.Id + " && printf '%s' '" + b64 + "' | base64 -d > ~/devops-sandboxes/" + item.Id + "/compose.yaml";
                LabPlaygroundUI.RunWslCommand(cmd, 15000);
            }
        }

        private static void AppendOut(string header, WslExecResult res)
        {
            _console.AppendLine();
            _console.AppendLine("=== " + header + " ===");
            if (!string.IsNullOrEmpty(res.Stdout)) _console.AppendLine(res.Stdout);
            if (!string.IsNullOrEmpty(res.Stderr)) _console.AppendLine("[stderr] " + res.Stderr);
            _console.AppendLine("[EXIT " + res.ExitCode + " · " + res.ElapsedMs + " ms]");
            if (_console.Length > 35000) _console.Remove(0, _console.Length - 25000);
        }

        public static int RunningCount()
        {
            return _status.Values.Count(v => v == "UP");
        }

        private static void RefreshStatusesAsync(List<SandboxItem> items, Dispatcher disp, Action refreshUi)
        {
            if (_busy) return;
            _busy = true;
            refreshUi();
            Task.Run(delegate
            {
                WslExecResult mem = LabPlaygroundUI.RunWslCommand("free -h | awk 'NR==2{print \"RAM \" $3 \"/\" $2 \" (avail \" $7 \")\"}'; df -h / | awk 'NR==2{print \"Disk \" $4 \" free\"}'", 10000);
                Dictionary<string, string> next = new Dictionary<string, string>();
                for (int i = 0; i < items.Count; i++)
                {
                    WslExecResult r = LabPlaygroundUI.RunWslCommand(items[i].CheckCmd, 10000);
                    string v = (r.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "MISS";
                    if (v.Length > 26) v = v.Substring(0, 26);
                    next[items[i].Id] = v;
                }
                disp.BeginInvoke(new Action(delegate
                {
                    _status.Clear();
                    foreach (KeyValuePair<string, string> kv in next) _status[kv.Key] = kv.Value;
                    _hostSummary = (mem.Stdout ?? "").Replace("\r\n", "  ·  ").Replace("\n", "  ·  ").Trim();
                    _busy = false;
                    refreshUi();
                }));
            });
        }

        private static void RunStackActionAsync(SandboxItem item, string label, string cmd, bool writeCompose, Dispatcher disp, Action refreshUi, List<SandboxItem> allItems)
        {
            if (_busy || string.IsNullOrEmpty(cmd)) return;
            _busy = true;
            refreshUi();
            Task.Run(delegate
            {
                if (writeCompose) WriteFilesInWsl(item);
                WslExecResult r = LabPlaygroundUI.RunWslCommand(cmd, 180000);
                WslExecResult st = LabPlaygroundUI.RunWslCommand(item.CheckCmd, 10000);
                string sv = (st.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "OFF";
                disp.BeginInvoke(new Action(delegate
                {
                    AppendOut(item.Title + " · " + label, r);
                    _status[item.Id] = sv.Length > 26 ? sv.Substring(0, 26) : sv;
                    _busy = false;
                    refreshUi();
                }));
            });
        }

        public static UIElement BuildTab(TrackerEngine eng, Dispatcher disp, Action refreshUi)
        {
            List<SandboxItem> items = SandboxCatalog.BuildPhaseA();
            StackPanel root = new StackPanel();

            int upCnt = items.Count(x => (x.Kind == "stack" || x.Kind == "combo") && _status.ContainsKey(x.Id) && _status[x.Id] == "UP");
            int cliOk = items.Count(x => (x.Kind == "engine" || x.Kind == "cli") && _status.ContainsKey(x.Id) && _status[x.Id] == "UP");

            // Top Command Banner
            Border banner = new Border { Background = Theme.Panel, BorderBrush = Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(15, 11, 15, 11), Margin = new Thickness(0, 0, 0, 10) };
            Grid bg = new Grid();
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel bl = new StackPanel();
            bl.Children.Add(new TextBlock { Text = "1-CLICK DEVOPS SANDBOX LAB (PHASE A · $0 LOCAL WSL2)  ·  " + cliOk + "/5 TOOLS READY  ·  " + upCnt + " STACK(S) RUNNING", FontSize = 11.8, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, TextWrapping = TextWrapping.Wrap });
            bl.Children.Add(new TextBlock { Text = _hostSummary + "  ·  All stacks bind strictly to 127.0.0.1 and destroy cleanly with zero leftover RAM/disk!", FontSize = 10.6, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 12, 0) });
            bg.Children.Add(bl);

            WrapPanel br = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            Button refBtn = Theme.ActionButton(_busy ? "Working..." : "Refresh Status", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 11, 5, 11);
            refBtn.IsEnabled = !_busy;
            refBtn.Margin = new Thickness(0, 0, 6, 0);
            refBtn.Click += delegate { RefreshStatusesAsync(items, disp, refreshUi); };
            br.Children.Add(refBtn);

            Button instAll = Theme.ActionButton("Install All CLIs + Docker", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 11, 5, 11);
            instAll.IsEnabled = !_busy;
            instAll.Margin = new Thickness(0, 0, 6, 0);
            instAll.ToolTip = "Silently installs Docker Engine + CLI Packs A–D inside WSL2 in 1 click (uses local passwordless sudo)";
            instAll.Click += delegate
            {
                if (_busy) return;
                _busy = true;
                refreshUi();
                Task.Run(delegate
                {
                    WslExecResult su = LabPlaygroundUI.RunWslCommand("sudo -n true", 6000);
                    if (su.ExitCode != 0)
                    {
                        disp.BeginInvoke(new Action(delegate
                        {
                            AppendOut("INSTALL ALL PREREQUISITES", new WslExecResult { ExitCode = 1, Stderr = "Passwordless sudo not active in WSL2 (/etc/sudoers.d). Run sudoers setup once or click individual Install buttons." });
                            _busy = false;
                            refreshUi();
                        }));
                        return;
                    }
                    List<SandboxItem> prereqs = items.Where(x => x.Kind == "engine" || x.Kind == "cli").ToList();
                    for (int pi = 0; pi < prereqs.Count; pi++)
                    {
                        SandboxItem pItem = prereqs[pi];
                        WriteFilesInWsl(pItem);
                        WslExecResult r = LabPlaygroundUI.RunWslCommand("bash " + WinToBashScriptPath(pItem.Id), 300000);
                        WslExecResult sr = LabPlaygroundUI.RunWslCommand(pItem.CheckCmd, 10000);
                        string sv = (sr.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "MISS";
                        disp.BeginInvoke(new Action(delegate
                        {
                            AppendOut("INSTALL · " + pItem.Title, r);
                            _status[pItem.Id] = sv.Length > 26 ? sv.Substring(0, 26) : sv;
                            refreshUi();
                        }));
                    }
                    disp.BeginInvoke(new Action(delegate { _busy = false; refreshUi(); }));
                });
            };
            br.Children.Add(instAll);

            Button killAll = Theme.ActionButton("Destroy All", Theme.Card, Theme.Danger, Theme.Danger, 11, 5, 11);
            killAll.IsEnabled = !_busy;
            killAll.Click += delegate
            {
                if (!Theme.ConfirmToggle("Destroy ALL running Docker sandboxes & k3d cluster (frees RAM & deletes lab volumes)", false)) return;
                _busy = true;
                refreshUi();
                Task.Run(delegate
                {
                    string cmd = "for f in ~/devops-sandboxes/*/compose.yaml; do [ -f \"$f\" ] && docker compose -f \"$f\" down -v || true; done; (k3d cluster list 2>/dev/null | grep -q 'devops-lab' && k3d cluster delete devops-lab || true); echo 'ALL_SANDBOXES_DESTROYED'";
                    WslExecResult r = LabPlaygroundUI.RunWslCommand(cmd, 120000);
                    disp.BeginInvoke(new Action(delegate
                    {
                        AppendOut("DESTROY ALL SANDBOXES", r);
                        _status.Clear();
                        _busy = false;
                        refreshUi();
                    }));
                });
            };
            br.Children.Add(killAll);
            Grid.SetColumn(br, 1); bg.Children.Add(br);
            banner.Child = bg;
            root.Children.Add(banner);

            // Render Groups
            string[][] groups = new string[][] {
                new string[] { "engine", "1. BASE ENGINE (1-CLICK SILENT INSTALL — PASSWORDLESS SUDO ACTIVE)" },
                new string[] { "cli", "2. 1-CLICK CLI TOOL PACKS (AWS, AZURE, OC, TERRAFORM, ANSIBLE, K8S, TRIVY, MAVEN)" },
                new string[] { "combo", "3. MULTI-TOOL COMBO STACK (JENKINS + ANSIBLE + TERRAFORM + K3D KUBERNETES)" },
                new string[] { "stack", "4. SINGLE-TOOL 1-CLICK SANDBOX STACKS (DOCKER COMPOSE)" }
            };

            for (int gi = 0; gi < groups.Length; gi++)
            {
                string gKey = groups[gi][0];
                root.Children.Add(new TextBlock { Text = groups[gi][1], FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = gKey == "combo" ? Theme.Warn : Theme.Sky, Margin = new Thickness(2, 10, 0, 6) });
                List<SandboxItem> gItems = items.Where(x => x.Kind == gKey).ToList();
                for (int i = 0; i < gItems.Count; i++)
                    root.Children.Add(BuildCard(gItems[i], items, disp, refreshUi));
            }

            // Live Sandbox Action Console
            Border conCard = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13, 10, 13, 10), Margin = new Thickness(0, 12, 0, 0) };
            StackPanel csp = new StackPanel();
            Grid ch = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            ch.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ch.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            ch.Children.Add(new TextBlock { Text = "SANDBOX EXECUTION CONSOLE (LIVE OUTPUT)", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Green, VerticalAlignment = VerticalAlignment.Center });
            Button clr = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 8, 3, 10);
            clr.Click += delegate { _console.Clear(); refreshUi(); };
            Grid.SetColumn(clr, 1); ch.Children.Add(clr);
            csp.Children.Add(ch);
            TextBox outTb = new TextBox
            {
                Text = _console.Length > 0 ? _console.ToString() : "Click 'Refresh Status', 'Install (WSL2 Window)', or 'Start' on any card above to see live output here.",
                IsReadOnly = true,
                Height = 190,
                Background = Theme.BrushHex("#04070F"),
                Foreground = Theme.BrushHex("#CBD5E1"),
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(1),
                FontFamily = new MediaFontFamily("Consolas"),
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                VerticalContentAlignment = VerticalAlignment.Top,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(9, 7, 9, 7)
            };
            outTb.Loaded += delegate { outTb.ScrollToEnd(); };
            csp.Children.Add(outTb);
            conCard.Child = csp;
            root.Children.Add(conCard);

            return root;
        }

        private static Border BuildCard(SandboxItem item, List<SandboxItem> allItems, Dispatcher disp, Action refreshUi)
        {
            string st = _status.ContainsKey(item.Id) ? _status[item.Id] : "UNKNOWN";
            bool isUp = (st == "UP");
            bool isStopped = (st == "STOPPED" || st == "OFF");
            bool isMiss = st.StartsWith("MISS");

            MediaBrush bd = isUp ? Theme.GreenBorder : (item.Kind == "combo" ? Theme.Warn : Theme.Border);
            MediaBrush bg = isUp ? Theme.BrushHex("#0C1E19") : Theme.Panel;
            MediaBrush stFg = isUp ? Theme.GreenText : (isMiss ? Theme.Warn : (isStopped ? Theme.Muted : Theme.Sky));
            string stLabel = isUp ? ((item.Kind == "engine" || item.Kind == "cli") ? "INSTALLED" : "RUNNING") : st;

            Border card = new Border { Background = bg, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(11), Padding = new Thickness(13, 10, 13, 10), Margin = new Thickness(0, 0, 0, 8) };
            StackPanel sp = new StackPanel();

            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel meta = new StackPanel();
            WrapPanel titleRow = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            titleRow.Children.Add(new TextBlock { Text = item.Title, FontSize = 13, FontWeight = FontWeights.Bold, Foreground = isUp ? Theme.GreenText : Theme.Text, Margin = new Thickness(0, 0, 8, 0) });
            Border badge = Theme.Pill(stLabel, Theme.PanelSoft, stFg, stFg, 9);
            titleRow.Children.Add(badge);
            meta.Children.Add(titleRow);
            meta.Children.Add(new TextBlock { Text = item.Tools + "   ·   " + item.RamEst + (!string.IsNullOrEmpty(item.PortUrl) ? "   ·   " + item.PortUrl : ""), FontSize = 10.6, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
            top.Children.Add(meta);

            // Buttons
            WrapPanel btns = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            if (item.Kind == "engine" || item.Kind == "cli")
            {
                Button inst = Theme.ActionButton(_busy ? "Installing..." : "1-Click Install", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 10.5);
                inst.IsEnabled = !_busy;
                inst.Margin = new Thickness(0, 0, 5, 2);
                inst.ToolTip = "Silently installs inside WSL2 using passwordless sudo (zero pop-ups!); falls back to WSL2 window only if sudo asks for a password";
                inst.Click += delegate
                {
                    if (_busy) return;
                    _busy = true;
                    refreshUi();
                    Task.Run(delegate
                    {
                        WriteFilesInWsl(item);
                        WslExecResult su = LabPlaygroundUI.RunWslCommand("sudo -n true", 6000);
                        if (su.ExitCode == 0)
                        {
                            WslExecResult r = LabPlaygroundUI.RunWslCommand("bash " + WinToBashScriptPath(item.Id), 300000);
                            WslExecResult sr = LabPlaygroundUI.RunWslCommand(item.CheckCmd, 10000);
                            string sv = (sr.Stdout ?? "").Trim().Split('\n').LastOrDefault() ?? "MISS";
                            disp.BeginInvoke(new Action(delegate
                            {
                                AppendOut("1-CLICK INSTALL · " + item.Title, r);
                                _status[item.Id] = sv.Length > 26 ? sv.Substring(0, 26) : sv;
                                _busy = false;
                                refreshUi();
                            }));
                        }
                        else
                        {
                            disp.BeginInvoke(new Action(delegate
                            {
                                _busy = false;
                                refreshUi();
                                try
                                {
                                    Process.Start(new ProcessStartInfo("wsl.exe", "-d Ubuntu-24.04 -- bash -lc \"bash " + WinToBashScriptPath(item.Id) + "; echo; read -p 'Press Enter to close...'\"") { UseShellExecute = true });
                                }
                                catch { }
                            }));
                        }
                    });
                };
                btns.Children.Add(inst);

                Button chk = Theme.ActionButton("Verify", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 9, 4, 10.5);
                chk.IsEnabled = !_busy;
                chk.Margin = new Thickness(0, 0, 0, 2);
                chk.Click += delegate { RunStackActionAsync(item, "VERIFY", item.CheckCmd, false, disp, refreshUi, allItems); };
                btns.Children.Add(chk);
            }
            else
            {
                Button startB = Theme.ActionButton("Start", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 9, 4, 10.5);
                startB.IsEnabled = !_busy;
                startB.Margin = new Thickness(0, 0, 4, 2);
                startB.Click += delegate { RunStackActionAsync(item, "START", item.StartCmd, true, disp, refreshUi, allItems); };
                btns.Children.Add(startB);

                if (!string.IsNullOrEmpty(item.PortUrl))
                {
                    Button openB = Theme.ActionButton("Open UI", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 4, 10.5);
                    openB.Margin = new Thickness(0, 0, 4, 2);
                    openB.Click += delegate { TrackerEngine.OpenUrl(item.PortUrl); };
                    btns.Children.Add(openB);
                }
                if (!string.IsNullOrEmpty(item.HelperBtnLabel))
                {
                    Button hB = Theme.ActionButton(item.HelperBtnLabel, Theme.Card, Theme.Warn, Theme.Warn, 8, 4, 10.2);
                    hB.IsEnabled = !_busy;
                    hB.Margin = new Thickness(0, 0, 4, 2);
                    hB.Click += delegate { RunStackActionAsync(item, item.HelperBtnLabel.ToUpperInvariant(), item.HelperCmd, false, disp, refreshUi, allItems); };
                    btns.Children.Add(hB);
                }
                Button logB = Theme.ActionButton("Logs", Theme.Card, Theme.Border, Theme.Sky, 8, 4, 10.2);
                logB.IsEnabled = !_busy;
                logB.Margin = new Thickness(0, 0, 4, 2);
                logB.Click += delegate { RunStackActionAsync(item, "LOGS", item.LogsCmd, false, disp, refreshUi, allItems); };
                btns.Children.Add(logB);

                Button stopB = Theme.ActionButton("Stop", Theme.Card, Theme.Border, Theme.Muted, 8, 4, 10.2);
                stopB.IsEnabled = !_busy;
                stopB.Margin = new Thickness(0, 0, 4, 2);
                stopB.Click += delegate { RunStackActionAsync(item, "STOP", item.StopCmd, false, disp, refreshUi, allItems); };
                btns.Children.Add(stopB);

                Button delB = Theme.ActionButton("Destroy", Theme.Card, Theme.Danger, Theme.Danger, 8, 4, 10.2);
                delB.IsEnabled = !_busy;
                delB.Margin = new Thickness(0, 0, 0, 2);
                delB.Click += delegate
                {
                    if (!Theme.ConfirmToggle("Destroy sandbox '" + item.Title + "' & delete its lab volumes", false)) return;
                    RunStackActionAsync(item, "DESTROY", item.DestroyCmd, false, disp, refreshUi, allItems);
                };
                btns.Children.Add(delB);
            }
            Grid.SetColumn(btns, 1); top.Children.Add(btns);
            sp.Children.Add(top);

            // Expandable On-Screen Guide
            Expander exp = new Expander
            {
                Header = "Guide · Setup, Login & What to Practice",
                FontSize = 10.5,
                Foreground = Theme.Sky,
                Margin = new Thickness(0, 6, 0, 0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            StackPanel gp = new StackPanel { Margin = new Thickness(0, 5, 0, 0) };
            Border gb = new Border { Background = Theme.BrushHex("#060A13"), BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 7, 10, 7) };
            StackPanel gsp = new StackPanel();
            gsp.Children.Add(new TextBlock { Text = item.GuideSteps, FontSize = 11, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, LineHeight = 16.5 });
            if (!string.IsNullOrEmpty(item.LoginNotes))
                gsp.Children.Add(new TextBlock { Text = "Login / Security: " + item.LoginNotes, FontSize = 10.6, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0) });
            if (!string.IsNullOrEmpty(item.PracticeTasks))
                gsp.Children.Add(new TextBlock { Text = "Practice: " + item.PracticeTasks, FontFamily = new MediaFontFamily("Consolas"), FontSize = 10.4, Foreground = Theme.GreenText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
            gb.Child = gsp;
            gp.Children.Add(gb);
            exp.Content = gp;
            sp.Children.Add(exp);

            card.Child = sp;
            return card;
        }
    }
}
