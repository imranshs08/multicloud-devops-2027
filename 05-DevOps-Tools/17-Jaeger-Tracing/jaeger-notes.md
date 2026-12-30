# Jaeger (Distributed Tracing, Span Waterfalls & Tempo) — Deep SRE Field Manual

> **Week:** `W38` · **Domain:** 3-Pillar Observability / Microservice Latency Root-Cause, Critical Path & Trace Backends

## 1. Plain-English Definition
**Jaeger** is an open-source, CNCF-graduated **distributed tracing backend and UI** that ingests OpenTelemetry (`OTLP`) spans, reconstructs end-to-end request trees (**Traces**), and renders interactive **Gantt waterfall timelines** showing exact millisecond timing, parent/child dependencies, error tags, and database bottlenecks across dozens of microservices.

## 2. Real-World Analogy
Think of **metrics** as a car dashboard warning light (`Engine Hot!`), **logs** as the mechanic's text diary (`Valve 3 stuck`), and **Jaeger traces** as a **FedEx package barcode scan history**: one **Trace ID** tracks a single user click from browser → API Gateway → Auth → Orders → Postgres → Redis, showing the *exact warehouse* where it sat stuck for `965 ms`!

## 3. Visual Architecture
![Jaeger Distributed Tracing Waterfall](images/jaeger-trace-waterfall.png)

## 4. Deep Internals & Exact Numbers
| Term | Exact Definition | Key Spec / Size |
|------|-----------------|-----------------|
| **Trace** | Complete end-to-end journey of 1 user request | Identified by 128-bit **`trace_id`** (32 hex chars) |
| **Span** | Single timed operation (HTTP call, SQL query, RPC) | 64-bit **`span_id`** (16 hex chars) + `parent_span_id`, start/end, status |
| **Root Span** | First span creating the trace (`parent_span_id = null`) | Usually API Gateway / Ingress / frontend BFF |
| **Critical Path** | Longest non-overlapping chain of spans driving total latency | Fix spans **on** the critical path first (parallel async work doesn't speed up total!) |
| **Jaeger v2** | Built natively on the **OpenTelemetry Collector** framework! | Speaks **OTLP (`:4317/:4318`)** natively — legacy Jaeger Thrift deprecated |
| **Jaeger UI Port** | TCP **`16686`** | Interactive trace search, waterfall, DAG service map, diff view! |

**Jaeger Storage Backends Compared (Plus Grafana Tempo):**

| Backend | Scale & Retention | Cost & Trade-Off |
|---------|-------------------|------------------|
| **In-Memory (`all-in-one`)** | Local dev / laptops ONLY | **Zero persistence** — loses all traces on pod restart! |
| **Elasticsearch / OpenSearch** | Medium–Large searchable | Fast tag search (`error=true`, `user.tier=vip`), **high SSD/RAM cost** |
| **Cassandra / ScyllaDB** | Very high write throughput | Huge ops complexity; limited ad-hoc tag search |
| **Grafana Tempo (S3/Blob)** | Cloud-native massive scale | **10× cheaper!** Store traces on S3; query by `trace_id` via Loki/Exemplars + TraceQL |

## 5. Worked Math & Bottleneck Diagnosis
1. **Waterfall Latency Attribution (from diagram above):**
   - `POST /checkout` Root Span total = **`1,240 ms`**.
   - `auth-svc` = `60 ms` (`4.8%`) · `postgres SELECT orders` = **`965 ms` (`77.8%`)** · `redis cache.invalidate` = `55 ms` (`4.4%`) · network/serialization overhead = `160 ms` (`12.9%`).
   - Optimizing `auth-svc` by 50% saves only `30 ms` (`2.4%`!). Adding a composite DB index cutting Postgres from `965 ms → 15 ms` drops total checkout latency **`1,240 ms → 290 ms` (`76.6%` faster!)**.
2. **Trace Storage Sizing:** `50 req/sec` × `10%` sampled = `5 traces/sec` (`432k/day`) × `15 KB/trace` = **`6.48 GB/day`** → `~195 GB/mo` raw (`~65 GB/mo` compressed in S3 Tempo, or `~400 GB` w/ replica in OpenSearch!).
3. **N+1 Query Pattern Detection:** When a single `GET /feed` waterfall shows **`84` sequential identical `SELECT * FROM users WHERE id=?` spans** (`3 ms` each = `252 ms`), you spot an ORM N+1 bug in 5 seconds — impossible to see cleanly in CPU/RAM graphs!

## 6. Runnable Local Jaeger All-in-One + Python OTel Span Example
**Spin up Jaeger v2 locally in 1 command (zero cost, OTLP ready!):**
```bash
docker run -d --name jaeger \
  -p 16686:16686 \
  -p 4317:4317 \
  -p 4318:4318 \
  jaegertracing/jaeger:latest
# Open UI: http://localhost:16686
```

**Manual Custom Span + Error Recording + Log Correlation (Python OTel):**
```python
from opentelemetry import trace
from opentelemetry.trace import Status, StatusCode

tracer = trace.get_tracer("payments-api")

def charge_card(order_id: str, amount_cents: int) -> None:
    with tracer.start_as_current_span("payments.charge_card") as span:
        span.set_attribute("order.id", order_id)
        span.set_attribute("payment.amount_cents", amount_cents)
        span_ctx = span.get_span_context()
        trace_id_hex = format(span_ctx.trace_id, "032x")  # Inject into JSON logs!
        try:
            # call external Stripe/gateway API here
            pass
        except TimeoutError as exc:
            span.record_exception(exc)
            span.set_status(Status(StatusCode.ERROR, "gateway timeout"))
            raise
```

**Quick Verification Check:**
```bash
curl -s http://localhost:16686/api/services | jq .
# Expected: {"data":["payments-api","jaeger-all-in-one"], ...}
```

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Native **AWS X-Ray** (or **Jaeger / Tempo** on EKS backed by OpenSearch/S3) fed via **ADOT** Collector.
- **Azure:** **Azure Monitor Application Insights** Transaction Diagnostics & App Map fed via OTLP.
- **OpenShift:** **Red Hat OpenShift Distributed Tracing Platform** (migrating from Jaeger to **Tempo Operator** backed by S3/MinIO + OpenShift Console Tracing UI).

## 8. Security, HA & Cost Notes
- **Never store secrets/PII in span attributes** (`set_attribute("http.request.body", ...)` leaks passwords!). Scrub at OTel Collector.
- **Never run `all-in-one` in production** (single replica, in-memory store, drops everything on restart).
- **FinOps:** Pair **OTel Tail Sampling** (`100% errors + slow + 1–2% healthy`) with **S3-backed storage (Tempo)** to keep tracing bills predictable at massive RPS.
- **Expose UI (`:16686`) behind OIDC/SSO** — traces reveal internal topology, SQL query shapes, and service names.

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Checkout p99 Spiked From `180 ms` to `4.2 s` — CPU & RAM Both Normal!
- **Symptom:** Alerts fire for checkout latency p99 > 2s; yet EKS node CPU is `28%`, RAM `45%`, and pod error logs are empty.
- **Triage:** Jump from Grafana latency histogram Exemplar straight into **Jaeger waterfall** for a `4.2 s` trace.
- **Root Cause:** Waterfall shows `120` sequential `GET inventory?sku=...` spans (`32 ms` each) after a developer refactored batch fetch into a `for` loop (**N+1 RPC fan-out!**).
- **Fix:** Restore single bulk `POST /inventory/batch` endpoint (120 spans → 1 span, latency drops `4.2 s → 210 ms`).
- **Prevention:** Add Jaeger trace-span-count budget test in staging (`assert total_spans < 15`) + service dependency review.

### Incident 2: Distributed Trace Ends Abruptly at Kafka / SQS Worker Boundary
- **Symptom:** API Gateway + Orders spans connect perfectly, then background Fulfillment worker shows up as a *separate unrelated trace*.
- **Triage:** Inspect message producer/consumer headers — `traceparent` was stripped when serializing the Kafka/SQS JSON payload.
- **Root Cause:** Async messaging middleware doesn't propagate HTTP headers automatically; trace context must be injected into **message metadata/headers** on publish and extracted on consume!
- **Fix:** Use OTel Kafka/Boto3 SQS instrumentation (`TraceContextTextMapPropagator().inject(headers)` / `.extract(headers)`).
- **Prevention:** Add end-to-end integration test verifying `producer.trace_id == consumer.trace_id` across async queues.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **When do you need Distributed Tracing if you already have Prometheus metrics and Loki logs?**
   Metrics tell you **something is slow** (`p99 = 4s`) and logs tell you **what one service printed** (`timeout`). Only **distributed tracing** reveals *across microservice hops* which exact dependency, SQL query, retry loop, or N+1 fan-out sits on the **critical path** — slashing Mean Time to Resolution (MTTR) from hours of grep guesswork to 30 seconds!
2. **What is the difference between a Trace, a Span, and a Critical Path?**
   A **Trace** represents one complete user request across all services (sharing one 128-bit `trace_id`). A **Span** is one timed unit of work inside that trace (an RPC call, DB query, or function) linked via `parent_span_id`. The **Critical Path** is the longest dependent sequence of spans that actually determines total end-to-end latency — speeding up off-path async spans does not reduce user-perceived latency.
3. **Why did Jaeger v2 rebuild on top of the OpenTelemetry Collector?**
   Previously, teams maintained redundant pipelines: Jaeger agents/collectors speaking legacy Thrift alongside separate OTel Collectors speaking OTLP. Jaeger v2 adopts the **OTel Collector** directly as its core engine, eliminating legacy protocol duplication, natively supporting **OTLP (`:4317/:4318`)**, and unlocking OTel processors (tail sampling, PII scrubbing, batching) directly in Jaeger.
4. **How does Grafana Tempo differ from Jaeger + Elasticsearch?**
   Jaeger + Elasticsearch indexes span tags fully in RAM/NVMe for fast multi-tag ad-hoc search, which becomes expensive at high RPS. **Grafana Tempo** stores compressed traces directly in cheap **S3/Azure Blob** with minimal indexing — trading slightly heavier ad-hoc scans for **~10× lower cost**, pairing seamlessly with **Prometheus Exemplars** and **Loki Derived Fields** to look up exact `trace_id`s instantly!
5. **What causes broken "disconnected" traces across microservices?**
   Three common culprits: (1) an internal HTTP client/proxy (or API Gateway) **dropping the `traceparent` header**, (2) **async queues** (Kafka, RabbitMQ, SQS) not injecting/extracting trace context in message headers, or (3) **multi-replica tail sampling** without consistent `traceID` load balancing splitting spans across gateways.
6. **How do you use Jaeger's "Trace Comparison / Diff" view during an incident?**
   Select one fast baseline trace (`180 ms`) and one slow incident trace (`3.2 s`) of the same endpoint and click **Compare**. Jaeger highlights *added* spans (unexpected retry loops, cache misses, extra DB calls) in green/red side-by-side — surfacing regressions instantly without reading a single line of app logs!
