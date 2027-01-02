# Demo Walkthrough — AZ-3 (Secure Multi-Region Hub-Spoke VNet, Global Peering & NSGs)

## Part 1 — Zero-Cost Local Validation (`$0` Spend)
Run the full offline verification pyramid inside WSL Ubuntu:

```bash
# 1. Run complete portfolio CI gate (fmt, validate, 6 mock tests, Trivy, Gitleaks, YAML, shellcheck)
make -C 07-Projects-Portfolio check-all PROJECT=azure/az-03-secure-vnet-global-peering-nsg

# 2. Run the project verify script in offline mode
bash 07-Projects-Portfolio/azure/az-03-secure-vnet-global-peering-nsg/demo/verify.sh
```

**Expected Output:**
- `Success! The configuration is valid.`
- `Success! 6 passed, 0 failed.`
- `0` HIGH/CRITICAL Trivy findings, `0` Gitleaks secrets.

---

## Part 2 — Ephemeral Live Azure Lab (`<$0.25` Total for a 30-Minute Demo)

```bash
cd 07-Projects-Portfolio/azure/az-03-secure-vnet-global-peering-nsg/iac

# Authenticate interactively (zero static service principal secrets)
az login --use-device-code

# Copy example vars (set enable_nat_gateway = false for a $0 static network skeleton!)
cp terraform.tfvars.example terraform.tfvars

terraform init
terraform plan -out=tfplan
terraform apply tfplan

# Run live Azure assertions (Connected peerings, zero public SSH/RDP, UDRs, 3 Private DNS links)
VERIFY_LIVE=true bash ../demo/verify.sh
```

---

## Part 3 — Portfolio Screenshot Checklist
Capture these 4 crisp Azure Portal screenshots before teardown:
1. **VNet Peering Blade (`vnet-az03-hubspoke-dev-hub`):** Both `peer-hub-to-spoke-app` (`Local`) and `peer-hub-to-spoke-dr-global` (`Global · eastus ↔ westus2`) showing `Connected` and `Allow forwarded traffic = Enabled`.
2. **Network Security Group (`nsg-az03-hubspoke-dev-spoke-data`):** Showing `AllowAppAsgToPostgres5432` (`asg-app -> asg-data`) + `DenyAllInbound` at priority `4096` and zero `22`/`3389` public rules.
3. **Route Table (`rt-az03-hubspoke-dev-spoke-app`):** Showing `10.32.0.0/16 -> VirtualAppliance (10.30.1.4)` with BGP propagation disabled.
4. **Private DNS Zone (`internal.az03.corp`):** Showing all 3 Virtual Network Links (`link-hub`, `link-spoke-app`, `link-spoke-dr`) in `Completed` state.

---

## Part 4 — Mandatory Cost-Safe Teardown
Always destroy immediately after capturing demo outputs so the NAT Gateway (`$0.045/hr`) never sits idle:

```bash
bash 07-Projects-Portfolio/azure/az-03-secure-vnet-global-peering-nsg/demo/destroy.sh
```
