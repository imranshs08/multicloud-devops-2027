# HashiCorp Vault & External Secrets Operator (ESO) — Deep SRE Field Manual

> **Weeks:** `W30–W31` · **Domain:** DevSecOps / Zero-Trust Secrets Management, Dynamic Credentials & PKI

## 1. Plain-English Definition
**HashiCorp Vault** is a centralized secrets, identity, and encryption platform that protects static credentials (`kv-v2`), generates **short-lived dynamic credentials** on demand (PostgreSQL, AWS STS, PKI mTLS certs) that auto-revoke when their TTL expires, and provides Encryption-as-a-Service (`transit`). **External Secrets Operator (ESO)** is a Kubernetes controller that watches `ExternalSecret` CRDs, authenticates to Vault (or AWS Secrets Manager / Azure Key Vault), and syncs secret values into native Kubernetes `Secret` objects so **zero secret values ever touch Git**.

## 2. Real-World Analogy
Vault is a **high-security bank vault with a built-in keycard printer**: instead of giving every contractor a permanent photocopy of the master door key, the guard checks their badge (Kubernetes ServiceAccount JWT) and prints a **1-hour hotel keycard** that locks itself automatically when the shift ends. **ESO** is the armored courier carrying those updates cleanly to your pod's mailbox.

## 3. Visual Architecture
![HashiCorp Vault & ESO Architecture](images/vault-eso-architecture.png)

## 4. Deep Internals & Exact Numbers
| Concept | Default / Port | Exact Production Behavior |
|---------|---------------|---------------------------|
| **API / Raft Ports** | `8200` / `8201` | `8200` = HTTPS client/CLI API; `8201` = cluster Raft consensus & forwarding |
| **HA Quorum (Raft)** | `3` or `5` nodes | `3` nodes tolerate **1** failure; `5` nodes tolerate **2** failures (`⌊(N-1)/2⌋`) |
| **Sealed State** | `HTTP 503` | Storage encrypted on disk; until unsealed, Vault cannot decrypt its **Root Key** |
| **Shamir Threshold** | `3 of 5` shares | Default split for manual unseal (painful on K8s restarts — use **Auto-Unseal**!) |
| **KV v2 Versioning** | Last `10` versions | Supports soft-delete, undelete, destroy, and atomic check-and-set (`cas`) |
| **Dynamic Lease TTL** | `1h` def / `24h` max | Auto-revoked at expiry (`DROP ROLE` in DB!) unless renewed |

**ESO Sync vs Vault Agent Sidecar Injector:**

| Trade-off | External Secrets Operator (ESO) | Vault Agent Injector (Sidecar) |
|-----------|--------------------------------|-------------------------------|
| **Where secret lands** | Native K8s `Secret` (stored in `etcd`) | In-memory `tmpfs` (`/vault/secrets/app`) |
| **Dynamic rotation** | Refreshes K8s Secret (`refreshInterval`); needs Reloader to restart pod | Re-renders file live on disk + optional reload signal |
| **App coupling** | Zero (apps just read env vars or mounted Secret) | Slightly higher (annotations + reload handling) |
| **Footprint** | 1 lightweight cluster controller | 1 extra sidecar container per pod (RAM/CPU overhead!) |
| **etcd Risk** | **Must enable etcd KMS encryption at rest!** | Never hits `etcd` at all (strongest zero-trust!) |

## 5. Worked Math & Scenarios
1. **Dynamic DB Credential Blast Radius:** An app normally uses a static password rotated every `365 days`. Switching to Vault `database` engine with `default_ttl="1h"` cuts exposure window by `(365 × 24) / 1 = 8,760×` — a leaked credential dies within 60 minutes (or **instantly** via `vault lease revoke`).
2. **DB Connection Limit Check (Dynamic Roles):** `40` API pods × `2` overlapping creds during renewal = `80` active PostgreSQL roles briefly during rotation windows. Ensure `max_connections` accounts for `pods × pool_size × 1.25` (plus PgBouncer!) or dynamic lease spikes exhaust connections.
3. **Raft Storage & Snapshot Sizing:** `500` secrets × `4 KB` avg × `10` versions = `~20 MB` active state, plus audit logs (~`2–10 GB/day` sent off-node to Loki/S3). Always snapshot hourly (`vault operator raft snapshot save`) and test restore quarterly!

## 6. Runnable CLI, Policy & Kubernetes ESO YAML
**Vault Policy (strict least-privilege KV v2 — note `/data/` prefix!):**
```hcl
# payments-read.hcl
path "secret/data/prod/payments/*" {
  capabilities = ["read"]
}
path "secret/metadata/prod/payments/*" {
  capabilities = ["list"]
}
```
```bash
# 1. Write policy & bind to Kubernetes ServiceAccount (zero static tokens!)
vault policy write payments-read payments-read.hcl
vault write auth/kubernetes/role/payments-app \
  bound_service_account_names=payments-sa \
  bound_service_account_namespaces=prod \
  policies=payments-read \
  ttl=1h

# 2. Verify KV v2 write/read & check seal status
vault status
vault kv put secret/prod/payments/db host=rds.internal password="$DB_PASS"
vault kv get -format=json secret/prod/payments/db | jq -r '.data.data.host'
```
*Watch gotcha:* KV **v2** API paths require `data/` for reads/writes and `metadata/` for list/delete — forgetting `/data/` returns silent `403 permission denied`!

**ESO `ClusterSecretStore` + `ExternalSecret` (safe to commit in Git!):**
```yaml
apiVersion: external-secrets.io/v1beta1
kind: ClusterSecretStore
metadata:
  name: vault-backend
spec:
  provider:
    vault:
      server: "https://vault.vault.svc:8200"
      path: "secret"
      version: "v2"
      auth:
        kubernetes:
          mountPath: "kubernetes"
          role: "eso-reader"
          serviceAccountRef:
            name: external-secrets
            namespace: external-secrets
---
apiVersion: external-secrets.io/v1beta1
kind: ExternalSecret
metadata:
  name: payments-db-creds
  namespace: prod
spec:
  refreshInterval: 1h
  secretStoreRef:
    name: vault-backend
    kind: ClusterSecretStore
  target:
    name: payments-db-secret
    creationPolicy: Owner
  data:
    - secretKey: DB_PASSWORD
      remoteRef:
        key: prod/payments/db        # NOTE: ESO adds /data/ automatically for v2!
        property: password
```

## 7. Multi-Cloud & SRE Bridge
- **AWS Native Pair:** AWS Secrets Manager (auto-rotation Lambda) / SSM Parameter Store (free standard tier) + **AWS KMS** for Vault Auto-Unseal + **IRSA / EKS Pod Identity**.
- **Azure Native Pair:** **Azure Key Vault** + RBAC mode + **Workload Identity** + **Key Vault** key for Vault Auto-Unseal.
- **OpenShift:** Red Hat **External Secrets Operator** integrates seamlessly with Vault, CyberArk, or AWS/Azure secrets using `ServiceAccount` projected JWT tokens.

## 8. Security, HA & Cost Notes
- **Never run `-dev` mode in prod:** Dev mode stores secrets in plaintext RAM, skips TLS, sets root token `root`, and disables auth.
- **Always revoke Initial Root Token** after bootstrapping admin OIDC/LDAP auth (`vault token revoke <root>`). Break-glass emergency root tokens are generated on demand with `vault operator generate-root` (requires quorum of unseal/recovery keys).
- **Enable Audit Device (`file`/`socket`)** — *critical gotcha:* if the audit log disk fills up (`100%`), Vault **refuses ALL requests (fail-closed)** for compliance! Ship logs via `stdout`/Fluent Bit to S3/Loki.
- **FinOps:** Open-source Vault (or **OpenBao**, Linux Foundation fork under MPL 2.0) costs `$0` license vs AWS Secrets Manager (`$0.40/secret/mo + $0.05/10k API calls`).

## 9. Two Real-World Production Incident Playbooks
### Incident 1: Every App Returns `HTTP 503` After EKS Node Maintenance
- **Symptom:** Vault pods are `Running` (`0/1 Ready`), ESO reports `Vault is sealed`, new pods fail to start.
- **Triage:** `kubectl exec -n vault vault-0 -- vault status` → shows `Sealed: true`, `Seal Type: shamir`.
- **Root Cause:** Cluster used manual Shamir unseal instead of Cloud KMS Auto-Unseal; node drain restarted all 3 Vault pods, sealing them.
- **Fix:** Gather 3 key custodians to run `vault operator unseal <share>` on each pod (unseals Raft standby automatically once leader recovers).
- **Prevention:** Migrate Seal stanza to `awskms` / `azurekeyvault` **Auto-Unseal**, add `PodDisruptionBudget` (`minAvailable: 2`), and alert on `vault_core_unsealed == 0`.

### Incident 2: Vault Freezes Completely Despite Healthy CPU & RAM
- **Symptom:** Login and secret reads hang or return `500`; `vault status` succeeds.
- **Triage:** Check `df -h` on Vault audit volume and logs for `failed to write to audit log`.
- **Root Cause:** Audit log file hit `100%` disk full. Vault fails *closed* by design so no un-audited secret access can occur.
- **Fix:** Rotate/truncate old audit logs cleanly (`logrotate` + `kill -HUP $(pidof vault)`), or mount a second enabled audit device to unblock immediately.
- **Prevention:** Enable audit logging to `stdout` (collected by Loki/CloudWatch), add disk-usage alert at `75%`, and never leave only a single unrotated file audit sink.

## 10. Senior 5-YOE Interview Q&As (Model Answers)
1. **Explain the difference between Vault's Unseal Key, Recovery Key, and Root Key.**
   Vault encrypts all storage data using a **Data Encryption Key (DEK)** inside the storage barrier, protected by the **Root Key**. With manual Shamir sealing, the Root Key is split into **Unseal Keys** (e.g., 3-of-5 needed to decrypt it on startup). When using **Cloud KMS Auto-Unseal**, AWS KMS or Azure Key Vault decrypts the Root Key automatically, and those Shamir shares become **Recovery Keys** used strictly for high-privilege operations like `generate-root` or disaster rekeying.
2. **Why choose External Secrets Operator (ESO) over Vault Agent Sidecar (or vice versa)?**
   ESO keeps app pods lightweight (no extra sidecar memory per pod) and works identically with Vault, AWS Secrets Manager, or Azure Key Vault via one CRD (`ExternalSecret`). However, ESO writes values into native Kubernetes `Secret` objects in `etcd`, so **etcd encryption at rest (KMS)** and strict RBAC (`list`/`get` secrets denied) are mandatory. Vault Agent Sidecar avoids `etcd` completely by rendering secrets into in-memory `tmpfs`, making it preferable for ultra-sensitive workloads or apps that natively hot-reload rotated credential files.
3. **Why does a Vault KV v2 policy return `403 permission denied` even when the path looks right?**
   The #1 culprit is omitting the **`/data/`** segment introduced in KV v2. A secret shown in the CLI as `secret/prod/app` actually lives at `secret/data/prod/app` for `read`/`create`/`update`, and `secret/metadata/prod/app` for `list`/`delete`. Always double-check capabilities (`read`, `list`, `create`, `update`, `delete`) with `vault token capabilities <path>`.
4. **How do dynamic database credentials work, and what happens if Vault goes down for 5 minutes?**
   When a pod requests creds from `database/creds/payments`, Vault executes a SQL `CREATE ROLE` with a unique username, random password, and **Lease TTL** (e.g., `1h`), returning them to the pod. Existing leases keep working during a brief Vault outage until their TTL expires! Only *new* pods or *expired* renewals fail until Vault returns, and once the lease expires Vault automatically runs `DROP ROLE` so zero orphaned accounts survive.
5. **Can a Pod just read a rotated Secret automatically after ESO updates it?**
   Only if the secret is mounted as a **volume file** (kubelet eventually updates the symlink in ~60–90s, though the *app itself* must re-read the file). Environment variables (`envFrom`) **never** update inside a running Linux process! Pair ESO with **Stakater Reloader** (or Helm checksum annotations) to trigger a graceful rolling restart whenever the K8s Secret changes.
6. **What is the operational danger of committing an audit log device on local disk?**
   Vault strictly **fails closed**: if *every* configured audit device fails to write (e.g., disk hits 100%), Vault refuses all incoming secret/auth requests to guarantee zero un-audited operations. Production teams write audit logs to `stdout`/syslog or run redundant audit devices with `logrotate` and disk-usage alerts at 75%.
