# Trivy + SBOM + cosign (Container & Supply-Chain Security) — Deep Field Manual

> **Weeks:** `W27–W28` (8h) · **Domain:** DevSecOps / Vulnerability Scanning, SBOM & Image Signing

### Definition & Analogy
- **Trivy:** All-in-one scanner catching **OS/library CVEs**, **exposed secrets**, **Dockerfile/K8s/Terraform misconfigs**, and generating **SBOMs**.
- **SBOM (*Software Bill of Materials*):** Machine-readable ingredient list (**CycloneDX / SPDX**) enabling instant zero-day lookup (e.g., *"Which 400 services embed vulnerable `log4j 2.14`?"*).
- **cosign (Sigstore):** Cryptographically **signs** container digests using **keyless OIDC + Rekor transparency log** so Kubernetes Admission Controllers reject tampered/unsigned images!

![Supply-Chain Security: Trivy Scan → SBOM → cosign Signing](images/trivy-sbom-cosign.png)

### Runnable Trivy + SBOM + cosign Commands
```bash
# 1) Fail CI on fixable HIGH/CRITICAL CVEs (container image)
trivy image --severity HIGH,CRITICAL --ignore-unfixed --exit-code 1 ghcr.io/org/app@sha256:...

# 2) Scan IaC (Terraform / K8s / Dockerfile) & secrets in repo!
trivy config --severity HIGH,CRITICAL --exit-code 1 ./terraform ./k8s
trivy fs --scanners secret --exit-code 1 .

# 3) Generate CycloneDX SBOM JSON
trivy image --format cyclonedx --output sbom.cdx.json ghcr.io/org/app:1.0

# 4) Sign & verify image digest with cosign (keyless OIDC!)
cosign sign --yes ghcr.io/org/app@sha256:...
cosign verify ghcr.io/org/app@sha256:... \
  --certificate-identity-regexp="https://github.com/org/.*" \
  --certificate-oidc-issuer="https://token.actions.githubusercontent.com"
```

### Multi-Cloud & K8s Enforcement
- Pair **cosign** with **Kyverno / OPA Gatekeeper** `verifyImages` policy in EKS/AKS/OpenShift so unsigned or mutable `:latest` images are **blocked at admission time**!
- Use `.trivyignore` **ONLY** with documented ticket ID + expiry date (never permanent silent ignores!).

### 2 Real-World Incident Playbooks
1. **Air-Gapped / High-Volume CI Hit GitHub Rate Limits Updating Trivy DB:** Host a private DB mirror or cache `~/.cache/trivy` across runner jobs (`--skip-db-update` after daily sync).
2. **Zero-Day CVE (e.g. OpenSSL / Log4j) Announced — Need Instant Blast Radius:** Query stored **CycloneDX SBOMs** in Dependency-Track / S3 in **10 seconds** instead of manually SSHing or rebuilding 300 repos!

### 5 Senior 5-YOE Interview Q&As
1. **Why scan & sign by `@sha256:digest` instead of `:v1.0` tag?** Tags are mutable; an attacker could overwrite `:v1.0` after scanning. Digests mathematically lock the exact image bytes.
2. **What is `--ignore-unfixed` and when is it acceptable?** Skips CVEs with no vendor patch yet so CI stays actionable — still track them in dashboards until upstream ships fixes!
3. **Why generate an SBOM even if Trivy already scans images?** New CVEs drop *after* deploy — SBOMs let you instantly query already-running production workloads without re-scanning every binary.
4. **How does `cosign` keyless signing work without managing private keys?** CI fetches an **OIDC JWT**, Sigstore Fulcio issues a short-lived cert (~10 min) tied to that workflow identity, signs the digest, and logs proof in **Rekor** (immutable transparency log).
5. **Trivy vs SonarQube?** **Trivy** scans **dependencies, OS packages, container images, IaC & secrets** (SCA/Config); **SonarQube** analyzes your **own source code** for bugs, smells & code-level security flaws (SAST).
