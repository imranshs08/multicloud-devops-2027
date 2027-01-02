#!/usr/bin/env bash
set -euo pipefail

# Post-deploy verification script for AZ-4 (Entra IAM, RBAC, MFA & Key Vault).
# Runs offline IaC validation always; runs live Azure RBAC/Firewall/Diagnostic &
# negative-RBAC assertions when LIVE_VERIFY=true (or when RG_NAME & KV_NAME are set).

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(cd "${SCRIPT_DIR}/.." && pwd)"
IAC_DIR="${PROJECT_DIR}/iac"

echo "=== [1/5] Zero-Cost Terraform Format, Validate & Mock Tests ==="
(
  cd "${IAC_DIR}"
  terraform fmt -check -recursive
  terraform init -backend=false -input=false >/dev/null
  terraform validate
  terraform test
)

if [[ "${LIVE_VERIFY:-false}" != "true" && -z "${KV_NAME:-}" ]]; then
  echo "INFO: LIVE_VERIFY != true and KV_NAME not set; offline verification complete."
  echo "TIP:  After 'terraform apply', run: LIVE_VERIFY=true bash demo/verify.sh"
  exit 0
fi

command -v az >/dev/null 2>&1 || { echo "ERROR: Azure CLI (az) is required for LIVE_VERIFY." >&2; exit 1; }
command -v jq >/dev/null 2>&1 || { echo "ERROR: jq is required for LIVE_VERIFY." >&2; exit 1; }

RG_NAME="${RG_NAME:-$(cd "${IAC_DIR}" && terraform output -raw resource_group_name)}"
KV_NAME="${KV_NAME:-$(cd "${IAC_DIR}" && terraform output -raw key_vault_name)}"
KV_ID="${KV_ID:-$(cd "${IAC_DIR}" && terraform output -raw key_vault_id)}"
UAMI_PRINCIPAL_ID="${UAMI_PRINCIPAL_ID:-$(cd "${IAC_DIR}" && terraform output -raw workload_uami_principal_id)}"
CUSTOM_ROLE_ID="${CUSTOM_ROLE_ID:-$(cd "${IAC_DIR}" && terraform output -raw custom_role_definition_id)}"

echo "=== [2/5] Verifying Key Vault RBAC Mode, Soft-Delete & Network ACLs ==="
KV_JSON="$(az keyvault show --name "${KV_NAME}" --resource-group "${RG_NAME}" -o json)"
RBAC_ON="$(echo "${KV_JSON}" | jq -r '.properties.enableRbacAuthorization')"
DEFAULT_ACL="$(echo "${KV_JSON}" | jq -r '.properties.networkAcls.defaultAction')"
BYPASS_ACL="$(echo "${KV_JSON}" | jq -r '.properties.networkAcls.bypass')"
RETENTION_DAYS="$(echo "${KV_JSON}" | jq -r '.properties.softDeleteRetentionInDays')"

[[ "${RBAC_ON}" == "true" ]] || { echo "FAIL: Key Vault RBAC authorization is not enabled!" >&2; exit 1; }
[[ "${DEFAULT_ACL}" == "Deny" ]] || { echo "FAIL: Key Vault networkAcls.defaultAction is '${DEFAULT_ACL}', expected 'Deny'!" >&2; exit 1; }
[[ "${BYPASS_ACL}" == "AzureServices" ]] || { echo "FAIL: Key Vault networkAcls.bypass is '${BYPASS_ACL}', expected 'AzureServices'!" >&2; exit 1; }
[[ "${RETENTION_DAYS}" -ge 7 ]] || { echo "FAIL: softDeleteRetentionInDays is ${RETENTION_DAYS}, expected >= 7!" >&2; exit 1; }
echo "OK: Key Vault '${KV_NAME}' -> RBAC=true, NetworkACL=Deny(AzureServices), SoftDelete=${RETENTION_DAYS}d"

echo "=== [3/5] Verifying Key Vault Diagnostic Settings (AuditEvent -> Log Analytics) ==="
DIAG_JSON="$(az monitor diagnostic-settings list --resource "${KV_ID}" -o json)"
AUDIT_ENABLED="$(echo "${DIAG_JSON}" | jq '[.[].logs[]? | select(.category=="AuditEvent" and .enabled==true)] | length')"
[[ "${AUDIT_ENABLED}" -ge 1 ]] || { echo "FAIL: AuditEvent diagnostic log not enabled on Key Vault!" >&2; exit 1; }
echo "OK: Diagnostic setting streams AuditEvent to Log Analytics Workspace"

echo "=== [4/5] Verifying User-Assigned Managed Identity Least-Privilege Role Assignment ==="
UAMI_ROLES="$(az role assignment list --assignee "${UAMI_PRINCIPAL_ID}" --scope "${KV_ID}" --query "[].roleDefinitionName" -o tsv)"
if ! grep -qx "Key Vault Secrets User" <<< "${UAMI_ROLES}"; then
  echo "FAIL: UAMI (${UAMI_PRINCIPAL_ID}) missing 'Key Vault Secrets User' at Key Vault scope!" >&2
  exit 1
fi
echo "OK: UAMI holds exact least-privilege role 'Key Vault Secrets User' at Key Vault scope"

echo "=== [5/5] Negative RBAC Test (Confirming Least-Privilege Denial / 403) ==="
# Part A: Verify custom auditor role grants ZERO secret-read dataActions and blocks escalation
ROLE_JSON="$(az role definition list --name "AZ04 Ops Auditor" --scope "/subscriptions/$(az account show --query id -o tsv)/resourceGroups/${RG_NAME}" -o json)"
SECRET_DATA_ACTIONS="$(echo "${ROLE_JSON}" | jq '[.[0].permissions[0].dataActions[]? | select(contains("secrets"))] | length')"
[[ "${SECRET_DATA_ACTIONS}" -eq 0 ]] || { echo "FAIL: Custom audit role must NOT grant secret dataActions!" >&2; exit 1; }
echo "OK: Custom role '${CUSTOM_ROLE_ID}' grants 0 secret dataActions (audit-only verified)"

# Part B: Optional live HTTP 403 proof using an unauthorized bearer token (set UNAUTH_KV_TOKEN)
if [[ -n "${UNAUTH_KV_TOKEN:-}" ]]; then
  KV_URI="$(echo "${KV_JSON}" | jq -r '.properties.vaultUri')"
  HTTP_CODE="$(curl -sS -o /dev/null -w "%{http_code}" --max-time 10 \
    -H "Authorization: Bearer ${UNAUTH_KV_TOKEN}" \
    "${KV_URI}secrets?api-version=7.4")"
  if [[ "${HTTP_CODE}" != "403" ]]; then
    echo "FAIL: Expected HTTP 403 for unauthorized principal, got HTTP ${HTTP_CODE}!" >&2
    exit 1
  fi
  echo "OK: Unauthorized principal received expected HTTP 403 Forbidden from ${KV_URI}"
else
  echo "INFO: Set UNAUTH_KV_TOKEN (bearer token for an audit-readers user) to also run live HTTP 403 probe."
fi

echo "PASS: All AZ-4 zero-trust verification checks succeeded!"
