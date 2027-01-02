SHELL := /usr/bin/env bash
.SHELLFLAGS := -eu -o pipefail -c
.DEFAULT_GOAL := help

TEMPLATE_DIR := ../templates/portfolio-project-template
YAMLLINT_CFG := {extends: relaxed, rules: {line-length: {max: 160}, trailing-spaces: enable, new-line-at-end-of-file: enable}}

# Official 18-project registry (ID|PATH|WEEK|CLOUD|TITLE)
define PROJECT_REGISTRY
AWS-1|aws/aws-01-static-site-s3-cloudfront-r53|W16|AWS|Static Site (S3 + CloudFront + Route 53 + ACM)
AWS-2|aws/aws-02-secure-multi-az-vpc-nat-nacl-sg|W17|AWS|Secure Multi-AZ VPC (Subnets + NAT + NACLs + SGs)
AWS-3|aws/aws-03-ec2-alb-asg|W18|AWS|Scalable Web App (EC2 + ALB + Auto Scaling Group)
AWS-4|aws/aws-04-3tier-multi-az-app-rds|W19|AWS|3-Tier Multi-AZ App (EC2 + ALB + RDS + CF + WAF)
AWS-5|aws/aws-05-infra-provisioning-jenkins|W28|AWS|AWS Infra Provisioning (Jenkins + GitHub Actions OIDC)
AWS-6|aws/aws-06-python-docker-cicd-sbom-cosign|W28|AWS|Python Docker CI/CD (SBOM + Cosign + ECR/ECS)
AWS-7|aws/aws-07-eks-terraform-argocd-gitops|W33|AWS|EKS with Terraform + Argo CD GitOps
AWS-8|aws/aws-08-reusable-terraform-modules|W26|AWS|Reusable AWS Terraform Modules
AZ-1|azure/az-01-vms-avset-advisor|W05|Azure|Deploy & Manage Azure VMs (AvSet + Advisor)
AZ-2|azure/az-02-ha-vmss-load-balancer|W05|Azure|HA Web App (VMSS + Azure Load Balancer)
AZ-3|azure/az-03-secure-vnet-global-peering-nsg|W06|Azure|Secure VNet + Global Peering + NSG
AZ-4|azure/az-04-entra-iam-rbac-mfa-keyvault|W04|Azure|Entra IAM, RBAC, MFA & Key Vault
AZ-5|azure/az-05-python-docker-cicd-sbom-cosign|W28|Azure|Python Docker CI/CD (SBOM + Cosign + ACR)
AZ-6|azure/az-06-infra-jenkins-github-actions|W28|Azure|Azure Infra Provisioning (Jenkins + GitHub Actions OIDC)
AZ-7|azure/az-07-aks-terraform-argocd-gitops|W33|Azure|AKS with Terraform + Argo CD GitOps
AZ-8|azure/az-08-reusable-terraform-modules|W26|Azure|Reusable Azure Terraform Modules
CAP-1|capstone/cap-01-genai-rag-sre-runbook-chatbot|W40|Multi-Cloud|GenAI / RAG SRE Runbook Chatbot (Streamlit)
OCP-1|openshift/ocp-01-enterprise-3tier-scc-gitops|W48|OpenShift|Enterprise 3-Tier OpenShift App (SCC + GitOps + Re-encrypt)
endef
export PROJECT_REGISTRY

define SCAFFOLD_STAMP_PY
import pathlib, sys
root, pid, pslug, pweek, pcloud, ptitle = sys.argv[1:7]
for rel in ("README.md", "architecture/ADR.md", "observability/RUNBOOK.md", "demo/DEMO_WALKTHROUGH.md"):
    p = pathlib.Path(root) / rel
    if p.exists():
        txt = p.read_text(encoding="utf-8")
        txt = (txt
            .replace("PROJECT_ID", pid)
            .replace("PROJECT_TITLE", ptitle)
            .replace("PROJECT_WEEK", pweek)
            .replace("PROJECT_CLOUD", pcloud))
        p.write_text(txt, encoding="utf-8")
vars_tf = pathlib.Path(root) / "iac/variables.tf"
if vars_tf.exists():
    txt = vars_tf.read_text(encoding="utf-8")
    txt = txt.replace('default     = "PORTFOLIO-TEMPLATE"', f'default     = "{pid}"')
    txt = txt.replace('default     = "portfolio-demo"', f'default     = "{pslug}"')
    vars_tf.write_text(txt, encoding="utf-8")
tfvars_ex = pathlib.Path(root) / "iac/terraform.tfvars.example"
if tfvars_ex.exists():
    txt = tfvars_ex.read_text(encoding="utf-8")
    txt = txt.replace('project_id   = "AZ-4"', f'project_id   = "{pid}"')
    txt = txt.replace('project_slug = "entra-iam-kv"', f'project_slug = "{pslug}"')
    tfvars_ex.write_text(txt, encoding="utf-8")
endef
export SCAFFOLD_STAMP_PY

define YAML_FALLBACK_PY
import pathlib, sys
root = pathlib.Path(sys.argv[1])
files = [p for p in root.rglob("*") if p.suffix in (".yml", ".yaml") and ".terraform" not in p.parts]
try:
    import yaml
    for f in files:
        list(yaml.safe_load_all(f.read_text(encoding="utf-8")))
    print(f"   Python PyYAML parsed {len(files)} YAML file(s) OK")
except ImportError:
    print("   INFO: PyYAML not installed; install yamllint for full YAML linting")
endef
export YAML_FALLBACK_PY

.PHONY: help doctor list scaffold validate security-scan test-mock check-all

help:
	@echo "07-Projects-Portfolio — Multi-Cloud & DevOps 2027 Helper"
	@echo ""
	@echo "Targets:"
	@echo "  make doctor                          Check WSL CLI tools & show install hints"
	@echo "  make list                            List all 18 official project IDs & paths"
	@echo "  make scaffold ID=AZ-4                Scaffold a project from the 6-pillar template (FORCE=1 to overwrite)"
	@echo "  make validate PROJECT=<path>         Run terraform fmt/validate, yamllint, jq, kubeconform & shellcheck"
	@echo "  make security-scan PROJECT=<path>    Run tflint, trivy config, hadolint & gitleaks"
	@echo "  make test-mock PROJECT=<path>        Run zero-cost terraform test suite"
	@echo "  make check-all PROJECT=<path>        Run validate + security-scan + test-mock"
	@echo ""
	@echo "Tip: Validate the starter template directly via:"
	@echo "  make validate PROJECT=../templates/portfolio-project-template"

list:
	@printf "%-7s %-5s %-11s %-48s %s\n" "ID" "WEEK" "CLOUD" "PATH" "STATE"
	@printf "%-7s %-5s %-11s %-48s %s\n" "-------" "-----" "-----------" "------------------------------------------------" "----------"
	@while IFS='|' read -r id path wk cloud title; do \
		[[ -z "$$id" ]] && continue; \
		state="planned"; \
		[[ -d "$$path" ]] && state="scaffolded"; \
		printf "%-7s %-5s %-11s %-48s %s\n" "$$id" "$$wk" "$$cloud" "$$path" "$$state"; \
	done <<< "$$PROJECT_REGISTRY"

doctor:
	@echo "=== WSL Ubuntu Portfolio Toolchain Doctor ==="
	@missing=0; total=0; \
	check_tool() { \
		local bin="$$1" hint="$$2"; \
		total=$$((total + 1)); \
		if command -v "$$bin" >/dev/null 2>&1; then \
			ver="$$($$bin --version 2>/dev/null | head -n 1 || $$bin version 2>/dev/null | head -n 1 || echo installed)"; \
			printf "  [OK]      %-13s %s\n" "$$bin" "$$ver"; \
		else \
			missing=$$((missing + 1)); \
			printf "  [MISSING] %-13s Install: %s\n" "$$bin" "$$hint"; \
		fi; \
	}; \
	check_tool "terraform"   "https://developer.hashicorp.com/terraform/install (apt HashiCorp repo)"; \
	check_tool "tflint"      "curl -s https://raw.githubusercontent.com/terraform-linters/tflint/master/install_linux.sh | bash"; \
	check_tool "trivy"       "sudo apt-get install -y trivy (Aqua apt repo)"; \
	check_tool "kubeconform" "curl -sSL https://github.com/yannh/kubeconform/releases/latest/download/kubeconform-linux-amd64.tar.gz | sudo tar -xz -C /usr/local/bin kubeconform"; \
	check_tool "hadolint"    "sudo curl -sSLo /usr/local/bin/hadolint https://github.com/hadolint/hadolint/releases/latest/download/hadolint-Linux-x86_64 && sudo chmod +x /usr/local/bin/hadolint"; \
	check_tool "yamllint"    "sudo apt-get update && sudo apt-get install -y yamllint"; \
	check_tool "gitleaks"    "https://github.com/gitleaks/gitleaks/releases (extract gitleaks to /usr/local/bin)"; \
	check_tool "shellcheck"  "sudo apt-get update && sudo apt-get install -y shellcheck"; \
	echo ""; \
	echo "Summary: $$((total - missing))/$$total required CLI tools ready."; \
	if [[ "$$missing" -gt 0 && "$${STRICT:-0}" == "1" ]]; then \
		echo "ERROR: STRICT=1 set and $$missing tool(s) missing." >&2; \
		exit 1; \
	fi

scaffold:
	@if [[ -z "$${ID:-}" ]]; then \
		echo "ERROR: Missing ID. Usage: make scaffold ID=AZ-4" >&2; \
		exit 1; \
	fi
	@entry="$$(printf '%s\n' "$$PROJECT_REGISTRY" | awk -F'|' -v target="$$ID" '$$1 == target { print; exit }')"; \
	if [[ -z "$$entry" ]]; then \
		echo "ERROR: Unknown project ID '$$ID'. Run 'make list' to see all 18 valid IDs." >&2; \
		exit 1; \
	fi; \
	IFS='|' read -r pid ppath pweek pcloud ptitle <<< "$$entry"; \
	pslug="$$(basename "$$ppath")"; \
	if [[ -d "$$ppath" && "$${FORCE:-0}" != "1" ]]; then \
		echo "ERROR: '$$ppath' already exists. Pass FORCE=1 to overwrite." >&2; \
		exit 1; \
	fi; \
	if [[ ! -d "$(TEMPLATE_DIR)" ]]; then \
		echo "ERROR: Template directory not found at $(TEMPLATE_DIR)" >&2; \
		exit 1; \
	fi; \
	mkdir -p "$$ppath"; \
	cp -R "$(TEMPLATE_DIR)/." "$$ppath/"; \
	chmod +x "$$ppath/demo/verify.sh" "$$ppath/demo/destroy.sh"; \
	python3 -c "$$SCAFFOLD_STAMP_PY" "$$ppath" "$$pid" "$$pslug" "$$pweek" "$$pcloud" "$$ptitle"; \
	echo "SUCCESS: Scaffolded $$pid -> $$ppath"; \
	echo "Next steps:"; \
	echo "  1. make validate PROJECT=$$ppath"; \
	echo "  2. make test-mock PROJECT=$$ppath"; \
	echo "  3. make security-scan PROJECT=$$ppath"; \
	echo "  4. Update 07-Projects-Portfolio/README.md row for $$pid to link $$ppath/README.md"

validate:
	@if [[ -z "$${PROJECT:-}" || ! -d "$${PROJECT:-}" ]]; then \
		echo "ERROR: Set PROJECT=<folder>. Example: make validate PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault" >&2; \
		exit 1; \
	fi
	@echo "=== [validate] Target: $(PROJECT) ==="
	@if [[ -d "$(PROJECT)/iac" ]] && compgen -G "$(PROJECT)/iac/*.tf" >/dev/null; then \
		command -v terraform >/dev/null || { echo "ERROR: terraform not installed (run make doctor)" >&2; exit 1; }; \
		echo "-> terraform fmt -check -recursive"; \
		terraform fmt -check -recursive "$(PROJECT)/iac"; \
		echo "-> terraform init -backend=false & terraform validate"; \
		(cd "$(PROJECT)/iac" && terraform init -backend=false -input=false >/dev/null && terraform validate); \
	else \
		echo "-> No Terraform files found under $(PROJECT)/iac; skipping terraform checks."; \
	fi
	@if command -v yamllint >/dev/null 2>&1; then \
		mapfile -t yaml_files < <(find "$(PROJECT)" -type f \( -name "*.yml" -o -name "*.yaml" \) ! -path "*/.terraform/*"); \
		if [[ "$${#yaml_files[@]}" -gt 0 ]]; then \
			echo "-> yamllint ($${#yaml_files[@]} file(s))"; \
			yamllint -d "$(YAMLLINT_CFG)" "$${yaml_files[@]}"; \
		fi; \
	else \
		echo "-> WARN: yamllint not installed (run make doctor); falling back to Python YAML parse"; \
		python3 -c "$$YAML_FALLBACK_PY" "$(PROJECT)"; \
	fi
	@mapfile -t json_files < <(find "$(PROJECT)" -type f -name "*.json" ! -path "*/.terraform/*"); \
	if [[ "$${#json_files[@]}" -gt 0 ]]; then \
		echo "-> Validating $${#json_files[@]} JSON file(s)"; \
		for jf in "$${json_files[@]}"; do \
			python3 -m json.tool "$$jf" >/dev/null; \
		done; \
	fi
	@if command -v kubeconform >/dev/null 2>&1; then \
		mapfile -t k8s_files < <(grep -rlE "^apiVersion:" "$(PROJECT)" --include="*.yaml" --include="*.yml" 2>/dev/null || true); \
		if [[ "$${#k8s_files[@]}" -gt 0 ]]; then \
			echo "-> kubeconform ($${#k8s_files[@]} K8s/CRD manifest(s))"; \
			kubeconform -strict -ignore-missing-schemas -summary "$${k8s_files[@]}"; \
		fi; \
	else \
		echo "-> WARN: kubeconform not installed (run make doctor); skipping K8s schema check."; \
	fi
	@if command -v shellcheck >/dev/null 2>&1; then \
		mapfile -t sh_files < <(find "$(PROJECT)" -type f -name "*.sh" ! -path "*/.terraform/*"); \
		if [[ "$${#sh_files[@]}" -gt 0 ]]; then \
			echo "-> shellcheck ($${#sh_files[@]} script(s))"; \
			shellcheck "$${sh_files[@]}"; \
		fi; \
	else \
		echo "-> WARN: shellcheck not installed (run make doctor); running bash -n syntax check"; \
		while IFS= read -r sf; do \
			bash -n "$$sf"; \
		done < <(find "$(PROJECT)" -type f -name "*.sh" ! -path "*/.terraform/*"); \
	fi
	@echo "PASS: validate complete for $(PROJECT)"

security-scan:
	@if [[ -z "$${PROJECT:-}" || ! -d "$${PROJECT:-}" ]]; then \
		echo "ERROR: Set PROJECT=<folder>. Example: make security-scan PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault" >&2; \
		exit 1; \
	fi
	@echo "=== [security-scan] Target: $(PROJECT) ==="
	@if [[ -d "$(PROJECT)/iac" ]] && compgen -G "$(PROJECT)/iac/*.tf" >/dev/null; then \
		if command -v tflint >/dev/null 2>&1; then \
			echo "-> tflint"; \
			(cd "$(PROJECT)/iac" && tflint --init >/dev/null 2>&1 || true; tflint); \
		else \
			echo "-> WARN: tflint not installed (run make doctor); skipping tflint."; \
		fi; \
	fi
	@if command -v trivy >/dev/null 2>&1; then \
		echo "-> trivy config (HIGH,CRITICAL)"; \
		trivy config --severity HIGH,CRITICAL --exit-code 1 "$(PROJECT)"; \
	else \
		echo "-> WARN: trivy not installed (run make doctor); skipping trivy config."; \
	fi
	@mapfile -t dockerfiles < <(find "$(PROJECT)" -type f -name "Dockerfile*" ! -path "*/.terraform/*"); \
	if [[ "$${#dockerfiles[@]}" -gt 0 ]]; then \
		if command -v hadolint >/dev/null 2>&1; then \
			echo "-> hadolint ($${#dockerfiles[@]} Dockerfile(s))"; \
			hadolint "$${dockerfiles[@]}"; \
		else \
			echo "-> WARN: hadolint not installed (run make doctor); skipping Dockerfile lint."; \
		fi; \
	fi
	@if command -v gitleaks >/dev/null 2>&1; then \
		echo "-> gitleaks secret scan"; \
		gitleaks detect --no-git --source "$(PROJECT)" --redact; \
	else \
		echo "-> WARN: gitleaks not installed (run make doctor); skipping secret scan."; \
	fi
	@echo "PASS: security-scan complete for $(PROJECT)"

test-mock:
	@if [[ -z "$${PROJECT:-}" || ! -d "$${PROJECT:-}" ]]; then \
		echo "ERROR: Set PROJECT=<folder>. Example: make test-mock PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault" >&2; \
		exit 1; \
	fi
	@if [[ ! -d "$(PROJECT)/iac" ]]; then \
		echo "ERROR: No iac/ directory found under $(PROJECT)" >&2; \
		exit 1; \
	fi
	@echo "=== [test-mock] Running zero-cost terraform test in $(PROJECT)/iac ==="
	@cd "$(PROJECT)/iac" && terraform init -backend=false -input=false >/dev/null && terraform test
	@echo "PASS: test-mock complete for $(PROJECT)"

check-all: validate security-scan test-mock
