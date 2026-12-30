# Microsoft Azure (AZ-104) — Deep SRE Field Manual & Visual Guide

> **Weeks:** `W04–W08` (Exam Target: **Sun Feb 21, 2027!** · 100h) + `W22` buffer · **Domain:** Multi-Cloud / Azure Core, Entra ID, Networking, Storage, Compute & Monitor  
> **Progress:** **0 / 3 playlists watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## 1. Governance Hierarchy, Entra ID, RBAC & Locks

### Definition
Azure organizes every resource in a strict **4-level inheritance tree**: **Management Groups** → **Subscriptions** (billing & quota boundary) → **Resource Groups** (lifecycle container) → **Resources**. **Microsoft Entra ID** (formerly Azure AD) handles identities (**Users, Groups, Managed Identities, Conditional Access, PIM**), while **Azure RBAC** controls *what* those identities can do, and **Azure Policy** enforces *compliance guardrails* (allowed regions/SKUs).

### Analogy
**Corporate office tower:** **Entra ID** = employee badge database · **Management Group** = whole company · **Subscription** = each department's budget · **Resource Group** = one project room (delete the room, clean up every desk inside!) · **RBAC** = door keycard · **Resource Lock (`CanNotDelete`)** = steel padlock blocking even the building owner from demolishing the room!

![Microsoft Azure AZ-104 Hierarchy, RBAC & Hub-Spoke Networking](images/azure-az104-architecture.png)

### Key AZ-104 Mechanics
- **System-Assigned vs User-Assigned Managed Identity:** System-assigned shares the exact lifecycle of 1 VM/App (deleted with it); User-assigned is standalone and reusable across 20 VMs/AKS pods.
- **RBAC + Policy Evaluation:** RBAC permissions are **additive** (union of all assigned roles); **Azure Policy explicit `Deny`** *overrides* RBAC `Owner`!
- **Locks (`CanNotDelete` / `ReadOnly`):** Always place `CanNotDelete` on prod Key Vault, Storage, and DBs — note that a `ReadOnly` lock on a Storage Account blocks writing blobs AND listing account keys!

---

## 2. Hub-Spoke Networking, NSG, ASG & Private Connectivity
- **5 Reserved IPs per subnet** (same rule as AWS: `.0`, `.1` default GW, `.2`/`.3` DNS, broadcast → `/28` = **`11` usable IPs!**).
- **VNet Peering is NON-transitive:** Spoke 1 ↔ Hub ↔ Spoke 2 does **NOT** let Spoke 1 talk to Spoke 2 unless you add a **UDR (User Defined Route)** `0.0.0.0/0 → Azure Firewall IP` + enable **IP forwarding** / **Gateway Transit**.
- **NSG (Network Security Group):** Stateful L4 rules (`priority 100–4096`, lower number wins!) attached to NICs and/or subnets. Note: **BOTH** subnet NSG and NIC NSG must allow traffic!
- **Private Endpoint vs Service Endpoint:** **Service Endpoint** routes over Microsoft's backbone (still public IP); **Private Endpoint (Private Link)** assigns a **real private IP inside your VNet** with Private DNS (`privatelink.blob.core.windows.net`)!

---

## 3. Storage Redundancy, Compute HA & Monitor
| Redundancy | Copies & Scope | Durability | Use Case |
|------------|----------------|------------|----------|
| **`LRS`** | 3× inside 1 DC | `11 nines` | Dev/test, reproducible blobs |
| **`ZRS`** | 3× across **3 AZs** | `12 nines` | Production HA (recommended default!) |
| **`GRS` / `RA-GRS`** | 3× local + 3× paired region | `16 nines` | Regional DR (async lag!) |
| **`GZRS`** | ZRS + paired region | `16 nines` | Mission-critical enterprise |

- **Compute SLA:** Single VM w/ Premium SSD = `99.9%` · **Availability Set** (Fault Domains = power/rack, Update Domains = reboot waves) = `99.95%` · **Availability Zones** (separate buildings!) = **`99.99%`!**
- **Disk IOPS Trap:** Both the **Managed Disk** AND the **VM SKU** enforce uncached IOPS/MBps caps — sizing a 20K IOPS disk on a tiny `D2s_v5` still throttles at the VM cap!

---

## 4. Runnable Azure CLI Commands (`$0` Safe Teardown!)
```bash
# Always tag labs & delete the whole Resource Group at 09:55 AM!
az group create -n rg-az104-w04 -l centralindia --tags env=lab owner=imran

# Create VNet + 2 subnets (zero overlap, -5 reserved IPs each!)
az network vnet create -g rg-az104-w04 -n vnet-hub --address-prefix 10.10.0.0/16 \
  --subnet-name snet-app --subnet-prefix 10.10.1.0/24

# Verify effective NSG rules & routes on a VM NIC
az network nic show-effective-route-table -g rg-az104-w04 -n vm-app-nic -o table
az network nic list-effective-nsg -g rg-az104-w04 -n vm-app-nic -o table

# $0 NIGHTLY KILL-SWITCH (deletes everything inside the RG asynchronously!)
az group delete -n rg-az104-w04 --yes --no-wait
```

---

## 5. Multi-Cloud & Security / FinOps Bridge
- **AWS ↔ Azure Cheat Sheet:** `Entra ID ≈ IAM Identity Center` · `Subscription ≈ AWS Account` · `Management Group ≈ Org OU` · `NSG ≈ SG + NACL` · `VNet ≈ VPC` · `Private Endpoint ≈ PrivateLink` · `Key Vault ≈ Secrets Mgr + KMS` · `AKS ≈ EKS` · `ACR ≈ ECR`.
- **FinOps:** Always set **Budget Alerts (`50% / 80% / 100%`)**, use **B-series** carefully (credit exhaustion!), and run **`az group delete`** every evening!

---

## 6. Real-World Production Incident Playbooks

### Incident A — App Service Can't Reach Storage Account After Enabling Private Endpoint
- **Symptom:** DNS resolves `mystorage.blob.core.windows.net` to a **public IP** (blocked by firewall `403`!).
- **Triage & Fix:** Verify **Private DNS Zone** (`privatelink.blob.core.windows.net`) is **linked to the VNet**, and check `nslookup` returns `10.10.x.x` (the Private Endpoint NIC IP).

### Incident B — `Owner` Cannot Delete a Retired Production Key Vault
- **Triage & Fix:** Check **Resource Locks** (`az lock list -g rg-prod`). Remove the `CanNotDelete` lock temporarily, perform cleanup, then watch **soft-delete retention (`7–90d`)** + **purge protection** before reusing the vault name!

---

## 7. Senior 5-YOE / AZ-104 Interview Questions & Model Answers

1. **Q: How do Azure Policy and Azure RBAC work together if an `Owner` tries to create a VM in a forbidden region?**  
   - **A:** RBAC governs **user permissions** (additive); Policy governs **resource compliance** (guardrails). An explicit **Policy `Deny` effect overrides RBAC `Owner`**, blocking creation immediately with a `RequestDisallowedByPolicy` error — ideal for cost and data-residency governance across subscriptions.

2. **Q: Why can't Spoke-A ping Spoke-B when both are peered to the same Hub VNet?**  
   - **A:** **VNet peering is non-transitive.** You must attach a **User Defined Route (UDR)** sending `10.2.0.0/16` (Spoke-B) via an **NVA / Azure Firewall** inside the Hub (with IP forwarding enabled), or use **Azure Virtual WAN**.

3. **Q: Private Endpoint vs Service Endpoint — which do you recommend for production DBs?**  
   - **A:** Always **Private Endpoint** for strict enterprise security: it gives the PaaS service a **real private IP** inside your VNet, works across peering/VPN/ExpressRoute, blocks public internet exposure entirely, and eliminates data-exfiltration risk.

4. **Q: Explain `LRS` vs `ZRS` vs `GRS` for a production workload.**  
   - **A:** `LRS` keeps 3 copies in 1 datacenter (cheap, vulnerable to DC/AZ outage). **`ZRS`** spreads copies across **3 separate Availability Zones** (recommended prod default!). `GRS` replicates asynchronously to a **paired region** (survives a full regional disaster, with RPO measured in minutes).

5. **Q: How do you safely keep Azure lab bills at `$0`?**  
   - **A:** Isolate every lab inside its own dated Resource Group, attach a **Budget Alert**, avoid always-on Bastion/Firewall/NAT GW/AppGW overnight, and end every session with **`az group delete -n <rg> --yes --no-wait`**.
