# SonarQube (SAST, Code Quality Gates & DevSecOps) — Deep SRE Field Manual

> **Week:** `W30` · **Domain:** DevSecOps / Static Application Security Testing (SAST), Code Quality & PR Gates

## 1. Plain-English Definition
**SonarQube** is a continuous **Static Application Security Testing (SAST)** and code-quality server that parses your source code into an Abstract Syntax Tree (**AST**), runs language-specific taint and pattern rules, ingests test coverage reports (JaCoCo, LCOV, Cobertura), and returns a pass/fail **Quality Gate** verdict to CI/CD. Unlike dynamic scanners, it finds bugs, security vulnerabilities (SQL injection, hardcoded secrets, SSRF), code smells, and duplication *before* the application ever compiles into a container.

## 2. Real-World Analogy
Think of SonarQube as a **building inspector enforcing the "Clean as You Code" rule**: if you remodel the kitchen in a 1995 building, the inspector strictly checks that your *new* wiring and plumbing meet 2026 fire code without forcing you to tear down every old bedroom wall on day one.

## 3. Visual Architecture
![SonarQube SAST Architecture & Quality Gate](images/sonarqube-quality-gate.png)

## 4. Deep Internals & Exact Numbers
SonarQube runs **3 cooperating JVM processes** backed by an external PostgreSQL database:

| Component | Default Port | Role & Scaling Rule |
|-----------|-------------|---------------------|
| **Web Server** | `9000` (HTTP) | UI, REST API, receives scanner reports, serves badges & webhooks |
| **Compute Engine (CE)** | Internal | Asynchronous queue processing uploaded AST reports (`sonar.ce.workerCount`) |
| **Elasticsearch** | `9001` (loopback) | Fast issue search, faceted filtering, project dashboards |
| **PostgreSQL** | `5432` | Production metadata/issues DB (**never** use embedded H2 in prod!) |

**SAST vs SCA vs DAST vs Secrets Scanning:**

| Category | Scans What? | Leading Tools | Stage in Pipeline |
|----------|-------------|---------------|-------------------|
| **SAST** | Own source code AST & taint flow | SonarQube, Semgrep, CodeQL | PR / pre-merge |
| **SCA** | 3rd-party packages, OS CVEs, SBOM | Trivy, Snyk, Grype | Build / image push |
| **Secrets** | Hardcoded keys, tokens, PEMs | Gitleaks, TruffleHog | Pre-commit + CI |
| **DAST** | Running HTTP app endpoints | OWASP ZAP, Burp Suite | Staging post-deploy |

**Mandatory Linux Kernel Limits (Elasticsearch Prerequisite):**
- `vm.max_map_count >= 524288`
- `fs.file-max >= 131072`
- `ulimit -n >= 131072` and `ulimit -u >= 8192`
- Minimum prod container sizing: **4 vCPU, 8 GB RAM** (`-Xmx2g` Web, `-Xmx2g` CE, `-Xmx2g` ES + OS page cache).

**Edition Matrix (Know for Interviews!):**
- **Community Edition (Free):** 1 branch only (`main`), no PR decoration, no branch analysis, no taint analysis for SQLi/XSS.
- **Developer Edition ($):** Branch analysis, GitHub/GitLab PR decoration, SQLi/XSS/SSRF taint analysis, C/C++.
- **Enterprise Edition ($$$):** Portfolio management, executive PDF reports, parallel CE workers, staging/prod governance.

## 5. Worked Math & Sizing Scenarios
1. **Compute Engine Queue Lag:** 120 microservices push PRs during the 4 PM release rush; each report takes `9s` to process.
   - Single CE worker throughput: `60 / 9 = 6.6 reports/min` → queue backlog `120 / 6.6 ≈ 18 min` (CI timeouts!).
   - With `sonar.ce.workerCount=4` (Enterprise): `4 × 6.6 ≈ 26.7 reports/min` → clears 120 PRs in **`~4.5 min`** (no pipeline stall).
2. **PostgreSQL & Disk Retention Sizing:** 100 active repos × `12 MB` avg snapshots/month × `12 months` = **`14.4 GB/yr`** DB + ~`10 GB` ES indices → provision **`100 GB gp3`** (`3,000 IOPS`) with `pg_dump`/RDS automated backups.
3. **Quality Gate Coverage Math:** A PR adds `250` new executable lines. The "Clean as You Code" gate requires **≥ 80% new-code coverage**. Minimum covered lines required = `250 × 0.80 = 200 lines` (if only `190` are covered = `76%`, Quality Gate **FAILS** and blocks merge even if legacy repo coverage is `92%`!).

## 6. Runnable Config, Pipeline & Kernel Verification
**Host kernel tuning (run on Linux/WSL node before Docker/K8s deploy):**
```bash
sudo sysctl -w vm.max_map_count=524288
sudo sysctl -w fs.file-max=131072
printf 'vm.max_map_count=524288\nfs.file-max=131072\n' | sudo tee /etc/sysctl.d/99-sonarqube.conf
sudo sysctl --system
```

**`sonar-project.properties` (placed in repo root):**
```properties
sonar.projectKey=payments-api
sonar.projectName=Payments API
sonar.sources=src
sonar.tests=tests
sonar.exclusions=**/node_modules/**,**/dist/**,**/*.pb.go
sonar.javascript.lcov.reportPaths=coverage/lcov.info
sonar.qualitygate.wait=true
sonar.qualitygate.timeout=300
```

**GitHub Actions PR Gate (using OIDC/secret token, never hardcoded password):**
```yaml
- name: SonarQube Scan & Quality Gate
  uses: SonarSource/sonarqube-scan-action@v5
  env:
    SONAR_TOKEN: ${{ secrets.SONAR_TOKEN }}
    SONAR_HOST_URL: https://sonar.internal.example.com
  with:
    args: >
      -Dsonar.qualitygate.wait=true
      -Dsonar.pullrequest.key=${{ github.event.pull_request.number }}
      -Dsonar.pullrequest.branch=${{ github.head_ref }}
      -Dsonar.pullrequest.base=${{ github.base_ref }}
```
*Watch flags:* `-Dsonar.qualitygate.wait=true` forces the CI job to **poll until CE finishes** and exit non-zero on `ERROR` (without it, `sonar-scanner` exits `0` immediately after *uploading* the report!). Expected output: `QUALITY GATE STATUS: PASSED`.

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Deploy via Helm on EKS + **RDS PostgreSQL** (Multi-AZ) + ALB Ingress (ACM TLS) + EBS `gp3` PVC for Elasticsearch. Alternative managed: AWS CodeGuru Reviewer (limited languages).
- **Azure:** Deploy on AKS + **Azure Database for PostgreSQL Flexible Server** + App Gateway / Front Door TLS + Key Vault CSI for DB password.
- **OpenShift / K8s:** Watch `SecurityContextConstraints` — official SonarQube chart runs UID `1000` (must patch/use OpenShift-compatible init container or non-root `anyuid` only if required).

## 8. Security, HA & Cost Notes
- **Authentication:** Rotate default `admin/admin` immediately; integrate **SAML/OIDC** (Entra ID / Okta) with RBAC groups; generate **project-scoped tokens** (`sqp_...`) instead of global admin tokens (`squ_...`).
- **HA & Backup:** SonarQube Community/Developer is **single active server** (Data Center Edition adds active-active cluster). Back up **PostgreSQL** (`RDS snapshots`), NOT Elasticsearch indices (ES rebuilds automatically from Postgres if deleted!).
- **FinOps:** Never pay Developer seats for archived/generated repos — exclude `vendor/`, `generated/`, and archive inactive projects; SonarQube bills by **Lines of Code (LOC)**.

## 9. Two Real-World Production Incident Playbooks
### Incident 1: SonarQube Pod Stuck in `CrashLoopBackOff` After Node Upgrade
- **Symptom:** Pod restarts every 30s; logs show `max virtual memory areas vm.max_map_count [65530] is too low, increase to at least [262144]`.
- **Triage:** `kubectl logs deploy/sonarqube -c sonarqube | grep -i map_count` and check node `sysctl vm.max_map_count`.
- **Root Cause:** Auto-scaled EKS/AKS worker node booted from a fresh AMI without `99-sonarqube.conf`.
- **Fix:** Apply a privileged `DaemonSet`/initContainer or userdata/launch template setting `vm.max_map_count=524288` (`sysctl -w`), then restart the pod.
- **Prevention:** Bake `vm.max_map_count=524288` into Golden AMI / Packer / AKS custom node config + add `PodInitializing` alert.

### Incident 2: Broken PR Merged Despite Red Quality Gate!
- **Symptom:** SonarQube UI shows **Failed (Coverage 42%)**, yet GitHub Actions check was green and PR merged to `main`.
- **Triage:** Check CI job logs — `ANALYSIS SUCCESSFUL, you can find the results at ...` finished in `4s` with no `QUALITY GATE STATUS` line.
- **Root Cause:** Pipeline lacked `-Dsonar.qualitygate.wait=true` (and no webhook/`waitForQualityGate()` step in Jenkins), plus branch protection didn't require the check.
- **Fix:** Add `-Dsonar.qualitygate.wait=true` (or Jenkins `timeout(time: 5, unit: 'MINUTES') { waitForQualityGate abortPipeline: true }`) and mark the job **Required** in GitHub Branch Protection.
- **Prevention:** Test quality gate enforcement quarterly with a deliberate canary PR containing a known vulnerability hotspot.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why did CI pass green even though SonarQube's Quality Gate failed?**
   Because `sonar-scanner` only *uploads* the AST analysis payload to the server's asynchronous Compute Engine and immediately exits `0`. You must either pass `-Dsonar.qualitygate.wait=true` (with `-Dsonar.qualitygate.timeout=300`) so the scanner polls for completion, or configure a server webhook paired with Jenkins `waitForQualityGate(abortPipeline: true)`. Finally, mark that CI job as a required status check in branch protection so failed gates physically block merging.
2. **Explain "Clean as You Code" and why teams prefer it over enforcing 80% total repo coverage.**
   Legacy codebases often carry thousands of old issues and 35% coverage; gating PRs on *overall* metrics freezes shipping and makes developers ignore alerts. "Clean as You Code" restricts the Quality Gate to **New Code** (changes since the last release or PR base branch), requiring ≥ 80% coverage, ≤ 3% duplication, and `A` ratings on new commits. Every sprint organically improves overall health without halting feature delivery.
3. **Why is embedded H2 forbidden in production SonarQube?**
   H2 is an in-process single-file database meant strictly for quick demos: it cannot be upgraded cleanly across SonarQube versions, has weak concurrency under parallel CI uploads, corrupts easily on unclean container stops, and blocks external backup/HA tooling. Production always requires **PostgreSQL** (RDS / Flexible Server) with automated snapshots, point-in-time recovery, and connection monitoring.
4. **SonarQube vs Trivy — aren't they duplicate security scanners?**
   No, they inspect completely different risk surfaces. SonarQube performs **SAST** on your *own* source code (logic bugs, SQLi/XSS taint paths, cognitive complexity, code coverage), whereas Trivy performs **SCA, container OS CVE, IaC misconfiguration, and secret scanning** on *dependencies, Docker images, and Terraform/K8s manifests*. Mature DevSecOps pipelines run **both** in parallel plus Gitleaks for pre-commit secret prevention.
5. **How do you handle a false positive in SonarQube safely?**
   Never disable the rule globally or commit blank `// NOSONAR` comments with no audit trail. Mark the specific issue as **False Positive** or **Won't Fix** in the SonarQube UI with a written justification (ticket ID, compensating control, and reviewer approval), restrict that permission to **Tech Leads / AppSec**, and review waived hotspots periodically.
6. **If Elasticsearch data is corrupted on SonarQube, do you lose all historical data?**
   No — **PostgreSQL** is the sole source of truth for projects, issues, rules, and scan history. Elasticsearch is strictly a rebuildable search index. Stop SonarQube, delete the `data/es8` directory, and start SonarQube again; it automatically re-indexes everything from PostgreSQL (expect several minutes of startup latency).
