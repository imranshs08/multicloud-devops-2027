# 🎤 09 — Interview Prep Bank (Mocks: W24, W31, W41–W43 & W48)

## Target Technical Domains
1. **Linux & Networking:** Boot process, inodes, zombies, `lsof +L1`, `systemd`, CIDR subnetting, DNS, TCP/TLS
2. **Git, GitLab & Maven:** `merge` vs `rebase`, `reset` vs `revert`, GitLab runners/artifacts, Maven lifecycle/scopes
3. **AWS vs Azure Multi-Cloud:** IAM vs Entra, VPC vs VNet, SG/NACL vs NSG/ASG, ALB/WAF vs AppGW/WAF, RDS vs MySQL, EKS vs AKS
4. **Terraform, Jenkins, Docker, Ansible:** Remote state locking, drift, `for_each`, Declarative Jenkinsfile, OIDC, multi-stage builds, `CMD` vs `ENTRYPOINT`, Ansible roles/Vault/idempotency
5. **Kubernetes, CKA & Observability:** Control plane, `kubeadm`/etcd restore, Pods/STS/DS, Services/Ingress/Gateway API, RBAC, NetworkPolicy, `CrashLoopBackOff`/`OOMKilled`/CoreDNS, PromQL, Golden Signals, Alertmanager, Loki, OTel
6. **Python & GenAI:** `argparse`, `requests`, Boto3/Azure SDK, Flask HMAC webhooks, RAG security/prompt injection, MCP
7. **Red Hat OpenShift 4 (W44–W48):** RHCOS/CRI-O, `oc` CLI, Projects vs Namespaces, SCCs (`restricted-v2`), Routes (Edge/Re-encrypt/Passthrough), Operators/OLM, `mcp`, Tekton/GitOps, upgrades & `must-gather`

> **Interactive Practice:** Every topic page on the live site includes **22 Senior 5-YOE Q&As (`770` total)** with search, shuffle & mastery tracking!

## 6 Required STAR Stories (Lock by W41 · Oct 04–10, 2027!)
1. **Production outage** — how you triaged, communicated, mitigated, and wrote the RCA
2. **Automation win** — manual toil reduced with quantified hours/errors saved
3. **Security hardening** — least privilege, secrets rotation, CVE remediation, or zero-trust
4. **Cost optimization** — right-sizing, orphan cleanup, spot/reserved, or budget governance
5. **Cross-team disagreement** — technical trade-off resolved with data
6. **Tight deadline / fast learning** — delivering under ambiguity

## 3 System Design Whiteboard Scenarios (`W42` · Oct 11–17, 2027)
- 99.99% HA 3-Tier Multi-AZ Web App with DR (`RPO < 15m`, `RTO < 1h`)
- Zero-Downtime Multi-Cluster CI/CD + Canary Rollback Pipeline
- 3rd-Party API Outage Resilience (Circuit Breaker, Redis Cache, Queue, Graceful Degradation)
