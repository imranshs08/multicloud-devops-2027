#!/usr/bin/env bash
set -euo pipefail

# Cost-safe teardown script for AZ-2 with explicit DESTROY confirmation
# and post-destroy orphan check for Public IPs, NAT Gateways, and Load Balancers.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(cd "${SCRIPT_DIR}/.." && pwd)"
IAC_DIR="${PROJECT_DIR}/iac"

echo "WARNING: This will destroy all AZ-2 Azure VMSS, Load Balancer, NAT Gateway, and Public IP resources in: ${IAC_DIR}"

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

RG_NAME="$(cd "${IAC_DIR}" && terraform output -raw resource_group_name 2>/dev/null || echo "rg-az02-ha-vmss-dev")"

(
  cd "${IAC_DIR}"
  terraform destroy -auto-approve
)

echo ""
echo "=== Post-Destroy Orphan FinOps Audit (Public IPs / NAT Gateways / Load Balancers) ==="
if command -v az >/dev/null 2>&1; then
  echo "Checking for any remaining resources tagged Project=AZ-2 in active subscription:"
  az resource list --tag Project=AZ-2 --query "[].{name:name,type:type,rg:resourceGroup}" -o table || true
  echo "Checking if Resource Group '${RG_NAME}' still exists:"
  az group exists --name "${RG_NAME}" || true
else
  echo "TIP: Run 'az resource list --tag Project=AZ-2 -o table' to confirm zero lingering billable resources."
fi
