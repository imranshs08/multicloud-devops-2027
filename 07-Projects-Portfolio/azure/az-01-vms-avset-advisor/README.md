# AZ-1 — Deploy & Manage Azure VMs (Linux & Windows, Availability Set, Backup & Advisor)

> **Target Week:** `W05` (AZ-104 Compute, Disks & Governance) · **Cloud / Stack:** `Azure · Linux/Windows VMs · Availability Set · Managed Disks · Bastion · Recovery Services Vault · Azure Advisor · Terraform` · **Status:** `✅ Shipped` · **Estimated Lab Cost:** `$0.00` (offline mocks) / `< $0.50` (short live lab + `destroy.sh`)

## 1. Executive Overview

This project builds a complete, security-hardened **Azure Virtual Machine lifecycle blueprint** covering **Ubuntu 24.04 Linux** and **Windows Server 2022 Datacenter** VMs placed inside an aligned **2-Fault-Domain / 5-Update-Domain Availability Set (`99.95%` SLA)**. Both VMs deploy with **zero Public IP addresses**, SSH key authentication only on Linux, strict NSG rules denying internet SSH/RDP, and optional **Azure Bastion** access over HTTPS 443.

Production resilience and FinOps governance are baked in from day one: a dedicated `32 GiB` Managed Data Disk (`ReadOnly` caching), Managed Boot Diagnostics for `$0` Serial Console rescue, **Recovery Services Vault** daily VM backups, a gated `CanNotDelete` Resource Lock, **nightly `23:00 IST` Auto-Shutdown** schedules, and automated **Azure Advisor** auditing.

| Pillar | Deliverable | Highlights |
|---|---|---|
| **Arch** | [architecture/diagram.png](architecture/diagram.png) · [architecture/diagram.mmd](architecture/diagram.mmd) · [architecture/ADR.md](architecture/ADR.md) | 1280×720 dark-mode architecture + 4 ADRs (AvSet vs AZs, Zero-PIP + Gated Bastion, Data Disk/Boot Diag/Backup, Auto-Shutdown/Locks/Advisor) |
| **IaC / YAML** | [iac/network.tf](iac/network.tf) · [iac/compute.tf](iac/compute.tf) · [iac/observability.tf](iac/observability.tf) · [iac/tests/az01.tftest.hcl](iac/tests/az01.tftest.hcl) | Pinned `azurerm ~> 4.20`, 2 FD / 5 UD AvSet, Linux + Windows VMs, 32 GiB Data Disk, Recovery Services Vault, Auto-Shutdown, 5 `$0` mock tests |
| **CI / CD** | [cicd/github-actions.yml](cicd/github-actions.yml) | Read-only default `GITHUB_TOKEN`, job-scoped Azure OIDC (`azure/login@v2`), PR `plan` + `trivy` + `terraform test` gate, manual `az01-prod` apply approval |
| **Observability** | [observability/alerts.yaml](observability/alerts.yaml) · [observability/dashboard.json](observability/dashboard.json) · [observability/slo.yaml](observability/slo.yaml) · [observability/RUNBOOK.md](observability/RUNBOOK.md) | KQL alerts (VM Heartbeat, CPU/Mem/Disk saturation, Lock/Backup deletion) + 3 Metric Alerts + 3 SRE outage runbooks |
| **README** | [README.md](README.md) | `$0` mock vs live deploy workflows, FinOps cost table, security controls matrix, 5 senior AZ-104/DevOps interview Q&As |
| **Demo** | [demo/verify.sh](demo/verify.sh) · [demo/destroy.sh](demo/destroy.sh) · [demo/DEMO_WALKTHROUGH.md](demo/DEMO_WALKTHROUGH.md) | Automated AvSet/Zero-PIP/Disk/Backup/Advisor verifier, lock-aware `DESTROY`-guarded teardown, 3-minute demo script |

---

## 2. Architecture Diagram

![AZ-1 Azure VMs, Availability Set, Backup & Advisor Architecture](architecture/diagram.png)

- **Mermaid Source:** [architecture/diagram.mmd](architecture/diagram.mmd)
- **Architecture Decision Records:** [architecture/ADR.md](architecture/ADR.md)

---

## 3. Workflows: Zero-Cost Mock Validation vs. Live Azure Sandbox

### 3.1 Zero-Cost Local Validation & Mock Tests (`$0.00` — No Azure Subscription Needed)

```bash
# Run from 07-Projects-Portfolio/
make check-all PROJECT=azure/az-01-vms-avset-advisor

# Or directly inside iac/
cd 07-Projects-Portfolio/azure/az-01-vms-avset-advisor/iac
terraform fmt -check -recursive
terraform init -backend=false
terraform validate
terraform test
```

### 3.2 Live Azure Sandbox Deployment

```bash
az login
cd 07-Projects-Portfolio/azure/az-01-vms-avset-advisor/iac
cp terraform.tfvars.example terraform.tfvars
# Update ssh_public_key in terraform.tfvars
# For Windows VM too, pass password strictly via env var (never commit):
export TF_VAR_windows_admin_password="<strong-16-char-password>"

terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

### 3.3 Live Verification & Cost-Safe Teardown

```bash
cd 07-Projects-Portfolio/azure/az-01-vms-avset-advisor

# Verify AvSet FD/UD, Zero VM Public IPs, Data Disk, Backup Vault & Azure Advisor
LIVE_VERIFY=true bash demo/verify.sh

# Clean teardown (type DESTROY)
bash demo/destroy.sh
```

---

## 4. FinOps Cost Estimate & Guardrails

| Azure Resource | Lab Sizing | Hourly Est. | Monthly (If Left Running) | FinOps Guardrail |
|---|---|---|---|---|
| **Linux VM (`Standard_B1s`)** | 1 vCPU, 1 GiB RAM | `~$0.010/hr` | `~$7.60/mo` | Nightly `23:00 IST` auto-shutdown |
| **Windows VM (`Standard_B2s`, gated)** | 2 vCPU, 4 GiB RAM | `~$0.042/hr` | `~$30.40/mo` | Auto-shutdown + `deploy_windows_vm = false` toggle |
| **Managed Disks (`StandardSSD_LRS`)** | 2× OS + 1× 32 GiB Data | `~$0.010/hr` | `~$7.20/mo` | `delete_os_disk_on_deletion = true` |
| **Availability Set + NSG + Boot Diag** | 2 FD / 5 UD + Managed SA | `$0.00/hr` | `$0.00/mo` | Free native governance |
| **Recovery Services Vault (LRS)** | 1 protected instance (<50 GiB) | `~$0.007/hr` | `~$5.00/mo` | 7-day lab retention, LRS storage |
| **Azure Bastion (`Basic`, gated)** | Off by default (`false`) | `$0.00` (off) / `$0.19/hr` (on) | `$0.00` (gated) | Keep `enable_bastion = false` when idle! |
| **Total (2-Hour Live Lab + Destroy)** | — | **`~$0.07/hr`** | **`< $0.20` (2h lab)** | Verified by `demo/destroy.sh` |

---

## 5. Security Controls Matrix

| Control | Implementation in `AZ-1` | Automated Gate |
|---|---|---|
| **Zero Public IPs on VMs** | Both Linux & Windows NICs omit `public_ip_address_id` | `az01.tftest.hcl` + `demo/verify.sh` |
| **No Internet SSH / RDP** | NSG allows `:22`/`:3389` strictly from `AzureBastionSubnet` (`/26`); explicit `Deny` from `Internet` | `trivy config` (`0` findings) |
| **Key-Only Linux & Strong Win Auth** | `disable_password_authentication = true`; Windows password sensitive, env-only, validated `>= 14` chars | `az01.tftest.hcl` + `gitleaks` |
| **System-Assigned Managed Identity** | Enabled on both VMs for secretless Azure SDK / Key Vault access | `iac/compute.tf` |
| **Accidental Deletion Protection** | Optional `CanNotDelete` Resource Lock + Recovery Services Vault daily backup | `az01.tftest.hcl` + `observability/RUNBOOK.md` |

---

## 6. Senior-Level AZ-104 & DevOps Interview Q&As

### Q1. Explain Fault Domains vs. Update Domains inside an Azure Availability Set — and why you can't add an existing VM later.
**Model Answer:** A **Fault Domain (FD)** maps to a physical server rack sharing power and top-of-rack networking (up to 3 FDs), protecting against unplanned hardware failures; an **Update Domain (UD)** defines logical groups rebooted sequentially during planned Azure host maintenance (up to 20 UDs). Placing `>= 2` VMs in an Availability Set yields a **99.95% SLA** with managed disks automatically aligned to matching storage fault domains. Because Azure assigns rack placement at initial VM allocation time, an existing standalone VM cannot be moved into an Availability Set in-place — you must recreate the VM from its OS/data disks into the Availability Set.

### Q2. Why does a Stopped VM still bill compute if shut down from inside the OS, whereas Azure Auto-Shutdown stops compute billing?
**Model Answer:** Running `sudo shutdown -h now` inside the guest OS puts the VM in the **`Stopped`** state where Azure still reserves the physical host CPU/RAM capacity and continues billing full compute charges. Azure's **Auto-Shutdown schedule** (`azurerm_dev_test_global_vm_shutdown_schedule`) or `az vm deallocate` transitions the VM to **`Stopped (Deallocated)`**, releasing the underlying compute hardware so compute charges drop to `$0/hr` (only persistent Managed Disks and static Public IPs continue billing).

### Q3. How does Azure Bastion eliminate VM Public IPs, and what subnet constraint trips up engineers during deployment?
**Model Answer:** Azure Bastion acts as a managed, PaaS jump-host deployed inside your VNet that terminates operator browsers over **TLS 443** and proxies SSH (`22`) and RDP (`3389`) strictly over private VNet IPs — allowing every workload VM to run with zero Public IPs and NSGs denying internet SSH/RDP. The classic deployment gotcha is that Bastion strictly requires a dedicated subnet named exactly **`AzureBastionSubnet`** with a minimum prefix of **`/26`** (64 IPs) and a **Standard Static** Public IP.

### Q4. Why should OS disks and application Data Disks use different host caching modes (`ReadWrite` vs `ReadOnly` / `None`)?
**Model Answer:** OS disks perform frequent small random reads and writes during boot and system logging, so **`ReadWrite`** caching improves responsiveness. Database or write-heavy transactional data disks should use **`ReadOnly`** (for read-heavy workloads like SQL data files) or **`None`** (for write-heavy transaction logs), because `ReadWrite` caching on transactional logs risks data inconsistency on unexpected host power loss and can throttle write throughput when cache fills.

### Q5. What happens when an Owner tries to delete a Resource Group protected by a `CanNotDelete` Resource Lock, and how do you handle it safely in Terraform?
**Model Answer:** Azure Resource Locks operate at the control plane **independently of Azure RBAC**, meaning even a **Subscription Owner** receives `ScopeLocked` (HTTP 409) when attempting to delete the locked Resource Group or any child VM/disk. In Terraform, attempting `terraform destroy` while an `azurerm_management_lock` is active will fail — so production pipelines gate the lock behind `var.enable_delete_lock`, requiring an explicit two-step change (remove lock in an approved change window, then destroy) rather than bypassing governance.
