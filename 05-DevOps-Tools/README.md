# ⚙️ 05 — DevOps Automation, Containers, K8s, Python & Observability

> **100% Free Direct YouTube Guide (Zero Search Pages · Zero 404s):** [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)

| Subfolder | Tool | PDF Mods | Week & Exact Dates | Primary Free YouTube Resource | Key Deliverable |
|-----------|------|----------|--------------------|-------------------------------|-----------------|
| `01-Terraform/` | Terraform IaC | 18 | **W13** · Mar 22–28, 2027 | [Veeramalla — Terraform Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvI0O4PeKVV1-yJoX2AqIWuf) · [Topic Page](../detail.html?topic=terraform) | Reusable AWS+Azure modules, remote state lock, drift/import |
| `02-Jenkins/` | Jenkins + **GH Actions & OIDC** | 14+ | **W14** · Mar 29–Apr 4, 2027 | [Veeramalla — Jenkins Zero to Hero](https://www.youtube.com/watch?v=zZfhAXfBvVA) · [Nana GH Actions](https://www.youtube.com/watch?v=R8_veQiYBjI) | Declarative Jenkinsfile + GitHub Actions OIDC keyless auth |
| `03-Docker/` | Docker + **SBOM/cosign** | 18+ | **W15** · Apr 5–11, 2027 | [Nana Docker 3h](https://www.youtube.com/watch?v=3c-iBn73dDE) · [Multi-Stage/Distroless](https://www.youtube.com/watch?v=yyJrZgoNal0) · [Trivy](../detail.html?topic=trivy) | Multi-stage distroless (<50 MB), Trivy, CycloneDX SBOM, cosign |
| `04-Ansible/` | Ansible | 18 | **W16** · Apr 12–18, 2027 | [Jeff Geerling — Ansible 101](https://www.youtube.com/playlist?list=PL2_OBreMn7FqZkvMYt6ATmgC0KAGGJNAN) · [Topic Page](../detail.html?topic=ansible) | Roles, Jinja2, Vault, Galaxy, dynamic inventory, idempotency |
| `05-DevSecOps/` | **SonarQube · Gitleaks · Vault · ESO** | NEW | **W17** · Apr 19–25, 2027 | [SonarQube + Gitleaks](../detail.html?topic=sonarqube) · [Vault + ESO](../detail.html?topic=vault) | SAST gate, pre-commit secret scan, dynamic Vault + ESO secrets |
| `06-Kubernetes/` | Kubernetes Core (CKA) | 22 | **W18** · Apr 26–May 2, 2027 | [Nana K8s 4h](https://www.youtube.com/watch?v=X48VuDVv0do) · [Veeramalla DevOps K8s](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIKMhk8WhzN1pYoJ1YU8Csa) · [Killercoda](https://killercoda.com/) | Probes, RBAC, NetPol, `etcd` restore, troubleshooting |
| `07-GitOps-Helm/` | **Helm · Kustomize · Argo CD** | NEW | **W19** · May 3–9, 2027 | [Helm & Kustomize](../detail.html?topic=helm) · [Argo CD](../detail.html?topic=argocd) | EKS/AKS via TF + Helm/Kustomize + Argo CD Pull GitOps |
| `08-Python/` | Python for DevOps | 20 | **W20** · May 10–16, 2027 | [Veeramalla — Python for DevOps](https://www.youtube.com/playlist?list=PLdpzxOOAlwvKwTyYNJCUwGPvql0TrsPgv) · [Flask](../detail.html?topic=flask) | Boto3 orphan cleaner (`--dry-run`) + Flask webhook + `pytest` |
| `09-Observability/` | **Prom · Grafana · Loki · OTel · SRE/FinOps** | 8+ | **W21** · May 17–23, 2027 | [Anton Putra Prom+Grafana](https://www.youtube.com/watch?v=Z7GxBf6us8Y) · [Loki/OTel/Jaeger](../detail.html?topic=opentelemetry) | 3-pillar Metrics+Logs+Traces, SLO burn rates, DORA 4, FinOps |

## 💡 Daily Free YouTube Study Flow (Months 4–5)
1. **Watch 45–60 min** (at `1.25×` max) — follow only the **Watch Only** scope and log concise notes using [sre-note-template.md](../templates/sre-note-template.md).
2. **Type the lab yourself** (45 min) — zero copy-paste; run `tflint`, `ansible-lint`, `trivy`, `pytest`, or `kubectl explain`.
3. **Skip non-DevOps extras** (Docker Swarm deep-dive, Python data-science/GUI) so you finish the entire 48-week (960-hour) zero-gap plan on **Sun Nov 28, 2027**!

