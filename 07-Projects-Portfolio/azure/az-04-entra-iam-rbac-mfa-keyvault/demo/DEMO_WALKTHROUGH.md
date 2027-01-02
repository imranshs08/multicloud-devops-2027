# 3-Minute Demo Walkthrough — AZ-4 (Entra IAM, RBAC, MFA & Key Vault)

> Structured script for technical interviews, portfolio recordings, and AZ-104 lab sign-off.

---

## Step 1 — Zero-Cost Offline Proof (`$0` Cloud Spend, 45 Seconds)

```bash
cd 07-Projects-Portfolio
make check-all PROJECT=azure/az-04-entra-iam-rbac-mfa-keyvault
```

**Expected Output:**
- `terraform fmt -check -recursive` & `terraform validate`: `Success! The configuration is valid.`
- `trivy config --severity HIGH,CRITICAL`: `0 misconfigurations`
- `gitleaks`: `no leaks found`
- `terraform test` (`iac/tests/az04.tftest.hcl`): `6 passed, 0 failed` (RBAC mode enforced, network ACL default `Deny`, zero `*` wildcards in custom role, 5 mandatory tags, Conditional Access Report-Only default, invalid inputs rejected).

---

## Step 2 — Live Azure Sandbox Deploy (60 Seconds)

```bash
az login
cd 07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault/iac
cp terraform.tfvars.example terraform.tfvars
# Optional: add your workstation public IP /32 to allowed_ip_cidrs and set purge_protection_enabled = false for disposable lab
terraform init
terraform plan -out=tfplan
terraform apply tfplan
```

**Expected Key Outputs (`terraform output`):**
- `resource_group_name = "rg-az04-iam-kv-dev"`
- `key_vault_name = "kv-az04-dev-<6chars>"`
- `workload_uami_client_id = "<guid>"`
- `conditional_access_policy_state = "disabled-by-flag"` *(or `enabledForReportingButNotEnforced` on P1/P2)*

---

## Step 3 — Live Zero-Trust Verification & Negative RBAC Test (45 Seconds)

```bash
cd ..
LIVE_VERIFY=true bash demo/verify.sh
```

**Expected Output:**
```text
OK: Key Vault 'kv-az04-dev-xxxxxx' -> RBAC=true, NetworkACL=Deny(AzureServices), SoftDelete=7d
OK: Diagnostic setting streams AuditEvent to Log Analytics Workspace
OK: UAMI holds exact least-privilege role 'Key Vault Secrets User' at Key Vault scope
OK: Custom role '...' grants 0 secret dataActions (audit-only verified)
PASS: All AZ-4 zero-trust verification checks succeeded!
```

Optional live `403 Forbidden` proof using an `audit-readers` user token:
```bash
# Acquire a Key Vault token as an audit-readers member (who lacks Key Vault Secrets User)
UNAUTH_KV_TOKEN="$(az account get-access-token --resource https://vault.azure.net --query accessToken -o tsv)"
LIVE_VERIFY=true UNAUTH_KV_TOKEN="$UNAUTH_KV_TOKEN" bash demo/verify.sh
```

---

## Step 4 — Cost-Safe Teardown & Soft-Delete Audit (30 Seconds)

```bash
bash demo/destroy.sh
```

Type `DESTROY` at the confirmation prompt and review the `az keyvault list-deleted` output confirming `$0` active billable resources remain.

---

## Portfolio Screenshot Checklist
- [ ] `make check-all` output showing `6 passed, 0 failed` mock tests + `0` Trivy findings
- [ ] Azure Portal → Key Vault **Access configuration** showing `Azure role-based access control (recommended)`
- [ ] Azure Portal → Key Vault **Networking** showing `default_action = Deny` + `AzureServices` bypass
- [ ] Log Analytics query showing `AzureDiagnostics` `AuditEvent` (`403` / `SecretGet`)
- [ ] Clean `demo/destroy.sh` + `az keyvault list-deleted` confirmation
