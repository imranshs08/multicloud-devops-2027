# 🔁 Spaced Recap & Retention Plan — Never Forget Older Topics Across 48 Weeks

> **The Problem:** Over an 11-month (`48-week · 960-hour`) plan, learning sequentially without structured review guarantees you forget Month 1–3 details by Month 8.
> **The Solution:** **144 hrs of built-in spaced recall** (inside your existing `20 hrs/wk`) **+ 4 optional 20-hr Cross-Stack Integration Recap Sprints (`+80 hrs` → `1,040 hrs` grand total!)** covering **BOTH technical recall AND blank-file hands-on execution!**

---

## 1. Exact Recap Time Budget

| Layer | Cadence | Exact Clock Slot | Duration | 48-Week Total | Mode |
|---|---|---|---|---|---|
| **`D+1` Daily Recall** | Mon–Fri | `09:45–10:00 AM` | `15 min/day` (`75m/wk`) | **60 hrs** *(built-in)* | Close notes → explain aloud + 3 random Q&As from yesterday |
| **`D+7` + `D+30` Spiral** | Every Sunday | `08:00–09:00 AM` | `60 min/wk` | **48 hrs** *(built-in)* | `30m` **Technical Q&As** (from 4 wks ago!) + `30m` **Blank-File Hands-On Drill** |
| **Monthly `D+90` Integration** | Last Sun of M2–M11 | `08:00–10:00 AM` | `2 hrs/mo` (`× 10`) | **20 hrs** *(built-in)* | Mini break-fix lab combining **old + current** skills |
| **Interactive Q&A Bank** | Every Sunday PM | `09:15–09:35 PM` | `20 min/wk` | **16 hrs** *(built-in)* | Shuffle & track mastery across **770 Senior Q&As** (`detail.html`) |
| **4 Dedicated Mega-Recaps (`R1–R4`)** | End of Q1–Q4 *(optional)* | 1 full weekend+ / quarter | `20 hrs × 4` | **+80 hrs** *(1,040h total)* | Full multi-tool build + break-fix simulation (ZERO AI!) |

---

## 2. The 4 Cross-Stack Hands-On Recap Sprints (`R1–R4` · 80 Optional Hours)

| Sprint | When | Duration | Skills Combined (Old + New!) | Hands-On Integration Mission |
|---|---|---|---|---|
| **R1 — Foundations + AWS + DB Ops** | After `W12` *(Mar 22–28 buffer option)* | **20 h** | Hardware/CIDR, Linux, Nginx, Bash, Git/GitLab, Maven, **AWS, DB Ops** | Deploy a 3-tier app behind Nginx + ALB + RDS Multi-AZ; **simulate 504 timeout, `lsof +L1` full disk, and restore an RDS snapshot**; rebuild CIDR split on paper! |
| **R2 — Multi-Cloud + IaC + CI/CD + Ansible** | After `W23` *(Jun 07–13 buffer option)* | **20 h** | AWS + Azure + **Terraform, Jenkins, GH Actions OIDC, Docker/SBOM, Ansible** | Provision VPC + VNet using reusable `for_each` TF modules via **keyless OIDC**, build non-root signed distroless image (`Trivy` + `cosign`), configure server with **`changed=0` Ansible**! |
| **R3 — DevSecOps + K8s + GitOps + Python + Obs** | After `W33` *(Aug 16–22 buffer option)* | **20 h** | **Vault/ESO, K8s Core, Helm/Kustomize, Argo CD, Python/Boto3, Prom/Loki/OTel** | Full GitOps cluster syncing secrets via **Vault + ESO**, Flask webhook wired to **OTel → Tempo + Loki + Prometheus SLO burn-rate alert**, + run **Boto3 `--dry-run` cleaner** with `pytest`! |
| **R4 — Grand All-Stack Simulation** | After `W48` *(Nov 29–Dec 05)* | **20 h** | **ALL 35 Skills** (Linux → AWS/Azure → TF/CI/CD → K8s/CKA → Obs/AI → **OpenShift 4**) | Timed 4-hr exam simulation: fix broken K8s static pod + `etcd` restore + deploy non-root **`restricted-v2` OpenShift** app w/ Re-encrypt Route + 60-min senior mock + 15-min blank-file drills! |

---

## 3. Golden Retention Rules
1. **Never only re-read notes.** Re-reading creates the illusion of mastery. Always **recall cold first**, then check notes for gaps.
2. **Every recap = 50% Technical + 50% Hands-On.** Pair 5 Q&As from `detail.html` with 1 real 30-min CLI/YAML/TF/Python drill.
3. **Track the "Red List."** Any question or command you miss twice goes into the **Top 3 Weak Questions** box on your printable PDF worksheet and automatically repeats **7 days later**.
4. **Combine old tools inside new labs.** Every Terraform lab must reuse CIDR math; every K8s lab must reuse Linux `lsof`/logs/DNS; every OpenShift lab must reinforce CKA RBAC/NetPol!

> **Interactive Rolling 48-Week Recap Matrix (with checkboxes saved in browser!):** [../recap-plan.html](../recap-plan.html)
