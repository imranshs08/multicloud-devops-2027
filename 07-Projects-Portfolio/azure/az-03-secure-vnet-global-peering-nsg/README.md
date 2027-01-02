# AZ-3 — Secure Multi-Region Hub-Spoke VNet, Global Peering & Zero-Trust NSGs

> **Week Target:** `W06` · **Certification Alignment:** `AZ-104 (Configure & Manage Virtual Networking — 20%)`  
> **6-Pillar Standard:** `Arch ☑ · IaC/YAML ☑ · CI/CD ☑ · Obs ☑ · README ☑ · Demo ☑`

---

## 1. Executive Overview

Enterprise Azure workloads cannot live inside a flat single VNet with default `AllowVnetInBound` rules. **AZ-3** builds a production-grade **Multi-Region Hub-and-Spoke network topology** spanning **`eastus` (Primary)** and **`westus2` (DR)** using **non-overlapping RFC1918 CIDRs** (`10.30.0.0/16`, `10.31.0.0/16`, `10.32.0.0/16`), **Bi-Directional Local & Global VNet Peering**, **Application Security Groups (ASGs)**, **Zero-Trust NSGs** with explicit `DenyAllInbound` (`4096`), **reciprocal User-Defined Routes (UDRs)** through a central Hub inspection hop (`10.30.1.4`), an optional **Azure NAT Gateway**, **cross-region Private DNS (`internal.az03.corp`)**, and **Azure Monitor drift alerts**.

![AZ-3 Secure Multi-Region Hub-Spoke Architecture](architecture/diagram.png)

- 📐 **Architecture Decisions:** [architecture/ADR.md](architecture/ADR.md) · [Mermaid Source](architecture/diagram.mmd)
- 🏗️ **Terraform IaC & `$0` Mock Tests:** [iac/main.tf](iac/main.tf) · [iac/tests/main.tftest.hcl](iac/tests/main.tftest.hcl)
- 🤖 **OIDC CI/CD Pipeline:** [cicd/github-actions.yml](cicd/github-actions.yml)
- 📡 **Observability & Incident Runbook:** [observability/alerts.yaml](observability/alerts.yaml) · [observability/RUNBOOK.md](observability/RUNBOOK.md)
- 🧪 **Demo & Cleanup Scripts:** [demo/verify.sh](demo/verify.sh) · [demo/destroy.sh](demo/destroy.sh) · [demo/DEMO_WALKTHROUGH.md](demo/DEMO_WALKTHROUGH.md)

---

## 2. CIDR Allocation & Micro-Segmentation Plan

| VNet | Region | VNet CIDR | Subnet | Subnet CIDR | Security / Routing Controls |
|---|---|---|---|---|---|
| **Hub** | `eastus` | `10.30.0.0/16` | `AzureBastionSubnet` | `10.30.0.0/26` | Exact `/26` minimum; zero VM public IPs |
| **Hub** | `eastus` | `10.30.0.0/16` | `snet-nva-inspection` | `10.30.1.0/24` | Central Firewall / NVA next-hop (`10.30.1.4`) |
| **Hub** | `eastus` | `10.30.0.0/16` | `snet-shared-services` | `10.30.2.0/24` | `asg-hub-ops`, SSH strictly from Bastion `/26`, NAT GW |
| **Spoke-App** | `eastus` | `10.31.0.0/16` | `snet-web` | `10.31.1.0/24` | `asg-web`, HTTPS `443` only + `DenyAllInbound (4096)` |
| **Spoke-App** | `eastus` | `10.31.0.0/16` | `snet-app` | `10.31.2.0/24` | `asg-app`, TCP `8080` strictly from `asg-web` + DR App |
| **Spoke-App** | `eastus` | `10.31.0.0/16` | `snet-data` | `10.31.3.0/24` | `asg-data`, TCP `5432` strictly from `asg-app` (blocks Web→DB) |
| **Spoke-DR** | `westus2` | `10.32.0.0/16` | `snet-dr-app` | `10.32.1.0/24` | Global Peering + reciprocal UDR (`10.31.0.0/16 -> 10.30.1.4`) |
| **Spoke-DR** | `westus2` | `10.32.0.0/16` | `snet-dr-data` | `10.32.2.0/24` | Replication TCP `5432` from `10.31.3.0/24` + `snet-dr-app` |

---

## 3. Quick Start — `$0` Local Validation vs. Live Azure Deploy

### Option A: Zero-Cost Local Validation (`$0` Spend)
```bash
# Run full portfolio CI checks (fmt, validate, 6 mock tests, Trivy, Gitleaks, YAML, shellcheck)
make -C 07-Projects-Portfolio check-all PROJECT=azure/az-03-secure-vnet-global-peering-nsg

# Run offline verification script
bash 07-Projects-Portfolio/azure/az-03-secure-vnet-global-peering-nsg/demo/verify.sh
```

### Option B: Ephemeral Live Azure Lab (`<$0.25` for a 30-Minute Session)
```bash
cd 07-Projects-Portfolio/azure/az-03-secure-vnet-global-peering-nsg/iac
cp terraform.tfvars.example terraform.tfvars   # set enable_nat_gateway = false for $0 static lab
az login --use-device-code
terraform init && terraform apply
VERIFY_LIVE=true bash ../demo/verify.sh
bash ../demo/destroy.sh                        # mandatory teardown!
```

---

## 4. FinOps Cost Estimate

| Resource | SKU / Config | Idle Lab Cost (30 min) | Monthly Continuous Cost | FinOps Guardrail |
|---|---|---|---|---|
| 3 VNets + 8 Subnets + 6 NSGs + 4 ASGs + 2 UDRs | Standard | **`$0.00`** | **`$0.00`** | Native Azure SDN control plane is free |
| Local & Global VNet Peering (`eastus` ↔ `westus2`) | Pay-per-GB | **`$0.00`** | `~$0.035/GB` cross-region | Zero idle hourly fee (saves `$280+/mo` vs. VPN Gateways) |
| Azure Private DNS Zone (`internal.az03.corp`) | 1 Zone | `<$0.01` | `~$0.50/mo` | Eliminates custom DNS VMs |
| Azure NAT Gateway + Standard Static PIP *(Optional)* | Standard | `~$0.03` | `~$36/mo` (`$0.045/hr`) | Toggle `enable_nat_gateway = false` for `$0` lab |
| Log Analytics Workspace + Activity Alerts | `PerGB2018` (30d) | **`$0.00`** | `<$1/mo` (5 GB/mo free) | 30-day retention cap |
| **Total Ephemeral Demo Footprint** | **Destroyed after demo** | **`<$0.05`** | **`~$37/mo` if left running** | Always run `demo/destroy.sh` |

---

## 5. Security Controls Matrix

| Control | Implementation | Verification |
|---|---|---|
| **Zero Public SSH / RDP** | `AzureBastionSubnet` (`/26`) reserved; zero `22`/`3389` rules from `0.0.0.0/0` or `Internet` | `terraform test` (`zero_public_ssh_rdp_and_explicit_deny_all`) + `verify.sh` |
| **Micro-Segmentation (Zero Lateral Movement)** | `asg-web -> asg-app:8080`, `asg-app -> asg-data:5432`, explicit `DenyAllInbound (4096)` overrides Azure's default `AllowVnetInBound (65000)` | `iac/main.tf` + `trivy config` |
| **Non-Transitive Transit Inspection** | `allow_forwarded_traffic = true` on all 4 peerings + reciprocal UDRs (`VirtualAppliance 10.30.1.4`) + `bgp_route_propagation_enabled = false` | `terraform test` (`reciprocal_udrs_and_private_dns_links`) |
| **Keyless CI/CD & Remote State** | GitHub Actions OIDC (`id-token: write` scoped to cloud job only) + `use_azuread_auth = true` Azure Blob lease locking | `cicd/github-actions.yml` + `iac/backend.tf.example` |
| **Real-Time Drift Detection** | Azure Monitor Activity Log alerts on NSG rule writes, VNet peering deletes, and UDR modifications | `iac/main.tf` + `observability/alerts.yaml` |

---

## 6. Five Senior AZ-104 / DevOps Interview Q&As

1. **Q: If Spoke-A peers with Hub and Hub peers with Spoke-B, can Spoke-A reach Spoke-B by default?**  
   **A:** No — Azure VNet peering is strictly **non-transitive**. Packets from Spoke-A (`10.31.0.0/16`) destined for Spoke-B (`10.32.0.0/16`) have no system route across Hub. To enable hub-inspected transit without building an $O(N^2)$ full mesh, you must (1) set `allow_forwarded_traffic = true` on the peering links, (2) attach **reciprocal User-Defined Routes (UDRs)** on both spokes pointing the remote spoke CIDR to a Hub NVA/Azure Firewall (`VirtualAppliance 10.30.1.4`), and (3) enable IP forwarding on the NVA NIC so return traffic follows the symmetric path.

2. **Q: Why override Azure's default `AllowVnetInBound` (priority `65000`) with an explicit `DenyAllInbound` at priority `4096`?**  
   **A:** By default, Azure's built-in rule `AllowVnetInBound` (`65000`) allows **all ports and protocols** between every subnet in the VNet and across every peered VNet. If a web server in `snet-web` is compromised, an attacker can directly probe `snet-data:5432` or DR subnets unless you block lateral movement. Placing `DenyAllInbound` at priority `4096` converts every subnet NSG into a strict zero-trust allowlist where only explicitly permitted ASG/CIDR flows (`asg-web -> asg-app:8080`, `asg-app -> asg-data:5432`) pass.

3. **Q: When would you choose Global VNet Peering vs. a VNet-to-VNet VPN Gateway between `eastus` and `westus2`?**  
   **A:** Global VNet Peering is preferred whenever you need full line-rate VM NIC bandwidth, sub-millisecond control-plane setup, and zero idle gateway charges—traffic stays 100% on Microsoft's private encrypted backbone and costs only `~$0.035/GB` intra-continental. You only choose a VPN Gateway if compliance strictly mandates customer-managed IPsec/IKEv2 encryption keys between regions or if you need dynamic BGP route exchange across non-peered topologies, accepting the `~$140–$360/month` gateway cost and SKU throughput ceiling.

4. **Q: What causes asymmetric routing in a Hub-Spoke Azure network, and how do you diagnose it in 60 seconds?**  
   **A:** Asymmetric routing occurs when Spoke-A has a UDR sending traffic to Spoke-B via the Hub Firewall/NVA (`10.30.1.4`), but Spoke-B lacks the reciprocal UDR—so Spoke-B replies directly or drops state at the stateful firewall because it never saw the SYN-ACK. You diagnose it in under a minute using `az network nic show-effective-route-table` on both source and destination NICs and `az network watcher show-next-hop` to verify both directions resolve to `VirtualAppliance` `10.30.1.4`.

5. **Q: Why can't you use a single Application Security Group (ASG) across both `Spoke-App (eastus)` and `Spoke-DR (westus2)`?**  
   **A:** Azure ASGs are scoped strictly to a **single VNet and region**; all NICs assigned to an ASG must reside in the same VNet. Therefore, within `Spoke-App` we decouple micro-segmentation from IP churn using `asg-web`, `asg-app`, and `asg-data`, while cross-region DR rules between `eastus` and `westus2` intentionally reference immutable, dedicated subnet CIDRs (`10.31.2.0/24` and `10.31.3.0/24`).
