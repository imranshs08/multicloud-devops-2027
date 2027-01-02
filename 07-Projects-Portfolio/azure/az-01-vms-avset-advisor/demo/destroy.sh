#!/usr/bin/env bash
set -euo pipefail

# Cost-safe teardown script for AZ-1 with DESTROY confirmation,
# CanNotDelete lock warning, Recovery Services soft-delete hint, and orphan disk/NIC audit.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(cd "${SCRIPT_DIR}/.." && pwd)"
IAC_DIR="${PROJECT_DIR}/iac"

echo "WARNING: This will destroy all AZ-1 VMs, Managed Disks, Availability Set, VNet, and Backup Vault in: ${IAC_DIR}"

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

RG_NAME="$(cd "${IAC_DIR}" && terraform output -raw resource_group_name 2>/dev/null || echo "rg-az01-vm-avset-dev")"

if command -v az >/dev/null 2>&1; then
  LOCK_CNT="$(az lock list --resource-group "${RG_NAME}" --query "length(@)" -o tsv 2>/dev/null || echo 0)"
  if [[ "${LOCK_CNT}" -gt 0 ]]; then
    echo "ERROR: Resource Group '${RG_NAME}' has ${LOCK_CNT} active lock(s). Remove lock or set enable_delete_lock=false first." >&2
    exit 1
  fi
fi

(
  cd "${IAC_DIR}"
  terraform destroy -auto-approve
)

echo ""
echo "=== Post-Destroy Orphan Disk / NIC / Resource FinOps Audit ==="
if command -v az >/dev/null 2>&1; then
  az resource list --tag Project=AZ-1 --query "[].{name:name,type:type,rg:resourceGroup}" -o table || true
  echo "NOTE: If Recovery Services Vault soft-delete blocked vault deletion, disable soft-delete in the lab vault properties before re-running destroy."
else
  echo "TIP: Run 'az resource list --tag Project=AZ-1 -o table' to confirm zero lingering disks or NICs."
fi
