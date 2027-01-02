# 🏆 07 — Enterprise Multi-Cloud & DevOps Portfolio Hub (18 Projects)

> **8 AWS + 8 Azure + 1 GenAI/AIOps Capstone + 1 Red Hat OpenShift 4 Capstone** — engineered to a uniform **6-Pillar Production Standard** (`Arch · IaC/YAML · CI/CD · Obs · README · Demo`) aligned 1:1 with the Desktop Command Center.

- 📐 **Engineering Standards & Guardrails:** [CONVENTIONS.md](CONVENTIONS.md)
- 🧩 **6-Pillar Project Blueprint Template:** [templates/portfolio-project-template/README.md](../templates/portfolio-project-template/README.md)
- 🛠️ **WSL Automation Helper:** [Makefile](Makefile) (`make doctor`, `make scaffold ID=AZ-4`, `make validate`, `make security-scan`, `make test-mock`)
- 🤖 **Automated Portfolio CI Gate:** `.github/workflows/validate-portfolio.yml` (path-filtered to `07-Projects-Portfolio/**`)

---

## 📋 Master 18-Project Index & 6-Pillar Readiness Matrix

> **Link Convention:** Unbuilt projects show their exact target path as inline code (`⬜ Planned`) to guarantee zero 404 links. Each row switches to a live relative `.md` link (`<cloud>/<slug>/README.md`) as soon as that project is scaffolded and built.

### ☁️ Azure Portfolio Projects (8 Projects — `07-Projects-Portfolio/azure/`)

| ID | Week | Cloud / Stack | Project | Target Path | Status | Arch | IaC/YAML | CI/CD | Obs | README | Demo |
|---|---|---|---|---|---|:---:|:---:|:---:|:---:|:---:|:---:|
| **AZ-4** | W04 | Azure · Entra ID · Key Vault | Entra IAM, RBAC, MFA & Key Vault | [azure/az-04-entra-iam-rbac-mfa-keyvault/README.md](azure/az-04-entra-iam-rbac-mfa-keyvault/README.md) | ✅ Shipped | ☑ | ☑ | ☑ | ☑ | ☑ | ☑ |
| **AZ-1** | W05 | Azure · VMs · AvSet · Advisor | Deploy & Manage Azure VMs (AvSet + Advisor) | [azure/az-01-vms-avset-advisor/README.md](azure/az-01-vms-avset-advisor/README.md) | ✅ Shipped | ☑ | ☑ | ☑ | ☑ | ☑ | ☑ |
| **AZ-2** | W05 | Azure · VMSS · Load Balancer | HA Web App (VMSS + Azure Load Balancer) | [azure/az-02-ha-vmss-load-balancer/README.md](azure/az-02-ha-vmss-load-balancer/README.md) | ✅ Shipped | ☑ | ☑ | ☑ | ☑ | ☑ | ☑ |
| **AZ-3** | W06 | Azure · VNet · Peering · NSG | Secure VNet + Global Peering + NSGs | [azure/az-03-secure-vnet-global-peering-nsg/README.md](azure/az-03-secure-vnet-global-peering-nsg/README.md) | ✅ Shipped | ☑ | ☑ | ☑ | ☑ | ☑ | ☑ |
| **AZ-8** | W26 | Azure · Terraform Modules | Reusable Azure Terraform Modules (15+ Services) | `azure/az-08-reusable-terraform-modules` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AZ-5** | W28 | Azure · Python · Docker · ACR | Python Docker CI/CD (SBOM + Cosign + ACR) | `azure/az-05-python-docker-cicd-sbom-cosign` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AZ-6** | W28 | Azure · Jenkins · GH Actions | Azure Infra Provisioning (Jenkins + GHA OIDC) | `azure/az-06-infra-jenkins-github-actions` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AZ-7** | W33 | Azure · AKS · Terraform · Argo CD | AKS with Terraform + Argo CD GitOps | `azure/az-07-aks-terraform-argocd-gitops` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |

### 🟠 AWS Portfolio Projects (8 Projects — `07-Projects-Portfolio/aws/`)

| ID | Week | Cloud / Stack | Project | Target Path | Status | Arch | IaC/YAML | CI/CD | Obs | README | Demo |
|---|---|---|---|---|---|:---:|:---:|:---:|:---:|:---:|:---:|
| **AWS-1** | W16 | AWS · S3 · CloudFront · Route 53 | Static Website (S3 + CloudFront + Route 53 + ACM) | `aws/aws-01-static-site-s3-cloudfront-r53` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-2** | W17 | AWS · VPC · NAT · NACL · SG | Secure Multi-AZ VPC (Subnets + NAT + NACLs + SGs) | `aws/aws-02-secure-multi-az-vpc-nat-nacl-sg` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-3** | W18 | AWS · EC2 · ALB · ASG | Scalable Web App (EC2 + ALB + Auto Scaling Group) | `aws/aws-03-ec2-alb-asg` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-4** | W19 | AWS · EC2 · ALB · RDS · WAF | 3-Tier Multi-AZ App (EC2 + ALB + RDS + CF + WAF) | `aws/aws-04-3tier-multi-az-app-rds` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-8** | W26 | AWS · Terraform Modules | Reusable AWS Terraform Modules (15+ Services) | `aws/aws-08-reusable-terraform-modules` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-5** | W28 | AWS · Jenkins · GH Actions | AWS Infra Provisioning (Jenkins + GHA OIDC) | `aws/aws-05-infra-provisioning-jenkins` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-6** | W28 | AWS · Python · Docker · ECR/ECS | Python Docker CI/CD (SBOM + Cosign + ECR/ECS) | `aws/aws-06-python-docker-cicd-sbom-cosign` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **AWS-7** | W33 | AWS · EKS · Terraform · Argo CD | EKS with Terraform + Argo CD GitOps | `aws/aws-07-eks-terraform-argocd-gitops` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |

### 🚀 Capstone & Red Hat OpenShift 4 Projects (2 Projects)

| ID | Week | Cloud / Stack | Project | Target Path | Status | Arch | IaC/YAML | CI/CD | Obs | README | Demo |
|---|---|---|---|---|---|:---:|:---:|:---:|:---:|:---:|:---:|
| **CAP-1** | W40 | Multi-Cloud · GenAI · RAG · Streamlit | GenAI / RAG SRE Runbook Chatbot (Multi-Cloud AIOps) | `capstone/cap-01-genai-rag-sre-runbook-chatbot` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |
| **OCP-1** | W48 | OpenShift 4 · SCC · GitOps · Routes | Enterprise 3-Tier OpenShift App (SCC + GitOps + Re-encrypt) | `openshift/ocp-01-enterprise-3tier-scc-gitops` | ⬜ Planned | ☐ | ☐ | ☐ | ☐ | ☐ | ☐ |

---

## 🛠️ Quick Start (WSL Ubuntu)

Run all commands from the repository root or directly inside `07-Projects-Portfolio/`:

```bash
# 1. Check installed CLI toolchain (terraform, tflint, trivy, kubeconform, hadolint, yamllint, gitleaks, shellcheck)
make -C 07-Projects-Portfolio doctor

# 2. List all 18 official project IDs and their exact folder paths
make -C 07-Projects-Portfolio list

# 3. Scaffold a project from the 6-pillar blueprint (example: AZ-4)
make -C 07-Projects-Portfolio scaffold ID=AZ-4

# 4. Run zero-cost formatting, validation, security scan, and mock tests
make -C 07-Projects-Portfolio validate PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault
make -C 07-Projects-Portfolio security-scan PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault
make -C 07-Projects-Portfolio test-mock PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault
```

---

## ✅ Definition of Done (Per Project)

A portfolio project moves from `⬜ Planned` → `✅ Shipped` when all 6 pillars pass:
1. **Arch:** Dark-mode `diagram.svg` + visually inspected `1280px` `diagram.png`, `diagram.mmd`, and `ADR.md`.
2. **IaC/YAML:** Pinned versions, variable validation, mandatory 5-tag contract, remote state lockfile example, and passing `$0` `terraform test`.
3. **CI/CD:** Least-privilege OIDC pipeline (`permissions: contents: read` default), concurrency & timeouts, Trivy/SBOM/Cosign gates.
4. **Obs:** Dashboard JSON, alert rules, SLO targets, and 3-scenario `RUNBOOK.md`.
5. **README:** Complete executive brief, embedded `diagram.png`, FinOps table, security checklist, and 5 senior interview Q&As.
6. **Demo:** Tested `verify.sh`, confirmation-guarded `destroy.sh`, and `DEMO_WALKTHROUGH.md` with zero lingering cloud spend.
