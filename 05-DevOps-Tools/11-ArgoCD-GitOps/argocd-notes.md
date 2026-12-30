# Argo CD (Pull-Based GitOps & Progressive Delivery) — Deep SRE Field Manual

> **Week:** `W33` · **Domain:** GitOps / Declarative Continuous Delivery, Drift Healing & Canary Rollouts

## 1. Plain-English Definition
**Argo CD** is a declarative, **pull-based GitOps** continuous delivery controller for Kubernetes and OpenShift. Instead of CI scripts pushing manifests *into* clusters using god-mode kubeconfigs, Argo CD runs *inside* the cluster, continuously compares live Kubernetes state against the desired state stored in Git (Helm, Kustomize, or plain YAML), reports `Synced`/`OutOfSync` and `Healthy`/`Degraded`, and automatically reconciles drift.

## 2. Real-World Analogy
Argo CD is **your car's cruise control set to 100 km/h**: Git stores the target speed (`100 km/h`), and Argo CD watches the speedometer continuously. Whether someone hits a hill (**manual `kubectl edit` drift**), hits a bump (**deleted Pod/ConfigMap**), or changes the dial (**new Git commit**), Argo CD smoothly restores the exact target state.

## 3. Visual Architecture
![Argo CD Pull-Based GitOps Loop](images/argocd-gitops-loop.png)

## 4. Deep Internals & Exact Numbers
Argo CD splits into **4 core components** inside the `argocd` namespace:

| Component | Role | Operational Watch-Out |
|-----------|------|-----------------------|
| **`argocd-server`** | Web UI, gRPC/REST API, SSO/OIDC & RBAC | Disable default `admin` password after SSO setup! |
| **`argocd-repo-server`** | Clones Git, runs Helm/Kustomize/Jsonnet to render YAML | CPU/memory spikes with huge monorepos — scale horizontally |
| **`argocd-application-controller`** | Reconciliation loop comparing Git desired vs K8s live | Default poll interval: **`180s` (3 min)** (`timeout.reconciliation`); shard for 100s of clusters! |
| **`argocd-redis`** | Caches rendered manifests & cluster state | HA mode recommended in prod (3 sentinels) |

**Sync Waves & Resource Hooks (Ordered Rollouts):**
Argo CD applies resources in ascending integer order of `argocd.argoproj.io/sync-wave`:
- Wave `-2`: Namespaces / CRDs / ResourceQuotas
- Wave `-1`: ConfigMaps / ExternalSecrets / RBAC
- Wave `0` *(default)*: DB migrations (`PreSync` Job hook!)
- Wave `1`: API Deployments / Services / Ingress
- Wave `2`: Post-deploy smoke test (`PostSync` Job hook!)

**Health & Sync Status Matrix:**
- `Synced` + `Healthy` = ideal steady state.
- `OutOfSync` + `Healthy` = Git commit or manual edit hasn't reconciled yet.
- `Synced` + `Degraded` = YAML applied cleanly, **but** Pods are `CrashLoopBackOff`, `ImagePullBackOff`, or failing readiness!

## 5. Worked Math & Scenarios
1. **Reconciliation Latency vs Git Webhook:** Polling every `180s` means an average commit sits `90s` (worst case `180s`) before Argo CD even notices it. Configuring a **GitHub/GitLab webhook** to `/api/webhook` cuts detection latency to **`< 2 seconds`** while reducing pointless `git ls-remote` API calls!
2. **Push vs Pull Blast Radius (Security):** In classic push CI, `1` compromised GitHub Actions runner holding a `cluster-admin` kubeconfig exposes *all* prod clusters immediately. With pull-based Argo CD, **zero prod kubeconfigs leave the cluster**, and CI only opens a PR to bump `newTag:` in the GitOps config repo (enforced by branch protection + CODEOWNERS!).
3. **App-of-Apps / `ApplicationSet` Scaling:** Manually creating `120` Argo CD `Application` CRDs (`40` microservices × `3` envs) creates drift itself. One **`ApplicationSet`** with a Git Directory Generator or Cluster Generator auto-creates & updates all `120` apps declaratively in `< 35 lines` of YAML!

## 6. Runnable Argo CD `Application` & `ApplicationSet` YAML
**Production `Application` Manifest (with Sync Policy, Retry & `ignoreDifferences`!):**
```yaml
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata:
  name: payments-prod
  namespace: argocd
  finalizers:
    - resources-finalizer.argocd.argoproj.io   # Safe cascade delete ONLY when intended!
spec:
  project: payments                            # RBAC & repo/namespace isolation!
  source:
    repoURL: https://github.com/org/gitops-config.git
    targetRevision: main
    path: apps/payments/overlays/prod
  destination:
    server: https://kubernetes.default.svc
    namespace: payments-prod
  syncPolicy:
    automated:
      prune: true                              # WARNING: double-check path before enabling!
      selfHeal: true                           # Reverts manual kubectl edits automatically
    syncOptions:
      - CreateNamespace=true
      - ServerSideApply=true                   # Required for huge CRDs (256 KB annotation cap!)
    retry:
      limit: 5
      backoff: { duration: 10s, factor: 2, maxDuration: 3m }
  ignoreDifferences:
    - group: apps
      kind: Deployment
      jsonPointers:
        - /spec/replicas                       # Let HPA own live replica count!
```

**Fast CLI Troubleshooting Commands:**
```bash
argocd app list
argocd app get payments-prod
argocd app diff payments-prod                  # Exact live vs Git diff before syncing
argocd app sync payments-prod --prune          # Manual sync if auto-sync paused
argocd app history payments-prod               # View previous Git revisions
argocd app rollback payments-prod <id>         # Emergency rollback (disable auto-sync first!)
```
*Watch gotcha:* If `auto-sync` is enabled, `argocd app rollback` is immediately overwritten back to `HEAD` on the next 3-min loop — always rollback by **`git revert`** in Git!

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Run **Argo CD** in EKS (or AWS-managed **EKS Capabilities** / self-hosted HA Helm) using IRSA for ECR/KMS; separate **app source repo** from **GitOps config repo**!
- **Azure:** AKS has **GitOps with Flux v2** as a built-in extension, OR deploy **Argo CD** via Helm using Workload Identity for ACR.
- **OpenShift:** **Red Hat OpenShift GitOps** is literally supported **Argo CD** packaged as an Operator (`openshift-gitops` namespace) — directly tested on **EX280 / multi-cluster ACM**!

## 8. Security, HA & Cost Notes
- **Always use `AppProject` boundaries:** Restrict allowed `sourceRepos`, target `destinations` (clusters + namespaces), and cluster-scoped resources per team — never dump every team in `default` project!
- **Secrets rule:** Never commit plaintext Secrets to GitOps repos. Combine Argo CD with **External Secrets Operator (ESO)** or **Sealed Secrets / SOPS**.
- **HA & Backup:** Deploy the `ha` manifest (`argocd-server` ×2, `repo-server` ×2, Redis HA) and back up `argocd` CRDs (`AppProject`, `Application`, `ApplicationSet`) via Velero/Git (Git already holds the apps!).

## 9. Two Real-World Production Incident Playbooks
### Incident 1: `prune: true` Accidentally Wiped a Staging Namespace!
- **Symptom:** All Deployments & Services in `staging` vanished seconds after a refactor PR merged.
- **Triage:** Check `argocd app history` and latest Git commit — the PR moved YAML from `apps/staging/` to `services/staging/` without updating `spec.source.path`.
- **Root Cause:** Argo CD saw an empty Git directory; with `automated.prune: true`, it faithfully reconciled desired empty state by deleting every managed live resource!
- **Fix:** Revert the Git commit immediately (or update `spec.source.path`), watch Argo CD recreate Deployments/Services. Restore any deleted PVCs from Velero/EBS snapshots.
- **Prevention:** Disable `prune: true` on stateful/data resources (`argocd.argoproj.io/sync-options: Prune=false`), use `PrunePropagationPolicy=foreground`, and require `argocd app diff` PR comments before merge!

### Incident 2: Argo CD Shows Perpetual `OutOfSync` Fighting With HPA!
- **Symptom:** Deployment `replicas` flip-flops between `2` (Git) and `12` (HPA) every 3 minutes, causing throttling spikes during peak load.
- **Triage:** `argocd app diff payments-prod` highlights only `/spec/replicas: 2 vs 12`.
- **Root Cause:** Git statically hardcodes `replicas: 2`, while HPA dynamically scales the live Deployment; `selfHeal: true` resets it back to `2` every reconciliation loop.
- **Fix:** Remove `replicas:` from the Git Deployment manifest (when HPA is present) **AND/OR** add `ignoreDifferences` on `/spec/replicas` with `RespectIgnoreDifferences=true` in `syncOptions`.
- **Prevention:** Standardize Helm/Kustomize templates with `{{- if not .Values.autoscaling.enabled }} replicas: ... {{- end }}`.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Why is pull-based GitOps (Argo CD) more secure than push-based CI/CD (`kubectl apply` from Jenkins/GHA)?**
   Push-based CI requires handing long-lived or high-privilege cluster credentials (`cluster-admin` kubeconfigs) to external build runners, making any compromised CI plugin or PR a direct path into production clusters. Pull-based Argo CD keeps all cluster credentials *inside* the cluster behind egress-only Git access, strictly separates **CI (build/test/scan)** from **CD (reconcile Git)**, and guarantees an immutable Git PR audit trail for every production change.
2. **What is the difference between `OutOfSync` and `Degraded` in Argo CD?**
   **Sync Status** (`Synced`/`OutOfSync`) compares the *declared YAML manifests* in Git against the live objects in the Kubernetes API server. **Health Status** (`Healthy`/`Progressing`/`Degraded`) inspects the *runtime condition* of those live objects (e.g., Ready replicas, CrashLoopBackOff, Pending PVCs). An app can be **`Synced` + `Degraded`** when your valid YAML applied cleanly but the container crashes on startup.
3. **Why should you roll back via `git revert` instead of `argocd app rollback`?**
   When `automated` sync is enabled, running `argocd app rollback` manually changes live state temporarily — and Argo CD immediately detects it as `OutOfSync` against Git `HEAD` and re-applies the broken commit 3 minutes later! `git revert` keeps Git as the single source of truth, triggers a clean audited rollout, and prevents future drift.
4. **How do you prevent HPA and Argo CD from fighting over `/spec/replicas`?**
   Either omit `.spec.replicas` completely from Git manifests whenever an HPA targets that Deployment, or configure `ignoreDifferences` for `jsonPointers: ["/spec/replicas"]` paired with `syncOptions: ["RespectIgnoreDifferences=true"]` so Argo CD ignores replica drift while still reconciling images, env vars, and resource limits.
5. **What is the difference between the App-of-Apps pattern and `ApplicationSet`?**
   **App-of-Apps** uses a root `Application` pointing to a Git folder containing child `Application` YAML files — simple, explicit, and great for small fleets. **`ApplicationSet`** is a controller that *generates* `Application` objects dynamically from templates using **Git, Cluster, List, or Pull-Request generators**, eliminating repetitive YAML when managing dozens of microservices across multiple clusters.
6. **Why does `ServerSideApply=true` matter for large CRDs in Argo CD?**
   Classic client-side `kubectl apply` embeds a full copy of the previous object inside the `kubectl.kubernetes.io/last-applied-configuration` annotation, which fails once an object exceeds Kubernetes' **262,144-byte (256 KB)** annotation limit (common for Prometheus/Istio CRDs!). `ServerSideApply=true` moves field ownership tracking into the API server's `.metadata.managedFields`, bypassing the annotation cap and eliminating conflict bugs cleanly.
