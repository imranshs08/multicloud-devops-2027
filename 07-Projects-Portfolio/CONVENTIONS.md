# Portfolio Engineering Conventions (`07-Projects-Portfolio`)

> Enterprise standards governing all **18 portfolio projects** (`8 AWS + 8 Azure + 1 GenAI/AIOps Capstone + 1 OpenShift 4 Capstone`) inside `imranshs08/multicloud-devops-2027`.

---

## 1. Directory & 6-Pillar Structure

All portfolio projects live under `07-Projects-Portfolio/<cloud>/<slug>/` (never in a separate root `projects/` folder) and mirror the 6 milestone chips in the Desktop Command Center (`Arch`, `IaC/YAML`, `CI/CD`, `Obs`, `README`, `Demo`):

```text
07-Projects-Portfolio/
├── aws/<aws-01..08-slug>/
├── azure/<az-01..08-slug>/
├── capstone/cap-01-genai-rag-sre-runbook-chatbot/
└── openshift/ocp-01-enterprise-3tier-scc-gitops/
    ├── README.md                 # Exec overview, embedded diagram.png, deploy/verify/destroy, FinOps, security, 5 Q&As
    ├── architecture/
    │   ├── diagram.svg           # Dark-mode #0b1120 1280x720 SVG matching repo palette
    │   ├── diagram.png           # Rendered 1280px PNG (visually inspected before commit)
    │   ├── diagram.mmd           # Mermaid source
    │   └── ADR.md                # Architecture Decision Records & trade-offs
    ├── iac/
    │   ├── versions.tf           # Pinned Terraform (>= 1.10) & provider constraints (~>)
    │   ├── variables.tf          # Typed inputs with validation blocks + locals.common_tags
    │   ├── main.tf               # Cloud / Kubernetes / OpenShift IaC definitions
    │   ├── outputs.tf            # Structured outputs (mark secrets sensitive = true)
    │   ├── terraform.tfvars.example
    │   ├── backend.tf.example    # Remote state + locking reference
    │   └── tests/main.tftest.hcl # Zero-cost mock-provider unit tests
    ├── cicd/                     # GitHub Actions (OIDC) / Jenkinsfile / Argo CD Application
    ├── observability/            # Dashboard JSON, alerts.yaml (PromQL/KQL/CW), slo.yaml, RUNBOOK.md
    └── demo/                     # verify.sh, destroy.sh, DEMO_WALKTHROUGH.md
```

Scaffold any of the 18 projects cleanly using:

```bash
make -C 07-Projects-Portfolio scaffold ID=AZ-4
```

---

## 2. Resource Naming Standards

| Element | Rule | Example |
|---|---|---|
| **Project ID** | Uppercase alphanumeric + hyphen (`^[A-Z0-9-]{3,25}$`) | `AZ-4`, `AWS-1`, `CAP-1`, `OCP-1` |
| **Folder Slug** | Lowercase kebab-case prefixed by cloud & number | `az-04-entra-iam-rbac-mfa-keyvault` |
| **Cloud Resource Prefix** | `${project_slug}-${environment}` (or cloud-safe compact variant for S3/Storage Accounts) | `entra-iam-kv-dev-kv01` |
| **Environments** | Strictly one of `dev`, `stage`, `prod` | `dev` (default for labs) |
| **Regions** | Full canonical cloud region names | `eastus`, `centralindia`, `us-east-1`, `ap-south-1` |

---

## 3. Mandatory Cloud Tags (FinOps & Ownership Contract)

Every taggable AWS, Azure, or Kubernetes resource **MUST** apply the 5 mandatory tags defined in `locals.common_tags`:

| Tag Key | Example Value | Purpose |
|---|---|---|
| `Project` | `AZ-4` / `AWS-2` | Links spend and inventory directly to the portfolio project ID |
| `Environment` | `dev` / `stage` / `prod` | Separates ephemeral lab resources from long-lived workloads |
| `Owner` | `imran-devops-2027` | Accountable engineer for security & cleanup alerts |
| `ManagedBy` | `terraform` / `argocd` | Prevents accidental console drift and identifies IaC owner |
| `CostCenter` | `portfolio-lab` | Enables budget alerts and FinOps cost-allocation reports |

Enforce these tags via `default_tags` (AWS provider) or `merge(local.common_tags, ...)` (Azure resources) and verify them in `iac/tests/main.tftest.hcl`.

---

## 4. Remote State & Locking Standards

Never commit `*.tfstate`, `*.tfstate.*`, `.terraform/`, or `terraform.tfvars` to Git.

### AWS (`s3` Backend — Modern Native Lockfile)
- Require **Terraform `>= 1.10.0`** and enable **`use_lockfile = true`** (uses conditional S3 `PutObject` lockfiles — zero DynamoDB table cost or IAM sprawl).
- Require `encrypt = true`, S3 bucket versioning enabled, KMS/AES-256 encryption, and all four S3 Block Public Access flags set to `true`.

### Azure (`azurerm` Backend — Entra ID RBAC + OIDC)
- Require **`use_azuread_auth = true`** and **`use_oidc = true`** with `Storage Blob Data Contributor` RBAC assigned to the federated identity — **zero Storage Account shared keys**.
- Locking is handled automatically via native Azure Storage Blob leases.
- Require `min_tls_version = "TLS1_2"`, soft-delete enabled, and `allow_nested_items_to_be_public = false`.

---

## 5. Secret Hygiene & Public Repository Guardrails

This repository is **public** and deploys to GitHub Pages. Violating any rule below fails review immediately:

1. **Zero Hardcoded Secrets:** Never commit passwords, PATs, SSH private keys, `.pem`/`.pfx` files, API keys, or kubeconfigs.
2. **Zero Account/Tenant Identifiers:** Never hardcode real 12-digit AWS Account IDs, Azure Subscription IDs, Azure Tenant IDs, or private LAN/corporate IPs. Use GitHub repository/environment variables (`${{ vars.* }}`) or placeholder values (`00000000-0000-0000-0000-000000000000` / `replace-with-...`).
3. **OIDC-Only Cloud Auth:** CI pipelines must authenticate via GitHub Actions OIDC (`id-token: write` scoped strictly to the cloud job; top-level workflow `permissions: { contents: read }`).
4. **Secret Scanning:** Run `gitleaks` locally via `make security-scan PROJECT=...` and rely on the CI `gitleaks` gate on every push/PR.

---

## 6. Local-First Zero-Cost Testing Pyramid

Validate everything locally at **$0 cloud spend** before running `terraform apply` against real AWS or Azure accounts:

| Layer | Command / Tool | Cost | What It Catches |
|---|---|---|---|
| **1. Format & Syntax** | `terraform fmt -check -recursive` · `terraform validate` (`-backend=false`) | `$0` | HCL syntax errors, invalid references, formatting drift |
| **2. Native Unit & Mock Tests** | `terraform test` (`mock_provider "aws" {}` / `mock_provider "azurerm" {}`) | `$0` | Broken variable validations, missing mandatory tags, output regressions |
| **3. Static Security & Lint** | `tflint` · `trivy config` · `kubeconform` · `hadolint` · `yamllint` · `gitleaks` · `shellcheck` | `$0` | Public buckets, `0.0.0.0/0` SSH, unpinned images, invalid K8s schemas, leaked secrets |
| **4. Local Cloud Emulators** | LocalStack (AWS) · Azurite (Azure Storage) · `k3d` / Minikube (K8s/Argo CD) | `$0` | Integration behavior, IAM/storage/ingress mechanics inside WSL2 Sandbox Lab |
| **5. Ephemeral Cloud Smoke Test** | `terraform apply` → `demo/verify.sh` → `demo/destroy.sh` | `<$0.50` | Real cloud IAM/TLS/DNS/LB behavior, followed by verified zero-orphan teardown |

---

## 7. Pull Request & CI Quality Gates

Every push or PR touching `07-Projects-Portfolio/**` triggers `.github/workflows/validate-portfolio.yml` (isolated from Android APK and Desktop Release workflows):

- [ ] `terraform fmt -check -recursive` & `terraform validate` (`-backend=false`) pass for every `iac/` folder
- [ ] `terraform test` passes with `$0` mock providers
- [ ] `tflint` passes with zero errors
- [ ] `trivy config` reports zero `HIGH` or `CRITICAL` IaC misconfigurations
- [ ] `kubeconform -strict -ignore-missing-schemas` validates all Kubernetes/Argo/OpenShift YAML
- [ ] `hadolint` passes for all `Dockerfile*` files
- [ ] `yamllint` passes for all `.yml`/`.yaml` files
- [ ] `gitleaks` reports zero secrets or tokens
- [ ] Diagrams exist as both `.svg` and visually inspected `1280px` `.png` (`#0b1120` dark theme)
- [ ] `07-Projects-Portfolio/README.md` status and 6-pillar checkmarks are updated when a project is built
