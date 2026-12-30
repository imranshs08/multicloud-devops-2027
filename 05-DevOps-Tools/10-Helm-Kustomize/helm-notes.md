# Helm 3 & Kustomize (Kubernetes Packaging & Overlays) — Deep SRE Field Manual

> **Week:** `W32` · **Domain:** GitOps & K8s Delivery / Templating, Releases, Rollbacks & Multi-Env Overlays

## 1. Plain-English Definition
**Helm 3** is the package manager for Kubernetes ("`apt` / `brew` for K8s") that bundles parameterized manifests (`Chart.yaml`, Go `templates/*.yaml`, and `values.yaml`) into versioned **Releases** tracked inside namespace Secrets (`sh.helm.release.v1.*`), supporting atomic upgrades, OCI registry hosting, and instant rollbacks. **Kustomize** (built directly into `kubectl -k`) takes raw, valid Kubernetes YAML in a `base/` directory and applies clean declarative patches per environment (`overlays/dev`, `overlays/prod`) with **zero templating syntax**.

## 2. Real-World Analogy
**Helm** is a **franchise restaurant kit** — one standardized blueprint where you pass a small config card (`values-prod.yaml`: seats = 80, region = EU) to stamp out identical stores with versioned remodel history. **Kustomize** is **tracing paper placed over an architectural drawing** — the base plan stays 100% readable, and each environment's overlay only writes the exact sticky-note changes (`replicas: 5`, `imageTag: v2.4.1`).

## 3. Visual Architecture
![Helm 3 vs Kustomize Architecture](images/helm-kustomize-flow.png)

## 4. Deep Internals & Exact Numbers
| Feature | Helm 3 | Kustomize (`kubectl -k`) |
|---------|--------|--------------------------|
| **Core Mechanism** | Go `text/template` + Sprig functions | Strategic Merge & JSON 6902 patches |
| **State Storage** | Gzipped base64 Secret `sh.helm.release.v1.<rel>.v<N>` | **None** (stateless client-side render) |
| **Max Release Size** | **1 MB** (K8s etcd Secret size limit!) | No release Secret limit |
| **CRDs on Upgrade** | **Does NOT upgrade `crds/` folder automatically!** | Applies CRDs cleanly like any resource |
| **Rollback** | `helm rollback <rel> <rev>` | `git revert` + `kubectl apply -k` |
| **Hash-Suffix ConfigMap** | Requires manual `checksum/config: {{ sha256sum }}` | **Automatic** via `configMapGenerator`! |
| **Server Component** | **None!** (Tiller removed in Helm 3 — uses caller RBAC) | **None** (embedded in `kubectl`) |
| **Best Use Case** | Distributing reusable 3rd-party/platform charts | Org-internal microservices & env overrides |

**Helm Release Lifecycle Hooks (Ordered Execution):**
`pre-install` → **install manifests** → `post-install` (DB migrations, smoke tests) · `pre-upgrade` → **upgrade** → `post-upgrade` · `pre-delete` → `post-delete`. Use `"helm.sh/hook-delete-policy": before-hook-creation,hook-succeeded` so completed Job pods don't linger forever!

**Key Helm Default Flags You Must Know:**
- `--atomic` implies `--wait` and **automatically rolls back** if pods aren't Ready before `--timeout` (default `5m0s`).
- `--history-max 10` caps old release Secrets (default `10`; set `0` = unlimited, risking `etcd` bloat!).
- `helm.sh/resource-policy: keep` prevents `helm uninstall` from deleting critical PVCs or Stateful DB Secrets.

## 5. Worked Math & Scenarios
1. **Release Secret `etcd` Bloat Math:** A team deploys `30` microservices × `50` upgrades without `--history-max` (`--history-max=0`) × `200 KB` gzipped Secrets = **`300 MB`** sitting inside `etcd` (slowing leader elections and snapshots!). Keeping default `--history-max 10` trims that to **`60 MB`**.
2. **Chart Template Debug & Render Timing:** Running `helm upgrade --install` directly against prod risks partial failure mid-way. Dry-running `helm template` (`~80ms`) + `helm diff upgrade` (`~1.2s`) catches missing required values and unintended Deployment selector changes (which are **immutable!**) before hitting the API server.
3. **ConfigMap Generator Rolling Restart:** Editing a ConfigMap directly leaves running pods holding stale config. Kustomize's `configMapGenerator` appends a 10-char SHA suffix (`app-cfg-8t9d2f7k4c`), forcing the Deployment pod template hash to change and triggering a zero-downtime `RollingUpdate` automatically!

## 6. Runnable Helm & Kustomize Commands / YAML
**Production Helm Safe Upgrade Pipeline:**
```bash
helm lint ./charts/payments -f values-prod.yaml
helm template payments ./charts/payments -n prod -f values-prod.yaml > /tmp/rendered.yaml
helm diff upgrade payments ./charts/payments -n prod -f values-prod.yaml   # requires helm-diff plugin
helm upgrade --install payments ./charts/payments \
  --namespace prod --create-namespace \
  -f values-prod.yaml \
  --atomic --timeout 5m --history-max 10
```
*Watch flags:* If a previous Helm upgrade crashed or timed out, `helm status payments -n prod` may show `STATUS: pending-upgrade` — inspect `helm history`, then run `helm rollback payments <last-deployed-rev> -n prod`!

**OCI Registry Push (AWS ECR / Azure ACR — modern Helm 3 standard):**
```bash
helm package ./charts/payments                          # Creates payments-1.4.0.tgz
helm push payments-1.4.0.tgz oci://<acct>.dkr.ecr.us-east-1.amazonaws.com/charts
```

**Kustomize `overlays/prod/kustomization.yaml` (clean, readable, zero Go-template pain):**
```yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: prod
resources:
  - ../../base
images:
  - name: ghcr.io/org/payments
    newTag: "2.4.1"
configMapGenerator:
  - name: payments-config
    literals:
      - LOG_LEVEL=info
      - FEATURE_CANARY=true
patches:
  - target:
      kind: Deployment
      name: payments-api
    patch: |-
      - op: replace
        path: /spec/replicas
        value: 5
```
Preview before applying: `kubectl kustomize overlays/prod | less` → then `kubectl apply -k overlays/prod`.

**Best-of-Both Pattern (Helm + Kustomize / Argo CD):** Render an upstream Helm chart (`prometheus-stack`) and patch one org-specific `PodDisruptionBudget` or `NetworkPolicy` cleanly via Kustomize `helmCharts:` or Argo CD multi-source!

## 7. Multi-Cloud & SRE Bridge
- **AWS:** Store packaged Helm charts as **OCI artifacts in Amazon ECR** alongside container images (one IAM policy, KMS encryption, scanning).
- **Azure:** Push Helm charts to **Azure Container Registry (ACR)** (`az acr login` + `helm push oci://...`).
- **OpenShift:** OpenShift supports Helm 3 natively (`helm` CLI + Developer Console catalog), plus **OpenShift Templates** (legacy) and **Kustomize** via OpenShift GitOps (Argo CD).

## 8. Security, HA & Cost Notes
- **Never commit plaintext secrets in `values-prod.yaml`!** Pass runtime secrets via **ESO / Vault**, or encrypt files with **SOPS + KMS/age** (`helm-secrets` plugin).
- **Pin chart versions explicitly** (e.g., `--version 61.3.0`) — floating latest versions silently pull breaking CRD/API changes during autoscaled rebuilds or DR restores.
- **Verify chart provenance** (`helm verify` / OCI `cosign` signatures) and render `helm template` through **Trivy config / Kyverno / Checkov** before prod rollout.

## 9. Two Real-World Production Incident Playbooks
### Incident 1: `Error: UPGRADE FAILED: another operation (install/upgrade/rollback) is in progress`
- **Symptom:** CI deploy pipeline fails repeatedly after a runner OOM/network drop killed a prior `helm upgrade` mid-flight.
- **Triage:** Run `helm history <release> -n prod` → latest revision stuck in `STATUS: pending-upgrade`.
- **Root Cause:** Helm wrote the `pending-upgrade` Secret lock before streaming manifests, then the CI client died before marking it `deployed` or `failed`.
- **Fix:** Inspect cluster resources first (`kubectl get deploy,pod -n prod`), then run `helm rollback <release> <last-good-rev> -n prod` (preferred over blindly deleting the pending Secret!).
- **Prevention:** Always run `helm upgrade --atomic --timeout 5m` from stable in-cluster runners (or **Argo CD**) so disconnects never orphan half-finished client releases.

### Incident 2: `helm upgrade` Succeeded, Yet New Controller Crashed with Missing CRD Field!
- **Symptom:** Upgraded `cert-manager` / `prometheus-operator` chart cleanly, but controller pod logs `unknown field "foo" in v1.ServiceMonitor`.
- **Triage:** Compare CRD schema in cluster (`kubectl get crd servicemonitors.monitoring.coreos.com -o yaml`) vs the new chart's `crds/` directory.
- **Root Cause:** By design, **Helm 3 installs `crds/` on first install ONLY** — `helm upgrade` intentionally skips updating CRDs to prevent accidental cluster-wide schema deletion!
- **Fix:** Explicitly apply updated CRDs first (`kubectl apply --server-side -f <chart>/crds/`), then re-run `helm upgrade`.
- **Prevention:** Track CRD updates in release runbooks (or deploy CRDs as a dedicated Argo CD app with `Replace=true` / `ServerSideApply=true`).

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **What changed architecturally between Helm 2 and Helm 3?**
   Helm 2 relied on an in-cluster server pod called **Tiller**, which typically ran with `cluster-admin` privileges — creating a massive security blast radius. Helm 3 completely removed Tiller, executing directly as a client using the caller's own **kubeconfig RBAC**. Helm 3 also moved release state Secrets into the target release namespace (instead of `kube-system`), added JSON Schema validation (`values.schema.json`), and adopted native **OCI registry** support.
2. **When do you pick Helm vs Kustomize vs both?**
   Use **Helm** when packaging reusable, configurable software distributed to multiple teams or pulling third-party charts (`ingress-nginx`, `kube-prometheus-stack`) where versioned releases and hooks shine. Use **Kustomize** for internal microservices and per-environment overrides (`dev`/`staging`/`prod`) where plain YAML readability beats complex Go-template conditionals. In production, many SRE teams **combine both**: consume upstream Helm charts and layer org-wide policies via Kustomize or Argo CD.
3. **Why didn't my Deployment restart when I updated a ConfigMap managed by Helm?**
   Kubernetes only triggers a Deployment rolling update when `.spec.template` changes — modifying a referenced ConfigMap alone does not alter the pod template spec. In Helm, add an annotation `checksum/config: {{ include (print $.Template.BasePath "/configmap.yaml") . | sha256sum }}` inside `.spec.template.metadata.annotations` so any ConfigMap edit changes the pod template hash and rolls pods automatically (or use Kustomize's `configMapGenerator` / Stakater Reloader).
4. **Why should you watch `helm.sh/resource-policy: keep` and `--history-max`?**
   `helm uninstall` deletes every object listed in the release manifest — including PVCs and Stateful data — unless annotated with `helm.sh/resource-policy: keep`. Meanwhile, each release revision creates a compressed Kubernetes `Secret` stored in `etcd`; keeping `--history-max` bounded (default `10`) prevents hundreds of historical Secrets from bloating `etcd` snapshots and degrading API server performance.
5. **What does `--atomic` do in `helm upgrade --install`?**
   `--atomic` automatically sets `--wait`, watching Pods/Jobs/Deployments until they report Ready within `--timeout` (default `5m`). If *any* resource fails readiness or times out, Helm automatically executes a rollback to the previous `deployed` revision (or purges resources on a failed first install), preventing broken half-rolled-out releases from lingering in production.
6. **Why does Helm refuse to release a chart over 1 MB?**
   Helm stores the entire rendered release manifest (compressed and base64-encoded) inside a single Kubernetes `Secret` (`sh.helm.release.v1.*`), and `etcd` enforces a default **1.5 MB** object limit (making ~1 MB compressed/encoded the practical ceiling). Fix oversized charts by splitting monolithic charts into smaller sub-releases, pruning massive embedded static files/CRDs, or moving large configs into external storage/S3.
