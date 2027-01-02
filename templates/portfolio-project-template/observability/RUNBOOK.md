# Production Incident Runbook — PROJECT_ID

> **SLO Reference:** [slo.yaml](slo.yaml) · **Alert Rules:** [alerts.yaml](alerts.yaml) · **Dashboard:** [dashboard.json](dashboard.json)

---

## Incident 1: Elevated 5xx Error Rate or Gateway Timeouts

- **Symptom:** `HighErrorRateFastBurn` fires (>2% 5xx for 5m); users report HTTP `502 Bad Gateway`, `503 Service Unavailable`, or `504 Gateway Timeout`.
- **Triage (First 3 Minutes):**
  ```bash
  # Check live endpoint HTTP status and upstream timing
  curl -sS -o /dev/null -w "code=%{http_code} dns=%{time_namelookup}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s\n" "${ENDPOINT_URL:-https://example.invalid}"

  # Check recent deployments or unhealthy pods/instances
  kubectl get pods -A --field-selector=status.phase!=Running
  # AWS: aws elbv2 describe-target-health --target-group-arn "$TG_ARN"
  # Azure: az monitor activity-log list --offset 1h --output table
  ```
- **Root Cause:** Unhealthy backend targets after a bad release, exhausted connection pool, or mismatched health-check path/port between ingress and compute.
- **Fix:**
  1. Roll back to the last known-good revision (`kubectl rollout undo`, Argo CD rollback, or previous launch template/image digest).
  2. Verify health probes return HTTP `200` within `<2s` and error rate drops below `0.1%`.
- **Prevention:** Add automated canary analysis or post-deploy smoke assertions (`demo/verify.sh`) and enforce readiness probes before shifting traffic.

---

## Incident 2: Latency Spike and Compute Saturation

- **Symptom:** `HighP95Latency` fires (`p95 > 500ms` for 10m); CPU >85%, memory pressure, or OOMKills observed on compute nodes.
- **Triage:**
  ```bash
  # Inspect resource saturation and throttling
  kubectl top pods -A --sort-by=cpu
  kubectl describe pod -n "${NAMESPACE:-default}" "${POD_NAME:-app}" | grep -E "OOMKilled|CrashLoop|Limits|Requests"
  # Linux host fallback: vmstat 1 5 && dmesg -T | grep -i -E "oom|killed process" | tail -n 10
  ```
- **Root Cause:** Traffic burst without horizontal autoscaling headroom, CPU throttling from overly tight limits, or N+1 slow database queries.
- **Fix:**
  1. Increase replica/instance count immediately (`kubectl scale` / ASG / VMSS capacity bump).
  2. Right-size memory limits and enable HPA/VMSS autoscale rules targeting 65–70% CPU/memory.
- **Prevention:** Run load tests before major launches, set PodDisruptionBudgets (`minAvailable`), and alert on sustained saturation before OOM occurs.

---

## Incident 3: TLS, DNS, or Identity Authentication Failure

- **Symptom:** `TargetDownOrUnhealthy` fires or clients/pipelines fail with `x509: certificate expired`, `NXDOMAIN`, or cloud `403 Forbidden / AuthorizationFailed`.
- **Triage:**
  ```bash
  # Inspect TLS certificate chain and expiry
  openssl s_client -servername "${HOST:-example.com}" -connect "${HOST:-example.com}:443" </dev/null 2>/dev/null \
    | openssl x509 -noout -subject -issuer -dates

  # Verify DNS resolution and authoritative TTL
  dig +short "${HOST:-example.com}" A AAAA CNAME

  # Verify active cloud identity (no static keys)
  # aws sts get-caller-identity
  # az account show --query "{name:name,user:user.name,state:state}" -o table
  ```
- **Root Cause:** Expired/unrenewed TLS certificate, misconfigured DNS CNAME/ALIAS record, or drifted OIDC trust `sub` claim / RBAC role assignment.
- **Fix:**
  1. Renew or re-associate managed certificate (ACM / Key Vault / cert-manager) and verify DNS validation records.
  2. Re-apply IaC RBAC/IAM role bindings via `terraform plan && terraform apply` after auditing the diff.
- **Prevention:** Alert 30 days before certificate expiry, manage all DNS and IAM/RBAC definitions exclusively in Terraform, and prohibit manual console policy edits.
