# Production Incident Runbook — AZ-4 (Entra IAM, RBAC, MFA & Key Vault)

> **SLO Reference:** [slo.yaml](slo.yaml) · **KQL Alerts:** [alerts.yaml](alerts.yaml) · **Dashboard:** [dashboard.json](dashboard.json)

---

## Incident 1: Application Receiving `403 Forbidden` from Key Vault After RBAC Change

- **Symptom:** `alert-az04-kv-repeated-403-forbidden` fires; workload logs show `Caller is not authorized to perform action on resource` or `Client address is not authorized` (`HTTP 403`).
- **Triage (First 3 Minutes):**
  ```bash
  # 1. Confirm Key Vault authorization mode & firewall rules
  az keyvault show --name "$KV_NAME" --resource-group "$RG_NAME" \
    --query "{rbac:properties.enableRbacAuthorization,defaultAction:properties.networkAcls.defaultAction,bypass:properties.networkAcls.bypass,ips:properties.networkAcls.ipRules}" -o json

  # 2. Verify effective RBAC assignment at Key Vault scope for the UAMI / Group
  KV_ID="$(az keyvault show --name "$KV_NAME" --resource-group "$RG_NAME" --query id -o tsv)"
  az role assignment list --assignee "$UAMI_PRINCIPAL_ID" --scope "$KV_ID" \
    --query "[].{role:roleDefinitionName,scope:scope}" -o table

  # 3. On an Azure VM/Pod using Managed Identity, inspect the IMDS token claims (oid, aud, exp)
  # curl -sS -H "Metadata:true" \
  #   "http://169.254.169.254/metadata/identity/oauth2/token?api-version=2018-02-01&resource=https://vault.azure.net&client_id=$UAMI_CLIENT_ID" \
  #   | jq -r '.access_token | split(".")[1] | @base64d | fromjson | {oid, aud, exp}'
  ```
- **Root Cause:** One of three classic Azure Key Vault failure modes:
  1. **RBAC propagation / cached token:** Azure RBAC data-plane assignments take 1–5 minutes (occasionally up to 10m) to propagate, and existing Managed Identity tokens cache stale claims until refreshed.
  2. **Wrong role or scope:** Workload was granted control-plane `Reader` (reads vault metadata only) instead of data-plane `Key Vault Secrets User`.
  3. **Network ACL block:** Caller IP is missing from `network_acls.ip_rules` (`default_action = "Deny"`).
- **Fix:**
  1. If assignment was just created, wait 2–5 minutes and recycle the pod/app token cache (or re-request token from IMDS).
  2. If `Key Vault Secrets User` is missing, reconcile via Terraform (`terraform apply`) — never patch manually in the portal.
  3. If blocked by firewall (`Client address is not authorized`), add the exact `/32` egress CIDR or attach a Private Endpoint via Terraform.
- **Prevention:** Add a post-RBAC retry/backoff loop during application startup, validate role assignments in `demo/verify.sh`, and alert on `>= 5` `403`s in 5 minutes via KQL.

---

## Incident 2: Accidental Secret Deletion and Soft-Delete Recovery

- **Symptom:** `alert-az04-kv-secret-delete-purge-or-acl-change` fires with `OperationName == "SecretDelete"`; downstream services fail with `SecretNotFound` (`HTTP 404`).
- **Triage (First 2 Minutes):**
  ```bash
  # 1. List soft-deleted secrets currently recoverable inside retention window (7–90 days)
  az keyvault secret list-deleted --vault-name "$KV_NAME" \
    --query "[].{name:name,deletedDate:deletedDate,scheduledPurgeDate:scheduledPurgeDate}" -o table

  # 2. Identify who triggered the deletion in Log Analytics (KQL)
  # AzureDiagnostics
  # | where ResourceProvider == "MICROSOFT.KEYVAULT" and OperationName in ("SecretDelete","SecretPurge")
  # | project TimeGenerated, Resource, OperationName, CallerIPAddress, identity_claim_oid_g, id_s
  ```
- **Root Cause:** Operator or faulty automation ran `az keyvault secret delete` on an active secret; `purge_protection_enabled = true` prevented permanent destruction.
- **Fix:**
  ```bash
  # 1. Recover the soft-deleted secret immediately (requires Key Vault Secrets Officer)
  az keyvault secret recover --vault-name "$KV_NAME" --name "$SECRET_NAME"

  # 2. Poll until recovery completes (usually 10–30 seconds)
  az keyvault secret show --vault-name "$KV_NAME" --name "$SECRET_NAME" --query "{name:name,enabled:attributes.enabled}" -o table
  ```
- **Prevention:** Restrict `Key Vault Secrets Officer` exclusively to `devops-admins` (never workloads), keep `purge_protection_enabled = true` in production, and route `SecretDelete` alerts directly to PagerDuty/Slack.

---

## Incident 3: Conditional Access MFA Lockout Recovery via Break-Glass Account

- **Symptom:** Administrators report `AADSTS53003: Access has been blocked by Conditional Access policies` after promoting `conditional_access_state` to `enabled` or during an MFA provider outage.
- **Triage (First 3 Minutes):**
  1. Do **NOT** delete the Conditional Access policy blindly; first inspect Entra ID Sign-In Logs (`Conditional Access` tab) to identify the exact policy GUID blocking authentication.
  2. Retrieve the cloud-only **Break-Glass Global Administrator** credentials from the physical/offline vault (account is explicitly listed in `var.break_glass_user_object_ids` → `excluded_users`).
- **Root Cause:** Overly broad Conditional Access inclusion (`All` users/apps) without excluding emergency accounts, or broken MFA factor registration / regional MFA service degradation.
- **Fix:**
  ```bash
  # 1. Sign in as the Break-Glass account (cloud-only *.onmicrosoft.com, FIDO2 key)
  az login --tenant "$TENANT_ID"

  # 2. Revert the Conditional Access policy to Report-Only via Microsoft Graph CLI / REST
  az rest --method PATCH \
    --uri "https://graph.microsoft.com/v1.0/identity/conditionalAccess/policies/${CA_POLICY_ID}" \
    --headers "Content-Type=application/json" \
    --body '{"state":"enabledForReportingButNotEnforced"}'

  # 3. Verify administrators can authenticate again, then reconcile state in Terraform
  ```
- **Prevention:** Always roll out new Conditional Access policies in `enabledForReportingButNotEnforced` (Report-Only) for at least 7 days, enforce `break_glass_user_object_ids` in Terraform, and configure a Sev-1 alert whenever a Break-Glass account signs in.
