# Architecture Decision Records (ADR) — PROJECT_ID

> Document every non-trivial architectural trade-off here so you can defend design choices with concrete numbers in senior DevOps/SRE interviews.

---

## ADR-001: Cloud Compute & Ingress Pattern

- **Status:** Accepted
- **Date:** `YYYY-MM-DD`
- **Context:** Describe the workload SLA, traffic pattern, compliance boundary, and lab budget constraints.
- **Decision:** State the exact managed service(s) chosen and why (e.g., Multi-AZ Private Compute behind L7 Load Balancer/WAF).
- **Alternatives Considered:**
  1. *Option A (Rejected):* Single-AZ public compute — lower cost, fails AZ outage resilience and exposes compute directly to the internet.
  2. *Option B (Rejected):* Full multi-region active-active — exceeds lab budget and operational complexity for current RPO/RTO targets.
- **Consequences:**
  - *Positive:* Survives single-AZ failure, enforces private ingress, scales horizontally.
  - *Trade-off / Risk:* Cross-AZ data transfer costs and NAT Gateway hourly fees; mitigated by `demo/destroy.sh` after lab runs.

---

## ADR-002: Terraform Remote State & Locking Strategy

- **Status:** Accepted
- **Date:** `YYYY-MM-DD`
- **Context:** Multiple pipelines or laptops applying Terraform against the same environment risk state corruption and secret leakage if state is stored locally.
- **Decision:**
  - **AWS projects:** Use S3 backend with Terraform 1.10+ native lockfiles (`use_lockfile = true`), server-side encryption, bucket versioning, and `block_public_acls = true` (zero DynamoDB table overhead).
  - **Azure projects:** Use Azure Storage Account container with `use_azuread_auth = true` (Entra ID RBAC + OIDC, zero shared access keys) and native blob lease locking.
- **Consequences:**
  - *Positive:* Atomic state locking, audit trails, zero static backend credentials.
  - *Trade-off / Risk:* Requires a one-time bootstrap of the state bucket/storage account before running `terraform init` with remote backend.

---

## ADR-003: Identity Federation (OIDC) Over Static Credentials

- **Status:** Accepted
- **Date:** `YYYY-MM-DD`
- **Context:** Long-lived cloud keys in CI/CD secrets create rotation toil and wide blast radius if leaked.
- **Decision:** Authenticate CI/CD pipelines exclusively via GitHub Actions OIDC (`id-token: write` scoped per job) assuming least-privilege IAM Roles (AWS) or Federated Credentials on Managed Identities / Entra Apps (Azure).
- **Consequences:**
  - *Positive:* Credentials expire automatically in minutes; trust policy restricts assumption to exact repo + branch/environment.
  - *Trade-off / Risk:* Requires configuring the OIDC trust relationship once per cloud subscription/account.
