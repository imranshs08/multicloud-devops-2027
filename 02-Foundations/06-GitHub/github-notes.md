# GitHub (PR Governance, Rulesets, Security & Collaboration) — Deep Field Manual & Visual Guide

> **Week:** `W03` (shared 10h w/ Git) · **Domain:** Foundations / Enterprise Collaboration & Supply-Chain Security  
> **Progress:** **0 / 1 video watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## Table of Contents
1. [Enterprise PR Lifecycle, Branch Rulesets & `CODEOWNERS`](#1-pr-lifecycle-rulesets--codeowners)
2. [Auth Hygiene: SSH (`ed25519`), Fine-Grained PATs & OIDC](#2-auth-hygiene-ssh-pats--oidc)
3. [Repository Security: Secret Scanning, Push Protection, Dependabot & CodeQL](#3-security-secret-scanning-dependabot--codeql)
4. [Merge Strategies, Releases & GitHub CLI (`gh`)](#4-merge-strategies-releases--gh-cli)
5. [2 Real-World Production Incident Playbooks](#5-real-world-production-incident-playbooks)
6. [Senior 5-YOE Interview Questions & Model Answers](#6-senior-5-yoe-interview-questions--model-answers)

---

## 1. PR Lifecycle, Rulesets & `CODEOWNERS`

### Definition
**GitHub Rulesets** (modern successor to Branch Protection Rules) enforce non-bypassable controls on critical branches (`main`, `release/*`): mandatory PRs, approving reviews from **`CODEOWNERS`**, passing CI/SAST checks, signed commits, merge queues, and zero force-pushes or deletions.

### Analogy
**Bank vault dual-approval:** No engineer walks straight into the vault (`main`) alone — every deposit goes through the inspection counter (**PR + CI + security scans + `CODEOWNERS` sign-off**) before the door unlocks.

![Enterprise GitHub PR Lifecycle, Rulesets & Security](images/github-pr-security-flow.png)

### Sample `.github/CODEOWNERS`
```text
# Default owners for everything
*                       @org/platform-sre

# Sensitive infra & security files require senior team sign-off
/terraform/             @org/cloud-infra @org/security-leads
/.github/workflows/     @org/devsecops
/k8s/prod/              @org/platform-sre
```

---

## 2. Auth Hygiene: SSH, Fine-Grained PATs & Keyless OIDC
- **Local Developer CLI:** **`ed25519` SSH key** (passphrase-protected) — fast, modern cryptography, zero plaintext tokens in Git config!
- **Automation / API Scripts:** **Fine-grained PAT** (scoped to **1 repo**, read-only where possible, **30–90 day expiry**) — never classic `repo`-wide immortal tokens!
- **CI/CD → AWS / Azure:** **OIDC (*OpenID Connect*)** federated short-lived tokens — **zero stored `AWS_ACCESS_KEY_ID` or Azure client secrets!**

![GitHub Keyless OIDC Federation & Supply-Chain Hardening](images/github-oidc-jwt-supply-chain.svg)

### Exact OIDC `sub` Claim Scoping Example (AWS IAM Trust Policy)
```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Principal": { "Federated": "arn:aws:iam::<ACCOUNT_ID>:oidc-provider/token.actions.githubusercontent.com" },
      "Action": "sts:AssumeRoleWithWebIdentity",
      "Condition": {
        "StringEquals": {
          "token.actions.githubusercontent.com:aud": "sts.amazonaws.com",
          "token.actions.githubusercontent.com:sub": "repo:imranshs08/multicloud-devops-2027:environment:prod"
        }
      }
    }
  ]
}
```
*(Never use `"sub": "repo:org/*:*"` with wildcard branches — an untrusted feature branch or fork could assume your production role!)*

---

## 3. Security: Secret Scanning, Dependabot & CodeQL
- **Secret Scanning + Push Protection:** Scans commits *before* GitHub accepts `git push`, blocking leaked AWS keys, PATs, DB strings, and PEM keys instantly.
- **Dependabot:** Opens automated weekly PRs bumping vulnerable packages (`npm`, `pip`, `go`, `docker`, `github-actions`).
- **CodeQL / SAST + SBOM:** Static analysis catching SQLi, SSRF, hardcoded creds; generates CycloneDX/SPDX SBOMs for compliance.
- **GitHub Pages Hygiene:** Remember public repos & Pages sites expose every file in Git history — **never commit passwords, `.env`, or `.tfstate`!**

### FinOps & CI Runner Cost Math (GitHub Actions Billing Multipliers)
- Private-repo runner minute multipliers: **Linux = `1×`** (`$0.008/min`), **Windows = `2×`** (`$0.016/min`), **macOS = `10×`** (`$0.08/min`).
- **Worked Math:** A hung `6h` (`360 min`) Windows job with no `timeout-minutes` burns `360 × 2 = 720` billed minutes (`~$5.76` per accidental hang!). Adding `timeout-minutes: 15`, `concurrency: { cancel-in-progress: true }`, and strict `paths:` filters cuts CI spend by **60–85%**.

---

## 4. Merge Strategies, Releases & `gh` CLI
| Strategy | History Shape | Best Fit |
|----------|---------------|----------|
| **Squash & Merge** | 1 clean commit per PR on `main` | Feature branches with messy WIP commits *(most popular!)* |
| **Rebase & Merge** | Linear individual commits | Small atomic PRs where every commit is clean |
| **Merge Commit** | Preserves branch graph + merge bubble | Release branches & auditable merges |

```bash
# Daily GitHub CLI (gh) workflow
gh pr create --fill --reviewer @org/platform-sre
gh pr checks --watch
gh pr merge --squash --delete-branch
gh release create v1.4.0 --generate-notes
```

---

## 5. Real-World Production Incident Playbooks

### Incident A — AWS Access Key Accidentally Pushed to a Public Repo
- **Symptom:** GitHub/AWS alert fires within **60 seconds** (bots scrape public repos continuously!).
- **Triage & Fix:** (1) **Immediately deactivate/rotate the key in AWS IAM** (check CloudTrail for unauthorized API calls!). (2) Purge from Git history via **`git-filter-repo`**, not just a follow-up delete commit. (3) Enable **Secret Scanning Push Protection** + switch CI to **OIDC**.

### Incident B — Flaky Main Branch After Two Competing PRs Merged Together
- **Symptom:** Both PRs passed CI individually, yet broke `main` when merged back-to-back.
- **Fix & Prevention:** Enable **GitHub Merge Queue** + **"Require branches to be up to date before merging"** inside the `main` Ruleset so combined commits are tested *before* hitting `main`.

---

## 6. Senior 5-YOE Interview Questions & Model Answers

1. **Q: How do you lock down a production `main` branch in GitHub?**  
   - **A:** Apply a **Repository Ruleset** requiring Pull Requests (no direct pushes), minimum 1–2 approvals including **`CODEOWNERS`** sign-off on `/terraform/` & `/workflows/`, required CI + security status checks (Trivy, CodeQL, tests), up-to-date branch/Merge Queue, signed commits, and blocked force-push/deletion (even for admins in emergency-bypass-logged mode).

2. **Q: Someone leaked a secret into a GitHub repo and ran `git rm secret.txt && git push`. Is it safe now?**  
   - **A:** **No!** The secret still lives permanently in Git commit history, PR diffs, forks, and caches. **First** assume compromise and **rotate/revoke** the credential immediately (+ audit logs for abuse). **Second**, rewrite history with `git-filter-repo` and ask GitHub Support to clear cached views if public.

3. **Q: Why use GitHub `CODEOWNERS` alongside Rulesets?**  
   - **A:** `CODEOWNERS` automatically assigns review ownership based on file paths (e.g., platform team for `/k8s/prod/`, security for `.github/workflows/`), ensuring high-blast-radius changes cannot slip through without domain-expert approval.

4. **Q: Classic PAT vs Fine-Grained PAT vs GitHub App / OIDC?**  
   - **A:** Classic PATs grant overly broad org-wide scopes tied to a human user. Fine-grained PATs restrict access to specific repos with short expiry. For CI/CD and org automation, **GitHub Apps** (least-privilege installation tokens) and **OIDC** (short-lived federated cloud credentials with zero stored secrets) are the enterprise gold standard.

5. **Q: Why pin third-party GitHub Actions to a full 40-char commit SHA instead of `@v4`?**  
   - **A:** Tags like `@v4` are **mutable** — if an action maintainer's account is hijacked, the attacker can repoint `@v4` to malicious code that steals your CI secrets on the very next run. Pinning the immutable **40-character SHA** (with Dependabot keeping SHAs updated!) neutralizes tag-hijack supply-chain attacks.

6. **Q: Why is scoping a GitHub OIDC trust policy to `environment:prod` safer than `repo:org/repo:*`?**  
   - **A:** A wildcard `repo:org/repo:*` allows **any** feature branch or PR workflow in the repository to assume the production IAM role or Azure Managed Identity. Pinning the `sub` claim to `repo:org/repo:environment:prod` forces GitHub's Environment protection rules (manual reviewer approval + branch restriction) to pass before GitHub even mints a matching OIDC JWT.

7. **Q: How do you cut runaway GitHub Actions CI costs in an active monorepo without slowing down developers?**  
   - **A:** Combine four controls: (1) `paths:` triggers so docs/frontend changes never trigger Terraform/Android builds, (2) `concurrency: { group: ..., cancel-in-progress: true }` to cancel superseded PR runs automatically, (3) explicit `timeout-minutes: 15` on every job to stop hung runners from burning 6 hours of minutes, and (4) running standard builds on Linux (`1×` cost) rather than Windows (`2×`) or macOS (`10×`) unless OS-specific compilation is required.
