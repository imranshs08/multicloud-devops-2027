window.PHASE8_PLAYGROUND = {
  "version": "1.0",
  "phase": "P8",
  "title": "Phase 8 Enterprise SRE Playground — Terraform, Jenkins, Trivy, GHA OIDC & Ansible (W25–W29)",
  "subtitle": "6 flagship IaC, CI/CD, Supply-Chain Security & Config Management labs: Terraform remote state + drift, reusable modules, Jenkins Declarative, Trivy/SBOM/cosign, GitHub Actions keyless OIDC & idempotent Ansible.",
  "sections": [
    [
      "w25",
      "W25-26 Terraform (2)"
    ],
    [
      "w27",
      "W27 Jenkins & Trivy (2)"
    ],
    [
      "w28",
      "W28 GHA OIDC (1)"
    ],
    [
      "w29",
      "W29 Ansible (1)"
    ]
  ],
  "challenges": [
    {
      "id": "p8_tf01",
      "section": "w25",
      "code": "TF-801",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "terraform",
      "title": "Local tfstate Disaster! Remote Encrypted Backend + State Locking",
      "ticketSeverity": "SEV-1 · IAC",
      "scenario": "Two engineers ran `terraform apply` simultaneously using local state and corrupted Production! Author /tmp/pg-p8/backend.tf configuring remote S3 backend with encrypt=true + use_lockfile/DynamoDB lock (zero local secrets!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p8).",
        "Step 2: Create /tmp/pg-p8/backend.tf with a terraform {} block specifying required_version and a remote 'backend \"s3\"' block.",
        "Step 3: Inside backend \"s3\", enable encryption ('encrypt = true') AND state locking via either 'use_lockfile = true' (Terraform 1.10+ native S3 lock) or 'dynamodb_table = \"tf-state-locks\"'.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p8 && rm -f /tmp/pg-p8/backend.tf && echo 'READY: Configure encrypted remote Terraform state with locking.'",
      "resetCmd": "rm -f /tmp/pg-p8/backend.tf && echo 'RESET: Removed backend.tf'",
      "starterCmd": "# Remember: NEVER commit terraform.tfstate to Git (contains plaintext secrets!!)",
      "hints": [
        "Goal: /tmp/pg-p8/backend.tf must contain 'backend \"s3\"', 'encrypt', and either 'dynamodb_table' or 'use_lockfile'.",
        "cat >/tmp/pg-p8/backend.tf <<'EOF'\nterraform {\n  required_version = \">= 1.6.0\"\n  backend \"s3\" {\n    bucket       = \"company-tfstate-prod\"\n    key          = \"network/terraform.tfstate\"\n    region       = \"ap-south-1\"\n    encrypt      = true\n    use_lockfile = true\n  }\n}\nEOF",
        "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/backend.tf <<'EOF'\nterraform {\n  required_version = \">= 1.6.0\"\n  backend \"s3\" {\n    bucket         = \"company-tfstate-prod\"\n    key            = \"network/terraform.tfstate\"\n    region         = \"ap-south-1\"\n    encrypt        = true\n    dynamodb_table = \"tf-state-locks\"\n  }\n}\nEOF\ngrep -q 'encrypt.*=.*true' /tmp/pg-p8/backend.tf && grep -q 'dynamodb_table' /tmp/pg-p8/backend.tf && echo 'TF_BACKEND_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/backend.tf <<'EOF'\nterraform {\n  required_version = \">= 1.6.0\"\n  backend \"s3\" {\n    bucket         = \"company-tfstate-prod\"\n    key            = \"network/terraform.tfstate\"\n    region         = \"ap-south-1\"\n    encrypt        = true\n    dynamodb_table = \"tf-state-locks\"\n  }\n}\nEOF\ngrep -q 'encrypt.*=.*true' /tmp/pg-p8/backend.tf && grep -q 'dynamodb_table' /tmp/pg-p8/backend.tf && echo 'TF_BACKEND_OK'",
      "flagBreakdown": [
        [
          "encrypt = true",
          "SSE encryption protecting plaintext secrets inside tfstate."
        ],
        [
          "dynamodb_table / use_lockfile",
          "Prevents concurrent applies from corrupting state!"
        ],
        [
          "terraform init -reconfigure",
          "Safely migrates backend settings."
        ]
      ],
      "checks": [
        {
          "label": "S3 remote backend with encrypt=true & state locking",
          "cmd": "grep -q 'backend \"s3\"' /tmp/pg-p8/backend.tf && grep -q 'encrypt' /tmp/pg-p8/backend.tf && grep -qE 'dynamodb_table|use_lockfile' /tmp/pg-p8/backend.tf",
          "simMatch": [
            "backend \"s3\"",
            "encrypt"
          ]
        }
      ],
      "concept": {
        "architecture": "Engineer/CI -> [TF Lock (DynamoDB/S3 lockfile)] -> [Remote State (S3/Azure Blob + Versioning + KMS)] -> Apply!",
        "underTheHood": "Azure equivalent uses `backend \"azurerm\"` backed by Storage Account Blob (Blob lease gives built-in locking automatically — no DynamoDB needed!).",
        "multiCloud": "Run `terraform fmt -check`, `validate`, `tflint`, and `checkov` in PR pipelines before merge!",
        "secCostTraps": "Never use `terraform state rm` lightly — prefer `removed {}` / `import {}` blocks in modern Terraform!",
        "interviewPitch": "\"I never store Terraform state locally or in Git because it contains plaintext secrets and risks concurrent corruption. I store it in versioned, encrypted remote backends (S3 + lock or Azure Blob lease) with separate state files per environment/layer so blast radius stays small.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p8_tf02",
      "section": "w25",
      "code": "TF-802",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "terraform",
      "title": "Why for_each Beats count (Avoid Destroying Prod Subnets!)",
      "ticketSeverity": "SEV-2 · IAC",
      "scenario": "Removing index [0] from a `count` list shifted every index and destroyed/recreated Prod subnets! Author /tmp/pg-p8/subnets.tf using `for_each` keyed by stable map names (`pub-a`, `pub-b`).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p8).",
        "Step 2: Create /tmp/pg-p8/subnets.tf defining a map(string) variable (e.g. pub-a, pub-b) and an aws_subnet resource using 'for_each = var.subnets' with each.key / each.value.",
        "Step 3: Make sure the file contains ZERO occurrences of 'count ' (even in comments — do not write 'count ' anywhere in the file!).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p8 && rm -f /tmp/pg-p8/subnets.tf && echo 'READY: Refactor count -> for_each safely.'",
      "resetCmd": "rm -f /tmp/pg-p8/subnets.tf",
      "starterCmd": "# Map keys stay stable when removing 1 item; list indices shift EVERY subsequent item!",
      "hints": [
        "Goal: /tmp/pg-p8/subnets.tf must use 'for_each' and must NOT contain the substring 'count ' anywhere.",
        "cat >/tmp/pg-p8/subnets.tf <<'EOF'\nvariable \"subnets\" {\n  type    = map(string)\n  default = { pub-a = \"10.10.0.0/24\", pub-b = \"10.10.1.0/24\" }\n}\nresource \"aws_subnet\" \"public\" {\n  for_each   = var.subnets\n  vpc_id     = var.vpc_id\n  cidr_block = each.value\n}\nEOF",
        "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/subnets.tf <<'EOF'\nvariable \"subnets\" {\n  type = map(string)\n  default = {\n    pub-a = \"10.10.0.0/24\"\n    pub-b = \"10.10.1.0/24\"\n  }\n}\nresource \"aws_subnet\" \"public\" {\n  for_each   = var.subnets\n  vpc_id     = var.vpc_id\n  cidr_block = each.value\n  tags       = { Name = \"prod-${each.key}\" }\n}\nEOF\ngrep -q 'for_each' /tmp/pg-p8/subnets.tf && ! grep -q 'count =' /tmp/pg-p8/subnets.tf && echo 'FOREACH_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/subnets.tf <<'EOF'\nvariable \"subnets\" {\n  type = map(string)\n  default = {\n    pub-a = \"10.10.0.0/24\"\n    pub-b = \"10.10.1.0/24\"\n  }\n}\nresource \"aws_subnet\" \"public\" {\n  for_each   = var.subnets\n  vpc_id     = var.vpc_id\n  cidr_block = each.value\n  tags       = { Name = \"prod-${each.key}\" }\n}\nEOF\ngrep -q 'for_each' /tmp/pg-p8/subnets.tf && ! grep -q 'count =' /tmp/pg-p8/subnets.tf && echo 'FOREACH_OK'",
      "flagBreakdown": [
        [
          "for_each = var.subnets",
          "Creates stable addresses aws_subnet.public[\"pub-a\"]."
        ],
        [
          "moved {} block",
          "Refactors count -> for_each without destroying live infra!"
        ]
      ],
      "checks": [
        {
          "label": "Uses for_each with map(string) & zero count",
          "cmd": "grep -q 'for_each' /tmp/pg-p8/subnets.tf && ! grep -q 'count ' /tmp/pg-p8/subnets.tf",
          "simMatch": [
            "for_each",
            "each.value"
          ]
        }
      ],
      "concept": {
        "architecture": "count: [0]=a, [1]=b -> delete a -> [0] becomes b (DESTROYS b!)\nfor_each: [\"a\"], [\"b\"] -> delete \"a\" -> [\"b\"] UNTOUCHED!",
        "underTheHood": "Check `terraform plan` carefully for `-/+` (destroy-then-recreate) on any stateful resource (RDS, VPC, KMS)!",
        "multiCloud": "Same pattern applies across AWS, Azure (`azurerm_subnet`), and Kubernetes TF providers.",
        "secCostTraps": "Add `lifecycle { prevent_destroy = true }` on prod databases and state buckets!",
        "interviewPitch": "\"I always prefer for_each over count for collections so removing one item doesn't shift list indices and destroy unrelated resources. When migrating existing state I use moved {} blocks and always audit plans for -/+ replacements.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p8_jk01",
      "section": "w27",
      "code": "JK-803",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "jenkins",
      "title": "Jenkins Declarative Pipeline With post{} Cleanup & Timeout",
      "ticketSeverity": "CI/CD · JENKINS",
      "scenario": "Runaway builds hung Jenkins agents for 8 hours! Author /tmp/pg-p8/Jenkinsfile with timeout, options { disableConcurrentBuilds() }, stages, and post { always { cleanWs() } }.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p8).",
        "Step 2: Create a Declarative Jenkins pipeline at /tmp/pg-p8/Jenkinsfile with 'pipeline { agent any ... }'.",
        "Step 3: Add an options {} block containing 'timeout(time: 15, unit: 'MINUTES')' (plus disableConcurrentBuilds()), a stages {} block, and a post {} block containing 'always { cleanWs() }'.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p8 && rm -f /tmp/pg-p8/Jenkinsfile && echo 'READY: Write hardened Declarative Jenkinsfile.'",
      "resetCmd": "rm -f /tmp/pg-p8/Jenkinsfile",
      "starterCmd": "# Remember: always wrap secrets in withCredentials(...) — never print env vars!",
      "hints": [
        "Goal: /tmp/pg-p8/Jenkinsfile must contain both 'timeout(' and 'cleanWs()'.",
        "cat >/tmp/pg-p8/Jenkinsfile <<'EOF'\npipeline {\n  agent any\n  options { timeout(time: 15, unit: 'MINUTES'); disableConcurrentBuilds() }\n  stages { stage('Test') { steps { sh 'echo ok' } } }\n  post { always { cleanWs() } }\n}\nEOF",
        "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/Jenkinsfile <<'EOF'\npipeline {\n  agent any\n  options {\n    timeout(time: 15, unit: 'MINUTES')\n    disableConcurrentBuilds()\n  }\n  stages {\n    stage('Test') { steps { sh 'echo Running tests' } }\n    stage('Scan') { steps { sh 'echo Running Trivy' } }\n  }\n  post {\n    always { cleanWs() }\n  }\n}\nEOF\ngrep -q 'cleanWs()' /tmp/pg-p8/Jenkinsfile && grep -q 'timeout(' /tmp/pg-p8/Jenkinsfile && echo 'JENKINS_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/Jenkinsfile <<'EOF'\npipeline {\n  agent any\n  options {\n    timeout(time: 15, unit: 'MINUTES')\n    disableConcurrentBuilds()\n  }\n  stages {\n    stage('Test') { steps { sh 'echo Running tests' } }\n    stage('Scan') { steps { sh 'echo Running Trivy' } }\n  }\n  post {\n    always { cleanWs() }\n  }\n}\nEOF\ngrep -q 'cleanWs()' /tmp/pg-p8/Jenkinsfile && grep -q 'timeout(' /tmp/pg-p8/Jenkinsfile && echo 'JENKINS_OK'",
      "flagBreakdown": [
        [
          "timeout(time: 15)",
          "Kills hung builds automatically instead of starving executors."
        ],
        [
          "cleanWs()",
          "Prevents workspace disk exhaustion on Jenkins nodes."
        ]
      ],
      "checks": [
        {
          "label": "Declarative Jenkinsfile has timeout & post cleanWs()",
          "cmd": "grep -q 'timeout(' /tmp/pg-p8/Jenkinsfile && grep -q 'cleanWs()' /tmp/pg-p8/Jenkinsfile",
          "simMatch": [
            "cleanWs",
            "timeout"
          ]
        }
      ],
      "concept": {
        "architecture": "Shared Library (@Library) -> Ephemeral K8s Pod Agent -> timeout -> stages -> post { always { cleanWs() } }",
        "underTheHood": "Extract repeated logic into Jenkins Shared Libraries so 40 microservices don't copy-paste 200-line Jenkinsfiles!",
        "multiCloud": "Modern greenfield teams often prefer GitHub Actions / GitLab CI / OpenShift Tekton for zero-server maintenance.",
        "secCostTraps": "Use ephemeral Kubernetes/Docker build agents and auto-scale to 0 overnight!",
        "interviewPitch": "\"I harden Jenkins pipelines with timeouts, disableConcurrentBuilds, withCredentials secret masking, Shared Libraries for DRY reuse, and post always cleanWs() — preferably running ephemeral pod agents so nothing drifts or lingers.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p8_tr01",
      "section": "w27",
      "code": "SEC-804",
      "difficulty": "5-YOE Trap",
      "estMinutes": 7,
      "topic": "trivy",
      "title": "Supply-Chain Gate: Trivy Critical Scan + Syft SBOM + Cosign Sign",
      "ticketSeverity": "SEV-2 · DEVSECOPS",
      "scenario": "A Critical OpenSSL CVE shipped straight to Production! Build the 3-step container supply-chain gate script (/tmp/pg-p8/supply-chain.sh): Trivy fail-on-CRITICAL, CycloneDX SBOM generation, and keyless Cosign image signing.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p8).",
        "Step 2: Create a Bash supply-chain gate script at /tmp/pg-p8/supply-chain.sh starting with '#!/usr/bin/env bash' and 'set -euo pipefail'.",
        "Step 3: Include ALL three supply-chain commands: (1) 'trivy image' with --exit-code 1 on CRITICAL/HIGH, (2) CycloneDX SBOM generation containing 'cyclonedx', and (3) keyless image signing with 'cosign sign'.",
        "Step 4: Validate syntax cleanly with 'bash -n /tmp/pg-p8/supply-chain.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p8 && rm -f /tmp/pg-p8/supply-chain.sh && echo 'READY: Build Trivy + SBOM + cosign pipeline script.'",
      "resetCmd": "rm -f /tmp/pg-p8/supply-chain.sh",
      "starterCmd": "# Always sign the immutable image DIGEST (@sha256:...), NEVER a mutable tag (:v1)!",
      "hints": [
        "Goal: /tmp/pg-p8/supply-chain.sh must pass 'bash -n' and contain 'trivy image', 'cyclonedx', and 'cosign sign'.",
        "cat >/tmp/pg-p8/supply-chain.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nIMG=\"${1:-ghcr.io/org/app@sha256:deadbeef}\"\ntrivy image --exit-code 1 --severity CRITICAL,HIGH --ignore-unfixed \"$IMG\"\ntrivy image --format cyclonedx --output sbom.json \"$IMG\"\ncosign sign --yes \"$IMG\"\nEOF\nbash -n /tmp/pg-p8/supply-chain.sh",
        "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/supply-chain.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nIMG=\"${1:-ghcr.io/org/app@sha256:deadbeef}\"\n# 1. Fail pipeline on fixable CRITICAL/HIGH CVEs\ntrivy image --exit-code 1 --severity CRITICAL,HIGH --ignore-unfixed \"$IMG\"\n# 2. Generate CycloneDX SBOM\ntrivy image --format cyclonedx --output sbom.json \"$IMG\"\n# 3. Sign image digest with Cosign keyless OIDC\ncosign sign --yes \"$IMG\"\nEOF\nbash -n /tmp/pg-p8/supply-chain.sh && echo 'SUPPLY_CHAIN_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/supply-chain.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nIMG=\"${1:-ghcr.io/org/app@sha256:deadbeef}\"\n# 1. Fail pipeline on fixable CRITICAL/HIGH CVEs\ntrivy image --exit-code 1 --severity CRITICAL,HIGH --ignore-unfixed \"$IMG\"\n# 2. Generate CycloneDX SBOM\ntrivy image --format cyclonedx --output sbom.json \"$IMG\"\n# 3. Sign image digest with Cosign keyless OIDC\ncosign sign --yes \"$IMG\"\nEOF\nbash -n /tmp/pg-p8/supply-chain.sh && echo 'SUPPLY_CHAIN_OK'",
      "flagBreakdown": [
        [
          "--exit-code 1",
          "Breaks CI build cleanly when Critical/High CVEs are found."
        ],
        [
          "--format cyclonedx",
          "Standard machine-readable SBOM for compliance/Log4j-style instant audits!"
        ],
        [
          "cosign sign <digest>",
          "Cryptographically binds build provenance to the exact image SHA."
        ]
      ],
      "checks": [
        {
          "label": "Valid script running Trivy, CycloneDX SBOM & Cosign",
          "cmd": "bash -n /tmp/pg-p8/supply-chain.sh && grep -q 'trivy image' /tmp/pg-p8/supply-chain.sh && grep -q 'cyclonedx' /tmp/pg-p8/supply-chain.sh && grep -q 'cosign sign' /tmp/pg-p8/supply-chain.sh",
          "simMatch": [
            "trivy",
            "cosign"
          ]
        }
      ],
      "concept": {
        "architecture": "Build Digest -> Trivy CVE Gate -> CycloneDX SBOM -> Cosign Sign -> Admission Policy (Kyverno/Gatekeeper verifies sig!)",
        "underTheHood": "An SBOM lets security teams answer 'Are we affected by Log4Shell?' across 500 services in 5 seconds instead of weeks!",
        "multiCloud": "Same digest verification runs on EKS, AKS, and OpenShift (sigstore/ACS).",
        "secCostTraps": "Never scan & deploy by mutable tag (`:latest`) — always pin immutable `@sha256:` digest!",
        "interviewPitch": "\"I secure the container supply chain end-to-end: scan immutable image digests with Trivy failing on fixable Critical/High CVEs, attach CycloneDX SBOMs, sign digests with Cosign keyless OIDC, and verify signatures at admission time via Kyverno.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p8_gh01",
      "section": "w28",
      "code": "GHA-805",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "github-actions",
      "title": "Projects AWS-5/AZ-5: Keyless GitHub Actions OIDC (Zero Long-Lived Keys!)",
      "ticketSeverity": "SEV-1 · IAM",
      "scenario": "Security banned long-lived AWS_ACCESS_KEY_ID & Azure client secrets inside GitHub Secrets! Author /tmp/pg-p8/deploy-oidc.yml using `permissions: id-token: write` + short-lived STS credentials via OIDC.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p8).",
        "Step 2: Create a keyless GitHub Actions OIDC workflow at /tmp/pg-p8/deploy-oidc.yml.",
        "Step 3: Set least-privilege permissions containing 'id-token: write' and 'contents: read', and configure 'aws-actions/configure-aws-credentials@v4' with 'role-to-assume:' — with ZERO 'AWS_ACCESS_KEY_ID' strings anywhere in the file!",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p8 && rm -f /tmp/pg-p8/deploy-oidc.yml && echo 'READY: Build keyless GHA OIDC workflow.'",
      "resetCmd": "rm -f /tmp/pg-p8/deploy-oidc.yml",
      "starterCmd": "# Remember: restrict IAM trust policy sub claim strictly to repo:org/repo:ref:refs/heads/main!",
      "hints": [
        "Goal: /tmp/pg-p8/deploy-oidc.yml must contain 'id-token: write' and 'role-to-assume', and must NOT contain 'AWS_ACCESS_KEY_ID'.",
        "cat >/tmp/pg-p8/deploy-oidc.yml <<'EOF'\nname: deploy-oidc\non: { push: { branches: [main] } }\npermissions: { id-token: write, contents: read }\njobs:\n  deploy:\n    runs-on: ubuntu-latest\n    steps:\n      - uses: actions/checkout@v4\n      - uses: aws-actions/configure-aws-credentials@v4\n        with:\n          role-to-assume: arn:aws:iam::123456789012:role/gha-deploy-prod\n          aws-region: ap-south-1\nEOF",
        "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/deploy-oidc.yml <<'EOF'\nname: deploy-oidc\non:\n  push:\n    branches: [main]\npermissions:\n  id-token: write\n  contents: read\njobs:\n  deploy:\n    runs-on: ubuntu-latest\n    steps:\n      - uses: actions/checkout@v4\n      - uses: aws-actions/configure-aws-credentials@v4\n        with:\n          role-to-assume: arn:aws:iam::123456789012:role/gha-deploy-prod\n          aws-region: ap-south-1\n      - run: aws sts get-caller-identity\nEOF\ngrep -q 'id-token: write' /tmp/pg-p8/deploy-oidc.yml && grep -q 'role-to-assume' /tmp/pg-p8/deploy-oidc.yml && echo 'OIDC_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/deploy-oidc.yml <<'EOF'\nname: deploy-oidc\non:\n  push:\n    branches: [main]\npermissions:\n  id-token: write\n  contents: read\njobs:\n  deploy:\n    runs-on: ubuntu-latest\n    steps:\n      - uses: actions/checkout@v4\n      - uses: aws-actions/configure-aws-credentials@v4\n        with:\n          role-to-assume: arn:aws:iam::123456789012:role/gha-deploy-prod\n          aws-region: ap-south-1\n      - run: aws sts get-caller-identity\nEOF\ngrep -q 'id-token: write' /tmp/pg-p8/deploy-oidc.yml && grep -q 'role-to-assume' /tmp/pg-p8/deploy-oidc.yml && echo 'OIDC_OK'",
      "flagBreakdown": [
        [
          "id-token: write",
          "Allows GitHub runner to mint short-lived signed OIDC JWT."
        ],
        [
          "role-to-assume",
          "Exchanges JWT for temporary AWS STS creds (~1h) — ZERO stored keys!"
        ]
      ],
      "checks": [
        {
          "label": "Grants id-token: write & uses role-to-assume (no access keys!)",
          "cmd": "grep -q 'id-token: write' /tmp/pg-p8/deploy-oidc.yml && grep -q 'role-to-assume' /tmp/pg-p8/deploy-oidc.yml && ! grep -q 'AWS_ACCESS_KEY_ID' /tmp/pg-p8/deploy-oidc.yml",
          "simMatch": [
            "id-token: write",
            "role-to-assume"
          ]
        }
      ],
      "concept": {
        "architecture": "GitHub Runner -> Mints OIDC JWT (repo/branch claims) -> AWS STS / Azure Entra Federated Cred -> 1h Temp Token!",
        "underTheHood": "The single biggest OIDC misconfiguration is wildcard trust `repo:org/*` — ALWAYS lock `sub` to exact repo AND environment/branch!",
        "multiCloud": "Same exact pattern works on Azure (`azure/login@v2` + Federated Identity Credential) and GitLab CI!",
        "secCostTraps": "Also pin third-party Actions to full commit SHAs in high-security repos to prevent supply-chain hijack.",
        "interviewPitch": "\"I eliminate long-lived cloud keys from CI/CD using GitHub Actions OIDC with least-privilege permissions (id-token: write, contents: read) and strict trust-policy subject conditions locked to specific repositories, branches, and environments.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p8_an01",
      "section": "w29",
      "code": "ANS-806",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "ansible",
      "title": "Idempotent Ansible Playbook (changed=0 on Run #2!) + Cleanup",
      "ticketSeverity": "OPS · CONFIG",
      "scenario": "A playbook used `shell: echo ... >> /etc/app.conf` causing duplicate lines every run! Replace with idempotent Ansible modules (package, copy, service) and clean /tmp/pg-p8.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p8).",
        "Step 2: Create an idempotent Ansible playbook at /tmp/pg-p8/site.yml using Fully Qualified Collection Names ('ansible.builtin.package' and 'ansible.builtin.service').",
        "Step 3: Ensure ZERO raw 'shell:' tasks appear anywhere in /tmp/pg-p8/site.yml.",
        "Step 4: Click 'Verify My Fix' (you may run 'rm -rf /tmp/pg-p8' afterwards once PASS is green)."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p8 && rm -f /tmp/pg-p8/site.yml && echo 'READY: Build idempotent Ansible playbook.'",
      "resetCmd": "rm -rf /tmp/pg-p8 && echo 'RESET: Cleaned /tmp/pg-p8'",
      "starterCmd": "# Remember: Test with 'ansible-playbook --check --diff' and lint with 'ansible-lint'!",
      "hints": [
        "Goal: /tmp/pg-p8/site.yml must contain 'ansible.builtin.' modules and must NOT contain 'shell:'.",
        "cat >/tmp/pg-p8/site.yml <<'EOF'\n- name: Configure web nodes\n  hosts: web\n  become: true\n  tasks:\n    - name: Install nginx\n      ansible.builtin.package: { name: nginx, state: present }\n    - name: Start nginx\n      ansible.builtin.service: { name: nginx, state: started, enabled: true }\nEOF",
        "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/site.yml <<'EOF'\n- name: Configure web nodes idempotently\n  hosts: web\n  become: true\n  tasks:\n    - name: Install nginx\n      ansible.builtin.package:\n        name: nginx\n        state: present\n    - name: Ensure nginx running & enabled\n      ansible.builtin.service:\n        name: nginx\n        state: started\n        enabled: true\nEOF\ngrep -q 'ansible.builtin.package' /tmp/pg-p8/site.yml && grep -q 'state: present' /tmp/pg-p8/site.yml && echo 'ANSIBLE_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p8\ncat >/tmp/pg-p8/site.yml <<'EOF'\n- name: Configure web nodes idempotently\n  hosts: web\n  become: true\n  tasks:\n    - name: Install nginx\n      ansible.builtin.package:\n        name: nginx\n        state: present\n    - name: Ensure nginx running & enabled\n      ansible.builtin.service:\n        name: nginx\n        state: started\n        enabled: true\nEOF\ngrep -q 'ansible.builtin.package' /tmp/pg-p8/site.yml && grep -q 'state: present' /tmp/pg-p8/site.yml && echo 'ANSIBLE_OK'",
      "flagBreakdown": [
        [
          "FQCN (ansible.builtin.*)",
          "Required best practice in modern Ansible / ansible-lint."
        ],
        [
          "--check --diff",
          "Dry-run preview before touching production fleets!"
        ]
      ],
      "checks": [
        {
          "label": "Uses FQCN idempotent modules (no shell >>)",
          "cmd": "grep -q 'ansible.builtin.' /tmp/pg-p8/site.yml && ! grep -q 'shell:' /tmp/pg-p8/site.yml",
          "simMatch": [
            "ansible.builtin",
            "state: present"
          ]
        }
      ],
      "concept": {
        "architecture": "Terraform (Provision Cloud Infra) -> Ansible (Configure OS/Packages Idempotently) -> changed=0 on 2nd run!",
        "underTheHood": "Encrypt secrets in Ansible using `ansible-vault` — never plaintext vars files!",
        "multiCloud": "Use dynamic inventory plugins (`aws_ec2`, `azure_rm`) instead of static IP files.",
        "secCostTraps": "Use `no_log: true` on any task handling passwords/API keys!",
        "interviewPitch": "\"I pair Terraform for infrastructure provisioning with Ansible for idempotent OS configuration using FQCN native modules (never raw shell appends), dynamic cloud inventories, --check --diff previews, and no_log: true on secret tasks.\""
      },
      "simWidget": "none"
    }
  ]
};
