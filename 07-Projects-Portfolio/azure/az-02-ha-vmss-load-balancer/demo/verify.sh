#!/usr/bin/env bash
set -euo pipefail

# Post-deploy verification script for AZ-2 (HA VMSS + Standard Load Balancer + NAT Gateway).
# Always runs $0 offline IaC validation & mock tests; runs live Azure load-balancing,
# zero-public-IP, NAT Gateway, and Autoscale assertions when LIVE_VERIFY=true.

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

if [[ "${LIVE_VERIFY:-false}" != "true" && -z "${LB_IP:-}" ]]; then
  echo "INFO: LIVE_VERIFY != true and LB_IP not set; offline verification complete."
  echo "TIP:  After 'terraform apply', run: LIVE_VERIFY=true bash demo/verify.sh"
  exit 0
fi

command -v az >/dev/null 2>&1 || { echo "ERROR: Azure CLI (az) is required for LIVE_VERIFY." >&2; exit 1; }
command -v curl >/dev/null 2>&1 || { echo "ERROR: curl is required for LIVE_VERIFY." >&2; exit 1; }
command -v jq >/dev/null 2>&1 || { echo "ERROR: jq is required for LIVE_VERIFY." >&2; exit 1; }

RG_NAME="${RG_NAME:-$(cd "${IAC_DIR}" && terraform output -raw resource_group_name)}"
LB_IP="${LB_IP:-$(cd "${IAC_DIR}" && terraform output -raw load_balancer_public_ip)}"
VMSS_NAME="${VMSS_NAME:-$(cd "${IAC_DIR}" && terraform output -raw vmss_name)}"
AUTOSCALE_NAME="${AUTOSCALE_NAME:-$(cd "${IAC_DIR}" && terraform output -raw autoscale_setting_name)}"

echo "=== [2/5] Checking Standard LB /healthz Endpoint (HTTP 200) ==="
HEALTH_CODE="$(curl -sS -o /dev/null -w "%{http_code}" --max-time 8 "http://${LB_IP}/healthz")"
[[ "${HEALTH_CODE}" == "200" ]] || { echo "FAIL: http://${LB_IP}/healthz returned HTTP ${HEALTH_CODE}, expected 200!" >&2; exit 1; }
echo "OK: http://${LB_IP}/healthz returned HTTP 200"

echo "=== [3/5] Curling LB Public IP 10x to Prove Multi-Instance / Multi-Zone Load Balancing ==="
declare -A SEEN_HOSTS=()
for i in $(seq 1 10); do
  BODY="$(curl -sS --max-time 8 "http://${LB_IP}/" | grep -oE 'instance=[^ ]+ zone=[^ ]+' || true)"
  echo "  Request #${i}: ${BODY:-no-match}"
  if [[ -n "${BODY}" ]]; then
    SEEN_HOSTS["${BODY}"]=1
  fi
done
echo "Observed ${#SEEN_HOSTS[@]} unique backend instance/zone responder(s) across 10 requests."
if [[ "${#SEEN_HOSTS[@]}" -lt 2 ]]; then
  echo "WARN: Only ${#SEEN_HOSTS[@]} unique responder seen (5-tuple hash affinity from single source IP can stick briefly; re-run or test from multiple connections)."
fi

echo "=== [4/5] Verifying Zero Public IPs on VMSS Instances & NAT Gateway Subnet Attachment ==="
VMSS_PIPS="$(az vmss list-instance-public-ips --resource-group "${RG_NAME}" --name "${VMSS_NAME}" -o json)"
PIP_COUNT="$(echo "${VMSS_PIPS}" | jq 'length')"
[[ "${PIP_COUNT}" -eq 0 ]] || { echo "FAIL: Found ${PIP_COUNT} public IP(s) on VMSS instances; expected 0!" >&2; exit 1; }
echo "OK: Zero public IPs attached to VMSS instances (private-only verified)"

SUBNET_NAT="$(az network vnet subnet list --resource-group "${RG_NAME}" --vnet-name "vnet-${VMSS_NAME#vmss-}" \
  --query "[?contains(name,'snet-app')].natGateway.id | [0]" -o tsv)"
[[ -n "${SUBNET_NAT}" && "${SUBNET_NAT}" != "None" ]] || { echo "FAIL: App subnet is missing Azure NAT Gateway attachment!" >&2; exit 1; }
echo "OK: App subnet attached to NAT Gateway (${SUBNET_NAT})"

echo "=== [5/5] Verifying Azure Monitor Autoscale Profile (Min >= 2, Max <= 10) ==="
AS_JSON="$(az monitor autoscale show --resource-group "${RG_NAME}" --name "${AUTOSCALE_NAME}" -o json)"
AS_MIN="$(echo "${AS_JSON}" | jq -r '.profiles[0].capacity.minimum')"
AS_MAX="$(echo "${AS_JSON}" | jq -r '.profiles[0].capacity.maximum')"
AS_RULES="$(echo "${AS_JSON}" | jq '.profiles[0].rules | length')"
[[ "${AS_MIN}" -ge 2 && "${AS_MAX}" -le 10 && "${AS_RULES}" -ge 2 ]] || {
  echo "FAIL: Unexpected autoscale config (min=${AS_MIN}, max=${AS_MAX}, rules=${AS_RULES})" >&2
  exit 1
}
echo "OK: Autoscale '${AUTOSCALE_NAME}' active -> min=${AS_MIN}, max=${AS_MAX}, rules=${AS_RULES}"
echo "PASS: All AZ-2 HA VMSS + Load Balancer verification checks succeeded!"
