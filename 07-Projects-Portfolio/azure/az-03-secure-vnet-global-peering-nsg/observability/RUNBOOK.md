# Incident Response Runbook — AZ-3 (Multi-Region Hub-Spoke VNet, Global Peering & NSG)

## Playbook 1: Spoke-App (eastus) ↔ Spoke-DR (westus2) Traffic Blackholed After Peering
- **Symptom:** Application in `snet-app` (`10.31.2.x`) times out reaching `snet-dr-app` (`10.32.1.x`) over TCP 8080, even though both `Hub ↔ Spoke-App` and `Hub ↔ Spoke-DR` peerings show `Connected`.
- **Triage:**
  ```bash
  # 1. Confirm both sides of all 4 peerings are Connected AND allowForwardedTraffic=true
  az network vnet peering list -g "$PRIMARY_RG" --vnet-name "$HUB_VNET" -o table
  az network vnet peering list -g "$DR_RG" --vnet-name "$DR_VNET" -o table

  # 2. Inspect effective routes on a Spoke-App NIC and a Spoke-DR NIC
  az network nic show-effective-route-table -g "$PRIMARY_RG" -n "$APP_NIC" -o table
  az network nic show-effective-route-table -g "$DR_RG" -n "$DR_APP_NIC" -o table

  # 3. Verify next hop via Network Watcher
  az network watcher show-next-hop -g "$PRIMARY_RG" --vm "$APP_VM" --source-ip 10.31.2.4 --dest-ip 10.32.1.4
  ```
- **Root Cause:** Azure VNet peering is **non-transitive**. Either (a) `allow_forwarded_traffic` was disabled on one peering leg, (b) `rt-spoke-dr` was missing the reciprocal UDR (`10.31.0.0/16 -> 10.30.1.4`), causing **asymmetric routing** (SYN hits NVA, SYN-ACK drops), or (c) IP forwarding was disabled on the NVA NIC (`--ip-forwarding true`).
- **Fix:** Re-apply Terraform (`terraform apply`) to enforce `allow_forwarded_traffic = true` on all 4 peerings and verify reciprocal UDRs on both `rt-spoke-app` and `rt-spoke-dr`. If running a custom Linux/Firewall NVA at `10.30.1.4`, enable IP forwarding on the Azure NIC and `net.ipv4.ip_forward=1` in the OS.
- **Prevention:** Automated `terraform test` (`bidirectional_local_and_global_peering_forwarding` and `reciprocal_udrs_and_private_dns_links`) + Activity Log alert `alert-az03-hubspoke-dev-udr-drift`.

---

## Playbook 2: Legitimate App → Database Traffic (`TCP 5432`) Silently Dropped
- **Symptom:** App tier (`snet-app`, `10.31.2.x`) fails with `Connection timed out` connecting to PostgreSQL (`snet-data`, `10.31.3.x:5432`).
- **Triage:**
  ```bash
  # 1. Check effective NSG rules evaluated at BOTH Subnet and NIC levels
  az network nic list-effective-nsg -g "$PRIMARY_RG" -n "$DB_NIC" -o json

  # 2. Run Network Watcher IP Flow Verify (reveals exact winning NSG & rule name)
  az network watcher test-ip-flow --direction Inbound --protocol TCP \
    --local 10.31.3.4:5432 --remote 10.31.2.4:51234 --vm "$DB_VM" -g "$PRIMARY_RG"

  # 3. Verify both NICs are attached to their expected ASGs (asg-app and asg-data)
  az network nic show -g "$PRIMARY_RG" -n "$APP_NIC" --query "ipConfigurations[].applicationSecurityGroups[].id"
  az network nic show -g "$PRIMARY_RG" -n "$DB_NIC" --query "ipConfigurations[].applicationSecurityGroups[].id"
  ```
- **Root Cause:** Because `nsg-spoke-data` uses ASG-based allow rules (`asg-app -> asg-data:5432`) followed by explicit `DenyAllInbound` (`4096`), any newly deployed VM NIC missing its `asg-app` or `asg-data` membership—or carrying an extra NIC-level NSG—fails closed immediately.
- **Fix:** Attach the App NIC to `asg-az03-hubspoke-dev-app` and the Data NIC to `asg-az03-hubspoke-dev-data` via Terraform (never click-ops NSG wildcards).
- **Prevention:** Standardize VM/VMSS modules to attach ASG IDs automatically and monitor `AzureNetworkAnalytics_CL` denied-flow alerts.

---

## Playbook 3: `NXDOMAIN` Resolving `internal.az03.corp` From Spoke-DR (`westus2`)
- **Symptom:** Workloads in `eastus` resolve `hub-nva.internal.az03.corp` → `10.30.1.4`, but workloads in `westus2` (`Spoke-DR`) get `NXDOMAIN`.
- **Triage:**
  ```bash
  # 1. List all VNet links on the Private DNS Zone
  az network private-dns link vnet list -g "$PRIMARY_RG" -z internal.az03.corp -o table

  # 2. Verify DNS records inside the zone
  az network private-dns record-set a list -g "$PRIMARY_RG" -z internal.az03.corp -o table

  # 3. From a DR host, verify Azure WireServer DNS (168.63.129.16)
  dig @168.63.129.16 hub-nva.internal.az03.corp +short
  ```
- **Root Cause:** Either `link-spoke-dr` (`azurerm_private_dns_zone_virtual_network_link.spoke_dr`) was deleted/not linked, or a custom DNS server IP was configured on `vnet-spoke-dr` bypassing Azure's `168.63.129.16` resolver without conditional forwarding.
- **Fix:** Restore `azurerm_private_dns_zone_virtual_network_link.spoke_dr` via `terraform apply` and ensure VNet DNS servers default to Azure-provided DNS (`168.63.129.16`) or forward `internal.az03.corp` to an Azure DNS Private Resolver in `snet-shared-services`.
- **Prevention:** Keep Private DNS links managed exclusively in Terraform (`iac/main.tf`) and verified in `demo/verify.sh`.
