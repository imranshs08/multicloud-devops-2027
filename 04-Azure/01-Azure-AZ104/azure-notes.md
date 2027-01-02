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
