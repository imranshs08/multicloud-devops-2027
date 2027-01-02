# 3-Minute Demo Walkthrough — AZ-1 (Azure VMs, Availability Set & Advisor)

> Step-by-step live walkthrough proving zero-cost mock tests, private-only Linux + Windows VMs across Fault Domains, Managed Data Disks, Azure Backup, and Azure Advisor governance.

---

## Step 1 — Zero-Cost Offline Proof (`$0`, 45 Seconds)

```bash
cd 07-Projects-Portfolio
make check-all PROJECT=azure/az-01-vms-avset-advisor
```

**Expected Output:**
- `terraform fmt -check -recursive` & `terraform validate`: `Success! The configuration is valid.`
- `trivy config --severity HIGH,CRITICAL`: `0 misconfigurations`
- `gitleaks`: `no leaks found`
- `terraform test` (`iac/tests/az01.tftest.hcl`): `5 passed, 0 failed` (2 FD / 5 UD AvSet, zero VM Public IPs, SSH key only, 32 GiB `ReadOnly` data disk, `23:00` auto-shutdown, prod Bastion & `CanNotDelete` lock toggles, input validation rejections, 5 mandatory tags).

---

## Step 2 — Live Azure Sandbox Deploy (3–4 Minutes)

```bash
az login
cd 07-Projects-Portfolio/azure/az-01-vms-avset-advisor/iac
cp terraform.tfvars.example terraform.tfvars
# Update ssh_public_key in terraform.tfvars (set deploy_windows_vm = false for Linux-only ultra-low-cost lab)
# If deploying Windows VM too, supply password via env var ONLY (never commit):
#   export TF_VAR_windows_admin_password="<strong-16-char-password>"

terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

---

## Step 3 — Live Verification & Azure Advisor Audit (45 Seconds)

```bash
cd ..
LIVE_VERIFY=true bash demo/verify.sh
```

**Expected Output:**
```text
OK: Availability Set 'avset-az01-vm-avset-dev' -> FD=2, UD=5
OK: Zero VM Public IPs verified; vm-lnx-az01-vm-avset-dev has 1 separate managed data disk(s)
OK: Recovery Services Vault 'rsv-az01-vm-avset-dev' protects 1 VM(s)
PASS: All AZ-1 VM, Availability Set, Backup & Advisor verification checks succeeded!
```

---

## Step 4 — Cost-Safe Cleanup & Orphan Disk Audit (30 Seconds)

```bash
bash demo/destroy.sh
```

Type `DESTROY` at the prompt and verify `az resource list --tag Project=AZ-1 -o table` returns zero lingering disks or NICs.

---

## Portfolio Screenshot Checklist
- [ ] `make check-all` output (`5 passed, 0 failed` mock tests + `0` Trivy/Gitleaks findings)
- [ ] Azure Portal → Availability Set showing Linux VM (FD 0 / UD 0) and Windows VM (FD 1 / UD 1)
- [ ] Azure Portal → Linux VM → **Disks** showing separate OS disk (`ReadWrite`) + 32 GiB data disk (`ReadOnly`)
- [ ] Azure Portal → VM → **Auto-shutdown** (`23:00 IST`) + **Recovery Services Vault** backup policy
- [ ] `az advisor recommendation list` + clean `demo/destroy.sh` output
