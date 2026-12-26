# 🧠 Most-Asked 5-YOE Interview Questions + Memory Hooks (All 35 Topics)

> **Built for Instant Recall Under Pressure:** Every question pairs a crisp **20-second senior answer** with a sticky **Memory Hook (Mnemonic)** so you never blank out in live interviews.

---

## 1. Foundations, Hardware, Networking & Linux (Skills 01–05)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **How many usable IPs in a /28 AWS or Azure subnet?** | 11 usable IPs (16 total minus 5 reserved). | **`First 4 + Last 1 = 5 Gone (.0,.1,.2,.3 + .255)`** |
| **df -h shows 100% full, du -sh shows 35%. Why & fix?** | Deleted file still held open by a running PID; run lsof +L1 and reload/restart PID. | **`Ghost File = lsof +L1 (Link count < 1)`** |
| **df -h shows 40% used, yet writes fail 'No space left'?** | Inode exhaustion (100% df -i) from millions of tiny files. | **`No Inodes = No Files (check df -i)`** |
| **HTTP 502 vs 503 vs 504 on ALB / Nginx?** | 502 = invalid/crashed upstream; 503 = no healthy backends; 504 = upstream timeout. | **`2=Bad, 3=Saturated/None, 4=Timeout!`** |
| **Nginx upstream keepalive trap?** | With proxy_http_version 1.1, you MUST clear Connection "" header or TCP closes every req. | **`1.1 + Empty Connection = Keepalive`** |
| **Bash set -e trap?** | set -e alone ignores failed pipe commands (false | true == 0); always add pipefail + -u. | **`Always -euo pipefail + trap EXIT`** |
| **RAID 10 vs RAID 5/6 for production DBs?** | RAID 10 mirrors+stripes (50% cap, 2x write) avoiding RAID 5/6 4x–6x parity penalty. | **`10 for Speed/DBs; 5/6 for Capacity`** |
| **SIGTERM (15) vs SIGKILL (9)?** | SIGTERM lets app flush & close cleanly; SIGKILL kills immediately at kernel level. | **`15 Politely Asks; 9 Pulls the Plug`** |

## 2. Git, GitHub, GitLab & Maven (Skills 06–09)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **Git Merge vs Rebase?** | Merge preserves branch history; Rebase replays linear commits (local feature branches ONLY). | **`Rebase Local; Merge Shared Main`** |
| **Git Reset vs Revert?** | Reset rewrites local history; Revert adds a safe undo commit on shared branches. | **`Reset Rewrites; Revert Records`** |
| **How to recover a force-reset or deleted branch?** | Run git reflog to find the old commit SHA and git reset/checkout to it. | **`Reflog Remembers 90 Days`** |
| **GitLab CI: Cache vs Artifacts?** | Cache speeds up deps across pipelines (best-effort); Artifacts pass outputs between stages. | **`Cache = Speed; Artifacts = Handoff`** |
| **Maven: -DskipTests vs -Dmaven.test.skip=true?** | -DskipTests compiles tests & skips running; test.skip=true skips compiling too. | **`skipTests Compiles; test.skip Skips All`** |

## 3. AWS, DB Ops & Microsoft Azure (Skills 10–12)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **AWS IAM Policy Evaluation Order?** | Explicit DENY -> SCP / Boundary intersection -> Identity/Resource ALLOW -> Implicit DENY. | **`D-S-A-D (Deny, SCP, Allow, Deny)`** |
| **Why enforce IMDSv2 on EC2?** | Requires PUT session token + TTL, blocking SSRF attacks from stealing IAM creds via GET. | **`v2 = PUT Token Blocks SSRF`** |
| **VPC Peering vs Transit Gateway?** | Peering is non-transitive N*(N-1)/2 mesh; TGW is hub-and-spoke transitive for 5+ VPCs. | **`Peering = Pair; TGW = Hub`** |
| **Preventing AWS Cross-Account Confused Deputy?** | Require sts:ExternalId or aws:SourceAccount condition in the IAM AssumeRole trust policy. | **`ExternalId Stops Confused Deputy`** |
| **RDS Multi-AZ vs Read Replica & RDS Proxy?** | Multi-AZ = sync HA failover; Replica = async read scale; Proxy pools connections. | **`Multi-AZ = HA; Replica = Scale; Proxy = Pool`** |
| **Zero-downtime DB column rename?** | Add new col -> dual-write -> backfill -> switch reads -> drop old col across releases. | **`Expand -> Dual -> Backfill -> Contract`** |
| **Azure RBAC Contributor vs Blob Data Contributor?** | Contributor manages control plane only; reading/writing blobs needs Blob Data Contributor. | **`Control Plane != Data Plane`** |
| **Azure VNet Peering transitivity?** | Non-transitive; spoke-to-spoke needs Hub NVA / Azure Firewall + UDRs. | **`Peering Never Hops Twice`** |

## 4. Terraform, Jenkins, GHA OIDC, Docker, Security & Ansible (Skills 13–20)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **Terraform count vs for_each?** | count uses list index (deleting middle item shifts & recreates all); for_each uses map keys. | **`Count Collapses; For_each = Fixed Keys`** |
| **Terraform sensitive = true trap?** | Hides value in CLI stdout ONLY; plaintext secret is STILL stored in terraform.tfstate! | **`Hides Stdout, Still Saves in State!`** |
| **Refactor Terraform names with zero downtime?** | Use HCL moved { from = ...; to = ... } blocks instead of destroy/recreate. | **`moved {} = Rename Without Destroy`** |
| **Jenkins controller security best practice?** | Set controller executors = 0; run builds on ephemeral Docker/K8s agents + single-quote sh. | **`0 Ctrl Execs + Single-Quote Creds`** |
| **Why GitHub Actions OIDC over static keys?** | Trades short-lived signed JWT (id-token: write) for temp STS/Entra tokens — 0 stored keys. | **`OIDC = Temp JWT, Zero Static Keys`** |
| **Docker shell-form vs exec-form CMD?** | Shell form runs /bin/sh as PID 1 and swallows SIGTERM; exec form ["/app"] catches it. | **`Brackets ["app"] Catch SIGTERM`** |
| **Trivy + SBOM + cosign in CI?** | Trivy blocks CVEs; Syft builds CycloneDX SBOM; cosign signs immutable @sha256 digests. | **`Scan -> Inventory (SBOM) -> Sign @sha256`** |
| **Ansible Idempotency & Handlers?** | Running twice yields changed=0; handlers run once at end ONLY when notified of change. | **`Twice = changed=0; Handler = On Change`** |
| **Vault Dynamic Secrets + ESO?** | Vault mints short-lived TTL creds; ESO syncs them declaratively into K8s Secrets. | **`Vault Mints Leases; ESO Syncs K8s`** |

## 5. Kubernetes, CKA, Helm & Argo CD GitOps (Skills 21–23)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **Why 3 or 5 etcd nodes, never 2 or 4?** | Quorum = floor(N/2)+1: 2 has 0 fault tolerance; 4 tolerates only 1 (same as 3). | **`Odd for Outages (3 -> 1, 5 -> 2)`** |
| **K8s Node Memory Eviction QoS Order?** | Evicts BestEffort (no req/lim) -> Burstable (req < lim) -> Guaranteed (req == lim) last. | **`Broke -> Burst -> Golden`** |
| **Default-Deny NetworkPolicy breaks DNS!** | Blocking all egress blocks UDP/TCP port 53 to CoreDNS; explicitly allow 53 to kube-system. | **`Default-Deny Drops DNS 53!`** |
| **CrashLoopBackOff vs OOMKilled (Exit 137)?** | Exit 137 = cgroup RAM limit exceeded; inspect with kubectl logs --previous & describe. | **`137 = 128 + 9 (SIGKILL OOM!)`** |
| **PDB (PodDisruptionBudget) scope?** | Protects voluntary evictions (kubectl drain/upgrades), NOT involuntary OOM/node crashes. | **`PDB = Voluntary Drains Only`** |
| **Helm --atomic vs Kustomize configMapGenerator?** | --atomic auto-rolls back failed upgrades; configMapGenerator hashes ConfigMaps to roll pods. | **`Atomic = Auto-Rollback; Hash = Auto-Roll`** |
| **Argo CD Pull GitOps security advantage?** | Cluster-internal Argo pulls from Git so external CI never holds cluster-admin kubeconfig. | **`Pull CD = No Admin Keys in CI`** |

## 6. Python, Flask, 3-Pillar Observability & GenAI (Skills 24–34)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **Boto3 describe_*/list_* hidden bug?** | Single calls truncate at 100–1,000 items; always use get_paginator(...).paginate(). | **`No Paginator = Missed Resources`** |
| **Flask webhook signature verification?** | Compare HMAC-SHA256 digests with hmac.compare_digest() (constant-time) behind Gunicorn. | **`compare_digest Stops Timing Attacks`** |
| **Prometheus rate() vs irate()?** | rate() averages over window & handles counter resets; irate() uses last 2 pts (no alerts!). | **`rate() = Reliable; irate() = Instant Only`** |
| **RED vs USE Observability Methods?** | RED = Rate/Errors/Duration (APIs); USE = Utilization/Saturation/Errors (Infra/Nodes). | **`RED = Requests; USE = Underlying Infra`** |
| **Loki / Prometheus Cardinality Bomb?** | Never put unbounded IDs (user_id, trace_id, full URL) into labels — OOMs TSDB/Loki! | **`Labels = Bounded; Logs/Traces = IDs`** |
| **Head vs Tail Tracing Sampling?** | Head samples blindly at 1%; Tail buffers briefly at OTel Collector to keep 100% of errors/slow. | **`Head = Blind %; Tail = Keep All Errors`** |
| **RAG vs Fine-Tuning for SRE Runbooks?** | RAG retrieves fresh docs with citations cheaply; Fine-tuning only teaches style/format. | **`RAG = Fresh Facts; Fine-Tune = Style`** |
| **OWASP LLM01 Prompt Injection & PII?** | Treat retrieved RAG docs as untrusted data & redact API keys/PII before any LLM call. | **`Redact First + Untrusted Docs`** |
| **Streamlit slow on every button click?** | Streamlit reruns top-to-bottom on interaction — wrap DB/LLM in @st.cache_resource. | **`@st.cache_resource for Heavy Objects`** |

## 7. Red Hat OpenShift 4 (Skill 35)
| Most-Asked Question | Crisp 20-Sec Senior Answer | 🧠 Memory Hook |
|---|---|---|
| **Why upstream Docker Hub images fail on OCP 4?** | restricted-v2 SCC enforces random non-root UID + group 0 + port >1024. | **`Random UID + Group 0 + Port >1024`** |
| **3 OpenShift Route TLS modes?** | Edge (ends at HAProxy), Passthrough (end-to-end to Pod), Re-encrypt (HAProxy -> Pod TLS). | **`Edge=Stop, Pass=Through, Re=Double TLS`** |
| **How to configure RHCOS nodes safely?** | Never SSH to edit /etc; apply declarative MachineConfig via MachineConfigPool (MCP). | **`Immutable RHCOS = MachineConfig Only`** |
| **Day-2 OpenShift triage & backup?** | oc get co,mcp; approve pending CSRs; oc debug node -- chroot /host; oc adm must-gather. | **`co -> mcp -> csr -> debug -> must-gather`** |
