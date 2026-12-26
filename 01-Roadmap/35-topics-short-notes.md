# 📝 All 35 Topics — High-Yield Short Notes (5-YOE DevOps, Multi-Cloud & OpenShift 4)

> **Quick Revision Sheet for All 35 Skills:** Plain-English definition, core architecture bullets, must-know commands/templates, and #1 interview traps. Click any topic title to open its interactive **22-Q&A + Validated YouTube** page!

---

## 01. [Hardware & RAID](../detail.html?topic=hardware) (`P1 · W01` · `4 h`)
- **What It Is:** Physical & virtual compute primitives (CPU cores/threads, L1–L3 cache, NUMA, ECC RAM, NVMe/SSD IOPS vs throughput, BIOS/UEFI, and RAID levels) that govern cloud VM sizing, database latency, and container performance.
- **vCPU vs Physical Core:** 1 vCPU on AWS/Azure is typically 1 hyperthread; noisy-neighbor CPU steal (`%st`) shows hypervisor throttling.
- **IOPS vs Throughput:** Small random 4KB DB reads are IOPS-bound; large sequential backups/logs are MB/s throughput-bound.
- **NUMA & Cache:** Cross-socket memory access adds latency; pin high-throughput K8s pods with CPU Manager `static` policy.
- **RAID Trade-offs:** RAID 0 (no fault tolerance), RAID 1 (mirror), RAID 5 (4x write penalty), RAID 6 (6x penalty), **RAID 10** (best for prod DBs).
- **Top Traps:** Assuming higher GBps sequential throughput fixes a random-4KB DB bottleneck (always check IOPS & queue depth!). | Disabling swap blindly without tuning `vm.swappiness` — Linux OOM-kills critical processes earlier under brief spikes.
```bash
lscpu | grep -E 'Model|Thread|NUMA|CPU\(s\)'
free -h && cat /proc/meminfo | head -n 5
lsblk -d -o NAME,ROTA,SIZE,MODEL  # 0=SSD/NVMe
fio --name=randread --ioengine=libaio --rw=randread --bs=4k --numjobs=4 --size=1G
dmidecode -t memory | grep -E 'Size:|Speed:|Error'
```

## 02. [Networking & CIDR Subnetting](../detail.html?topic=networking) (`P1 · W01` · `16 h`)
- **What It Is:** Foundational packet transport across OSI/TCP-IP layers: IPv4 CIDR subnetting, ARP/L2 switching, L3 routing/NAT, DNS resolution, TCP state machine, HTTP/1.1–3, and TLS 1.3 / mTLS encryption.
- **Cloud Subnet Math:** Both AWS & Azure reserve **5 IPs per subnet** (Network, Router, DNS, Future, Broadcast) — a `/28` (16 IPs) yields only **11** usable.
- **TCP vs UDP:** TCP uses 3-way handshake, ACKs, congestion control (FIN graceful vs RST abort); UDP is connectionless (DNS, QUIC/HTTP3, WireGuard).
- **DNS Records:** `A/AAAA` (IP), `CNAME` (alias, never on zone apex), `MX` (mail), `TXT` (SPF/verification), `NS` (delegation), TTL caching.
- **TLS 1.3 & mTLS:** 1-RTT encrypted handshake with forward secrecy; mTLS authenticates *both* server and client X.509 certificates.
- **Top Traps:** Putting K8s/EKS/AKS pods in a tiny `/27` or `/28` subnet — ENI/Pod IPs exhaust immediately! | Confusing HTTP `502` (bad/crashed upstream) vs `503` (no healthy backends) vs `504` (upstream timeout / keep-alive mismatch).
```bash
ip -br a && ip route show
ss -tulnp  # listening sockets + PIDs
dig +trace +short api.example.com
tcpdump -i any -nn port 443 -c 25
curl -sS -o /dev/null -w 'dns:%{time_namelookup} tls:%{time_appconnect} ttfb:%{time_starttransfer}\n' https://host
openssl s_client -connect host:443 -servername host </dev/null
```

## 03. [Linux Internals & 70+ Commands](../detail.html?topic=linux) (`P1, P7 · W02–03, W23` · `34 h`)
- **What It Is:** Core Linux OS administration and production debugging: boot sequence, systemd units, FHS/LVM storage, inodes, permissions/SUID, process signals, SSH, and kernel-level syscall/performance diagnostics.
- **Boot Flow:** UEFI/BIOS → GRUB2 → Kernel + `initramfs` → PID 1 `systemd` mounts `/etc/fstab` & starts targets.
- **Inodes vs Blocks:** `df -h` shows free space, but 100% `df -i` (millions of tiny files) still throws *No space left on device*.
- **Deleted Open FDs:** Deleting a log held open by a daemon doesn't free blocks until PID reloads/closes FD (`lsof +L1`).
- **LVM Live Extend:** Add physical disk → `pvcreate` → `vgextend` → `lvextend -r -L +10G` (`-r` resizes ext4/xfs online).
- **Top Traps:** Running `kill -9` (SIGKILL) first — skips graceful flush/lock cleanup; always try `SIGTERM` (15) first. | Editing `/etc/fstab` without running `mount -a` before reboot — drops server into emergency shell!
```bash
lsof +L1 ; df -h ; df -i ; ncdu -x /
journalctl -xeu app.service --since '15 min ago'
strace -f -e trace=network,file -p <PID>
vmstat 1 5 ; iostat -xz 1 3 ; sar -u 1 3
# /etc/systemd/system/app.service
[Service]
User=appuser
ExecStart=/usr/local/bin/app
Restart=always
RestartSec=3
```

## 04. [Nginx Reverse Proxy & LB](../detail.html?topic=nginx) (`P7 · W23` · `8 h`)
- **What It Is:** High-concurrency event-driven reverse proxy, L7 load balancer, TLS terminator, static cache, and rate-limiter sitting in front of backend microservices.
- **Reverse Proxy & Headers:** Terminates client TLS and forwards `X-Forwarded-For`, `X-Forwarded-Proto`, and `Host` to upstreams.
- **Upstream Keepalive:** Reuses backend TCP connections (`keepalive 32; proxy_http_version 1.1;`) to avoid ephemeral port exhaustion.
- **Rate Limiting:** Token/leaky-bucket `limit_req_zone` protects APIs from bursts and DDoS without crashing backends.
- **Zero-Downtime Reload:** Validate syntax with `nginx -t`, then `nginx -s reload` spawns new workers gracefully.
- **Top Traps:** Forgetting `proxy_set_header Connection "";` with `proxy_http_version 1.1` — breaks upstream keepalive! | Reloading Nginx without running `nginx -t` first — typos silently leave old config or fail startup.
```bash
nginx -t && nginx -s reload
# /etc/nginx/conf.d/api.conf
limit_req_zone $binary_remote_addr zone=api:10m rate=10r/s;
upstream app_be { server 10.0.1.10:8080; keepalive 32; }
server {
  listen 443 ssl http2;
  location / {
    limit_req zone=api burst=20 nodelay;
    proxy_pass http://app_be;
    proxy_http_version 1.1;
    proxy_set_header Connection "";
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
  }
}
```

## 05. [Bash Scripting & Automation](../detail.html?topic=bash) (`P1, P7 · W03, W23` · `12 h`)
- **What It Is:** Portable Unix shell automation for server bootstrapping, CI/CD glue, log parsing, and health checks using strict error handling and deterministic quoting.
- **Strict Mode:** `set -euo pipefail` exits immediately on command error (`-e`), unset variable (`-u`), or failed pipe stage.
- **Cleanup Traps:** `trap cleanup EXIT INT TERM` removes temp files/locks even if the script aborts mid-run.
- **Safe Quoting & Arrays:** Always quote expansions (`"$var"`, `"${arr[@]}"`) to prevent word-splitting & globbing bugs.
- **Structured Parsing:** Use `jq` for JSON and `awk` for columnar text instead of fragile `grep | cut` chains.
- **Top Traps:** Using `set -e` without `pipefail` — `false | true` returns exit code `0`! | Unquoted variables with spaces (`rm -rf $DIR/*`) causing catastrophic accidental deletes.
```bash
#!/usr/bin/env bash
set -euo pipefail
TMP=$(mktemp)
trap 'rm -f "$TMP"' EXIT

for pod in $(kubectl get pods -o json | jq -r '.items[].metadata.name'); do
  echo "Checking: $pod"
done
# Default value if unset: REGION=${AWS_REGION:-ap-south-1}
```

## 06. [Git Internals & Workflows](../detail.html?topic=git) (`P1 · W03` · `10 h`)
- **What It Is:** Distributed version control system built as a content-addressable DAG of blobs, trees, and commits enabling safe branching, rebasing, bisection, and recovery.
- **Merge vs Rebase:** `merge` preserves branch topology with a merge commit; `rebase` replays linear history (never rebase shared public branches!).
- **Reset vs Revert:** `reset --soft/--mixed/--hard` rewrites local HEAD/index/workdir; `revert` appends an undo commit safely on `main`.
- **Reflog Rescue:** `git reflog` records every local HEAD move for ~90 days, recovering force-reset or deleted branch commits.
- **Bisect & Cherry-Pick:** `git bisect` binary-searches O(log N) commits for regressions; `cherry-pick` copies single hotfix commits.
- **Top Traps:** Running `git push --force` on shared `main` — always use `--force-with-lease` on personal feature branches only. | Committing secrets and only deleting them in a later commit — secrets remain in Git history unless scrubbed (`git filter-repo`) AND rotated!
```bash
git rebase -i HEAD~3          # squash/reword local branch
git revert <sha>              # safe undo on shared main
git reflog                    # find lost commit SHA
git reset --hard HEAD@{2}     # restore from reflog
git bisect start HEAD v1.2.0  # binary-search bug
git stash push -u -m 'wip'    # stash untracked too
```

## 07. [GitHub Workflows & Governance](../detail.html?topic=github) (`P1 · W03` · `Incl. W03`)
- **What It Is:** Repository governance, code review enforcement, and supply-chain security controls layered atop Git for enterprise team collaboration.
- **Branch Rulesets:** Enforce PR reviews, linear history, required status checks (CI/Trivy/Sonar), and block force-pushes on `main`.
- **CODEOWNERS:** Automatically assigns domain owners (e.g., `/terraform/ @infra-team`) as required PR reviewers.
- **Push Protection:** Scans commits before push completes and blocks AWS keys, PATs, and private keys.
- **Fine-Grained PATs:** Scope tokens to specific repos and minimal permissions with short expiry (prefer GitHub Apps/OIDC in CI).
- **Top Traps:** Allowing admins to bypass branch protection without audit — attackers target admin PATs first. | Using classic broad-scope PATs across orgs instead of repo-scoped fine-grained PATs or GitHub Apps.
```bash
# .github/CODEOWNERS
*               @platform-leads
/terraform/     @cloud-infra-team
/.github/       @secops-team

# GitHub CLI productivity
gh auth status
gh pr create --fill --reviewer platform-leads
gh run watch --exit-status
```

## 08. [GitLab CI/CD](../detail.html?topic=gitlab) (`P7 · W24` · `14 h`)
- **What It Is:** Integrated DevSecOps platform using `.gitlab-ci.yml` pipelines, ephemeral Docker/K8s Runners, DAG execution, and built-in Terraform HTTP state.
- **Runners & Executors:** Runners execute jobs via Docker, Kubernetes, or Shell executors; keep runners tagged & auto-scaled.
- **Cache vs Artifacts:** `cache` speeds up dependencies (`.m2`, `node_modules`) across runs; `artifacts` pass build outputs downstream.
- **DAG (`needs:`):** Breaks rigid stage barriers so independent scan/test jobs run immediately in parallel.
- **Rules & Environments:** Use `rules:` (replacing legacy `only/except`) and `when: manual` for protected prod gates.
- **Top Traps:** Using `cache` to pass compiled binaries between stages — caches aren't guaranteed; always use `artifacts`! | Enabling shared unprotected runners on secret deployment jobs without environment/branch protection.
```bash
stages: [build, scan, deploy]
cache: { key: "$CI_COMMIT_REF_SLUG", paths: [.m2/repository] }
build_jar:
  stage: build
  image: maven:3.9-eclipse-temurin-21
  script: ["mvn -B -Dmaven.repo.local=.m2/repository package"]
  artifacts: { paths: [target/*.jar], expire_in: 1 day }
trivy_fs:
  stage: scan
  needs: []  # runs immediately via DAG
  script: ["trivy fs --exit-code 1 --severity HIGH,CRITICAL ."]
```

## 09. [Apache Maven](../detail.html?topic=maven) (`P7 · W24` · `6 h`)
- **What It Is:** Standard Java build automation and dependency management tool driven by `pom.xml` coordinates (`groupId:artifactId:version`) and deterministic lifecycle phases.
- **Build Lifecycle:** `validate → compile → test → package → verify → install → deploy` (`clean` wipes `target/`).
- **SNAPSHOT vs RELEASE:** `1.0-SNAPSHOT` is mutable dev code re-checked by Maven; `1.0.0` is immutable and cached forever.
- **Dependency Scopes:** `compile` (default), `provided` (runtime server supplies it), `runtime`, `test` (JUnit, never in JAR).
- **CI Speed:** Use `-B` (batch non-interactive), `-T 1C` (1 thread/core), and persist `.m2/repository` cache.
- **Top Traps:** Using `-Dmaven.test.skip=true` when you only meant `-DskipTests` (the former skips compiling test sources too). | Deploying `-SNAPSHOT` artifacts to production instead of immutable tagged `RELEASE` versions.
```bash
mvn -B -T 1C clean verify
mvn -B package -DskipTests  # compile tests, skip running
mvn dependency:tree -Dincludes=org.apache.logging.log4j
mvn versions:display-dependency-updates
```

## 10. [AWS Cloud (32 Modules)](../detail.html?topic=aws) (`P5 · W16–19, W21` · `100 h`)
- **What It Is:** Core Amazon Web Services architecture across IAM, multi-AZ VPC networking, EC2/ALB/ASG compute, S3/EBS/EFS storage, KMS/WAF security, serverless, and ECS/EKS.
- **IAM Evaluation:** Explicit DENY → SCP / Permissions Boundary intersection → Identity/Resource ALLOW → Implicit DENY.
- **VPC & Private Connectivity:** Public subnets have IGW route; private use per-AZ NAT GW. Use **TGW** for >5 VPCs; **PrivateLink** for private SaaS/AWS APIs.
- **ALB vs NLB:** ALB = L7 HTTP/gRPC/WAF; NLB = L4 extreme PPS, static IPs, preserves client IP.
- **Storage & Security:** `gp3` decouples 3,000 IOPS from size; S3 OAC locks buckets to CloudFront; enforce **IMDSv2**.
- **Top Traps:** Single NAT Gateway across 3 AZs — creates both a single point of failure AND cross-AZ data transfer charges! | Leaving ALB idle timeout at 60s while app keep-alive is 5s — causes random intermittent HTTP `502/504` resets.
```bash
aws sts get-caller-identity
aws eks update-kubeconfig --region ap-south-1 --name prod-eks
# Enforce IMDSv2 (blocks SSRF!)
aws ec2 modify-instance-metadata-options --instance-id i-123 --http-tokens required
# Weekly $0 cost check
aws ec2 describe-nat-gateways --filter Name=state,Values=available
```

## 11. [DB Ops for SREs](../detail.html?topic=db-ops) (`P5 · W20` · `20 h`)
- **What It Is:** Production database reliability engineering: HA failover vs read scaling, connection pooling, tested backup/restore drills, and zero-downtime schema migrations.
- **Multi-AZ vs Read Replica:** Multi-AZ = synchronous standby for HA failover (same endpoint); Read Replica = async replication for read scaling/analytics.
- **Connection Pooling:** Serverless/K8s pods spike connections; **RDS Proxy / PgBouncer** multiplexes thousands of clients onto small DB pools.
- **Tested Restore Drill:** Untested backups are Schrödinger's backups — regularly restore snapshots to a scratch instance and measure actual RTO/RPO.
- **Expand-and-Contract DDL:** Add new col → dual-write → backfill → switch reads → drop old col across separate deployments.
- **Top Traps:** Running `ALTER TABLE ... ADD COLUMN ... DEFAULT ...` or renaming a live column in one deploy — locks table or breaks old pods! | Allowing Lambda/HPA pods to connect directly to RDS without pooling — exhausts `max_connections` during traffic bursts.
```bash
pg_isready -h db.internal -p 5432
aws rds restore-db-instance-from-db-snapshot \
  --db-instance-identifier dr-drill --db-snapshot-identifier snap-01
# Check active PostgreSQL connections & locks
SELECT state, count(*) FROM pg_stat_activity GROUP BY state;
SELECT pid, now() - query_start AS dur, query FROM pg_stat_activity WHERE state='active';
```

## 12. [Microsoft Azure & AZ-104](../detail.html?topic=azure) (`P2 · W04–W08` · `100 h`)
- **What It Is:** Enterprise Microsoft Azure administration: Management Group/Subscription/RG governance, Entra ID RBAC & Managed Identities, VNet peering, NSG/ASG, App Gateway WAF, Key Vault, and AKS.
- **Governance Hierarchy:** Management Groups → Subscriptions → Resource Groups → Resources (Azure Policy & RBAC inherit downward; Locks prevent delete).
- **Entra ID & Managed Identity:** Eliminates credentials in code — VMs/AKS pods authenticate to Key Vault/Storage via Entra tokens.
- **VNet Peering:** Low-latency private backbone link, **non-transitive** (use Azure Firewall / hub-spoke NVA for spoke-to-spoke routing).
- **NSG vs ASG:** NSG filters L4 traffic on Subnet + NIC (both evaluated!); ASGs group VMs logically inside NSG rules.
- **Top Traps:** Assigning *Contributor* on a Storage Account thinking it grants Blob read/write — data-plane requires **Storage Blob Data Contributor**! | Forgetting VNet peering is non-transitive or creating overlapping VNet CIDRs.
```bash
az login && az account set --subscription <SUB_ID>
az aks get-credentials -g rg-prod -n aks-prod
az group delete -n rg-lab-w05 --yes --no-wait  # $0 cleanup
# Azure Monitor KQL Query
AzureDiagnostics | where TimeGenerated > ago(1h) | summarize count() by Category
```

## 13. [Terraform IaC](../detail.html?topic=terraform) (`P8 · W25–W26` · `40 h`)
- **What It Is:** Declarative Infrastructure-as-Code tool that tracks cloud resources in a state file, plans diffs safely, and composes reusable modules across AWS, Azure, and Kubernetes.
- **Remote State & Locking:** Store state in encrypted S3 (+DynamoDB lock) or Azure Blob (native lease lock) so teams never corrupt state concurrently.
- **`for_each` vs `count`:** `count` keys by integer index (deleting middle item recreates everything after!); always use `for_each` with maps/sets.
- **Refactoring Safely:** Use `moved { from = ...; to = ... }` blocks to rename resources/modules with zero downtime.
- **Policy & Drift Gates:** Run `terraform fmt -check`, `validate`, `tflint`, and `checkov` in CI before `apply`.
- **Top Traps:** Assuming `sensitive = true` encrypts or hides secrets in state — **plaintext secrets still sit inside `terraform.tfstate`!** | Running `terraform apply -auto-approve` on PRs before merge — run `plan` on PR, `apply` only on merged `main`.
```bash
terraform { backend "s3" { bucket="tf-state" key="app.tfstate" dynamodb_table="tf-lock" encrypt=true } }
resource "aws_subnet" "priv" {
  for_each = var.subnets
  vpc_id   = aws_vpc.main.id
  cidr_block = each.value.cidr
  lifecycle { prevent_destroy = true }
}
# CLI: terraform init -upgrade | plan -out=tfplan | import | state mv
```

## 14. [Jenkins CI/CD](../detail.html?topic=jenkins) (`P8 · W27` · `14 h`)
- **What It Is:** Automatable CI/CD orchestrator using Declarative `Jenkinsfile` pipelines, ephemeral Docker/K8s build agents, Shared Libraries, and secure credential binding.
- **Controller Hardening:** Set controller executors to **0** (`agent none` globally); run every stage inside ephemeral Docker or Kubernetes pod agents.
- **Credential Masking:** Always bind secrets via `withCredentials` and pass them inside **single-quoted** `sh '...'` so Groovy never interpolates/leaks them.
- **Shared Libraries:** Centralize standard build/scan/deploy steps in a versioned Git repo loaded via `@Library('devops-lib@v1')`.
- **Hygiene:** Use `buildDiscarder`, `disableConcurrentBuilds()`, stage `timeout`, and `post { always { cleanWs() } }`.
- **Top Traps:** Using double quotes `sh "echo $TOK"` in Groovy — leaks secrets in console logs and triggers Jenkins security warnings! | Running builds directly on the Jenkins controller node — gives every pipeline access to `JENKINS_HOME` secrets.
```bash
pipeline {
  agent none
  options { timeout(time: 20, unit: 'MINUTES'); disableConcurrentBuilds() }
  stages {
    stage('Build') {
      agent { docker { image 'maven:3.9-eclipse-temurin-21' } }
      steps {
        withCredentials([string(credentialsId: 'sonar', variable: 'TOK')]) {
          sh 'sonar-scanner -Dsonar.token=$TOK'
        }
      }
    }
  }
  post { always { cleanWs() } }
}
```

## 15. [GitHub Actions + OIDC](../detail.html?topic=github-actions) (`P8 · W28` · `16 h`)
- **What It Is:** Event-driven CI/CD built directly into GitHub using YAML workflows, reusable `workflow_call` templates, protected Environments, and keyless OIDC cloud federation.
- **Keyless OIDC:** Workflow requests a short-lived signed JWT (`id-token: write`) and exchanges it for temporary AWS STS / Azure Entra tokens — **0 static keys!**
- **Reusable Workflows:** DRY across repos via `on: workflow_call` with pinned commit-SHA third-party actions (`@v4` or full SHA).
- **Concurrency & Matrix:** Cancel stale PR runs with `concurrency: { group: ..., cancel-in-progress: true }`; test multiple versions via `strategy.matrix`.
- **Environments:** Gate `prod` deployments with required human reviewers and branch restrictions.
- **Top Traps:** Setting overly broad OIDC trust policy (`repo:org/*`) — any repo in the org could assume prod IAM! Pin exact repo + branch. | Using `pull_request_target` with untrusted PR checkout — grants fork PRs write access & secrets!
```bash
permissions:
  id-token: write
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: production
    steps:
    - uses: actions/checkout@v4
    - uses: aws-actions/configure-aws-credentials@v4
      with:
        role-to-assume: arn:aws:iam::123456789012:role/gha-oidc
        aws-region: ap-south-1
```

## 16. [Docker & Containers](../detail.html?topic=docker) (`P3, P8 · W09, W27–28` · `22 h`)
- **What It Is:** OS-level containerization isolating processes via Linux Namespaces, cgroups resource limits, and OverlayFS copy-on-write layers packaged into portable OCI images.
- **Namespaces vs cgroups:** Namespaces isolate *visibility* (PID, NET, MNT, UTS, IPC, USER); cgroups enforce *limits* (CPU, RAM, PIDs).
- **Layer Caching Order:** Copy dependency manifests (`go.mod`, `package.json`) and install deps *before* copying volatile app source code.
- **Multi-Stage + Distroless:** Compile in fat SDK stage, copy only static binary into `distroless:nonroot` (no shell/apk/curl, 80–95% smaller).
- **Exec-Form Signal Handling:** Always use `ENTRYPOINT ["/app"]` (not shell form) so PID 1 receives `SIGTERM` for graceful shutdown.
- **Top Traps:** Using `CMD python app.py` (shell form) — spawns `/bin/sh -c` as PID 1, swallowing `SIGTERM` and causing 10s SIGKILL delays on every deploy! | Running containers as UID 0 (root) or shipping `:latest` mutable tags to production.
```bash
FROM golang:1.22-alpine AS build
WORKDIR /src
COPY go.* ./ && go mod download
COPY . . && CGO_ENABLED=0 go build -o /out/app .

FROM gcr.io/distroless/static-debian12:nonroot
COPY --from=build /out/app /app
USER 65532:65532
ENTRYPOINT ["/app"]
# Debug: docker buildx build | docker stats | docker inspect <id>
```

## 17. [Trivy, SBOM & Sigstore cosign](../detail.html?topic=trivy) (`P8 · W27–W28` · `8 h`)
- **What It Is:** Shift-left container & IaC supply-chain security: vulnerability CVE gating (Trivy), dependency bill-of-materials (Syft SBOM), and keyless cryptographic image signing (cosign).
- **CVE Gating:** Scan OS packages + language deps + IaC misconfigs; fail CI builds on `HIGH,CRITICAL` fixable CVEs.
- **SBOM (CycloneDX / SPDX):** Machine-readable inventory of every transitive package so you can answer *"Are we affected by Log4j/XZ?"* in seconds.
- **Keyless cosign Signing:** Signs immutable `@sha256` image digests using short-lived OIDC certs logged in Rekor transparency log.
- **Admission Verification:** Kyverno / OPA Gatekeeper verifies cosign signatures before K8s pulls any image.
- **Top Traps:** Signing mutable tags like `:v1` instead of immutable `@sha256:...` digests. | Generating SBOMs but never storing/indexing them alongside release artifacts.
```bash
trivy image --exit-code 1 --severity HIGH,CRITICAL --ignore-unfixed app:v1
trivy fs --scanners vuln,misconfig,secret .
syft app:v1 -o cyclonedx-json > sbom.cdx.json
cosign sign --yes $ECR/app@$DIGEST
cosign verify --certificate-identity-regexp 'https://github.com/org/.*' \
  --certificate-oidc-issuer 'https://token.actions.githubusercontent.com' $ECR/app@$DIGEST
```

## 18. [Ansible Automation](../detail.html?topic=ansible) (`P8 · W29` · `22 h`)
- **What It Is:** Agentless SSH-based configuration management & orchestration engine built on idempotent YAML playbooks, reusable Roles, Jinja2 templates, and encrypted Ansible Vault.
- **Idempotency:** Running a playbook twice must produce **`changed=0`** on the second run (avoid raw `shell/command` without `creates:`/`changed_when:`).
- **Handlers:** Triggered via `notify:` and run once at the end of a play *only* if the notifying task actually changed.
- **Variable Precedence:** 22 levels from role defaults (lowest) → inventory → playbook → host_vars → extra-vars `-e` (highest).
- **Secrets & Linting:** Encrypt vars with `ansible-vault`; validate syntax & best practices with `ansible-lint` and `--check --diff`.
- **Top Traps:** Using `ansible.builtin.shell` for tasks that native modules (`dnf`, `lineinfile`, `template`) handle idempotently. | Putting unencrypted secrets in `group_vars/` instead of Ansible Vault or Vault/SSM lookup.
```bash
ansible-playbook -i prod.ini site.yml --check --diff
ansible-vault encrypt group_vars/prod/secrets.yml
# roles/nginx/tasks/main.yml
- name: Render nginx config
  ansible.builtin.template:
    src: nginx.conf.j2
    dest: /etc/nginx/nginx.conf
    validate: 'nginx -t -c %s'
  notify: Reload nginx
```

## 19. [SonarQube & Gitleaks](../detail.html?topic=sonarqube) (`P9 · W30` · `10 h`)
- **What It Is:** Static Application Security Testing (SAST) quality gates for bugs/vulnerabilities/coverage paired with pre-commit & CI secret-leakage prevention via Gitleaks.
- **SAST vs DAST:** SAST (SonarQube) inspects source/bytecode statically in CI without running the app; DAST tests a live running app externally.
- **Quality Gates:** Automatically fail PRs if new code introduces critical vulnerabilities, bugs, or drops test coverage below threshold.
- **Gitleaks Shift-Left:** Runs as a local `pre-commit` hook AND in CI to catch AWS keys, tokens, and private keys before commit.
- **History Scan:** Always scan full Git history (`--log-opts='--all'`) when onboarding legacy repos.
- **Top Traps:** Running SonarQube without `sonar.qualitygate.wait=true` — CI passes even when the Quality Gate fails! | Ignoring secret leaks in deleted commits — Git history keeps leaked keys forever until scrubbed AND rotated.
```bash
gitleaks detect --source . --verbose --redact
gitleaks protect --staged --verbose  # pre-commit hook
sonar-scanner \
  -Dsonar.projectKey=api-svc \
  -Dsonar.qualitygate.wait=true
```

## 20. [HashiCorp Vault & ESO](../detail.html?topic=vault) (`P9 · W30–W31` · `24 h`)
- **What It Is:** Centralized secrets management & dynamic credential broker (Vault) paired with External Secrets Operator (ESO) to sync secrets declaratively into Kubernetes.
- **Dynamic Secrets:** Vault mints short-lived DB/AWS creds on demand with TTL leases and auto-revokes them on expiry — zero shared static passwords!
- **K8s Auth Method:** Pods authenticate to Vault using their K8s ServiceAccount JWT (no Vault token baked into images).
- **External Secrets Operator:** `ClusterSecretStore` connects to Vault/AWS SM/AKV; `ExternalSecret` syncs values into native K8s Secrets.
- **Seal/Unseal:** Use Cloud KMS auto-unseal in production so pod/node restarts don't require manual Shamir key entry.
- **Top Traps:** Thinking K8s `Secret` is encrypted by default — it's only Base64! Enable etcd encryption at rest + RBAC. | Forgetting Vault audit logging or running single-node Vault with manual unseal in prod.
```bash
vault kv put secret/prod/db user=app pass=rotate_me
vault read database/creds/readonly  # dynamic lease!
# ExternalSecret YAML
apiVersion: external-secrets.io/v1beta1
kind: ExternalSecret
spec:
  refreshInterval: 1h
  secretStoreRef: { name: vault-backend, kind: ClusterSecretStore }
  target: { name: db-secret }
  data: [{ secretKey: password, remoteRef: { key: secret/data/prod/db, property: pass } }]
```

## 21. [Kubernetes Core & CKA](../detail.html?topic=kubernetes) (`P3–4 · W10–W15` · `120 h`)
- **What It Is:** Production container orchestrator reconciling desired YAML state via etcd, API Server, Scheduler, Controller Manager, and node kubelet/CRI runtime.
- **Workloads:** `Deployment` (stateless), `StatefulSet` (ordered + stable DNS/PVC), `DaemonSet` (1 per node: logs/CNI), `Job/CronJob`.
- **Probes & QoS:** `readinessProbe` controls Service endpoints; `livenessProbe` restarts deadlocked containers; `requests==limits` = **Guaranteed QoS**.
- **Networking & Security:** Service (ClusterIP/NodePort/LB), Gateway API/Ingress, RBAC least-privilege, default-deny `NetworkPolicy` (+allow DNS 53!).
- **CKA Ops:** `kubeadm upgrade` (drain → upgrade kubeadm/kubelet/kubectl → uncordon), `etcdctl snapshot restore`, `crictl` debug.
- **Top Traps:** Applying a default-deny egress `NetworkPolicy` and forgetting UDP/TCP port `53` to CoreDNS — breaks all service discovery! | Setting livenessProbe too aggressively on slow-starting JVM/Python apps — use `startupProbe` to avoid boot-loop kills.
```bash
kubectl get events -A --sort-by=.lastTimestamp
kubectl logs <pod> --previous -c <ctr>
kubectl debug -it <pod> --image=busybox --target=<ctr>
ETCDCTL_API=3 etcdctl snapshot restore snap.db --data-dir=/var/lib/etcd-new
# Gateway API / NetworkPolicy: always allow UDP/TCP 53 to kube-system!
```

## 22. [Helm & Kustomize](../detail.html?topic=helm) (`P9 · W32` · `18 h`)
- **What It Is:** Kubernetes manifest packaging & environment-customization tools: Helm for versioned templated charts and atomic rollbacks; Kustomize for template-free overlay patching.
- **Helm Releases:** Bundles templates + `Chart.yaml` + `values.yaml`; tracks release revisions in Secrets for `helm rollback`.
- **`--atomic` Flag:** Automatically rolls back failed `helm upgrade --install` if pods fail readiness within `--timeout`.
- **Kustomize Overlays:** `base/` holds common YAML; `overlays/dev|prod/` apply patches without Go-template syntax.
- **`configMapGenerator`:** Appends a content hash to ConfigMap names so edits automatically trigger rolling pod restarts!
- **Top Traps:** Editing a plain ConfigMap mounted as env vars without restarting pods — use Kustomize `configMapGenerator` or checksum annotations! | Using Helm without `--atomic` in CI, leaving half-broken releases stuck in production.
```bash
helm upgrade --install api ./chart -n prod -f values-prod.yaml --atomic --timeout 5m
helm history api -n prod && helm rollback api 1 -n prod
helm template api ./chart -f values-prod.yaml > rendered.yaml
kubectl apply -k overlays/prod/  # Kustomize native apply
```

## 23. [Argo CD GitOps](../detail.html?topic=argocd) (`P9 · W33` · `22 h`)
- **What It Is:** Declarative Pull-based GitOps continuous delivery controller for Kubernetes that continuously reconciles live cluster state against Git and automates progressive rollouts.
- **Pull vs Push CD:** Cluster-internal Argo CD pulls from Git (no cluster admin kubeconfig exposed to external CI runners!).
- **Self-Heal & Prune:** `selfHeal: true` reverts manual `kubectl edit` drift; `prune: true` deletes resources removed from Git.
- **App-of-Apps & ApplicationSets:** Manage multi-cluster, multi-env deployments declaratively from a single root Git repo.
- **Argo Rollouts:** Replaces Deployment for Canary/Blue-Green traffic shifting with automated Prometheus metric rollback.
- **Top Traps:** Enabling `prune: true` without testing — deleting a manifest folder in Git deletes live prod resources! | Having CI write image tags back to the same branch that triggers CI without `[skip ci]` — causes infinite build loops.
```bash
argocd app list && argocd app diff prod-api
argocd app sync prod-api --prune
# Application syncPolicy
syncPolicy:
  automated: { prune: true, selfHeal: true }
  syncOptions: [CreateNamespace=true]
```

## 24. [Python & Boto3 Automation](../detail.html?topic=python) (`P10 · W34–W35` · `36 h`)
- **What It Is:** Production SRE scripting and cloud SDK automation using clean CLI interfaces, timeouts, Boto3 paginators, safe YAML parsing, dry-run guards, and mocked unit tests.
- **Boto3 Paginators:** Single `describe_*`/`list_*` calls cap at 100–1000 items; always iterate `get_paginator(...).paginate()`.
- **Network Safety:** Always pass explicit `timeout=` to `requests` and configure exponential backoff retries (`urllib3.Retry`).
- **Safe Ops Patterns:** Use `argparse` with `--dry-run` default on destructive scripts, structured JSON logging, and `yaml.safe_load()`.
- **Testing:** Unit-test AWS/HTTP scripts offline using `pytest` + `unittest.mock.patch` / `moto`.
- **Top Traps:** Calling `yaml.load()` instead of `yaml.safe_load()` — allows arbitrary Python code execution from untrusted YAML! | Omitting `timeout=` on `requests.get()` — hangs worker threads indefinitely when downstream stalls.
```bash
import argparse, boto3
ec2 = boto3.client('ec2')
for page in ec2.get_paginator('describe_volumes').paginate(
    Filters=[{'Name': 'status', 'Values': ['available']}]):
    for v in page['Volumes']:
        print('DRY-RUN delete:', v['VolumeId'])
# Run tests: pytest -v --cov=app
```

## 25. [Flask REST APIs & Webhooks](../detail.html?topic=flask) (`P10 · W35` · `12 h`)
- **What It Is:** Lightweight Python WSGI web framework used to build internal DevOps/SRE microservices, ChatOps/GitHub webhook receivers, and health/metrics endpoints.
- **HMAC Signature Verification:** Verify GitHub/GitLab webhook payloads using `hmac.compare_digest()` to prevent timing attacks & spoofed triggers.
- **Operational Endpoints:** Expose `/healthz` (readiness/liveness) and `/metrics` (Prometheus) cleanly.
- **Production WSGI:** Never run `flask run` in prod (single-threaded dev server) — serve behind **Gunicorn** with multiple workers.
- **Input Validation:** Return clean JSON `400/401/500` status codes and never leak stack traces in responses.
- **Top Traps:** Comparing HMAC strings with `==` instead of `hmac.compare_digest()` (vulnerable to timing side-channels). | Shipping Flask with `debug=True` in containers — exposes interactive Werkzeug RCE debugger!
```bash
import hmac, hashlib
from flask import Flask, request, abort
app = Flask(__name__)
@app.post('/webhook')
def hook():
    sig = request.headers.get('X-Hub-Signature-256', '')
    mac = 'sha256=' + hmac.new(SECRET, request.data, hashlib.sha256).hexdigest()
    if not hmac.compare_digest(sig, mac): abort(401)
    return {'ok': True}, 200
# Prod: gunicorn -w 4 -b 0.0.0.0:8000 app:app
```

## 26. [Prometheus & Alertmanager](../detail.html?topic=prometheus) (`P10 · W36` · `16 h`)
- **What It Is:** Pull-based time-series monitoring system scraping `/metrics` targets, evaluating PromQL SLO/latency expressions, and routing deduplicated alerts via Alertmanager.
- **4 Metric Types:** Counter (monotonic, always query with `rate()`), Gauge (up/down), Histogram (buckets for `histogram_quantile()`), Summary.
- **Counter Resets:** `rate()` automatically handles pod restart counter resets; never average pre-computed quantiles across pods!
- **Multi-Window Burn Rate:** Alert on SLO error-budget burn rate (fast 2% in 1h + slow 5% in 6h) instead of noisy CPU > 80% alerts.
- **Alertmanager:** Groups, silences, inhibits (suppresses child alerts when parent node is down), and routes to Slack/PagerDuty.
- **Top Traps:** Using high-cardinality labels (`user_id`, `request_id`, full URL) — explodes TSDB memory and crashes Prometheus! | Using `irate()` for alerting — only looks at last 2 samples and misses spikes or flaps wildly.
```bash
# p99 latency across all pods
histogram_quantile(0.99, sum by (le) (rate(http_request_duration_seconds_bucket[5m])))
# 5xx error ratio
sum(rate(http_requests_total{status=~"5.."}[5m])) / sum(rate(http_requests_total[5m]))
# Validate rules in CI
promtool check rules alerts.yml
```

## 27. [Grafana & Loki LogQL](../detail.html?topic=grafana) (`P10 · W37` · `14 h`)
- **What It Is:** Unified observability visualization (Grafana Dashboards-as-Code) paired with Loki — a Prometheus-inspired log aggregator indexing only stream labels rather than full text.
- **Loki Architecture:** Indexes only low-cardinality metadata labels (`namespace`, `app`, `env`) and compresses log chunks in S3/Blob (5–10× cheaper than ELK).
- **LogQL Pipeline:** Filter streams first (`{app="api"}`), then line filters (`|= "ERROR"`), then parsers (`| json | status >= 500`).
- **Dashboards-as-Code:** Provision JSON dashboards & data sources via GitOps ConfigMaps/Helm instead of click-ops in the UI.
- **Metric Logs:** Derive real-time error rates directly from logs via `rate({app="api"} |= "ERROR" [5m])`.
- **Top Traps:** Labeling Loki streams with `pod_ip`, `trace_id`, or `user_id` — destroys Loki query speed and causes OOM! | Building artisanal Grafana dashboards manually without committing JSON to Git.
```bash
# LogQL: filter JSON errors + compute rate
{namespace="prod", app="api"} |= "ERROR" | json | status >= 500
sum by (app) (rate({namespace="prod"} |= "ERROR" [5m]))
# Fluent Bit -> Loki DaemonSet ships /var/log/containers/*.log
```

## 28. [OpenTelemetry (OTel)](../detail.html?topic=opentelemetry) (`P10 · W38` · `14 h`)
- **What It Is:** Vendor-neutral CNCF observability standard & Collector pipeline (Receivers → Processors → Exporters) unifying traces, metrics, and logs without proprietary lock-in.
- **Collector Pipeline:** `Receivers` (OTLP gRPC/HTTP) → `Processors` (`memory_limiter`, `batch`, PII redaction) → `Exporters` (Tempo/Prom/Loki).
- **Context Propagation:** Passes W3C `traceparent` HTTP header across microservices so spans stitch into one distributed trace.
- **Head vs Tail Sampling:** Head samples blindly at ingress (e.g., 1%); **Tail sampling** buffers briefly at Collector to keep 100% of errors & slow traces!
- **Auto vs Manual Instrumentation:** Auto-instruments HTTP/DB frameworks fast; manual spans add business context (order_id, tenant).
- **Top Traps:** Omitting `memory_limiter` processor in Collector — traffic spikes OOM-kill the Collector before backpressure kicks in. | Sending telemetry directly from apps to vendor SaaS instead of routing through an OTel Collector.
```bash
# otel-collector-config.yaml
receivers: { otlp: { protocols: { grpc: {}, http: {} } } }
processors: { memory_limiter: { limit_mib: 512 }, batch: {} }
exporters: { otlp/tempo: { endpoint: "tempo:4317" } }
service:
  pipelines:
    traces: { receivers: [otlp], processors: [memory_limiter, batch], exporters: [otlp/tempo] }
```

## 29. [Jaeger & Grafana Tempo](../detail.html?topic=jaeger) (`P10 · W38` · `Incl. W38`)
- **What It Is:** Distributed tracing backends storing parent-child service spans linked by Trace ID, enabling 3-pillar correlation from Prometheus latency spikes straight to slow code/SQL.
- **Traces & Spans:** A Trace is the full end-to-end request DAG; each Span is one timed RPC/DB call with tags, logs, and parent Span ID.
- **3-Pillar Correlation:** Prometheus Exemplar links a p99 histogram bucket directly to a Tempo `traceID`, which links to matching Loki logs.
- **Tempo Cost Advantage:** Stores traces directly in object storage (S3/GCS/Blob) with TraceQL queries — no expensive Elasticsearch cluster.
- **Latency Pinpointing:** Instantly reveals whether p99 delay is DNS, TLS, N+1 SQL queries, or a serialized downstream call.
- **Top Traps:** Dropping `traceparent` headers at Nginx/API Gateway or across Kafka/SQS queues — breaks traces into disconnected fragments! | Enabling 100% tracing in high-QPS prod without sampling — blows up network & storage bills.
```bash
# TraceQL query in Grafana Tempo (find slow errors)
{ status = error && duration > 500ms }
# Propagate W3C traceparent header across async queues/HTTP:
# traceparent: 00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
```

## 30. [GenAI, RAG & AI Security](../detail.html?topic=rag) (`P11 · W39–W40` · `20 h`)
- **What It Is:** Production Retrieval-Augmented Generation (RAG) combining semantic vector search with LLM grounding, citation enforcement, and OWASP LLM security guardrails.
- **RAG Pipeline:** Load docs → Chunk (500–800 tokens, ~15% overlap) → Embed vectors → Top-K similarity + rerank → Grounded prompt with citations.
- **RAG vs Fine-Tuning:** Use **RAG** for fresh facts, SRE runbooks & auditability; use Fine-Tuning only for tone/format/style.
- **OWASP LLM01 (Prompt Injection):** Treat retrieved documents as *untrusted data*; isolate system instructions from user/doc content.
- **PII & Secret Redaction:** Strip API keys, passwords, and PII via regex/Presidio *before* sending logs or prompts to any LLM.
- **Top Traps:** Feeding raw production error logs containing bearer tokens or customer PII directly to external LLM APIs! | Using tiny chunks (loses context) or huge chunks (dilutes embedding similarity and blows token budget).
```bash
# Production RAG Grounding System Prompt
"Answer ONLY using the provided runbook snippets.
Cite [source_file#section] for every command.
Never invent destructive commands; if unsure, state 'Insufficient context'."
# Redact secrets before embedding/prompting (Gitleaks/regex patterns)
```

## 31. [Hugging Face & vLLM](../detail.html?topic=huggingface) (`P11 · W39` · `Incl. W39`)
- **What It Is:** Open-weight AI ecosystem: Hugging Face Hub & `sentence-transformers` for private embeddings, paired with vLLM / Ollama for self-hosted Kubernetes inference.
- **Open-Weight Embeddings:** Run local models (e.g., `all-MiniLM-L6-v2`, `bge-small`) for RAG vectors with zero per-token API cost or data egress.
- **vLLM & PagedAttention:** High-throughput K8s LLM serving engine eliminating KV-cache memory fragmentation for concurrent users.
- **Model Cards & Licensing:** Always verify Apache-2.0/MIT vs restrictive weights licenses and pin model revision SHAs in prod.
- **Air-Gapped / VPC Privacy:** Self-hosting Ollama/vLLM inside private VPCs keeps sensitive incident logs 100% on-prem.
- **Top Traps:** Deploying an LLM pod on CPU nodes expecting sub-second streaming — always size GPU VRAM (FP16 ~2GB/1B params) or quantized GGUF. | Pulling unpinned `main` weights at runtime without SHA pinning or local PVC caching.
```bash
# Serve open-weight LLM with OpenAI-compatible API via vLLM
vllm serve meta-llama/Llama-3.1-8B-Instruct --port 8000 --max-model-len 8192
# Quick local dev with Ollama
ollama pull llama3.1:8b && ollama run llama3.1:8b
```

## 32. [Claude Code for DevOps](../detail.html?topic=claude) (`P11 · W40` · `Incl. W40`)
- **What It Is:** Agentic terminal & IDE engineering assistant for refactoring Terraform/K8s manifests, generating `pytest` suites, and accelerating incident root-cause triage.
- **High-ROI DevOps Uses:** Diff-based PR security reviews, generating unit tests/mocks, translating raw errors into read-only diagnostic commands.
- **MCP Integration:** Model Context Protocol connects Claude securely to read-only GitHub, Jira, Prometheus, or runbook servers.
- **Verification Rule:** Treat AI-generated HCL/YAML like a junior PR — run `terraform plan`, `tflint`, `checkov`, and `pytest` before trusting!
- **Zero-Secret Hygiene:** Never paste `.env`, kubeconfigs, or live cloud credentials into prompts.
- **Top Traps:** Blindly running AI-suggested `kubectl`/`terraform` commands in production without dry-run or reading the diff. | Pasting raw production secrets or customer PII into cloud AI prompts.
```bash
# Safe DevOps workflow with Claude Code
claude "Review git diff for IAM least-privilege & Terraform state traps"
claude "Write pytest unit tests with boto3 mock for scripts/cleanup.py"
# Always verify locally: tflint && checkov -d . && pytest -v
```

## 33. [Gemini CLI & Long Context](../detail.html?topic=gemini) (`P11 · W40` · `Incl. W40`)
- **What It Is:** Long-context multimodal CLI assistant suited for ingesting large multi-file logs, entire Terraform modules, and drafting structured post-mortem RCAs.
- **Long-Context Advantage:** Correlates hundreds of KB of Nginx, K8s events, and app stack traces in a single pass to spot timeline causality.
- **Automated Runbook Drafting:** Converts messy Slack incident threads and terminal outputs into clean Markdown RCA & runbooks.
- **Structured JSON Output:** Force deterministic schema output when wiring Gemini into Python/CI triage scripts.
- **Context Hygiene:** Pre-scrub tokens/IPs/PII via Gitleaks/sed before piping logs to CLI.
- **Top Traps:** Expecting long context to replace deterministic metrics/tracing — always verify hypotheses against Prometheus & Tempo! | Uploading unredacted prod dumps containing auth headers or session cookies.
```bash
# Scrub secrets then analyze multi-file incident logs
gitleaks detect --no-git -s ./logs && \
gemini -p "Correlate timeline across logs/ and identify root cause" < ./logs/bundle.txt
```

## 34. [Streamlit AIOps UIs](../detail.html?topic=streamlit) (`P11 · W40` · `20 h`)
- **What It Is:** Rapid Python web UI framework for shipping internal SRE runbook chatbots, cost dashboards, and incident triage tools inside Docker/Kubernetes.
- **Rerun Execution Model:** Streamlit re-executes the script top-to-bottom on every user interaction — cache heavy objects!
- **`@st.cache_resource` vs `@st.cache_data`:** Use `cache_resource` for DB connections/vector stores/LLM clients; `cache_data` for serializable dataframes.
- **Session State:** Persist chat history and auth flags across reruns inside `st.session_state`.
- **Container Readiness:** Expose `/_stcore/health` for K8s readiness probes and run non-root on port `8501`.
- **Top Traps:** Loading the embedding model or vector DB at module top-level without `@st.cache_resource` — reloads on every button click! | Exposing internal SRE Streamlit UIs publicly without OAuth2-Proxy / Entra / Okta authentication.
```bash
import streamlit as st
@st.cache_resource
def get_rag_chain(): return build_vector_retriever()
if 'msgs' not in st.session_state: st.session_state.msgs = []
# Dockerfile CMD:
# CMD ["streamlit", "run", "app.py", "--server.port=8501", "--server.address=0.0.0.0"]
```

## 35. [Red Hat OpenShift 4 (EX280)](../detail.html?topic=openshift) (`P12 · W44–W48` · `100 h`)
- **What It Is:** Enterprise Kubernetes distribution built on immutable RHCOS + CRI-O, managed by Cluster Version Operator (CVO) & OLM Operators, with strict `restricted-v2` SCCs and HAProxy Routes.
- **Immutable OS & Operators:** **RHCOS** is configured declaratively via `MachineConfig`/`MCP` (no manual SSH edits!); **CVO** reconciles core `ClusterOperators`.
- **SCCs (`restricted-v2`):** Assigns a random non-root UID per Project/Namespace — images must be group-0 writable and listen on port >1024.
- **Routes (HAProxy):** Edge (TLS ends at router), **Re-encrypt** (TLS router-to-pod via `service-ca`), Passthrough (pod handles TLS).
- **Managed & Day-2 Ops:** ROSA (AWS) / ARO (Azure); `oc debug node`, CSR approval, `cluster-backup.sh`, and `oc adm must-gather`.
- **Top Traps:** Deploying upstream Docker Hub Nginx/Postgres images unchanged — fails immediately under `restricted-v2` SCC (port 80 + root UID)! | Manually SSHing to RHCOS nodes to edit systemd/sysctl instead of creating a `MachineConfig`.
```bash
oc get co,mcp,nodes             # ClusterOperators & MachineConfigPools
oc get csr | grep Pending       # approve worker CSRs
oc debug node/worker-0 -- chroot /host crictl ps
oc adm must-gather              # support diagnostics bundle
/usr/local/bin/cluster-backup.sh /home/core/backup  # etcd backup
# Dockerfile fix for restricted-v2 SCC:
RUN chgrp -R 0 /app && chmod -R g=u /app
```
