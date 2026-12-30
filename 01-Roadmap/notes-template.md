# 📐 Gold-Standard Study Notes Quality Rubric & Template (2027)

> **Binding standard for ALL 35 topics & daily study sessions** in Multi-Cloud & DevOps 2027.  
> **Gold Reference Example:** [02-Foundations/01-Hardware-and-Networking/hardware-notes.md](../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)  
> **Rule:** **Never accept brief bullet-only summaries.** A topic's notes are only marked **Complete** once they pass **every item in the 10-Point Quality Gate** below.

---

## 1. Mandatory 10-Point Depth Checklist (Quality Gate)

| # | Requirement | Minimum Bar | Why It Matters |
|---|-------------|-------------|----------------|
| **1** | **Plain-English Definition** | 2–4 precise sentences per subtopic, zero hand-waving, exact specs/acronyms expanded | Instant clarity under interview pressure |
| **2** | **Real-World Analogy** | 1 memorable everyday analogy per major concept (kitchen, toll plaza, index card, etc.) | Makes complex internals stick forever |
| **3** | **Visual Diagrams (`images/`)** | **2–5 custom dark-mode diagrams** per topic (`images/<slug>.svg` + `1280px` `.png`, `#0b1120` navy theme, zero typos, visually inspected!) | Both `viewer.html` & WPF Desktop App show `.png` inline |
| **4** | **Deep Internals & Exact Numbers** | Hardware/kernel/protocol mechanics, byte/packet layouts, comparison tables, exact defaults & limits | Separates 5-YOE SRE answers from textbook definitions |
| **5** | **Worked Math / Real Scenarios** | **At least 2–3 concrete worked examples** (e.g., CIDR splits, IOPS×BlockSize, cost math, latency budgets) | Interviews test applied math, not slogans |
| **6** | **Runnable Code / Config / YAML** | Complete copy-paste **CLI commands, Terraform, Kubernetes YAML, Bash, or Python** snippets + **expected output** & what column/flag to watch | Builds muscle memory for real incidents & CKA/EX280 |
| **7** | **Multi-Cloud & SRE Bridge** | Concrete **AWS + Azure + Docker / K8s / OpenShift** mapping, real trade-offs, quotas & **billing traps** | Proves cross-cloud production fluency |
| **8** | **Security, HA & Cost Notes** | Least-privilege / encryption / failure modes / recovery / cost optimization per topic | Covers Well-Architected & FinOps probes |
| **9** | **Real-World Incident Playbooks** | **Minimum 2 full playbooks:** *Symptom → Triage commands → Root Cause → Fix → Prevention / Alert* | Directly answers *"Tell me about a prod outage..."* |
| **10** | **Senior 5-YOE Interview Q&As** | **Minimum 5–7 tough questions WITH full structured model answers** (4–6 crisp sentences each, citing exact flags/numbers) | Ready for live technical rounds cold |

---

## 2. Diagram Visual Design Spec (Keep Every Module Identical!)
- **Source + Output:** Save editable vector source as `images/<slug>.svg` AND render matching crisp PNG as `images/<slug>.png` (embed **`.png`** in Markdown so both GitHub Pages and the native WPF Desktop App display it inline!).
- **Exact Palette:**
  - Canvas background: `#0b1120`
  - Card fill: `#11192a` · border: `#334155`
  - Primary / Sky: `#38bdf8` (`#bae6fd` text)
  - Healthy / Recommended / Local: `#34d399` (`#6ee7b7` text)
  - Warning / Trade-off / Remote: `#fbbf24` (`#fcd34d` text)
  - Error / Risk / Penalty: `#f87171` (`#fca5a5` text)
  - Secondary / Parity / Control: `#818cf8`
- **Typography & Sizing:** `Segoe UI` / `Arial`, `Consolas` for CLI/code; width **`1280px`**, height **`620–720px`**, generous padding, high contrast, **always visually inspect every rendered `.png`** before committing to catch clipping or overlap!

---

## 3. Code & Example Depth Standard
Every topic note MUST include **real, usable artifacts** — never pseudo-code placeholders:
- **Linux / Networking / Foundations:** Exact diagnostic commands (`lscpu`, `vmstat`, `iostat`, `ss`, `dig`, `curl -w`, `strace`, `lsof +L1`) + annotated comments explaining *normal vs broken* values.
- **Cloud (AWS / Azure):** Exact CLI (`aws ...`, `az ...`), IAM JSON / RBAC snippet, billing trap math, and cleanup/teardown command.
- **IaC / CI/CD / Automation:** Copy-paste working **Terraform module/resource block**, **GitHub Actions / GitLab CI YAML**, **Ansible playbook**, **Bash** (`set -euo pipefail`), or **Python/Boto3** script with error handling.
- **Containers / K8s / OpenShift:** Production-grade **multi-stage Dockerfile**, **Deployment/NetworkPolicy/HPA/Topology YAML**, or **`oc` Route/SCC/BuildConfig** snippet + `kubectl`/`oc` debug commands.
- **Observability / SRE / AI:** Exact **PromQL**, **LogQL**, **OTel config**, **SLO/error-budget formula**, or **RAG/prompt-safety pipeline** snippet.

---

## 4. Exact Per-Topic Markdown Skeleton

```markdown
# <Topic Name> — Deep SRE Field Manual & Visual Guide

> **Week:** Wxx (`Start – End Dates`) · **Domain:** <Phase / Domain>  
> **Progress:** **X / Y resources completed ✅** (`<time>` verified watch time)  
> **Purpose:** Complete, interview-ready deep reference covering Definitions, Analogies, Visual Diagrams, Internals, Worked Examples, Runnable Code, Cloud Bridges, Incident Playbooks & 5-YOE Model Answers.

---

## Table of Contents
1. [<Subtopic 1>](#1-subtopic-1)
2. [<Subtopic 2>](#2-subtopic-2)
- [Real-World Production Incident Playbooks](#real-world-production-incident-playbooks)
- [Core Diagnostic Command Reference](#core-diagnostic-command-reference)
- [Senior 5-YOE Interview Questions & Model Answers](#senior-5-yoe-interview-questions--model-answers)

---

## 1. <Subtopic Name>
- **Status:** ✅ Completed (`YYYY-MM-DD`) · **Resource:** [<Title>](<YouTube URL>)

### Definition
Precise technical definition (2–4 sentences, exact acronyms/specs expanded).

### Analogy
Everyday real-world analogy that makes the concept stick forever.

### Visual Diagram
![<Descriptive Caption>](images/<slug>.png)

### Deep Internals & Worked Math / Packet / Byte Examples
- Step-by-step mechanics, comparison tables, limits, and **worked numerical examples**.

### Runnable Code / Config / YAML & Expected Output
\`\`\`bash
# Exact command / YAML / Terraform / Python with comments showing what to watch
\`\`\`

### Multi-Cloud & SRE Bridge (AWS · Azure · Docker/K8s/OpenShift)
- Real-world mapping, trade-offs, quotas, and **billing traps**.

---

## Real-World Production Incident Playbooks
### Incident A — <Realistic Symptom & Metric Spike>
- **Symptom:** ...
- **Triage Steps:** Exact commands & what output reveals the culprit.
- **Root Cause:** ...
- **Fix & Prevention:** Immediate mitigation + alert/guardrail.

### Incident B — <Second Realistic Failure Mode>
- ...

---

## Core Diagnostic Command Reference
\`\`\`bash
# Organized copy-paste cheatsheet grouped by symptom
\`\`\`

---

## Security, HA & Cost Notes
- **Security:** ...
- **HA / Recovery:** ...
- **Cost / FinOps:** ...

---

## Senior 5-YOE Interview Questions & Model Answers
1. **Q:** <Tough, realistic senior interview question>
   - **A:** <4–6 sentence structured model answer with concrete flags, metrics & trade-offs>
```

---

## 5. Tracker Sync Checklist (Zero Drift!)
Whenever a topic or video batch is completed, sync **all 5 places together**:
1. Module `README.md` resource table (`⬜ Pending` → `✅ Done` + `YYYY-MM-DD` + watch time)
2. Module deep `*-notes.md` + `images/*.svg` + `images/*.png` (passing the **10-Point Gate** above!)
3. `data/week-notes.js` (`WEEK_NOTES` entry + `TOPIC_STATUS` → `"in-progress"` blue / `"done"` green)
4. `01-Roadmap/syllabus-tracker.md` (`[x]` once the topic finishes)
5. `desktop-app/progress.json` *(or click **`Sync Trackers Now`** / **`Commit & Push`** in the Desktop App)*
