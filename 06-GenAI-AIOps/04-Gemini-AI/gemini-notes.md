# Google Gemini API (Long Context, Multimodal & Structured SRE) — Deep SRE Field Manual

> **Weeks:** `W39–W40` · **Domain:** GenAI & AIOps / Multimodal Diagrams, Structured JSON, Vertex AI & Failover Gateways

## 1. Plain-English Definition
**Google Gemini** is Google's natively **multimodal**, long-context LLM family accessed via the unified **`google-genai`** SDK (Google AI Studio API) or enterprise **Vertex AI**. For DevOps/SRE, Gemini's standout capabilities are **1M–2M token context windows** (large log dumps + multi-file Terraform/YAML repos), **native image/PDF understanding** (reading Grafana dashboard screenshots, architecture diagrams, PDF manuals), **context caching**, and native Pydantic **structured JSON output**.

## 2. Real-World Analogy
Think of Gemini's `1M+` token window as an **enormous war-room conference table**: instead of squinting at one tiny log snippet through a keyhole, you can spread out a 200-page incident PDF, 4 Grafana screenshots, and 30 Kubernetes YAML manifests side by side and ask *"Where do these timestamps disagree?"* — while still using **RAG** whenever you have 100s of GB of docs!

## 3. Visual Architecture
![Google Gemini Multimodal & Structured SRE](images/gemini-multimodal-ops.png)

## 4. Deep Internals & Exact Numbers
| Feature / Tier | Exact Spec / Best Use | Production Watch-Out |
|----------------|----------------------|----------------------|
| **Official SDK** | **`google-genai`** (`from google import genai`) | Legacy `google-generativeai` is deprecated — migrate to `google-genai`! |
| **Gemini Flash / Lite** | Ultra-fast, low-cost triage, CI checks, high-QPS tasks | Best default for automated log tagging & bots |
| **Gemini Pro** | Deep RCA, multi-file IaC/code reasoning, arch review | Reserve for complex debugging & reports |
| **Context Window** | **`1M–2M` tokens** (~750k–1.5M words / huge repos!) | Full-context calls cost more — **use Context Caching or RAG!** |
| **Structured Output** | `response_mime_type="application/json"` + `response_schema` | Pass a **Pydantic model** directly for strict guaranteed JSON! |
| **Enterprise Hosting** | **Vertex AI** (IAM, VPC Service Controls, CMEK) | No static API keys needed — use Workload Identity! |

**Long Context vs Context Caching vs RAG:**
- **One-Shot Long Context:** Reviewing one big incident dump (`200k` tokens) once.
- **Context Caching:** Asking `50` follow-up questions against the *same* `300k`-token Terraform repo / PDF bundle (heavily discounted cached reads!).
- **RAG (`pgvector` / AI Search):** High-QPS search over `10–100+ GB` of continuously updated org docs with per-user ACLs!

## 5. Worked Cost & Latency Math
1. **Multimodal Incident Triage Speed:** Analyzing a Grafana spike PNG + `50` lines of K8s events (`~2,000` tokens) on **Gemini Flash** finishes in **`~0.8–1.5 seconds`** for fractions of a cent — dramatically faster than typing manual metric descriptions.
2. **Long-Context Naive Mistake:** Sending a `400,000`-token repo snapshot on every single PR commit (`200 PRs/day`) burns **`80M` input tokens/day**! Scoping the prompt strictly to **`git diff` + changed module files (~`4,000` tokens)** cuts token usage by **`99%`** AND actually improves signal-to-noise accuracy!
3. **Multi-Provider Failover Math:** Running `100%` of AIOps on a single LLM vendor exposes your tool to `503` capacity spikes. Putting a lightweight gateway (**LiteLLM**) in front (`primary: gemini-flash` → `fallback: claude-haiku`) lifts effective availability from `99.5%` → **`~99.99%`**.

## 6. Runnable Python Example (`google-genai` + Pydantic Structured Output!)
**Install:** `pip install google-genai pydantic`
```python
import os
from pydantic import BaseModel
from google import genai
from google.genai import types

class IncidentSummary(BaseModel):
    severity: str
    root_cause: str
    impacted_services: list[str]
    recommended_action: str

client = genai.Client(api_key=os.environ["GEMINI_API_KEY"])

def analyze_incident(log_excerpt: str) -> IncidentSummary:
    resp = client.models.generate_content(
        model="gemini-2.5-flash",
        contents=f"Analyze these incident logs and extract structured RCA:\n{log_excerpt}",
        config=types.GenerateContentConfig(
            temperature=0.0,
            response_mime_type="application/json",
            response_schema=IncidentSummary,   # Guaranteed strict JSON schema!
        ),
    )
    return IncidentSummary.model_validate_json(resp.text)
```
*Watch flag:* Set **`temperature=0.0`** for deterministic log classification and CI gates, and handle `429`/`503` transient errors with exponential backoff (or LiteLLM fallback!).

## 7. Multi-Cloud & SRE Bridge
- **GCP Enterprise:** **Vertex AI** (`genai.Client(vertexai=True, project=..., location=...)`) using **Workload Identity Federation** (zero static keys!).
- **Multi-Cloud Gateway (AWS/Azure/K8s):** Deploy **LiteLLM Proxy** in EKS/AKS as one OpenAI-compatible internal endpoint bridging **Gemini + Claude (Bedrock) + self-hosted vLLM**, complete with Redis rate limits, Prometheus cost metrics, and automatic `503` failover!

## 8. Security, HA & Cost Notes
- **Never expose `GEMINI_API_KEY` in frontend JavaScript / mobile apps / public Git repos** (anyone viewing DevTools steals your quota instantly!). Proxy every call through a backend API.
- **Enterprise data governance:** Use **Vertex AI** / paid enterprise tiers with contractual zero-data-training guarantees rather than free-tier consumer keys for company logs!
- **Budget Guardrails:** Set Google Cloud billing budgets + API quota caps per project (`GenerateContentRequestsPerMinutePerProject`) to stop accidental infinite loops.

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Model Returned HTTP `503 UNAVAILABLE` / Capacity Exhaustion Breaking Automation
- **Symptom:** CI PR reviewer or AIOps diagram tool suddenly failed with `503 No capacity available` during peak traffic.
- **Triage:** Check SDK logs — hard-pinned single model name with zero retry/fallback logic.
- **Root Cause:** Regional/model capacity spike on a single endpoint with no circuit breaker or secondary model fallback.
- **Fix:** Add exponential backoff (`1s → 2s → 4s` w/ jitter) + automatic fallback to secondary tier/provider (`gemini-pro → gemini-flash → claude-sonnet` via LiteLLM).
- **Prevention:** Never hardcode a single vendor model into critical workflows — always configure model name via env var + fallback list!

### Incident 2: Silent Cost Spike From Sending Unbounded `git diff` Into 1M Context
- **Symptom:** Weekly AI spend jumped `15×` with no increase in PR count.
- **Triage:** Inspect token telemetry — one PR regenerating `package-lock.json` and SVG build artifacts pushed a `650k`-token diff straight into Gemini Pro!
- **Root Cause:** Missing input truncation + missing path exclusions before calling the LLM.
- **Fix:** Exclude lockfiles/minified/binary files (`':!package-lock.json' ':!*.min.js' ':!*.svg'`) and hard-cap input at `max_chars = 60_000`.
- **Prevention:** Add hard pre-flight token estimator (`client.models.count_tokens`) rejecting or chunking oversized payloads automatically!

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **If Gemini offers a 1M+ token context window, do we still need RAG?**
   Yes! Stuffing `500k` tokens into every single prompt is **slow, expensive, and lacks fine-grained per-user ACL enforcement** once your knowledge base spans 100s of GB. Use **long context** for one-shot deep audits (a whole log dump, one Terraform module, one PDF), **context caching** for repeated Q&A over one fixed bundle, and **RAG** for scalable, low-latency, permission-filtered production copilots!
2. **How do you guarantee valid, machine-parseable JSON from Gemini inside a CI/CD pipeline?**
   Pass **`response_mime_type="application/json"`** paired with **`response_schema`** pointing directly to a **Pydantic model** (`google-genai` SDK), and set `temperature=0.0`. Validate the output with `Model.model_validate_json(resp.text)` before downstream automation acts on it — eliminating brittle regex parsing and markdown-fence crashes.
3. **Why deploy an internal LLM gateway (like LiteLLM) instead of letting 15 microservices hold vendor API keys?**
   A central gateway eliminates key sprawl (one secret store, zero keys in app pods), enforces **per-team budgets and rate limits**, logs **Prometheus token/cost metrics**, scrubs PII uniformly, and gives instant **multi-provider failover** (Gemini `503` → automatic fallback to Claude/Bedrock or self-hosted vLLM) with zero code changes!
4. **Why is the `google-genai` SDK preferred over `google-generativeai`?**
   Google consolidated its developer API (AI Studio) and enterprise cloud (**Vertex AI**) under the single unified **`google-genai`** package (`from google import genai`). Legacy `google-generativeai` is deprecated and lacks newer streaming, caching, and unified Vertex features.
5. **How do you control costs when reviewing PRs or logs with multimodal / long-context models?**
   Strip lockfiles/generated artifacts, pre-filter logs to error windows (`±2 min` around spike) before sending, count tokens with `count_tokens()` to enforce hard input ceilings, route simple tasks to **Flash/Lite**, and enable **Context Caching** when querying the same static bundle repeatedly.
6. **What is the biggest security mistake teams make with `GEMINI_API_KEY`?**
   Embedding the API key directly inside client-side browser JavaScript, static GitHub Pages sites, or public repos — or pasting unredacted production logs containing customer PII/secrets into free-tier endpoints. Always proxy LLM calls server-side using **Vault/Secrets Manager** (or keyless **Vertex AI Workload Identity**) and run automated secret/PII redaction first.
