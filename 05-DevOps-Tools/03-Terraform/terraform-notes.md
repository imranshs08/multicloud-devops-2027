# Terraform (IaC, Remote State, Locking, Modules & `import`) — Deep Field Manual

> **Weeks:** `W25–W26` (40h) · **Domain:** IaC & Config / Multi-Cloud Infrastructure as Code

### Definition & Analogy
**Terraform** is a declarative **Infrastructure-as-Code** engine (`HCL`) that turns desired infrastructure graphs into real cloud API calls via providers (`aws`, `azurerm`, `kubernetes`). **Analogy:** **Architect's blueprint (`*.tf`) + live building ledger (`terraform.tfstate`)** — before swinging a hammer, `terraform plan` shows the exact diff (`+ create`, `~ update`, `- destroy`).

![Terraform Workflow, Remote State Locking & Modules](images/terraform-state-workflow.png)

### Production Remote State Backend (`S3` Native Lock + Encryption!)
```hcl
terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = { source = "hashicorp/aws", version = "~> 5.80" }
  }
  backend "s3" {
    bucket       = "org-tfstate-prod"
    key          = "network/vpc/terraform.tfstate"
    region       = "ap-south-1"
    encrypt      = true
    use_lockfile = true   # Native S3 locking (TF 1.10+; DynamoDB optional on older TF!)
  }
}

resource "aws_subnet" "app" {
  for_each          = { a = "10.10.4.0/22", b = "10.10.8.0/22" }
  vpc_id            = aws_vpc.main.id
  cidr_block        = each.value
  availability_zone = "ap-south-1${each.key}"
  lifecycle { prevent_destroy = true }
}
```
```bash
terraform fmt -check -recursive && terraform validate
tflint && checkov -d .                         # Static lint + security policy gate!
terraform plan -out=tfplan && terraform apply tfplan
terraform state list                           # Inspect tracked resources
```

### Multi-Cloud & Safety Rules
- **Folders > Workspaces for Prod:** Separate AWS accounts / Azure subscriptions / state files per environment (`envs/dev`, `envs/prod`) limit blast radius far better than workspaces!
- **Never Commit `.tfstate`:** State stores RDS passwords, keys, and tokens in **plaintext** — encrypt in S3/Azure Blob with versioning + strict IAM/RBAC!
- **Azure Backend:** Uses Storage Account Blob container (native blob lease locking built in!).

### 2 Real-World Incident Playbooks
1. **Deleting One Element in `count` List Nearly Destroyed 4 Production Subnets:** Switched from `count` to **`for_each`** + added `moved {}` blocks so Terraform renamed state addresses with **0 destroys / 0 downtime**!
2. **State Lock Stuck After Killed CI Runner:** Confirmed zero running pipelines, verified lock ID, ran **`terraform force-unlock <LOCK_ID>`**, and re-ran `terraform plan` to confirm clean state.

### 6 Senior 5-YOE Interview Q&As
1. **Why is `for_each` safer than `count` for production lists?** `count` indexes by integer (`[0],[1],[2]`) — removing item `0` shifts every index and forces destroy/recreate! `for_each` keys by stable map name, touching *only* the changed item.
2. **How do you safely refactor a resource into a module without destroying it?** Use **`moved { from = aws_vpc.main  to = module.vpc.aws_vpc.main }`** (or `terraform state mv`) and verify `0 to destroy` in `plan`!
3. **Why must `.tfstate` never live in Git?** Contains plaintext secrets (even marked `sensitive = true`), causes merge conflicts, and lacks concurrency locking.
4. **How do you detect and handle cloud console drift?** Run scheduled **`terraform plan -detailed-exitcode`** (`exit 2` = drift!) in CI — reconcile via PR (update code or re-apply), never silent cron applies!
5. **`terraform import` vs `import {}` block?** Declarative **`import {}`** blocks (TF 1.5+) are PR-reviewable, repeatable, and work directly with `-generate-config-out`!
6. **How do you protect a production RDS database from an accidental `destroy`?** Combine **`lifecycle { prevent_destroy = true }`**, IAM deny-delete guards, DB deletion protection, and separate state files!
