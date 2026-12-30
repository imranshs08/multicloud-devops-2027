# Hugging Face — Mastery Tracker & Resource Checklist

> **Domain:** Obs & GenAI · **Weeks:** `W39` · **Topic Page:** [detail.html?topic=huggingface](../../detail.html?topic=huggingface) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 2** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `huggingface-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: 16m total (10m at 1.5x). Sentence embeddings, open-weight model cards & deploying Ollama/vLLM on Kubernetes.
- **Skip:** SKIP LoRA/RLHF fine-tuning math and computer-vision dataset pipelines.

## Resource Tracker (0 / 2 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Open Models | `11:16` | [Tech With Mala — Hugging Face Transformers & Sentence Embeddings](https://www.youtube.com/watch?v=YUsMRrJOPI8) | — |
| 2 | ⬜ Pending | Ollama / vLLM | `5:13` | [Red Hat — Deploy AI Agents on K8s: Ollama to vLLM](https://www.youtube.com/watch?v=6MuAOFfJk2w) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `huggingface-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=huggingface#quiz](../../detail.html?topic=huggingface#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | When choose self-hosted open models over external LLM APIs? |
| 2 | ⬜ Pending | Ollama vs vLLM? |
| 3 | ⬜ Pending | What is quantization (FP16 → INT8 → INT4)? |
| 4 | ⬜ Pending | GPU VRAM math rule of thumb? |
| 5 | ⬜ Pending | Why check model licenses before enterprise use? |
| 6 | ⬜ Pending | Safetensors vs pickle (.bin) model weights? |
| 7 | ⬜ Pending | Open-source embedding models for DevOps RAG? |
| 8 | ⬜ Pending | Hugging Face Hub tokens in CI? |
| 9 | ⬜ Pending | What is LoRA / QLoRA? |
| 10 | ⬜ Pending | Why do self-hosted LLMs need autoscaling carefulness? |
| 11 | ⬜ Pending | Inference metrics to monitor in Prometheus? |
| 12 | ⬜ Pending | Air-gapped HF deployment? |
| 13 | ⬜ Pending | Why pin model revision SHA instead of 'main'? |
| 14 | ⬜ Pending | CPU vs GPU inference? |
| 15 | ⬜ Pending | Model evaluation before swapping versions? |
| 16 | ⬜ Pending | Hugging Face Transformers vs Inference Endpoints? |
| 17 | ⬜ Pending | What is KV cache? |
| 18 | ⬜ Pending | Preventing prompt leakage in multi-tenant inference? |
| 19 | ⬜ Pending | Small Language Models (SLMs) in AIOps? |
| 20 | ⬜ Pending | Containerizing HF apps — cache trap? |
| 21 | ⬜ Pending | What is a Model Card? |
| 22 | ⬜ Pending | Why watch CUDA/driver compatibility on K8s GPU nodes? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `huggingface-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **Hugging Face** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
