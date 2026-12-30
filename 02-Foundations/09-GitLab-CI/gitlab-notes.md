# GitLab CI/CD (`.gitlab-ci.yml`, Runners, DAG & HTTP State) — Deep Field Manual

> **Week:** `W24` (14h) · **Domain:** SCM & CI/CD / Enterprise Pipelines & Runners

### Definition & Analogy
**GitLab CI/CD** defines build, scan, and deploy pipelines as code in **`.gitlab-ci.yml`**, executed by **GitLab Runners** (Shell, Docker, or K8s executors). **Analogy:** A **factory assembly line** where `stages` set conveyor order, `needs:` adds express bypass lanes (**DAG**), **`artifacts:`** ship finished parts down the belt, and **`cache:`** keeps common spare bolts in the toolbox across runs!

![GitLab CI/CD Pipeline, DAG & Artifacts vs Cache](images/gitlab-cicd-pipeline.png)

### Production `.gitlab-ci.yml` (Maven + Trivy + Manual Prod Gate!)
```yaml
stages: [lint, build, scan, deploy]

variables:
  MAVEN_OPTS: "-Dmaven.repo.local=.m2/repository"

cache:
  key: { files: [pom.xml] }
  paths: [.m2/repository]

lint:yaml:
  stage: lint
  image: cytopia/yamllint:latest
  needs: []                          # Runs immediately (DAG parallel!)
  script: [yamllint .]

build:jar:
  stage: build
  image: maven:3.9-eclipse-temurin-21
  script: [mvn -B clean package -DskipTests]
  artifacts:
    paths: [target/*.jar]
    expire_in: 7 days

scan:trivy:
  stage: scan
  image: aquasec/trivy:latest
  needs: [build:jar]
  script: [trivy fs --severity HIGH,CRITICAL --exit-code 1 .]

deploy:prod:
  stage: deploy
  when: manual
  rules: [{ if: '$CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH' }]
  environment: { name: production }
  script: [echo "Deploying artifact securely via OIDC JWT!"]
```

### Multi-Cloud & Security Notes
- Use **GitLab HTTP-managed Terraform state** (`terraform init` via `CI_JOB_TOKEN`) for small/medium teams, or S3/Blob for enterprise multi-account setups.
- Always mark secrets **Masked + Protected**, and prefer **Docker/Kubernetes Executors** over shared Shell runners (Shell leaks workspace state & secrets between jobs!).

### 2 Real-World Incident Playbooks
1. **Pipeline Prints `WARNING: cache missing` & Slows From 2m to 12m:** Cache key hashed wrong file or exceeded runner disk/S3 limits — key by `files: [pom.xml]` & keep only `.m2/repository` in cache (never `target/`!).
2. **Fork MR Tried Exposing Prod Deploy Key:** Ensure **`Protected` variables** are enabled AND `deploy:prod` runs only on protected branches/tags with `when: manual` + environment approval rules.

### 5 Senior 5-YOE Interview Q&As
1. **Artifacts vs Cache in GitLab CI?** **Artifacts** pass *built outputs* (`target/*.jar`, test reports) between stages inside the same pipeline and are guaranteed/downloadable; **Cache** reuses *external dependencies* (`.m2/`, `node_modules/`) across separate pipelines (best-effort only!).
2. **What does `needs:` do?** Turns rigid stage barriers into a **DAG (Directed Acyclic Graph)** so independent jobs start immediately without waiting for unrelated jobs in earlier stages — cutting pipeline times by 30–60%!
3. **Why avoid Shell Executor in production?** Jobs share the host OS, env, and leftover files — one malicious PR can pivot across builds. Use **ephemeral Docker or Kubernetes Executors**.
4. **`only/except` vs `rules:`?** Always use **`rules:`** — modern, expressive (`if`, `changes`, `exists`, `when`), and replaces deprecated `only/except`.
5. **How do you deploy to AWS/Azure without long-lived keys in GitLab?** Use **GitLab ID Tokens (`id_tokens:`) OIDC JWT** federated directly to AWS IAM / Entra ID Workload Identity Federation.
