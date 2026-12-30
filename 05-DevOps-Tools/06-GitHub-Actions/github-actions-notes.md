# GitHub Actions + OIDC (Zero-Secret CI/CD) — Deep Field Manual & Visual Guide

> **Week:** `W28` (16h) · **Domain:** SCM & CI/CD / Cloud-Native Pipelines & Keyless Federation

### Definition & Analogy
**GitHub Actions** runs event-driven workflows (`.github/workflows/*.yml`) on hosted or self-hosted runners. Pairing Actions with **OIDC (*OpenID Connect*)** lets workflows exchange a signed short-lived JWT directly with **AWS STS / Azure Entra ID** — **eliminating static cloud access keys completely!** **Analogy:** A **temporary airport day-pass** issued after checking your passport — expires right after the flight (15–60 min), zero permanent vault keys left in drawers!

![GitHub Actions + OIDC Keyless Cloud Auth](images/github-actions-oidc.png)

### Production Hardened Workflow (AWS OIDC + SHA-Pinned + Trivy!)
```yaml
name: Build, Scan & Deploy (OIDC)
on:
  push:
    branches: [main]

permissions:
  contents: read          # Least privilege default!
  id-token: write         # Required for OIDC JWT!

concurrency:
  group: deploy-${{ github.ref }}
  cancel-in-progress: false   # Never cancel an active Terraform apply!

jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: production   # Manual approval gate!
    steps:
      - uses: actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683 # v4.2.2

      - uses: aws-actions/configure-aws-credentials@e3dd6a429d7300a6a4c199c26e0e11a68be831f4 # v4.0.2
        with:
          role-to-assume: arn:aws:iam::123456789012:role/gha-prod-deployer
          aws-region: ap-south-1

      - name: Verify short-lived identity & deploy
        run: |
          set -euo pipefail
          aws sts get-caller-identity
```

### Multi-Cloud & Security Gotchas
- **Restrict the IAM / Entra Trust Policy `sub` claim!** Never write `"token.actions.githubusercontent.com:sub": "repo:org/*"` — pin exact **`repo:org/app:environment:production`** or **`ref:refs/heads/main`**!
- **NEVER mix `pull_request_target` + `actions/checkout` of fork PR head SHA** — attackers steal repo secrets via a malicious PR (**pwn-request** vulnerability!).
- **Reusable Workflows (`workflow_call`)** keep 50 repos DRY; **`concurrency:`** prevents overlapping Terraform deploys.

### 2 Real-World Incident Playbooks
1. **OIDC Returns `Not authorized to perform sts:AssumeRoleWithWebIdentity`:** Check Trust Policy **`aud`** (`sts.amazonaws.com`) and exact **`sub`** string (note: adding `environment: production` changes `sub` from `ref:refs/heads/main` → **`environment:production`**!).
2. **Fork PR Could Steal Production Secrets:** Caught `pull_request_target` checking out `github.event.pull_request.head.sha`; replaced with standard `pull_request` (zero secrets exposed to forks!).

### 5 Senior 5-YOE Interview Q&As
1. **Why is OIDC massively better than storing `AWS_ACCESS_KEY_ID` in GitHub Secrets?** Zero long-lived credentials to leak or rotate; short-lived tokens auto-expire in 15–60 min; IAM trust policies enforce exact repo, branch, and environment claims; every API call is uniquely attributed in CloudTrail.
2. **Why pin Actions by 40-char SHA instead of `@v4`?** Tags are mutable — a compromised upstream action could repoint `@v4` to exfiltrate secrets. Full SHAs are immutable (keep updated via Dependabot!).
3. **Why does `environment: production` break an existing AWS OIDC trust policy?** Because GitHub changes the JWT **`sub`** claim to `repo:org/repo:environment:production` whenever a job references an Environment! Update the trust condition to match.
4. **`pull_request` vs `pull_request_target`?** `pull_request` runs untrusted fork code **without secrets** (safe). `pull_request_target` runs in the base repo context **with secrets** — never check out & execute fork code inside it!
5. **`concurrency` setting for Terraform CI?** Set `cancel-in-progress: false` on applies so GitHub queues the second run instead of killing an active `terraform apply` mid-flight and corrupting/locking state!
