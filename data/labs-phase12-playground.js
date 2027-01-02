window.PHASE12_PLAYGROUND = {
  "version": "1.0",
  "phase": "P12",
  "title": "Phase 12 Enterprise SRE Playground — Red Hat OpenShift 4 & EX280 (W44–W48)",
  "subtitle": "6 flagship OpenShift 4 enterprise labs: oc CLI & Operators/OLM, SCC restricted-v2 arbitrary UID fix, Re-encrypt TLS Routes, Tekton/GitOps, ODF & must-gather / OCP-1 capstone!",
  "sections": [
    [
      "w44",
      "W44 Arch & OLM (1)"
    ],
    [
      "w45",
      "W45 SCC & Routes (2)"
    ],
    [
      "w46",
      "W46 Tekton & GitOps (1)"
    ],
    [
      "w47",
      "W47 Debug & OCP-1 (2)"
    ]
  ],
  "challenges": [
    {
      "id": "p12_oc01",
      "section": "w44",
      "code": "OCP-1201",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "openshift",
      "title": "OpenShift 4 Architecture: RHCOS, CRI-O, MCO, Operators & oc CLI",
      "ticketSeverity": "ARCH · OCP4",
      "scenario": "Coming from vanilla Kubernetes, map the 5 major OpenShift 4 upgrades inside /tmp/pg-p12/ocp-arch.txt: RHCOS (immutable OS), CRI-O, Machine Config Operator (MCO), OLM/Operators, and Cluster Operators (`oc get co`).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p12).",
        "Step 2: Create /tmp/pg-p12/ocp-arch.txt mapping the core OpenShift 4 architecture pillars.",
        "Step 3: Explicitly include ALL four exact tokens: 'RHCOS' (immutable OS), 'CRI-O' (container runtime), 'MCO' (Machine Config Operator), and 'oc get co' (primary ClusterOperators health check), plus OLM.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p12 && rm -f /tmp/pg-p12/ocp-arch.txt && echo 'READY: Map OpenShift 4 architecture.'",
      "resetCmd": "rm -f /tmp/pg-p12/ocp-arch.txt",
      "starterCmd": "# OpenShift = Enterprise Kubernetes + Immutable RHCOS + Automated Operators + Integrated Security (SCC)!",
      "hints": [
        "Goal: /tmp/pg-p12/ocp-arch.txt must contain 'RHCOS', 'CRI-O', 'MCO', and 'oc get co'.",
        "cat >/tmp/pg-p12/ocp-arch.txt <<'EOF'\nRHCOS: Immutable OS | CRI-O: OCI runtime | MCO: Machine Config Operator | OLM: Operators\nHealth check: oc get co\nEOF",
        "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/ocp-arch.txt <<'EOF'\nRHCOS:  Immutable Red Hat Enterprise Linux CoreOS (atomic upgrades via rpm-ostree)\nCRI-O:  Lightweight OCI container runtime (replaces Docker/containerd)\nMCO:    Machine Config Operator manages OS config, kubelet, certs & SSH keys declaratively\nOLM:    Operator Lifecycle Manager installs/upgrades cluster Operators safely\nHealth: oc get co (ClusterOperators MUST show AVAILABLE=True, PROGRESSING=False, DEGRADED=False!)\nEOF\ncat /tmp/pg-p12/ocp-arch.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/ocp-arch.txt <<'EOF'\nRHCOS:  Immutable Red Hat Enterprise Linux CoreOS (atomic upgrades via rpm-ostree)\nCRI-O:  Lightweight OCI container runtime (replaces Docker/containerd)\nMCO:    Machine Config Operator manages OS config, kubelet, certs & SSH keys declaratively\nOLM:    Operator Lifecycle Manager installs/upgrades cluster Operators safely\nHealth: oc get co (ClusterOperators MUST show AVAILABLE=True, PROGRESSING=False, DEGRADED=False!)\nEOF\ncat /tmp/pg-p12/ocp-arch.txt",
      "flagBreakdown": [
        [
          "oc get co",
          "Single #1 cluster health command checking all OpenShift control-plane Operators!"
        ],
        [
          "oc new-project",
          "Creates Namespace + auto-applies default RBAC/SCC UID range + quota hooks."
        ]
      ],
      "checks": [
        {
          "label": "Covers RHCOS, CRI-O, MCO, OLM & oc get co",
          "cmd": "grep -q 'RHCOS' /tmp/pg-p12/ocp-arch.txt && grep -q 'CRI-O' /tmp/pg-p12/ocp-arch.txt && grep -q 'MCO' /tmp/pg-p12/ocp-arch.txt && grep -q 'oc get co' /tmp/pg-p12/ocp-arch.txt",
          "simMatch": [
            "RHCOS",
            "oc get co"
          ]
        }
      ],
      "concept": {
        "architecture": "RHCOS (immutable) + CRI-O -> Machine Config Operator (MCO) -> K8s Core + CVO + OLM Operators -> Routes/SCC/GitOps!",
        "underTheHood": "Cluster Version Operator (CVO) reconciles the entire control plane + OS as a single OTA signed image — zero snowflake nodes!",
        "multiCloud": "Managed identically on AWS (ROSA), Azure (ARO), IBM Cloud, and On-Prem Bare Metal!",
        "secCostTraps": "Never patch RHCOS manually — MCO overwrites or marks the MachineConfigPool Degraded!",
        "interviewPitch": "\"OpenShift 4 turns Kubernetes into a full enterprise platform using immutable RHCOS with CRI-O, declarative OS management via the Machine Config Operator, automated upgrades via CVO/OLM, and oc get co as the primary cluster health check.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p12_oc02",
      "section": "w45",
      "code": "OCP-1202",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "openshift",
      "title": "EX280 #1 Failure! Fix Arbitrary-UID SCC (restricted-v2) Crash",
      "ticketSeverity": "SEV-1 · EX280",
      "scenario": "A standard `nginx:latest` Docker image crashes on OpenShift with `Permission denied: /var/cache/nginx`! Why? OpenShift's default `restricted-v2` SCC runs containers as a RANDOM high UID (e.g. 1000670000) in root group `0`! Write the exact Dockerfile fix (group 0 writable + unprivileged port 8080!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p12).",
        "Step 2: Create an OpenShift restricted-v2 SCC-compliant Dockerfile at /tmp/pg-p12/Dockerfile.ocp (using UBI9/non-root base, NO anyuid hack).",
        "Step 3: Fix arbitrary-UID permissions by including ALL three exact items: 'chgrp -R 0', 'g=u' (via 'chmod -R g=u'), and unprivileged port '8080' (e.g. 'EXPOSE 8080').",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p12 && rm -f /tmp/pg-p12/Dockerfile.ocp && echo 'READY: Fix image for OpenShift restricted-v2 SCC!'",
      "resetCmd": "rm -f /tmp/pg-p12/Dockerfile.ocp",
      "starterCmd": "# Golden OCP Rule: NEVER grant 'anyuid' SCC just to run a lazy image — fix permissions via group 0!",
      "hints": [
        "Goal: /tmp/pg-p12/Dockerfile.ocp must contain 'chgrp -R 0', 'g=u', and '8080'.",
        "cat >/tmp/pg-p12/Dockerfile.ocp <<'EOF'\nFROM registry.access.redhat.com/ubi9/nginx-124:latest\nWORKDIR /app\nRUN chgrp -R 0 /app /var/log/nginx && chmod -R g=u /app /var/log/nginx\nEXPOSE 8080\nUSER 1001\nEOF",
        "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/Dockerfile.ocp <<'EOF'\nFROM registry.access.redhat.com/ubi9/nginx-124:latest\nWORKDIR /app\nCOPY --chown=1001:0 index.html /opt/app-root/src/\nRUN chgrp -R 0 /app /var/log/nginx && chmod -R g=u /app /var/log/nginx\nEXPOSE 8080\nUSER 1001\nEOF\ngrep -q 'chgrp -R 0' /tmp/pg-p12/Dockerfile.ocp && grep -q 'g=u' /tmp/pg-p12/Dockerfile.ocp && grep -q 'EXPOSE 8080' /tmp/pg-p12/Dockerfile.ocp && echo 'OCP_SCC_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/Dockerfile.ocp <<'EOF'\nFROM registry.access.redhat.com/ubi9/nginx-124:latest\nWORKDIR /app\nCOPY --chown=1001:0 index.html /opt/app-root/src/\nRUN chgrp -R 0 /app /var/log/nginx && chmod -R g=u /app /var/log/nginx\nEXPOSE 8080\nUSER 1001\nEOF\ngrep -q 'chgrp -R 0' /tmp/pg-p12/Dockerfile.ocp && grep -q 'g=u' /tmp/pg-p12/Dockerfile.ocp && grep -q 'EXPOSE 8080' /tmp/pg-p12/Dockerfile.ocp && echo 'OCP_SCC_OK'",
      "flagBreakdown": [
        [
          "chgrp -R 0 && chmod -R g=u",
          "Gives group 0 identical perms as owner so ANY random OpenShift UID runs cleanly!"
        ],
        [
          "EXPOSE 8080",
          "Arbitrary non-root UIDs cannot bind privileged port 80/443."
        ],
        [
          "UBI9 base image",
          "Red Hat Universal Base Image — supported, patched, freely redistributable!"
        ]
      ],
      "checks": [
        {
          "label": "Fixes group 0 perms (g=u) & uses unprivileged port 8080",
          "cmd": "grep -q 'chgrp -R 0' /tmp/pg-p12/Dockerfile.ocp && grep -q 'g=u' /tmp/pg-p12/Dockerfile.ocp && grep -q '8080' /tmp/pg-p12/Dockerfile.ocp",
          "simMatch": [
            "chgrp -R 0",
            "g=u"
          ]
        }
      ],
      "concept": {
        "architecture": "OpenShift Project assigns UID range (1000670000/10000) -> Random UID + GID 0 -> restricted-v2 SCC -> Port 8080 + Group-0 writable!",
        "underTheHood": "Do NOT confuse SCC (`anyuid`) with RBAC — SCC is OpenShift's Pod admission security policy (predecessor to K8s Pod Security Admission)!",
        "multiCloud": "Same group-0 hardening makes images run cleanly on EKS, AKS, AND OpenShift!",
        "secCostTraps": "Never run `oc adm policy add-scc-to-user anyuid -z default` in production — massive security finding!",
        "interviewPitch": "\"OpenShift's restricted-v2 SCC runs Pods as an arbitrary high UID in group 0, so root-dependent images fail on writes and ports under 1024. Instead of weakening security with anyuid, I fix the image to use port 8080 and chgrp 0 / chmod g=u on writable directories.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p12_oc03",
      "section": "w45",
      "code": "OCP-1203",
      "difficulty": "SRE",
      "estMinutes": 7,
      "topic": "openshift",
      "title": "OpenShift TLS Route: Edge vs Passthrough vs Re-Encrypt",
      "ticketSeverity": "EX280 · INGRESS",
      "scenario": "Compliance requires zero plaintext traffic even inside the cluster between the OpenShift HAProxy Router and your Pod! Author /tmp/pg-p12/route-reencrypt.yaml using `termination: reencrypt` + `insecureEdgeTerminationPolicy: Redirect`.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p12).",
        "Step 2: Author an OpenShift TLS Route manifest at /tmp/pg-p12/route-reencrypt.yaml using apiVersion route.openshift.io/v1 and 'kind: Route'.",
        "Step 3: Under spec.tls, configure BOTH 'termination: reencrypt' AND 'insecureEdgeTerminationPolicy: Redirect' targeting your Service port 8443.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p12 && rm -f /tmp/pg-p12/route-reencrypt.yaml && echo 'READY: Build OpenShift re-encrypt TLS Route.'",
      "resetCmd": "rm -f /tmp/pg-p12/route-reencrypt.yaml",
      "starterCmd": "# Edge (router terminates) | Passthrough (Pod terminates) | Re-encrypt (TLS -> Router -> TLS -> Pod!)",
      "hints": [
        "Goal: /tmp/pg-p12/route-reencrypt.yaml must contain 'kind: Route', 'termination: reencrypt', and 'Redirect'.",
        "cat >/tmp/pg-p12/route-reencrypt.yaml <<'EOF'\napiVersion: route.openshift.io/v1\nkind: Route\nmetadata: { name: checkout-secure, namespace: prod }\nspec:\n  to: { kind: Service, name: checkout-svc }\n  port: { targetPort: 8443 }\n  tls:\n    termination: reencrypt\n    insecureEdgeTerminationPolicy: Redirect\nEOF",
        "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/route-reencrypt.yaml <<'EOF'\napiVersion: route.openshift.io/v1\nkind: Route\nmetadata: { name: checkout-secure, namespace: prod }\nspec:\n  host: checkout.apps.ocp.example.com\n  to:\n    kind: Service\n    name: checkout-svc\n  port:\n    targetPort: 8443\n  tls:\n    termination: reencrypt\n    insecureEdgeTerminationPolicy: Redirect\nEOF\ngrep -q 'termination: reencrypt' /tmp/pg-p12/route-reencrypt.yaml && grep -q 'Redirect' /tmp/pg-p12/route-reencrypt.yaml && echo 'ROUTE_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/route-reencrypt.yaml <<'EOF'\napiVersion: route.openshift.io/v1\nkind: Route\nmetadata: { name: checkout-secure, namespace: prod }\nspec:\n  host: checkout.apps.ocp.example.com\n  to:\n    kind: Service\n    name: checkout-svc\n  port:\n    targetPort: 8443\n  tls:\n    termination: reencrypt\n    insecureEdgeTerminationPolicy: Redirect\nEOF\ngrep -q 'termination: reencrypt' /tmp/pg-p12/route-reencrypt.yaml && grep -q 'Redirect' /tmp/pg-p12/route-reencrypt.yaml && echo 'ROUTE_OK'",
      "flagBreakdown": [
        [
          "termination: reencrypt",
          "Terminates external TLS at HAProxy Router AND re-encrypts traffic to backend Pod!"
        ],
        [
          "insecureEdgeTerminationPolicy: Redirect",
          "Auto-redirects plain HTTP (80) to HTTPS (443) with 302."
        ]
      ],
      "checks": [
        {
          "label": "Valid Route YAML with reencrypt & HTTP->HTTPS Redirect",
          "cmd": "grep -q 'kind: Route' /tmp/pg-p12/route-reencrypt.yaml && grep -q 'termination: reencrypt' /tmp/pg-p12/route-reencrypt.yaml && grep -q 'Redirect' /tmp/pg-p12/route-reencrypt.yaml",
          "simMatch": [
            "reencrypt",
            "Redirect"
          ]
        }
      ],
      "concept": {
        "architecture": "Client --HTTPS--> [HAProxy Router] --Re-Encrypted HTTPS--> [Service -> Pod:8443]",
        "underTheHood": "With service serving cert annotations (`service.beta.openshift.io/serving-cert-secret-name`), OpenShift auto-issues & rotates internal Pod TLS certs for free!",
        "multiCloud": "OpenShift Routes auto-sync cleanly from K8s Ingress objects too, and Gateway API is supported in newer OCP 4.x!",
        "secCostTraps": "Use Passthrough only when the app requires end-to-end client mTLS directly to the Pod.",
        "interviewPitch": "\"OpenShift offers Edge, Passthrough, and Re-encrypt TLS Routes. For regulated workloads needing encrypted pod-to-router traffic plus HTTP header inspection/WAF, I use Re-encrypt Routes with HTTP-to-HTTPS Redirect and OpenShift's automated service serving certificates.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p12_oc04",
      "section": "w46",
      "code": "OCP-1204",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "openshift",
      "title": "Project Quotas, LimitRanges & Tekton / OCP GitOps Flow",
      "ticketSeverity": "EX280 · QUOTA",
      "scenario": "One runaway team consumed 100% of worker RAM! Author /tmp/pg-p12/quota.yaml combining ResourceQuota + LimitRange (auto-injects defaults so Pods without requests don't get rejected!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p12).",
        "Step 2: Create a multi-document YAML manifest at /tmp/pg-p12/quota.yaml (separated by '---').",
        "Step 3: Define BOTH 'kind: ResourceQuota' (hard CPU/RAM/Pod ceilings) AND 'kind: LimitRange' (default Container requests & limits so Pods without explicit requests aren't rejected).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p12 && rm -f /tmp/pg-p12/quota.yaml && echo 'READY: Build namespace ResourceQuota + LimitRange.'",
      "resetCmd": "rm -f /tmp/pg-p12/quota.yaml",
      "starterCmd": "# Trap: ResourceQuota WITHOUT LimitRange rejects EVERY Pod that omits requests/limits!",
      "hints": [
        "Goal: /tmp/pg-p12/quota.yaml must define both 'kind: ResourceQuota' and 'kind: LimitRange'.",
        "cat >/tmp/pg-p12/quota.yaml <<'EOF'\napiVersion: v1\nkind: ResourceQuota\nmetadata: { name: team-quota }\nspec: { hard: { requests.cpu: \"4\", requests.memory: 8Gi, pods: \"20\" } }\n---\napiVersion: v1\nkind: LimitRange\nmetadata: { name: team-defaults }\nspec:\n  limits: [{ type: Container, default: { cpu: 500m, memory: 512Mi }, defaultRequest: { cpu: 100m, memory: 128Mi } }]\nEOF",
        "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/quota.yaml <<'EOF'\napiVersion: v1\nkind: ResourceQuota\nmetadata: { name: team-quota }\nspec:\n  hard:\n    requests.cpu: \"4\"\n    requests.memory: 8Gi\n    limits.memory: 16Gi\n    pods: \"20\"\n---\napiVersion: v1\nkind: LimitRange\nmetadata: { name: team-defaults }\nspec:\n  limits:\n    - type: Container\n      default: { cpu: \"500m\", memory: 512Mi }\n      defaultRequest: { cpu: \"100m\", memory: 128Mi }\nEOF\ngrep -q 'ResourceQuota' /tmp/pg-p12/quota.yaml && grep -q 'LimitRange' /tmp/pg-p12/quota.yaml && echo 'QUOTA_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/quota.yaml <<'EOF'\napiVersion: v1\nkind: ResourceQuota\nmetadata: { name: team-quota }\nspec:\n  hard:\n    requests.cpu: \"4\"\n    requests.memory: 8Gi\n    limits.memory: 16Gi\n    pods: \"20\"\n---\napiVersion: v1\nkind: LimitRange\nmetadata: { name: team-defaults }\nspec:\n  limits:\n    - type: Container\n      default: { cpu: \"500m\", memory: 512Mi }\n      defaultRequest: { cpu: \"100m\", memory: 128Mi }\nEOF\ngrep -q 'ResourceQuota' /tmp/pg-p12/quota.yaml && grep -q 'LimitRange' /tmp/pg-p12/quota.yaml && echo 'QUOTA_OK'",
      "flagBreakdown": [
        [
          "ResourceQuota",
          "Hard ceiling on total CPU/RAM/Pods/PVCs across an entire Project."
        ],
        [
          "LimitRange",
          "Per-container min/max/defaults preventing quota rejection errors!"
        ]
      ],
      "checks": [
        {
          "label": "Defines both ResourceQuota & LimitRange",
          "cmd": "grep -q 'kind: ResourceQuota' /tmp/pg-p12/quota.yaml && grep -q 'kind: LimitRange' /tmp/pg-p12/quota.yaml",
          "simMatch": [
            "ResourceQuota",
            "LimitRange"
          ]
        }
      ],
      "concept": {
        "architecture": "Developer Push -> Tekton Pipeline (Build/Scan/Push) -> GitOps Repo -> OpenShift GitOps (Argo CD) -> Quota-Bounded Project!",
        "underTheHood": "OpenShift Pipelines (Tekton) runs every build step as a declarative Kubernetes Pod — zero Jenkins master to maintain!",
        "multiCloud": "Same ResourceQuota + LimitRange applies to EKS, AKS, and multi-tenant OpenShift clusters.",
        "secCostTraps": "Always pair ResourceQuota with LimitRange so developers aren't blocked by cryptic admission errors.",
        "interviewPitch": "\"In multi-tenant OpenShift clusters I always pair a namespace ResourceQuota (hard ceiling on total resources) with a LimitRange (default requests/limits), preventing noisy neighbors while ensuring manifests without explicit requests still schedule cleanly.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p12_oc05",
      "section": "w47",
      "code": "OCP-1205",
      "difficulty": "5-YOE Trap",
      "estMinutes": 7,
      "topic": "openshift",
      "title": "EX280 Day-2 Ops: oc debug node, ODF & oc adm must-gather",
      "ticketSeverity": "SEV-1 · EX280",
      "scenario": "A worker node and Storage Operator went Degraded before a Red Hat support ticket! Write your exact Day-2 triage & evidence bundle script (/tmp/pg-p12/ocp-debug.sh).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p12).",
        "Step 2: Create an OpenShift Day-2 triage script at /tmp/pg-p12/ocp-debug.sh starting with '#!/usr/bin/env bash' and 'set -euo pipefail'.",
        "Step 3: Include ALL required commands: 'oc get co', 'oc get mcp', 'oc debug node' (with chroot /host), and 'oc adm must-gather' (plus pending CSR check).",
        "Step 4: Validate syntax cleanly with 'bash -n /tmp/pg-p12/ocp-debug.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p12 && rm -f /tmp/pg-p12/ocp-debug.sh && echo 'READY: Build OpenShift Day-2 debug script.'",
      "resetCmd": "rm -f /tmp/pg-p12/ocp-debug.sh",
      "starterCmd": "# Remember: 'oc adm must-gather' is what Red Hat Support asks for FIRST on any P1!",
      "hints": [
        "Goal: /tmp/pg-p12/ocp-debug.sh must pass 'bash -n' and contain 'oc get co', 'oc debug node', and 'must-gather'.",
        "cat >/tmp/pg-p12/ocp-debug.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\noc get co\noc get mcp\noc get csr | grep Pending || true\n# oc debug node/worker-0 -- chroot /host crictl ps\n# oc adm must-gather --dest-dir=./must-gather-bundle\nEOF\nbash -n /tmp/pg-p12/ocp-debug.sh",
        "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/ocp-debug.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\noc get co\noc get mcp\noc get csr | grep Pending || true\n# Node inspection without raw SSH:\n# oc debug node/worker-0 -- chroot /host crictl ps\n# Red Hat support diagnostic bundle:\n# oc adm must-gather --dest-dir=./must-gather-bundle\nEOF\nbash -n /tmp/pg-p12/ocp-debug.sh && echo 'OCP_DEBUG_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p12\ncat >/tmp/pg-p12/ocp-debug.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\noc get co\noc get mcp\noc get csr | grep Pending || true\n# Node inspection without raw SSH:\n# oc debug node/worker-0 -- chroot /host crictl ps\n# Red Hat support diagnostic bundle:\n# oc adm must-gather --dest-dir=./must-gather-bundle\nEOF\nbash -n /tmp/pg-p12/ocp-debug.sh && echo 'OCP_DEBUG_OK'",
      "flagBreakdown": [
        [
          "oc get mcp",
          "Checks MachineConfigPool rollout / Degraded node state."
        ],
        [
          "oc adm must-gather",
          "Collects full cluster events, operator logs, YAMLs & audit bundle for Red Hat Support."
        ],
        [
          "oc debug node/<n> -- chroot /host",
          "Safe privileged node shell without needing SSH keys!"
        ]
      ],
      "checks": [
        {
          "label": "Valid script with oc get co, mcp, debug node & must-gather",
          "cmd": "bash -n /tmp/pg-p12/ocp-debug.sh && grep -q 'oc get co' /tmp/pg-p12/ocp-debug.sh && grep -q 'must-gather' /tmp/pg-p12/ocp-debug.sh && grep -q 'oc debug node' /tmp/pg-p12/ocp-debug.sh",
          "simMatch": [
            "must-gather",
            "oc debug node"
          ]
        }
      ],
      "concept": {
        "architecture": "oc get co -> oc get mcp -> oc get csr -> oc debug node (chroot /host) -> oc adm must-gather -> Red Hat Case!",
        "underTheHood": "When scaling MachineSets on bare metal/UPI, newly booted workers won't join until you approve Pending CSRs (`oc adm certificate approve`)!",
        "multiCloud": "OpenShift Data Foundation (ODF) runs Ceph inside OCP providing RWO (RBD), RWX (CephFS), and S3 (NooBaa)!",
        "secCostTraps": "Scrub sensitive secrets before attaching bundles to external tickets.",
        "interviewPitch": "\"In OpenShift 4 Day-2 incidents I check oc get co, oc get mcp, and pending CSRs first, inspect nodes safely using oc debug node with chroot /host instead of SSH, and generate diagnostic bundles with oc adm must-gather.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p12_oc06",
      "section": "w47",
      "code": "OCP-1",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "openshift",
      "title": "🏆 Graduation Sweep: OCP-1 Complete & Clean (960/960 Hours!)",
      "ticketSeverity": "OPS · GRADUATE",
      "scenario": "Final cleanup of /tmp/pg-p12 — completing ALL 12 PHASES (W01–W48, 960 hours) of the Multi-Cloud, DevOps & OpenShift 4 2027 Enterprise SRE Playground!",
      "mission": [
        "Step 1: Review your completed Phase 12 artifacts in /tmp/pg-p12.",
        "Step 2: Run the final graduation sweep 'rm -rf /tmp/pg-p12' so your sandbox is spotless.",
        "Step 3: Click 'Verify My Fix' to lock in 12/12 Phases complete!"
      ],
      "setupCmd": "echo 'READY: Final Phase 12 graduation cleanup!'",
      "resetCmd": "echo 'Graduation step.'",
      "starterCmd": "ls -la /tmp/pg-p12 2>/dev/null || echo 'Spotless!'",
      "hints": [
        "Goal: Remove /tmp/pg-p12 so 'test ! -e /tmp/pg-p12' passes.",
        "rm -rf /tmp/pg-p12 && echo 'ALL 12 PHASES COMPLETE!'",
        "rm -rf /tmp/pg-p12 && echo 'CONGRATULATIONS: ALL 12 PHASES (P1-P12) COMPLETE!'"
      ],
      "solutionCmd": "rm -rf /tmp/pg-p12 && echo 'CONGRATULATIONS: ALL 12 PHASES (P1-P12) COMPLETE!'",
      "flagBreakdown": [
        [
          "rm -rf /tmp/pg-p12",
          "Clears final Phase 12 local scratch artifacts."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p12 removed cleanly — 12/12 Phases done!",
          "cmd": "test ! -e /tmp/pg-p12",
          "simMatch": [
            "rm -rf",
            "pg-p12"
          ]
        }
      ],
      "concept": {
        "architecture": "P1 Linux/Net -> P2 Azure/AZ-104 -> P3-P4 Docker/K8s/CKA -> P5-P6 AWS/DB -> P7-P9 TF/CI/Vault/GitOps -> P10 Python/Obs -> P11 GenAI -> P12 OpenShift 4!",
        "underTheHood": "You now have end-to-end depth across hardware, Linux kernel, networking, AWS, Azure, Docker, Kubernetes, IaC, DevSecOps, GitOps, Python, 3-pillar Observability, GenAI/RAG, and Red Hat OpenShift 4!",
        "multiCloud": "Ready for Senior Multi-Cloud DevOps / Platform / SRE / OpenShift roles!",
        "secCostTraps": "Keep GitHub portfolio repos clean, green CI badges passing, and cloud sandboxes at $0!",
        "interviewPitch": "\"I built and operated end-to-end labs across all 12 phases — from Linux kernel debugging and multi-AZ cloud networking to CKA, Terraform/OIDC, Vault/GitOps, OpenTelemetry, RAG AIOps, and OpenShift 4 EX280.\""
      },
      "simWidget": "none"
    }
  ]
};
