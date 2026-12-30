# Streamlit (Internal DevOps Dashboards & AIOps UIs) — Deep SRE Field Manual

> **Weeks:** `W39–W40` · **Domain:** GenAI & AIOps / Pure-Python Internal Portals, Caching & K8s WebSocket Hosting

## 1. Plain-English Definition
**Streamlit** is an open-source Python framework that turns plain Python scripts (Boto3 FinOps reports, Kubernetes health checkers, RAG chat copilots, cost dashboards) into reactive, interactive web applications in minutes — with **zero HTML, CSS, or React required**. Under the hood, Streamlit runs a **Tornado HTTP + WebSocket server** on port **`8501`** that re-executes your Python script top-to-bottom on every user widget interaction.

## 2. Real-World Analogy
Think of Streamlit as a **pure-Python aircraft cockpit builder**: instead of hiring a front-end team for 3 weeks to wire React state and REST endpoints for an internal AWS cleanup tool, you snap sliders, tables, and chat boxes straight onto your existing Python Boto3/RAG script in 60 lines and ship a live internal portal before lunch!

## 3. Visual Architecture
![Streamlit Internal DevOps & AIOps Architecture](images/streamlit-internal-app.png)

## 4. Deep Internals & Exact Numbers
| Feature / Decorator | Exact Behavior | Classic Trap if Misused |
|---------------------|---------------|-------------------------|
| **Execution Model** | **Reruns entire script top-to-bottom on EVERY click!** | Calling Boto3/SQL/LLM uncached hammers APIs & blows budgets! |
| **Default Port** | TCP **`8501`** | Bind `--server.address=0.0.0.0` inside Docker/K8s! |
| **WebSocket Endpoint** | **`/_stcore/stream`** | If Ingress/Nginx strips `Upgrade` headers → infinite *"Please wait..."*! |
| **Health Probe** | **`/_stcore/health`** → returns `ok` (`200`) | Use for K8s liveness & readiness probes! |
| **`@st.cache_data(ttl=300)`** | Caches **serializable data** (DataFrames, JSON dicts) | Returns a copy per user; use for cloud API & SQL queries! |
| **`@st.cache_resource`** | Caches **shared global objects** (DB pools, LLM/embedding models) | Do NOT cache mutable per-user data here (leaks across sessions!). |
| **`st.session_state`** | Per-browser-tab memory (chat history, wizard steps) | Lives in **pod RAM** → needs **sticky sessions** if replicas `> 1`! |

**When to Use Streamlit vs React/Next.js + FastAPI:**
- **Streamlit:** Internal SRE portals, FinOps viewers, AI/RAG demos, read-only runbook copilots (`5–150` internal users).
- **React + FastAPI:** Customer-facing SaaS products, complex multi-user workflows, strict RBAC/latency/SEO, `1,000+` concurrent users.

## 5. Worked Math & Real-World Savings
1. **Uncached Rerun API Bill Explosion:** A Streamlit FinOps dashboard makes `3` AWS Cost Explorer API calls (`$0.01/call`) on page load. `20` engineers clicking `10` filters/day = `20 × 10 × 3 = 600` calls/day (`$6/day` = **`$180/mo`** wasted!). Adding `@st.cache_data(ttl=3600)` cuts it to `24` calls/day (**`$7.20/mo` — `96%` cheaper!**).
2. **Memory Sizing With Cached Embedding Model:** Loading a `500 MB` Hugging Face embedding model via `@st.cache_resource` loads it **once per container** (`~850 MB` steady RSS). Forgetting the decorator reloads `500 MB` on *every single click* → instant `OOMKilled (Exit 137)`!

## 6. Runnable Production Streamlit App + Dockerfile + Nginx WebSocket Config
**`app.py` (Cached Cloud Fetch + Session State Chat):**
```python
import streamlit as st
import boto3

st.set_page_config(page_title="DevOps FinOps Cockpit", layout="wide")
st.title("AWS Unattached EBS Finder")

@st.cache_data(ttl=300)  # Re-query AWS at most once every 5 minutes!
def list_available_volumes(region: str) -> list[dict]:
    ec2 = boto3.client("ec2", region_name=region)
    pages = ec2.get_paginator("describe_volumes").paginate(
        Filters=[{"Name": "status", "Values": ["available"]}]
    )
    return [
        {"VolumeId": v["VolumeId"], "SizeGB": v["Size"], "Type": v["VolumeType"]}
        for p in pages for v in p["Volumes"]
    ]

region = st.selectbox("AWS Region", ["us-east-1", "eu-west-1", "ap-south-1"])
rows = list_available_volumes(region)
st.metric("Orphaned Volumes", len(rows))
st.dataframe(rows, use_container_width=True)
```

**Production `Dockerfile` (non-root + headless + disabled CORS footgun):**
```dockerfile
FROM python:3.12-slim
WORKDIR /app
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt && useradd -r -u 1001 appuser
COPY app.py .
USER 1001
EXPOSE 8501
CMD ["streamlit", "run", "app.py", \
     "--server.port=8501", "--server.address=0.0.0.0", \
     "--server.headless=true", "--browser.gatherUsageStats=false"]
```

**Nginx Reverse-Proxy Snippet (Mandatory WebSocket Upgrade!):**
```nginx
location / {
    proxy_pass http://streamlit_upstream:8501;
    proxy_http_version 1.1;
    proxy_set_header Upgrade $http_upgrade;
    proxy_set_header Connection "upgrade";
    proxy_set_header Host $host;
    proxy_read_timeout 86400;   # Prevent idle WebSocket drops!
}
```

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Deploy container on **ECS Fargate / EKS** behind **ALB** with **native OIDC Auth** (Entra ID / Okta) + **target group stickiness enabled**!
- **Azure:** Deploy on **Azure Container Apps** (easy HTTPS + WebSockets + built-in **Entra ID Easy Auth** + min replicas `0` overnight!).
- **OpenShift:** Deploy with Deployment + Service (`sessionAffinity: ClientIP`) + OpenShift **Route** (HAProxy supports WebSockets automatically!).

## 8. Security, HA & Cost Notes
- **Authentication:** OSS Streamlit has **NO built-in enterprise SSO/RBAC** — always front `:8501` with **`oauth2-proxy`**, **ALB OIDC**, **Cloudflare Access**, or **Azure Easy Auth**!
- **Secrets:** Never commit `.streamlit/secrets.toml` to Git (add to `.gitignore`!). Inject runtime secrets via **Env vars / ESO / Vault**.
- **HA Limitation:** Multi-replica Streamlit needs **sticky sessions** (`ClientIP` or cookie affinity); otherwise users lose `st.session_state` whenever the LB hops pods.
- **FinOps:** Scale internal dashboards down to `0` or `1` replica outside business hours (saves 65%+ compute!).

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Streamlit Stuck on `"Please wait..."` Forever Behind Nginx / Ingress
- **Symptom:** HTML shell loads `200 OK`, then browser spins endlessly on `"Please wait..."`; DevTools shows `wss://app.internal/_stcore/stream` returning `400`/`502`.
- **Triage:** Check Ingress/Nginx config for WebSocket headers (`Upgrade` and `Connection`).
- **Root Cause:** Reverse proxy used HTTP/1.0 default without forwarding WebSocket upgrade headers, blocking Streamlit's live Tornado WebSocket channel!
- **Fix:** Add `proxy_http_version 1.1`, `proxy_set_header Upgrade $http_upgrade`, `proxy_set_header Connection "upgrade"`, and `proxy_read_timeout 86400` (in `ingress-nginx`, check `proxy-read-timeout: "3600"`).
- **Prevention:** Include WebSocket handshake check (`curl` with `Upgrade: websocket`) in post-deploy smoke test!

### Incident 2: User A Saw User B's Cached AWS Data (Security Leak!)
- **Symptom:** Engineer logged into staging dashboard saw another team's private filtered list briefly inside the UI.
- **Triage:** Inspect decorators in `app.py` — developer stored a mutable `dict` containing user query state inside `@st.cache_resource` instead of `st.session_state`.
- **Root Cause:** `@st.cache_resource` creates **ONE process-wide singleton shared by ALL users**!
- **Fix:** Move per-user state strictly into `st.session_state`, keep `@st.cache_resource` exclusively for stateless clients/models (DB pool, embedding model), and key `@st.cache_data` by `tenant_id` / `user_role`.
- **Prevention:** Add code-review rule banning user-specific data inside `@st.cache_resource`.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **How does Streamlit's execution model differ from React/Flask, and what performance bug does it cause?**
   Every single widget click, slider move, or text input causes Streamlit to **re-execute your entire Python script from top to bottom**. Without caching, every UI interaction re-runs expensive SQL queries, Boto3 calls, or ML model loads — causing slow UX, API throttling, and surprise cloud bills. Fix this with `@st.cache_data(ttl=...)` for data and `@st.cache_resource` for shared clients/models.
2. **Explain `@st.cache_data` vs `@st.cache_resource` vs `st.session_state`.**
   Use **`@st.cache_data`** for serializable function outputs (DataFrames, API JSON) — Streamlit returns safe copies. Use **`@st.cache_resource`** for heavy *shared* unserializable singletons (DB connection pool, Hugging Face model) — never put mutable per-user data there! Use **`st.session_state`** for *private per-user* variables (chat history, selected form steps) that persist across reruns for that browser tab.
3. **Why does Streamlit fail with `"Please wait..."` behind reverse proxies?**
   Streamlit communicates live UI deltas over a persistent **WebSocket** (`/_stcore/stream`). If Nginx, ALB, or K8s Ingress fails to pass HTTP/1.1 `Upgrade` and `Connection: upgrade` headers — or uses a tiny read timeout killing idle sockets — the frontend can never connect to the Python runtime.
4. **How do you secure an internal Streamlit app if it has no built-in RBAC?**
   Bind Streamlit strictly to cluster-internal traffic (never public IP `:8501`) and place an **OIDC authenticating proxy** (`oauth2-proxy`, AWS ALB OIDC, Azure Easy Auth, or Cloudflare Access) directly in front of it, enforcing SSO + MFA + corporate group membership before requests even reach the container.
5. **What happens if you scale Streamlit to 3 Kubernetes replicas without sticky sessions?**
   Because `st.session_state` and active Tornado WebSocket contexts live in **individual pod memory**, scaling to 3 replicas under round-robin load balancing causes HTTP/WebSocket reconnects to land on a different pod — throwing `"Session not found"` errors or wiping chat history mid-conversation. Enable cookie/clientIP **sticky sessions** on the Load Balancer / Service!
6. **When would you outgrow Streamlit and migrate to FastAPI + React?**
   Outgrow Streamlit when serving **hundreds+ concurrent external users**, needing custom pixel-perfect branding/accessibility, fine-grained multi-tenant RBAC, complex async API workflows, or decoupled CI scaling. Streamlit shines brightest for rapid **internal DevOps/FinOps/AIOps tooling** where engineering speed beats custom frontend polish.
