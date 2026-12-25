# ⚙️ 05 — DevOps Automation, Containers, K8s, Python & Observability

> Full Udemy-only stack & pacing guide: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)

| Subfolder | Tool | PDF Mods | Week & Exact Dates | #1 Udemy Course | Instructor | Key Deliverable |
|-----------|------|----------|--------------------|-----------------|------------|-----------------|
| `01-Terraform/` | Terraform IaC | 18 | **W13** · Mar 22–28, 2027 | [HashiCorp Certified Terraform Associate (004) Exam Prep Course](https://www.udemy.com/courses/search/?q=HashiCorp+Certified+Terraform+Associate+Bryan+Krausen) | Bryan Krausen *(Alt: Zeal Vora)* | Reusable AWS+Azure modules, remote state lock, drift/import |
| `02-Jenkins/` | Jenkins + **GH Actions & OIDC** | 14+ | **W14** · Mar 29–Apr 4, 2027 | [Jenkins, From Zero To Hero: Become a DevOps Jenkins Master](https://www.udemy.com/courses/search/?q=Jenkins+From+Zero+To+Hero+Ricardo+Andre+Gonzalez+Gomez) | Ricardo Andre Gonzalez Gomez | Declarative Jenkinsfile + GitHub Actions OIDC keyless auth |
| `03-Docker/` | Docker + **SBOM/cosign** | 18+ | **W15** · Apr 5–11, 2027 | [Docker Mastery: with Kubernetes +Swarm from a Docker Captain](https://www.udemy.com/courses/search/?q=Docker+Mastery+Bret+Fisher) | Bret Fisher | Multi-stage distroless (<50 MB), Trivy, CycloneDX SBOM, cosign |
| `04-Ansible/` | Ansible | 18 | **W16** · Apr 12–18, 2027 | [Ansible for the Absolute Beginner - Hands-On](https://www.udemy.com/courses/search/?q=Ansible+for+the+Absolute+Beginner+Mumshad+Mannambeth) | Mumshad Mannambeth (KodeKloud) | Roles, Jinja2, Vault, Galaxy, dynamic inventory, idempotency |
| `05-DevSecOps/` | **SonarQube · Gitleaks · Vault · ESO** | NEW | **W17** · Apr 19–25, 2027 | Official Docs + Local Docker/K8s Labs | — | SAST gate, pre-commit secret scan, dynamic Vault + ESO secrets |
| `06-Kubernetes/` | Kubernetes Core (CKA) | 22 | **W18** · Apr 26–May 2, 2027 | [Certified Kubernetes Administrator (CKA) with Practice Tests](https://www.udemy.com/courses/search/?q=Certified+Kubernetes+Administrator+CKA+Mumshad+Mannambeth) | Mumshad Mannambeth (KodeKloud) | Probes, RBAC, NetPol, `etcd` restore, troubleshooting |
| `07-GitOps-Helm/` | **Helm · Kustomize · Argo CD** | NEW | **W19** · May 3–9, 2027 | Official Helm, Kustomize & Argo CD Docs | — | EKS/AKS via TF + Helm/Kustomize + Argo CD Pull GitOps |
| `08-Python/` | Python for DevOps | 20 | **W20** · May 10–16, 2027 | [100 Days of Code™: The Complete Python Pro Bootcamp](https://www.udemy.com/courses/search/?q=100+Days+of+Code+Python+Angela+Yu) *(core+APIs+Flask only)* | Dr. Angela Yu | Boto3 orphan cleaner (`--dry-run`) + Flask webhook + `pytest` |
| `09-Observability/` | **Prom · Grafana · Loki · OTel · SRE/FinOps** | 8+ | **W21** · May 17–23, 2027 | [Observability with Grafana, Prometheus, Loki, Alloy and Tempo](https://www.udemy.com/courses/search/?q=Observability+Grafana+Prometheus+Loki+Alloy+Tempo) | Udemy | 3-pillar Metrics+Logs+Traces, SLO burn rates, DORA 4, FinOps |

## 🎥 5-YOE YouTube Shortcuts (Save Time & Money!)
- **Terraform (Sufficient):** [Veeramalla — Terraform Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvI0O4PeKVV1-yJoX2AqIWuf)
- **Ansible (Gold Standard):** [Jeff Geerling — Ansible 101](https://www.youtube.com/playlist?list=PL2-_lO4BmzCCuXtF2ccCAkPBzqqbpyCYN)
- **Python for DevOps (Better ROI than 100 Days!):** [Veeramalla — Python for DevOps](https://www.youtube.com/playlist?list=PLdpzxOOAlwvKwTyYNJCUwGPvql0TrsPgv)
- **Prometheus & Grafana (Production):** [Anton Putra — Prometheus & Grafana Tutorial](https://www.youtube.com/watch?v=hN7m0hdqNAo)
- **General DevOps Review:** [Veeramalla — DevOps Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIKMhk8WhzN1pYoJ1YU8Csa) *(Keep Udemy for **Docker** & **CKA** labs!)*

## 💡 Daily Udemy Study Flow (Month 4–5)
1. **Watch 45–60 min** (at `1.25×` max) — pause & take concise notes using [sre-note-template.md](../templates/sre-note-template.md).
2. **Type the lab yourself** (45 min) — zero copy-paste; run `tflint`, `ansible-lint`, `trivy`, `pytest`, or `kubectl explain`.
3. **Skip non-DevOps extras** (Docker Swarm deep-dive, Python games/GUI) so you hit your **May 30, 2027** finish line!

