# Red Hat OpenShift 4 (EX280 Administration) — Deep SRE Field Manual

> **Weeks:** `W44–W48` · **Domain:** Enterprise Kubernetes / EX280 Certification, Operators, Routes, SCCs & Day-2 Ops

## 1. Plain-English Definition
**Red Hat OpenShift 4 (OCP)** is an enterprise-hardened Kubernetes platform built on **Red Hat Enterprise Linux CoreOS (RHCOS)** — an immutable, container-optimized OS managed declaratively by **Machine Config Operators (MCO)**. It bundles everything enterprises otherwise assemble by hand: built-in **OAuth authentication**, **Projects** (Namespaces + RBAC), **HAProxy Routes** (TLS Ingress), **Security Context Constraints (SCCs)**, an internal **Container Registry**, **OperatorHub/OLM**, **Prometheus/Alertmanager/LokiStack**, and **OpenShift GitOps (Argo CD)**.

## 2. Real-World Analogy
Think of upstream **Kubernetes** as a bare **Linux kernel**: ultra-powerful, yet you must pick your own installer, init system, login manager, package manager, firewall, and monitoring stack. **OpenShift 4** is **RHEL (Red Hat Enterprise Linux)** — one opinionated, security-hardened, fully supported enterprise distribution where the OS, cluster operators, registry, auth, routing, and monitoring upgrade together smoothly with a single command!

## 3. Visual Architecture
![Red Hat OpenShift 4 Architecture](images/openshift-4-architecture.png)

## 4. Deep Internals & Exact Numbers (EX280 Core Matrix!)
| OpenShift Concept | Upstream K8s Equivalent | Key EX280 Fact |
|-------------------|------------------------|----------------|
| **`Project`** | `Namespace` | Adds team annotations, self-provisioning & default Network/RBAC boundaries |
| **`Route`** | `Ingress` | Managed by built-in **HAProxy Router**; supports **Edge, Passthrough, Re-encrypt** TLS |
| **`SCC` (`restricted-v2`)** | Pod Security Admission | Runs every pod as a **random non-root UID** inside **group `0` (`root`)**! |
| **`ClusterOperator` (`co`)** | Core add-ons | Check health via `oc get co` (`AVAILABLE=True, PROGRESSING=False, DEGRADED=False`) |
| **`MachineConfigPool` (`mcp`)** | Node OS updates | Rolling immutable RHCOS updates + kernel tuning (`oc get mcp`) |
| **`Internal Registry` + `ImageStream`** | External ECR/ACR | Tracks image digests automatically & triggers rollouts on new tags |
| **`OAuth` (`htpasswd`/LDAP/OIDC)** | External auth plug-in | Built-in identity provider config via `OAuth/cluster` CR in `openshift-config` |
| **Managed Cloud OCP** | EKS / AKS | **ROSA** (Red Hat OpenShift Service on AWS) · **ARO** (Azure Red Hat OpenShift) |

**The 3 OpenShift Route TLS Termination Modes (EX280 Guaranteed Question!):**
1. **Edge:** TLS terminates at HAProxy Router → plain HTTP to Pod inside cluster (easiest, most common).
2. **Passthrough:** Encrypted TCP passes straight through Router untouched → TLS terminates **inside the Pod** (zero proxy visibility, end-to-end encrypted).
3. **Re-encrypt:** Router terminates client TLS → **re-encrypts with internal service CA cert** → sends HTTPS to Pod (best zero-trust balance — still supports HTTP headers/sticky cookies!).

## 5. Worked EX280 Scenarios & Math
1. **Random UID `Permission Denied` Fix (Why It Happens!):** Project `payments` gets assigned UID range `1000670000/10000`. A standard Docker Hub Nginx image tries to bind port `80` (privileged `< 1024`) and write `/var/cache/nginx` owned by `root:root` (`755`). Under `restricted-v2` SCC, OpenShift runs the container as UID **`1000670000`, GID `0`** → instant **`Permission Denied`**!
   - **Correct Fix (Never grant `anyuid`!):** Listen on **`8080`** + set `chgrp -R 0 /var/cache/nginx /var/log/nginx && chmod -R g=u ...` in Dockerfile!
2. **etcd Quorum & Control Plane Sizing:** Always deploy **`3` control-plane (master) nodes** (tolerates 1 failure: `⌊(3-1)/2⌋ = 1`) with fast local NVMe/SSD (`fsync < 10 ms` p99!) — slow disk causes etcd leader flaps and API server freezes!
3. **Quota + LimitRange Safety:** Namespace `ResourceQuota` blocks *every* pod creation without explicit CPU/RAM requests/limits! Pair every `ResourceQuota` with a default **`LimitRange`** so forgotten pod specs still schedule safely.

## 6. Runnable `oc` EX280 Exam Command Playbook (High-Speed Reference!)
```bash
# 1. Auth & Cluster Health Triage (First 60 Seconds!)
oc whoami --show-server
oc get nodes
oc get co                                         # ClusterOperators health
oc get mcp                                        # MachineConfigPools (RHCOS rollouts)
oc get csr                                        # Pending node certs? Approve: oc adm certificate approve <csr>

# 2. Projects, RBAC & HTPasswd / Groups
oc new-project payments-prod --description="Payments API"
oc adm policy add-role-to-user admin alice -n payments-prod
oc adm groups new dev-leads alice bob
oc adm policy add-role-to-group edit dev-leads -n payments-prod
oc adm policy who-can delete pods -n payments-prod

# 3. Deploy & Expose Route (Edge TLS)
oc create deploy web --image=registry.access.redhat.com/ubi9/nginx-120 --port=8080
oc expose deploy web --port=8080
oc create route edge web --service=web --hostname=web.apps.cluster.example.com

# 4. Quotas, LimitRanges & Non-Root SCC Inspection
oc create quota team-quota --hard=cpu=4,memory=8Gi,pods=10 -n payments-prod
oc describe pod <pod> | grep -i scc               # See exact SCC assigned!
oc get scc restricted-v2 -o yaml | head -n 40
# Inspect logs & troubleshoot in 1 command:
oc adm top pods -n payments-prod
oc debug node/<node-name>                         # Launches safe root chroot troubleshooting pod!
```
*EX280 golden trick:* Enable bash completion + use `oc explain route.spec.tls` whenever you forget a YAML field name! **Backup `etcd` cleanly on a master node:** `oc debug node/<master> -- chroot /host /usr/local/bin/cluster-backup.sh /home/core/assets/backup`.

## 7. Multi-Cloud & SRE Bridge
- **AWS → OpenShift:** **ROSA (Red Hat OpenShift Service on AWS)** — jointly managed by Red Hat SRE + AWS; uses **STS (IAM OIDC)** + EBS `gp3` + ELB/NLB + integrated into AWS billing.
- **Azure → OpenShift:** **ARO (Azure Red Hat OpenShift)** — jointly managed by Microsoft + Red Hat; integrates Entra ID, Azure Disks/Files, Private VNet.
- **Upstream K8s → OpenShift Skill Transfer:** All **CKA** skills (`Deployment`, `Service`, `NetworkPolicy`, `RBAC`, `PVC`, `HPA`, `StatefulSet`) work **100% identically** using `oc` (superset of `kubectl`!).

## 8. Security, HA & Cost Notes
- **Never delete `kubeadmin` until OAuth (`htpasswd`/`LDAP`/`OIDC`) works AND a `cluster-admin` user is verified in a separate terminal!** (Lockout risk!)
- **Never blindly run `oc adm policy add-scc-to-user anyuid -z default`!** It turns the entire namespace into root-capable pods. Grant dedicated `ServiceAccount` minimal SCC only for legacy vendor agents that truly cannot be fixed.
- **NetworkPolicies:** Default OpenShift SDN/OVN-K allows cross-project traffic unless you apply `default-deny` + explicit allow `NetworkPolicy` objects!
- **FinOps:** OpenShift subscriptions bill per **core / vCPU pair** on worker nodes (control plane / infra nodes marked correctly don't consume workload core licenses when sized properly — check Red Hat subscription terms!).

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Upstream Docker Hub App Fails With `Permission denied` on OpenShift!
- **Symptom:** App works perfectly on EKS/AKS/laptop Docker, yet enters `CrashLoopBackOff` on OpenShift logging `Permission denied: '/app/tmp'` or `bind() to 0.0.0.0:80 failed (13: Permission denied)`.
- **Triage:** `oc describe pod <pod>` → `openshift.io/scc: restricted-v2`, UID `1000670000`.
- **Root Cause:** Image assumed UID `0` (root) and privileged port `80`; OpenShift enforces arbitrary non-root UID + unprivileged port `>= 1024`.
- **Fix:** Update Dockerfile to listen on `8080`, set writable dirs owned by **group `0` (`chgrp -R 0 /app/tmp && chmod -R g=u /app/tmp`)**, rebuild & push — zero SCC weakening needed!
- **Prevention:** Test every container locally with `docker run --user 1000670000:0 ...` in CI before shipping to OpenShift!

### Incident 2: `ClusterOperator` `ingress` / `authentication` Shows `DEGRADED=True` After Certificate Expiry
- **Symptom:** `oc get co` shows `authentication Degraded=True`; users see `503` or TLS errors logging into the Console.
- **Triage:** `oc describe co authentication` + `oc get pods -n openshift-authentication` + check `oc get events -n openshift-config`.
- **Root Cause:** Custom wildcard TLS Secret referenced by `IngressController/default` or `APIServer/cluster` expired or lacked the intermediate CA bundle.
- **Fix:** Create new Secret with full chain (`tls.crt` + intermediate + `tls.key`), patch `IngressController` / `OAuth` reference, and verify `oc get co` flips back to `Available=True, Progressing=False, Degraded=False`.
- **Prevention:** Automate certificate rotation with **cert-manager Operator** + alert when `cert_expiry_days < 21`!

## 10. Senior 5-YOE / EX280 Interview Q&As (Model Answers)
1. **What are the top 5 differences between OpenShift 4 and vanilla Kubernetes?**
   (1) Runs on immutable **RHCOS** managed declaratively by Machine Config Operator (`mcp`) rather than arbitrary manually patched nodes; (2) adds **`Project`** (Namespace + RBAC isolation) and **`Route`** (built-in HAProxy TLS ingress); (3) enforces **`restricted-v2` SCCs** by default (arbitrary non-root UID in GID `0`); (4) ships integrated **OAuth**, **Internal Registry + ImageStreams**, **OperatorHub/OLM**, and **Monitoring/GitOps**; (5) offers seamless atomic Day-2 cluster upgrades via `ClusterVersionOperator`.
2. **Explain Edge vs Passthrough vs Re-encrypt TLS termination on OpenShift Routes.**
   **Edge** terminates HTTPS at the HAProxy Router and sends plain HTTP inside the pod network — simplest setup. **Passthrough** never decrypts at the Router, forwarding raw TLS straight to the pod for strict end-to-end encryption. **Re-encrypt** terminates client TLS at the Router and opens a *second* TLS connection to the pod using internal cluster CA certs — combining zero-trust encrypted pod traffic with Router-level HTTP inspection/headers!
3. **A developer asks you to grant `privileged` or `anyuid` SCC because their container fails with `Permission denied`. How do you respond?**
   Refuse `privileged`/`anyuid` as a knee-jerk fix — it breaks container isolation and lets a compromised app gain host/root rights. Instead, explain that `restricted-v2` runs containers as a **random UID in group `0`**, have them switch from port `80` → `8080` and add `chgrp -R 0 <dir> && chmod -R g=u <dir>` in the Dockerfile (testable locally with `docker run --user 1000990000:0`). Reserve a custom minimal SCC on a dedicated ServiceAccount only as a documented last resort for vendor appliances.
4. **What is the role of `oc get co`, `oc get mcp`, and `oc get csr` during cluster troubleshooting?**
   `oc get co` (**ClusterOperators**) shows health of every core OpenShift subsystem (`etcd`, `kube-apiserver`, `ingress`, `authentication`, `monitoring`). `oc get mcp` (**MachineConfigPools**) shows whether worker/master nodes are smoothly applying immutable RHCOS/kernel updates (`UPDATING`/`DEGRADED`). `oc get csr` checks pending **Certificate Signing Requests** — a classic cause when a newly added worker node stays `NotReady` until its kubelet CSRs are approved!
5. **What happens if you add a `ResourceQuota` to a Project without a `LimitRange`?**
   Once a `ResourceQuota` enforces CPU or memory totals (`requests.cpu`, `limits.memory`), the API server **rejects every Pod/Deployment** that omits explicit resource requests/limits! Adding a default **`LimitRange`** automatically injects sane baseline requests/limits onto underspecified containers so developers aren't blocked while protecting cluster capacity.
6. **How do you safely configure `htpasswd` authentication and remove `kubeadmin` without locking yourself out?**
   Generate the bcrypt htpasswd file, load it into a Secret in `openshift-config`, patch `OAuth/cluster` referencing that Secret, wait for `authentication` ClusterOperator pods to roll cleanly, verify logging in as the new `cluster-admin` user **in a second separate terminal/browser**, and *only then* delete `secret/kubeadmin -n kube-system`.
