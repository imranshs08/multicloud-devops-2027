#!/usr/bin/env bash
set -euo pipefail

# Cost-safe teardown script with interactive confirmation guard.
# Pass AUTO_APPROVE=yes only in non-interactive sandbox cleanup jobs.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(cd "${SCRIPT_DIR}/.." && pwd)"
IAC_DIR="${PROJECT_DIR}/iac"

echo "WARNING: This will destroy Terraform-managed cloud resources in: ${IAC_DIR}"

if [[ "${AUTO_APPROVE:-no}" != "yes" ]]; then
  read -r -p "Type DESTROY to confirm teardown: " CONFIRM
  if [[ "${CONFIRM}" != "DESTROY" ]]; then
    echo "Aborted. No resources were destroyed."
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

echo "=== Post-Destroy Orphan Audit Reminder ==="
echo "1. Verify zero stray Elastic IPs / Azure Public IPs or NAT Gateways."
echo "2. Verify zero unattached EBS volumes / Managed Disks or Load Balancers."
echo "3. Confirm billing dashboard shows \$0 idle burn."
