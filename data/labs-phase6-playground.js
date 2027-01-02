window.PHASE6_PLAYGROUND = {
  "version": "1.0",
  "phase": "P6",
  "title": "Phase 6 Enterprise SRE Playground — Pre-June Multi-Cloud Cert Buffer (W22)",
  "subtitle": "3 cross-cloud lock-in labs bridging AWS ↔ Azure ↔ Kubernetes (service equivalence, DR SLA math & pre-June readiness audit).",
  "sections": [
    [
      "w22",
      "W22 Multi-Cloud Lock-In (3)"
    ]
  ],
  "challenges": [
    {
      "id": "p6_mc01",
      "section": "w22",
      "code": "MC-601",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "multicloud",
      "title": "AWS ↔ Azure ↔ OpenShift/K8s Equivalence Rosetta Stone",
      "ticketSeverity": "ARCH · MULTI-CLOUD",
      "scenario": "Senior 5-YOE interviews test mapping identical architecture patterns cleanly across AWS, Azure, and Kubernetes/OpenShift! Build /tmp/pg-p6/cloud-map.txt with 10 exact mappings.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p6).",
        "Step 2: Create /tmp/pg-p6/cloud-map.txt with at least 10 lines mapping core AWS ↔ Azure services (Identity, Network/VPC, Firewall/SG, L7 LB, CDN, Object Storage, Secrets, Managed K8s, DNS, and Monitoring).",
        "Step 3: On the Managed K8s line, include the exact token 'ROSA/ARO' (Red Hat OpenShift on AWS / Azure Red Hat OpenShift).",
        "Step 4: Confirm line count with 'wc -l /tmp/pg-p6/cloud-map.txt' (>= 10) and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p6 && rm -f /tmp/pg-p6/cloud-map.txt && echo 'READY: Build AWS<->Azure Rosetta Stone.'",
      "resetCmd": "rm -rf /tmp/pg-p6 && echo 'RESET: Cleaned /tmp/pg-p6'",
      "starterCmd": "# IAM=Entra | VPC=VNet | SG=NSG | S3=Blob | EKS=AKS | Route53=AzureDNS | CloudWatch=Monitor",
      "hints": [
        "Goal: /tmp/pg-p6/cloud-map.txt must have >= 10 lines and contain the exact string 'ROSA/ARO'.",
        "cat >/tmp/pg-p6/cloud-map.txt <<'EOF'\nIdentity: AWS IAM <-> Azure Entra ID\nNetwork: AWS VPC <-> Azure VNet\n# ... add 7 more service rows ...\nManagedK8s: AWS EKS <-> Azure AKS (OpenShift: ROSA/ARO)\nEOF",
        "mkdir -p /tmp/pg-p6\ncat >/tmp/pg-p6/cloud-map.txt <<'EOF'\nIdentity:   AWS IAM / SSO        <-> Azure Entra ID / RBAC\nNetwork:    AWS VPC / TGW        <-> Azure VNet / Virtual WAN\nFirewall:   AWS SG (+NACL)       <-> Azure NSG (+AzFW)\nL7 LB:      AWS ALB (+WAF)       <-> Azure App Gateway (+WAF)\nGlobal CDN: AWS CloudFront       <-> Azure Front Door\nObject:     AWS S3               <-> Azure Blob Storage\nSecrets:    AWS Secrets Mgr/KMS  <-> Azure Key Vault\nManagedK8s: AWS EKS              <-> Azure AKS (OpenShift: ROSA/ARO)\nDNS:        AWS Route 53         <-> Azure DNS + Traffic Mgr\nMonitor:    AWS CloudWatch       <-> Azure Monitor + KQL\nEOF\ncat /tmp/pg-p6/cloud-map.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p6\ncat >/tmp/pg-p6/cloud-map.txt <<'EOF'\nIdentity:   AWS IAM / SSO        <-> Azure Entra ID / RBAC\nNetwork:    AWS VPC / TGW        <-> Azure VNet / Virtual WAN\nFirewall:   AWS SG (+NACL)       <-> Azure NSG (+AzFW)\nL7 LB:      AWS ALB (+WAF)       <-> Azure App Gateway (+WAF)\nGlobal CDN: AWS CloudFront       <-> Azure Front Door\nObject:     AWS S3               <-> Azure Blob Storage\nSecrets:    AWS Secrets Mgr/KMS  <-> Azure Key Vault\nManagedK8s: AWS EKS              <-> Azure AKS (OpenShift: ROSA/ARO)\nDNS:        AWS Route 53         <-> Azure DNS + Traffic Mgr\nMonitor:    AWS CloudWatch       <-> Azure Monitor + KQL\nEOF\ncat /tmp/pg-p6/cloud-map.txt",
      "flagBreakdown": [
        [
          "ROSA / ARO",
          "Managed Red Hat OpenShift on AWS (ROSA) and on Azure (ARO)!"
        ]
      ],
      "checks": [
        {
          "label": "cloud-map.txt covers all 10 mappings",
          "cmd": "test $(wc -l < /tmp/pg-p6/cloud-map.txt) -ge 10 && grep -q 'ROSA/ARO' /tmp/pg-p6/cloud-map.txt",
          "simMatch": [
            "Entra",
            "ROSA"
          ]
        }
      ],
      "concept": {
        "architecture": "Multi-Cloud = 1 Architecture Pattern -> Different Vendor Nouns (Control Plane, Identity, Net, Storage, K8s, Obs)",
        "underTheHood": "The hardest part of multi-cloud isn't compute — it's IAM semantics (RBAC vs policy JSON), network transitivity, and egress pricing!",
        "multiCloud": "Same 3-tier HA design works identically on AWS, Azure, and ROSA/ARO.",
        "secCostTraps": "Avoid naive 'active-active multi-cloud' unless regulated — cross-cloud data egress and ops complexity usually double cost!",
        "interviewPitch": "\"I design around cloud-agnostic patterns — IAM least privilege, non-overlapping hub-spoke networking, private endpoints, immutable object storage, and managed K8s — and translate cleanly between AWS, Azure, and OpenShift.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p6_mc02",
      "section": "w22",
      "code": "MC-602",
      "difficulty": "SRE",
      "estMinutes": 6,
      "topic": "multicloud",
      "title": "Composite SLA Math Calculator (Series vs Parallel Failover)",
      "ticketSeverity": "EXAM · SLA",
      "scenario": "Boss asks: 'If Web (99.9%) calls DB (99.95%), is our SLA 99.95%?' NO — series dependencies MULTIPLY downward! Prove it in Python (/tmp/pg-p6/sla-math.py) vs parallel active-active failover.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p6).",
        "Step 2: Write a Python script at /tmp/pg-p6/sla-math.py that calculates BOTH: (a) Series SLA of Web (0.999) * DB (0.9995) and prints a line containing 'SERIES=99.85', and (b) Parallel 2-region SLA (1 - (1 - 0.999)**2) and prints a line containing 'PARALLEL_2REG'.",
        "Step 3: Test it with 'python3 /tmp/pg-p6/sla-math.py' and verify both output lines appear.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p6 && rm -f /tmp/pg-p6/sla-math.py && echo 'READY: Compute composite SLA math.'",
      "resetCmd": "rm -f /tmp/pg-p6/sla-math.py && echo 'RESET: Removed sla-math.py'",
      "starterCmd": "# Series: P(A)*P(B)  |  Parallel: 1 - (1-P(A))*(1-P(B))",
      "hints": [
        "Goal: Running 'python3 /tmp/pg-p6/sla-math.py' must print both 'SERIES=99.85' (from 0.999*0.9995*100) and 'PARALLEL_2REG'.",
        "cat >/tmp/pg-p6/sla-math.py <<'PY'\nweb, db = 0.999, 0.9995\nseries = web * db\nparallel = 1 - ((1 - web) ** 2)\nprint(f\"SERIES={series*100:.4f}%\")\nprint(f\"PARALLEL_2REG={parallel*100:.6f}%\")\nPY\npython3 /tmp/pg-p6/sla-math.py",
        "mkdir -p /tmp/pg-p6\ncat >/tmp/pg-p6/sla-math.py <<'PY'\nweb, db = 0.999, 0.9995\nseries = web * db\nparallel = 1 - ((1 - web) * (1 - web))\nprint(f\"SERIES={series*100:.4f}% (downtime={(1-series)*525600:.1f} min/yr)\")\nprint(f\"PARALLEL_2REG={parallel*100:.6f}% (downtime={(1-parallel)*525600:.2f} min/yr)\")\nPY\npython3 /tmp/pg-p6/sla-math.py"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p6\ncat >/tmp/pg-p6/sla-math.py <<'PY'\nweb, db = 0.999, 0.9995\nseries = web * db\nparallel = 1 - ((1 - web) * (1 - web))\nprint(f\"SERIES={series*100:.4f}% (downtime={(1-series)*525600:.1f} min/yr)\")\nprint(f\"PARALLEL_2REG={parallel*100:.6f}% (downtime={(1-parallel)*525600:.2f} min/yr)\")\nPY\npython3 /tmp/pg-p6/sla-math.py",
      "flagBreakdown": [
        [
          "Series multiplication",
          "99.9% × 99.95% = 99.85% (~13h downtime/yr!)."
        ],
        [
          "Parallel redundancy",
          "Two 99.9% regions in active-active = 99.9999%!"
        ]
      ],
      "checks": [
        {
          "label": "Prints SERIES=99.8500% & PARALLEL_2REG",
          "cmd": "python3 /tmp/pg-p6/sla-math.py | grep -q 'SERIES=99.85' && python3 /tmp/pg-p6/sla-math.py | grep -q 'PARALLEL_2REG'",
          "simMatch": [
            "SERIES=99.85",
            "PARALLEL"
          ]
        }
      ],
      "concept": {
        "architecture": "Series (A -> B): 0.999 × 0.9995 = 99.85% | Parallel (A || B): 1 - 0.001² = 99.9999%",
        "underTheHood": "Remember shared dependencies (single DNS provider, single Entra/IAM tenant, single CI) cap real-world SLA below theoretical math!",
        "multiCloud": "Used in AWS SAA, AZ-104/305, and Google SRE error-budget calculations.",
        "secCostTraps": "Every extra 'nine' past 99.99% can easily 5-10x infrastructure cost — match SLA to real business cost of downtime!",
        "interviewPitch": "\"Serial dependencies multiply downward (two 99.9% components give 99.8%, not 99.9%), while independent parallel failover boosts availability multiplicatively. I also account for shared control-plane dependencies and balance extra nines against cost.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p6_mc03",
      "section": "w22",
      "code": "MC-603",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "multicloud",
      "title": "Pre-June 3-Cert Readiness Gate & Cleanup",
      "ticketSeverity": "OPS · GATE",
      "scenario": "Verify all 3 core certs (AZ-104, CKA, AWS SAA) notes/artifacts are locked in and wipe /tmp/pg-p6 cleanly before diving into Phase 7 DevOps CI/CD tooling!",
      "mission": [
        "Step 1: Review your Phase 6 notes/files in /tmp/pg-p6 (if any) and confirm zero leftover AWS/Azure lab spend.",
        "Step 2: Delete the Phase 6 scratch directory completely with 'rm -rf /tmp/pg-p6'.",
        "Step 3: Confirm '/tmp/pg-p6' no longer exists and click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Confirm P6 lock-in & cleanup.'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/pg-p6 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: Remove /tmp/pg-p6 so 'test ! -e /tmp/pg-p6' succeeds.",
        "rm -rf /tmp/pg-p6 && ls -la /tmp/pg-p6 2>/dev/null || echo 'Clean!'",
        "rm -rf /tmp/pg-p6 && echo 'P6_ALL_CERTS_LOCKED'"
      ],
      "solutionCmd": "rm -rf /tmp/pg-p6 && echo 'P6_ALL_CERTS_LOCKED'",
      "flagBreakdown": [
        [
          "rm -rf /tmp/pg-p6",
          "Removes Phase 6 scratch files cleanly."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p6 cleaned",
          "cmd": "test ! -e /tmp/pg-p6",
          "simMatch": [
            "rm -rf",
            "pg-p6"
          ]
        }
      ],
      "concept": {
        "architecture": "AZ-104 (Feb 21) + CKA (Apr 11) + AWS SAA (May 23) = ALL 3 CERTS < JUNE 1!",
        "underTheHood": "With cloud + K8s foundations mastered, Phases 7-12 focus purely on production DevOps, GitOps, Observability, GenAI & OpenShift!",
        "multiCloud": "Triple-foundation profile stands out heavily in senior multi-cloud DevOps hiring.",
        "secCostTraps": "Verify zero lingering cloud lab bills across BOTH AWS & Azure before Phase 7.",
        "interviewPitch": "\"Having hands-on depth across Azure, AWS, and CKA lets me design portable systems and debug from Linux kernel up through cloud networking and Kubernetes.\""
      },
      "simWidget": "none"
    }
  ]
};
