# Nginx (Reverse Proxy, TLS, Rate Limiting & Zero-Downtime Reload) — Deep Field Manual

> **Week:** `W23` (8h) · **Domain:** Foundations / Edge Web Proxy, TLS Termination & L7 Routing

### Definition & Analogy
**Nginx** is an asynchronous, event-driven (`epoll`) web server & reverse proxy (`1 master + N workers`) built to solve the **C10K problem** (10,000+ concurrent sockets with tiny RAM). **Analogy:** A **hotel concierge** at the front desk — terminates TLS, checks IDs, blocks spammers (`limit_req`), caches brochures, and forwards clean requests to backend rooms without dropping guests!

![Nginx Reverse Proxy, Load Balancing & Zero-Downtime Reload](images/nginx-reverse-proxy.png)

### Production Reverse-Proxy Config (Copy-Paste Ready!)
```nginx
limit_req_zone $binary_remote_addr zone=api_limit:10m rate=20r/s;

upstream app_backend {
    least_conn;
    server 10.10.4.11:8080 max_fails=3 fail_timeout=15s;
    server 10.10.4.12:8080 max_fails=3 fail_timeout=15s;
    keepalive 32;
}

server {
    listen 443 ssl http2;
    server_name api.example.com;
    ssl_protocols TLSv1.2 TLSv1.3;
    client_max_body_size 10m;

    location /api/ {
        limit_req zone=api_limit burst=40 nodelay;
        limit_req_status 429;
        proxy_pass http://app_backend;
        proxy_http_version 1.1;
        proxy_set_header Connection "";
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_connect_timeout 5s;
        proxy_read_timeout 60s;
    }
}
```
```bash
sudo nginx -t && sudo nginx -s reload   # Validate syntax FIRST, zero dropped conns!
```

### Multi-Cloud & K8s Bridge
- Powers **Kubernetes `ingress-nginx`**, **OpenShift Router** (HAProxy), **API Gateways**, and sidecar proxies — watch **`X-Forwarded-For`** so backend logs show the real client IP (not Nginx's IP!) and **`proxy_set_header Connection ""`** for upstream HTTP/1.1 keep-alive!

### 2 Real-World Incident Playbooks
1. **File Uploads Failing With `413 Request Entity Too Large`:** Default `client_max_body_size` is only **`1m`**! Bump to `20m` (and check ALB/WAF caps too) → `nginx -t && nginx -s reload`.
2. **Intermittent `502 Bad Gateway` / `504 Gateway Timeout`:** For `502`, check `error.log` (`Connection refused` = backend down/wrong port, or upstream keep-alive mismatch!). For `504`, backend took longer than `proxy_read_timeout` (`60s`) — trace slow DB/upstream first, don't just raise timeouts blindly.

### 5 Senior 5-YOE Interview Q&As
1. **How does `nginx -s reload` achieve zero downtime?** Master validates config, spawns **new workers** with new config, sends `SIGQUIT` to **old workers** which finish active requests gracefully then exit.
2. **Why forward `X-Forwarded-For` and `X-Forwarded-Proto`?** Otherwise the backend sees every request coming from Nginx's IP over plaintext `http://` (breaking logs, rate limits, secure cookies, and OAuth redirects!).
3. **`proxy_pass http://backend;` vs `proxy_pass http://backend/;` (trailing slash!)?** Trailing slash strips the matched `location` prefix (e.g., `/api/v1` → `/v1`); no slash preserves `/api/v1`.
4. **Why set `proxy_http_version 1.1; proxy_set_header Connection "";`?** Nginx defaults to HTTP/1.0 upstream (`Connection: close`) — enabling HTTP/1.1 + clearing `Connection` activates the `keepalive 32;` pool, preventing `TIME_WAIT` port exhaustion!
5. **`limit_req` returns `503` by default — what should you change?** Set **`limit_req_status 429;`** (Too Many Requests) so callers & CDNs know it's rate-limiting, not an outage.
