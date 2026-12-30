# Deep SRE Field Manual — Daily Session Notes Template

> **Copy this structure for every new topic note** (reference example: [hardware-notes.md](../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)).

```markdown
# <Topic Name> — Deep SRE Field Manual & Visual Guide

> **Week:** Wxx (`Dates`) · **Domain:** <Phase / Domain> · **Progress:** X / Y resources completed (`<time>` watched)

---

## Table of Contents
1. [<Subtopic 1>](#1-subtopic-1)
2. [<Subtopic 2>](#2-subtopic-2)
...
- [Real-World Production Incident Playbooks](#real-world-production-incident-playbooks)
- [Core CLI Diagnostic Command Reference](#core-cli-diagnostic-command-reference)
- [Senior 5-YOE Interview Questions & Model Answers](#senior-5-yoe-interview-questions--model-answers)

---

## 1. <Subtopic Name>
- **Status:** ✅ Completed (`YYYY-MM-DD`) · **Resource:** [<Title>](<YouTube URL>)

### Definition
Precise technical definition (2–4 crisp sentences — no hand-waving).

### Analogy
Everyday real-world analogy that makes the concept stick forever in spoken interviews.

### Visual Diagram (Add when architecture, flow, comparison, or packet/byte layout helps!)
![<Caption>](images/<slug>.png)
<!-- Create images/<slug>.svg (#0b1120 dark theme) and render 1280px .png so viewer.html + Desktop App both show it inline. -->

### Deep Internals & Worked Math / Real Examples
- Exact mechanics, protocol flow, byte/packet layout, formula, comparison table, and worked numerical examples.
- Cloud / SRE / Kubernetes / OpenShift bridge (exact CLI flags, YAML snippets, and billing traps).

### Commands & Verification
\`\`\`bash
# Copy-paste diagnostics with comments explaining what values to watch
\`\`\`

---

## Real-World Production Incident Playbooks
### Incident A — <Realistic Symptom>
- **Symptom:** ...
- **Triage Steps:** Exact commands & what output reveals the culprit.
- **Root Cause:** ...
- **Fix & Prevention:** ...

---

## Senior 5-YOE Interview Questions & Model Answers
1. **Q:** <Realistic senior interview question>
   - **A:** <Crisp, structured 4–6 sentence model answer with concrete numbers/flags>
```
