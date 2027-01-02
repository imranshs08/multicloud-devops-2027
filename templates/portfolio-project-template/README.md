# PROJECT_ID — PROJECT_TITLE

> **Target Week:** `PROJECT_WEEK` · **Cloud / Stack:** `PROJECT_CLOUD` · **Status:** `Scaffolded` · **Estimated Lab Cost:** `$0.00–$0.50` (tear down immediately after demo)

## 1. Executive Overview

Replace this paragraph with a crisp 3–4 sentence business and engineering summary explaining:
- **Problem Statement:** What production reliability, security, or automation gap this architecture solves.
- **Target Outcome:** Availability SLO, security posture (Zero Trust / OIDC / least privilege), and FinOps guardrails.
- **6-Pillar Portfolio Coverage:** Architecture + ADR, pinned IaC + mock tests, OIDC DevSecOps CI/CD, Observability + Runbook, and automated Verify/Destroy demo scripts.

| Pillar | Artifact Path | Purpose |
|---|---|---|
| **Arch** | [architecture/ADR.md](architecture/ADR.md) · [architecture/diagram.mmd](architecture/diagram.mmd) | Dark-mode system diagram, trust boundaries, and trade-off decisions |
| **IaC / YAML** | [iac/main.tf](iac/main.tf) · [iac/tests/main.tftest.hcl](iac/tests/main.tftest.hcl) | Pinned Terraform with input validation, remote lockfile backend, and `$0` mock tests |
| **CI / CD** | [cicd/github-actions.yml](cicd/github-actions.yml) · [cicd/argocd-application.yaml](cicd/argocd-application.yaml) | Least-privilege OIDC pipelines, Trivy/SBOM/Cosign supply-chain checks, GitOps |
| **Observability** | [observability/RUNBOOK.md](observability/RUNBOOK.md) · [observability/slo.yaml](observability/slo.yaml) | RED/USE dashboard JSON, alert rules, error budgets, and 3 outage playbooks |
| **README** | [README.md](README.md) | Executive brief, deployment commands, FinOps table, security controls, 5 interview Q&As |
| **Demo** | [demo/verify.sh](demo/verify.sh) · [demo/destroy.sh](demo/destroy.sh) · [demo/DEMO_WALKTHROUGH.md](demo/DEMO_WALKTHROUGH.md) | Automated post-deploy verification, cost-safe teardown, and 3-minute walkthrough |

---

## 2. Architecture Diagram

![Architecture Overview](architecture/diagram.png)

- **Mermaid Source:** [architecture/diagram.mmd](architecture/diagram.mmd)
- **Design Decisions & Trade-Offs:** [architecture/ADR.md](architecture/ADR.md)

---

## 3. Prerequisites

| Tool / Requirement | Minimum Version | Verification Command |
|---|---|---|
| Terraform | `>= 1.10.0` | `terraform version` |
| Cloud CLI (`aws` / `az` / `oc`) | Latest stable | `aws --version` or `az version` |
| `tflint` + `trivy` + `gitleaks` | Latest stable | `make -C ../.. doctor` |
| `jq` + `curl` + `bash` | POSIX / WSL Ubuntu | `bash --version && jq --version` |
| Cloud Authentication | OIDC / SSO / `az login` | Never store static access keys in files |

---

## 4. Deploy, Verify & Destroy

### 4.1 Zero-Cost Local Validation (Run Before Any Cloud Spend)

```bash
cd iac
terraform fmt -check -recursive
terraform init -backend=false
terraform validate
terraform test
```

### 4.2 Provision Infrastructure (Sandbox / Dev)

```bash
cd iac
cp terraform.tfvars.example terraform.tfvars
# Edit terraform.tfvars with non-sensitive dev values (never commit terraform.tfvars!)
terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

### 4.3 Automated Verification

```bash
bash demo/verify.sh
```

### 4.4 Cost-Safe Cleanup (Mandatory After Every Lab Session)

```bash
bash demo/destroy.sh
```

---

## 5. FinOps Cost Estimate & Guardrails

| Resource | Lab Sizing | Hourly Est. | Monthly (If Left Running) | Guardrail / Cleanup |
|---|---|---|---|---|
| Compute / Control Plane | Free Tier / Spot / Burstable | `$0.00–$0.05/hr` | `$0–$36/mo` | Destroy right after `verify.sh` |
| Managed Storage / State | Standard LRS / S3 Standard | `<$0.01/hr` | `<$1/mo` | Lifecycle expiry (30d) + versioning prune |
| Networking (NAT / LB / Egress) | Minimal single-lab NAT or VPC endpoints | `$0.00–$0.05/hr` | `$0–$36/mo` | Audit Elastic IPs / Public IPs post-destroy |
| Observability / Logs | 7–14 day retention | `$0.00` (free tier) | `<$2/mo` | Cap retention; avoid high-cardinality labels |

**Mandatory Tagging Policy:** Every resource inherits `Project`, `Environment`, `Owner`, `ManagedBy`, and `CostCenter` via `locals.common_tags` in [iac/variables.tf](iac/variables.tf).

---

## 6. Security Controls Checklist

- [ ] **Identity & Auth:** Short-lived OIDC federation (GitHub Actions) / Managed Identity / IAM Role — zero long-lived static credentials.
- [ ] **Least Privilege:** Scoped RBAC/IAM policies; CI workflows default to `permissions: { contents: read }`.
- [ ] **Encryption:** TLS 1.2+ in transit (HTTPS/mTLS), KMS/CMK or platform-managed AES-256 at rest, state bucket encrypted & public-access blocked.
- [ ] **Network Isolation:** Private subnets for workloads/databases, explicit SG/NSG rules, zero `0.0.0.0/0` SSH/RDP.
- [ ] **Supply Chain & Secrets:** `trivy config` + `tflint` + `gitleaks` pass with zero high/critical unwaived findings; SBOM + keyless `cosign` for container builds.

---

## 7. Senior-Level Interview Q&As (5-YOE Target)

### Q1. Why use remote state locking (`use_lockfile = true` on S3 or Azure Blob leases) instead of local `terraform.tfstate`?
**Model Answer:** Local state breaks team collaboration, risks leaking sensitive attributes onto developer laptops, and allows concurrent `terraform apply` runs to corrupt cloud resources. Storing state remotely in an encrypted, versioned object store with atomic locking (Terraform 1.10+ native S3 `use_lockfile = true` or Azure Blob lease locking via RBAC/OIDC) guarantees single-writer consistency and point-in-time state rollback. It also integrates cleanly with CI/CD OIDC pipelines so engineers never need local production write keys.

### Q2. How do you validate Terraform modules with zero cloud spend before opening a pull request?
**Model Answer:** I layer four fast local gates: `terraform fmt -check` for canonical formatting, `terraform validate` with `-backend=false` for syntax and graph integrity, `tflint` + `trivy config` for provider-specific rules and CIS/security misconfigurations, and `terraform test` with `mock_provider` blocks to assert tagging, variable validation failure cases (`expect_failures`), and output contracts at `$0` cost. Only after these pass locally and in PR CI do we run `terraform plan` against an ephemeral sandbox account.

### Q3. Why is OIDC federation preferred over static IAM access keys or Azure Service Principal secrets in GitHub Actions?
**Model Answer:** Static cloud credentials stored as repository secrets are long-lived, difficult to rotate at scale, and become high-impact breach vectors if exfiltrated. OIDC federation exchanges a short-lived signed GitHub JWT scoped strictly to a specific repository, branch, or environment (`sub` claim) for temporary cloud STS/Entra tokens that expire automatically within minutes. This eliminates secret rotation toil and enforces branch-level blast-radius boundaries.

### Q4. How do you prevent runaway cloud bills in sandbox and production environments?
**Model Answer:** I enforce FinOps at three layers: mandatory cost-allocation tags (`Project`, `Environment`, `Owner`, `ManagedBy`, `CostCenter`) validated in IaC, cloud budget alerts at 50%/80%/100% of monthly spend, and automated teardown scripts (`demo/destroy.sh`) that verify zero orphaned Elastic IPs, NAT Gateways, Load Balancers, or unattached disks remain after lab runs. In production, we pair right-sizing metrics with autoscaling limits and log retention caps.

### Q5. What is your first-5-minute triage workflow when an alert fires on this workload?
**Model Answer:** I follow the structured incident runbook in [observability/RUNBOOK.md](observability/RUNBOOK.md): first assess customer blast radius via SLI dashboards (error rate, p95 latency, saturation), second correlate with recent GitOps/Terraform deployments or upstream cloud health events, and third isolate whether the failure is DNS/TLS, ingress/network policy, compute saturation, or downstream dependency failure. I mitigate first (rollback, scale, or traffic shift) to protect error budgets before performing deep root-cause forensics and updating the runbook.
