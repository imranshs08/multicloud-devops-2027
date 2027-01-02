window.PHASE9_PLAYGROUND = {
  "version": "1.0",
  "phase": "P9",
  "title": "Phase 9 Enterprise SRE Playground — DevSecOps, Vault/ESO, Helm & Argo CD (W30–W33)",
  "subtitle": "5 flagship security & GitOps labs: Gitleaks pre-commit secret block, Vault KV v2 + ESO ExternalSecret, Helm values hardening & Argo CD auto-sync GitOps.",
  "sections": [
    [
      "w30",
      "W30-31 Vault & SAST (2)"
    ],
    [
      "w32",
      "W32 Helm & Kustomize (1)"
    ],
    [
      "w33",
      "W33 Argo CD GitOps (2)"
    ]
  ],
  "challenges": [
    {
      "id": "p9_ds01",
      "section": "w30",
      "code": "SEC-901",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "sonarqube",
      "title": "PR Secret Leak Gate: Gitleaks + SonarQube Quality Gate",
      "ticketSeverity": "SEV-1 · SEC",
      "scenario": "A dev accidentally pushed an AWS key in a PR! Record your automated PR gate checklist (/tmp/pg-p9/pr-gates.txt): Gitleaks secret scan, SonarQube SAST (bugs/vulns/coverage >=80%), and key rotation rule (removing from HEAD is NOT enough!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p9).",
        "Step 2: Create /tmp/pg-p9/pr-gates.txt documenting your 3-layer PR DevSecOps gate checklist.",
        "Step 3: Explicitly include ALL three concepts/keywords: 'Gitleaks' (pre-commit/PR secret scanning), 'SonarQube' (SAST quality gate), and 'ROTATE' (rotate/revoke any leaked secret FIRST before scrubbing Git history).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p9 && rm -f /tmp/pg-p9/pr-gates.txt && echo 'READY: Build PR DevSecOps gate checklist.'",
      "resetCmd": "rm -f /tmp/pg-p9/pr-gates.txt",
      "starterCmd": "# Remember: ONCE pushed to Git, ALWAYS rotate/revoke the secret FIRST (bots scrape GitHub in seconds!)",
      "hints": [
        "Goal: /tmp/pg-p9/pr-gates.txt must contain 'Gitleaks', 'SonarQube', and 'ROTATE' (case-insensitive).",
        "cat >/tmp/pg-p9/pr-gates.txt <<'EOF'\n1. Gitleaks pre-commit + PR secret scan\n2. SonarQube Quality Gate (0 critical vulns, >=80% new code coverage)\n3. Leaked secret incident rule: ROTATE/REVOKE immediately first, then scrub history\nEOF",
        "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/pr-gates.txt <<'EOF'\n1. Gitleaks pre-commit + PR scan (blocks hardcoded keys/tokens!)\n2. SonarQube Quality Gate (0 Blocker/Critical vulns, >=80% new code coverage)\n3. Incident rule: Leaked secret in Git => ROTATE/REVOKE immediately FIRST, then scrub history (git filter-repo)!\nEOF\ncat /tmp/pg-p9/pr-gates.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/pr-gates.txt <<'EOF'\n1. Gitleaks pre-commit + PR scan (blocks hardcoded keys/tokens!)\n2. SonarQube Quality Gate (0 Blocker/Critical vulns, >=80% new code coverage)\n3. Incident rule: Leaked secret in Git => ROTATE/REVOKE immediately FIRST, then scrub history (git filter-repo)!\nEOF\ncat /tmp/pg-p9/pr-gates.txt",
      "flagBreakdown": [
        [
          "Rotate FIRST",
          "History rewrite cannot un-steal a key already scraped by bots!"
        ],
        [
          "git filter-repo",
          "Modern safe replacement for slow legacy git filter-branch / BFG."
        ]
      ],
      "checks": [
        {
          "label": "Includes Gitleaks, SonarQube & Rotate-First rule",
          "cmd": "grep -qi 'Gitleaks' /tmp/pg-p9/pr-gates.txt && grep -qi 'SonarQube' /tmp/pg-p9/pr-gates.txt && grep -qi 'ROTATE' /tmp/pg-p9/pr-gates.txt",
          "simMatch": [
            "Gitleaks",
            "ROTATE"
          ]
        }
      ],
      "concept": {
        "architecture": "git commit -> [Gitleaks pre-commit] -> PR -> [Gitleaks + SonarQube SAST + Trivy] -> Required Status Check -> Merge!",
        "underTheHood": "Remember GitHub Secret Scanning + Push Protection catches hundreds of token formats BEFORE the push even lands!",
        "multiCloud": "Same Quality Gate pattern works in GitHub Actions, GitLab CI, and Jenkins.",
        "secCostTraps": "Never allow admin bypass on secret-scanning gates.",
        "interviewPitch": "\"If a secret hits Git, deleting it in a follow-up commit isn't enough — I immediately revoke and rotate the credential first, then scrub history if needed, and prevent repeats with Gitleaks pre-commit hooks, GitHub Push Protection, and SonarQube PR Quality Gates.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p9_vt01",
      "section": "w30",
      "code": "VLT-902",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "vault",
      "title": "Dynamic Secrets With HashiCorp Vault + External Secrets Operator",
      "ticketSeverity": "SEV-2 · SECRETS",
      "scenario": "Static DB passwords shared by 20 microservices never get rotated! Author /tmp/pg-p9/external-secret.yaml using ESO (ExternalSecret) syncing Vault secrets safely into Kubernetes with refreshInterval: 1h (zero secrets in Git!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p9).",
        "Step 2: Author an External Secrets Operator manifest at /tmp/pg-p9/external-secret.yaml syncing a Vault secret into a Kubernetes Secret.",
        "Step 3: Include ALL three required fields: 'kind: ExternalSecret', 'ClusterSecretStore' (in secretStoreRef.kind), and 'refreshInterval:' (e.g. 1h).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p9 && rm -f /tmp/pg-p9/external-secret.yaml && echo 'READY: Author ESO ExternalSecret YAML.'",
      "resetCmd": "rm -f /tmp/pg-p9/external-secret.yaml",
      "starterCmd": "# Git holds ONLY the ExternalSecret pointer — real secret values live inside Vault/AWS SM/Azure KV!",
      "hints": [
        "Goal: /tmp/pg-p9/external-secret.yaml must contain 'kind: ExternalSecret', 'ClusterSecretStore', and 'refreshInterval:'.",
        "cat >/tmp/pg-p9/external-secret.yaml <<'EOF'\napiVersion: external-secrets.io/v1beta1\nkind: ExternalSecret\nmetadata: { name: app-db-creds, namespace: prod }\nspec:\n  refreshInterval: 1h\n  secretStoreRef: { name: vault-backend, kind: ClusterSecretStore }\n  target: { name: app-db-secret }\n  data:\n    - secretKey: DB_PASSWORD\n      remoteRef: { key: secret/data/prod/db, property: password }\nEOF",
        "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/external-secret.yaml <<'EOF'\napiVersion: external-secrets.io/v1beta1\nkind: ExternalSecret\nmetadata: { name: app-db-creds, namespace: prod }\nspec:\n  refreshInterval: 1h\n  secretStoreRef:\n    name: vault-backend\n    kind: ClusterSecretStore\n  target:\n    name: app-db-secret\n    creationPolicy: Owner\n  data:\n    - secretKey: DB_PASSWORD\n      remoteRef:\n        key: secret/data/prod/db\n        property: password\nEOF\ngrep -q 'ExternalSecret' /tmp/pg-p9/external-secret.yaml && grep -q 'refreshInterval' /tmp/pg-p9/external-secret.yaml && echo 'ESO_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/external-secret.yaml <<'EOF'\napiVersion: external-secrets.io/v1beta1\nkind: ExternalSecret\nmetadata: { name: app-db-creds, namespace: prod }\nspec:\n  refreshInterval: 1h\n  secretStoreRef:\n    name: vault-backend\n    kind: ClusterSecretStore\n  target:\n    name: app-db-secret\n    creationPolicy: Owner\n  data:\n    - secretKey: DB_PASSWORD\n      remoteRef:\n        key: secret/data/prod/db\n        property: password\nEOF\ngrep -q 'ExternalSecret' /tmp/pg-p9/external-secret.yaml && grep -q 'refreshInterval' /tmp/pg-p9/external-secret.yaml && echo 'ESO_OK'",
      "flagBreakdown": [
        [
          "refreshInterval: 1h",
          "Continuously syncs rotated secret values into K8s Secret."
        ],
        [
          "Vault Dynamic Secrets",
          "Generates short-lived per-app Postgres users auto-revoked on TTL expiry!"
        ]
      ],
      "checks": [
        {
          "label": "Valid ExternalSecret with ClusterSecretStore & refreshInterval",
          "cmd": "grep -q 'kind: ExternalSecret' /tmp/pg-p9/external-secret.yaml && grep -q 'ClusterSecretStore' /tmp/pg-p9/external-secret.yaml && grep -q 'refreshInterval:' /tmp/pg-p9/external-secret.yaml",
          "simMatch": [
            "ExternalSecret",
            "ClusterSecretStore"
          ]
        }
      ],
      "concept": {
        "architecture": "Git (ExternalSecret pointer only!) -> Argo CD -> ESO -> [Vault K8s Auth / KV v2] -> K8s Secret -> Pod!",
        "underTheHood": "Remember Vault seals itself on restart — production HA Vault uses Auto-Unseal (AWS KMS / Azure KV) + Raft integrated storage!",
        "multiCloud": "Exact same ESO CRD works with Vault, AWS Secrets Manager, AND Azure Key Vault!",
        "secCostTraps": "Also enable K8s etcd encryption-at-rest for Secrets!",
        "interviewPitch": "\"In GitOps I never commit Secrets to Git — I commit ExternalSecret references synced by ESO from Vault, AWS Secrets Manager, or Azure Key Vault using passwordless Kubernetes/OIDC auth, and use Vault dynamic DB roles with short TTLs for critical workloads.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p9_hm01",
      "section": "w32",
      "code": "HLM-903",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "helm",
      "title": "Helm vs Kustomize Decision & Zero-Break Upgrade Rollback",
      "ticketSeverity": "OPS · PACKAGING",
      "scenario": "Choose cleanly between Helm (templated packaging/charts) and Kustomize (patch overlays dev/stage/prod) and write your safe Helm rollout command sheet (/tmp/pg-p9/helm-ops.sh).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p9).",
        "Step 2: Create a safe Helm rollout script at /tmp/pg-p9/helm-ops.sh starting with '#!/usr/bin/env bash' and 'set -euo pipefail'.",
        "Step 3: Include BOTH 'helm template' (offline render/lint check) AND 'helm upgrade --install ... --atomic --timeout 5m' (auto-rollback on failed readiness).",
        "Step 4: Validate syntax with 'bash -n /tmp/pg-p9/helm-ops.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p9 && rm -f /tmp/pg-p9/helm-ops.sh && echo 'READY: Build safe Helm upgrade/rollback runbook.'",
      "resetCmd": "rm -f /tmp/pg-p9/helm-ops.sh",
      "starterCmd": "# Remember: always inspect rendered manifests with 'helm template' BEFORE applying!",
      "hints": [
        "Goal: /tmp/pg-p9/helm-ops.sh must pass 'bash -n' and contain both 'helm template' and '--atomic'.",
        "cat >/tmp/pg-p9/helm-ops.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nhelm template api ./charts/api -f values-prod.yaml > /dev/null\nhelm upgrade --install api ./charts/api -n prod -f values-prod.yaml --atomic --timeout 5m\nEOF\nbash -n /tmp/pg-p9/helm-ops.sh",
        "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/helm-ops.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nhelm template api ./charts/api -f values-prod.yaml > /dev/null\nhelm upgrade --install api ./charts/api -n prod -f values-prod.yaml --atomic --timeout 5m\n# Instant rollback:\n# helm rollback api 1 -n prod\nEOF\nbash -n /tmp/pg-p9/helm-ops.sh && echo 'HELM_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/helm-ops.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nhelm template api ./charts/api -f values-prod.yaml > /dev/null\nhelm upgrade --install api ./charts/api -n prod -f values-prod.yaml --atomic --timeout 5m\n# Instant rollback:\n# helm rollback api 1 -n prod\nEOF\nbash -n /tmp/pg-p9/helm-ops.sh && echo 'HELM_OK'",
      "flagBreakdown": [
        [
          "--atomic",
          "Automatically reverts release if rollout fails!"
        ],
        [
          "helm template",
          "Renders final YAML offline for CI linting & diff review."
        ]
      ],
      "checks": [
        {
          "label": "Valid script with --atomic & helm template",
          "cmd": "bash -n /tmp/pg-p9/helm-ops.sh && grep -q -- '--atomic' /tmp/pg-p9/helm-ops.sh && grep -q 'helm template' /tmp/pg-p9/helm-ops.sh",
          "simMatch": [
            "--atomic",
            "helm template"
          ]
        }
      ],
      "concept": {
        "architecture": "Helm Chart (shared app template) + Kustomize Overlays (env patches dev/stage/prod) -> Rendered YAML -> Argo CD!",
        "underTheHood": "Remember Helm stores release history as Secrets inside the target namespace (keep `--history-max 10`).",
        "multiCloud": "Same charts deploy identically to EKS, AKS, GKE, and OpenShift!",
        "secCostTraps": "Pin third-party Helm chart versions explicitly — never install floating latest!",
        "interviewPitch": "\"I use Helm for packaging versioned reusable applications (especially vendor charts) and Kustomize for clean template-free environment overlays. For CLI upgrades I always pass --atomic --timeout and validate output beforehand with helm template.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p9_ar01",
      "section": "w33",
      "code": "GITOPS-904",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "argocd",
      "title": "Projects AWS-7/AZ-7: Argo CD Auto-Sync, Self-Heal & Prune",
      "ticketSeverity": "ARCH · GITOPS",
      "scenario": "Engineers keep running `kubectl edit` in Prod causing invisible drift! Author /tmp/pg-p9/argocd-app.yaml defining an Argo CD Application with automated `prune: true`, `selfHeal: true`, and `CreateNamespace=true`.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p9).",
        "Step 2: Create a declarative Argo CD manifest at /tmp/pg-p9/argocd-app.yaml with 'kind: Application'.",
        "Step 3: Under spec.syncPolicy.automated, enable BOTH 'prune: true' and 'selfHeal: true' (plus syncOptions: CreateNamespace=true).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p9 && rm -f /tmp/pg-p9/argocd-app.yaml && echo 'READY: Author declarative Argo CD Application.'",
      "resetCmd": "rm -f /tmp/pg-p9/argocd-app.yaml",
      "starterCmd": "# Remember: selfHeal reverts manual kubectl edits automatically back to Git truth!",
      "hints": [
        "Goal: /tmp/pg-p9/argocd-app.yaml must contain 'kind: Application', 'selfHeal: true', and 'prune: true'.",
        "cat >/tmp/pg-p9/argocd-app.yaml <<'EOF'\napiVersion: argoproj.io/v1alpha1\nkind: Application\nmetadata: { name: checkout-prod, namespace: argocd }\nspec:\n  project: default\n  source: { repoURL: https://github.com/org/gitops-repo.git, targetRevision: main, path: apps/checkout/prod }\n  destination: { server: https://kubernetes.default.svc, namespace: prod }\n  syncPolicy:\n    automated: { prune: true, selfHeal: true }\nEOF",
        "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/argocd-app.yaml <<'EOF'\napiVersion: argoproj.io/v1alpha1\nkind: Application\nmetadata:\n  name: checkout-prod\n  namespace: argocd\nspec:\n  project: default\n  source:\n    repoURL: https://github.com/org/gitops-repo.git\n    targetRevision: main\n    path: apps/checkout/prod\n  destination:\n    server: https://kubernetes.default.svc\n    namespace: prod\n  syncPolicy:\n    automated:\n      prune: true\n      selfHeal: true\n    syncOptions:\n      - CreateNamespace=true\nEOF\ngrep -q 'selfHeal: true' /tmp/pg-p9/argocd-app.yaml && grep -q 'prune: true' /tmp/pg-p9/argocd-app.yaml && echo 'ARGOCD_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p9\ncat >/tmp/pg-p9/argocd-app.yaml <<'EOF'\napiVersion: argoproj.io/v1alpha1\nkind: Application\nmetadata:\n  name: checkout-prod\n  namespace: argocd\nspec:\n  project: default\n  source:\n    repoURL: https://github.com/org/gitops-repo.git\n    targetRevision: main\n    path: apps/checkout/prod\n  destination:\n    server: https://kubernetes.default.svc\n    namespace: prod\n  syncPolicy:\n    automated:\n      prune: true\n      selfHeal: true\n    syncOptions:\n      - CreateNamespace=true\nEOF\ngrep -q 'selfHeal: true' /tmp/pg-p9/argocd-app.yaml && grep -q 'prune: true' /tmp/pg-p9/argocd-app.yaml && echo 'ARGOCD_OK'",
      "flagBreakdown": [
        [
          "selfHeal: true",
          "Automatically reverts unauthorized manual kubectl edits back to Git!"
        ],
        [
          "prune: true",
          "Deletes orphaned cluster objects removed from Git."
        ],
        [
          "App-of-Apps / ApplicationSet",
          "Scales Argo CD cleanly across dozens of apps & clusters."
        ]
      ],
      "checks": [
        {
          "label": "Valid Argo CD Application with prune & selfHeal",
          "cmd": "grep -q 'kind: Application' /tmp/pg-p9/argocd-app.yaml && grep -q 'selfHeal: true' /tmp/pg-p9/argocd-app.yaml && grep -q 'prune: true' /tmp/pg-p9/argocd-app.yaml",
          "simMatch": [
            "selfHeal",
            "prune"
          ]
        }
      ],
      "concept": {
        "architecture": "CI Builds Digest -> Updates GitOps Repo -> Argo CD Pulls & Reconciles (selfHeal + prune) -> EKS/AKS/OpenShift!",
        "underTheHood": "Pull-based GitOps means CI NEVER needs direct cluster-admin credentials to prod clusters!",
        "multiCloud": "Same pattern powers OpenShift GitOps (pre-integrated Argo CD Operator!).",
        "secCostTraps": "Use Sync Waves + Argo Rollouts (canary 10% -> 50% -> 100% with Prometheus analysis!) for safe progressive delivery.",
        "interviewPitch": "\"With pull-based GitOps in Argo CD, CI never holds prod cluster credentials — it only updates the immutable image digest in Git. Argo CD enforces selfHeal to revert manual drift and prune to clean deleted objects, while Rollouts handles automated canary analysis.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p9_cl01",
      "section": "w33",
      "code": "OPS-905",
      "difficulty": "Core",
      "estMinutes": 4,
      "topic": "argocd",
      "title": "Phase 9 Cleanup Sweep (Ready for Python & Observability!)",
      "ticketSeverity": "OPS · SWEEP",
      "scenario": "Clean /tmp/pg-p9 cleanly before Phase 10.",
      "mission": [
        "Step 1: Verify your Phase 9 manifests in /tmp/pg-p9 are reviewed.",
        "Step 2: Remove the Phase 9 scratch directory with 'rm -rf /tmp/pg-p9'.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Clean /tmp/pg-p9.'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/pg-p9 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: Remove /tmp/pg-p9 so 'test ! -e /tmp/pg-p9' passes.",
        "rm -rf /tmp/pg-p9",
        "rm -rf /tmp/pg-p9 && echo 'P9_CLEAN_OK'"
      ],
      "solutionCmd": "rm -rf /tmp/pg-p9 && echo 'P9_CLEAN_OK'",
      "flagBreakdown": [
        [
          "rm -rf /tmp/pg-p9",
          "Removes Phase 9 temp files."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p9 removed",
          "cmd": "test ! -e /tmp/pg-p9",
          "simMatch": [
            "rm -rf",
            "pg-p9"
          ]
        }
      ],
      "concept": {
        "architecture": "P9 Done (DevSecOps + Vault + Helm + GitOps) -> Next: P10 Python, Flask & 3-Pillar Observability!",
        "underTheHood": "Clean GitOps workflows keep dev/prod parity effortless.",
        "multiCloud": "Runs cleanly across AWS, Azure, and OpenShift.",
        "secCostTraps": "Keep zero plaintext secrets in repos.",
        "interviewPitch": "\"I combine SAST, secret scanning, Vault/ESO dynamic secrets, Helm/Kustomize packaging, and Argo CD pull-based GitOps into one auditable delivery loop.\""
      },
      "simWidget": "none"
    }
  ]
};
