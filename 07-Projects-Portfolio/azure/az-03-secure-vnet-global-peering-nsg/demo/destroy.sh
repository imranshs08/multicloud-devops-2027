#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
IAC_DIR="$(cd "${SCRIPT_DIR}/../iac" && pwd)"

echo "WARNING: This will destroy ALL Azure resources deployed by AZ-3 (Primary & DR Resource Groups, NAT Gateway, Public IP, Peerings, Private DNS)."
read -r -p "Type DESTROY to confirm teardown: " CONFIRM
if [[ "${CONFIRM}" != "DESTROY" ]]; then
  echo "Aborted — nothing was destroyed."
  exit 1
fi

PRIMARY_RG="$(terraform -chdir="${IAC_DIR}" output -raw primary_resource_group 2>/dev/null || true)"
DR_RG="$(terraform -chdir="${IAC_DIR}" output -raw dr_resource_group 2>/dev/null || true)"

terraform -chdir="${IAC_DIR}" destroy -auto-approve

echo "=== Orphan Resource Audit ==="
if [[ -n "${PRIMARY_RG}" ]] && az group exists --name "${PRIMARY_RG}" | grep -q "true"; then
  echo "WARNING: Primary RG ${PRIMARY_RG} still exists — check az group delete."
else
  echo "OK: Primary RG cleanly removed."
fi

if [[ -n "${DR_RG}" ]] && az group exists --name "${DR_RG}" | grep -q "true"; then
  echo "WARNING: DR RG ${DR_RG} still exists — check az group delete."
else
  echo "OK: DR RG cleanly removed."
fi

echo "DONE: AZ-3 teardown complete ($0 ongoing spend)."
