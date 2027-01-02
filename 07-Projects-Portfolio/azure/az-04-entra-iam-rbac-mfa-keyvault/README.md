# AZ-4 — Entra IAM, RBAC, MFA & Azure Key Vault (Zero-Trust Identity Foundation)

> **Target Week:** `W04` (AZ-104 Identity & Governance) · **Cloud / Stack:** `Azure · Entra ID · Azure RBAC · Managed Identity · Key Vault · Log Analytics · Terraform` · **Status:** `✅ Shipped` · **Estimated Lab Cost:** `$0.00` (offline mocks) / `< $2.00/mo` (live Azure sandbox)

## 1. Executive Overview

This project implements a production-grade **Zero-Trust Azure Identity & Secrets Management foundation** engineered for AZ-104 and Senior Multi-Cloud DevOps interviews. Every human operator, workload, and CI/CD pipeline authenticates through **Microsoft Entra ID** using short-lived tokens (User-Assigned Managed Identity via IMDS and GitHub Actions OIDC) with **zero static Service Principal secrets** and **zero legacy Key Vault Access Policies**.

All Key Vault operations are authorized strictly via **Azure RBAC**, protected behind a default-`Deny` network firewall with soft-delete and purge protection, and streamed to **Log Analytics** with KQL security alerts catching repeated `403` probing, destructive secret operations, and unauthorized RBAC privilege escalation.

| Pillar | Deliverable | Highlights |
|---|---|---|
| **Arch** | [architecture/diagram.png](architecture/diagram.png) · [architecture/diagram.mmd](architecture/diagram.mmd) · [architecture/ADR.md](architecture/ADR.md) | 1280×720 dark-mode architecture diagram + 4 ADRs (RBAC vs Access Policies, OIDC/UAMI, CA Report-Only gating, Purge Protection + random suffix) |
| **IaC / YAML** | [iac/main.tf](iac/main.tf) · [iac/entra.tf](iac/entra.tf) · [iac/rbac.tf](iac/rbac.tf) · [iac/keyvault.tf](iac/keyvault.tf) · [iac/observability.tf](iac/observability.tf) · [iac/tests/az04.tftest.hcl](iac/tests/az04.tftest.hcl) | Pinned `azurerm ~> 4.20` & `azuread ~> 3.1`, RBAC-only Key Vault, Custom Least-Privilege Role with `not_actions`, gated CA MFA, 6 `$0` mock unit tests |
| **CI / CD** | [cicd/github-actions.yml](cicd/github-actions.yml) | Read-only default `GITHUB_TOKEN`, scoped `id-token: write` Azure OIDC login, PR `plan` + `trivy` + `terraform test` gate, manual approval for `apply` |
| **Observability** | [observability/alerts.yaml](observability/alerts.yaml) · [observability/dashboard.json](observability/dashboard.json) · [observability/slo.yaml](observability/slo.yaml) · [observability/RUNBOOK.md](observability/RUNBOOK.md) | KQL queries for Key Vault `403` spikes, secret delete/purge/ACL changes, RBAC writes + 3 incident runbooks |
| **README** | [README.md](README.md) | Full `$0` mock vs live Azure workflows, FinOps table, security controls matrix, 5 senior AZ-104/DevOps interview Q&As |
| **Demo** | [demo/verify.sh](demo/verify.sh) · [demo/destroy.sh](demo/destroy.sh) · [demo/DEMO_WALKTHROUGH.md](demo/DEMO_WALKTHROUGH.md) | Automated RBAC/ACL/Diagnostic + negative `403` verifier, `DESTROY`-guarded teardown with soft-delete audit |

---

## 2. Architecture Diagram

![AZ-4 Zero-Trust Azure Identity, RBAC, MFA & Key Vault Architecture](architecture/diagram.png)

- **Mermaid Source:** [architecture/diagram.mmd](architecture/diagram.mmd)
- **Architecture Decision Records:** [architecture/ADR.md](architecture/ADR.md)

---

## 3. Workflows: Zero-Cost Mock Validation vs. Live Azure Sandbox

### 3.1 Zero-Cost Local Validation & Mock Tests (`$0.00` — No Azure Subscription Needed)

```bash
# Run from 07-Projects-Portfolio/
make check-all PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault

# Or run Terraform commands directly inside iac/
cd 07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault/iac
terraform fmt -check -recursive
terraform init -backend=false
terraform validate
terraform test
```

### 3.2 Live Azure Sandbox Deployment

**Prerequisites:** Azure CLI (`az login`), Terraform `>= 1.10.0`, and Contributor + User Access Administrator (or Owner) on a sandbox subscription + Entra Group creation rights.

```bash
cd 07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault/iac
cp terraform.tfvars.example terraform.tfvars

# Optional for disposable labs:
#   1. Add your public IPv4 /32 to allowed_ip_cidrs
#   2. Set purge_protection_enabled = false if you want immediate purge on destroy
#   3. Keep enable_conditional_access_mfa = false on Entra ID Free tier (set true on P1/P2)

terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

### 3.3 Post-Deploy Verification & Cost-Safe Cleanup

```bash
cd 07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault

# Verify RBAC mode, network ACL Deny, Diagnostic Settings, UAMI role & negative RBAC check
LIVE_VERIFY=true bash demo/verify.sh

# Tear down immediately after lab verification (requires typing DESTROY)
bash demo/destroy.sh
```

---

## 4. FinOps Cost Estimate & Guardrails

| Azure Resource | Lab Configuration | Free Tier / Pricing | Est. Monthly (Lab) | Guardrail / Teardown |
|---|---|---|---|---|
| **Resource Group & RBAC Custom Role** | Scoped to RG | Free | `$0.00` | Destroyed with RG |
| **Entra ID Security Groups (×3)** | Security groups (`azuread_group`) | Included in Entra Free | `$0.00` | Destroyed by Terraform |
| **Conditional Access MFA Policy** | Gated off by default (`false`) | Requires Entra P1/P2 (`$6/user/mo`) | `$0.00` (gated) | Keep `false` on Entra Free labs |
| **User-Assigned Managed Identity** | 1 identity (`uami-...`) | Free | `$0.00` | Destroyed with RG |
| **Azure Key Vault (`Standard`)** | Software-protected secrets | `$0.03` per 10,000 ops | `< $0.05` | Random suffix prevents soft-delete collision |
| **Log Analytics Workspace (`PerGB2018`)** | 30-day retention, KV audit logs only | First `5 GB/mo` free (legacy/low MB ingest) | `$0.00–$0.50` | Capped at 30 days; low log volume |
| **Scheduled Query Alerts v2 (×2)** | 5m interval, 1 time series each | ~$0.50/rule/month | `~$1.00` | Destroyed via `demo/destroy.sh` |
| **Total Estimated Lab Footprint** | — | — | **`$0.00` (mocks) / `< $2.00/mo` (live)** | Mandatory 5-tag FinOps tracking |

---

## 5. Security Controls Matrix

| Control Domain | Implementation in `AZ-4` | Verification Gate |
|---|---|---|
| **Authorization Model** | `rbac_authorization_enabled = true` on Key Vault; zero legacy Access Policies | `az04.tftest.hcl` + `demo/verify.sh` |
| **Least Privilege RBAC** | Group-based assignments (`devops-admins`, `kv-secrets-readers`, `audit-readers`) + Custom Role with explicit `not_actions` blocking `roleAssignments/*` & `vaults/delete` | `az04.tftest.hcl` + Negative RBAC test |
| **Zero Static Secrets** | User-Assigned Managed Identity (IMDS) for workloads; GitHub OIDC (`azure/login@v2`) for CI/CD; `use_azuread_auth = true` for Terraform remote state | `gitleaks` + `cicd/github-actions.yml` |
| **Network Hardening** | Key Vault `network_acls { default_action = "Deny", bypass = "AzureServices" }` + variable validation rejecting `0.0.0.0/0` | `trivy config` + `az04.tftest.hcl` |
| **Data Protection** | `soft_delete_retention_days = 7..90` + `purge_protection_enabled = true` default + random 6-char vault suffix | `trivy config` (`AVD-AZU-0016` clean) |
| **MFA & Break-Glass** | Optional Conditional Access policy defaults to `enabledForReportingButNotEnforced` + `break_glass_user_object_ids` exclusion | `az04.tftest.hcl` + `observability/RUNBOOK.md` |
| **Audit & Detection** | Diagnostic Settings stream `AuditEvent` & `AzurePolicyEvaluationDetails` to Log Analytics + KQL alerts for `403`s, deletions & RBAC writes | `iac/observability.tf` + `observability/alerts.yaml` |

---

## 6. Senior-Level AZ-104 & DevOps Interview Q&As

### Q1. Why does Azure recommend Key Vault RBAC authorization over legacy Vault Access Policies?
**Model Answer:** Legacy Vault Access Policies operate strictly at the entire vault boundary, max out at 1,024 entries, cannot integrate with Privileged Identity Management (PIM) just-in-time elevation, and live outside standard Azure IAM auditing. Enabling `rbac_authorization_enabled = true` unifies secrets governance under Azure RBAC, enabling granular permissions down to an individual secret, built-in least-privilege roles (`Key Vault Secrets User` vs `Key Vault Secrets Officer`), PIM time-bound approval, and consistent `AzureActivity` audit logging. The main operational caveat is RBAC propagation latency (typically 1–5 minutes), which applications must handle with token refresh and retries.

### Q2. Walk through how a workload using a User-Assigned Managed Identity fetches a secret from Azure Key Vault without storing credentials.
**Model Answer:** The workload sends a local HTTP `GET` request with header `Metadata: true` to the non-routable Azure Instance Metadata Service (IMDS) endpoint at `169.254.169.254` specifying `resource=https://vault.azure.net` and the identity's `client_id`. Azure's host fabric validates the VM/pod's assigned identity and retrieves a short-lived signed Entra ID JWT access token scoped exclusively to Key Vault (`aud: https://vault.azure.net`). The application presents that bearer token over TLS to `https://<vault>.vault.azure.net/secrets/<name>`, where Azure evaluates the identity's RBAC role assignment (`Key Vault Secrets User`) and network ACLs before returning the secret value. No client secret ever exists in code, environment variables, or disk.

### Q3. How do you safely roll out Conditional Access MFA policies in production without locking out administrators?
**Model Answer:** I enforce three mandatory safeguards: first, maintain two cloud-only (`*.onmicrosoft.com`) **Break-Glass Global Administrator** accounts protected by FIDO2 hardware keys stored offline and explicitly listed in every Conditional Access policy's `excluded_users` list. Second, deploy every new policy in `enabledForReportingButNotEnforced` (Report-Only) mode first and audit Entra Sign-In Logs for 7+ days to catch service accounts or legacy clients before flipping `state = "enabled"`. Third, attach a Sev-1 Azure Monitor alert to any Break-Glass sign-in so emergency usage is investigated immediately.

### Q4. Explain the interaction between Key Vault Soft-Delete, Purge Protection, and Terraform `destroy` / `apply` cycles.
**Model Answer:** Soft-delete is mandatory on all Azure Key Vaults (`7–90` days) and keeps deleted vaults and secrets recoverable while reserving the globally unique vault name for the entire retention window. Enabling `purge_protection_enabled = true` prevents even a Subscription Owner from permanently purging a soft-deleted vault or secret before retention expires — defending against ransomware or rogue insider destruction. In Terraform, this means recreating a static vault name after `terraform destroy` will fail with a soft-deleted name conflict; using a `random_string` suffix (`kv-az04-<env>-<6chars>`) lets us keep `purge_protection_enabled = true` by default while still allowing clean repeatable lab deployments.

### Q5. How does GitHub Actions OIDC federation eliminate Azure Service Principal secrets in CI/CD pipelines?
**Model Answer:** Instead of storing a static `AZURE_CLIENT_SECRET` in GitHub Secrets, we configure a **Federated Identity Credential** on an Entra App Registration or User-Assigned Managed Identity that trusts GitHub's OIDC issuer (`https://token.actions.githubusercontent.com`) for an exact `sub` claim (such as `repo:imranshs08/multicloud-devops-2027:environment:az04-prod`). When the deploy job runs with job-scoped `permissions: { id-token: write }`, `azure/login@v2` requests a short-lived signed JWT from GitHub and exchanges it at Entra ID for a temporary Azure access token valid only for that job run. Even if logs or runners are inspected later, there is no long-lived credential to exfiltrate or rotate.
