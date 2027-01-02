# AZ-2 — High-Availability Linux VMSS + Zone-Redundant Standard Load Balancer & NAT Gateway

> **Target Week:** `W05` (AZ-104 Compute & Load Balancing) · **Cloud / Stack:** `Azure · Standard LB · Linux VMSS · NAT Gateway · Autoscale · Log Analytics · Terraform` · **Status:** `✅ Shipped` · **Estimated Lab Cost:** `$0.00` (offline mocks) / `< $1.00` (short 1–2h live demo + `destroy.sh`)

## 1. Executive Overview

This project delivers a production-hardened, **Zone-Redundant High-Availability Web Tier** on Azure spanning **Availability Zones 1, 2, and 3**. External HTTP traffic enters exclusively through a **99.99% SLA Standard Public Load Balancer** backed by `/healthz` probes, targeting **private-only Ubuntu 24.04 VMSS instances** (zero instance Public IPs, SSH password auth disabled, inbound port 22 denied by NSG).

All outbound internet traffic (for `cloud-init` Nginx installation and OS security patches) egresses deterministically through a dedicated **Azure NAT Gateway** (`disable_outbound_snat = true` on the LB rule), completely eliminating SNAT port exhaustion and honoring Azure's deprecation of Default Outbound Access. Rolling upgrades, `ApplicationHealthLinux`, Automatic Instance Repairs, and asymmetric CPU Autoscale (`min 2 / max 5`) provide self-healing, zero-downtime elasticity.

| Pillar | Deliverable | Highlights |
|---|---|---|
| **Arch** | [architecture/diagram.png](architecture/diagram.png) · [architecture/diagram.mmd](architecture/diagram.mmd) · [architecture/ADR.md](architecture/ADR.md) | 1280×720 dark-mode topology + 4 ADRs (Standard LB vs Basic/AppGW, NAT Gateway vs LB Outbound Rules, Uniform Rolling + Auto-Repair, Zero-PIP IMDS Nginx) |
| **IaC / YAML** | [iac/network.tf](iac/network.tf) · [iac/loadbalancer.tf](iac/loadbalancer.tf) · [iac/vmss.tf](iac/vmss.tf) · [iac/observability.tf](iac/observability.tf) · [iac/cloud-init.yaml](iac/cloud-init.yaml) · [iac/tests/az02.tftest.hcl](iac/tests/az02.tftest.hcl) | Pinned `azurerm ~> 4.20`, 3-zone `zone_balance = true`, NAT Gateway, Rolling Upgrades, Autoscale (`2–5`), 4 Metric Alerts, 5 `$0` mock tests |
| **CI / CD** | [cicd/github-actions.yml](cicd/github-actions.yml) | Read-only default `GITHUB_TOKEN`, job-scoped Azure OIDC (`azure/login@v2`), PR `plan` + `trivy` + `terraform test` gate, manual `az02-prod` apply approval |
| **Observability** | [observability/alerts.yaml](observability/alerts.yaml) · [observability/dashboard.json](observability/dashboard.json) · [observability/slo.yaml](observability/slo.yaml) · [observability/RUNBOOK.md](observability/RUNBOOK.md) | KQL queries for LB `DipAvailability`, NAT SNAT exhaustion, Autoscale Activity Logs + 3 production outage runbooks |
| **README** | [README.md](README.md) | `$0` mock vs live deploy workflows, realistic FinOps hourly breakdown, security controls table, 5 senior AZ-104/DevOps Q&As |
| **Demo** | [demo/verify.sh](demo/verify.sh) · [demo/destroy.sh](demo/destroy.sh) · [demo/DEMO_WALKTHROUGH.md](demo/DEMO_WALKTHROUGH.md) | 10× LB curl distribution test, `/healthz` check, zero-PIP & NAT verification, optional CPU stress test, `DESTROY`-guarded teardown |

---

## 2. Architecture Diagram

![AZ-2 Zone-Redundant HA VMSS + Standard Load Balancer & NAT Gateway Architecture](architecture/diagram.png)

- **Mermaid Source:** [architecture/diagram.mmd](architecture/diagram.mmd)
- **Architecture Decision Records:** [architecture/ADR.md](architecture/ADR.md)

---

## 3. Workflows: Zero-Cost Mock Validation vs. Live Azure Lab

### 3.1 Zero-Cost Local Validation & Mock Tests (`$0.00` — No Azure Subscription Required)

```bash
# Run from 07-Projects-Portfolio/
make check-all PROJECT=azure/az-02-ha-vmss-load-balancer

# Or directly inside iac/
cd 07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer/iac
terraform fmt -check -recursive
terraform init -backend=false
terraform validate
terraform test
```

### 3.2 Live Azure Sandbox Deployment

**Prerequisites:** Azure CLI (`az login`), Terraform `>= 1.10.0`, an OpenSSH public key (`~/.ssh/id_ed25519.pub`), and a zone-enabled Azure region (`eastus`, `eastus2`, `westeurope`, `centralindia`).

```bash
cd 07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer/iac
cp terraform.tfvars.example terraform.tfvars
# Edit terraform.tfvars:
#   - Set allowed_http_cidrs = ["<your-public-ip>/32"]
#   - Paste your ~/.ssh/id_ed25519.pub into ssh_public_key

terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

### 3.3 Live Verification & Immediate Teardown

```bash
cd 07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer

# 10x LB curl proof across zones + /healthz + 0 VMSS Public IPs + NAT + Autoscale check
LIVE_VERIFY=true bash demo/verify.sh

# Mandatory FinOps teardown immediately after demo (type DESTROY)
bash demo/destroy.sh
```

---

## 4. FinOps Cost Estimate & Guardrails

> **FinOps Warning:** Azure NAT Gateway (`~$0.045/hr`) and Standard Load Balancer (`~$0.025/hr`) bill by the hour even when idle. Running `bash demo/destroy.sh` immediately after your 1–2 hour lab keeps total spend **under `$0.25–$1.00`**, whereas leaving the stack running 24/7 for a full month costs `~$70/mo`.

| Azure Resource | Lab Sizing | Hourly Est. | If Left Running (30d) | Guardrail |
|---|---|---|---|---|
| **Linux VMSS (`Standard_B1s` × 2)** | 1 vCPU, 1 GiB RAM × 2 instances | `~$0.021/hr` | `~$15.20/mo` | Autoscale capped at `max = 5` |
| **OS Disks (`StandardSSD_LRS` 30 GiB × 2)** | E4 managed disks | `~$0.007/hr` | `~$4.80/mo` | Deleted automatically with VMSS |
| **Standard Public Load Balancer** | 1 rule (`<= 5` rules base rate) | `~$0.025/hr` | `~$18.25/mo` | Tear down right after `verify.sh` |
| **Azure NAT Gateway** | 1 gateway + data processed | `~$0.045/hr` | `~$32.85/mo` | Largest idle cost — destroy promptly! |
| **Standard Static Public IPs (×2)** | LB PIP (zone-redundant) + NAT PIP | `~$0.010/hr` | `~$7.30/mo` | `destroy.sh` audits for orphan PIPs |
| **Log Analytics + 4 Metric Alerts** | 30d retention, 4 standard alerts | `<$0.002/hr` | `~$0.60/mo` | 30d cap + 5 mandatory FinOps tags |
| **Total (2-Hour Live Demo + Destroy)** | — | **`~$0.11/hr`** | **`< $0.25` (2h lab)** | Verified by `demo/destroy.sh` |

---

## 5. Security Controls Matrix

| Control | Implementation in `AZ-2` | Automated Verification |
|---|---|---|
| **Zero Public IPs on Compute** | VMSS NIC `ip_configuration` omits `public_ip_address`; private subnet `10.20.1.0/24` only | `az02.tftest.hcl` + `az vmss list-instance-public-ips` |
| **Strict NSG Perimeter** | Allows `:80` strictly from `AzureLoadBalancer` & `var.allowed_http_cidrs` (rejects `0.0.0.0/0`); explicit `Deny` on `:22` | `trivy config` (`0` findings) + `az02.tftest.hcl` |
| **Hardened SSH & Identity** | `disable_password_authentication = true`, OpenSSH key required, `SystemAssigned` Managed Identity | `az02.tftest.hcl` + `variables.tf` validation |
| **Clean Egress Isolation** | `disable_outbound_snat = true` on LB rule; outbound egress exclusively via Azure NAT Gateway | `az02.tftest.hcl` + `demo/verify.sh` |
| **Zero Static CI/CD Secrets** | GitHub OIDC (`azure/login@v2`) with job-scoped `id-token: write` & read-only top-level `GITHUB_TOKEN` | `gitleaks` + `cicd/github-actions.yml` |

---

## 6. Senior-Level AZ-104 & DevOps Interview Q&As

### Q1. Why must production workloads use Azure Standard Load Balancer instead of Basic Load Balancer?
**Model Answer:** Azure retired Basic Load Balancer on September 30, 2025, and even historically it lacked an SLA, did not support Availability Zones, was open-by-default without requiring explicit NSG allow rules, and exposed no multi-dimensional `DipAvailability`/`VipAvailability` metrics. Standard Load Balancer delivers a 99.99% SLA, supports zone-redundant frontends across Availability Zones 1–3, enforces a secure-by-default posture requiring explicit NSG rules (including the `AzureLoadBalancer` tag), and scales cleanly up to 1,000 backend instances. Pairing Standard LB with a Zone-Redundant Standard Static Public IP ensures ingress survives a complete datacenter zone outage.

### Q2. Why does Azure NAT Gateway solve SNAT port exhaustion better than Load Balancer Outbound Rules?
**Model Answer:** Load Balancer Outbound Rules pre-allocate fixed static blocks of SNAT ports per backend VM (defaulting to as few as 1,024 ports per instance), so a single busy VM making bursty outbound calls can exhaust its quota while sibling VMs sit idle, and scaling out a VMSS forces smaller port blocks per instance. Azure NAT Gateway allocates up to **64,512 SNAT ports per Public IP dynamically on demand** across all VMs in the attached subnet, supports scaling up to 16 Public IPs (>1 million ports), and decouples outbound egress from inbound Load Balancer rules (`disable_outbound_snat = true`). It also aligns with Azure's deprecation of Default Outbound Access for new VNets.

### Q3. Compare VMSS Uniform vs. Flexible Orchestration Modes — when do you choose each?
**Model Answer:** **Uniform** orchestration manages homogeneous stateless instances as a single scale-set resource with native `rolling_upgrade_policy`, `zone_balance = true`, and tightly coupled VM profiles — making it clean and predictable for classic stateless web tiers up to 1,000 identical instances. **Flexible** orchestration (Microsoft's default for modern workloads) manages standard Azure VMs inside the scale set with individual NICs, supports mixing Spot and On-Demand SKUs or multiple VM sizes, handles up to 1,000+ instances across fault domains, and integrates cleanly with high-availability stateful or heterogeneous clusters. For a homogeneous Nginx lab showcasing Rolling Upgrades and `zone_balance`, Uniform keeps Terraform concise while Flexible is preferred when mixing Spot/On-Demand capacity.

### Q4. What is the difference between a Load Balancer Health Probe and the VMSS `ApplicationHealthLinux` Extension?
**Model Answer:** The **Load Balancer Health Probe** runs from Azure's host network (`168.63.129.16`) to decide **traffic routing** — if an instance fails `/healthz` for 2 consecutive 5-second probes, the LB immediately stops sending new client connections to that instance without terminating it. The **`ApplicationHealthLinux` extension** runs inside the guest VM and reports application health directly to the **VMSS control plane**, enabling **Rolling Upgrades** to pause if newly upgraded instances come up unhealthy and enabling **Automatic Instance Repairs** to automatically delete and recreate unhealthy instances after the 10-minute grace period. Using both together provides fast traffic isolation plus automated self-healing.

### Q5. How do `rolling_upgrade_policy` batch percentages and pause timers protect availability during VMSS OS updates?
**Model Answer:** With `max_batch_instance_percent = 20`, `max_unhealthy_instance_percent = 20`, and `pause_time_between_batches = "PT30S"`, Azure upgrades at most 20% of the scale set at a time (minimum 1 instance) across zones (`cross_zone_upgrades_enabled = true`), keeping at least 80% of instances serving live traffic. After each batch completes, Azure waits 30 seconds and checks `/healthz` via the Load Balancer probe and `ApplicationHealthLinux`; if unhealthy instances exceed 20%, the rolling upgrade automatically halts before taking down the remaining fleet. This turns OS patching and image rollouts into controlled, blast-radius-bounded operations.
