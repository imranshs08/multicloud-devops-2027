#!/usr/bin/env bash
set -euo pipefail

# Cost-safe teardown script for AZ-4 with explicit DESTROY confirmation
# and soft-deleted Key Vault audit reminder.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(cd "${SCRIPT_DIR}/.." && pwd)"
IAC_DIR="${PROJECT_DIR}/iac"

echo "WARNING: This will destroy all AZ-4 Azure & Entra ID resources managed by Terraform in: ${IAC_DIR}"

if [[ "${AUTO_APPROVE:-no}" != "yes" ]]; then
  read -r -p "Type DESTROY to confirm teardown: " CONFIRM
  if [[ "${CONFIRM}" != "DESTROY" ]]; then
    echo "Aborted. No Azure resources were destroyed."
    exit 0
  fi
fi

if [[ ! -d "${IAC_DIR}/.terraform" ]]; then
  echo "INFO: No initialized .terraform directory found in ${IAC_DIR}; nothing to destroy."
  exit 0
fi

(
  cd "${IAC_DIR}"
  terraform destroy -auto-approve
)

echo ""
echo "=== Post-Destroy Soft-Deleted Key Vault & FinOps Audit ==="
if command -v az >/dev/null 2>&1; then
  echo "Checking soft-deleted Key Vaults in active subscription (cost = \$0 while soft-deleted):"
  az keyvault list-deleted --query "[].{name:name,location:properties.location,purgeDate:properties.scheduledPurgeDate,purgeProtection:properties.purgeProtectionEnabled}" -o table || true
  echo ""
  echo "NOTE: If purge_protection_enabled was false in lab mode and you want to clear the soft-deleted entry:"
  echo "      az keyvault purge --name <vault-name> --location <region>"
else
  echo "TIP: Run 'az keyvault list-deleted -o table' to confirm soft-delete state and \$0 active resources."
fi
