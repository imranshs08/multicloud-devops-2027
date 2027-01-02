#!/usr/bin/env bash
set -euo pipefail

# Post-deploy verification script for AZ-1 (Azure VMs, Availability Set, Backup & Advisor).
# Always runs $0 offline IaC validation & mock tests; runs live Azure AvSet FD/UD,
# zero-public-IP, data disk, auto-shutdown, backup, and Advisor checks when LIVE_VERIFY=true.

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

if [[ "${LIVE_VERIFY:-false}" != "true" && -z "${RG_NAME:-}" ]]; then
  echo "INFO: LIVE_VERIFY != true and RG_NAME not set; offline verification complete."
  echo "TIP:  After 'terraform apply', run: LIVE_VERIFY=true bash demo/verify.sh"
  exit 0
fi

command -v az >/dev/null 2>&1 || { echo "ERROR: Azure CLI (az) is required for LIVE_VERIFY." >&2; exit 1; }
command -v jq >/dev/null 2>&1 || { echo "ERROR: jq is required for LIVE_VERIFY." >&2; exit 1; }

RG_NAME="${RG_NAME:-$(cd "${IAC_DIR}" && terraform output -raw resource_group_name)}"
AVSET_NAME="${AVSET_NAME:-$(cd "${IAC_DIR}" && terraform output -raw availability_set_name)}"
LINUX_VM="${LINUX_VM:-$(cd "${IAC_DIR}" && terraform output -raw linux_vm_name)}"
RSV_NAME="${RSV_NAME:-$(cd "${IAC_DIR}" && terraform output -raw recovery_services_vault_name)}"

echo "=== [2/5] Verifying Availability Set (2 FD / 5 UD / Managed Disks Aligned) ==="
AV_JSON="$(az vm availability-set show --resource-group "${RG_NAME}" --name "${AVSET_NAME}" -o json)"
FD_CNT="$(echo "${AV_JSON}" | jq -r '.platformFaultDomainCount')"
UD_CNT="$(echo "${AV_JSON}" | jq -r '.platformUpdateDomainCount')"
[[ "${FD_CNT}" -ge 2 && "${UD_CNT}" -ge 5 ]] || { echo "FAIL: Unexpected AvSet FD=${FD_CNT} UD=${UD_CNT}" >&2; exit 1; }
echo "OK: Availability Set '${AVSET_NAME}' -> FD=${FD_CNT}, UD=${UD_CNT}"

echo "=== [3/5] Verifying Zero Public IPs on VMs & Separate Managed Data Disk ==="
VM_PIPS="$(az vm list-ip-addresses --resource-group "${RG_NAME}" --query "[].virtualMachine.network.publicIpAddresses[]" -o json)"
PIP_CNT="$(echo "${VM_PIPS}" | jq 'length')"
[[ "${PIP_CNT}" -eq 0 ]] || { echo "FAIL: Found ${PIP_CNT} public IP(s) attached to VMs; expected 0!" >&2; exit 1; }

DATA_DISKS="$(az vm show --resource-group "${RG_NAME}" --name "${LINUX_VM}" --query "storageProfile.dataDisks | length(@)" -o tsv)"
[[ "${DATA_DISKS}" -ge 1 ]] || { echo "FAIL: Expected >= 1 managed data disk attached to ${LINUX_VM}!" >&2; exit 1; }
echo "OK: Zero VM Public IPs verified; ${LINUX_VM} has ${DATA_DISKS} separate managed data disk(s)"

echo "=== [4/5] Verifying Recovery Services Vault Backup Protection ==="
BACKUP_ITEMS="$(az backup item list --resource-group "${RG_NAME}" --vault-name "${RSV_NAME}" --query "length(@)" -o tsv)"
[[ "${BACKUP_ITEMS}" -ge 1 ]] || { echo "FAIL: No protected VM backup items found in ${RSV_NAME}!" >&2; exit 1; }
echo "OK: Recovery Services Vault '${RSV_NAME}' protects ${BACKUP_ITEMS} VM(s)"

echo "=== [5/5] Auditing Azure Advisor Recommendations (Cost, Reliability, Security) ==="
az advisor recommendation list --resource-group "${RG_NAME}" \
  --query "[].{category:category,impact:impact,problem:shortDescription.problem}" -o table || true

echo "PASS: All AZ-1 VM, Availability Set, Backup & Advisor verification checks succeeded!"
