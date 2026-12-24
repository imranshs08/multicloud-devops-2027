# 📚 Master Course Study Order & Best Resources Guide

> **Rule of One Primary Resource:** Pick **1 primary video/course + 1 official doc + 1 hands-on sandbox** per subject. Do *not* jump across 5 playlists for the same topic — finish, build the lab, take the recall check, and move on!
>
> **Aligned to:** [5-month-master-plan.md](5-month-master-plan.md) (`Dec 28, 2026 – May 30, 2027`) · **20 hrs/wk**

---

## 🧭 Study Sequence at a Glance (Zero-Confusion Order)

```text
Month 1: Hardware → Networking/CIDR → Linux (70+ cmds) → Git/GitHub → GitLab CI → Maven
Month 2: AWS Solution Architect (32 modules, Projects AWS-1 → AWS-4)
Month 3: Microsoft Azure (30 modules, Projects AZ-1 → AZ-4) + AWS↔Azure Mapping
Month 4: Terraform → Jenkins → Docker → Ansible → Kubernetes (Projects #5 → #8)
Month 5: Python for DevOps → Prometheus & Grafana → GenAI/RAG/Streamlit → Mocks & Job Launch
```

---

## 1. Hardware & Networking Foundations (`W01`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Hardware)** | Professor Messer — **CompTIA A+** (YouTube, Hardware modules only) | Crisp, exam-grade explanation of CPU, RAM, NVMe, RAID, BIOS/UEFI | Free |
| **Primary (Networking)** | Professor Messer — **CompTIA Network+** (YouTube) | Gold standard for OSI, TCP/IP, DNS, DHCP, NAT, Routing, TLS | Free |
| **Hands-On Lab** | **SubnetIPv4.com** / **SubnettingPractice.com** | Daily CIDR muscle-memory drills (`/16`, `/20`, `/24`, `/26`, `/28`) | Free |
| **Reference** | Cloudflare Learning Center (DNS / TLS / HTTP / BGP basics) | Best visual mental models for modern cloud networking | Free |

**How to study (8 hrs in W01):** Skip hardware cabling/printer trivia. Focus 100% on compute/storage specs (map to AWS/Azure VM SKUs) + CIDR subnetting until you can compute usable IPs in <30 seconds.

---

## 2. Linux — 21 Modules / 70+ Commands (`W01–W03`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary** | **Linux Foundation LFS101** (Introduction to Linux) | Official structured coverage of FHS, systemd, users, packages, permissions | Free |
| **Hands-On (Basics)** | **OverTheWire: Bandit** (`overthewire.org/wargames/bandit/`) | Gamified SSH terminal puzzle — kills tutorial hell fast! | Free |
| **Hands-On (SRE Debug)** | **SadServers** (`sadservers.com`) | Real broken Linux servers (full disk, dead service, permissions, DNS) | Free |
| **Video Supplement** | **Abhishek Veeramalla — DevOps Zero to Hero** (Linux & Shell days) | DevOps-focused (`shell`, `systemctl`, AWS CLI tie-in) | Free |
| **Reference** | Arch Wiki / Linux `man` pages / `tldr` CLI tool | Fastest accurate flag lookup during live labs | Free |

**How to study:** Complete Bandit levels 0–20 during W01–W02; solve 5+ SadServers scenarios during W02–W03. Practice `set -euo pipefail` in every Bash script!

---

## 3. Git & GitHub — 9 Modules (`W03`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Interactive)** | **Learn Git Branching** (`learngitbranching.js.org`) | Visualizes `commit`, `branch`, `merge`, `rebase`, `cherry-pick`, `reset` live | Free |
| **Official Reference** | **Pro Git Book** (git-scm.com/book — Ch. 1, 2, 3, 6, 7) | Definitive free guide for internals & workflows | Free |
| **Video** | **Abhishek Veeramalla — DevOps Zero to Hero** (Git days) | Real-world branching strategies & interview Q&A | Free |
| **CI/CD Intro** | **GitHub Actions Docs** (`docs.github.com/actions`) | Quickstart for workflows, secrets, OIDC & PR checks | Free |

**How to study:** Finish *all* Learn Git Branching "Main" levels in 1 sitting before touching complex rebase conflicts.

---

## 4. GitLab CI/CD — 12 Modules (`W04`, `W14`, `W16`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary** | **TechWorld with Nana — GitLab CI/CD Full Course** (YouTube) | Clear end-to-end walkthrough: runners, `.gitlab-ci.yml`, stages, Docker deploy | Free |
| **Official Docs** | **GitLab CI/CD Docs** (`docs.gitlab.com/ee/ci/`) | Best YAML keyword reference (`rules`, `artifacts`, `cache`, `include`, `extends`) | Free |
| **Hands-On** | Free GitLab.com account + local Docker Runner | Execute real multi-stage Maven/TF/Ansible pipelines | Free |

**How to study:** Keep a working `.gitlab-ci.yml` template for (1) Maven build/test, (2) Terraform plan/apply, and (3) Ansible deploy.

---

## 5. Maven — 6 Modules (`W04`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary** | **Apache Maven Official Guides** (`maven.apache.org/guides/`) | Authoritative guide for `pom.xml`, lifecycle, scopes & plugins | Free |
| **Video Crash Course** | **Telusko / Durgesh Tiwari — Maven Crash Course** (YouTube) | Fast, clear visual walkthrough of `.m2`, `groupId/artifactId`, SNAPSHOT vs Release | Free |
| **Hands-On** | Local JDK + Maven CLI (`mvn archetype:generate`, `mvn clean test package`) | Real build muscle memory — inspect `~/.m2/repository` | Free |

**How to study:** Spend only **4–5 hrs total** — you need solid DevOps fluency (lifecycle, `settings.xml`, artifact repos, Docker/CI caching), not deep Java developer mastery.

---

## 6. AWS Solutions Architect — 32 Modules / 30+ Services (`W05–W08`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Free)** | **[Abhishek Veeramalla — AWS Zero to Hero Playlist](https://www.youtube.com/playlist?list=PLdpzxOOAlwvLNOxX0RfndiYSt1Le9azze)** + [GitHub Repo](https://github.com/iam-veeramalla/aws-devops-zero-to-hero) | Practical DevOps-first walkthrough with notes & projects | Free |
| **Official Training** | **[AWS Skill Builder](https://skillbuilder.aws)** + **[AWS Builder Center](https://builder.aws)** | 1,000+ free digital courses & official workshops | Free |
| **Best Paid (Deep)** | **Adrian Cantrill** (`learn.cantrill.io`) — SAA-C03 | Gold standard for real architecture & diagrams (best for long-term career) | Paid |
| **Best Paid (Fast)** | **Stephane Maarek** (Udemy) — AWS SAA-C03 | Concise, high-energy exam-focused delivery | Paid (wait for sale) |
| **Practice Exams (Gold)** | **[TutorialsDojo](https://tutorialsdojo.com)** — AWS SAA-C03 | Closest simulation + best explanations of why wrong choices fail | Paid (~$15) |

**How to study:** Always use Abhishek's playlist + AWS docs/workshops first. Enable **$5/$10 AWS Budget Alert** on Day 1 and tear down NAT GW/ALB/RDS/EC2 every Sunday!

---

## 7. Microsoft Azure — 30 Modules / 30+ Services (`W09–W12`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Free)** | **[Microsoft Learn — AZ-104 Path](https://learn.microsoft.com/en-us/credentials/certifications/azure-administrator/)** | Official free curriculum, architecture docs & integrated sandboxes | Free |
| **Best Video (Free)** | **John Savill's Technical Training** (YouTube — *Azure Master Class* + *AZ-104 Study Cram*) | Legendary whiteboard-level clarity for Entra ID, VNets, Storage, AppGW & HA | Free |
| **DevOps-Azure View** | **[Abhishek Veeramalla — Azure Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIcxgCUyBHVOcWs0Krjx9xR)** + [GitHub Repo](https://github.com/iam-veeramalla/Azure-zero-to-hero) | Practical AKS, Key Vault, Azure CLI & Terraform-on-Azure demos | Free |
| **Practice Exams (Gold)** | **[TutorialsDojo](https://tutorialsdojo.com)** — AZ-104 | Essential timed mock readiness before sitting the exam | Paid (~$15) |

**How to study:** Build your **AWS ↔ Azure 30-Service Comparison Matrix** as you learn each Azure module — it doubles retention AND wins multi-cloud interviews.

---

## 8. Terraform (IaC) — 18 Modules (`W13`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Free)** | **[Abhishek Veeramalla — Terraform Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvI0O4PeKVV1-yJoX2AqIWuf)** + GitHub Repo | Multi-cloud, remote backend, state locking, workspaces, modules & interviews | Free |
| **Official Tutorials** | **[HashiCorp Developer — Terraform Tutorials](https://developer.hashicorp.com/terraform/tutorials)** | Best hands-on CLI guides for AWS, Azure, state, drift & modules | Free |
| **Hands-On Sandbox** | **[KodeKloud Free Labs](https://kodekloud.com/pages/free-labs)** | Browser practice without cloud cost | Free |
| **Quality Tools** | `tflint`, `checkov` / `trivy config` | Real-world IaC linting & security scanning | Free |

---

## 9. Jenkins — 14 Modules (`W14`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Official)** | **[Jenkins Official Documentation & Tutorials](https://www.jenkins.io/doc/tutorials/)** | Clean step-by-step Declarative `Jenkinsfile`, agents & credentials guides | Free |
| **Video** | **Abhishek Veeramalla — DevOps Zero to Hero** (Jenkins CI/CD day) | End-to-end Docker agent + real pipeline interview Q&A | Free |
| **Hands-On** | Run Jenkins locally via **Docker Compose** + ngrok/webhook test | Safe zero-cost sandbox for Master-Agent & Multibranch pipelines | Free |

---

## 10. Docker — 18 Modules (`W15`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Official)** | **[Docker Documentation](https://docs.docker.com/)** (Get Started + Build/Multi-stage + Compose) | Best reference for `Dockerfile`, networking, volumes & security | Free |
| **Video** | **Abhishek Veeramalla — DevOps Zero to Hero** (Docker series) + **freeCodeCamp Docker** | Covers multi-stage distroless builds, networking & volumes cleanly | Free |
| **Hands-On Sandbox** | **[Play with Docker](https://labs.play-with-docker.com/)** & **[KodeKloud Free Labs](https://kodekloud.com/pages/free-labs)** | Instant browser-based Docker environments | Free |
| **Security Scanner** | **Trivy** (`aquasecurity.github.io/trivy`) | Industry-standard container CVE scanner for CI/CD gates | Free |

---

## 11. Ansible — 18 Modules (`W16`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Official)** | **[Ansible Documentation](https://docs.ansible.com/)** (Playbooks, Roles, Vault, Jinja2) | Authoritative syntax & variable precedence reference | Free |
| **Video** | **NetworkChuck — Ansible for Beginners** + **Abhishek Veeramalla Ansible days** | Fast, energetic onboarding + DevOps project context | Free |
| **Hands-On** | **Red Hat Developer Learning** + local Docker SSH targets (3 containers) | Safe idempotency & role testing without spinning up paid VMs | Free |
| **Quality Tools** | `ansible-lint` & `yamllint` | Enforces production-grade YAML & role standards | Free |

---

## 12. Kubernetes & CKA — 22 Modules (`W17` + `W18–W20`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Official)** | **[Kubernetes Documentation & Interactive Tutorials](https://kubernetes.io/docs/home/)** | Allowed *during* the CKA exam — master bookmarking & search early! | Free |
| **Hands-On (Free)** | **[Killercoda](https://killercoda.com)** & **[Play with Kubernetes](https://labs.play-with-k8s.com/)** | Real browser clusters + free CKA troubleshooting scenarios | Free |
| **Video (Free)** | **Abhishek Veeramalla — DevOps Zero to Hero** (K8s days) | Architecture, Services, Ingress, RBAC, ConfigMaps/Secrets, Monitoring | Free |
| **Best Paid (CKA Gold)** | **KodeKloud — CKA Course** (Mumshad Mannambeth) | Unmatched hands-on browser labs, Lightning Labs & Mock Exams | Paid |
| **Exam Simulator** | **[killer.sh](https://killer.sh)** (2 sessions included with CKA voucher!) | Harder than the real exam — pass ≥85–90% before sitting! | Included w/ exam |

---

## 13. Python for DevOps — 20 Modules (`W18`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (DevOps)** | **[Abhishek Veeramalla — Python for DevOps Playlist](https://www.youtube.com/playlist?list=PLdpzxOOAlwvKwTyYNJCUwGPvql0TrsPgv)** | Directly covers DevOps use cases, file ops, `Boto3`, Flask + GitHub-Jira | Free |
| **Core Foundations** | **Python for Everybody** (Dr. Charles Severance / freeCodeCamp) | Rock-solid fundamentals (data structures, OOP, exceptions) | Free |
| **Web/API Deep Dive** | **Miguel Grinberg — Flask Mega-Tutorial** (`blog.miguelgrinberg.com`) | Gold standard for REST APIs, webhooks & app structure | Free |
| **AWS SDK Docs** | **AWS Boto3 Official Documentation** | Exact method signatures for EC2/EBS/S3/IAM automation scripts | Free |

---

## 14. Prometheus & Grafana — 8 Modules (`W19`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Official)** | **[Prometheus Docs](https://prometheus.io/docs/introduction/overview/)** & **[Grafana Docs](https://grafana.com/docs/)** | Authoritative PromQL, Exporters, Alertmanager & dashboard reference | Free |
| **Video** | **Anton Putra** (YouTube — Prometheus/Grafana/K8s production setups) + **Abhishek Veeramalla Observability series** | Real production metrics, alerting & microservice dashboards | Free |
| **Hands-On** | Deploy **`kube-prometheus-stack`** Helm chart locally on `kind`/Minikube | Full realistic Prometheus + Alertmanager + Grafana lab for $0 | Free |

---

## 15. Generative AI, RAG & AIOps Capstone (`W20`)

| Type | Best Resource | Why Pick It | Cost |
|------|---------------|-------------|------|
| **Primary (Code-First)** | **[Microsoft — Generative AI for Beginners](https://github.com/microsoft/generative-ai-for-beginners)** | Complete open-source Python curriculum: LLMs, Prompting, Vector DBs & **RAG** | Free |
| **Short Courses** | **[DeepLearning.AI Short Courses](https://www.deeplearning.ai/short-courses/)** | *Prompt Engineering for Developers*, *Building Systems w/ API*, *RAG w/ Chroma/LangChain* | Free |
| **Agents & Open Models** | **[Hugging Face Agents Course](https://huggingface.co/learn/agents-course/)** + NLP Course | Practical tool-calling AI agents & free certificate of completion | Free |
| **UI Framework** | **Streamlit Official Docs & Gallery** (`docs.streamlit.io`) + freeCodeCamp Streamlit | Build & Dockerize your AIOps Runbook RAG Assistant UI in hours | Free |

---

## 16. Interview Prep, Soft Skills & Career (`W16–W22`)

| Pillar | Best Resource | Cost |
|--------|---------------|------|
| **DevOps Interview Bank** | **[iam-veeramalla/devops-interview-preparation-guide](https://github.com/iam-veeramalla/devops-interview-preparation-guide)** | Free |
| **System Design** | ByteByteGo (free blog/diagrams) + **AWS / Azure Architecture Centers** | Free |
| **ATS Resume** | **Jake's Resume** / clean single-column Overleaf or Google Docs template | Free |
| **Architecture Diagrams** | **Excalidraw** / **Draw.io** (`app.diagrams.net`) / Mermaid in Markdown | Free |

---

## 💰 Smart Budget Strategy (Choose Your Track)

| Track | Approx. Cost | What You Use |
|-------|--------------|--------------|
| **100% Free Core Track** | **₹0 / $0** *(only tiny cloud lab spend w/ budget alerts)* | Official Docs + Abhishek Veeramalla + John Savill + Professor Messer + MS Learn + AWS Skill Builder + Killercoda + Microsoft GenAI + DeepLearning.AI |
| **Smart-Spend Job-Switch Track** | **~₹4,000–₹6,000** *(excluding exam fees)* | Free Track **+** TutorialsDojo (AZ-104 & optional SAA-C03 mocks) **+** optional 1 month of KodeKloud before CKA |
| **Exam Fees (Optional Priority Order)** | **AZ-104 (~$165)** → **CKA (~$395, buy on promo!)** → **SAA-C03 (~$150)** | Always check KubeCon / Cyber Monday / employer vouchers before paying full price! |
