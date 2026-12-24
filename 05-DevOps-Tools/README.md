# ⚙️ 05 — DevOps Automation, Containers, K8s, Python & Observability

> Full cross-program guide & study rules: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)

| Subfolder | Tool | PDF Mods | Week | Primary Free Resource | Official Docs & Sandbox | Key Deliverable |
|-----------|------|----------|------|-----------------------|-------------------------|-----------------|
| `01-Terraform/` | Terraform IaC | 18 | W13 | [Veeramalla TF Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvI0O4PeKVV1-yJoX2AqIWuf) | [HashiCorp Tutorials](https://developer.hashicorp.com/terraform/tutorials) · [KodeKloud Free Labs](https://kodekloud.com/pages/free-labs) | Reusable AWS+Azure modules, remote state lock, drift/import |
| `02-Jenkins/` | Jenkins CI/CD | 14 | W14 | [Jenkins Official Tutorials](https://www.jenkins.io/doc/tutorials/) + Veeramalla Jenkins day | [jenkins.io/doc](https://www.jenkins.io/doc/) · Local Docker Compose | Declarative Jenkinsfile, Master-Agent, Multibranch, OIDC |
| `03-Docker/` | Docker & Compose | 18 | W15 | Veeramalla Docker series + freeCodeCamp Docker | [docs.docker.com](https://docs.docker.com/) · [Play with Docker](https://labs.play-with-docker.com/) · Trivy | Multi-stage distroless (<50 MB), Trivy scan, 3-tier Compose |
| `04-Ansible/` | Ansible | 18 | W16 | NetworkChuck Ansible + Veeramalla Ansible days | [docs.ansible.com](https://docs.ansible.com/) · Local 3-container SSH lab | Roles, Jinja2, Vault, Galaxy, dynamic inventory, idempotency |
| `05-Kubernetes/` | Kubernetes | 22 | W17 | Veeramalla K8s series *(+ KodeKloud CKA optional)* | [kubernetes.io/docs](https://kubernetes.io/docs/home/) · [Killercoda](https://killercoda.com) · [Play w/ K8s](https://labs.play-with-k8s.com/) | EKS/AKS via TF+Jenkins, HPA, Ingress, RBAC, troubleshooting |
| `06-Python/` | Python for DevOps | 20 | W18 | [Veeramalla Python for DevOps](https://www.youtube.com/playlist?list=PLdpzxOOAlwvKwTyYNJCUwGPvql0TrsPgv) | [Flask Mega-Tutorial](https://blog.miguelgrinberg.com/post/the-flask-mega-tutorial-part-i-hello-world) · AWS Boto3 Docs | Boto3 orphan cleaner (`--dry-run`) + Flask webhook + `pytest` |
| `07-Prometheus-Grafana/` | Observability | 8 | W19 | Anton Putra + Veeramalla Observability series | [Prometheus Docs](https://prometheus.io/docs/introduction/overview/) · [Grafana Docs](https://grafana.com/docs/) · `kube-prometheus-stack` | PromQL, CI/CD Grafana dashboard, Alertmanager rules |

## 💡 Study Flow Tip (Month 4–5)
1. **Watch 1 video / read 1 official doc section** (60m) — pause & take SRE notes using [sre-note-template.md](../templates/sre-note-template.md).
2. **Type the lab yourself** (45m) — run `tflint`, `ansible-lint`, `trivy`, `pytest`, or `kubectl explain` to build production habits.
3. **Break it & fix it** on Sundays — use Killercoda / local Docker Compose / disposable cloud sandboxes.

