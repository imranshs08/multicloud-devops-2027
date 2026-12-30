# OpenTelemetry (OTel Collector, OTLP & Sampling) — Deep SRE Field Manual

> **Week:** `W38` · **Domain:** 3-Pillar Observability / Vendor-Neutral Instrumentation, Context Propagation & Cost Control

## 1. Plain-English Definition
**OpenTelemetry (OTel)** is the CNCF standard and unified SDK/collector ecosystem for generating, collecting, transforming, and exporting **all three telemetry signals — Traces, Metrics, and Logs** — using the vendor-neutral **OTLP** protocol (`gRPC :4317`, `HTTP :4318`) and the **W3C `traceparent`** HTTP context header. Instrument your code *once* with OTel, send telemetry to the **OTel Collector**, and route it to Prometheus, Loki, Jaeger, Tempo, Datadog, or CloudWatch with zero code changes!

## 2. Real-World Analogy
OpenTelemetry is **USB-C for observability**: before USB-C, every phone brand needed its own proprietary charger (Datadog agent, New Relic SDK, Jaeger client). Now every app plugs into **one standard OTLP cable**, and the **OTel Collector** is a smart power strip that filters, batches, scrubs PII, and delivers signals to any vendor backend you pick!

## 3. Visual Architecture
![OpenTelemetry Collector Pipeline](images/otel-collector-pipeline.png)

## 4. Deep Internals & Exact Numbers
| Signal / Port | Standard | Exact Spec |
|---------------|----------|------------|
| **OTLP / gRPC** | TCP `:4317` | Preferred high-throughput binary protocol (HTTP/2 multiplexing) |
| **OTLP / HTTP** | TCP `:4318` | JSON/Protobuf (`POST /v1/traces`, `/v1/metrics`, `/v1/logs`) — proxy-friendly! |
| **Collector Health** | TCP `:13133` | `health_check` extension for K8s liveness/readiness probes |
| **Self-Metrics** | TCP `:8888` | Prometheus metrics about Collector drops, queue size & memory |
| **Context Header** | W3C `traceparent` | `00-<32-hex trace_id>-<16-hex parent_span_id>-<2-hex flags>` |
| **Sampling Flag** | `01` vs `00` | `01` = sampled (store trace); `00` = unsampled (still propagate ID!) |

**Collector Deployment Patterns:**
- **Agent Mode (DaemonSet / Sidecar):** Lightweight collector per node/pod receiving local OTLP, adding K8s metadata (`k8sattributes`), scrubbing PII, and batching out.
- **Gateway Mode (Deployment / StatefulSet):** Central scalable fleet required for **tail-based sampling** (must route *all* spans of a single `trace_id` to the *same* gateway pod using `loadbalancing` exporter!).

**Head Sampling vs Tail Sampling:**

| Strategy | Decision Made When? | Pros | Cons |
|----------|--------------------|------|------|
| **Head Sampling** | At root span start (e.g., `5%` random) | Tiny RAM, stateless, simple | **Drops 95% of rare `500` errors & p99 spikes!** |
| **Tail Sampling** | After trace finishes (wait `10–30s` in Gateway) | **Keeps 100% of errors + slow spans + 1% healthy!** | Stateful (needs load-balancing by `trace_id` + extra RAM!) |

## 5. Worked Math & Scenarios
1. **Tail Sampling Storage Savings:** A high-traffic API processes **`1,000 req/sec`** (`86.4M` traces/day), average `12 KB/trace` = **`1.04 TB/day`** raw traces!
   - Error rate = `0.2%`, slow (`>1s`) rate = `0.3%`, healthy baseline sampled = `1%`.
   - Kept traces: `0.2% + 0.3% + 1.0% = 1.5%` → **`15.6 GB/day`** (a **`98.5%` cost reduction** while capturing **100%** of every production bug!).
2. **Gateway Memory Sizing for Tail Sampling:** If `decision_wait = 10s` at `1,000 traces/sec × 12 KB/trace`, in-flight buffer holds `10 × 1,000 × 12 KB = 120 MB` minimum → add `5×` spike/overhead headroom = **`~1–2 GiB` per gateway pod** (set `memory_limiter` at `80%`!).
3. **Why `memory_limiter` MUST Be First Processor:** Without `memory_limiter` leading the pipeline, a traffic burst fills Collector heap before `batch` flushes, causing instant `OOMKilled` and total telemetry blackout.

## 6. Runnable OTel Collector YAML + Python Zero-Code Auto-Instrumentation
**`otel-collector-config.yaml` (Production Gateway w/ Memory Limiter, Tail Sampling & PII Scrub!):**
```yaml
receivers:
  otlp:
    protocols:
      grpc: { endpoint: 0.0.0.0:4317 }
      http: { endpoint: 0.0.0.0:4318 }

processors:
  memory_limiter:                       # MUST be FIRST processor!
    check_interval: 1s
    limit_mib: 1536
    spike_limit_mib: 384
  attributes/scrub_pii:                 # Strip sensitive headers before leaving cluster!
    actions:
      - key: http.request.header.authorization
        action: delete
      - key: user.email
        action: hash
  tail_sampling:
    decision_wait: 10s
    num_traces: 50000
    policies:
      - name: always-errors
        type: status_code
        status_code: { status_codes: [ERROR] }
      - name: slow-traces
        type: latency
        latency: { threshold_ms: 1500 }
      - name: baseline-sample
        type: probabilistic
        probabilistic: { sampling_percentage: 2 }
  batch:                                # MUST be LAST processor!
    send_batch_size: 1024
    timeout: 5s

exporters:
  otlp/tempo:
    endpoint: tempo-distributor.monitoring.svc:4317
    tls: { insecure: true }             # Use mTLS in zero-trust meshes!

extensions:
  health_check: { endpoint: 0.0.0.0:13133 }

service:
  extensions: [health_check]
  pipelines:
    traces:
      receivers: [otlp]
      processors: [memory_limiter, attributes/scrub_pii, tail_sampling, batch]
      exporters: [otlp/tempo]
```

**Python App — Zero-Code Auto-Instrumentation (5 Seconds!):**
```bash
pip install opentelemetry-distro opentelemetry-exporter-otlp
opentelemetry-bootstrap -a install
OTEL_SERVICE_NAME=payments-api \
OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector.monitoring.svc:4317 \
opentelemetry-instrument gunicorn --bind 0.0.0.0:8000 --workers 2 app:app
```
*Watch gotcha:* For Kubernetes apps, the **OpenTelemetry Operator** injects auto-instrumentation automatically via a single pod annotation (`instrumentation.opentelemetry.io/inject-python: "true"`) — zero Dockerfile changes!

## 7. Multi-Cloud & SRE Bridge
- **AWS:** **ADOT (AWS Distro for OpenTelemetry)** sends OTLP cleanly to **AWS X-Ray**, **CloudWatch**, and **Amazon Managed Prometheus (AMP)**.
- **Azure:** Azure Monitor OpenTelemetry Distro sends OTLP directly to **Application Insights / Azure Monitor** (legacy proprietary SDKs deprecated!).
- **OpenShift:** **Red Hat Build of OpenTelemetry** Operator deploys Collectors + auto-instrumentation feeding **TempoStack** + **Cluster Monitoring**.

## 8. Security, HA & Cost Notes
- **Scrub secrets/PII in Collector** (`attributes` / `redaction` processors) — developers accidentally log SQL bind params, JWTs, or credit cards inside span attributes!
- **Disable `debug` exporter in prod** (floods container stdout and spikes Loki costs).
- **Monitor the monitor:** Alert on `otelcol_exporter_send_failed_spans > 0` and `otelcol_processor_refused_spans > 0` (silent dropped traces mean blind incidents!).

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Broken Traces Split Into Unrelated Orphan Spans After Tail Sampling Enabled!
- **Symptom:** After scaling OTel Gateway from `1` replica to `4` replicas behind a normal Kubernetes `Service`, Jaeger/Tempo shows broken half-traces with missing parent/root spans!
- **Triage:** Check gateway architecture — standard Round-Robin `ClusterIP` spreads spans of the *same* `trace_id` randomly across all 4 pods.
- **Root Cause:** Each gateway pod saw only 25% of spans for a trace, making tail-sampling decisions inconsistent and shattering trace trees.
- **Fix:** Insert a stateless **OTel Agent/Router layer** in front using the **`loadbalancing` exporter** (`routing_key: traceID`) so *100% of spans sharing a `trace_id`* hash consistently to the same gateway pod!
- **Prevention:** Always include consistent `traceID` routing in Terraform/Helm modules whenever `tail_sampling` replicas `> 1`.

### Incident 2: OTel Collector Silently Dropped 40% of Spans During Peak Sale
- **Symptom:** Dashboards looked suspiciously healthy during Black Friday peak; later postmortem noticed huge gaps in trace history.
- **Triage:** Query `rate(otelcol_processor_refused_spans[5m])` → spiking wildly; pod memory pinned right at `limit_mib`.
- **Root Cause:** `memory_limiter` triggered backpressure correctly (preventing OOM), **but** Collector had no horizontal scaling and exporter `sending_queue` was tiny.
- **Fix:** Scale gateway replicas horizontally (HPA on CPU/RAM), increase `sending_queue.queue_size`, and lower healthy probabilistic sample rate (`2% → 0.5%`).
- **Prevention:** Add critical alert on `rate(otelcol_processor_refused_spans[5m]) > 0` and load-test Collector at 3× peak RPS.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why has OpenTelemetry become the universal standard over vendor-specific agents?**
   Vendor SDKs lock application code to one SaaS contract — migrating from Datadog to Grafana Tempo would require rewriting instrumentation across 100 microservices. OpenTelemetry standardizes APIs, SDKs, wire protocol (**OTLP**), and **W3C `traceparent`** context propagation in one CNCF-neutral layer. Switching or dual-writing backends becomes a **5-line Collector YAML edit** with zero app rebuilds.
2. **Head-based vs Tail-based sampling — which should you run in production?**
   **Head-based sampling** decides at span creation (e.g., 5% random) — cheap and stateless, but tragically discards **95% of rare `500` errors and p99 latency spikes**. **Tail-based sampling** buffers completed traces in the Collector Gateway and retains **100% of errors + 100% of slow traces** plus a tiny baseline (1–2%) of healthy traffic — cutting storage costs by 95%+ without ever losing an incident trace!
3. **Why does multi-replica tail sampling require the `loadbalancing` exporter?**
   A single distributed trace generates spans across many microservices arriving over several seconds. Standard round-robin Kubernetes Services scatter those spans randomly across multiple gateway pods, preventing any one pod from seeing the full trace error status or duration. The `loadbalancing` exporter deterministically hashes by **`traceID`**, guaranteeing every span of a trace lands on the exact same gateway replica.
4. **Why must `memory_limiter` be FIRST and `batch` be LAST in the Collector processor chain?**
   `memory_limiter` inspects live heap usage immediately upon intake and applies backpressure before expensive decoding/buffering processors can trigger an `OOMKilled` crash. `batch` belongs at the end so all filtering, scrubbing, and sampling finishes *before* grouping surviving telemetry into compressed network payloads (cutting exporter RPC overhead dramatically).
5. **What is inside the W3C `traceparent` header?**
   Format: `00-<32-hex trace_id>-<16-hex parent_span_id>-<2-hex trace_flags>`. Version (`00`), globally unique request `trace_id`, caller's `span_id` (becomes child's `parent_span_id`), and flags (`01` = sampled). HTTP frameworks, gRPC, and Kafka headers pass this string automatically so distributed traces link seamlessly across services.
6. **What is the risk of leaving `OTel` auto-instrumentation completely unconfigured regarding privacy?**
   Auto-instrumentation can capture full database statements, HTTP query strings, or headers containing emails, session tokens, or API keys. Production Collectors should run **`attributes`/`transform`/`redaction` processors** to strip `Authorization`, `Cookie`, and PII fields before exporting externally, and disable payload body capture unless explicitly approved.
