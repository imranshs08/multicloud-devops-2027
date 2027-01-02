# 3-Minute Demo Walkthrough — PROJECT_ID

> Use this script during recruiter screens, technical interviews, or Loom/screen-share demos to walk cleanly from architecture to live proof and `$0` teardown.

## Pre-Demo Checklist (30 Seconds)
- [ ] Run `make -C ../.. validate PROJECT=<cloud>/<slug>` and confirm green output.
- [ ] Open [../architecture/diagram.png](../architecture/diagram.png) and [../architecture/ADR.md](../architecture/ADR.md) side by side.
- [ ] Confirm cloud CLI session is active via short-lived OIDC/SSO (never display account IDs or tokens on screen).

## Live Walkthrough Script

1. **0:00–0:45 — Problem & Architecture (`architecture/diagram.png`):**
   - State the production requirement, failure boundary (Multi-AZ / least privilege), and one trade-off from `ADR.md`.
2. **0:45–1:45 — IaC, Policy & Supply-Chain Proof (`iac/` + `cicd/`):**
   - Show pinned provider versions, input validation blocks, mandatory 5-tag `common_tags`, and run `terraform test` (`$0` mock test pass).
   - Highlight OIDC authentication (`id-token: write`, read-only default `GITHUB_TOKEN`) and Trivy/Gitleaks gates.
3. **1:45–2:30 — Live Verification & Observability (`demo/verify.sh` + `observability/`):**
   - Run `bash demo/verify.sh` to prove health/security checks pass.
   - Show SLO burn-rate alerts (`observability/alerts.yaml`) and Incident #1 triage in `observability/RUNBOOK.md`.
4. **2:30–3:00 — FinOps Cleanup (`demo/destroy.sh`):**
   - Run `bash demo/destroy.sh` to demonstrate repeatable, zero-orphan teardown discipline.

## Evidence Screenshots to Capture (Optional)
- [ ] `terraform plan` / `terraform test` green output
- [ ] Live health check output from `demo/verify.sh`
- [ ] Observability dashboard / alert rule view
- [ ] Clean `terraform destroy` output (`0` remaining billable resources)
