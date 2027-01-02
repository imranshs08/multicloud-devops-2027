# 3-Minute Demo Walkthrough — AZ-2 (HA VMSS + Standard Load Balancer)

> Step-by-step live demo script covering zero-cost mock validation, live multi-zone load balancing, optional CPU autoscale trigger, and `< $1` teardown.

---

## Step 1 — Zero-Cost Offline Verification (`$0`, 45 Seconds)

```bash
cd 07-Projects-Portfolio
make check-all PROJECT=azure/az-02-ha-vmss-load-balancer
```

**Expected Output:**
- `terraform fmt -check -recursive` & `terraform validate`: `Success! The configuration is valid.`
- `trivy config --severity HIGH,CRITICAL`: `0 misconfigurations`
- `gitleaks`: `no leaks found`
- `terraform test` (`iac/tests/az02.tftest.hcl`): `5 passed, 0 failed` (Standard LB SKU, `disable_outbound_snat = true`, 3-zone `zone_balance = true`, zero VMSS public IPs, autoscale bounds & cross-variable validation, mandatory 5 tags).

---

## Step 2 — Live Azure Sandbox Deploy (3–4 Minutes)

```bash
az login
MY_IP="$(curl -sS https://api.ipify.org)/32"
cd 07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer/iac
cp terraform.tfvars.example terraform.tfvars
# Update terraform.tfvars with allowed_http_cidrs = ["$MY_IP"] and your ~/.ssh/id_ed25519.pub

terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

**Expected Key Outputs (`terraform output`):**
- `load_balancer_public_ip = "<lb-static-ip>"`
- `nat_gateway_public_ip = "<nat-static-ip>"`
- `vmss_name = "vmss-az02-ha-vmss-dev"`

---

## Step 3 — Live Multi-Zone Load Balancing & Security Proof (45 Seconds)

```bash
cd ..
LIVE_VERIFY=true bash demo/verify.sh
```

**Expected Output:**
```text
OK: http://<lb-ip>/healthz returned HTTP 200
  Request #1: instance=vmss-az02-ha-vmss-dev000000 zone=1
  Request #2: instance=vmss-az02-ha-vmss-dev000001 zone=2
  ...
OK: Zero public IPs attached to VMSS instances (private-only verified)
OK: App subnet attached to NAT Gateway (...)
OK: Autoscale 'autoscale-az02-ha-vmss-dev' active -> min=2, max=5, rules=2
PASS: All AZ-2 HA VMSS + Load Balancer verification checks succeeded!
```

---

## Step 4 — Optional Safe CPU Autoscale Trigger (6 Minutes)

Trigger a bounded 6-minute CPU burn on instance `0` (no SSH/Public IP required) to watch Azure Monitor Autoscale add a 3rd instance in Zone 3:

```bash
RG_NAME="$(cd iac && terraform output -raw resource_group_name)"
VMSS_NAME="$(cd iac && terraform output -raw vmss_name)"

az vmss run-command invoke \
  --resource-group "$RG_NAME" \
  --name "$VMSS_NAME" \
  --instance-id 0 \
  --command-id RunShellScript \
  --scripts "timeout 360 yes >/dev/null &"

# Watch instance count scale from 2 -> 3 across Zones 1, 2, 3
watch -n 30 "az vmss list-instances -g $RG_NAME -n $VMSS_NAME --query '[].{id:instanceId,zone:zones[0],state:provisioningState}' -o table"
```

---

## Step 5 — Mandatory Cost-Safe Cleanup (`< $1` Total Lab Cost)

```bash
bash demo/destroy.sh
```

Type `DESTROY` at the prompt and confirm `az resource list --tag Project=AZ-2 -o table` returns empty.

---

## Portfolio Screenshot Checklist
- [ ] `make check-all` green output (`5 passed, 0 failed` mock tests + `0` Trivy findings)
- [ ] `demo/verify.sh` output showing responses distributed across Availability Zones 1 & 2 (or 3)
- [ ] Azure Portal → VMSS **Instances** showing multi-zone spread + zero Public IPs
- [ ] Azure Portal → Standard Load Balancer **Metrics** (`DipAvailability = 100%`)
- [ ] Clean `demo/destroy.sh` confirmation with `0` lingering NAT/LB/PIP resources
