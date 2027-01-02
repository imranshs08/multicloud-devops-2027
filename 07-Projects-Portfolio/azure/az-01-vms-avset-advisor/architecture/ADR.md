# Architecture Decision Records (ADR) — AZ-1

> Engineering decisions behind deploying and managing Linux & Windows Azure VMs inside an Availability Set with zero public IPs, Managed Disks, Azure Backup, Resource Locks, and Azure Advisor FinOps guardrails.

---

## ADR-001: Availability Set (2 FD / 5 UD, 99.95% SLA) vs. Availability Zones (99.99% SLA)

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Azure offers two primary VM resilience models: **Availability Sets** (rack-level separation inside a single datacenter via Fault Domains and Update Domains, `99.95%` SLA) and **Availability Zones** (physically separate datacenters in a region, `99.99%` SLA, covered in `AZ-2`). Availability Sets remain required in regions without Availability Zones and are explicitly tested on AZ-104 (FD vs UD math, managed disk alignment, inability to move an existing VM into an Availability Set without recreating it).
- **Decision:** Deploy `azurerm_availability_set` with `platform_fault_domain_count = 2`, `platform_update_domain_count = 5`, and `managed = true` so both the Linux and Windows VMs land on separate physical racks/power units with aligned managed disk fault domains.
- **Alternatives Considered:**
  1. *Single standalone VM (Rejected):* Only `99.9%` SLA with Premium SSD (`99.5%` with Standard SSD) and vulnerable to single-rack hardware or planned-maintenance outages.
  2. *Availability Zones (Covered in `AZ-2`):* Higher SLA (`99.99%`), but adds inter-zone data transfer charges and does not demonstrate AZ-104 Fault/Update Domain architecture.
- **Consequences:**
  - *Positive:* Zero cross-zone latency or bandwidth fees, `99.95%` SLA across `>= 2` instances, works in every Azure region.
  - *Trade-off / Risk:* Does not protect against a full datacenter outage; pair with Recovery Services Vault backups for regional disaster recovery.

---

## ADR-002: Zero VM Public IPs + Optional Azure Bastion vs. Direct Internet SSH/RDP

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Exposing TCP `22` (SSH) or TCP `3389` (RDP) directly to the internet via per-VM Public IPs invites immediate brute-force scanning and fails CIS Azure Benchmark / Trivy security checks. However, keeping an Azure Bastion Host running 24/7 costs `~$0.19/hr` (`~$140/mo`).
- **Decision:** Provision VM NICs strictly with **private IP addresses only**, enforce an NSG rule allowing `22`/`3389` exclusively from `AzureBastionSubnet` (`10.10.250.0/26`) while explicitly denying `Internet`, and gate `azurerm_bastion_host` behind `var.enable_bastion = false` (enable during interactive lab sessions; otherwise manage VMs via `az vm run-command invoke` or Azure Serial Console at `$0`).
- **Alternatives Considered:**
  1. *Per-VM Public IPs + JIT NSG (Rejected):* Requires Microsoft Defender for Cloud Plan 2 licensing and still attaches public IPs to compute NICs.
  2. *Always-on Azure Bastion (Rejected for lab default):* Blows past monthly student/lab FinOps budgets if forgotten overnight.
- **Consequences:**
  - *Positive:* Zero internet-exposed management ports, `0` Trivy NSG findings, and `$0` Bastion idle cost until explicitly enabled.
  - *Trade-off / Risk:* Operators must either set `enable_bastion = true` temporarily or use `az vm run-command invoke` / Serial Console.

---

## ADR-003: Managed Boot Diagnostics, Separate Data Disk (`ReadOnly` Cache) & Daily Backup

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Storing application data on the OS disk mixes system patches with stateful data and risks data loss during OS rebuilds. Unmanaged boot diagnostics require creating and securing an extra Storage Account.
- **Decision:**
  - Attach a dedicated `32 GiB` `StandardSSD_LRS` managed data disk (`lun = 0`, `caching = "ReadOnly"`) to the Linux VM alongside its `ReadWrite`-cached OS disk.
  - Enable `boot_diagnostics {}` using Azure-managed storage (`$0` custom Storage Account overhead) so Azure Serial Console & boot screenshots work immediately during kernel/firewall lockouts.
  - Protect the Linux VM with an `azurerm_recovery_services_vault` daily backup policy (`02:00 UTC`, 7-day retention).
- **Consequences:**
  - *Positive:* Clean OS vs. data disk separation, instant Serial Console recovery, and point-in-time VM/disk restore capability.
  - *Trade-off / Risk:* Recovery Services Vault soft-delete keeps deleted backup items for 14 days by default; `demo/destroy.sh` documents cleanly unregistering backup items before destroying the vault.

---

## ADR-004: Automated Nightly Deallocation (`23:00 IST`), Resource Locks & Azure Advisor FinOps

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Forgotten dev/lab VMs are the #1 cause of unexpected Azure bills, while unguarded production Resource Groups risk accidental `az group delete` wiping out stateful VMs and disks.
- **Decision:**
  - Attach `azurerm_dev_test_global_vm_shutdown_schedule` to every VM (`23:00` `India Standard Time`) to automatically deallocate idle compute nightly (`$0` compute spend while stopped-deallocated).
  - Gate `azurerm_management_lock` (`CanNotDelete`) behind `var.enable_delete_lock = false` (set `true` in production; `false` in disposable labs so `destroy.sh` runs cleanly).
  - Integrate `az advisor recommendation list` directly into `demo/verify.sh` to audit Cost, HighAvailability, Security, and OperationalExcellence recommendations.
- **Consequences:**
  - *Positive:* Prevents runaway overnight compute spend, codifies Advisor governance, and proves lock protection in mock tests.
  - *Trade-off / Risk:* Managed disks still accrue small storage fees (`~$0.005/hr`) while a VM is deallocated; always run `demo/destroy.sh` after finishing the lab.
