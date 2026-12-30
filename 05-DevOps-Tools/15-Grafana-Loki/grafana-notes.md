# Grafana & Loki (Dashboards, LogQL & Low-Cost Logging) — Deep SRE Field Manual

> **Week:** `W37` · **Domain:** 3-Pillar Observability / Log Aggregation, Unified Correlation & Dashboards-as-Code

## 1. Plain-English Definition
**Grafana** is a unified visualization and alerting UI that queries **metrics** (Prometheus/Mimir), **logs** (Loki/CloudWatch/Elasticsearch), and **traces** (Jaeger/Tempo) side-by-side through pluggable data sources. **Grafana Loki** is a horizontally scalable, multi-tenant **log aggregation system** inspired by Prometheus: instead of building expensive full-text inverted indexes of every word inside every log line, Loki indexes **only tiny stream labels** (`{namespace, app, env}`), compresses raw chunks (`gzip`/`zstd`), and stores them cheaply in **S3 / Azure Blob**.

## 2. Real-World Analogy
Think of **Elasticsearch** as a library that builds a **massive concordance indexing every single word on every page of every book** (blazingly fast word search, huge RAM/disk bill!). **Loki** is a library that indexes **only the book-spine labels** (`dept=payments, shelf=prod`) — when you search an error, Loki opens just those few books and scans them in parallel right off cheap warehouse shelves (**S3**), cutting cost by **5–10×**!

## 3. Visual Architecture
![Grafana + Loki Low-Cost Log Aggregation Stack](images/grafana-loki-stack.png)

## 4. Deep Internals & Exact Numbers
| Component | Port / Default | Key Architectural Fact |
|-----------|---------------|------------------------|
| **Grafana UI** | `3000` | Stateless UI backed by Postgres/SQLite (always **Postgres** for HA!) |
| **Loki Gateway / API** | `3100` | Modes: **Monolithic** (small `<20 GB/day`), **Simple Scalable** (`20–500 GB/day`), **Microservices** (`>500 GB/day`) |
| **Log Collector** | DaemonSet | **Grafana Alloy** (current standard! Promtail reached **EOL in 2026**) or **Fluent Bit** |
| **Chunk Compression** | `snappy`/`gzip`/`zstd` | Raw text compresses **`~8–10×`** (`100 GB` raw logs ≈ `10–12 GB` in S3!) |
| **Index Store** | **TSDB Index** (v13) | Stored natively in S3/Blob alongside chunks (no Cassandra/DynamoDB needed!) |
| **Retention** | Compactor service | Enforces per-tenant retention (`limits_config.retention_period: 30d`) |

**Loki vs Elasticsearch / OpenSearch Trade-Offs:**

| Dimension | Grafana Loki | Elasticsearch / OpenSearch |
|-----------|-------------|----------------------------|
| **Indexed data** | **Stream labels only** (tiny!) | Full-text inverted index of **every token** |
| **Storage & RAM cost** | **Very low** (S3 + small RAM) | **High** (NVMe SSDs + huge JVM heap) |
| **Exact ad-hoc search (wide 30d)** | Slower unless narrowed by labels/time | Faster across giant unstructured searches |
| **Multi-cloud Ops** | Simple (stateless S3!) | Complex shard rebalancing / split-brain |
| **Best fit** | K8s/Cloud-native SRE logs + Prom correlation | SIEM / compliance forensics / product search |

## 5. Worked Math & Cost Comparison
1. **Loki vs Elasticsearch Monthly Storage Cost (`100 GB/day` raw logs, `30-day` retention):**
   - Total raw ingest: `100 GB × 30 = 3,000 GB (3 TB)` raw logs.
   - **Loki (S3 Standard w/ 8× compression):** `3,000 / 8 = 375 GB × $0.023/GB ≈ $8.63/mo` storage (+ modest compute for ingester/querier ≈ `$150–$250/mo` total!).
   - **Elasticsearch (3-node HA + 1 replica, NVMe EBS `gp3`):** `3 TB × 2 (replica) ≈ 6 TB` indexed SSD + `3× r6i.2xlarge` ≈ **`$1,400–$2,200/mo`!**
2. **Label Cardinality Trap in Loki:** Never label `{pod_ip}`, `{user_id}`, or `{request_id}`! `10` apps × `3` envs × `2` levels = **`60` streams** (healthy!). Adding `100,000` unique `user_id`s explodes Loki into `6,000,000` tiny uncompressible chunks — crushing ingestion and S3 API bills!

## 6. Runnable LogQL Queries, Derived Fields & Alloy Snippet
**Top 5 Daily Production LogQL Queries (Fastest Execution Order!):**
```logql
# 1. Stream selector FIRST -> line filter SECOND -> JSON parse LAST!
{namespace="prod", app="payments"} |= "timeout" | json | status >= 500

# 2. Extract metrics FROM logs (error rate/sec per service!)
sum by (app) (rate({namespace="prod"} |= "ERROR" [5m]))

# 3. Exclude noisy health checks BEFORE parsing JSON (saves 80% CPU!)
{namespace="prod", app="nginx"} != "/healthz" != "/readyz" | logfmt | status >= 500

# 4. Compute p95 latency from structured JSON log field `latency_ms`
quantile_over_time(0.95, {namespace="prod", app="orders"} | json | unwrap latency_ms [5m])

# 5. Format clean incident triage output
{namespace="prod", app="payments"} | json | level="error" | line_format "{{.ts}} trace={{.trace_id}} err={{.msg}}"
```

**Grafana Derived Field (1-Click Jump from Log Line → Jaeger/Tempo Trace!):**
```yaml
# Inside Grafana Loki datasource provisioning YAML:
derivedFields:
  - datasourceUid: tempo
    matcherRegex: '"trace_id":"([a-f0-9]+)"'
    name: TraceID
    url: "${__value.raw}"
```

**Dashboard-as-Code Provisioning (Kubernetes ConfigMap Sidecar):**
```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: payments-red-dashboard
  namespace: monitoring
  labels:
    grafana_dashboard: "1"     # Picked up automatically by Grafana sidecar!
data:
  payments-red.json: |
    { "title": "Payments RED Overview", "uid": "pay-red-v1", "panels": [] }
```

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Deploy Loki **Simple Scalable** mode on EKS backed by **S3** (`IRSA` least-privilege bucket policy); alternative: **CloudWatch Logs** + Logs Insights (expensive at high ingest!) or **Amazon Managed Grafana**.
- **Azure:** AKS + Loki backed by **Azure Blob Storage** (`Workload Identity`); alternative: **Azure Monitor Logs / Log Analytics** (KQL).
- **OpenShift:** Red Hat **OpenShift Logging** (Vector collector + **LokiStack Operator** backed by S3/ODF) — replaces legacy EFK/Elasticsearch stack!

## 8. Security, HA & Cost Notes
- **Multi-tenancy:** Pass `X-Scope-OrgID: <tenant>` header in Loki (`auth_enabled: true`) so Team A cannot read Team B's sensitive logs.
- **PII Scrubbing:** Drop/mask passwords, `Authorization: Bearer ...`, SSNs, and credit cards *at the collector* (**Grafana Alloy** / Fluent Bit regex stage) before logs ever hit S3!
- **FinOps:** Set `max_line_size: 256KB`, drop `/healthz` 200 OK access logs at the collector (often **`30–50%` of total log volume!**), and apply **S3 Lifecycle Rules** to transition chunks > 30d to S3 Glacier Instant Retrieval.
- **Grafana HA:** Use external **PostgreSQL** (`[database] type = postgres`) and enable **SSO/OIDC** (Entra ID / Okta) — never share a single `admin` login!

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Loki Ingest Drops With `429 Too Many Requests` / `maximum active stream limit exceeded`
- **Symptom:** App logs suddenly stop appearing in Grafana during traffic burst; Alloy logs show `HTTP 429`.
- **Triage:** Check Loki metrics (`loki_ingester_memory_streams`) and query which stream label exploded.
- **Root Cause:** Developer added `request_id` or `filename` as a **Loki label** instead of leaving it inside the JSON log body, exceeding `max_streams_per_user` (default `5,000`).
- **Fix:** Strip the dynamic label in Grafana Alloy/Fluent Bit (`stage.label_drop` / remove label mapping) and restart collector; raise `per_stream_rate_limit` temporarily only if burst is legitimate.
- **Prevention:** Restrict allowed Loki labels strictly to `{cluster, namespace, app, container, env}` in collector config and alert on `loki_discarded_samples_total > 0`.

### Incident 2: LogQL Query Times Out (`504`) Across 7 Days
- **Symptom:** On-call engineer searches `{namespace="prod"} | json |= "Connection refused"` over `7d` and Grafana freezes/times out.
- **Triage:** Notice the query put **`| json` *before* `|= "Connection refused"`** — forcing Loki to JSON-parse billions of irrelevant lines!
- **Root Cause:** Inverted LogQL pipeline order + missing `app` label selector + single-node query frontend without caching.
- **Fix:** Narrow `{namespace="prod", app="payments"} |= "Connection refused" | json` (raw string match filters 99.9% of bytes in Go *before* JSON parsing!).
- **Prevention:** Train team on LogQL order (*labels → line filter → parser → formatted output*), add `query_split_interval: 15m` + Memcached chunk cache.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why is Loki dramatically cheaper than Elasticsearch for Kubernetes logs?**
   Elasticsearch tokenizes and indexes *every word* of every log line into massive inverted indexes requiring fast NVMe disks and large JVM heaps (typically doubling storage with replicas). Loki borrows Prometheus's philosophy: it indexes **only low-cardinality stream labels** (`{namespace, app, env}`), compresses raw chunks ~8–10× (`gzip`/`zstd`), and writes them directly to cheap **S3/Azure Blob** object storage — slashing storage & ops cost by **5–10×**.
2. **What is the difference between a Loki label and a JSON field inside the log body?**
   A **label** is indexed in memory and creates a separate compressed log stream — it must always be **low-cardinality** (`env`, `namespace`, `app`). Dynamic values (`user_id`, `trace_id`, `order_id`, `status_code`) belong inside the **structured JSON log body**, parsed cleanly at *query time* via `| json`. Promoting high-cardinality fields to labels crashes Loki with stream-explosion `429` errors.
3. **Why does LogQL filter order (`|= "err" | json` vs `| json |= "err"`) matter so much?**
   `|= "err"` performs a blazing-fast raw byte/substring scan across compressed chunks, discarding 99%+ of non-matching lines immediately. Placing `| json` *first* forces Loki to allocate structs and parse JSON for **every single log line** — even lines that don't contain `"err"` — driving CPU usage up 10–50× and triggering query timeouts.
4. **How do you correlate Metrics → Logs → Traces seamlessly inside Grafana?**
   Instrument apps with **OpenTelemetry** so structured JSON logs include `trace_id` and Prometheus histograms emit **Exemplars** carrying `trace_id`. In Grafana, clicking an Exemplar dot on a latency spike jumps directly to the matching trace in **Tempo/Jaeger**, and Loki **Derived Fields** turn regex-matched `trace_id` values in log lines into clickable links straight to that exact trace waterfall!
5. **Why shouldn't you build Grafana dashboards purely by clicking in the UI?**
   Manual UI ("ClickOps") dashboards lack version history, code review, rollback, and disaster recovery — one accidental overwrite or lost SQLite volume erases months of work. Store dashboard JSON in **Git**, provision via **ConfigMaps** (`grafana_dashboard: "1"` sidecar) or Terraform (`grafana_dashboard` resource), and deploy identically across dev/staging/prod.
6. **What replaced Promtail in the modern Grafana stack?**
   **Grafana Alloy** (OpenTelemetry Collector distribution with Grafana's River/Alloy config syntax) replaced **Promtail** (EOL 2026). Deploying one Alloy DaemonSet handles **logs (Loki), metrics (Prometheus), and traces (Tempo/OTLP)** cleanly in a single agent instead of juggling 3 separate daemons per node!
