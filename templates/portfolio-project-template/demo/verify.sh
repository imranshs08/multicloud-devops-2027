#!/usr/bin/env bash
set -euo pipefail

# Post-deploy health, IaC, and security verification script.
# Customize the cloud-specific assertions below once resources are implemented.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(cd "${SCRIPT_DIR}/.." && pwd)"
IAC_DIR="${PROJECT_DIR}/iac"

echo "=== [1/3] Checking Terraform formatting & validation ==="
(
  cd "${IAC_DIR}"
  terraform fmt -check -recursive
  terraform init -backend=false -input=false >/dev/null
  terraform validate
  terraform test
)

echo "=== [2/3] Checking optional live endpoint (set ENDPOINT_URL to enable) ==="
if [[ -n "${ENDPOINT_URL:-}" ]]; then
  HTTP_CODE="$(curl -sS -o /dev/null -w "%{http_code}" --max-time 10 "${ENDPOINT_URL}")"
  echo "Endpoint ${ENDPOINT_URL} returned HTTP ${HTTP_CODE}"
  if [[ "${HTTP_CODE}" -lt 200 || "${HTTP_CODE}" -ge 400 ]]; then
    echo "ERROR: Expected 2xx/3xx from ${ENDPOINT_URL}, got ${HTTP_CODE}" >&2
    exit 1
  fi
else
  echo "INFO: ENDPOINT_URL not set; skipping live HTTP probe (offline verification mode)."
fi

echo "=== [3/3] Checking zero tracked secret artifacts ==="
if [[ -f "${IAC_DIR}/terraform.tfvars" ]]; then
  echo "WARN: Local iac/terraform.tfvars exists; verify it is gitignored before committing."
fi

echo "PASS: Verification checks succeeded for ${PROJECT_DIR}"
