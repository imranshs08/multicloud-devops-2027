window.PHASE4_PLAYGROUND = {
  "version": "1.0",
  "phase": "P4",
  "title": "Phase 4 Enterprise SRE Playground — Dedicated CKA Sprint (W12–W15)",
  "subtitle": "8 high-yield CKA exam break-fix labs: etcd backup/restore, kubeadm upgrade sequence, Node NotReady/crictl, Default-Deny NetworkPolicy (+DNS 53!), Gateway API, Taints/Affinity & Lightning drills.",
  "sections": [
    [
      "w12",
      "W12 etcd & Upgrade (2)"
    ],
    [
      "w13",
      "W13 Scheduling (2)"
    ],
    [
      "w14",
      "W14 NetPol & Debug (2)"
    ],
    [
      "w15",
      "W15 CKA Exam Drills (2)"
    ]
  ],
  "challenges": [
    {
      "id": "p4_cka01",
      "section": "w12",
      "code": "CKA-401",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "cka",
      "title": "etcd Snapshot Backup & Restore Under 6 Minutes (Exam Classic!)",
      "ticketSeverity": "EXAM · 25% WEIGHT",
      "scenario": "A misbehaving controller wiped all namespaces in Production! Author the exact ETCDCTL_API=3 snapshot save + restore runbook (/tmp/pg-p4/etcd-dr.sh) using cacert, cert, key, and --data-dir to a NEW directory (never overwrite live etcd!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Write a valid Bash script at /tmp/pg-p4/etcd-dr.sh using ETCDCTL_API=3.",
        "Step 3: Include BOTH 'etcdctl snapshot save' (referencing '/etc/kubernetes/pki/etcd/' ca/cert/key) AND 'etcdctl snapshot restore' with '--data-dir' pointing to a fresh directory.",
        "Step 4: Syntax-check with 'bash -n /tmp/pg-p4/etcd-dr.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/etcd-dr.sh && echo 'READY: Build CKA etcd backup & restore script.'",
      "resetCmd": "rm -f /tmp/pg-p4/etcd-dr.sh && echo 'RESET: Removed etcd-dr.sh'",
      "starterCmd": "# Remember: etcdctl snapshot restore creates a NEW data-dir, then update /etc/kubernetes/manifests/etcd.yaml hostPath!",
      "hints": [
        "Goal: /tmp/pg-p4/etcd-dr.sh must pass 'bash -n' and contain 'snapshot save', 'snapshot restore', '--data-dir', and 'pki/etcd'.",
        "cat >/tmp/pg-p4/etcd-dr.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nETCDCTL_API=3 etcdctl snapshot save /tmp/etcd.db --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key\nETCDCTL_API=3 etcdctl snapshot restore /tmp/etcd.db --data-dir=/var/lib/etcd-restored\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/etcd-dr.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\n# 1. Backup snapshot\nETCDCTL_API=3 etcdctl \\\n  --endpoints=https://127.0.0.1:2379 \\\n  --cacert=/etc/kubernetes/pki/etcd/ca.crt \\\n  --cert=/etc/kubernetes/pki/etcd/server.crt \\\n  --key=/etc/kubernetes/pki/etcd/server.key \\\n  snapshot save /opt/etcd-backup.db\n# 2. Verify snapshot integrity\nETCDCTL_API=3 etcdutl snapshot status /opt/etcd-backup.db --write-out=table\n# 3. Restore to NEW data-dir (then edit hostPath in /etc/kubernetes/manifests/etcd.yaml!)\nETCDCTL_API=3 etcdutl snapshot restore /opt/etcd-backup.db \\\n  --data-dir=/var/lib/etcd-from-backup\nEOF\nbash -n /tmp/pg-p4/etcd-dr.sh && echo 'ETCD_DR_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/etcd-dr.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\n# 1. Backup snapshot\nETCDCTL_API=3 etcdctl \\\n  --endpoints=https://127.0.0.1:2379 \\\n  --cacert=/etc/kubernetes/pki/etcd/ca.crt \\\n  --cert=/etc/kubernetes/pki/etcd/server.crt \\\n  --key=/etc/kubernetes/pki/etcd/server.key \\\n  snapshot save /opt/etcd-backup.db\n# 2. Verify snapshot integrity\nETCDCTL_API=3 etcdutl snapshot status /opt/etcd-backup.db --write-out=table\n# 3. Restore to NEW data-dir (then edit hostPath in /etc/kubernetes/manifests/etcd.yaml!)\nETCDCTL_API=3 etcdutl snapshot restore /opt/etcd-backup.db \\\n  --data-dir=/var/lib/etcd-from-backup\nEOF\nbash -n /tmp/pg-p4/etcd-dr.sh && echo 'ETCD_DR_OK'",
      "flagBreakdown": [
        [
          "ETCDCTL_API=3",
          "Mandatory API v3 selector for modern etcd."
        ],
        [
          "etcdutl snapshot restore --data-dir",
          "Restores cleanly to a fresh directory (chown/point etcd.yaml hostPath afterwards!)."
        ],
        [
          "ca.crt / server.crt / server.key",
          "TLS certs found inside /etc/kubernetes/pki/etcd/ (check etcd.yaml!)."
        ]
      ],
      "checks": [
        {
          "label": "Passes bash -n & includes snapshot save + restore",
          "cmd": "bash -n /tmp/pg-p4/etcd-dr.sh && grep -q 'snapshot save' /tmp/pg-p4/etcd-dr.sh && grep -q 'snapshot restore' /tmp/pg-p4/etcd-dr.sh",
          "simMatch": [
            "snapshot save",
            "snapshot restore"
          ]
        },
        {
          "label": "Uses --data-dir & /etc/kubernetes/pki/etcd certs",
          "cmd": "grep -q -- '--data-dir' /tmp/pg-p4/etcd-dr.sh && grep -q 'pki/etcd' /tmp/pg-p4/etcd-dr.sh",
          "simMatch": [
            "data-dir",
            "pki/etcd"
          ]
        }
      ],
      "concept": {
        "architecture": "etcd.yaml (check cert paths) -> snapshot save -> snapshot status -> snapshot restore --data-dir=/var/lib/etcd-new -> update hostPath in etcd.yaml -> kubelet auto-restarts etcd!",
        "underTheHood": "Wait ~30s after editing etcd.yaml so static pod etcd restarts and kube-apiserver reconnects cleanly.",
        "multiCloud": "Same procedure applies to self-managed OpenShift 4 (cluster-backup.sh) and kubeadm clusters!",
        "secCostTraps": "Encrypt etcd snapshots at rest (contains ALL cluster Secrets!) and copy off-node to S3/Blob!",
        "interviewPitch": "\"To restore etcd safely, I verify cert paths in /etc/kubernetes/manifests/etcd.yaml, run snapshot restore into a brand-new --data-dir, and update the etcd static Pod hostPath so kubelet restarts it cleanly.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka02",
      "section": "w12",
      "code": "CKA-402",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "cka",
      "title": "Zero-Mistake kubeadm Minor Upgrade Order (Control -> Worker)",
      "ticketSeverity": "EXAM · UPGRADE",
      "scenario": "A cluster is running v1.30 and must upgrade to v1.31 without dropping workloads! Write the exact ordered upgrade runbook (/tmp/pg-p4/kubeadm-upgrade.sh) remembering the 1-minor-version-at-a-time rule.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Write a valid Bash runbook at /tmp/pg-p4/kubeadm-upgrade.sh showing the exact CKA upgrade order (kubeadm -> drain -> upgrade apply -> kubelet/kubectl -> uncordon).",
        "Step 3: Include 'kubeadm upgrade apply', 'kubectl drain <node> --ignore-daemonsets', and 'kubectl uncordon <node>'.",
        "Step 4: Verify with 'bash -n /tmp/pg-p4/kubeadm-upgrade.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/kubeadm-upgrade.sh && echo 'READY: Write kubeadm upgrade sequence.'",
      "resetCmd": "rm -f /tmp/pg-p4/kubeadm-upgrade.sh && echo 'RESET: Removed kubeadm-upgrade.sh'",
      "starterCmd": "# Always: drain --ignore-daemonsets BEFORE upgrading kubelet, then uncordon AFTER!",
      "hints": [
        "Goal: /tmp/pg-p4/kubeadm-upgrade.sh must pass 'bash -n' and contain 'upgrade apply', 'ignore-daemonsets', and 'uncordon'.",
        "cat >/tmp/pg-p4/kubeadm-upgrade.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nkubectl drain controlplane --ignore-daemonsets\nsudo kubeadm upgrade apply v1.31.0\nkubectl uncordon controlplane\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/kubeadm-upgrade.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\n# Control Plane Node:\nsudo apt-mark unhold kubeadm && sudo apt-get update && sudo apt-get install -y kubeadm='1.31.*' && sudo apt-mark hold kubeadm\nsudo kubeadm upgrade plan\nsudo kubeadm upgrade apply v1.31.0 -y\nkubectl drain cp-1 --ignore-daemonsets --delete-emptydir-data\nsudo apt-mark unhold kubelet kubectl && sudo apt-get install -y kubelet='1.31.*' kubectl='1.31.*' && sudo apt-mark hold kubelet kubectl\nsudo systemctl daemon-reload && sudo systemctl restart kubelet\nkubectl uncordon cp-1\n# Worker nodes: run 'kubeadm upgrade node' instead of 'upgrade apply'!\nEOF\nbash -n /tmp/pg-p4/kubeadm-upgrade.sh && echo 'UPGRADE_SEQ_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/kubeadm-upgrade.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\n# Control Plane Node:\nsudo apt-mark unhold kubeadm && sudo apt-get update && sudo apt-get install -y kubeadm='1.31.*' && sudo apt-mark hold kubeadm\nsudo kubeadm upgrade plan\nsudo kubeadm upgrade apply v1.31.0 -y\nkubectl drain cp-1 --ignore-daemonsets --delete-emptydir-data\nsudo apt-mark unhold kubelet kubectl && sudo apt-get install -y kubelet='1.31.*' kubectl='1.31.*' && sudo apt-mark hold kubelet kubectl\nsudo systemctl daemon-reload && sudo systemctl restart kubelet\nkubectl uncordon cp-1\n# Worker nodes: run 'kubeadm upgrade node' instead of 'upgrade apply'!\nEOF\nbash -n /tmp/pg-p4/kubeadm-upgrade.sh && echo 'UPGRADE_SEQ_OK'",
      "flagBreakdown": [
        [
          "apt-mark unhold / hold",
          "Unlocks pinned K8s packages strictly during upgrade, then re-locks them."
        ],
        [
          "upgrade apply vs upgrade node",
          "apply runs ONCE on first control-plane node; node runs on all other nodes."
        ],
        [
          "--ignore-daemonsets",
          "Allows drain to succeed without fighting node-level DaemonSets."
        ]
      ],
      "checks": [
        {
          "label": "Valid script with upgrade apply, drain --ignore-daemonsets & uncordon",
          "cmd": "bash -n /tmp/pg-p4/kubeadm-upgrade.sh && grep -q 'upgrade apply' /tmp/pg-p4/kubeadm-upgrade.sh && grep -q 'ignore-daemonsets' /tmp/pg-p4/kubeadm-upgrade.sh && grep -q 'uncordon' /tmp/pg-p4/kubeadm-upgrade.sh",
          "simMatch": [
            "upgrade apply",
            "uncordon"
          ]
        }
      ],
      "concept": {
        "architecture": "CP1: kubeadm -> upgrade apply -> drain -> kubelet/kubectl -> restart -> uncordon  |  Workers: upgrade node -> drain -> kubelet -> uncordon",
        "underTheHood": "Kubernetes supports strictly +1 minor skew at a time (1.30 -> 1.31 -> 1.32); skipping minors breaks API compatibility.",
        "multiCloud": "EKS/AKS manage control-plane upgrades; OpenShift uses Cluster Version Operator (CVO) OTA upgrades!",
        "secCostTraps": "Always take an etcd snapshot BEFORE upgrading control plane!",
        "interviewPitch": "\"I upgrade kubeadm clusters one minor version at a time after taking an etcd backup: first kubeadm and upgrade apply on the primary control plane, then drain --ignore-daemonsets, upgrade kubelet/kubectl, restart kubelet, and uncordon — repeating with upgrade node on workers.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka03",
      "section": "w13",
      "code": "CKA-403",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "cka",
      "title": "Pin DB Pods With Taints, Tolerations & NodeAffinity",
      "ticketSeverity": "EXAM · 15% WEIGHT",
      "scenario": "Batch jobs keep stealing RAM on your dedicated GPU/DB nodes! Author /tmp/pg-p4/gpu-affinity.yaml combining a Toleration (dedicated=gpu:NoSchedule) AND required NodeAffinity so ONLY approved Pods land there.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Create a Kubernetes Pod YAML at /tmp/pg-p4/gpu-affinity.yaml that schedules strictly onto tainted dedicated nodes.",
        "Step 3: Define BOTH 'tolerations:' AND 'affinity.nodeAffinity.requiredDuringSchedulingIgnoredDuringExecution:'.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/gpu-affinity.yaml && echo 'READY: Build taint + affinity Pod YAML.'",
      "resetCmd": "rm -f /tmp/pg-p4/gpu-affinity.yaml && echo 'RESET: Removed gpu-affinity.yaml'",
      "starterCmd": "# Trap: Toleration ALONE lets a Pod schedule there — it does NOT force it there (add nodeAffinity!)",
      "hints": [
        "Goal: /tmp/pg-p4/gpu-affinity.yaml must contain both 'tolerations:' and 'requiredDuringSchedulingIgnoredDuringExecution:'.",
        "cat >/tmp/pg-p4/gpu-affinity.yaml <<'EOF'\napiVersion: v1\nkind: Pod\nmetadata: { name: db-pinned }\nspec:\n  tolerations: [{ key: \"tier\", operator: \"Equal\", value: \"db\", effect: \"NoSchedule\" }]\n  affinity:\n    nodeAffinity:\n      requiredDuringSchedulingIgnoredDuringExecution:\n        nodeSelectorTerms: [{ matchExpressions: [{ key: \"tier\", operator: \"In\", values: [\"db\"] }] }]\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/gpu-affinity.yaml <<'EOF'\napiVersion: v1\nkind: Pod\nmetadata: { name: ml-trainer }\nspec:\n  tolerations:\n    - key: \"dedicated\"\n      operator: \"Equal\"\n      value: \"gpu\"\n      effect: \"NoSchedule\"\n  affinity:\n    nodeAffinity:\n      requiredDuringSchedulingIgnoredDuringExecution:\n        nodeSelectorTerms:\n          - matchExpressions:\n              - key: hardware\n                operator: In\n                values: [\"gpu\"]\n  containers:\n    - name: trainer\n      image: busybox:1.36\n      command: [\"sleep\", \"3600\"]\nEOF\ngrep -q 'tolerations:' /tmp/pg-p4/gpu-affinity.yaml && grep -q 'nodeAffinity:' /tmp/pg-p4/gpu-affinity.yaml && echo 'AFFINITY_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/gpu-affinity.yaml <<'EOF'\napiVersion: v1\nkind: Pod\nmetadata: { name: ml-trainer }\nspec:\n  tolerations:\n    - key: \"dedicated\"\n      operator: \"Equal\"\n      value: \"gpu\"\n      effect: \"NoSchedule\"\n  affinity:\n    nodeAffinity:\n      requiredDuringSchedulingIgnoredDuringExecution:\n        nodeSelectorTerms:\n          - matchExpressions:\n              - key: hardware\n                operator: In\n                values: [\"gpu\"]\n  containers:\n    - name: trainer\n      image: busybox:1.36\n      command: [\"sleep\", \"3600\"]\nEOF\ngrep -q 'tolerations:' /tmp/pg-p4/gpu-affinity.yaml && grep -q 'nodeAffinity:' /tmp/pg-p4/gpu-affinity.yaml && echo 'AFFINITY_OK'",
      "flagBreakdown": [
        [
          "NoSchedule vs NoExecute",
          "NoSchedule blocks new Pods; NoExecute ALSO evicts already-running Pods!"
        ],
        [
          "required vs preferred",
          "required = hard constraint (Pending if unmatched); preferred = soft weight."
        ]
      ],
      "checks": [
        {
          "label": "Contains both tolerations & required nodeAffinity",
          "cmd": "grep -q 'tolerations:' /tmp/pg-p4/gpu-affinity.yaml && grep -q 'requiredDuringSchedulingIgnoredDuringExecution:' /tmp/pg-p4/gpu-affinity.yaml",
          "simMatch": [
            "tolerations",
            "nodeAffinity"
          ]
        }
      ],
      "concept": {
        "architecture": "Taint/Toleration (REPEL others from GPU node) + NodeAffinity (ATTRACT ML Pod to GPU node) = Exclusive Dedication!",
        "underTheHood": "Remember taints are applied to Nodes (`kubectl taint nodes n1 dedicated=gpu:NoSchedule`) and tolerations go on Pods!",
        "multiCloud": "Same pattern dedicates Spot/Preemptible pools vs On-Demand DB pools in EKS Karpenter & AKS nodepools!",
        "secCostTraps": "Use PodAntiAffinity across topology.kubernetes.io/zone so 3 API replicas never land in 1 AZ!",
        "interviewPitch": "\"A toleration only permits a Pod onto a tainted node — it doesn't guarantee placement there. To dedicate nodes exclusively, I pair a node taint + Pod toleration with required NodeAffinity, and use topologySpreadConstraints for multi-AZ resilience.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka04",
      "section": "w13",
      "code": "CKA-404",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "cka",
      "title": "Sidecar Log-Tailer Multi-Container Pod With Shared emptyDir",
      "ticketSeverity": "EXAM · WORKLOADS",
      "scenario": "A legacy app writes logs only to /var/log/app.log instead of stdout! Build /tmp/pg-p4/sidecar.yaml mounting a shared emptyDir volume between the main writer container and a busybox tailer sidecar.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Create a multi-container Pod manifest at /tmp/pg-p4/sidecar.yaml with an app container + log-tailer sidecar sharing a single 'emptyDir:' volume.",
        "Step 3: Ensure BOTH containers define 'volumeMounts:' (>= 2 occurrences of 'volumeMounts:') mounting the shared emptyDir volume, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/sidecar.yaml && echo 'READY: Build shared emptyDir sidecar Pod.'",
      "resetCmd": "rm -f /tmp/pg-p4/sidecar.yaml && echo 'RESET: Removed sidecar.yaml'",
      "starterCmd": "# Remember: containers inside 1 Pod share network (localhost) & declared volumes!",
      "hints": [
        "Goal: /tmp/pg-p4/sidecar.yaml must define 'emptyDir:' AND at least 2 'volumeMounts:' blocks (one per container).",
        "cat >/tmp/pg-p4/sidecar.yaml <<'EOF'\napiVersion: v1\nkind: Pod\nmetadata: { name: app-with-sidecar }\nspec:\n  volumes: [{ name: logs, emptyDir: {} }]\n  containers:\n    - { name: app, image: busybox:1.36, volumeMounts: [{ name: logs, mountPath: /var/log }] }\n    - { name: sidecar, image: busybox:1.36, volumeMounts: [{ name: logs, mountPath: /var/log }] }\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/sidecar.yaml <<'EOF'\napiVersion: v1\nkind: Pod\nmetadata: { name: app-with-sidecar }\nspec:\n  volumes:\n    - name: logs\n      emptyDir: {}\n  containers:\n    - name: app\n      image: busybox:1.36\n      args: [\"/bin/sh\", \"-c\", \"while true; do date >> /var/log/app.log; sleep 5; done\"]\n      volumeMounts: [{ name: logs, mountPath: /var/log }]\n    - name: log-sidecar\n      image: busybox:1.36\n      args: [\"/bin/sh\", \"-c\", \"tail -n+1 -F /var/log/app.log\"]\n      volumeMounts: [{ name: logs, mountPath: /var/log }]\nEOF\ngrep -q 'emptyDir' /tmp/pg-p4/sidecar.yaml && grep -q 'tail -n+1 -F' /tmp/pg-p4/sidecar.yaml && echo 'SIDECAR_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/sidecar.yaml <<'EOF'\napiVersion: v1\nkind: Pod\nmetadata: { name: app-with-sidecar }\nspec:\n  volumes:\n    - name: logs\n      emptyDir: {}\n  containers:\n    - name: app\n      image: busybox:1.36\n      args: [\"/bin/sh\", \"-c\", \"while true; do date >> /var/log/app.log; sleep 5; done\"]\n      volumeMounts: [{ name: logs, mountPath: /var/log }]\n    - name: log-sidecar\n      image: busybox:1.36\n      args: [\"/bin/sh\", \"-c\", \"tail -n+1 -F /var/log/app.log\"]\n      volumeMounts: [{ name: logs, mountPath: /var/log }]\nEOF\ngrep -q 'emptyDir' /tmp/pg-p4/sidecar.yaml && grep -q 'tail -n+1 -F' /tmp/pg-p4/sidecar.yaml && echo 'SIDECAR_OK'",
      "flagBreakdown": [
        [
          "emptyDir: {}",
          "Fast ephemeral volume shared between containers in the same Pod."
        ],
        [
          "tail -n+1 -F",
          "Streams from byte 1 and follows file rotation cleanly."
        ]
      ],
      "checks": [
        {
          "label": "Shared emptyDir & 2 containers defined",
          "cmd": "grep -q 'emptyDir:' /tmp/pg-p4/sidecar.yaml && test $(grep -c 'volumeMounts:' /tmp/pg-p4/sidecar.yaml) -ge 2",
          "simMatch": [
            "emptyDir",
            "sidecar"
          ]
        }
      ],
      "concept": {
        "architecture": "[app container] --writes--> [shared emptyDir /var/log] <--tails-- [log-sidecar -> stdout -> Fluent Bit!]",
        "underTheHood": "Kubernetes 1.29+ also supports native Sidecar Containers (`initContainers` with `restartPolicy: Always`) that start BEFORE main apps!",
        "multiCloud": "Same pattern underpins Istio/Linkerd Envoy proxies and Vault Agent secret injectors.",
        "secCostTraps": "Always set `sizeLimit` on emptyDir so runaway logs can't fill node ephemeral disk!",
        "interviewPitch": "\"For legacy apps writing to files instead of stdout, I add a lightweight log-streaming sidecar sharing a size-limited emptyDir volume — or native restartPolicy: Always initContainer sidecars in K8s 1.29+.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka05",
      "section": "w14",
      "code": "CKA-405",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "cka",
      "title": "Default-Deny NetworkPolicy Trap (Don't Break CoreDNS Port 53!)",
      "ticketSeverity": "EXAM · 20% WEIGHT",
      "scenario": "A security team applied default-deny-egress and broke EVERY microservice DNS lookup instantly! Author /tmp/pg-p4/netpol.yaml with default-deny Ingress+Egress PLUS explicit UDP/TCP port 53 egress to kube-system CoreDNS!",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Author a zero-trust NetworkPolicy at /tmp/pg-p4/netpol.yaml specifying policyTypes for BOTH 'Ingress' and 'Egress'.",
        "Step 3: Add an Egress rule allowing CoreDNS on 'port: 53' for BOTH 'UDP' and 'TCP' protocols so DNS doesn't break!",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/netpol.yaml && echo 'READY: Build zero-trust NetworkPolicy allowing DNS 53.'",
      "resetCmd": "rm -f /tmp/pg-p4/netpol.yaml && echo 'RESET: Removed netpol.yaml'",
      "starterCmd": "# Remember: YAML 'OR' vs 'AND' trap — list item with BOTH namespaceSelector+podSelector is AND!",
      "hints": [
        "Goal: /tmp/pg-p4/netpol.yaml must include 'Ingress', 'Egress', 'UDP', 'TCP', and 'port: 53'.",
        "cat >/tmp/pg-p4/netpol.yaml <<'EOF'\napiVersion: networking.k8s.io/v1\nkind: NetworkPolicy\nmetadata: { name: default-deny-allow-dns }\nspec:\n  podSelector: {}\n  policyTypes: [Ingress, Egress]\n  egress: [{ ports: [{ protocol: UDP, port: 53 }, { protocol: TCP, port: 53 }] }]\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/netpol.yaml <<'EOF'\napiVersion: networking.k8s.io/v1\nkind: NetworkPolicy\nmetadata: { name: default-deny-all, namespace: prod }\nspec:\n  podSelector: {}\n  policyTypes: [\"Ingress\", \"Egress\"]\n---\napiVersion: networking.k8s.io/v1\nkind: NetworkPolicy\nmetadata: { name: allow-dns, namespace: prod }\nspec:\n  podSelector: {}\n  policyTypes: [\"Egress\"]\n  egress:\n    - to:\n        - namespaceSelector:\n            matchLabels: { kubernetes.io/metadata.name: kube-system }\n          podSelector:\n            matchLabels: { k8s-app: kube-dns }\n      ports:\n        - { protocol: UDP, port: 53 }\n        - { protocol: TCP, port: 53 }\nEOF\ngrep -q 'policyTypes:' /tmp/pg-p4/netpol.yaml && grep -q 'port: 53' /tmp/pg-p4/netpol.yaml && echo 'NETPOL_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/netpol.yaml <<'EOF'\napiVersion: networking.k8s.io/v1\nkind: NetworkPolicy\nmetadata: { name: default-deny-all, namespace: prod }\nspec:\n  podSelector: {}\n  policyTypes: [\"Ingress\", \"Egress\"]\n---\napiVersion: networking.k8s.io/v1\nkind: NetworkPolicy\nmetadata: { name: allow-dns, namespace: prod }\nspec:\n  podSelector: {}\n  policyTypes: [\"Egress\"]\n  egress:\n    - to:\n        - namespaceSelector:\n            matchLabels: { kubernetes.io/metadata.name: kube-system }\n          podSelector:\n            matchLabels: { k8s-app: kube-dns }\n      ports:\n        - { protocol: UDP, port: 53 }\n        - { protocol: TCP, port: 53 }\nEOF\ngrep -q 'policyTypes:' /tmp/pg-p4/netpol.yaml && grep -q 'port: 53' /tmp/pg-p4/netpol.yaml && echo 'NETPOL_OK'",
      "flagBreakdown": [
        [
          "AND vs OR rule",
          "Same '-' list item = AND (ns AND pod); separate '-' items = OR!"
        ],
        [
          "UDP & TCP 53",
          "DNS queries use UDP/53 and large/truncated replies fall back to TCP/53."
        ],
        [
          "CNI requirement",
          "Flannel does NOT enforce NetworkPolicy — use Calico, Cilium, or OpenShift OVN-Kubernetes!"
        ]
      ],
      "checks": [
        {
          "label": "Default-deny Ingress+Egress defined",
          "cmd": "grep -q 'Ingress' /tmp/pg-p4/netpol.yaml && grep -q 'Egress' /tmp/pg-p4/netpol.yaml",
          "simMatch": [
            "policyTypes",
            "Egress"
          ]
        },
        {
          "label": "Allows BOTH UDP & TCP port 53",
          "cmd": "grep -q 'UDP' /tmp/pg-p4/netpol.yaml && grep -q 'TCP' /tmp/pg-p4/netpol.yaml && grep -q 'port: 53' /tmp/pg-p4/netpol.yaml",
          "simMatch": [
            "port: 53",
            "UDP"
          ]
        }
      ],
      "concept": {
        "architecture": "[Default-Deny All] + [Explicit Allow DNS 53 (kube-dns)] + [Allow app->db:5432] = Zero-Trust Mesh!",
        "underTheHood": "The single most common YAML mistake in CKA exams is accidentally adding a '-' before podSelector — turning AND into OR and opening the entire cluster!",
        "multiCloud": "Cilium eBPF adds L7 HTTP/gRPC policies & Hubble observability across EKS, AKS, and OpenShift.",
        "secCostTraps": "Always test NetworkPolicy changes in staging with a quick busybox nc/dig pod before applying in prod.",
        "interviewPitch": "\"Whenever I roll out default-deny egress NetworkPolicies, I immediately pair them with explicit UDP and TCP port 53 egress to CoreDNS in kube-system — and carefully verify YAML list dashes so namespaceSelector and podSelector stay ANDed, not ORed.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka06",
      "section": "w14",
      "code": "CKA-406",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "cka",
      "title": "Worker Node NotReady! kubelet & crictl Break-Fix Checklist",
      "ticketSeverity": "SEV-1 · NODE",
      "scenario": "Worker node w-02 suddenly flipped NotReady! Author the exact 60-second node triage runbook (/tmp/pg-p4/node-notready.sh) using systemctl status kubelet, journalctl -u kubelet, crictl ps, and disk/memory check.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Write a valid Bash triage script at /tmp/pg-p4/node-notready.sh for diagnosing a Kubernetes worker node stuck in NotReady.",
        "Step 3: Include 'systemctl status kubelet', 'journalctl -u kubelet', and 'crictl ps' / 'crictl logs' checks.",
        "Step 4: Validate with 'bash -n /tmp/pg-p4/node-notready.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/node-notready.sh && echo 'READY: Build CKA node-NotReady triage script.'",
      "resetCmd": "rm -f /tmp/pg-p4/node-notready.sh && echo 'RESET: Removed node-notready.sh'",
      "starterCmd": "# Remember: Docker is NOT the default CRI anymore — use crictl (containerd/CRI-O)!",
      "hints": [
        "Goal: /tmp/pg-p4/node-notready.sh must pass 'bash -n' and contain 'kubelet', 'journalctl', and 'crictl'.",
        "cat >/tmp/pg-p4/node-notready.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nsystemctl status kubelet --no-pager\njournalctl -u kubelet -n 50 --no-pager\ncrictl ps -a\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/node-notready.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nkubectl describe node \"${1:-w-02}\" | grep -A8 Conditions || true\nsystemctl status kubelet containerd --no-pager || true\njournalctl -u kubelet -n 40 --no-pager || true\ncrictl ps -a || true\ndf -h / && df -i / && free -h\nEOF\nbash -n /tmp/pg-p4/node-notready.sh && echo 'NODE_DEBUG_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/node-notready.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nkubectl describe node \"${1:-w-02}\" | grep -A8 Conditions || true\nsystemctl status kubelet containerd --no-pager || true\njournalctl -u kubelet -n 40 --no-pager || true\ncrictl ps -a || true\ndf -h / && df -i / && free -h\nEOF\nbash -n /tmp/pg-p4/node-notready.sh && echo 'NODE_DEBUG_OK'",
      "flagBreakdown": [
        [
          "crictl ps -a",
          "CRI-standard replacement for docker ps on containerd & OpenShift CRI-O nodes."
        ],
        [
          "kubectl describe node -> Conditions",
          "Shows MemoryPressure, DiskPressure, PIDPressure, NetworkUnavailable."
        ]
      ],
      "checks": [
        {
          "label": "Valid script checking kubelet, journalctl & crictl",
          "cmd": "bash -n /tmp/pg-p4/node-notready.sh && grep -q 'kubelet' /tmp/pg-p4/node-notready.sh && grep -q 'crictl' /tmp/pg-p4/node-notready.sh",
          "simMatch": [
            "kubelet",
            "crictl"
          ]
        }
      ],
      "concept": {
        "architecture": "Node NotReady -> describe node (Conditions) -> ssh -> systemctl status kubelet/containerd -> journalctl -u kubelet -> crictl ps -> df -h/-i!",
        "underTheHood": "The #1 CKA break-fix trap is kubelet disabled/stopped OR wrong config path inside /var/lib/kubelet/config.yaml OR expired client cert!",
        "multiCloud": "On OpenShift 4, use `oc debug node/<n>` + `chroot /host` to inspect CRI-O/kubelet safely without raw SSH!",
        "secCostTraps": "Keep node root disks roomy so image GC doesn't trigger DiskPressure evictions.",
        "interviewPitch": "\"For a NotReady node I inspect Conditions via kubectl describe node, SSH (or oc debug node) in, verify kubelet and containerd/CRI-O via systemctl and journalctl -u kubelet, list runtime containers with crictl, and check disk/inodes/RAM.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka07",
      "section": "w15",
      "code": "CKA-407",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "cka",
      "title": "CKA Speed Aliases & Dry-Run YAML Generation",
      "ticketSeverity": "EXAM · SPEED",
      "scenario": "Typing YAML from scratch wastes 15 minutes in CKA! Write your exam muscle-memory speed sheet (/tmp/pg-p4/cka-speed.sh) with `export do='--dry-run=client -o yaml'`, `now='--force --grace-period=0'`, and imperative generators.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p4).",
        "Step 2: Create a valid Bash CKA speed sheet at /tmp/pg-p4/cka-speed.sh exporting alias k=kubectl and 'do=\"--dry-run=client -o yaml\"'.",
        "Step 3: Confirm it passes 'bash -n /tmp/pg-p4/cka-speed.sh' and contains '--dry-run=client -o yaml', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p4 && rm -f /tmp/pg-p4/cka-speed.sh && echo 'READY: Build CKA speed command sheet.'",
      "resetCmd": "rm -f /tmp/pg-p4/cka-speed.sh && echo 'RESET: Removed cka-speed.sh'",
      "starterCmd": "# export do='--dry-run=client -o yaml' saves 10+ minutes per exam!",
      "hints": [
        "Goal: /tmp/pg-p4/cka-speed.sh must pass 'bash -n' and contain the exact string 'dry-run=client -o yaml'.",
        "cat >/tmp/pg-p4/cka-speed.sh <<'EOF'\n#!/usr/bin/env bash\nalias k=kubectl\nexport do='--dry-run=client -o yaml'\n# Example: k run web --image=nginx:1.27 $do > pod.yaml\nEOF",
        "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/cka-speed.sh <<'EOF'\n#!/usr/bin/env bash\nalias k=kubectl\nexport do='--dry-run=client -o yaml'\nexport now='--force --grace-period=0'\n# Examples:\n# k run nginx --image=nginx:1.27 $do > pod.yaml\n# k create deploy web --image=nginx:1.27 --replicas=3 $do > deploy.yaml\n# k create role viewer --verb=get,list --resource=pods $do > role.yaml\n# k delete pod stuck $now\nEOF\nbash -n /tmp/pg-p4/cka-speed.sh && grep -q 'dry-run=client' /tmp/pg-p4/cka-speed.sh && echo 'SPEED_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p4\ncat >/tmp/pg-p4/cka-speed.sh <<'EOF'\n#!/usr/bin/env bash\nalias k=kubectl\nexport do='--dry-run=client -o yaml'\nexport now='--force --grace-period=0'\n# Examples:\n# k run nginx --image=nginx:1.27 $do > pod.yaml\n# k create deploy web --image=nginx:1.27 --replicas=3 $do > deploy.yaml\n# k create role viewer --verb=get,list --resource=pods $do > role.yaml\n# k delete pod stuck $now\nEOF\nbash -n /tmp/pg-p4/cka-speed.sh && grep -q 'dry-run=client' /tmp/pg-p4/cka-speed.sh && echo 'SPEED_OK'",
      "flagBreakdown": [
        [
          "--dry-run=client -o yaml",
          "Generates spotless valid YAML offline in <1s."
        ],
        [
          "--force --grace-period=0",
          "Deletes stuck exam test Pods instantly."
        ]
      ],
      "checks": [
        {
          "label": "Valid sheet with --dry-run=client -o yaml",
          "cmd": "bash -n /tmp/pg-p4/cka-speed.sh && grep -q 'dry-run=client -o yaml' /tmp/pg-p4/cka-speed.sh",
          "simMatch": [
            "dry-run=client"
          ]
        }
      ],
      "concept": {
        "architecture": "Imperative command + $do (--dry-run=client -o yaml) -> edit 2 lines -> kubectl apply -f!",
        "underTheHood": "Always check `kubectl config use-context <ctx>` FIRST on every CKA question — solving on the wrong cluster gives 0 points!",
        "multiCloud": "Exact same `--dry-run=client -o yaml` trick works on OpenShift `oc` CLI too!",
        "secCostTraps": "Never use --force --grace-period=0 on stateful DB Pods in production (risks corruption!).",
        "interviewPitch": "\"I speed up K8s manifest creation using imperative generators with --dry-run=client -o yaml, verify my active context first, and save --force --grace-period=0 strictly for disposable test pods.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p4_cka08",
      "section": "w15",
      "code": "CKA-408",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "cka",
      "title": "Phase 4 Cleanup Sweep (Ready for AWS Phase 5!)",
      "ticketSeverity": "OPS · SWEEP",
      "scenario": "Clean up /tmp/pg-p4 scratch manifests cleanly once CKA drills pass.",
      "mission": [
        "Step 1: Remove the Phase 4 local scratch directory with 'rm -rf /tmp/pg-p4'.",
        "Step 2: Confirm /tmp/pg-p4 is removed and click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Clean /tmp/pg-p4'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/pg-p4 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: Remove /tmp/pg-p4 so 'test ! -e /tmp/pg-p4' succeeds.",
        "rm -rf /tmp/pg-p4",
        "rm -rf /tmp/pg-p4 && echo 'P4_CLEAN_OK'"
      ],
      "solutionCmd": "rm -rf /tmp/pg-p4 && echo 'P4_CLEAN_OK'",
      "flagBreakdown": [
        [
          "rm -rf /tmp/pg-p4",
          "Removes all Phase 4 local scratch YAML/scripts."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p4 removed cleanly",
          "cmd": "test ! -e /tmp/pg-p4",
          "simMatch": [
            "rm -rf",
            "pg-p4"
          ]
        }
      ],
      "concept": {
        "architecture": "P4 Complete -> CKA Ready (< June!) -> Next: P5 AWS SAA + DB Ops!",
        "underTheHood": "Clean local scratch folders after each sprint so disk stays light.",
        "multiCloud": "Same cleanup habit applies to kind/k3d/minikube clusters (`kind delete cluster`).",
        "secCostTraps": "Keep kubeconfig clean of expired lab cluster tokens.",
        "interviewPitch": "\"I treat lab teardown as mandatory hygiene, deleting local scratch clusters and stale kubeconfig entries after every sprint.\""
      },
      "simWidget": "none"
    }
  ]
};
