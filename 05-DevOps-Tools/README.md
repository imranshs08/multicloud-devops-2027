# ⚙️ 05 — DevOps Automation, Containers, K8s, Python & Observability

> Full Udemy-only stack & pacing guide: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)

| Subfolder | Tool | PDF Mods | Week | #1 Udemy Course | Instructor | Key Deliverable |
|-----------|------|----------|------|-----------------|------------|-----------------|
| `01-Terraform/` | Terraform IaC | 18 | W13 | HashiCorp Certified Terraform Associate (004) Exam Prep Course | Bryan Krausen *(Alt: Zeal Vora)* | Reusable AWS+Azure modules, remote state lock, drift/import |
| `02-Jenkins/` | Jenkins CI/CD | 14 | W14 | Jenkins, From Zero To Hero: Become a DevOps Jenkins Master | Ricardo Andre Gonzalez Gomez | Declarative Jenkinsfile, Master-Agent, Multibranch, OIDC |
| `03-Docker/` | Docker & Compose | 18 | W15 | Docker Mastery: with Kubernetes +Swarm from a Docker Captain | Bret Fisher | Multi-stage distroless (<50 MB), Trivy scan, 3-tier Compose |
| `04-Ansible/` | Ansible | 18 | W16 | [Ansible for the Absolute Beginner - Hands-On](https://www.udemy.com/course/ansible-for-the-absolute-beginner/) | Mumshad Mannambeth (KodeKloud) | Roles, Jinja2, Vault, Galaxy, dynamic inventory, idempotency |
| `05-Kubernetes/` | Kubernetes (CKA) | 22 | W17 | Certified Kubernetes Administrator (CKA) with Practice Tests | Mumshad Mannambeth (KodeKloud) | EKS/AKS via TF+Jenkins, HPA, Ingress, RBAC, CKA mocks |
| `06-Python/` | Python for DevOps | 20 | W18 | 100 Days of Code™: The Complete Python Pro Bootcamp *(core+APIs+Flask only)* | Dr. Angela Yu | Boto3 orphan cleaner (`--dry-run`) + Flask webhook + `pytest` |
| `07-Prometheus-Grafana/` | Observability | 8 | W19 | Observability with Grafana, Prometheus, Loki, Alloy and Tempo | Udemy | PromQL, CI/CD Grafana dashboard, Alertmanager rules |

## 💡 Daily Udemy Study Flow (Month 4–5)
1. **Watch 45–60 min** (at `1.25×` max) — pause & take concise notes using [sre-note-template.md](../templates/sre-note-template.md).
2. **Type the lab yourself** (45 min) — zero copy-paste; run `tflint`, `ansible-lint`, `trivy`, `pytest`, or `kubectl explain`.
3. **Skip non-DevOps extras** (Docker Swarm deep-dive, Python games/GUI) so you hit your **May 30, 2027** finish line!

