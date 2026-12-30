# Python & Boto3 (Cloud Automation, SDKs & Reliability) — Deep SRE Field Manual

> **Weeks:** `W34–W35` · **Domain:** Automation & Scripting / AWS Boto3, APIs, FinOps Cleanup & Serverless Ops

## 1. Plain-English Definition
**Python** is the primary SRE/DevOps programming language for reliable automation beyond ~50-line Bash scripts — offering structured JSON handling, typed HTTP/SDK clients, unit testing (`pytest`), and cross-platform execution. **Boto3** is AWS's official Python SDK (built on `botocore`), giving programmatic control over every AWS API via **paginators, waiters, adaptive retries, and IAM/OIDC credential chains**.

## 2. Real-World Analogy
Think of **Bash** as a **pocket Swiss Army knife** — unbeatable for 20-line Linux glue (`grep`, `awk`, pipes) right on a server. **Python + Boto3** is a **precision torque-wrench set**: once you need nested JSON parsing, automatic API pagination, exponential retry on throttling, unit tests, and safe `--dry-run` modes, Bash turns brittle while Python stays rock-solid.

## 3. Visual Architecture
![Python & Boto3 Automation Architecture](images/python-boto3-automation.png)

## 4. Deep Internals & Exact Numbers
| Concept | Exact Behavior / Default | SRE Rule |
|---------|-------------------------|----------|
| **`boto3.client()` vs `resource()`** | `client` = 1:1 low-level API; `resource` = OOP wrapper | **Always prefer `client()`** (`resource` is in maintenance mode, missing new AWS APIs!) |
| **API Page Caps** | S3 `list_objects_v2` = **`1,000`** keys/page; EC2 = variable | **Always use `get_paginator()`** — bare `list_*` silently drops data beyond page 1! |
| **Retry Defaults** | `standard` mode = `3` attempts | Switch to `mode='adaptive', max_attempts=10` for bulk AWS operations (token-bucket backoff!) |
| **Credential Chain** | Env → Shared `~/.aws` → ECS/Lambda Role → IMDSv2 | Never hardcode `aws_access_key_id` in code — rely on IAM Role / OIDC / SSO! |
| **Mutable Default Bug** | `def f(x=[]):` shares ONE list across all calls! | Always write `def f(x=None): x = [] if x is None else x` |
| **Context Manager (`with`)** | Guarantees file/socket close on exception | Always use `with open(...)` and `requests.Session()` |

**Bash vs Python Decision Table:**
- **Use Bash:** Quick OS pipelines (`ss`, `journalctl`, `sed`), CI wrapper glue (< 60 lines), container entrypoints.
- **Use Python:** Cloud API loops (`boto3`/`azure-mgmt-*`), FinOps reports, Slack/PagerDuty bots, retry/concurrency (`ThreadPoolExecutor`), data parsing (CSV/JSON/YAML), Lambda functions, unit-tested CLIs (`argparse`).

## 5. Worked Math & Scenarios
1. **The Silent Pagination Bug (Real Financial Impact!):** An S3 bucket contains `47,500` stale objects (`200 GB`). A naive script calls `s3.list_objects_v2(Bucket=b)` without pagination — it reads only **`1,000` objects (`2.1%`)** and misses **`46,500` objects (`97.9%`)**! Using `s3.get_paginator('list_objects_v2').paginate(Bucket=b)` loops cleanly across `48` API pages (`48 × 1,000`).
2. **Memory Blowup on Large Logs:** Calling `data = f.read()` on a `6 GB` Nginx access log inside a `1 GB` Lambda/container triggers an instant **Linux OOM Killer (`SIGKILL / 137`)**. Streaming line-by-line via a **generator** (`for line in f:`) holds **`< 5 MB` RSS** constant regardless of file size!
3. **Adaptive Backoff Math:** AWS EC2 `DescribeInstances` throttles bursts (`RequestLimitExceeded`). Exponential backoff with jitter sleeps `~2^n` seconds (`0.5s → 1s → 2s → 4s → 8s`), preventing thundering-herd retries across 50 concurrent Lambda invocations.

## 6. Runnable Production Boto3 Script (Pagination + Adaptive Retries + Dry-Run!)
```python
#!/usr/bin/env python3
"""Find (and optionally delete) unattached AWS EBS volumes older than N days."""
import argparse
import json
import logging
from datetime import datetime, timedelta, timezone
import boto3
from botocore.config import Config
from botocore.exceptions import ClientError

logging.basicConfig(level=logging.INFO, format="%(message)s")
log = logging.getLogger("ebs-janitor")

CFG = Config(
    retries={"mode": "adaptive", "max_attempts": 10},
    connect_timeout=5,
    read_timeout=30,
)

def find_orphaned_volumes(region: str, min_age_days: int) -> list[dict]:
    ec2 = boto3.client("ec2", region_name=region, config=CFG)
    cutoff = datetime.now(timezone.utc) - timedelta(days=min_age_days)
    orphans = []
    paginator = ec2.get_paginator("describe_volumes")
    for page in paginator.paginate(Filters=[{"Name": "status", "Values": ["available"]}]):
        for vol in page["Volumes"]:
            if vol["CreateTime"] < cutoff:
                orphans.append({"id": vol["VolumeId"], "size_gb": vol["Size"], "type": vol["VolumeType"]})
    return orphans

def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--region", default="us-east-1")
    ap.add_argument("--days", type=int, default=14)
    ap.add_argument("--delete", action="store_true", help="Actually delete (default is dry-run)")
    args = ap.parse_args()

    ec2 = boto3.client("ec2", region_name=args.region, config=CFG)
    try:
        orphans = find_orphaned_volumes(args.region, args.days)
        log.info(json.dumps({"event": "scan_done", "count": len(orphans), "dry_run": not args.delete}))
        for v in orphans:
            if args.delete:
                ec2.delete_volume(VolumeId=v["id"])
                log.info(json.dumps({"event": "deleted", **v}))
            else:
                log.info(json.dumps({"event": "would_delete", **v}))
    except ClientError as exc:
        code = exc.response["Error"]["Code"]
        log.error(json.dumps({"event": "aws_error", "code": code, "msg": str(exc)}))
        raise SystemExit(1)

if __name__ == "__main__":
    main()
```
*Local test (zero AWS cost!):* Write `pytest` tests using **`moto`** (`@mock_aws`) to mock EC2/S3 in memory! Verify linting & types with `ruff check . && mypy .`.

## 7. Multi-Cloud & SRE Bridge
- **AWS:** `boto3` + IAM Execution Role / IRSA + AWS Lambda (`EventBridge` cron) or EKS `CronJob`.
- **Azure:** `azure-identity` (`DefaultAzureCredential()`) + `azure-mgmt-compute` / `azure-storage-blob` running in Azure Functions / AKS `CronJob` with Managed Identity.
- **Kubernetes / OpenShift:** Official `kubernetes` Python client (`config.load_incluster_config()` inside pods, `config.load_kube_config()` locally) or `openshift` dynamic client.

## 8. Security, HA & Cost Notes
- **Never commit `.env`, `venv/`, or credentials.** Always run scripts with `argparse` **`--dry-run` by default** (require explicit `--delete` / `--apply` for destructive actions!).
- **Least-privilege IAM:** Scope Lambda/CronJob role to exact actions (e.g., `ec2:DescribeVolumes`, `ec2:DeleteVolume` only with `Condition: { StringEquals: { "ec2:ResourceTag/Env": "dev" } }`).
- **Pin dependencies & isolate:** Use `uv` / `python -m venv .venv` + pinned lockfile (`requirements.txt` / `uv.lock`); run **Trivy fs / pip-audit** in CI for Python CVEs.
- **FinOps Win:** A single 25-line Boto3 janitor deleting unattached `gp3` volumes + idle Elastic IPs typically saves **`$300–$2,000/month`** in medium orgs!

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Automation Lambda Silently Stopped Deleting Old Snapshots
- **Symptom:** Monthly AWS bill jumped `$1,800` on EBS Snapshots even though the nightly cleanup Lambda reported `Status: Succeeded` every night.
- **Triage:** Check CloudWatch Logs — script looped over `ec2.describe_snapshots(OwnerIds=['self'])['Snapshots']` and saw only `1,000` old snapshots, never newer ones; also swallowed `ClientError` inside bare `except: pass`.
- **Root Cause:** Missing **paginator** + broad bare `except:` hiding `RequestLimitExceeded` throttling errors.
- **Fix:** Replace raw call with `get_paginator('describe_snapshots')`, add `Config(retries={'mode': 'adaptive', 'max_attempts': 10})`, catch explicit `ClientError` and re-raise non-idempotent errors so Lambda marks failed + triggers CloudWatch Alarm.
- **Prevention:** Unit-test pagination with `moto` creating `1,500` fake objects + ban bare `except:` via `ruff` rule `E722`.

### Incident 2: Nightly Log Parser Pod Killed With `Exit Code 137 (OOMKilled)`
- **Symptom:** K8s `CronJob` succeeds on small `100 MB` days, then gets `OOMKilled` every Monday when logs hit `2.4 GB`.
- **Triage:** `kubectl describe pod <job>` → `Reason: OOMKilled`, `Exit Code: 137`, memory limit `1Gi`. Code used `lines = f.read().splitlines()` + `json.loads()` accumulating all dicts in RAM.
- **Root Cause:** Loading an entire multi-GB log file into memory (`list`) instead of streaming with a generator (`iter_lines()` / `for line in f:`).
- **Fix:** Rewrite parser as a streaming generator processing line-by-line and flushing aggregates; RAM drops from `~4 GB` to **`< 40 MB`**.
- **Prevention:** Add memory-limit load test in staging with a synthetic 5× peak log file + Prometheus alert on `container_memory_working_set_bytes / limit > 85%`.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why prefer `boto3.client()` over `boto3.resource()` for production DevOps scripts?**
   `boto3.client()` maps 1:1 to every AWS service API and receives new AWS features on launch day, exposes explicit paginators and waiters, and keeps error responses predictable. `boto3.resource()` is a higher-level OOP abstraction currently in **maintenance mode** — AWS no longer adds new service coverage to it. For reliable production automation, always standardize on `client()` with `botocore.config.Config`.
2. **What is a Boto3 Paginator vs a Waiter, and why do both matter?**
   AWS list/describe APIs cap response sizes (e.g., `1,000` objects for S3 `list_objects_v2`), returning a `NextContinuationToken`. A **Paginator** automatically follows every token across all pages so scripts never silently miss data. A **Waiter** (`ec2.get_waiter('instance_running').wait(...)`) polls a resource until it reaches a target state with configurable delay and max attempts — replacing fragile hardcoded `time.sleep()` guesses.
3. **How do you test Boto3 scripts safely in CI without touching real AWS accounts or incurring cost?**
   Use **`pytest`** paired with **`moto`** (`@mock_aws`), which intercepts Boto3 HTTP calls in-process and simulates real AWS APIs (S3, EC2, DynamoDB, IAM, SQS) completely in memory. For unit tests checking exact request parameters or specific `ClientError` throttling paths, combine `botocore.stub.Stubber` with negative test cases.
4. **Why is `mode="adaptive"` retry better than default retries for bulk cloud scripts?**
   The default `standard` retry mode performs only `3` attempts with simple exponential backoff. **`adaptive`** mode adds a client-side **token-bucket rate limiter** that dynamically lowers your send rate when AWS returns `Throttling` / `429` / `503` responses and ramps back up cleanly once errors clear — dramatically reducing failed jobs during fleet-wide API sweeps.
5. **Explain the difference between a list comprehension and a generator expression (`[]` vs `()`) for memory-sensitive SRE scripts.**
   A list comprehension (`[x for x in big]`) materializes every single item in RAM immediately, risking `OOMKilled` on multi-GB logs or millions of S3 keys. A generator expression (`(x for x in big)`) computes one item lazily per iteration and discards it afterward, maintaining **`O(1)` memory overhead** while staying fast inside streaming loops.
6. **What is Python's GIL (Global Interpreter Lock), and does it hurt Boto3 scripts?**
   CPython's GIL allows only one thread to execute Python bytecode at a time, limiting **CPU-bound** multi-threading (where `multiprocessing` is required). However, Boto3 and HTTP calls are **I/O-bound** — CPython releases the GIL while waiting on network sockets — so **`concurrent.futures.ThreadPoolExecutor`** speeds up parallel AWS API calls (e.g., scanning 15 regions simultaneously) dramatically without extra process memory!
