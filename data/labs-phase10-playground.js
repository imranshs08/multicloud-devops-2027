window.PHASE10_PLAYGROUND = {
  "version": "1.0",
  "phase": "P10",
  "title": "Phase 10 Enterprise SRE Playground — Python, Flask & 3-Pillar Observability (W34–W38)",
  "subtitle": "6 production SRE automation & observability labs: Python CLI + retry, Boto3 paginator orphan cleaner, Flask /healthz API, PromQL SLO burn-rate, Loki LogQL & OpenTelemetry tracing.",
  "sections": [
    [
      "w34",
      "W34-35 Python & Flask (3)"
    ],
    [
      "w36",
      "W36-38 Prom/Loki/OTel (3)"
    ]
  ],
  "challenges": [
    {
      "id": "p10_py01",
      "section": "w34",
      "code": "PY-1001",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "python",
      "title": "Production Python CLI With argparse, Logging & Safe Subprocess",
      "ticketSeverity": "DEV · AUTOMATION",
      "scenario": "A brittle script parsed stdout with `os.system` and swallowed errors! Write /tmp/pg-p10/check_svc.py using `argparse`, structured `logging`, and `subprocess.run(..., shell=False, check=True)`.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p10).",
        "Step 2: Write a Python CLI at /tmp/pg-p10/check_svc.py using argparse, logging, and subprocess.run([...], capture_output=True, text=True, check=True, timeout=5) with a safe default command (e.g. --cmd default='uname').",
        "Step 3: Ensure running 'python3 /tmp/pg-p10/check_svc.py' with NO arguments prints a line containing 'Result=' AND that 'shell=True' NEVER appears anywhere in the file!",
        "Step 4: Test with 'python3 /tmp/pg-p10/check_svc.py' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p10 && rm -f /tmp/pg-p10/check_svc.py && echo 'READY: Build safe Python SRE CLI tool.'",
      "resetCmd": "rm -f /tmp/pg-p10/check_svc.py",
      "starterCmd": "# Always avoid shell=True on untrusted inputs (command injection risk!)",
      "hints": [
        "Goal: 'python3 /tmp/pg-p10/check_svc.py' (run with default args) must output 'Result=' to stdout/stderr, and the file must NOT contain 'shell=True'.",
        "cat >/tmp/pg-p10/check_svc.py <<'PY'\nimport argparse, logging, subprocess\nlogging.basicConfig(level=logging.INFO)\np = argparse.ArgumentParser(); p.add_argument(\"--cmd\", default=\"uname\")\nr = subprocess.run([p.parse_args().cmd, \"-s\"], capture_output=True, text=True, check=True, timeout=5)\nlogging.info(\"Result=%s\", r.stdout.strip())\nPY\npython3 /tmp/pg-p10/check_svc.py",
        "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/check_svc.py <<'PY'\nimport argparse, logging, subprocess\nlogging.basicConfig(level=logging.INFO, format=\"%(levelname)s %(message)s\")\np = argparse.ArgumentParser()\np.add_argument(\"--cmd\", default=\"uname\")\nargs = p.parse_args()\nr = subprocess.run([args.cmd, \"-s\"], capture_output=True, text=True, check=True, timeout=5)\nlogging.info(\"Result=%s\", r.stdout.strip())\nPY\npython3 /tmp/pg-p10/check_svc.py --cmd uname"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/check_svc.py <<'PY'\nimport argparse, logging, subprocess\nlogging.basicConfig(level=logging.INFO, format=\"%(levelname)s %(message)s\")\np = argparse.ArgumentParser()\np.add_argument(\"--cmd\", default=\"uname\")\nargs = p.parse_args()\nr = subprocess.run([args.cmd, \"-s\"], capture_output=True, text=True, check=True, timeout=5)\nlogging.info(\"Result=%s\", r.stdout.strip())\nPY\npython3 /tmp/pg-p10/check_svc.py --cmd uname",
      "flagBreakdown": [
        [
          "shell=False (list args)",
          "Completely prevents shell command injection!"
        ],
        [
          "timeout=5",
          "Stops hung child commands from blocking cron/Lambda forever."
        ]
      ],
      "checks": [
        {
          "label": "Runs cleanly & avoids os.system/shell=True",
          "cmd": "python3 /tmp/pg-p10/check_svc.py 2>&1 | grep -q 'Result=' && ! grep -q 'shell=True' /tmp/pg-p10/check_svc.py",
          "simMatch": [
            "subprocess.run",
            "Result="
          ]
        }
      ],
      "concept": {
        "architecture": "argparse (CLI flags) -> logging (structured) -> subprocess.run([...], timeout=5, check=True) -> clean exit code",
        "underTheHood": "Always pass explicit timeouts to both subprocess.run() and requests.get() — Python defaults to INFINITE hang!",
        "multiCloud": "Same pattern scales into AWS Lambda handlers, Azure Functions, and CLI platform tools.",
        "secCostTraps": "Never concatenate user input into shell commands or SQL queries.",
        "interviewPitch": "\"In Python SRE tooling I use argparse, structured logging, explicit timeouts, and subprocess.run with list arguments (shell=False) to prevent command injection and infinite hangs.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p10_py02",
      "section": "w34",
      "code": "PY-1002",
      "difficulty": "5-YOE Trap",
      "estMinutes": 7,
      "topic": "python",
      "title": "Boto3 Paginator Orphan-EBS Cleaner (Dry-Run Default!)",
      "ticketSeverity": "FINOPS · BOTO3",
      "scenario": "Naive `ec2.describe_volumes()` stops at page 1 (missing 90% of orphans!) and accidentally deletes live disks! Write /tmp/pg-p10/orphan_cleaner.py demonstrating `get_paginator`, `Filters=[available]`, and `--dry-run` default.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p10).",
        "Step 2: Create /tmp/pg-p10/orphan_cleaner.py defining a Boto3 EBS orphan-volume cleaner function with 'dry_run=True' as the safe default parameter.",
        "Step 3: Inside the function, use 'client.get_paginator(\"describe_volumes\")' filtering for status='available' and skipping volumes tagged keep=true.",
        "Step 4: Test syntax with 'python3 /tmp/pg-p10/orphan_cleaner.py' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p10 && rm -f /tmp/pg-p10/orphan_cleaner.py && echo 'READY: Build paginated dry-run Boto3 cleaner.'",
      "resetCmd": "rm -f /tmp/pg-p10/orphan_cleaner.py",
      "starterCmd": "# Remember: AWS list APIs paginate! Always use get_paginator() + dry_run=True default!",
      "hints": [
        "Goal: /tmp/pg-p10/orphan_cleaner.py must contain both 'get_paginator' and 'dry_run=True'.",
        "cat >/tmp/pg-p10/orphan_cleaner.py <<'PY'\ndef find_orphans(client, dry_run=True):\n    paginator = client.get_paginator(\"describe_volumes\")\n    for page in paginator.paginate(Filters=[{\"Name\": \"status\", \"Values\": [\"available\"]}]):\n        pass\nprint(\"PAGINATOR_DRYRUN_READY\")\nPY\npython3 /tmp/pg-p10/orphan_cleaner.py",
        "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/orphan_cleaner.py <<'PY'\ndef find_orphans(client, dry_run=True):\n    paginator = client.get_paginator(\"describe_volumes\")\n    hits = []\n    for page in paginator.paginate(Filters=[{\"Name\": \"status\", \"Values\": [\"available\"]}]):\n        for v in page.get(\"Volumes\", []):\n            tags = {t[\"Key\"]: t[\"Value\"] for t in v.get(\"Tags\", [])}\n            if tags.get(\"keep\") == \"true\":\n                continue\n            hits.append(v[\"VolumeId\"])\n            if not dry_run:\n                client.delete_volume(VolumeId=v[\"VolumeId\"])\n    return hits\nprint(\"PAGINATOR_DRYRUN_READY\")\nPY\npython3 /tmp/pg-p10/orphan_cleaner.py"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/orphan_cleaner.py <<'PY'\ndef find_orphans(client, dry_run=True):\n    paginator = client.get_paginator(\"describe_volumes\")\n    hits = []\n    for page in paginator.paginate(Filters=[{\"Name\": \"status\", \"Values\": [\"available\"]}]):\n        for v in page.get(\"Volumes\", []):\n            tags = {t[\"Key\"]: t[\"Value\"] for t in v.get(\"Tags\", [])}\n            if tags.get(\"keep\") == \"true\":\n                continue\n            hits.append(v[\"VolumeId\"])\n            if not dry_run:\n                client.delete_volume(VolumeId=v[\"VolumeId\"])\n    return hits\nprint(\"PAGINATOR_DRYRUN_READY\")\nPY\npython3 /tmp/pg-p10/orphan_cleaner.py",
      "flagBreakdown": [
        [
          "get_paginator",
          "Fetches ALL pages automatically (prevents missing NextToken!)."
        ],
        [
          "dry_run=True default",
          "Mandatory guardrail for any destructive cloud automation!"
        ]
      ],
      "checks": [
        {
          "label": "Uses get_paginator & dry_run=True default",
          "cmd": "grep -q 'get_paginator' /tmp/pg-p10/orphan_cleaner.py && grep -q 'dry_run=True' /tmp/pg-p10/orphan_cleaner.py",
          "simMatch": [
            "get_paginator",
            "dry_run=True"
          ]
        }
      ],
      "concept": {
        "architecture": "EventBridge Cron -> Lambda (dry_run=True report first!) -> Slack Digest -> Approved Delete w/ tag opt-out!",
        "underTheHood": "Also wrap mutating AWS calls with botocore Config(retries={'mode': 'adaptive'}) for graceful throttling backoff!",
        "multiCloud": "Azure SDK equivalent returns ItemPaged iterators automatically.",
        "secCostTraps": "Always add a `keep=true` opt-out tag so critical DR disks are never swept!",
        "interviewPitch": "\"When automating cloud cleanup in Boto3 I always use get_paginator so nothing is truncated past page 1, default to dry_run=True, respect keep=true opt-out tags, and configure adaptive retries against API throttling.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p10_fl01",
      "section": "w34",
      "code": "API-1003",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "flask",
      "title": "Cloud-Native Flask API With /healthz, /readyz & Gunicorn",
      "ticketSeverity": "DEV · API",
      "scenario": "A developer ran `app.run(debug=True)` in Production (security RCE risk + single-threaded)! Write /tmp/pg-p10/app.py separating `/healthz` and `/readyz` cleanly for K8s probes (served with Gunicorn in prod).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p10).",
        "Step 2: Write a production-ready Flask app at /tmp/pg-p10/app.py defining BOTH '/healthz' (liveness) and '/readyz' (readiness) routes returning HTTP 200 JSON.",
        "Step 3: Make sure 'debug=True' NEVER appears anywhere in /tmp/pg-p10/app.py (use a Gunicorn comment for prod launch).",
        "Step 4: Verify valid Python syntax with 'python3 -m py_compile /tmp/pg-p10/app.py' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p10 && rm -f /tmp/pg-p10/app.py && echo 'READY: Build K8s-ready Flask API.'",
      "resetCmd": "rm -f /tmp/pg-p10/app.py",
      "starterCmd": "# Remember: NEVER run Flask dev server or debug=True in production — use gunicorn!",
      "hints": [
        "Goal: /tmp/pg-p10/app.py must compile via 'python3 -m py_compile', contain '/healthz' and '/readyz', and must NOT contain 'debug=True'.",
        "cat >/tmp/pg-p10/app.py <<'PY'\nfrom flask import Flask, jsonify\napp = Flask(__name__)\n@app.route(\"/healthz\")\ndef healthz(): return jsonify(status=\"alive\"), 200\n@app.route(\"/readyz\")\ndef readyz(): return jsonify(status=\"ready\"), 200\nPY\npython3 -m py_compile /tmp/pg-p10/app.py",
        "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/app.py <<'PY'\nfrom flask import Flask, jsonify\napp = Flask(__name__)\n@app.route(\"/healthz\")\ndef healthz(): return jsonify(status=\"alive\"), 200\n@app.route(\"/readyz\")\ndef readyz(): return jsonify(status=\"ready\"), 200\n# Prod CMD: gunicorn -w 2 -b 0.0.0.0:8080 app:app\nPY\npython3 -m py_compile /tmp/pg-p10/app.py && echo 'FLASK_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/app.py <<'PY'\nfrom flask import Flask, jsonify\napp = Flask(__name__)\n@app.route(\"/healthz\")\ndef healthz(): return jsonify(status=\"alive\"), 200\n@app.route(\"/readyz\")\ndef readyz(): return jsonify(status=\"ready\"), 200\n# Prod CMD: gunicorn -w 2 -b 0.0.0.0:8080 app:app\nPY\npython3 -m py_compile /tmp/pg-p10/app.py && echo 'FLASK_OK'",
      "flagBreakdown": [
        [
          "gunicorn -w 2 -b 0.0.0.0:8080",
          "Production WSGI server (workers = 2*cores+1 or tuned to pod CPU limits)."
        ],
        [
          "debug=True forbidden",
          "Exposes interactive Werkzeug debugger (instant Remote Code Execution!)."
        ]
      ],
      "checks": [
        {
          "label": "Valid Python defining /healthz & /readyz without debug=True",
          "cmd": "python3 -m py_compile /tmp/pg-p10/app.py && grep -q '/healthz' /tmp/pg-p10/app.py && grep -q '/readyz' /tmp/pg-p10/app.py && ! grep -q 'debug=True' /tmp/pg-p10/app.py",
          "simMatch": [
            "/healthz",
            "gunicorn"
          ]
        }
      ],
      "concept": {
        "architecture": "Client -> Gunicorn (multi-worker WSGI) -> Flask (/healthz liveness, /readyz readiness, /metrics Prometheus)",
        "underTheHood": "Check `prometheus_client` middleware to export RED metrics (Rate, Errors, Duration) straight from Flask!",
        "multiCloud": "Runs cleanly inside distroless/slim containers on EKS, AKS, App Service, and OpenShift.",
        "secCostTraps": "Never ship Flask `debug=True` anywhere reachable over a network.",
        "interviewPitch": "\"In production I serve Flask behind Gunicorn (never the dev server or debug=True), split /healthz (lightweight liveness) from /readyz (readiness), and export Prometheus RED metrics.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p10_pr01",
      "section": "w36",
      "code": "OBS-1004",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "prometheus",
      "title": "PromQL p99 Latency & SLO Error-Budget Burn-Rate Alert",
      "ticketSeverity": "SEV-2 · OBS",
      "scenario": "Alerting on average latency hid a 4-second p99 checkout stall! Write /tmp/pg-p10/slo.promql with p99 `histogram_quantile`, 5xx error ratio, and the cardinality trap rule.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p10).",
        "Step 2: Create /tmp/pg-p10/slo.promql containing TWO PromQL expressions.",
        "Step 3: Include (1) p99 latency using 'histogram_quantile(0.99, sum(rate(http_request_duration_seconds_bucket[5m])) by (le))' AND (2) 5xx error ratio using 'rate(http_requests_total{...}[5m])'.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p10 && rm -f /tmp/pg-p10/slo.promql && echo 'READY: Author PromQL p99 & error-rate queries.'",
      "resetCmd": "rm -f /tmp/pg-p10/slo.promql",
      "starterCmd": "# Remember: ALWAYS call rate() BEFORE sum() by (le) on histograms!",
      "hints": [
        "Goal: /tmp/pg-p10/slo.promql must contain 'histogram_quantile(0.99' and 'rate(http_requests_total'.",
        "cat >/tmp/pg-p10/slo.promql <<'EOF'\nhistogram_quantile(0.99, sum(rate(http_request_duration_seconds_bucket{service=\"checkout\"}[5m])) by (le))\nsum(rate(http_requests_total{status=~\"5..\"}[5m])) / sum(rate(http_requests_total[5m]))\nEOF",
        "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/slo.promql <<'EOF'\n# 1. p99 checkout latency over 5m\nhistogram_quantile(0.99, sum(rate(http_request_duration_seconds_bucket{service=\"checkout\"}[5m])) by (le))\n\n# 2. 5xx Error ratio (SLO 99.9% => 0.001 error budget!)\nsum(rate(http_requests_total{status=~\"5..\"}[5m])) / sum(rate(http_requests_total[5m]))\nEOF\ngrep -q 'histogram_quantile(0.99' /tmp/pg-p10/slo.promql && echo 'PROMQL_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/slo.promql <<'EOF'\n# 1. p99 checkout latency over 5m\nhistogram_quantile(0.99, sum(rate(http_request_duration_seconds_bucket{service=\"checkout\"}[5m])) by (le))\n\n# 2. 5xx Error ratio (SLO 99.9% => 0.001 error budget!)\nsum(rate(http_requests_total{status=~\"5..\"}[5m])) / sum(rate(http_requests_total[5m]))\nEOF\ngrep -q 'histogram_quantile(0.99' /tmp/pg-p10/slo.promql && echo 'PROMQL_OK'",
      "flagBreakdown": [
        [
          "sum(rate(...)) by (le)",
          "Preserves bucket boundary 'le' label required by histogram_quantile!"
        ],
        [
          "Multi-window Burn Rate",
          "Page on fast 14.4x burn (1h+5m) — cuts noisy false pages dramatically!"
        ]
      ],
      "checks": [
        {
          "label": "Contains histogram_quantile(0.99) & 5xx rate ratio",
          "cmd": "grep -q 'histogram_quantile(0.99' /tmp/pg-p10/slo.promql && grep -q 'rate(http_requests_total' /tmp/pg-p10/slo.promql",
          "simMatch": [
            "histogram_quantile",
            "rate("
          ]
        }
      ],
      "concept": {
        "architecture": "App /metrics -> Prometheus Scrape -> PromQL (p99 + Error Ratio) -> Alertmanager (Group/Silence/Dedup) -> PagerDuty/Slack",
        "underTheHood": "Why high cardinality kills Prometheus: every unique label combination creates a brand-new time series in RAM!",
        "multiCloud": "Same PromQL runs on Prometheus, Thanos/Mimir, AWS AMP, Azure Managed Prom, and OpenShift Monitoring!",
        "secCostTraps": "Keep labels bounded (method, route_template, status_class) — NEVER raw URLs or user_ids!",
        "interviewPitch": "\"I alert on symptoms using SLO error-budget burn rates and p99 latency via histogram_quantile(0.99, sum(rate(...)) by (le)) — never averages. And I guard cardinality strictly by keeping unbounded fields like user_id out of Prometheus labels.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p10_lk01",
      "section": "w36",
      "code": "OBS-1005",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "loki",
      "title": "Loki LogQL Structured Filtering & Live Rate Query",
      "ticketSeverity": "OPS · LOGS",
      "scenario": "Elasticsearch eats 10× more RAM than your app just indexing full log text! Write /tmp/pg-p10/errors.logql parsing JSON logs in Grafana Loki and computing 5xx errors/sec by endpoint.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p10).",
        "Step 2: Create /tmp/pg-p10/errors.logql containing a Loki LogQL query computing 5xx error rate by endpoint.",
        "Step 3: Include ALL three required LogQL pieces: a stream selector starting with '{app=', the JSON parser '| json', and a status filter containing '500' (e.g. '| status >= 500').",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p10 && rm -f /tmp/pg-p10/errors.logql && echo 'READY: Author Loki LogQL query.'",
      "resetCmd": "rm -f /tmp/pg-p10/errors.logql",
      "starterCmd": "# Remember: Loki indexes ONLY stream labels (app, env, namespace) — NOT full log body!",
      "hints": [
        "Goal: /tmp/pg-p10/errors.logql must contain '{app=', '| json', and '500'.",
        "cat >/tmp/pg-p10/errors.logql <<'EOF'\nsum by (path) (rate({app=\"checkout\", env=\"prod\"} |= \"error\" | json | status >= 500 [5m]))\nEOF",
        "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/errors.logql <<'EOF'\nsum by (path) (rate({app=\"checkout\", env=\"prod\"} |= \"error\" | json | status >= 500 [5m]))\nEOF\ngrep -q '| json' /tmp/pg-p10/errors.logql && grep -q 'status >= 500' /tmp/pg-p10/errors.logql && echo 'LOGQL_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/errors.logql <<'EOF'\nsum by (path) (rate({app=\"checkout\", env=\"prod\"} |= \"error\" | json | status >= 500 [5m]))\nEOF\ngrep -q '| json' /tmp/pg-p10/errors.logql && grep -q 'status >= 500' /tmp/pg-p10/errors.logql && echo 'LOGQL_OK'",
      "flagBreakdown": [
        [
          "|= \"error\"",
          "Fast line filter reducing JSON parsing work before | json."
        ],
        [
          "| json",
          "Extracts structured fields at query time cheaply."
        ]
      ],
      "checks": [
        {
          "label": "LogQL uses label selector, | json & status >= 500",
          "cmd": "grep -q '{app=' /tmp/pg-p10/errors.logql && grep -q '| json' /tmp/pg-p10/errors.logql && grep -q '500' /tmp/pg-p10/errors.logql",
          "simMatch": [
            "| json",
            "500"
          ]
        }
      ],
      "concept": {
        "architecture": "Pod stdout -> Fluent Bit / Alloy -> Loki (cheap S3/Blob chunks + tiny label index) -> Grafana LogQL!",
        "underTheHood": "Loki's 'index only labels' architecture slashes storage & RAM costs heavily vs full-text ELK!",
        "multiCloud": "Store Loki chunks in cheap AWS S3 / Azure Blob with lifecycle expiry!",
        "secCostTraps": "Use trace_id inside JSON logs to jump 1-click from Grafana Loki log line straight into Jaeger/Tempo trace!",
        "interviewPitch": "\"Loki keeps log costs low by indexing only bounded stream labels while compressing log chunks in S3/Blob. In LogQL I narrow by labels and fast line filters before | json parsing, and embed trace_id for instant metric-to-log-to-trace correlation.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p10_ot01",
      "section": "w36",
      "code": "OBS-1006",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "opentelemetry",
      "title": "OpenTelemetry Collector 3-Pillar Pipeline + Cleanup",
      "ticketSeverity": "ARCH · TRACING",
      "scenario": "Correlate Metrics + Logs + Traces vendor-neutrally using the OTel Collector (receivers -> processors -> exporters) and clean /tmp/pg-p10.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p10).",
        "Step 2: Write /tmp/pg-p10/otel-note.txt mapping the OpenTelemetry Collector pipeline: Receivers (otlp 4317/4318), Processors (memory_limiter -> batch -> tail_sampling), Exporters (prometheus/loki/tempo), and W3C traceparent header, then print it with 'cat'.",
        "Step 3: IMPORTANT CLEANUP STEP — after reviewing your note, remove the Phase 10 scratch directory completely with 'rm -rf /tmp/pg-p10' (the auto-grader verifies /tmp/pg-p10 is cleaned!).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p10 && rm -f /tmp/pg-p10/otel-note.txt && echo 'READY: Map 3-pillar OTel pipeline.'",
      "resetCmd": "rm -rf /tmp/pg-p10 && echo 'RESET: Cleaned /tmp/pg-p10'",
      "starterCmd": "# Remember: W3C traceparent header propagates trace_id across microservices!",
      "hints": [
        "Goal: Draft & review /tmp/pg-p10/otel-note.txt, then delete /tmp/pg-p10 with 'rm -rf /tmp/pg-p10' so the final Phase 10 cleanup check ('test ! -e /tmp/pg-p10') passes.",
        "cat >/tmp/pg-p10/otel-note.txt <<'EOF'\nReceivers: otlp (4317/4318) | Processors: memory_limiter -> batch -> tail_sampling | Exporters: prom/loki/tempo\nEOF\ncat /tmp/pg-p10/otel-note.txt && rm -rf /tmp/pg-p10",
        "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/otel-note.txt <<'EOF'\nReceivers:  otlp (gRPC 4317 / HTTP 4318)\nProcessors: memory_limiter -> batch -> tail_sampling (keep 100% errors/slow + 5% normal!)\nExporters:  prometheus (metrics) | loki (logs) | jaeger/tempo (traces)\nHeader:     W3C traceparent\nEOF\ncat /tmp/pg-p10/otel-note.txt && rm -rf /tmp/pg-p10 && echo 'P10_CLEAN_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p10\ncat >/tmp/pg-p10/otel-note.txt <<'EOF'\nReceivers:  otlp (gRPC 4317 / HTTP 4318)\nProcessors: memory_limiter -> batch -> tail_sampling (keep 100% errors/slow + 5% normal!)\nExporters:  prometheus (metrics) | loki (logs) | jaeger/tempo (traces)\nHeader:     W3C traceparent\nEOF\ncat /tmp/pg-p10/otel-note.txt && rm -rf /tmp/pg-p10 && echo 'P10_CLEAN_OK'",
      "flagBreakdown": [
        [
          "4317 / 4318",
          "Standard OTLP gRPC & HTTP ingestion ports."
        ],
        [
          "tail_sampling",
          "Keeps 100% of errors & slow traces while sampling 5% of healthy traffic — slashes trace bill 90%!"
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p10 cleaned cleanly",
          "cmd": "test ! -e /tmp/pg-p10",
          "simMatch": [
            "rm -rf",
            "otlp"
          ]
        }
      ],
      "concept": {
        "architecture": "App (OTel SDK + traceparent) -> OTel Collector [memory_limiter -> batch -> tail_sampling] -> Prom / Loki / Tempo!",
        "underTheHood": "Vendor-neutral OTel lets you swap Datadog -> Grafana/Tempo/Jaeger without changing 1 line of application code!",
        "multiCloud": "Supported natively on AWS X-Ray/ADOT, Azure App Insights, and Red Hat OpenShift Distributed Tracing!",
        "secCostTraps": "Always sample aggressively on high-RPS endpoints — keep 100% errors + slow p99 spans!",
        "interviewPitch": "\"I instrument services with vendor-neutral OpenTelemetry propagating W3C traceparent headers into an OTel Collector with memory_limiter, batching, and tail sampling — keeping 100% of errors and slow traces while avoiding huge trace storage bills.\""
      },
      "simWidget": "none"
    }
  ]
};
