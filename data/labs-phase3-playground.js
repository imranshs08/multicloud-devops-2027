window.PHASE3_PLAYGROUND = {
  "version": "1.0",
  "phase": "P3",
  "title": "Phase 3 Enterprise SRE Playground — Docker & Kubernetes Core (W09–W11)",
  "subtitle": "10 enterprise container & core K8s labs: multi-stage distroless Dockerfiles, non-root Compose, Pods, Deployments, StatefulSets, Probes, Services, Ingress, RBAC & PV/PVC.",
  "sections": [
    [
      "w09",
      "W09 Docker (3)"
    ],
    [
      "w10",
      "W10 K8s Workloads (4)"
    ],
    [
      "w11",
      "W11 Net, RBAC & PVC (3)"
    ]
  ],
  "challenges": [
    {
      "id": "p3_dk01",
      "section": "w09",
      "code": "DK-301",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "docker",
      "title": "Image Bloated to 1.1 GB & Running as Root! Multi-Stage Distroless Fix",
      "ticketSeverity": "SEV-2 · SEC",
      "scenario": "Trivy flagged 87 Critical CVEs on a 1.1 GB Node/Python Docker image running as UID 0! Author a hardened multi-stage Dockerfile (/tmp/pg-p3/Dockerfile) using a builder stage, minimal runtime stage, non-root USER, and HEALTHCHECK.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Write a hardened multi-stage Dockerfile at /tmp/pg-p3/Dockerfile with at least TWO pinned 'FROM ' stages (e.g., builder + slim/distroless runtime — NEVER use ':latest'!).",
        "Step 3: Switch to a numeric non-root user (e.g., 'USER 10001' or 'USER 65532' — matches '^USER [1-9][0-9]*').",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/Dockerfile && echo 'READY: Build hardened multi-stage Dockerfile at /tmp/pg-p3/Dockerfile'",
      "resetCmd": "rm -f /tmp/pg-p3/Dockerfile && echo 'RESET: Removed Dockerfile'",
      "starterCmd": "# Use FROM ... AS builder, then copy ONLY compiled artifacts to slim/distroless!",
      "hints": [
        "Goal: /tmp/pg-p3/Dockerfile must have >= 2 'FROM ' lines, a numeric 'USER <uid>' line (e.g., USER 10001), and ZERO ':latest' tags.",
        "cat >/tmp/pg-p3/Dockerfile <<'EOF'\nFROM python:3.12-slim AS builder\nWORKDIR /app\nCOPY . .\nFROM python:3.12-slim\nWORKDIR /app\nCOPY --from=builder /app /app\nUSER 10001\nCMD [\"python3\", \"-m\", \"http.server\", \"8080\"]\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/Dockerfile <<'EOF'\n# Stage 1: build deps\nFROM python:3.12-slim AS builder\nWORKDIR /app\nCOPY requirements.txt .\nRUN pip install --no-cache-dir --prefix=/install -r requirements.txt\n\n# Stage 2: hardened minimal runtime\nFROM python:3.12-slim AS runtime\nENV PYTHONDONTWRITEBYTECODE=1 PYTHONUNBUFFERED=1\nRUN useradd -r -u 10001 -g 0 appuser\nWORKDIR /app\nCOPY --from=builder /install /usr/local\nCOPY app.py .\nUSER 10001\nEXPOSE 8080\nHEALTHCHECK --interval=30s --timeout=3s CMD python3 -c \"import urllib.request; urllib.request.urlopen('http://127.0.0.1:8080/healthz')\" || exit 1\nCMD [\"python3\", \"app.py\"]\nEOF\ntest $(grep -c '^FROM ' /tmp/pg-p3/Dockerfile) -ge 2 && grep -q '^USER ' /tmp/pg-p3/Dockerfile && echo 'DOCKERFILE_HARDENED_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/Dockerfile <<'EOF'\n# Stage 1: build deps\nFROM python:3.12-slim AS builder\nWORKDIR /app\nCOPY requirements.txt .\nRUN pip install --no-cache-dir --prefix=/install -r requirements.txt\n\n# Stage 2: hardened minimal runtime\nFROM python:3.12-slim AS runtime\nENV PYTHONDONTWRITEBYTECODE=1 PYTHONUNBUFFERED=1\nRUN useradd -r -u 10001 -g 0 appuser\nWORKDIR /app\nCOPY --from=builder /install /usr/local\nCOPY app.py .\nUSER 10001\nEXPOSE 8080\nHEALTHCHECK --interval=30s --timeout=3s CMD python3 -c \"import urllib.request; urllib.request.urlopen('http://127.0.0.1:8080/healthz')\" || exit 1\nCMD [\"python3\", \"app.py\"]\nEOF\ntest $(grep -c '^FROM ' /tmp/pg-p3/Dockerfile) -ge 2 && grep -q '^USER ' /tmp/pg-p3/Dockerfile && echo 'DOCKERFILE_HARDENED_OK'",
      "flagBreakdown": [
        [
          "AS builder / COPY --from=builder",
          "Discards build tools and caches from final image."
        ],
        [
          "--no-cache-dir",
          "Avoids caching pip wheels inside image layers."
        ],
        [
          "USER 10001 (numeric!)",
          "Mandatory for K8s runAsNonRoot: true admission checks!"
        ],
        [
          "group 0 (OpenShift-ready)",
          "Arbitrary UIDs in OpenShift belong to root group 0."
        ]
      ],
      "checks": [
        {
          "label": "Dockerfile has >= 2 stages (multi-stage)",
          "cmd": "test $(grep -c '^FROM ' /tmp/pg-p3/Dockerfile) -ge 2",
          "simMatch": [
            "FROM",
            "builder"
          ]
        },
        {
          "label": "Runs as numeric non-root USER & no :latest tag",
          "cmd": "grep -qE '^USER [1-9][0-9]*' /tmp/pg-p3/Dockerfile && ! grep -q ':latest' /tmp/pg-p3/Dockerfile",
          "simMatch": [
            "USER 10001"
          ]
        }
      ],
      "concept": {
        "architecture": "[Stage 1: Builder (compilers, pip/npm)] --COPY artifacts--> [Stage 2: Runtime (slim/distroless, non-root, <80 MB!)]",
        "underTheHood": "Docker layers are content-addressed read-only unionfs (overlay2) layers; deleting a file in a later RUN does NOT shrink earlier layers — only multi-stage or same-RUN cleanup shrinks final size!",
        "multiCloud": "Push to AWS ECR (immutable tags + scan on push) or Azure ACR. OpenShift requires arbitrary-UID compatibility (group 0 writable!).",
        "secCostTraps": "Smaller images pull 5x faster during K8s autoscaling and slash egress/registry storage costs.",
        "interviewPitch": "\"I use multi-stage builds to exclude compilers and caches from production images, pin exact digest/version tags, run as numeric non-root UID compatible with Kubernetes runAsNonRoot and OpenShift arbitrary UIDs, and scan every build with Trivy.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_dk02",
      "section": "w09",
      "code": "DK-302",
      "difficulty": "Core",
      "estMinutes": 8,
      "topic": "docker",
      "title": "Docker Compose 3-Tier Stack With Healthchecks & Internal Network",
      "ticketSeverity": "DEV · COMPOSE",
      "scenario": "Your API crashes on startup because Compose started it before Postgres finished booting! Author /tmp/pg-p3/compose.yaml with depends_on condition: service_healthy, isolated backend network, and named DB volume.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Author a 3-tier Docker Compose file at /tmp/pg-p3/compose.yaml with app + postgres services.",
        "Step 3: Include all 4 production guardrails: (a) 'condition: service_healthy' in depends_on, (b) named volume 'pgdata:', (c) localhost-only port bind ('127.0.0.1:8080:8080'), and (d) an isolated backend network with 'internal: true' (no hardcoded DB password!).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/compose.yaml && echo 'READY: Create production-grade compose.yaml'",
      "resetCmd": "rm -f /tmp/pg-p3/compose.yaml && echo 'RESET: Removed compose.yaml'",
      "starterCmd": "# depends_on: db: condition: service_healthy prevents race-condition restarts!",
      "hints": [
        "Goal: /tmp/pg-p3/compose.yaml must contain 'service_healthy', 'pgdata:', '127.0.0.1:', and 'internal: true'.",
        "cat >/tmp/pg-p3/compose.yaml <<'EOF'\nservices:\n  db:\n    image: postgres:16-alpine\n    environment: { POSTGRES_PASSWORD: \"${DB_PASS}\" }\n    volumes: [pgdata:/var/lib/postgresql/data]\n    networks: [backend]\n    healthcheck: { test: [\"CMD-SHELL\",\"pg_isready\"] }\n  app:\n    image: nginx:1.27-alpine\n    ports: [\"127.0.0.1:8080:80\"]\n    depends_on: { db: { condition: service_healthy } }\n    networks: [backend]\nnetworks:\n  backend: { internal: true }\nvolumes:\n  pgdata:\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/compose.yaml <<'EOF'\nservices:\n  api:\n    image: python:3.12-slim\n    ports:\n      - \"127.0.0.1:8080:8080\"\n    depends_on:\n      db:\n        condition: service_healthy\n    networks: [backend]\n    restart: unless-stopped\n  db:\n    image: postgres:16-alpine\n    environment:\n      POSTGRES_USER: app\n      POSTGRES_PASSWORD: ${DB_PASS:?set DB_PASS}\n    volumes:\n      - pgdata:/var/lib/postgresql/data\n    healthcheck:\n      test: [\"CMD-SHELL\", \"pg_isready -U app\"]\n      interval: 5s\n      retries: 5\n    networks: [backend]\nvolumes:\n  pgdata:\nnetworks:\n  backend:\n    internal: true\nEOF\ngrep -q 'service_healthy' /tmp/pg-p3/compose.yaml && echo 'COMPOSE_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/compose.yaml <<'EOF'\nservices:\n  api:\n    image: python:3.12-slim\n    ports:\n      - \"127.0.0.1:8080:8080\"\n    depends_on:\n      db:\n        condition: service_healthy\n    networks: [backend]\n    restart: unless-stopped\n  db:\n    image: postgres:16-alpine\n    environment:\n      POSTGRES_USER: app\n      POSTGRES_PASSWORD: ${DB_PASS:?set DB_PASS}\n    volumes:\n      - pgdata:/var/lib/postgresql/data\n    healthcheck:\n      test: [\"CMD-SHELL\", \"pg_isready -U app\"]\n      interval: 5s\n      retries: 5\n    networks: [backend]\nvolumes:\n  pgdata:\nnetworks:\n  backend:\n    internal: true\nEOF\ngrep -q 'service_healthy' /tmp/pg-p3/compose.yaml && echo 'COMPOSE_OK'",
      "flagBreakdown": [
        [
          "condition: service_healthy",
          "Waits until Postgres passes pg_isready before launching api."
        ],
        [
          "127.0.0.1:8080:8080",
          "Binds port strictly to localhost instead of exposing 0.0.0.0!"
        ],
        [
          "${DB_PASS:?set DB_PASS}",
          "Fails fast if secret env var is unset (never hardcode prod passwords!)."
        ],
        [
          "internal: true",
          "Blocks outbound internet egress from DB network."
        ]
      ],
      "checks": [
        {
          "label": "compose.yaml uses service_healthy & named volume",
          "cmd": "grep -q 'service_healthy' /tmp/pg-p3/compose.yaml && grep -q 'pgdata:' /tmp/pg-p3/compose.yaml",
          "simMatch": [
            "service_healthy",
            "pgdata"
          ]
        },
        {
          "label": "No hardcoded DB password & localhost bind",
          "cmd": "grep -q '127.0.0.1:' /tmp/pg-p3/compose.yaml && grep -q 'internal: true' /tmp/pg-p3/compose.yaml",
          "simMatch": [
            "internal: true"
          ]
        }
      ],
      "concept": {
        "architecture": "localhost:8080 -> [api] --backend(internal)--> [db (pg_isready)] -> [named volume pgdata]",
        "underTheHood": "User-defined bridge networks in Docker include built-in DNS (api resolves 'db' automatically!), whereas the legacy default bridge does NOT.",
        "multiCloud": "Compose is great for local dev parity; in prod move to EKS/AKS/OpenShift with initContainers/readinessProbes + managed RDS/Postgres.",
        "secCostTraps": "Never mount /var/run/docker.sock into untrusted containers — it equals root host escape!",
        "interviewPitch": "\"In Docker Compose I pair depends_on with condition: service_healthy and pg_isready to eliminate startup races, isolate the DB on an internal network, bind dev ports to 127.0.0.1, and fail fast on unset secrets.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_dk03",
      "section": "w09",
      "code": "DK-303",
      "difficulty": "5-YOE Trap",
      "estMinutes": 7,
      "topic": "docker",
      "title": "Container OOMKilled (Exit 137) vs App Crash (Exit 1) Triage",
      "ticketSeverity": "SEV-1 · RUNTIME",
      "scenario": "A worker pod keeps dying with Exit Code 137! Write a clean exit-code cheat-sheet (/tmp/pg-p3/exit-codes.txt) covering 0, 1, 126, 127, 137 (SIGKILL/OOM), 139 (SIGSEGV), and 143 (SIGTERM), plus the exact docker inspect command to confirm OOMKilled.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create /tmp/pg-p3/exit-codes.txt documenting container exit codes 137 (SIGKILL / OOMKilled), 143 (SIGTERM graceful stop), and 127 (command not found).",
        "Step 3: Include the exact Docker/K8s OOM inspection command referencing 'OOMKilled' (e.g., docker inspect --format '{{.State.OOMKilled}}').",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/exit-codes.txt && echo 'READY: Build container exit-code triage guide.'",
      "resetCmd": "rm -f /tmp/pg-p3/exit-codes.txt && echo 'RESET: Removed exit-codes.txt'",
      "starterCmd": "# Signal exit code formula: 128 + signal_number (9=SIGKILL -> 137, 15=SIGTERM -> 143!)",
      "hints": [
        "Goal: /tmp/pg-p3/exit-codes.txt must contain '137', '143', '127', and 'OOMKilled'.",
        "cat >/tmp/pg-p3/exit-codes.txt <<'EOF'\n137: SIGKILL (128+9) — usually OOMKilled! Check: docker inspect --format '{{.State.OOMKilled}}' <ctr>\n143: SIGTERM (128+15) — graceful shutdown\n127: Binary/command not found in PATH\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/exit-codes.txt <<'EOF'\n0   = Clean exit\n1   = App error / unhandled exception\n126 = Permission denied / not executable\n127 = Command not found (bad ENTRYPOINT/PATH)\n137 = 128 + 9  (SIGKILL -> OOMKilled cgroup limit OR kill -9!)\n139 = 128 + 11 (SIGSEGV -> segmentation fault)\n143 = 128 + 15 (SIGTERM -> graceful stop)\nCheck: docker inspect <id> --format '{{.State.OOMKilled}}'\nEOF\ncat /tmp/pg-p3/exit-codes.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/exit-codes.txt <<'EOF'\n0   = Clean exit\n1   = App error / unhandled exception\n126 = Permission denied / not executable\n127 = Command not found (bad ENTRYPOINT/PATH)\n137 = 128 + 9  (SIGKILL -> OOMKilled cgroup limit OR kill -9!)\n139 = 128 + 11 (SIGSEGV -> segmentation fault)\n143 = 128 + 15 (SIGTERM -> graceful stop)\nCheck: docker inspect <id> --format '{{.State.OOMKilled}}'\nEOF\ncat /tmp/pg-p3/exit-codes.txt",
      "flagBreakdown": [
        [
          "128 + signal",
          "Linux convention converting termination signal into shell exit code."
        ],
        [
          "OOMKilled=true",
          "Confirms kernel cgroup memory limit killed the container (raise limit or fix leak!)."
        ]
      ],
      "checks": [
        {
          "label": "Documents 137, 143, 127 & OOMKilled inspect cmd",
          "cmd": "grep -q '137' /tmp/pg-p3/exit-codes.txt && grep -q '143' /tmp/pg-p3/exit-codes.txt && grep -q 'OOMKilled' /tmp/pg-p3/exit-codes.txt",
          "simMatch": [
            "137",
            "OOMKilled"
          ]
        }
      ],
      "concept": {
        "architecture": "Container RSS > cgroup memory.max -> Kernel OOM Killer -> SIGKILL (9) -> Exit 137 (OOMKilled=true!)",
        "underTheHood": "On JVM/Node apps, set memory flags slightly BELOW container limit (e.g., -XX:MaxRAMPercentage=75.0) so heap + metaspace + buffers don't trigger sudden Exit 137!",
        "multiCloud": "Same exit codes across Docker, EKS, AKS, GKE, and OpenShift (kubectl describe pod -> Last State: Terminated / Reason: OOMKilled).",
        "secCostTraps": "Blindly doubling memory limits hides real memory leaks — capture heap profiles first!",
        "interviewPitch": "\"Exit 137 equals 128 plus SIGKILL (9), usually meaning the cgroup OOM killer stopped the container when it exceeded its memory limit. I verify OOMKilled via docker inspect or kubectl describe pod, tune JVM/Node heap ratios to ~75% of the limit, and profile for leaks before blindly raising limits.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k801",
      "section": "w10",
      "code": "K8S-304",
      "difficulty": "Core",
      "estMinutes": 10,
      "topic": "kubernetes",
      "title": "Zero-Downtime Rolling Deployment With Probes & Guaranteed QoS",
      "ticketSeverity": "SEV-2 · K8S",
      "scenario": "Deploys cause brief 502 spikes because traffic routes to unready Pods! Author /tmp/pg-p3/deploy.yaml with RollingUpdate (maxUnavailable: 0, maxSurge: 1), readinessProbe + livenessProbe, and equal requests==limits (Guaranteed QoS!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create a Kubernetes Deployment manifest at /tmp/pg-p3/deploy.yaml with RollingUpdate strategy setting 'maxUnavailable: 0' and 'maxSurge: 1'.",
        "Step 3: Define BOTH 'readinessProbe:' and 'livenessProbe:' plus equal requests & limits (Guaranteed QoS).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/deploy.yaml && echo 'READY: Build Guaranteed-QoS Deployment manifest.'",
      "resetCmd": "rm -f /tmp/pg-p3/deploy.yaml && echo 'RESET: Removed deploy.yaml'",
      "starterCmd": "# Remember: readinessProbe controls Service traffic; livenessProbe controls container RESTART!",
      "hints": [
        "Goal: /tmp/pg-p3/deploy.yaml must contain 'maxUnavailable: 0', 'readinessProbe:', and 'livenessProbe:'.",
        "cat >/tmp/pg-p3/deploy.yaml <<'EOF'\napiVersion: apps/v1\nkind: Deployment\nmetadata: { name: api }\nspec:\n  replicas: 2\n  strategy: { type: RollingUpdate, rollingUpdate: { maxUnavailable: 0, maxSurge: 1 } }\n  # add selector, template with readinessProbe:, livenessProbe:, requests==limits\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/deploy.yaml <<'EOF'\napiVersion: apps/v1\nkind: Deployment\nmetadata:\n  name: checkout-api\nspec:\n  replicas: 3\n  strategy:\n    type: RollingUpdate\n    rollingUpdate:\n      maxUnavailable: 0\n      maxSurge: 1\n  selector:\n    matchLabels: { app: checkout-api }\n  template:\n    metadata:\n      labels: { app: checkout-api }\n    spec:\n      containers:\n        - name: api\n          image: nginx:1.27-alpine\n          ports: [{ containerPort: 8080 }]\n          resources:\n            requests: { cpu: \"250m\", memory: \"256Mi\" }\n            limits:   { cpu: \"250m\", memory: \"256Mi\" }\n          readinessProbe:\n            httpGet: { path: /readyz, port: 8080 }\n            initialDelaySeconds: 3\n            periodSeconds: 5\n          livenessProbe:\n            httpGet: { path: /healthz, port: 8080 }\n            initialDelaySeconds: 10\n            periodSeconds: 10\nEOF\ngrep -q 'maxUnavailable: 0' /tmp/pg-p3/deploy.yaml && grep -q 'readinessProbe:' /tmp/pg-p3/deploy.yaml && echo 'DEPLOY_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/deploy.yaml <<'EOF'\napiVersion: apps/v1\nkind: Deployment\nmetadata:\n  name: checkout-api\nspec:\n  replicas: 3\n  strategy:\n    type: RollingUpdate\n    rollingUpdate:\n      maxUnavailable: 0\n      maxSurge: 1\n  selector:\n    matchLabels: { app: checkout-api }\n  template:\n    metadata:\n      labels: { app: checkout-api }\n    spec:\n      containers:\n        - name: api\n          image: nginx:1.27-alpine\n          ports: [{ containerPort: 8080 }]\n          resources:\n            requests: { cpu: \"250m\", memory: \"256Mi\" }\n            limits:   { cpu: \"250m\", memory: \"256Mi\" }\n          readinessProbe:\n            httpGet: { path: /readyz, port: 8080 }\n            initialDelaySeconds: 3\n            periodSeconds: 5\n          livenessProbe:\n            httpGet: { path: /healthz, port: 8080 }\n            initialDelaySeconds: 10\n            periodSeconds: 10\nEOF\ngrep -q 'maxUnavailable: 0' /tmp/pg-p3/deploy.yaml && grep -q 'readinessProbe:' /tmp/pg-p3/deploy.yaml && echo 'DEPLOY_OK'",
      "flagBreakdown": [
        [
          "readinessProbe vs livenessProbe",
          "Readiness removes Pod from Service Endpoints (NO restart); Liveness restarts container!"
        ],
        [
          "maxUnavailable: 0",
          "Never kills an old Pod until a new Pod passes readinessProbe!"
        ],
        [
          "requests == limits",
          "Grants Guaranteed QoS class (highest survival priority under OOM pressure!)."
        ]
      ],
      "checks": [
        {
          "label": "RollingUpdate uses maxUnavailable: 0",
          "cmd": "grep -q 'maxUnavailable: 0' /tmp/pg-p3/deploy.yaml",
          "simMatch": [
            "maxUnavailable"
          ]
        },
        {
          "label": "Defines both readinessProbe & livenessProbe",
          "cmd": "grep -q 'readinessProbe:' /tmp/pg-p3/deploy.yaml && grep -q 'livenessProbe:' /tmp/pg-p3/deploy.yaml",
          "simMatch": [
            "readinessProbe",
            "livenessProbe"
          ]
        }
      ],
      "concept": {
        "architecture": "Deployment -> ReplicaSet -> Pods (Guaranteed QoS)\nReadiness FAIL -> Removed from Service Endpoints (0 traffic) | Liveness FAIL -> Container Restart!",
        "underTheHood": "NEVER put DB dependency checks inside livenessProbe! If DB blips for 10s, K8s restart-storms every API pod simultaneously (cascading outage!).",
        "multiCloud": "Exact same spec runs on EKS, AKS, GKE, and OpenShift (add startupProbe for slow Spring Boot apps!).",
        "secCostTraps": "CPU limits can cause CFS throttling — many SREs set memory requests==limits and leave CPU limit unset or generous on latency-critical APIs.",
        "interviewPitch": "\"I separate readiness from liveness probes — readiness pulls unhealthy Pods out of Service endpoints, liveness restarts deadlocked processes — and I never check external DBs in liveness probes to avoid cascading restart storms. Equal requests and limits grant Guaranteed QoS.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k802",
      "section": "w10",
      "code": "K8S-305",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "kubernetes",
      "title": "Pick the Right Controller: Deployment vs StatefulSet vs DaemonSet vs Job",
      "ticketSeverity": "ARCH · K8S",
      "scenario": "Someone ran Postgres inside a Deployment with 3 replicas sharing 1 ReadWriteOnce PVC — data corrupted instantly! Document the exact K8s controller decision matrix in /tmp/pg-p3/controllers.txt.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create /tmp/pg-p3/controllers.txt comparing Deployment (stateless), StatefulSet (stable pod IDs + PVC + headless service 'clusterIP: None'), DaemonSet (1 pod per node for log/metric agents), and Job/CronJob (batch).",
        "Step 3: Ensure 'StatefulSet', 'DaemonSet', and 'clusterIP: None' appear explicitly, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/controllers.txt && echo 'READY: Build K8s controller selection matrix.'",
      "resetCmd": "rm -f /tmp/pg-p3/controllers.txt && echo 'RESET: Removed controllers.txt'",
      "starterCmd": "# StatefulSet = stable DNS (db-0.db-svc) + per-pod volumeClaimTemplates!",
      "hints": [
        "Goal: /tmp/pg-p3/controllers.txt must contain 'StatefulSet', 'DaemonSet', and 'clusterIP: None'.",
        "cat >/tmp/pg-p3/controllers.txt <<'EOF'\nDeployment: Stateless web/API\nStatefulSet: Databases (stable network ID via headless service clusterIP: None + PVC)\nDaemonSet: Per-node agents (Fluent Bit, Node Exporter)\nJob/CronJob: Run-to-completion batch tasks\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/controllers.txt <<'EOF'\nDeployment:   Stateless APIs/Web (interchangeable Pods, random hashes)\nStatefulSet:  Databases/Kafka/ZooKeeper (ordered db-0, db-1 + Headless Service clusterIP: None + volumeClaimTemplates)\nDaemonSet:    1 Pod per Node (Fluent Bit, Prometheus node_exporter, CNI)\nJob/CronJob:  Finite batch/backups (runs to completion, restartPolicy: OnFailure/Never)\nEOF\ncat /tmp/pg-p3/controllers.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/controllers.txt <<'EOF'\nDeployment:   Stateless APIs/Web (interchangeable Pods, random hashes)\nStatefulSet:  Databases/Kafka/ZooKeeper (ordered db-0, db-1 + Headless Service clusterIP: None + volumeClaimTemplates)\nDaemonSet:    1 Pod per Node (Fluent Bit, Prometheus node_exporter, CNI)\nJob/CronJob:  Finite batch/backups (runs to completion, restartPolicy: OnFailure/Never)\nEOF\ncat /tmp/pg-p3/controllers.txt",
      "flagBreakdown": [
        [
          "volumeClaimTemplates",
          "Auto-provisions a dedicated PVC for each StatefulSet ordinal pod (db-0, db-1)."
        ],
        [
          "clusterIP: None",
          "Headless Service giving direct DNS A records per Pod instead of a load-balanced VIP."
        ]
      ],
      "checks": [
        {
          "label": "Covers all 4 controllers + clusterIP: None",
          "cmd": "grep -q 'StatefulSet' /tmp/pg-p3/controllers.txt && grep -q 'DaemonSet' /tmp/pg-p3/controllers.txt && grep -q 'clusterIP: None' /tmp/pg-p3/controllers.txt",
          "simMatch": [
            "StatefulSet",
            "clusterIP: None"
          ]
        }
      ],
      "concept": {
        "architecture": "Stateless -> Deployment | Stateful -> StatefulSet (+Headless Svc + PVC template) | Per-Node -> DaemonSet | Batch -> Job/CronJob",
        "underTheHood": "StatefulSet guarantees ordered creation (0->1->2) and reverse termination (2->1->0), and NEVER auto-deletes PVCs on scale-down to protect data!",
        "multiCloud": "In prod cloud, prefer managed RDS/Azure Postgres over self-hosted DB StatefulSets unless regulatory/latency requires it.",
        "secCostTraps": "Orphaned StatefulSet PVCs continue billing EBS/Managed Disk fees after deleting the StatefulSet!",
        "interviewPitch": "\"I use Deployments for stateless apps, StatefulSets with a Headless Service (clusterIP: None) and volumeClaimTemplates for stateful systems needing stable DNS and dedicated PVCs, DaemonSets for node agents, and Jobs/CronJobs for finite tasks.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k803",
      "section": "w10",
      "code": "K8S-306",
      "difficulty": "SRE",
      "estMinutes": 7,
      "topic": "kubernetes",
      "title": "etcd Control-Plane Core & Static Pod Boot Sequence",
      "ticketSeverity": "ARCH · CONTROL",
      "scenario": "Master API server is down during maintenance — trace how kubelet boots static control-plane Pods from /etc/kubernetes/manifests and why etcd MUST run in odd counts (3 or 5 nodes, never 2 or 4!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create /tmp/pg-p3/etcd-quorum.txt documenting etcd Raft quorum formula floor(N/2)+1 and kubeadm static pod manifest path.",
        "Step 3: Include the EXACT lines '3 nodes: quorum=2', '5 nodes: quorum=3', and '/etc/kubernetes/manifests'.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/etcd-quorum.txt && echo 'READY: Verify Raft quorum math for etcd.'",
      "resetCmd": "rm -f /tmp/pg-p3/etcd-quorum.txt && echo 'RESET: Removed etcd-quorum.txt'",
      "starterCmd": "# Quorum = floor(N/2) + 1 -> 3 nodes tolerate 1 failure; 4 nodes ALSO tolerate only 1!",
      "hints": [
        "Goal: /tmp/pg-p3/etcd-quorum.txt must contain exact substrings '3 nodes: quorum=2', '5 nodes: quorum=3', and '/etc/kubernetes/manifests'.",
        "cat >/tmp/pg-p3/etcd-quorum.txt <<'EOF'\n3 nodes: quorum=2 (tolerates 1 failure)\n5 nodes: quorum=3 (tolerates 2 failures)\nStatic pod manifests: /etc/kubernetes/manifests\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/etcd-quorum.txt <<'EOF'\n1 node:  quorum=1, fault_tolerance=0 (no HA!)\n2 nodes: quorum=2, fault_tolerance=0 (worse than 1!)\n3 nodes: quorum=2, fault_tolerance=1 (standard prod)\n4 nodes: quorum=3, fault_tolerance=1 (wasted node!)\n5 nodes: quorum=3, fault_tolerance=2 (large prod)\nStatic Pod path: /etc/kubernetes/manifests/\nEOF\ncat /tmp/pg-p3/etcd-quorum.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/etcd-quorum.txt <<'EOF'\n1 node:  quorum=1, fault_tolerance=0 (no HA!)\n2 nodes: quorum=2, fault_tolerance=0 (worse than 1!)\n3 nodes: quorum=2, fault_tolerance=1 (standard prod)\n4 nodes: quorum=3, fault_tolerance=1 (wasted node!)\n5 nodes: quorum=3, fault_tolerance=2 (large prod)\nStatic Pod path: /etc/kubernetes/manifests/\nEOF\ncat /tmp/pg-p3/etcd-quorum.txt",
      "flagBreakdown": [
        [
          "floor(N/2) + 1",
          "Raft strict-majority quorum preventing split-brain."
        ],
        [
          "/etc/kubernetes/manifests/",
          "Watched directly by kubelet — editing YAML auto-restarts static pods!"
        ]
      ],
      "checks": [
        {
          "label": "Lists quorum for 3 & 5 nodes + static pod path",
          "cmd": "grep -q '3 nodes: quorum=2' /tmp/pg-p3/etcd-quorum.txt && grep -q '5 nodes: quorum=3' /tmp/pg-p3/etcd-quorum.txt && grep -q '/etc/kubernetes/manifests' /tmp/pg-p3/etcd-quorum.txt",
          "simMatch": [
            "quorum=2",
            "manifests"
          ]
        }
      ],
      "concept": {
        "architecture": "kubelet -> /etc/kubernetes/manifests/ -> [kube-apiserver, etcd, kube-scheduler, kube-controller-manager]\nONLY kube-apiserver talks directly to etcd!",
        "underTheHood": "etcd stores ALL cluster state via Raft consensus. Disk fsync p99 latency >10 ms causes leader election storms and API timeouts!",
        "multiCloud": "On EKS/AKS/GKE, AWS/Azure manages etcd. On OpenShift 4 and kubeadm clusters, YOU own etcd backups and NVMe IOPS!",
        "secCostTraps": "Never run 2 etcd nodes — losing either breaks quorum (0 tolerance, double the cost!).",
        "interviewPitch": "\"etcd uses Raft consensus requiring a strict majority (floor(N/2)+1). I run 3 nodes for 1-node fault tolerance or 5 for 2-node tolerance — never even counts like 4 — and back etcd with low-latency NVMe disks keeping fsync under 10 ms.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k804",
      "section": "w10",
      "code": "K8S-307",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "kubernetes",
      "title": "HPA Autoscaling + PodDisruptionBudget (Drain-Safe!)",
      "ticketSeverity": "OPS · SCALE",
      "scenario": "Node upgrades evicted ALL 3 replicas of checkout-api simultaneously! Author /tmp/pg-p3/pdb-hpa.yaml with a PodDisruptionBudget (minAvailable: 2) and HPA (min 3, max 10, 70% CPU).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create /tmp/pg-p3/pdb-hpa.yaml containing BOTH a 'PodDisruptionBudget' (e.g., minAvailable: 1) AND a HorizontalPodAutoscaler using 'apiVersion: autoscaling/v2'.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/pdb-hpa.yaml && echo 'READY: Build drain-safe PDB + HPA manifest.'",
      "resetCmd": "rm -f /tmp/pg-p3/pdb-hpa.yaml && echo 'RESET: Removed pdb-hpa.yaml'",
      "starterCmd": "# Remember: HPA REQUIRES resources.requests.cpu on Pods to calculate % utilization!",
      "hints": [
        "Goal: /tmp/pg-p3/pdb-hpa.yaml must contain 'PodDisruptionBudget' and 'autoscaling/v2'.",
        "cat >/tmp/pg-p3/pdb-hpa.yaml <<'EOF'\napiVersion: policy/v1\nkind: PodDisruptionBudget\nmetadata: { name: api-pdb }\nspec: { minAvailable: 1, selector: { matchLabels: { app: api } } }\n---\napiVersion: autoscaling/v2\nkind: HorizontalPodAutoscaler\nmetadata: { name: api-hpa }\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/pdb-hpa.yaml <<'EOF'\napiVersion: policy/v1\nkind: PodDisruptionBudget\nmetadata: { name: checkout-pdb }\nspec:\n  minAvailable: 2\n  selector:\n    matchLabels: { app: checkout-api }\n---\napiVersion: autoscaling/v2\nkind: HorizontalPodAutoscaler\nmetadata: { name: checkout-hpa }\nspec:\n  scaleTargetRef: { apiVersion: apps/v1, kind: Deployment, name: checkout-api }\n  minReplicas: 3\n  maxReplicas: 10\n  metrics:\n    - type: Resource\n      resource:\n        name: cpu\n        target: { type: Utilization, averageUtilization: 70 }\nEOF\ngrep -q 'PodDisruptionBudget' /tmp/pg-p3/pdb-hpa.yaml && grep -q 'HorizontalPodAutoscaler' /tmp/pg-p3/pdb-hpa.yaml && echo 'PDB_HPA_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/pdb-hpa.yaml <<'EOF'\napiVersion: policy/v1\nkind: PodDisruptionBudget\nmetadata: { name: checkout-pdb }\nspec:\n  minAvailable: 2\n  selector:\n    matchLabels: { app: checkout-api }\n---\napiVersion: autoscaling/v2\nkind: HorizontalPodAutoscaler\nmetadata: { name: checkout-hpa }\nspec:\n  scaleTargetRef: { apiVersion: apps/v1, kind: Deployment, name: checkout-api }\n  minReplicas: 3\n  maxReplicas: 10\n  metrics:\n    - type: Resource\n      resource:\n        name: cpu\n        target: { type: Utilization, averageUtilization: 70 }\nEOF\ngrep -q 'PodDisruptionBudget' /tmp/pg-p3/pdb-hpa.yaml && grep -q 'HorizontalPodAutoscaler' /tmp/pg-p3/pdb-hpa.yaml && echo 'PDB_HPA_OK'",
      "flagBreakdown": [
        [
          "minAvailable: 2",
          "Blocks kubectl drain from evicting a Pod if <2 healthy replicas would remain."
        ],
        [
          "autoscaling/v2",
          "Current stable HPA API supporting CPU, memory, and custom/external metrics."
        ]
      ],
      "checks": [
        {
          "label": "Defines PDB (minAvailable) & HPA (autoscaling/v2)",
          "cmd": "grep -q 'PodDisruptionBudget' /tmp/pg-p3/pdb-hpa.yaml && grep -q 'autoscaling/v2' /tmp/pg-p3/pdb-hpa.yaml",
          "simMatch": [
            "PodDisruptionBudget",
            "HPA"
          ]
        }
      ],
      "concept": {
        "architecture": "Metrics Server -> HPA (desired = ceil(cur * util / target)) -> Scales Deployment\nNode Drain -> Checks PDB -> Guarantees >=2 Pods Stay Live!",
        "underTheHood": "Classic trap: setting PDB minAvailable: 100% (or equal to replicas=1) blocks node drains FOREVER during cluster upgrades!",
        "multiCloud": "Pair HPA with KEDA (event/SQS/Kafka queue scaling) and Karpenter/Cluster Autoscaler for node scaling!",
        "secCostTraps": "Always cap maxReplicas so a runaway load loop or DDoS can't scale your cloud bill to infinity.",
        "interviewPitch": "\"I protect voluntary node upgrades using PodDisruptionBudgets while ensuring minAvailable leaves room to drain, and pair HPA (always setting CPU requests!) with explicit maxReplicas caps.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k805",
      "section": "w11",
      "code": "K8S-308",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "kubernetes",
      "title": "Service selector Mismatch & CoreDNS Troubleshooting",
      "ticketSeverity": "SEV-1 · NET",
      "scenario": "A ClusterIP Service returns Connection Refused even though all 3 Pods are Running! Author the Service manifest (/tmp/pg-p3/svc.yaml) + exact 3-step triage checklist (Endpoints empty -> selector mismatch -> targetPort).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create a Kubernetes Service YAML at /tmp/pg-p3/svc.yaml matching selector 'app: checkout-api'.",
        "Step 3: Map service 'port: 80' to container 'targetPort: 8080', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/svc.yaml && echo 'READY: Build K8s Service YAML matching app: checkout-api'",
      "resetCmd": "rm -f /tmp/pg-p3/svc.yaml && echo 'RESET: Removed svc.yaml'",
      "starterCmd": "# Always check: kubectl get endpoints <svc> (or endpointslices) FIRST!",
      "hints": [
        "Goal: /tmp/pg-p3/svc.yaml must contain 'port: 80' and 'targetPort: 8080' with selector matching app: checkout-api.",
        "cat >/tmp/pg-p3/svc.yaml <<'EOF'\napiVersion: v1\nkind: Service\nmetadata: { name: checkout-svc }\nspec:\n  selector: { app: checkout-api }\n  ports: [{ port: 80, targetPort: 8080 }]\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/svc.yaml <<'EOF'\napiVersion: v1\nkind: Service\nmetadata: { name: checkout-svc }\nspec:\n  type: ClusterIP\n  selector: { app: checkout-api }\n  ports:\n    - name: http\n      port: 80\n      targetPort: 8080\n# Debug: kubectl get endpoints checkout-svc && kubectl get pods --show-labels\nEOF\ngrep -q 'targetPort: 8080' /tmp/pg-p3/svc.yaml && echo 'SVC_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/svc.yaml <<'EOF'\napiVersion: v1\nkind: Service\nmetadata: { name: checkout-svc }\nspec:\n  type: ClusterIP\n  selector: { app: checkout-api }\n  ports:\n    - name: http\n      port: 80\n      targetPort: 8080\n# Debug: kubectl get endpoints checkout-svc && kubectl get pods --show-labels\nEOF\ngrep -q 'targetPort: 8080' /tmp/pg-p3/svc.yaml && echo 'SVC_OK'",
      "flagBreakdown": [
        [
          "ClusterIP / NodePort / LoadBalancer",
          "Internal cluster VIP / static node port 30000-32767 / cloud LB (ALB/NLB/Azure LB)."
        ],
        [
          "port vs targetPort",
          "Service exposes 80 internally; forwards to container's real port 8080."
        ]
      ],
      "checks": [
        {
          "label": "svc.yaml routes port 80 -> targetPort 8080",
          "cmd": "grep -q 'port: 80' /tmp/pg-p3/svc.yaml && grep -q 'targetPort: 8080' /tmp/pg-p3/svc.yaml",
          "simMatch": [
            "targetPort",
            "ClusterIP"
          ]
        }
      ],
      "concept": {
        "architecture": "Client Pod -> CoreDNS (svc.ns.svc.cluster.local) -> ClusterIP (kube-proxy iptables/IPVS) -> Ready Pod IP:8080",
        "underTheHood": "ClusterIP doesn't exist on any NIC — kube-proxy writes iptables/IPVS/eBPF rules DNATing packets straight to healthy Pod IPs!",
        "multiCloud": "In OpenShift, Routes sit atop Services (HAProxy Ingress). On EKS/AKS, prefer Gateway API or AWS LB Controller / AGIC.",
        "secCostTraps": "Use a single Ingress/Gateway sharing 1 ALB/AppGW instead of 20 LoadBalancer Services (saves ~$400+/mo!).",
        "interviewPitch": "\"When a Service fails to reach Running Pods, I immediately check kubectl get endpoints/endpointslices — if empty, it's either a label selector mismatch or failed readinessProbe. Then I verify targetPort matches what ss -tulpn shows inside the container.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k806",
      "section": "w11",
      "code": "K8S-309",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "kubernetes",
      "title": "Least-Privilege RBAC Role + RoleBinding + ServiceAccount",
      "ticketSeverity": "SEV-2 · RBAC",
      "scenario": "A CI deploy bot was given cluster-admin! Replace it with a namespace-scoped Role granting ONLY get/list/watch on Pods & Services inside 'prod-api' plus RoleBinding to a dedicated ServiceAccount.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create /tmp/pg-p3/rbac.yaml defining all 3 resources: 'kind: ServiceAccount', 'kind: Role' (least-privilege verbs like get/list/watch on pods — ZERO '\"*\"' wildcards!), and 'kind: RoleBinding'.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/rbac.yaml && echo 'READY: Build least-privilege K8s RBAC YAML.'",
      "resetCmd": "rm -f /tmp/pg-p3/rbac.yaml && echo 'RESET: Removed rbac.yaml'",
      "starterCmd": "# Verify anytime with: kubectl auth can-i list pods --as=system:serviceaccount:prod-api:pod-reader -n prod-api",
      "hints": [
        "Goal: /tmp/pg-p3/rbac.yaml must contain 'ServiceAccount', 'kind: Role', and 'RoleBinding' with ZERO '\"*\"' wildcards.",
        "cat >/tmp/pg-p3/rbac.yaml <<'EOF'\napiVersion: v1\nkind: ServiceAccount\nmetadata: { name: pod-reader-sa }\n---\napiVersion: rbac.authorization.k8s.io/v1\nkind: Role\nmetadata: { name: pod-reader }\nrules: [{ apiGroups: [\"\"], resources: [\"pods\"], verbs: [\"get\",\"list\",\"watch\"] }]\n---\napiVersion: rbac.authorization.k8s.io/v1\nkind: RoleBinding\nmetadata: { name: read-pods-bind }\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/rbac.yaml <<'EOF'\napiVersion: v1\nkind: ServiceAccount\nmetadata: { name: pod-reader, namespace: prod-api }\n---\napiVersion: rbac.authorization.k8s.io/v1\nkind: Role\nmetadata: { name: pod-viewer, namespace: prod-api }\nrules:\n  - apiGroups: [\"\"]\n    resources: [\"pods\", \"services\"]\n    verbs: [\"get\", \"list\", \"watch\"]\n---\napiVersion: rbac.authorization.k8s.io/v1\nkind: RoleBinding\nmetadata: { name: bind-pod-viewer, namespace: prod-api }\nsubjects:\n  - kind: ServiceAccount\n    name: pod-reader\n    namespace: prod-api\nroleRef:\n  kind: Role\n  name: pod-viewer\n  apiGroup: rbac.authorization.k8s.io\nEOF\ngrep -q 'ServiceAccount' /tmp/pg-p3/rbac.yaml && ! grep -q '\"\\*\"' /tmp/pg-p3/rbac.yaml && echo 'RBAC_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/rbac.yaml <<'EOF'\napiVersion: v1\nkind: ServiceAccount\nmetadata: { name: pod-reader, namespace: prod-api }\n---\napiVersion: rbac.authorization.k8s.io/v1\nkind: Role\nmetadata: { name: pod-viewer, namespace: prod-api }\nrules:\n  - apiGroups: [\"\"]\n    resources: [\"pods\", \"services\"]\n    verbs: [\"get\", \"list\", \"watch\"]\n---\napiVersion: rbac.authorization.k8s.io/v1\nkind: RoleBinding\nmetadata: { name: bind-pod-viewer, namespace: prod-api }\nsubjects:\n  - kind: ServiceAccount\n    name: pod-reader\n    namespace: prod-api\nroleRef:\n  kind: Role\n  name: pod-viewer\n  apiGroup: rbac.authorization.k8s.io\nEOF\ngrep -q 'ServiceAccount' /tmp/pg-p3/rbac.yaml && ! grep -q '\"\\*\"' /tmp/pg-p3/rbac.yaml && echo 'RBAC_OK'",
      "flagBreakdown": [
        [
          "apiGroups: [\"\"]",
          "Core API group (pods, services, configmaps, secrets, nodes)."
        ],
        [
          "kubectl auth can-i",
          "Instant test simulating any ServiceAccount's exact permissions."
        ]
      ],
      "checks": [
        {
          "label": "Defines ServiceAccount, Role & RoleBinding (no '*')",
          "cmd": "grep -q 'ServiceAccount' /tmp/pg-p3/rbac.yaml && grep -q 'kind: Role' /tmp/pg-p3/rbac.yaml && grep -q 'RoleBinding' /tmp/pg-p3/rbac.yaml && ! grep -q '\"\\*\"' /tmp/pg-p3/rbac.yaml",
          "simMatch": [
            "RoleBinding",
            "ServiceAccount"
          ]
        }
      ],
      "concept": {
        "architecture": "Subject (User/Group/ServiceAccount) <--RoleBinding--> Role (apiGroups + resources + verbs)",
        "underTheHood": "Kubernetes RBAC is strictly additive (allow-only, default-deny). Always set automountServiceAccountToken: false on Pods that don't call the K8s API!",
        "multiCloud": "Map IAM/Entra groups to ClusterRoleBindings via AWS EKS Access Entries or Azure Entra AKS RBAC.",
        "secCostTraps": "Granting 'pods/exec' or 'secrets' read equals near-admin privilege inside a namespace!",
        "interviewPitch": "\"I enforce least privilege using namespace-scoped Roles bound to dedicated ServiceAccounts, disable automountServiceAccountToken when apps don't need API access, and verify exact access with kubectl auth can-i --as=...\""
      },
      "simWidget": "none"
    },
    {
      "id": "p3_k810",
      "section": "w11",
      "code": "K8S-310",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "kubernetes",
      "title": "PersistentVolumeClaim + Cleanup Sweep (Phase 3 Ready!)",
      "ticketSeverity": "OPS · STORAGE",
      "scenario": "Author a clean ReadWriteOnce PersistentVolumeClaim (/tmp/pg-p3/pvc.yaml) requesting 10Gi with WaitForFirstConsumer note, then verify & remember reclaim policy traps (Retain vs Delete!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p3).",
        "Step 2: Create a PersistentVolumeClaim manifest at /tmp/pg-p3/pvc.yaml with accessMode 'ReadWriteOnce' and storage request '10Gi'.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p3 && rm -f /tmp/pg-p3/pvc.yaml && echo 'READY: Build PVC YAML.'",
      "resetCmd": "rm -rf /tmp/pg-p3 && echo 'RESET: Cleaned /tmp/pg-p3'",
      "starterCmd": "# Remember: volumeBindingMode: WaitForFirstConsumer prevents cross-AZ mount deadlocks!",
      "hints": [
        "Goal: /tmp/pg-p3/pvc.yaml must contain 'ReadWriteOnce' and '10Gi'.",
        "cat >/tmp/pg-p3/pvc.yaml <<'EOF'\napiVersion: v1\nkind: PersistentVolumeClaim\nmetadata: { name: app-data-pvc }\nspec:\n  accessModes: [ReadWriteOnce]\n  resources: { requests: { storage: 10Gi } }\nEOF",
        "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/pvc.yaml <<'EOF'\napiVersion: v1\nkind: PersistentVolumeClaim\nmetadata: { name: app-data-pvc }\nspec:\n  accessModes: [\"ReadWriteOnce\"]\n  storageClassName: gp3\n  resources:\n    requests: { storage: 10Gi }\nEOF\ngrep -q 'ReadWriteOnce' /tmp/pg-p3/pvc.yaml && echo 'PVC_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p3\ncat >/tmp/pg-p3/pvc.yaml <<'EOF'\napiVersion: v1\nkind: PersistentVolumeClaim\nmetadata: { name: app-data-pvc }\nspec:\n  accessModes: [\"ReadWriteOnce\"]\n  storageClassName: gp3\n  resources:\n    requests: { storage: 10Gi }\nEOF\ngrep -q 'ReadWriteOnce' /tmp/pg-p3/pvc.yaml && echo 'PVC_OK'",
      "flagBreakdown": [
        [
          "RWO / ROX / RWX",
          "ReadWriteOnce (1 node), ReadOnlyMany, ReadWriteMany (EFS / Azure Files / NFS!)."
        ],
        [
          "Retain vs Delete",
          "Retain saves disk after PVC delete (safe DBs!); Delete wipes underlying EBS/disk!"
        ]
      ],
      "checks": [
        {
          "label": "pvc.yaml defines ReadWriteOnce & 10Gi",
          "cmd": "grep -q 'ReadWriteOnce' /tmp/pg-p3/pvc.yaml && grep -q '10Gi' /tmp/pg-p3/pvc.yaml",
          "simMatch": [
            "ReadWriteOnce",
            "10Gi"
          ]
        }
      ],
      "concept": {
        "architecture": "Pod -> PVC (claim) -> StorageClass (gp3 / managed-csi) -> CSI Driver -> PV -> Cloud Disk",
        "underTheHood": "WaitForFirstConsumer delays creating the EBS/Managed Disk until kube-scheduler picks the node's AZ — eliminating Multi-Attach/Zone-mismatch Pending pods!",
        "multiCloud": "AWS: gp3 CSI (RWO) / EFS (RWX). Azure: managed-csi (RWO) / Azure Files (RWX). OpenShift: ODF Ceph RBD (RWO) / CephFS (RWX).",
        "secCostTraps": "PVCs stuck in 'Terminating' are waiting on finalizer while a Pod still mounts them!",
        "interviewPitch": "\"I use WaitForFirstConsumer on StorageClasses so cloud disks provision in the Pod's AZ, set Retain reclaim policy on database volumes, and use EFS/Azure Files/CephFS when multiple Pods need ReadWriteMany.\""
      },
      "simWidget": "none"
    }
  ]
};
