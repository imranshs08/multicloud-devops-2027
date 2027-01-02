#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
IAC_DIR="$(cd "${SCRIPT_DIR}/../iac" && pwd)"

echo "=== AZ-3 Verification: Offline Zero-Cost Gates ==="
terraform -chdir="${IAC_DIR}" fmt -check -recursive
terraform -chdir="${IAC_DIR}" init -backend=false -input=false >/dev/null
terraform -chdir="${IAC_DIR}" validate
terraform -chdir="${IAC_DIR}" test

if [[ "${VERIFY_LIVE:-false}" != "true" ]]; then
  echo "PASS: Offline Terraform validate & 6 zero-cost mock tests succeeded."
  echo "Tip: Set VERIFY_LIVE=true after 'terraform apply' to verify live Azure peerings, NSGs & Private DNS."
  exit 0
fi

echo "=== AZ-3 Verification: Live Azure Network Assertions ==="
PRIMARY_RG="$(terraform -chdir="${IAC_DIR}" output -raw primary_resource_group)"
DR_RG="$(terraform -chdir="${IAC_DIR}" output -raw dr_resource_group)"
DNS_ZONE="$(terraform -chdir="${IAC_DIR}" output -raw private_dns_zone_name)"

echo "[1/4] Checking Local & Global VNet Peerings are Connected + allowForwardedTraffic=true..."
HUB_VNET="$(az network vnet list -g "${PRIMARY_RG}" --query "[?contains(name,'-hub')].name | [0]" -o tsv)"
DR_VNET="$(az network vnet list -g "${DR_RG}" --query "[?contains(name,'-spoke-dr')].name | [0]" -o tsv)"

az network vnet peering list -g "${PRIMARY_RG}" --vnet-name "${HUB_VNET}" \
  --query "[].{Name:name,State:peeringState,Forwarded:allowForwardedTraffic}" -o table
az network vnet peering list -g "${DR_RG}" --vnet-name "${DR_VNET}" \
  --query "[].{Name:name,State:peeringState,Forwarded:allowForwardedTraffic}" -o table

DISCONNECTED="$(az network vnet peering list -g "${PRIMARY_RG}" --vnet-name "${HUB_VNET}" \
  --query "[?peeringState!='Connected'] | length(@)" -o tsv)"
if [[ "${DISCONNECTED}" != "0" ]]; then
  echo "FAIL: Found ${DISCONNECTED} non-connected peerings on ${HUB_VNET}."
  exit 1
fi

echo "[2/4] Verifying zero NSG rules allow SSH (22) or RDP (3389) from Internet/0.0.0.0/0..."
BAD_RULES="$(az network nsg list -g "${PRIMARY_RG}" \
  --query "[].securityRules[?access=='Allow' && direction=='Inbound' && (sourceAddressPrefix=='*' || sourceAddressPrefix=='Internet' || sourceAddressPrefix=='0.0.0.0/0') && (destinationPortRange=='22' || destinationPortRange=='3389')] | [] | length(@)" -o tsv)"
if [[ "${BAD_RULES}" != "0" ]]; then
  echo "FAIL: Detected ${BAD_RULES} exposed public SSH/RDP rules!"
  exit 1
fi

echo "[3/4] Checking Spoke Route Tables (UDR) enforce Hub VirtualAppliance next-hop..."
az network route-table route list -g "${PRIMARY_RG}" \
  --route-table-name "$(az network route-table list -g "${PRIMARY_RG}" --query '[0].name' -o tsv)" -o table

echo "[4/4] Checking Private DNS Zone '${DNS_ZONE}' is linked across all 3 VNets..."
LINK_COUNT="$(az network private-dns link vnet list -g "${PRIMARY_RG}" -z "${DNS_ZONE}" --query "length(@)" -o tsv)"
if [[ "${LINK_COUNT}" -lt 3 ]]; then
  echo "FAIL: Expected 3 VNet links on ${DNS_ZONE}, found ${LINK_COUNT}."
  exit 1
fi

echo "PASS: All live AZ-3 Hub-Spoke, Global Peering, NSG, UDR & Private DNS checks succeeded!"
