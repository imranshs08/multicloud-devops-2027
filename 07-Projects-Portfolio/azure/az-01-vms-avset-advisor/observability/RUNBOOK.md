# Production Incident Runbook — AZ-1 (Azure VMs, Availability Set, Backup & Advisor)

> **SLO Reference:** [slo.yaml](slo.yaml) · **KQL Alerts:** [alerts.yaml](alerts.yaml) · **Dashboard:** [dashboard.json](dashboard.json)

---

## Incident 1: VM Boot Failure or SSH / RDP Lockout Rescue

- **Symptom:** `alert-az01-vm-heartbeat-missing` fires; operators cannot reach the Linux or Windows VM via Azure Bastion after a bad `/etc/fstab` edit, `ufw`/firewall mistake, or broken `sshd_config`.
- **Triage (First 3 Minutes):**
  ```bash
  # 1. Inspect VM power state, Fault Domain, Update Domain, and agent health
  az vm get-instance-view --resource-group "$RG_NAME" --name "$LINUX_VM_NAME" \
    --query "{power:instanceView.statuses[1].displayStatus,fd:instanceView.platformFaultDomain,ud:instanceView.platformUpdateDomain,agent:instanceView.vmAgent.statuses[0].displayStatus}" -o json

  # 2. Fetch Managed Boot Diagnostics serial log & screenshot URI (zero custom Storage Account needed)
  az vm boot-diagnostics get-boot-log --resource-group "$RG_NAME" --name "$LINUX_VM_NAME" | tail -n 40

  # 3. Run remote diagnostics without SSH via Azure VM Agent Run Command
  az vm run-command invoke --resource-group "$RG_NAME" --name "$LINUX_VM_NAME" \
    --command-id RunShellScript --scripts "systemctl is-active ssh; ufw status; df -hT; tail -n 15 /var/log/auth.log"
  ```
- **Root Cause:** Invalid `/etc/fstab` entry missing `nofail`, misconfigured OS firewall blocking Bastion subnet `10.10.250.0/26`, or corrupted `sshd` configuration.
- **Fix:**
  1. If VM Agent is reachable, repair firewall or `sshd_config` via `az vm run-command invoke`.
  2. If the OS halted in emergency boot mode (agent offline), open **Azure Portal → VM → Serial Console** (enabled automatically by `boot_diagnostics {}`), comment out the broken `/etc/fstab` line (add `nofail`), and reboot cleanly.
- **Prevention:** Always test `mount -a` and `sshd -t` before disconnecting, always include `nofail` for data disks in `/etc/fstab`, and keep Managed Boot Diagnostics enabled on every VM.

---

## Incident 2: OS / Data Disk IOPS Throttling and Zero-Loss Resize

- **Symptom:** `alert-az01-lnx-disk-iops` fires (`OS Disk IOPS Consumed Percentage > 85%`); disk latency spikes and `iostat -xz 1` shows elevated `await` times.
- **Triage (First 3 Minutes):**
  ```bash
  # 1. Inspect attached OS & Data Disk SKU, size, and caching mode
  az vm show --resource-group "$RG_NAME" --name "$LINUX_VM_NAME" \
    --query "{size:hardwareProfile.vmSize,osDisk:storageProfile.osDisk.{name:name,sku:managedDisk.storageAccountType,cache:caching},dataDisks:storageProfile.dataDisks[].{lun:lun,name:name,gb:diskSizeGb,cache:caching}}" -o json

  # 2. Check Azure Advisor Cost & Performance recommendations for right-sizing
  az advisor recommendation list --resource-group "$RG_NAME" \
    --query "[].{category:category,impact:impact,problem:shortDescription.problem}" -o table
  ```
- **Root Cause:** `Standard_B1s` (burstable CPU credits exhausted) or `StandardSSD_LRS` (`E4` = 500 IOPS max) hit sustained random I/O limits.
- **Fix:**
  1. Upgrade the data disk SKU (`StandardSSD_LRS` → `Premium_LRS`) or expand `var.data_disk_size_gb` in Terraform (`terraform apply`), then grow the Linux partition/filesystem online (`growpart` + `resize2fs` / `xfs_growfs`).
  2. If CPU credits are exhausted on `Standard_B1s`, right-size `var.linux_vm_size` to `Standard_D2s_v3` via Terraform (brief VM restart required).
- **Prevention:** Separate application data onto dedicated Managed Data Disks (never saturate the OS disk) and review `az advisor recommendation list` weekly.

---

## Incident 3: Backup Restore and `CanNotDelete` Lock Management

- **Symptom:** Accidental file/config corruption on the Linux VM requires point-in-time recovery from Recovery Services Vault, OR a legitimate `terraform destroy` / rebuild fails with `ScopeLocked: The scope cannot perform delete operation because following scope(s) are locked`.
- **Triage & Recovery:**
  ```bash
  # 1. List available Recovery Services Vault restore points for the Linux VM
  az backup item list --resource-group "$RG_NAME" --vault-name "$RSV_NAME" \
    --query "[].{vm:properties.friendlyName,status:properties.protectionStatus,lastBackup:properties.lastBackupTime}" -o table

  # 2. Check active Resource Locks blocking deletion
  az lock list --resource-group "$RG_NAME" --query "[].{name:name,level:level,notes:notes}" -o table
  ```
- **Fix:**
  - **Restore from Backup:** Trigger **Restore Disks** or **Create New VM** from the latest clean recovery point in `rsv-az01-vm-avset-dev` (`az backup restore restore-disks`), attach to a fresh NIC/VM inside `avset-az01-vm-avset-dev`, and verify data integrity before cutting over.
  - **Planned Lock Removal:** For authorized teardown/maintenance, set `enable_delete_lock = false` in Terraform (or run `az lock delete --name <lock> --resource-group $RG_NAME` with change approval) **before** destroying resources.
- **Prevention:** Keep `CanNotDelete` locks enabled in production (`enable_delete_lock = true`), run a quarterly test restore drill from Recovery Services Vault, and alert on any lock removal in `AzureActivity`.
