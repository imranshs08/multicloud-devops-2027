# Flask APIs (WSGI, Gunicorn & Production SRE Services) — Deep SRE Field Manual

> **Week:** `W35` · **Domain:** Automation & Internal Platforms / REST APIs, Alertmanager Webhooks & Health Probes

## 1. Plain-English Definition
**Flask** is a lightweight Python **WSGI** (Web Server Gateway Interface) micro-framework used in DevOps/SRE to build internal REST APIs, Alertmanager/GitHub webhook receivers, ChatOps bots, and self-service platform endpoints. Because Flask's built-in development server (`flask run`) is single-process and insecure for production traffic, real deployments place **Gunicorn** (a pre-fork WSGI process manager) behind **Nginx / ALB / Kubernetes Ingress**.

## 2. Real-World Analogy
**Flask** is a **talented chef** who knows the recipes (routes, JSON responses, DB queries). **Gunicorn** is the **kitchen brigade** running multiple identical chef stations in parallel so 8 customers get served at once instead of standing in one line. **Nginx / ALB** is the **front-door host** terminating TLS, stopping slow clients from tying up a chef, and blocking abusive traffic.

## 3. Visual Architecture
![Production Flask API Architecture](images/flask-gunicorn-prod.png)

## 4. Deep Internals & Exact Numbers
| Layer / Setting | Default / Formula | Production Rule |
|-----------------|------------------|-----------------|
| **Werkzeug Dev Server** | Single-process, weak I/O | **Dev ONLY!** Never deploy `flask run` or `debug=True` (remote code exec via Werkzeug PIN!) |
| **Gunicorn Bind** | `127.0.0.1:8000` | Always bind **`0.0.0.0:8000`** inside Docker/K8s so Ingress can reach it! |
| **Worker Formula** | `(2 × vCPU) + 1` | **Trap:** In K8s, use explicit `--workers` matching *container limit*, NOT host `nproc`! |
| **Threads per Worker** | `1` (sync default) | Use `--threads 4` (`gthread`) for I/O-bound REST/DB calls |
| **Memory Leak Guard** | Disabled (`0`) | Set `--max-requests 1000 --max-requests-jitter 100` to gracefully recycle workers |
| **Timeout** | `30s` | Match upstream LB timeout (`ALB idle = 60s`, keep Gunicorn `timeout = 30s`–`45s`) |

**Flask (WSGI) vs FastAPI (ASGI):**
- **Flask (`WSGI` + Gunicorn):** Synchronous by default, huge ecosystem, ultra-simple for webhook receivers, SRE microservices, dashboards, and legacy apps.
- **FastAPI (`ASGI` + Uvicorn):** Native `async/await` concurrency, automatic Pydantic type validation, auto-generated OpenAPI/Swagger UI (`/docs`) — preferred for new high-throughput APIs and LLM streaming gateways.

**Health Probe Contract (Kubernetes / ALB):**
- **`/healthz` (Liveness):** Fast, process-only (`return {"ok": True}, 200`). **Never query DB here** (otherwise a 5-second DB blip kills *every* healthy pod in a restart storm!).
- **`/readyz` (Readiness):** Verifies dependencies (PostgreSQL `SELECT 1`, Redis `PING`); removes *only* unreachable pods from Service endpoints without restarting them.

## 5. Worked Math & Scenarios
1. **The Kubernetes `nproc` OOM Crash:** A Flask pod has `limits.cpu: "1"` and `limits.memory: "512Mi"`, running on a `64-core` EKS host. An entrypoint script runs `gunicorn -w $((2 * $(nproc) + 1))`.
   - `nproc` returns host cores (`64`), spawning **`129` Python workers**!
   - At `~55 MB` RSS each → `129 × 55 MB = 7,095 MB` (`7.1 GB`) → **instant `OOMKilled` (Exit Code 137)!**
   - Fix: Explicit `--workers 2 --threads 4` → `2 × 65 MB = 130 MB` RSS (`25%` of `512Mi` limit!).
2. **Worker Saturation Math:** An API endpoint spends `200 ms` waiting on RDS. With `2` workers × `4` threads = `8` concurrent slots, max throughput = `8 / 0.2s = 40 req/sec`. If traffic spikes to `60 req/sec`, the backlog fills and Gunicorn logs `WORKER TIMEOUT` / Nginx emits `502`/`504`.
3. **Graceful Reload vs Zero-Drop Deploy:** Gunicorn handles `SIGTERM` by stopping *new* accepts and draining active requests up to `--graceful-timeout` (default `30s`). Always set Kubernetes `terminationGracePeriodSeconds: 45` (`> graceful-timeout`) so in-flight payments finish cleanly!

## 6. Runnable Production Flask App Factory + Gunicorn Dockerfile
**`app.py` (App Factory + Probes + Structured JSON + Prometheus Metrics):**
```python
import os
import logging
from flask import Flask, jsonify
from werkzeug.middleware.proxy_fix import ProxyFix
from prometheus_flask_exporter import PrometheusMetrics

def create_app() -> Flask:
    app = Flask(__name__)
    app.wsgi_app = ProxyFix(app.wsgi_app, x_for=1, x_proto=1, x_host=1)
    app.config["SECRET_KEY"] = os.environ["SECRET_KEY"]  # Fail fast if missing!
    metrics = PrometheusMetrics(app)
    metrics.info("app_info", "Payments SRE API", version=os.getenv("APP_VERSION", "1.0.0"))
    logging.basicConfig(level=logging.INFO, format='{"ts":"%(asctime)s","lvl":"%(levelname)s","msg":"%(message)s"}')

    @app.get("/healthz")
    def healthz():
        return jsonify(status="alive"), 200

    @app.get("/readyz")
    def readyz():
        # Replace with lightweight SELECT 1 / Redis PING with 2s timeout
        return jsonify(status="ready"), 200

    @app.get("/api/v1/status")
    def status():
        return jsonify(service="payments-sre", env=os.getenv("APP_ENV", "prod")), 200

    return app

app = create_app()
```

**Production `Dockerfile` CMD (non-root + explicit worker sizing!):**
```dockerfile
FROM python:3.12-slim
WORKDIR /app
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt && useradd -r -u 1001 appuser
COPY app.py .
USER 1001
EXPOSE 8000
CMD ["gunicorn", "--bind", "0.0.0.0:8000", "--workers", "2", "--threads", "4", \
     "--timeout", "30", "--graceful-timeout", "30", "--max-requests", "1000", \
     "--max-requests-jitter", "100", "--access-logfile", "-", "app:app"]
```
*Watch flag:* `--access-logfile -` streams structured access logs to `stdout` for container log collectors (Docker / Loki / CloudWatch).

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Package with multi-stage slim/distroless image → push to **ECR** → deploy on **EKS** or **ECS Fargate** behind ALB (Target Group health check = `/readyz`).
- **Azure:** Deploy on **AKS** or **Azure App Service (Linux)** / **Azure Container Apps** (scale-to-zero webhooks!) with Key Vault injecting `SECRET_KEY`.
- **OpenShift:** OpenShift assigns an **arbitrary non-root UID** with group `0` — make `/app` readable/writable by `gid 0` (`chgrp -R 0 /app && chmod -R g=u /app`)!

## 8. Security, HA & Cost Notes
- **Never set `debug=True` in production:** The interactive Werkzeug debugger lets attackers execute arbitrary Python if exposed (even with a PIN brute-force or SSRF!).
- **Proxy headers:** Always apply `ProxyFix` when behind Nginx/ALB so `request.remote_addr` shows real client IPs and `url_for(..., _external=True)` emits `https://`.
- **Secrets:** Load `SECRET_KEY` and DB URLs from environment variables backed by **ESO / Secrets Manager / Key Vault** — never hardcode strings.
- **CORS & Rate Limits:** Restrict `flask-cors` origins strictly (never `*` with credentials) and enforce rate limits at Nginx/API Gateway (`limit_req_zone`).

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Flash Outage — Every Flask Pod Restarting Simultaneously During Brief RDS Failover
- **Symptom:** A 15-second RDS Multi-AZ failover triggered a 10-minute total outage where *all* API pods entered `CrashLoopBackOff` at once.
- **Triage:** `kubectl describe pod` shows `Liveness probe failed: HTTP probe failed with statuscode: 500`. Code checked PostgreSQL inside `/healthz`.
- **Root Cause:** Liveness probe queried the shared database — when RDS dipped, kubelet falsely assumed every Python container was dead and killed them all simultaneously (thundering herd on restart!).
- **Fix:** Split probes immediately: `/healthz` checks *process liveness only* (returns `200`), `/readyz` checks DB connectivity (removes pod from endpoints cleanly without killing it).
- **Prevention:** Enforce separate `/healthz` and `/readyz` endpoints in org Helm chart template + run quarterly chaos tests cutting DB traffic.

### Incident 2: `Connection Refused` / `502 Bad Gateway` Right After Containerizing Flask
- **Symptom:** Pod shows `Running`, yet Ingress/Docker port mapping (`-p 8000:8000`) returns `Connection reset by peer` / `502`.
- **Triage:** `kubectl exec` + `ss -tulpn` inside pod shows `127.0.0.1:8000` instead of `0.0.0.0:8000`.
- **Root Cause:** Flask/Gunicorn defaulted to binding the container loopback interface (`127.0.0.1`), which is unreachable from outside the container network namespace!
- **Fix:** Explicitly bind **`--bind 0.0.0.0:8000`** in Gunicorn CMD.
- **Prevention:** Add a CI smoke test starting the Docker container and hitting `curl -sf http://localhost:8000/healthz` before image push.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why can't you run `flask run` in production?**
   Flask's built-in Werkzeug server is designed strictly for single-developer local debugging: it handles concurrency poorly, lacks robust slow-client buffering and graceful worker recycling, carries no production hardening, and with `debug=True` exposes an interactive traceback debugger that becomes a critical remote-code-execution risk. Production always fronts Flask with a WSGI server like **Gunicorn** (plus Nginx/ALB for TLS and slow-client buffering).
2. **Why is `--workers $((2 * $(nproc) + 1))` dangerous inside Kubernetes?**
   Inside a Linux container with CPU limits (`limits.cpu: "1"`), `nproc` reads the *host node's* physical/logical core count (e.g., `64`) rather than the cgroup quota! That formula spawns `129` separate Gunicorn Python processes inside a `512 MB` memory limit, triggering instant `OOMKilled (Exit 137)`. Always pass explicit `--workers` / `--threads` matched to the pod's actual cgroup CPU/RAM limits.
3. **Explain the difference between `/healthz` (liveness) and `/readyz` (readiness).**
   Kubernetes uses **readiness** (`/readyz`) to decide whether a pod should receive Service traffic — checking external dependencies like DB or cache is appropriate here so degraded pods pause traffic safely. **Liveness** (`/healthz`) tells kubelet when to *kill and restart* a wedged container — it must **never** fail because of a downstream DB outage, or a brief network blip turns into a fleet-wide restart storm.
4. **Why do Gunicorn deployments use `--max-requests` and `--max-requests-jitter`?**
   Long-running Python worker processes gradually accumulate memory fragmentation or subtle leaks in third-party C extensions. Setting `--max-requests 1000` forces each worker to gracefully exit and respawn after serving 1,000 requests, while `--max-requests-jitter 100` randomizes that threshold so all workers never recycle at the exact same second and spike latency.
5. **Why is `ProxyFix` required when Flask sits behind Nginx or an AWS ALB?**
   When a reverse proxy terminates TLS and forwards HTTP to Gunicorn on port `8000`, Flask sees the proxy's internal IP (`127.0.0.1` or VPC subnet) and `http://` scheme. `ProxyFix` safely parses `X-Forwarded-For`, `X-Forwarded-Proto`, and `X-Forwarded-Host` (strictly trusting `x_for=1` hop count!) so logging, rate limits, and generated HTTPS redirect URLs stay accurate.
6. **When would you choose FastAPI over Flask for a new SRE platform tool?**
   Choose **Flask** for straightforward synchronous webhook handlers, lightweight status APIs, or maintaining existing WSGI codebases. Choose **FastAPI** (`ASGI` + Uvicorn) when the service needs high-concurrency async I/O (calling 10 cloud APIs or LLM endpoints in parallel), strict automatic request/response validation via **Pydantic**, or instant self-documented OpenAPI/Swagger specs at `/docs`.
