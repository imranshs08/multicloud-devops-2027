# Kubernetes (CKA Core & Production Operations) — Deep Field Manual & Visual Guide

> **Weeks:** `W10–W15` (**CKA Exam Target: Sun Apr 11, 2027 — 7 weeks before June!** · 106h) + `W22` buffer  
> **Domain:** Containers / Orchestration, Networking, Storage, RBAC, etcd & Troubleshooting  
> **Progress:** **0 / 4 resources watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## 1. Control Plane vs Worker Architecture & `etcd` Quorum

### Definition
**Kubernetes** is a declarative container orchestrator driven by continuous **reconciliation loops**: you submit desired state YAML to **`kube-apiserver`**, which validates AuthN/AuthZ/Admission and persists it to **`etcd`** (Raft consensus KV store). Controllers and `kubelet` constantly compare *actual* vs *desired* state and converge automatically.

### Analogy
**Cargo ship command:** **Control Plane** = bridge captain (`apiserver`), ship logbook (`etcd`), cargo planner (`scheduler`), and safety officers (`controllers`). **Worker Nodes** = cargo decks with deck foremen (`kubelet`), cranes (`containerd`), and traffic cops (`kube-proxy`). **Rule: nobody writes in the logbook (`etcd`) except the captain (`apiserver`)!**

![Kubernetes CKA Control Plane & Worker Node Architecture](images/k8s-architecture-cka.png)

### `etcd` Odd-Node Quorum Math (`N/2 + 1`)
- `3` nodes → quorum = **`2`** (survives **1** node loss)
- `5` nodes → quorum = **`3`** (survives **2** node losses)
- `4` nodes → quorum = **`3`** (still survives only **1** loss — worse than 3 for write latency!) → **ALWAYS deploy odd control-plane counts (3 or 5)!**

---

## 2. Workloads, Probes, QoS & Zero-Downtime Rolling Updates

| Workload | Use Case | Identity / Storage |
|----------|----------|--------------------|
| **Deployment** | Stateless APIs, web apps | Ephemeral, interchangeable Pods |
| **StatefulSet** | Postgres, Kafka, Redis, ZooKeeper | Sticky DNS (`db-0`), ordered start/stop, own PVC |
| **DaemonSet** | Fluent Bit, Prometheus Node Exporter, CNI | Exactly 1 Pod per node |
| **Job / CronJob** | Batch migrations, nightly backups | Runs to completion (`restartPolicy: OnFailure/Never`) |

### Production Deployment YAML (Zero-Downtime + Guaranteed QoS!)
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: payments-api
spec:
  replicas: 3
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0       # Zero capacity drop during rollout!
  selector:
    matchLabels: { app: payments-api }
  template:
    metadata:
      labels: { app: payments-api }
    spec:
      terminationGracePeriodSeconds: 30
      securityContext:
        runAsNonRoot: true
        runAsUser: 10001
      containers:
        - name: api
          image: ghcr.io/org/payments@sha256:replace_me
          ports: [{ containerPort: 8080 }]
          resources:
            requests: { cpu: "500m", memory: "512Mi" }
            limits:   { cpu: "500m", memory: "512Mi" }   # Guaranteed QoS!
          readinessProbe:
            httpGet: { path: /readyz, port: 8080 }
            periodSeconds: 5
          livenessProbe:
            httpGet: { path: /healthz, port: 8080 }      # NEVER check DB here!
            periodSeconds: 10
          lifecycle:
            preStop:
              exec: { command: ["sh", "-c", "sleep 5"] } # Drain LB race!
```
- **Probes Trap:** `readinessProbe` pulls a Pod out of Service Endpoints (safe!). **`livenessProbe` KILLS & restarts the container** — never point it at an external DB or a brief DB blip will restart every Pod in your cluster simultaneously (**cascading outage**)!
- **`preStop: sleep 5`:** Gives `kube-proxy`/ALB/Ingress time to remove the terminating Pod IP *before* the app stops listening (prevents intermittent `502`s during deploys!).

---

## 3. Networking, `NetworkPolicy`, RBAC & Storage
- **Services:** `ClusterIP` (internal VIP) · `NodePort` (`30000–32767`) · `LoadBalancer` (cloud NLB/ALB) · **Headless (`clusterIP: None`)** (returns direct Pod IPs via DNS for StatefulSets!).
- **CoreDNS format:** `<svc>.<namespace>.svc.cluster.local`.
- **First `NetworkPolicy` Trap:** Namespaces are allow-all by default. The moment you apply **ANY** `NetworkPolicy` selecting a Pod (even just Ingress), **unlisted traffic of that policy type flips to default-DENY** — remember to allow **CoreDNS egress (UDP/TCP 53)**!
- **Storage:** `PV` / `PVC` / `StorageClass` — use **`volumeBindingMode: WaitForFirstConsumer`** so PV is created in the **same AZ** as the Pod (prevents multi-AZ attach deadlocks!), and `reclaimPolicy: Retain` for prod DBs!

---

## 4. CKA Speed Commands (`etcd` Backup/Restore + RBAC + Upgrade!)
```bash
# Instant RBAC permission test (CKA essential!)
kubectl auth can-i create deployments --as=system:serviceaccount:dev:ci-bot -n dev

# etcd snapshot backup & restore (< 6 min goal!)
ETCDCTL_API=3 etcdctl snapshot save /tmp/etcd-bak.db \
  --endpoints=https://127.0.0.1:2379 \
  --cacert=/etc/kubernetes/pki/etcd/ca.crt \
  --cert=/etc/kubernetes/pki/etcd/server.crt \
  --key=/etc/kubernetes/pki/etcd/server.key

ETCDCTL_API=3 etcdctl snapshot restore /tmp/etcd-bak.db --data-dir=/var/lib/etcd-restored
# Point /etc/kubernetes/manifests/etcd.yaml hostPath to /var/lib/etcd-restored!

# Zero-downtime minor node upgrade sequence (drain -> upgrade kubeadm -> apply -> kubelet/kubectl -> uncordon)
kubectl drain node-1 --ignore-daemonsets --delete-emptydir-data
# ssh node-1: apt upgrade kubeadm -> kubeadm upgrade apply v1.xx.x -> upgrade kubelet/kubectl -> systemctl restart kubelet
kubectl uncordon node-1
```

---

## 5. Multi-Cloud & OpenShift Bridge
- **EKS (AWS) / AKS (Azure) / OpenShift 4 (Red Hat):** Managed control planes remove `etcd`/master ops — you manage node pools, IRSA / Workload Identity, addons, CSI drivers, and **`PodDisruptionBudget` (`PDB`)**. OpenShift adds **strict SCCs, internal Registry, `Routes`, and Operators**.

---

## 6. Real-World Production Incident Playbooks

### Incident A — Entire Fleet Starts Restarting Simultaneously During a Brief DB Maintenance
- **Symptom:** All 40 API Pods enter `CrashLoopBackOff` at once; DB CPU spikes 100% from reconnect storms!
- **Root Cause:** `livenessProbe` hit `/healthz`, which ran `SELECT 1` on PostgreSQL!
- **Fix:** Remove DB checks from `livenessProbe` (keep it checking *only* local process deadlock); move DB dependency checks to **`readinessProbe`** (or separate dep monitor)!

### Incident B — `Pod` Stuck `Pending` After Scaling Up Node Pool
- **Triage:** `kubectl describe pod <name>` → Events show `0/6 nodes are available: 3 Insufficient cpu, 3 node(s) had untolerated taint`.
- **Fix:** Either lower over-requested `resources.requests`, add matching `tolerations`, or check PVC AZ binding (`WaitForFirstConsumer`).

---

## 7. Senior 5-YOE / CKA Interview Questions & Model Answers

1. **Q: `readinessProbe` vs `livenessProbe` vs `startupProbe`?**  
   - **A:** **`startupProbe`** disables liveness checks until slow-starting apps (like Java/Spring) finish booting. **`readinessProbe`** gates Service Endpoint traffic — failures stop requests without killing the Pod. **`livenessProbe`** kills & restarts hung processes — never tie it to external dependencies like DBs or you'll trigger cascading restart storms.

2. **Q: CPU `limits` hit vs Memory `limits` hit?**  
   - **A:** Hitting CPU limits **throttles** the container via Linux CFS quota (higher latency, Pod stays alive!). Hitting Memory limits triggers **cgroup OOM Killer → `OOMKilled` (`exit 137`)** — container is immediately terminated and restarted.

3. **Q: Explain Kubernetes QoS classes and eviction order under node memory pressure.**  
   - **A:** **`BestEffort`** (no requests/limits — evicted **first**!) → **`Burstable`** (requests < limits — evicted second) → **`Guaranteed`** (`requests == limits` for both CPU & memory — evicted **last**, also required for CPU Manager static NUMA pinning!).

4. **Q: Why does a Deployment rollout still cause brief `502` errors on zero-downtime deploys?**  
   - **A:** `SIGTERM` reaches the Pod *in parallel* with EndpointSlice removal propagating to `kube-proxy`/ALB. Add **`lifecycle.preStop: sleep 5`** so the app keeps serving for 5s while load balancers drain the Pod IP, and set `maxUnavailable: 0`.

5. **Q: Static Pod vs regular Pod?**  
   - **A:** Static Pods (`kube-apiserver`, `etcd`, `scheduler`, `controller-manager`) are managed directly by **`kubelet`** reading YAML from `/etc/kubernetes/manifests/`, bypassing `apiserver` completely. Deleting their mirror Pod via `kubectl delete` immediately re-creates them; edit the manifest file on disk to modify or remove them.
