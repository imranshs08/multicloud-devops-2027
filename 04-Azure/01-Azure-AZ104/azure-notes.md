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

### Key AZ-104 W04 Mechanics (Modules M01–M08)
- **Hierarchy & Hard Limits:** Max **6 levels** of Management Groups (excluding Root MG & Subscriptions), up to **980 Resource Groups** per Subscription, **Paired Regions** sit `300+` miles apart (sequential platform updates + GRS replication target). **Tags are NOT inherited** from Resource Group → Resources by default — enforce inheritance with Azure Policy (`Modify` / `Append`).
- **Entra ID Roles vs Azure RBAC Roles:**
  | Dimension | Microsoft Entra ID Roles | Azure RBAC Roles |
  |-----------|--------------------------|------------------|
  | **Scope** | Tenant directory objects (Users, Groups, Apps, CA) | ARM scopes (`MG → Sub → RG → Resource`) |
  | **Key Roles** | Global Admin, User Admin, Application Admin | Owner, Contributor *(no RBAC grant!)*, User Access Admin, Reader |
  | **Data Plane** | Directory Graph API | Separate data-plane roles (`Key Vault Secrets User`, `Storage Blob Data Reader`) |
- **Azure Policy Effects (Evaluation & Remediation):**
  | Effect | When It Runs | Production Use Case |
  |--------|--------------|---------------------|
  | **`Deny`** | Pre-write (blocks ARM request) | Enforce allowed regions, block public IPs, require approved VM SKUs (**overrides Owner!**) |
  | **`Audit`** | Post-eval (logs non-compliance) | Safe dry-run visibility before flipping to `Deny` |
  | **`Append`** | Pre-write (adds fields) | Inject mandatory IP firewall rule or tag on creation |
  | **`Modify`** | Pre-write + Remediation task | **Inherit/add/replace tags** from Resource Group onto child resources |
  | **`DeployIfNotExists` (DINE)** | Post-write (deploys ARM template) | Auto-attach Diagnostic Settings or Backup to new VMs/Key Vaults (requires Managed Identity!) |
- **Service Principal vs Managed Identity (`IMDS`):**
  | Identity Type | Secret Management | Lifecycle | Best Fit |
  |---------------|-------------------|-----------|----------|
  | **Service Principal (Client Secret)** | Manual rotation (**high leak risk!**) | Standalone Entra App | Legacy non-Azure tooling only |
  | **System-Assigned Managed Identity** | **Zero secrets** (Azure IMDS `169.254.169.254`) | Coupled 1:1 to a single VM / App Service | Single-resource identity |
  | **User-Assigned Managed Identity (UAMI)** | **Zero secrets** (IMDS / Workload Identity) | Standalone; reusable across N VMs / VMSS / AKS | Shared app tiers & pre-provisioned Terraform RBAC |
- **MFA, Conditional Access & Break-Glass:** Conditional Access evaluates `If [User/Group + Cloud App + Risk/Location/Device] → Then [Require MFA / Compliant Device / Block]` (requires **Entra ID P1/P2**). Always roll out in **`enabledForReportingButNotEnforced`** (Report-Only) first and exclude **2 cloud-only (`*.onmicrosoft.com`) FIDO2 Break-Glass accounts** from every policy.
- **Azure Key Vault (`rbac_authorization_enabled = true`):** Always choose **Azure RBAC** over legacy Vault Access Policies (per-secret scoping, PIM support, `AzureActivity` audit trail). Keep **Soft-Delete (`7–90d`)** + **Purge Protection** enabled in production and stream `AuditEvent` to Log Analytics.
  - 👉 **Live Production IaC & `$0` Mock Tests:** [AZ-4 Portfolio Project — Entra IAM, RBAC, MFA & Key Vault](../../07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault/README.md)

![Azure W04 (M01–M08): Entra ID, RBAC, Policy Precedence & Key Vault](images/azure-w04-entra-rbac-policy-kv.png)

### Worked W04 Evaluation Scenarios (AZ-104 Exam Classics!)
1. **Effective Permission Precedence:** Alice is in Group A (`Contributor` on Subscription) and Group B (`Reader` on `rg-prod`). `rg-prod` has a `CanNotDelete` Lock, and an Azure Policy `Deny` restricts locations to `eastus`.
   - *Can Alice create a VM in `eastus`?* **YES** (RBAC is additive: `Contributor ∪ Reader = Contributor`).
   - *Can Alice grant Bob `Reader` on `rg-prod`?* **NO** (`Contributor` lacks `Microsoft.Authorization/roleAssignments/write`).
   - *Can Alice create a VM in `westeurope`?* **NO** (Azure Policy `Deny` blocks even `Owner`/`Contributor`).
   - *Can Alice delete `rg-prod`?* **NO** (`CanNotDelete` lock overrides RBAC until removed).
2. **Key Vault Soft-Delete & Purge Collision:** A `prod` vault named `kv-payments-prod` is deleted with `soft_delete_retention_days = 7` and `purge_protection_enabled = true`. Even a Subscription Owner **cannot purge it early** — recreating `kv-payments-prod` fails with `VaultAlreadyExists` for 7 full days unless recovered (`az keyvault recover`) or deployed with a random suffix (`kv-az04-dev-<6chars>`).

---

## 2. W06 Deep Dive (M17–M23): Hub-Spoke VNet, Peering, Double NSG, NAT, Firewall & AppGW

![Azure W06 (M17–M23): VNet Peering, Double NSG, Firewall, NAT & AppGW](images/azure-w06-vnet-nsg-fw-appgw.png)

### 2.1 VNet Architecture, Reserved Subnets & Peering (`M17–M18`)
- **5 Reserved IPs per subnet** (same rule as AWS: `.0`, `.1` default GW, `.2`/`.3` DNS, broadcast → `/28` = **`11` usable IPs!**).
- **Mandatory Reserved Azure Subnet Names:**
  | Exact Subnet Name | Minimum Prefix | Special Rule |
  |-------------------|----------------|--------------|
  | `AzureFirewallSubnet` | **`/26`** (64 IPs) | Required for Azure Firewall (no UDR loops!) |
  | `AzureBastionSubnet` | **`/26`** (64 IPs) | Dedicated subnet for Bastion HTTPS 443 proxy |
  | `GatewaySubnet` | **`/27`** (32 IPs) | VPN / ExpressRoute Gateway — **never attach an NSG!** |
  | `RouteServerSubnet` | **`/27`** (32 IPs) | BGP dynamic routing with NVAs |
- **VNet Peering (Local & Global) is NON-transitive:** Spoke 1 ↔ Hub ↔ Spoke 2 does **NOT** let Spoke 1 talk to Spoke 2 unless you add symmetric **UDRs (User Defined Routes)** pointing Spoke CIDRs to an **Azure Firewall / NVA** in the Hub (with IP forwarding enabled) or deploy **Azure Virtual WAN**. Enable `Allow Gateway Transit` on the Hub and `Use Remote Gateways` on Spokes to share a single VPN/ExpressRoute gateway.

### 2.2 Double NSG Evaluation, ASGs, NAT Gateway & Azure Firewall (`M19–M21`)
- **Double NSG Evaluation Trap (`100–4096`, lowest priority wins):** NSGs are stateful L4 filters, but evaluated **TWICE**:
  - **Inbound:** **Subnet NSG → NIC NSG** (*both must ALLOW!* Allowing `:443` on the NIC NSG still fails if the Subnet NSG denies it!).
  - **Outbound:** **NIC NSG → Subnet NSG** (*both must ALLOW!*).
  - Use **ASGs (Application Security Groups)** to group Web/App/DB VMs logically inside NSG rules without brittle IP addresses, and **Service Tags** (`AzureLoadBalancer`, `Storage`, `Internet`, `VirtualNetwork`).
- **Azure NAT Gateway (`M20`):** Attaches to subnets providing **`64,512` dynamic SNAT ports per Standard Public IP** (up to `16 PIPs = 1,032,192` ports!), overrides Azure's deprecated Default Outbound Access, and eliminates Load Balancer SNAT port exhaustion (`disable_outbound_snat = true` on LB rules!).
- **Azure Firewall Exact Rule Processing Order (`M21`):**
  1. **DNAT Rules** (inbound public IP/port translation — implicitly adds matching network allow)
  2. **Network Rules** (L3/L4 IP, port, protocol, Service Tags)
  3. **Application Rules** (L7 FQDN filtering, HTTP/HTTPS/MSSQL, Web Categories; Premium adds **IDPS + TLS Inspection**)
  - **Forced Tunneling Gotcha:** Routing `0.0.0.0/0 → VirtualAppliance` (Firewall IP) breaks Azure KMS activation and AKS control-plane calls unless required Azure service tags/FQDNs are allowed in Firewall Policy!

### 2.3 L4 Load Balancer vs L7 App Gateway + WAF vs Front Door & Private Link (`M22–M23`)
| Service | Layer & Scope | Key Features | Best Fit |
|---------|---------------|--------------|----------|
| **Standard Load Balancer** | **L4 · Regional** | TCP/UDP, `99.99%` SLA, zone-redundant, HA Ports for NVAs | High-PPS L4 backends, VMSS (`AZ-2`), NVA clusters |
| **Application Gateway v2 + WAF** | **L7 · Regional** | SSL termination / E2E TLS, URL path/host routing, cookie affinity, OWASP WAF | Regional web/API apps needing L7 routing + WAF |
| **Azure Front Door** | **L7 · Global Anycast** | Global edge TLS/CDN, instant failover (no DNS TTL lag!), global WAF | Multi-region global apps |
| **Traffic Manager** | **DNS · Global** | Priority/Weighted/Performance/Geo DNS routing (subject to DNS TTL!) | Non-HTTP global DNS failover |

- **AKS L7 Ingress Evolution:** Legacy **AGIC** (*Application Gateway Ingress Controller*) updates AppGW ARM config slowly (minutes on large clusters); modern **Application Gateway for Containers (AGC)** uses Kubernetes **Gateway API** with near-instant data-plane updates!
- **Private Endpoint vs Service Endpoint:** **Service Endpoint** routes over Microsoft's backbone (still public IP); **Private Endpoint (Private Link)** assigns a **real private IP inside your VNet** with Private DNS (`privatelink.blob.core.windows.net`) — zero public exposure!

### Worked W06 Scenarios (SNAT & Hub-Spoke Routing Math)
1. **SNAT Exhaustion Comparison:** A 10-node VMSS behind an LB Outbound Rule with 1 PIP allocates static blocks (~`1,024` SNAT ports/node) — one bursty node making `1,200` outbound API calls/min immediately suffers SNAT timeouts. Switching to **1 Azure NAT Gateway** pools all **`64,512` SNAT ports dynamically** across the subnet (`63×` headroom on the busy node!).
2. **Symmetric Hub-Spoke UDRs:** Hub (`10.0.0.0/16`, AzFW `10.0.2.4`), Spoke-A (`10.1.0.0/16`), Spoke-B (`10.2.0.0/16`). Spoke-A needs UDR `10.2.0.0/16 → 10.0.2.4` AND Spoke-B **must** have symmetric UDR `10.1.0.0/16 → 10.0.2.4` — forgetting the return UDR creates **asymmetric routing** and Azure Firewall drops every `SYN-ACK`!

---

## 3. W05 Deep Dive (M09–M16): Storage Tiers, Managed Disks, VMs, DNS, VMSS & App Service

![Azure W05 (M09–M16): VMs, Managed Disks, Storage Tiers, VMSS & App Service](images/azure-w05-vms-storage-vmss-appsvc.png)

### 3.1 Storage Accounts, Redundancy & Blob Access Tiers (`M10`)
| Redundancy | Copies & Scope | Durability | Use Case |
|------------|----------------|------------|----------|
| **`LRS`** | 3× inside 1 DC | `11 nines` | Dev/test, reproducible blobs |
| **`ZRS`** | 3× across **3 AZs** | `12 nines` | Production HA (recommended default!) |
| **`GRS` / `RA-GRS`** | 3× local + 3× paired region | `16 nines` | Regional DR (async lag!) |
| **`GZRS`** | ZRS + paired region | `16 nines` | Mission-critical enterprise |

| Blob Access Tier | Storage Cost | Access / Ops Cost | Early-Delete Min | Key Gotcha |
|------------------|--------------|-------------------|------------------|------------|
| **Hot** | Highest | Lowest | None | Active app assets & frequent reads |
| **Cool** | Lower | Medium | **30 days** | Short-term backups, logs |
| **Cold** | Very Low | Higher | **90 days** | Infrequently read compliance archives |
| **Archive** | Lowest | Highest (offline!) | **180 days** | **Cannot read directly — must Rehydrate first (`Standard ≤15h` / `High <1h`)!** |

### 3.2 Azure VMs, Managed Disks, DNS, Network Watcher, VMSS & App Service (`M09`, `M11–M16`)
- **Compute SLA Ladder:** Single VM w/ Standard SSD = `99.5%` · Single VM w/ Premium SSD = `99.9%` · **Availability Set** (2–3 Fault Domains = rack/power, up to 20 Update Domains = reboot waves) = `99.95%` · **Availability Zones** (separate physical datacenters!) = **`99.99%`!**
- **Disk IOPS & Orphan Traps:**
  - Both the **Managed Disk** AND the **VM SKU** enforce separate uncached IOPS/MBps caps — attaching a `P30` (`5,000 IOPS`) disk to a `Standard_D2s_v5` (`3,200 IOPS` VM cap) throttles at **`3,200 IOPS`**!
  - Deleting a VM **leaves its OS Disk, NIC, and Public IP behind** unless `deleteOption = Delete` is configured (major hidden bill leak!).
  - Temp disks (`D:` / `/mnt`) are local ephemeral NVMe/SSD wiped on stop-deallocate or host maintenance — never store persistent data on them!
- **Azure DNS & Network Watcher (`M13–M14`):**
  - **Public DNS Zone:** Does **not** register domains — delegate your registrar's `NS` records to Azure DNS name servers.
  - **Private DNS Zone:** Link to VNets and enable **Auto-Registration** so VM hostnames automatically register `A` records internally.
  - **Network Watcher:** Use **IP Flow Verify** (pinpoints exact NSG rule blocking a flow), **Next Hop** (verifies UDRs), and **Connection Troubleshoot** without needing SSH!
- **VMSS & App Service Deployment Slots (`M15–M16`):**
  - **VMSS:** **Uniform** (single scale-set model, native Rolling Upgrades + `zone_balance`) vs **Flexible** (mix Spot + On-Demand VMs, fault domains). Pair with asymmetric CPU autoscale (`>70%` for `5m` out; `<25%` for `10m` in).
  - **App Service Slots:** Available on **Standard/Premium** plans. Swapping `staging` → `production` warms up staging first for zero downtime, **but swaps non-sticky App Settings too** — always mark production DB connection strings and feature flags as **Deployment Slot Settings (sticky)**!
- 👉 **Live Shipped W05 Portfolio Projects:**
  - [AZ-1 — Deploy & Manage Azure VMs (Win/Linux, AvSet, Backup, Auto-Shutdown & Advisor)](../../07-Projects-Portfolio/azure/az-01-vms-avset-advisor/README.md)
  - [AZ-2 — Zone-Redundant HA VMSS + Standard Load Balancer & NAT Gateway](../../07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer/README.md)

### Worked W05 Scenarios (Capacity & FinOps Math)
1. **Dual IOPS Cap Sizing:** You attach a `1 TiB` `P30` Premium SSD (`5,000 IOPS`, `200 MB/s`) to a `Standard_D2s_v5` (`3,200` uncached IOPS). Your effective ceiling is `min(3200, 5000) = 3,200 IOPS` — `36%` of paid disk performance is unreachable until you resize to `Standard_D4s_v5` (`6,400 IOPS`).
2. **Archive Early-Deletion Penalty:** You move `10 TB` of logs to `Archive`, then delete them after `30` days. Azure still bills `180 − 30 = 150` prorated days of Archive storage penalty! Use **Cool** (`30d` min) or **Cold** (`90d` min) for short-lived archives.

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

# W04: Create RBAC-mode Key Vault + User-Assigned Managed Identity + Least-Privilege Secret Read
az identity create -g rg-az104-w04 -n uami-w04-app
UAMI_OID="$(az identity show -g rg-az104-w04 -n uami-w04-app --query principalId -o tsv)"
az keyvault create -g rg-az104-w04 -n "kv-w04-${RANDOM}" -l centralindia --enable-rbac-authorization true --retention-days 7
KV_ID="$(az keyvault list -g rg-az104-w04 --query '[0].id' -o tsv)"
az role assignment create --assignee-object-id "$UAMI_OID" --assignee-principal-type ServicePrincipal \
  --role "Key Vault Secrets User" --scope "$KV_ID"

# W04: Audit active Resource Locks & Policy compliance state
az lock list -g rg-az104-w04 -o table
az policy state summarize -g rg-az104-w04 --query "results.nonCompliantResources"

# W05: Find orphaned unattached Managed Disks & unassociated Public IPs (FinOps audit!)
az disk list --query "[?diskState=='Unattached'].{name:name,rg:resourceGroup,gb:diskSizeGb,sku:sku.name}" -o table
az network public-ip list --query "[?ipConfiguration==null].{name:name,rg:resourceGroup,ip:ipAddress}" -o table

# W05: Diagnose NSG blocks without SSH using Network Watcher IP Flow Verify
az network watcher test-ip-flow --direction Inbound --protocol TCP \
  --local 10.20.1.4:80 --remote 203.0.113.10:50000 --vm vm-lnx-demo --resource-group rg-az104-w05

# W05: Mark prod DB string slot-sticky & perform zero-downtime App Service swap
az webapp config appsettings set -g rg-az104-w05 -n app-web-demo \
  --slot-settings "DB_CONNECTION_STRING=Server=prod-db;..."
az webapp deployment slot swap -g rg-az104-w05 -n app-web-demo --slot staging --target-slot production

# W06: Global VNet Peering + Symmetric Hub Firewall UDR + Next Hop Verification
az network vnet peering create -g rg-az104-w06 -n peer-spokeA-to-hub --vnet-name vnet-spoke-a \
  --remote-vnet "$HUB_VNET_ID" --allow-vnet-access --allow-forwarded-traffic
az network route-table create -g rg-az104-w06 -n rt-spoke-a
az network route-table route create -g rg-az104-w06 --route-table-name rt-spoke-a -n to-spoke-b-via-fw \
  --address-prefix 10.2.0.0/16 --next-hop-type VirtualAppliance --next-hop-ip-address 10.0.2.4
az network watcher show-next-hop -g rg-az104-w06 --vm vm-spoke-a --source-ip 10.1.1.4 --dest-ip 10.2.1.4 -o table

# $0 NIGHTLY KILL-SWITCH (deletes everything inside the RG asynchronously!)
az group delete -n rg-az104-w04 --yes --no-wait
```

### W04 KQL Security Audit Queries (Log Analytics)
```kusto
// 1. Detect repeated Key Vault 403 / Forbidden access attempts (RBAC drift or probing)
AzureDiagnostics
| where ResourceProvider == "MICROSOFT.KEYVAULT"
| where toint(httpStatusCode_d) == 403 or ResultType == "Forbidden"
| summarize DeniedCount = count() by bin(TimeGenerated, 5m), Resource, CallerIPAddress, identity_claim_oid_g

// 2. Detect unexpected Azure RBAC privilege escalation (roleAssignments/write)
AzureActivity
| where OperationNameValue has "Microsoft.Authorization/roleAssignments/write"
| project TimeGenerated, Caller, CallerIpAddress, ResourceGroup, ActivityStatusValue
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

6. **Q: Why does a user with `Contributor` on a Resource Group still get `403 Forbidden` when reading a Key Vault secret or Storage Blob via Entra ID?**  
   - **A:** `Contributor` is a **control-plane** role — it can manage the Key Vault or Storage Account resource itself, but grants **zero data-plane** permissions and cannot assign RBAC (`Microsoft.Authorization/roleAssignments/write` requires `Owner` or `User Access Administrator`). To read secrets or blobs via Entra ID, you must explicitly assign a data-plane role such as **`Key Vault Secrets User`** or **`Storage Blob Data Reader`**.

7. **Q: When do you pick a User-Assigned Managed Identity over a System-Assigned Managed Identity or Service Principal?**  
   - **A:** Service Principals with client secrets require manual secret rotation and risk leakage in CI/CD. **System-Assigned Managed Identities** are great for a single resource because their lifecycle deletes with that VM/App. **User-Assigned Managed Identities** are standalone resources reusable across 20 VMs, VMSS, or AKS pods — letting Terraform pre-assign `Key Vault Secrets User` RBAC once before compute even exists, with IMDS (`169.254.169.254`) vending short-lived tokens automatically.

8. **Q: How do you enforce Resource Group tag inheritance in Azure — and how do you roll out Conditional Access MFA without locking out admins?**  
   - **A:** Azure does **not** inherit tags from a Resource Group to child resources automatically; assign the built-in Azure Policy **`Inherit a tag from the resource group if missing`** using the **`Modify`** effect (which stamps new resources at creation and fixes existing ones via a Remediation Task). For Conditional Access MFA, always exclude **two cloud-only FIDO2 Break-Glass accounts** and deploy first in **`enabledForReportingButNotEnforced`** (Report-Only) mode to audit Entra Sign-In Logs before enabling enforcement.

9. **Q: Deleting an Azure VM still left ongoing monthly charges on your subscription — what stayed behind and how do you prevent it?**  
   - **A:** By default, deleting a VM only removes the compute resource while leaving the **OS Managed Disk, Data Disks, NIC, and Static Public IP** orphaned and still billing. Prevent it by setting **`deleteOption = Delete`** (`delete_os_disk_on_deletion = true` in Terraform `azurerm` provider features), isolating labs per Resource Group, and running periodic orphan audits (`az disk list --query "[?diskState=='Unattached']"`).

10. **Q: A developer tried to download an `Archive`-tier Blob after switching it to `Hot`, and it failed immediately. Why?**  
    - **A:** `Archive` is an **offline storage tier** — blobs cannot be read or modified directly until Azure **rehydrates** them to `Hot` or `Cool` (`Standard` priority takes up to **15 hours**; `High` priority takes `<1 hour` for objects `<10 GB`). Also watch the **180-day early-deletion penalty**: moving or deleting an Archive blob before 180 days still bills the remaining days.

11. **Q: Right after swapping an App Service `staging` slot into `production`, prod traffic started writing to the staging database! Why did that happen and how do you fix it?**  
    - **A:** During an App Service slot swap, **non-sticky App Settings and Connection Strings swap along with the code**. Any environment-specific secret (production DB string, Redis endpoint, feature flags) MUST be marked as a **Deployment Slot Setting (`--slot-settings`)** so it stays pinned to its slot across swaps.

12. **Q: An engineer added an inbound `Allow 443` rule on a VM's NIC NSG, yet HTTPS traffic still drops. What is Azure's NSG evaluation order and how do ASGs simplify rules?**  
    - **A:** Azure evaluates NSGs **twice**: **Subnet NSG → NIC NSG** for inbound traffic, and **NIC NSG → Subnet NSG** for outbound traffic — **both must explicitly allow** the flow (lowest priority `100–4096` wins). Run **`az network watcher test-ip-flow`** or inspect Effective Security Rules to see which NSG dropped the packet. Use **Application Security Groups (ASGs)** to group Web/App/DB NICs logically inside NSG rules instead of maintaining fragile IP CIDR lists.

13. **Q: What is Azure Firewall's exact rule processing order, and what happens if a UDR sends `0.0.0.0/0` to the Firewall without planning return routes?**  
    - **A:** Azure Firewall evaluates **DNAT rules → Network rules (L3/L4) → Application rules (L7 FQDN)** in strict order (first match stops evaluation; default deny all). Forced tunneling (`0.0.0.0/0 → Firewall IP`) must be paired with **symmetric UDRs** on both spokes (otherwise stateful return packets bypass the Firewall and get dropped) and explicit allow rules for Azure platform services (KMS, AKS API, Azure Monitor).

14. **Q: When do you choose Standard Load Balancer vs Application Gateway v2 + WAF vs Azure Front Door — and how does AGC improve on AGIC for AKS?**  
    - **A:** Use **Standard Load Balancer** for ultra-low-latency regional L4 TCP/UDP traffic (`99.99%` SLA); **Application Gateway v2 + WAF** for regional L7 HTTP/HTTPS path/host routing, TLS offload, and OWASP WAF; and **Azure Front Door** for global Anycast L7 routing, CDN caching, and instant multi-region failover without DNS TTL lag. On AKS, **Application Gateway for Containers (AGC)** replaces legacy **AGIC** using Kubernetes **Gateway API**, delivering near-instant data-plane updates instead of slow ARM control-plane reconciles.
