# Production Incident Runbook — AZ-2 (HA VMSS + Standard Load Balancer & NAT Gateway)

> **SLO Reference:** [slo.yaml](slo.yaml) · **KQL Alerts:** [alerts.yaml](alerts.yaml) · **Dashboard:** [dashboard.json](dashboard.json)

---

## Incident 1: All Backend Instances Marked Unhealthy by Load Balancer Probe

- **Symptom:** `alert-az02-lb-probe-dip-availability-drop` fires (`DipAvailability == 0%`); external clients receive TCP connection reset, timeout, or HTTP `502`/`503`.
- **Triage (First 3 Minutes):**
  ```bash
  # 1. Check NSG rules on snet-app to confirm AzureLoadBalancer service tag is allowed on TCP/80
  az network nsg rule list --resource-group "$RG_NAME" --nsg-name "nsg-app-az02-ha-vmss-dev" \
    --query "[].{prio:priority,name:name,access:access,src:sourceAddressPrefix,dstPort:destinationPortRange}" -o table

  # 2. Check VMSS instance provisioning state & ApplicationHealthLinux extension status
  az vmss list-instances --resource-group "$RG_NAME" --name "$VMSS_NAME" \
    --query "[].{id:instanceId,zone:zones[0],state:provisioningState,health:instanceView.vmHealth.status.code}" -o table

  # 3. Inspect Nginx & /healthz directly inside an instance without needing SSH/Public IP
  az vmss run-command invoke --resource-group "$RG_NAME" --name "$VMSS_NAME" --instance-id 0 \
    --command-id RunShellScript \
    --scripts "systemctl is-active nginx; curl -i -sS http://127.0.0.1/healthz | head -n 5; tail -n 20 /var/log/cloud-init-output.log"
  ```
- **Root Cause:** Most commonly (a) an NSG change accidentally blocked `AzureLoadBalancer` (`168.63.129.16`) on TCP/80, (b) Nginx failed to start or `/healthz` returned non-200 after a broken config push, or (c) cloud-init failed to install Nginx because NAT Gateway outbound egress was missing.
- **Fix:**
  1. Restore `AllowAzureLoadBalancerProbe` via Terraform (`terraform apply`) if NSG drifted.
  2. Fix Nginx config / restart service (`systemctl restart nginx`) or roll back the bad VMSS image/custom_data via Rolling Upgrade; `automatic_instance_repair` will replace wedged instances after 10 minutes.
  3. Confirm `DipAvailability` returns to `100%` and `curl -fsS http://$LB_IP/healthz` returns `ok`.
- **Prevention:** Keep `/healthz` static and dependency-free in Nginx, enforce `AllowAzureLoadBalancerProbe` via Terraform (never manual NSG edits), and verify `DipAvailability` in `demo/verify.sh`.

---

## Incident 2: Outbound Timeouts from SNAT Port Exhaustion

- **Symptom:** `alert-az02-nat-snat-failed` fires (`SNATConnectionCount` with `ConnectionState == Failed > 0`); VMSS instances report intermittent `Connection timed out` on `apt`, package pulls, or outbound HTTPS API calls.
- **Triage (First 3 Minutes):**
  ```bash
  # 1. Confirm NAT Gateway is still attached to the App Subnet and has a Standard Public IP
  az network vnet subnet show --resource-group "$RG_NAME" --vnet-name "vnet-az02-ha-vmss-dev" \
    --name "snet-app-dev" --query "{subnet:name,natGateway:natGateway.id}" -o json

  # 2. Query NAT Gateway SNATConnectionCount (Attempted vs Failed) over last 30 minutes
  NAT_ID="$(az network nat gateway show --resource-group "$RG_NAME" --name "ngw-az02-ha-vmss-dev" --query id -o tsv)"
  az monitor metrics list --resource "$NAT_ID" --metric SNATConnectionCount \
    --aggregation Total --interval PT5M --filter "ConnectionState eq 'Failed'" -o table

  # 3. Inspect ephemeral socket states (TIME_WAIT / SYN_SENT bursts) inside a VMSS instance
  az vmss run-command invoke --resource-group "$RG_NAME" --name "$VMSS_NAME" --instance-id 0 \
    --command-id RunShellScript --scripts "ss -tan | awk '{print \$1}' | sort | uniq -c | sort -nr"
  ```
- **Root Cause:** Bursty outbound short-lived TCP connections without HTTP keep-alive exhausted ephemeral SNAT ports, or `disable_outbound_snat = true` was missed on the LB rule causing fallback to small LB SNAT allocations.
- **Fix:**
  1. Attach an additional Standard Public IP (or `/30` Public IP Prefix) to the NAT Gateway (`+64,512` SNAT ports per IP, up to 16 IPs = `1,032,192` ports).
  2. Enable HTTP connection pooling / keep-alive in outbound clients and lower NAT Gateway `idle_timeout_in_minutes` to `4` (minimum).
- **Prevention:** Always pair private VMSS subnets with Azure NAT Gateway (`disable_outbound_snat = true` on LB rules) and keep `alert-az02-nat-snat-failed` active at Sev 2.

---

## Incident 3: Autoscale Stuck or Thrashing During Traffic Spike

- **Symptom:** `alert-az02-vmss-high-cpu` fires (`Percentage CPU > 85%` for 5m) while instance count stays frozen at `2`, OR instance count oscillates rapidly between `2` and `4` (`thrashing`).
- **Triage (First 3 Minutes):**
  ```bash
  # 1. Inspect Autoscale setting capacity and active rules
  az monitor autoscale show --resource-group "$RG_NAME" --name "autoscale-az02-ha-vmss-dev" \
    --query "profiles[0].{min:capacity.minimum,def:capacity.default,max:capacity.maximum,rules:rules[].{metric:metricTrigger.metricName,op:metricTrigger.operator,thr:metricTrigger.threshold,dir:scaleAction.direction,cool:scaleAction.cooldown}}" -o json

  # 2. Check recent Autoscale Activity Log events for quota or allocation failures
  az monitor activity-log list --resource-group "$RG_NAME" --offset 1h \
    --query "[?contains(operationName.value, 'autoscale') || contains(operationName.value, 'virtualMachineScaleSets')].{time:eventTimestamp,op:operationName.value,status:status.value,sub:subStatus.value}" -o table

  # 3. Verify regional vCPU quota for Standard_B1s (BSFamily)
  az vm list-usage --location "$REGION" --query "[?contains(name.value, 'standardBSFamily') || contains(name.value, 'cores')].{name:name.localizedValue,used:currentValue,limit:limit}" -o table
  ```
- **Root Cause:** Either (a) regional vCPU quota (`standardBSFamily`) hit limit blocking new instances, (b) `max_instances` ceiling (`5`) was reached under sustained load, or (c) narrow gap between scale-out and scale-in thresholds / equal cooldowns caused flapping.
- **Fix:**
  1. If quota-blocked, request vCPU quota increase or switch to an available SKU family (`Standard_D2s_v3` / `Standard_B2s`) via Terraform Rolling Upgrade.
  2. If ceiling-reached, raise `var.max_instances` (up to `10`) and apply.
  3. Keep asymmetric windows/cooldowns (`>70% for 5m / 5m cool` out vs `<25% for 10m / 10m cool` in) to eliminate thrashing.
- **Prevention:** Monitor `Percentage CPU > 85%` as an early warning before hitting `max_instances`, and keep `lifecycle { ignore_changes = [instances] }` on the VMSS resource so Terraform plans never fight live Autoscale capacity.
