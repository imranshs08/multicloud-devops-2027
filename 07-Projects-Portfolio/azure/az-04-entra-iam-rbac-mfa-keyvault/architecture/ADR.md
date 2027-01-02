# Architecture Decision Records (ADR) — AZ-4

> Every identity, RBAC, MFA, and Key Vault design trade-off in `AZ-4` is documented here with operational, licensing, and FinOps rationale.

---

## ADR-001: Azure Key Vault RBAC Authorization vs. Legacy Access Policies

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Azure Key Vault supports two authorization models: legacy Vault Access Policies (`rbac_authorization_enabled = false`) and modern Azure RBAC (`rbac_authorization_enabled = true`). Access Policies are vault-wide only, capped at 1,024 entries, require separate management tooling from Azure IAM, and cannot leverage Privileged Identity Management (PIM) or individual secret-level scoping.
- **Decision:** Enforce `rbac_authorization_enabled = true` on `azurerm_key_vault` and assign built-in data-plane roles (`Key Vault Secrets User` for workload Managed Identity and `kv-secrets-readers`; `Key Vault Secrets Officer` for `devops-admins`) via `azurerm_role_assignment`.
- **Alternatives Considered:**
  1. *Legacy Access Policies (Rejected):* Violates Microsoft's current Well-Architected Security Baseline, prevents per-secret scoping, and creates policy drift separate from Azure RBAC.
- **Consequences:**
  - *Positive:* Unified governance with Entra ID groups, PIM eligibility, auditability in `AzureActivity`, and granular scoping down to individual secrets.
  - *Trade-off / Risk:* Azure RBAC propagation can take 1–5 minutes (up to 10 minutes in rare cases) after `terraform apply`, causing transient `403 Forbidden` responses until tokens refresh; documented in [observability/RUNBOOK.md](../observability/RUNBOOK.md).

---

## ADR-002: User-Assigned Managed Identity & GitHub OIDC vs. Client Secrets

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Service Principal client secrets are long-lived bearer credentials that must be stored in CI/CD secret vaults, rotated periodically, and audited for accidental leakage.
- **Decision:**
  - Provision a dedicated **User-Assigned Managed Identity** (`azurerm_user_assigned_identity`) for Azure workloads, acquiring short-lived access tokens directly from the Instance Metadata Service (`169.254.169.254`).
  - Authenticate GitHub Actions via **OIDC Federation** (`azure/login@v2` with `id-token: write` scoped strictly to the deploy job), exchanging signed GitHub JWTs restricted by repository/branch `sub` claims for temporary Entra tokens.
- **Alternatives Considered:**
  1. *System-Assigned Managed Identity (Deferred for shared apps):* Lifecycle is tightly coupled to a single VM/AKS resource; User-Assigned Managed Identity allows pre-provisioning IAM bindings cleanly in Terraform before compute exists and sharing across VMSS/multi-instance tiers.
  2. *Service Principal + Client Secret (Rejected):* Static secret rotation toil and high exfiltration blast radius.
- **Consequences:**
  - *Positive:* Zero stored secrets in GitHub or Terraform state; automatic short-lived token expiration; crisp audit trail per identity.
  - *Trade-off / Risk:* Requires one-time Federated Identity Credential setup on the Entra App / User-Assigned Managed Identity pointing to `repo:<owner>/<repo>:environment:prod` (or `ref:refs/heads/main`).

---

## ADR-003: Conditional Access MFA Gating & Report-Only Default (`enabledForReportingButNotEnforced`)

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Creating an `azuread_conditional_access_policy` requires **Microsoft Entra ID P1 or P2** licensing. Deploying it unconditionally fails with HTTP `403 Forbidden` on Entra ID Free tenants. Additionally, enforcing a brand-new MFA policy in `enabled` state without first validating break-glass exclusions can lock administrators out of their own tenant.
- **Decision:**
  - Gate `azuread_conditional_access_policy` behind `var.enable_conditional_access_mfa` (default `false`) so Entra Free labs deploy with zero licensing errors.
  - When enabled, default `var.conditional_access_state = "enabledForReportingButNotEnforced"` (Report-Only mode) so sign-in impact is audited in Entra Sign-In Logs before flipping to `"enabled"`.
  - Support explicit `var.break_glass_user_object_ids` in `excluded_users` so emergency accounts are never locked out.
- **Alternatives Considered:**
  1. *Always-on `enabled` Conditional Access policy (Rejected):* Breaks Entra Free lab deployments and creates high lockout risk during initial rollout.
- **Consequences:**
  - *Positive:* Works identically on Entra Free (with `enable_conditional_access_mfa = false`) and Enterprise P1/P2 tenants (with Report-Only → Enabled promotion).
  - *Trade-off / Risk:* Operators must deliberately promote `conditional_access_state` from `enabledForReportingButNotEnforced` to `enabled` after verifying break-glass exclusions.

---

## ADR-004: Key Vault Purge Protection & Random Suffix Strategy for Safe Lab Teardown

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Azure Key Vault names are globally unique (`3–24` characters) and soft-deleted vaults reserve their name for the full `soft_delete_retention_days` window (`7–90` days). When `purge_protection_enabled = true`, even a Subscription Owner cannot purge a deleted vault until retention expires — blocking immediate re-creation under the same name during lab iterations.
- **Decision:**
  - Default `var.purge_protection_enabled = true` to satisfy enterprise security baselines and pass `trivy config` (`AVD-AZU-0016`) out of the box, while allowing ephemeral labs to set `purge_protection_enabled = false` in local `terraform.tfvars`.
  - Append a deterministic 6-character lowercase `random_string.kv_suffix` (`kv-az04-<env>-<6chars>`) so repeated `destroy` → `apply` lab cycles never collide with soft-deleted vault names even when purge protection is enabled.
- **Alternatives Considered:**
  1. *Hardcoding `purge_protection_enabled = false` (Rejected):* Fails CIS Azure Benchmark and Trivy security gates and weakens production defaults.
  2. *Static vault name without random suffix (Rejected):* Causes `VaultAlreadyExists` / `SoftDeletedVault` deployment failures after `terraform destroy`.
- **Consequences:**
  - *Positive:* Production-safe default (`purge_protection_enabled = true`), zero Trivy security waivers needed, and frictionless repeatable lab teardowns.
  - *Trade-off / Risk:* Soft-deleted vaults remain visible under `az keyvault list-deleted` for `7` days (at `$0` cost) unless manually purged when `purge_protection_enabled = false`.
