window.PHASE7_PLAYGROUND = {
  "version": "1.0",
  "phase": "P7",
  "title": "Phase 7 Enterprise SRE Playground — Nginx, GitLab CI & Maven (W23–W24)",
  "subtitle": "5 production reverse-proxy & CI build labs: Nginx HTTP 504/rate-limit/TLS proxy, GitLab CI multi-stage cache pipeline & Maven reproducible builds.",
  "sections": [
    [
      "w23",
      "W23 Nginx (3)"
    ],
    [
      "w24",
      "W24 GitLab CI & Maven (2)"
    ]
  ],
  "challenges": [
    {
      "id": "p7_ng01",
      "section": "w23",
      "code": "NGX-701",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "nginx",
      "title": "Stop HTTP 504 & DDoS Floods! Hardened Nginx Reverse Proxy",
      "ticketSeverity": "SEV-1 · EDGE",
      "scenario": "API clients are hitting HTTP 504 Gateway Timeout on slow reports AND bots are hammering /login! Author /tmp/pg-p7/nginx-prod.conf with upstream keepalive, proxy_read_timeout 60s, limit_req_zone rate limiting, X-Forwarded-* headers, and server_tokens off.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p7).",
        "Step 2: Create a hardened Nginx reverse-proxy config at /tmp/pg-p7/nginx-prod.conf defining an 'upstream' block (with keepalive), a 'server' block, and 'location' blocks.",
        "Step 3: Ensure the config explicitly includes ALL three required directives: 'limit_req_zone', 'server_tokens off', and 'proxy_read_timeout' (e.g. 60s), plus HTTP/1.1 keepalive headers.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p7 && rm -f /tmp/pg-p7/nginx-prod.conf && echo 'READY: Write hardened Nginx reverse proxy config.'",
      "resetCmd": "rm -f /tmp/pg-p7/nginx-prod.conf && echo 'RESET: Removed nginx-prod.conf'",
      "starterCmd": "# Remember: always validate real Nginx configs with 'nginx -t' BEFORE 'nginx -s reload'!",
      "hints": [
        "Goal: /tmp/pg-p7/nginx-prod.conf must contain 'limit_req_zone', 'server_tokens off', and 'proxy_read_timeout'.",
        "cat >/tmp/pg-p7/nginx-prod.conf <<'EOF'\nlimit_req_zone $binary_remote_addr zone=login:10m rate=5r/s;\nupstream api_backend { server 127.0.0.1:8080; keepalive 32; }\nserver {\n    listen 80;\n    server_tokens off;\n    location / { proxy_read_timeout 60s; proxy_pass http://api_backend; }\n}\nEOF",
        "mkdir -p /tmp/pg-p7\ncat >/tmp/pg-p7/nginx-prod.conf <<'EOF'\nlimit_req_zone $binary_remote_addr zone=login:10m rate=5r/s;\nupstream api_backend {\n    server 127.0.0.1:8080 max_fails=3 fail_timeout=10s;\n    keepalive 32;\n}\nserver {\n    listen 80;\n    server_tokens off;\n    location /login {\n        limit_req zone=login burst=10 nodelay;\n        proxy_pass http://api_backend;\n    }\n    location / {\n        proxy_http_version 1.1;\n        proxy_set_header Connection \"\";\n        proxy_set_header Host $host;\n        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;\n        proxy_set_header X-Forwarded-Proto $scheme;\n        proxy_connect_timeout 5s;\n        proxy_read_timeout 60s;\n        proxy_pass http://api_backend;\n    }\n}\nEOF\ngrep -q 'limit_req_zone' /tmp/pg-p7/nginx-prod.conf && grep -q 'server_tokens off' /tmp/pg-p7/nginx-prod.conf && echo 'NGINX_CFG_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p7\ncat >/tmp/pg-p7/nginx-prod.conf <<'EOF'\nlimit_req_zone $binary_remote_addr zone=login:10m rate=5r/s;\nupstream api_backend {\n    server 127.0.0.1:8080 max_fails=3 fail_timeout=10s;\n    keepalive 32;\n}\nserver {\n    listen 80;\n    server_tokens off;\n    location /login {\n        limit_req zone=login burst=10 nodelay;\n        proxy_pass http://api_backend;\n    }\n    location / {\n        proxy_http_version 1.1;\n        proxy_set_header Connection \"\";\n        proxy_set_header Host $host;\n        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;\n        proxy_set_header X-Forwarded-Proto $scheme;\n        proxy_connect_timeout 5s;\n        proxy_read_timeout 60s;\n        proxy_pass http://api_backend;\n    }\n}\nEOF\ngrep -q 'limit_req_zone' /tmp/pg-p7/nginx-prod.conf && grep -q 'server_tokens off' /tmp/pg-p7/nginx-prod.conf && echo 'NGINX_CFG_OK'",
      "flagBreakdown": [
        [
          "server_tokens off",
          "Hides Nginx version from attackers in response headers."
        ],
        [
          "proxy_http_version 1.1 + Connection \"\"",
          "Required for upstream keepalive pooling!"
        ],
        [
          "nginx -t && nginx -s reload",
          "Validates syntax + zero-downtime worker reload."
        ]
      ],
      "checks": [
        {
          "label": "Includes limit_req_zone, server_tokens off & proxy_read_timeout",
          "cmd": "grep -q 'limit_req_zone' /tmp/pg-p7/nginx-prod.conf && grep -q 'server_tokens off' /tmp/pg-p7/nginx-prod.conf && grep -q 'proxy_read_timeout' /tmp/pg-p7/nginx-prod.conf",
          "simMatch": [
            "limit_req_zone",
            "server_tokens"
          ]
        }
      ],
      "concept": {
        "architecture": "Client -> Nginx (TLS + limit_req + headers) --keepalive--> Upstream Pool (8080)",
        "underTheHood": "Without `proxy_http_version 1.1; proxy_set_header Connection \"\";`, Nginx opens a brand-new TCP connection per request, burning ephemeral ports under load!",
        "multiCloud": "Same engine powers K8s ingress-nginx & OpenShift HAProxy Router!",
        "secCostTraps": "Always differentiate 502 (down/reset) vs 503 (saturated) vs 504 (timeout) — cuts triage time in half.",
        "interviewPitch": "\"HTTP 502 means upstream refused or returned a bad response, 503 means overloaded/unavailable, and 504 means upstream timed out past proxy_read_timeout. I harden Nginx with server_tokens off, limit_req_zone rate limiting, upstream keepalive via HTTP/1.1, and always run nginx -t before reload.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p7_ng02",
      "section": "w23",
      "code": "NGX-702",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "nginx",
      "title": "TLS Security Headers & HSTS Hardening Checklist",
      "ticketSeverity": "SEC · TLS",
      "scenario": "Pen-test flagged missing HTTP security headers on your public proxy! Add HSTS, X-Content-Type-Options, X-Frame-Options, and strict TLS 1.2/1.3 directives into /tmp/pg-p7/ssl-headers.conf.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p7).",
        "Step 2: Create /tmp/pg-p7/ssl-headers.conf enforcing modern TLS and browser security headers.",
        "Step 3: Include ALL three exact directives: 'ssl_protocols TLSv1.2 TLSv1.3;', 'Strict-Transport-Security' (with 'always'), and 'X-Content-Type-Options \"nosniff\" always;' (plus X-Frame-Options DENY).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p7 && rm -f /tmp/pg-p7/ssl-headers.conf && echo 'READY: Build Nginx TLS headers snippet.'",
      "resetCmd": "rm -f /tmp/pg-p7/ssl-headers.conf && echo 'RESET: Removed ssl-headers.conf'",
      "starterCmd": "# Always drop TLSv1.0 & TLSv1.1!",
      "hints": [
        "Goal: /tmp/pg-p7/ssl-headers.conf must contain 'TLSv1.2 TLSv1.3', 'Strict-Transport-Security', and 'nosniff'.",
        "cat >/tmp/pg-p7/ssl-headers.conf <<'EOF'\nssl_protocols TLSv1.2 TLSv1.3;\nadd_header Strict-Transport-Security \"max-age=31536000; includeSubDomains\" always;\nadd_header X-Content-Type-Options \"nosniff\" always;\nEOF",
        "mkdir -p /tmp/pg-p7\ncat >/tmp/pg-p7/ssl-headers.conf <<'EOF'\nssl_protocols TLSv1.2 TLSv1.3;\nadd_header Strict-Transport-Security \"max-age=31536000; includeSubDomains\" always;\nadd_header X-Content-Type-Options \"nosniff\" always;\nadd_header X-Frame-Options \"DENY\" always;\nEOF\ngrep -q 'TLSv1.3' /tmp/pg-p7/ssl-headers.conf && echo 'TLS_HDR_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p7\ncat >/tmp/pg-p7/ssl-headers.conf <<'EOF'\nssl_protocols TLSv1.2 TLSv1.3;\nadd_header Strict-Transport-Security \"max-age=31536000; includeSubDomains\" always;\nadd_header X-Content-Type-Options \"nosniff\" always;\nadd_header X-Frame-Options \"DENY\" always;\nEOF\ngrep -q 'TLSv1.3' /tmp/pg-p7/ssl-headers.conf && echo 'TLS_HDR_OK'",
      "flagBreakdown": [
        [
          "always",
          "Includes header on 4xx/5xx responses too (not just 2xx!)."
        ],
        [
          "nosniff",
          "Stops browsers MIME-sniffing uploads into executable JS."
        ]
      ],
      "checks": [
        {
          "label": "Enforces TLS 1.2/1.3, HSTS & nosniff",
          "cmd": "grep -q 'TLSv1.2 TLSv1.3' /tmp/pg-p7/ssl-headers.conf && grep -q 'Strict-Transport-Security' /tmp/pg-p7/ssl-headers.conf && grep -q 'nosniff' /tmp/pg-p7/ssl-headers.conf",
          "simMatch": [
            "Strict-Transport-Security",
            "nosniff"
          ]
        }
      ],
      "concept": {
        "architecture": "Edge TLS Termination (TLS 1.2/1.3 + HSTS + nosniff) -> Encrypted Backend (mTLS / re-encrypt)",
        "underTheHood": "Note Nginx inheritance trap: defining ANY add_header inside a location{} block silently drops ALL parent server{} add_header rules!",
        "multiCloud": "Same headers can be injected at AWS CloudFront Response Headers Policy or Azure Front Door Rules!",
        "secCostTraps": "Test HSTS with a short max-age first before committing to 1 year (31536000s)!",
        "interviewPitch": "\"I restrict proxies to TLS 1.2 and 1.3, attach HSTS, nosniff, and X-Frame-Options with the 'always' flag so error responses stay protected, and watch out for Nginx's location-level add_header override quirk.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p7_ng03",
      "section": "w23",
      "code": "NGX-703",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "nginx",
      "title": "Nginx Log Analysis With awk (Find Top 5xx IP + Endpoint)",
      "ticketSeverity": "SEV-2 · TRIAGE",
      "scenario": "Parse a sample Nginx access log in /tmp/pg-p7/access.log to instantly rank the #1 offender IP hitting HTTP 5xx responses!",
      "mission": [
        "Step 1: Click 'Setup' (generates the sample Nginx access log at /tmp/pg-p7/access.log where column $8 is the HTTP status code and $1 is the client IP).",
        "Step 2: Run an awk + sort + uniq -c + sort -nr pipeline to filter requests where status >= 500 ($8 >= 500) and rank offending client IPs by frequency.",
        "Step 3: Write the ranked output to /tmp/pg-p7/top5xx.txt (the top line must show count '2' followed by '10.0.0.9').",
        "Step 4: Inspect /tmp/pg-p7/top5xx.txt and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p7 && printf '10.0.0.1 - - [x] \"GET /api 1.1\" 200 10\\n10.0.0.9 - - [x] \"POST /pay 1.1\" 504 0\\n10.0.0.9 - - [x] \"POST /pay 1.1\" 502 0\\n10.0.0.2 - - [x] \"GET /pay 1.1\" 504 0\\n' > /tmp/pg-p7/access.log && echo 'READY: Rank top 5xx offender IP.'",
      "resetCmd": "rm -f /tmp/pg-p7/access.log /tmp/pg-p7/top5xx.txt",
      "starterCmd": "awk '$8 >= 500 {print $1}' /tmp/pg-p7/access.log | sort | uniq -c | sort -nr",
      "hints": [
        "Goal: /tmp/pg-p7/top5xx.txt must contain a line matching '2 10.0.0.9' (from counting HTTP >= 500 lines in /tmp/pg-p7/access.log).",
        "awk '$8 >= 500 {print $1}' /tmp/pg-p7/access.log | sort | uniq -c | sort -nr > /tmp/pg-p7/top5xx.txt && cat /tmp/pg-p7/top5xx.txt",
        "awk '$8 >= 500 {print $1}' /tmp/pg-p7/access.log | sort | uniq -c | sort -nr | tee /tmp/pg-p7/top5xx.txt"
      ],
      "solutionCmd": "awk '$8 >= 500 {print $1}' /tmp/pg-p7/access.log | sort | uniq -c | sort -nr | tee /tmp/pg-p7/top5xx.txt",
      "flagBreakdown": [
        [
          "sort | uniq -c | sort -nr",
          "Classic SRE frequency ranking one-liner."
        ]
      ],
      "checks": [
        {
          "label": "top5xx.txt ranks 10.0.0.9 with count 2",
          "cmd": "grep -qE '2[[:space:]]+10\\.0\\.0\\.9' /tmp/pg-p7/top5xx.txt",
          "simMatch": [
            "10.0.0.9",
            "uniq -c"
          ]
        }
      ],
      "concept": {
        "architecture": "Raw Nginx Access Log -> JSON Structured Format -> Fluent Bit -> Loki / LogQL",
        "underTheHood": "Adding `$request_time` vs `$upstream_response_time` immediately proves whether Nginx or the backend app caused latency!",
        "multiCloud": "Same fields exist in AWS ALB Access Logs & Azure AppGW Logs.",
        "secCostTraps": "Never log Authorization headers, cookies, or passwords in access logs!",
        "interviewPitch": "\"I log JSON access logs including $upstream_response_time to separate proxy overhead from backend slowness, and during live outages use awk/sort/uniq -c to isolate top 5xx IPs and endpoints in seconds.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p7_gl01",
      "section": "w24",
      "code": "GL-704",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "gitlab",
      "title": "GitLab CI Multi-Stage Pipeline With Caching & Manual Prod Gate",
      "ticketSeverity": "CI/CD · GITLAB",
      "scenario": "A single giant CI job re-downloads Maven deps every run and auto-deploys untested code to prod! Author /tmp/pg-p7/.gitlab-ci.yml with stages [build, test, scan, deploy], cache, artifacts, and manual prod approval (`when: manual`).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p7).",
        "Step 2: Create a multi-stage GitLab CI pipeline at /tmp/pg-p7/.gitlab-ci.yml with stages [build, test, scan, deploy].",
        "Step 3: Include ALL three required YAML blocks: top-level 'cache:' (e.g. .m2/repository/), 'artifacts:' (passing target/*.jar from build), and 'when: manual' on the production deploy job.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p7 && rm -f /tmp/pg-p7/.gitlab-ci.yml && echo 'READY: Build enterprise .gitlab-ci.yml.'",
      "resetCmd": "rm -f /tmp/pg-p7/.gitlab-ci.yml",
      "starterCmd": "# Remember: cache = speed up deps across runs; artifacts = pass compiled output between stages!",
      "hints": [
        "Goal: /tmp/pg-p7/.gitlab-ci.yml must contain 'cache:', 'artifacts:', and 'when: manual'.",
        "cat >/tmp/pg-p7/.gitlab-ci.yml <<'EOF'\nstages: [build, test, scan, deploy]\ncache:\n  paths: [.m2/repository/]\nbuild_app:\n  stage: build\n  script: [\"mvn -B package -DskipTests\"]\n  artifacts:\n    paths: [target/*.jar]\ndeploy_prod:\n  stage: deploy\n  when: manual\n  script: [\"echo Deploying\"]\nEOF",
        "mkdir -p /tmp/pg-p7\ncat >/tmp/pg-p7/.gitlab-ci.yml <<'EOF'\nstages: [build, test, scan, deploy]\ncache:\n  key: \"$CI_COMMIT_REF_SLUG\"\n  paths: [.m2/repository/]\nbuild_app:\n  stage: build\n  script: [\"mvn -B -Dmaven.repo.local=.m2/repository package -DskipTests\"]\n  artifacts:\n    paths: [target/*.jar]\n    expire_in: 1 day\nunit_test:\n  stage: test\n  script: [\"mvn -B test\"]\ntrivy_scan:\n  stage: scan\n  script: [\"trivy fs --exit-code 1 --severity CRITICAL .\"]\ndeploy_prod:\n  stage: deploy\n  rules:\n    - if: '$CI_COMMIT_BRANCH == \"main\"'\n      when: manual\n  environment: production\n  script: [\"echo Deploying verified artifact\"]\nEOF\ngrep -q 'when: manual' /tmp/pg-p7/.gitlab-ci.yml && grep -q 'artifacts:' /tmp/pg-p7/.gitlab-ci.yml && echo 'GITLAB_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p7\ncat >/tmp/pg-p7/.gitlab-ci.yml <<'EOF'\nstages: [build, test, scan, deploy]\ncache:\n  key: \"$CI_COMMIT_REF_SLUG\"\n  paths: [.m2/repository/]\nbuild_app:\n  stage: build\n  script: [\"mvn -B -Dmaven.repo.local=.m2/repository package -DskipTests\"]\n  artifacts:\n    paths: [target/*.jar]\n    expire_in: 1 day\nunit_test:\n  stage: test\n  script: [\"mvn -B test\"]\ntrivy_scan:\n  stage: scan\n  script: [\"trivy fs --exit-code 1 --severity CRITICAL .\"]\ndeploy_prod:\n  stage: deploy\n  rules:\n    - if: '$CI_COMMIT_BRANCH == \"main\"'\n      when: manual\n  environment: production\n  script: [\"echo Deploying verified artifact\"]\nEOF\ngrep -q 'when: manual' /tmp/pg-p7/.gitlab-ci.yml && grep -q 'artifacts:' /tmp/pg-p7/.gitlab-ci.yml && echo 'GITLAB_OK'",
      "flagBreakdown": [
        [
          "cache vs artifacts",
          "cache reuses dependencies across pipelines; artifacts pass build outputs to later stages!"
        ],
        [
          "mvn -B",
          "Batch mode disables ANSI/progress noise in CI logs."
        ],
        [
          "expire_in: 1 day",
          "Prevents CI artifact storage from exploding!"
        ]
      ],
      "checks": [
        {
          "label": "Defines 4 stages, cache, artifacts & manual prod gate",
          "cmd": "grep -q 'cache:' /tmp/pg-p7/.gitlab-ci.yml && grep -q 'artifacts:' /tmp/pg-p7/.gitlab-ci.yml && grep -q 'when: manual' /tmp/pg-p7/.gitlab-ci.yml",
          "simMatch": [
            "when: manual",
            "artifacts"
          ]
        }
      ],
      "concept": {
        "architecture": "[build (mvn + cache -> artifact)] -> [test] -> [scan (Trivy)] -> [deploy_prod (main + manual gate)]",
        "underTheHood": "GitLab Runners execute jobs inside fresh ephemeral containers — keeping jobs stateless and reproducible!",
        "multiCloud": "Same DAG maps cleanly to GitHub Actions, Jenkins Declarative & Tekton (OpenShift)!",
        "secCostTraps": "Use masked+protected CI variables — never echo secrets in scripts!",
        "interviewPitch": "\"In GitLab CI I separate cache (reusable dependencies) from artifacts (build outputs passed downstream), set artifact expiration policies, enforce security scans before deploy, and gate production jobs on protected branches with when: manual.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p7_mv01",
      "section": "w24",
      "code": "MVN-705",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "maven",
      "title": "Apache Maven Lifecycle & Cleanup Sweep (Phase 7 Done!)",
      "ticketSeverity": "CI/CD · MAVEN",
      "scenario": "Record the exact Maven lifecycle order (`validate -> compile -> test -> package -> verify -> install -> deploy`) and clean /tmp/pg-p7 cleanly.",
      "mission": [
        "Step 1: Review the standard Maven default lifecycle order: validate -> compile -> test -> package -> verify -> install -> deploy.",
        "Step 2: Clean up all Phase 7 scratch files by running 'rm -rf /tmp/pg-p7'.",
        "Step 3: Verify /tmp/pg-p7 is gone and click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'READY: Review Maven lifecycle & clean /tmp/pg-p7.'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/pg-p7 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: Remove /tmp/pg-p7 so 'test ! -e /tmp/pg-p7' passes.",
        "echo 'validate -> compile -> test -> package -> verify -> install -> deploy' && rm -rf /tmp/pg-p7",
        "echo 'validate -> compile -> test -> package -> verify -> install -> deploy'\nrm -rf /tmp/pg-p7 && echo 'P7_CLEAN_OK'"
      ],
      "solutionCmd": "echo 'validate -> compile -> test -> package -> verify -> install -> deploy'\nrm -rf /tmp/pg-p7 && echo 'P7_CLEAN_OK'",
      "flagBreakdown": [
        [
          "mvn clean package -DskipTests",
          "Cleans target/ and packages JAR (prefer full test phase in CI!)."
        ],
        [
          "mvn dependency:tree",
          "Debugs conflicting transitive JAR versions (NoSuchMethodError!)."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p7 cleaned",
          "cmd": "test ! -e /tmp/pg-p7",
          "simMatch": [
            "rm -rf",
            "pg-p7"
          ]
        }
      ],
      "concept": {
        "architecture": "validate -> compile -> test -> package -> verify -> install (~/.m2) -> deploy (Nexus/Artifactory)",
        "underTheHood": "Remember `-DskipTests` skips running tests (still compiles them), while `-Dmaven.test.skip=true` skips compiling tests too!",
        "multiCloud": "Publish versioned JARs to AWS CodeArtifact / Azure Artifacts / Nexus.",
        "secCostTraps": "Use Maven Enforcer + OWASP Dependency-Check / Trivy to block vulnerable transitive libraries.",
        "interviewPitch": "\"Maven executes lifecycle phases cumulatively up to the requested phase. In CI I run batch mode (-B) with dependency caching, debug version clashes using mvn dependency:tree, and push immutable artifacts to a private registry.\""
      },
      "simWidget": "none"
    }
  ]
};
