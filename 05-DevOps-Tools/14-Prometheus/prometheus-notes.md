# Prometheus (Metrics, TSDB, PromQL & Alertmanager) — Deep SRE Field Manual

> **Week:** `W36` · **Domain:** 3-Pillar Observability / Pull-Based Metrics, PromQL, SLO Burn-Rate Alerting

## 1. Plain-English Definition
**Prometheus** is an open-source, **pull-based** time-series monitoring system and alerting engine (CNCF graduated). Every scrape interval (default `15s`), Prometheus discovers targets dynamically (Kubernetes pods, EC2 tags, static endpoints), pulls plain-text OpenMetrics from `/metrics`, stores compressed `(metric_name{labels}, timestamp, float64)` samples in a local **TSDB**, evaluates **PromQL** recording/alerting rules, and forwards firing alerts to **Alertmanager** for grouping, deduplication, inhibition, and paging.

## 2. Real-World Analogy
Think of Prometheus as a **hospital nurse doing rounds every 15 seconds with a clipboard** (pull model!): the nurse walks up to every bed (`/metrics`) and writes down pulse and blood pressure. If a patient's monitor disconnects, the nurse *instantly knows* (`up == 0`) — whereas a push-only system can't easily tell whether a quiet patient is healthy or unplugged!

## 3. Visual Architecture
![Prometheus Pull-Based Metrics & Alertmanager Pipeline](images/prometheus-pull-tsdb.png)

## 4. Deep Internals & Exact Numbers
| Concept | Default / Exact Number | Operational Impact |
|---------|------------------------|--------------------|
| **Ports** | `9090` (Prom), `9093` (AM), `9100` (node_exporter) | Expose internally only (Ingress w/ OIDC auth!) |
| **Scrape Interval** | `15s` (typical `15s–60s`) | Lower interval = sharper spikes + `4×` storage/CPU |
| **TSDB Blocks** | **2-hour** chunks + **WAL** (Write-Ahead Log) | Uncompressed active head sits in RAM until flushed! |
| **Bytes per Sample** | **`~1.5–2 bytes`** compressed on disk | In RAM: **`~3–5 KB` per active time series** (head chunk + index!) |
| **Local Retention** | `15d` default (`--storage.tsdb.retention.time`) | Use **Thanos / Grafana Mimir** on S3 for 1yr+ retention & HA! |
| **Cardinality Limit** | Safe `< 1M–3M` active series per pod | `user_id` or raw URL IDs in labels = instant **OOMKilled!** |

**The 4 Metric Types (Must Know Cold!):**
1. **Counter:** Only goes **up** (or resets to `0` on restart) — e.g., `http_requests_total`. Always wrap with **`rate()`** or **`increase()`**!
2. **Gauge:** Goes **up and down** — e.g., `node_memory_MemAvailable_bytes`, queue depth, temperature.
3. **Histogram:** Counts samples into configurable cumulative `_bucket{le="..."}` bins + `_sum` + `_count`. **Aggregatable across pods** using `histogram_quantile(0.99, sum by (le) (rate(..._bucket[5m])))`!
4. **Summary:** Computes client-side quantiles (`0.5, 0.9, 0.99`) inside each pod — **cannot** be averaged mathematically across replicas!

**RED vs USE Method:**
- **RED (Services/APIs):** **R**ate (req/s), **E**rrors (5xx %), **D**uration (p95/p99 latency).
- **USE (Hardware/Nodes):** **U**tilization (%), **S**aturation (run queue / I/O wait), **E**rrors (NIC drops / ECC).

## 5. Worked Math & Sizing Scenarios
1. **TSDB Disk & RAM Capacity Math:**
   - Cluster has `200` targets × `1,000` series/target = `200,000` active series, scraped every `15s` (`4` samples/min).
   - Samples/sec = `200,000 / 15 = 13,333 samples/sec`.
   - Disk (15 days at `2 bytes/sample`): `13,333 × 86,400 × 15 × 2 B ≈ 34.6 GB` (add `+30%` headroom for WAL/compaction → provision **`60 GB gp3`**!).
   - RAM (active head + query headroom): `200,000 × 5 KB ≈ 1.0 GB` baseline → request **`4–6 GiB`** so heavy Grafana queries don't OOM!
2. **SLO Error Budget & Burn-Rate Alerting (99.9% SLO):**
   - Monthly window (`30d` = `43,200 min`) × `0.1%` error budget = **`43.2 min`** allowed downtime/errors per month.
   - A **14.4× fast burn** consumes **`2%` of the entire monthly budget in 1 hour** (`5m` + `1h` dual window!) → page on-call immediately! Low `1×` slow burn → Slack ticket, never wake anyone at 3 AM!
3. **Histogram p99 Accuracy Note:** Always align bucket boundaries near your SLO (`le="0.05", "0.1", "0.25", "0.5", "1", "2.5"`). If your largest finite bucket is `le="0.5"`, any request taking `4s` is clamped inside `+Inf` and p99 interpolation fails!

## 6. Runnable PromQL Queries & Alerting Rule YAML
**Top 5 Daily Production PromQL Queries:**
```promql
# 1. HTTP 5xx Error Rate % (put rate() INSIDE sum()!)
100 * (
  sum(rate(http_requests_total{status=~"5.."}[5m]))
  /
  sum(rate(http_requests_total[5m]))
)

# 2. p99 Request Latency across ALL pods (aggregatable histogram!)
histogram_quantile(0.99, sum by (le, route) (rate(http_request_duration_seconds_bucket[5m])))

# 3. Real Node CPU Utilization % (exclude idle mode)
100 - (avg by (instance) (rate(node_cpu_seconds_total{mode="idle"}[5m])) * 100)

# 4. Kubernetes Pods in CrashLoopBackOff
kube_pod_container_status_waiting_reason{reason="CrashLoopBackOff"} == 1

# 5. Predict Disk Full in 24 Hours (predictive alert BEFORE outage!)
predict_linear(node_filesystem_avail_bytes{mountpoint="/"}[6h], 24 * 3600) < 0
```
*Watch flag:* Always use a **minimum 4× scrape interval** inside `rate([...])` (if `scrape_interval=15s`, use `[1m]` minimum — `[5m]` is smooth and standard!).

**PrometheusRule (Fast-Burn 99.9% SLO Alert + `for:` Anti-Flap!):**
```yaml
apiVersion: monitoring.coreos.com/v1
kind: PrometheusRule
metadata:
  name: payments-slo-alerts
  namespace: monitoring
spec:
  groups:
    - name: payments.slo
      rules:
        - alert: PaymentsHighErrorRate
          expr: |
            (sum(rate(http_requests_total{job="payments",status=~"5.."}[5m]))
             / sum(rate(http_requests_total{job="payments"}[5m]))) > 0.0144
          for: 5m
          labels:
            severity: critical
            team: payments
          annotations:
            summary: "Payments 5xx > 1.44% (14.4x SLO burn!)"
            runbook_url: "https://wiki.internal/runbooks/payments-5xx"
```

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Self-host `kube-prometheus-stack` on EKS, or use **Amazon Managed Service for Prometheus (AMP)** (scales automatically, zero TSDB management) + **ADOT** collector.
- **Azure:** **Azure Monitor Managed Service for Prometheus** integrated directly into AKS (PromQL + Azure Managed Grafana).
- **OpenShift:** OpenShift ships with built-in **Cluster Monitoring Stack** (Prometheus + Alertmanager + Thanos Querier in `openshift-monitoring`) — enable `enableUserWorkload: true` to scrape your own app namespaces!

## 8. Security, HA & Cost Notes
- **HA Architecture:** Run **2 identical Prometheus replicas** scraping the same targets (Alertmanager deduplicates identical firing alerts!) + **Thanos Sidecar** or **Grafana Mimir** shipping 2-hour TSDB blocks to **S3/Blob**.
- **Never expose `:9090` publicly** (no built-in auth/RBAC on raw Prometheus!). Put behind OIDC proxy or query exclusively through Grafana.
- **FinOps Cardinality Drop:** Use `metric_relabel_configs` (`action: drop`) to strip noisy unused metrics (`go_gc_*` or high-cardinality k8s labels) *before* TSDB ingestion — often cuts managed Prometheus/Datadog bills by **`40–60%`**!

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Prometheus Pod OOMKills Every 20 Minutes Right After App Deploy!
- **Symptom:** Grafana dashboards go blank (`No Data`); `kubectl get pod` shows `prometheus-0` looping `OOMKilled (Exit 137)`.
- **Triage:** Check Prometheus `/status` → **TSDB Status → Top 10 series count by metric name** (or check `prometheus_tsdb_head_series` spike).
- **Root Cause:** A new release added `user_id` or raw dynamic URL path (`/orders/12345`) as a Prometheus label — creating `2.5 million` new time series overnight and exhausting the `16 GiB` RAM limit!
- **Fix:** Immediately drop the offending label via `metric_relabel_configs` (`action: labeldrop` or drop metric) + restart Prometheus cleanly; ask app team to normalize route templates (`/orders/:id`).
- **Prevention:** Set `sample_limit: 10000` per scrape config, add alert on `prometheus_tsdb_head_series > 1.5e6`, and review `/metrics` diffs in PRs.

### Incident 2: PagerDuty Flooded With 140 Alerts When 1 Worker Node Died!
- **Symptom:** On-call engineer received 140 separate pages (`PodDown`, `TargetDown`, `HighLatency`, `NodeNotReady`) in 2 minutes.
- **Triage:** Inspect Alertmanager UI (`:9093`) — `group_by` missed `node`/`cluster`, and zero `inhibit_rules` existed.
- **Root Cause:** Alertmanager lacked **grouping** and **inhibition** rules linking parent node failures to child pod symptoms.
- **Fix:** Configure `route: { group_by: ['alertname', 'cluster', 'namespace'], group_wait: 30s, group_interval: 5m }` and add `inhibit_rules` muting `severity: warning` / `PodDown` when `NodeNotReady` fires for the same node.
- **Prevention:** Alert on **symptoms** (user-facing 5xx/latency) rather than raw causes, and audit alert-to-action ratio monthly (target `< 2` off-hours pages/week).

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why does `rate(sum(http_requests_total)[5m])` break while `sum(rate(http_requests_total[5m]))` works?**
   Counters reset to `0` whenever an individual pod restarts. Applying `sum()` *first* hides those individual pod resets inside an aggregate curve, causing `rate()` to miscalculate massive fake spikes or negative drops! Wrapping **`rate()` *inside* `sum()`** detects each pod's counter reset independently before summing valid per-second rates across the fleet.
2. **Why is "high cardinality" the #1 killer of Prometheus TSDB?**
   Every unique combination of `(metric_name, label1=val1, label2=val2, ...)` creates a brand-new independent time series in Prometheus's inverted index and active RAM head block. Putting unbounded values like `user_id`, `request_id`, `IP`, or un-templated URL paths in labels multiplies series count into the millions, exhausting RAM (`OOMKilled`) and crashing TSDB queries. Keep labels bounded (`env`, `service`, `method`, `status_class`) and push high-cardinality attributes into **logs (Loki)** or **traces (Tempo/Jaeger)**.
3. **Histogram vs Summary — why can't you average Summaries across pods?**
   A **Summary** computes quantiles (e.g., `p99`) inside each pod before scraping; mathematically, the average of 10 pod-level `p99` values is **not** the fleet `p99`! A **Histogram** emits cumulative bucket counts (`_bucket{le="..."}`) that sum cleanly across pods, allowing accurate cluster-wide `histogram_quantile(0.99, sum by (le) (rate(..._bucket[5m])))`.
4. **Pull vs Push monitoring — when do you actually need Pushgateway?**
   Prometheus's **pull model** gives automatic liveness detection (`up == 0`), centralizes scrape configuration, and prevents runaway apps from flooding the DB. Use **Pushgateway** *strictly* for **short-lived batch jobs / CronJobs** that exit before the next 15s scrape arrives — and remember to delete stale job metrics afterward (`PUT`/`DELETE`) because Pushgateway caches them forever until overwritten!
5. **How do you make Prometheus Highly Available with long-term retention (1+ year)?**
   Standard Prometheus stores data on a single node's local disk. For HA + long retention, run **2+ identical Prometheus instances** scraping the same targets (Alertmanager deduplicates identical alerts), and pair them with **Thanos** (Sidecar + Store Gateway + Querier + Compactor) or **Grafana Mimir** to upload 2-hour TSDB blocks to **S3/Azure Blob** and provide deduplicated global PromQL queries across years of cheap object storage.
6. **What is the difference between `rate()` and `irate()`?**
   `rate(metric[5m])` averages per-second growth smoothly over the full `5m` window — ideal for **alerting rules, capacity graphs, and slow trends**. `irate(metric[5m])` uses only the **last two samples** inside the window — ultra-responsive for spotting instantaneous micro-bursts on zoomed-in Grafana graphs, but **never use `irate()` inside alerts** because a single transient blip fires false pages!
