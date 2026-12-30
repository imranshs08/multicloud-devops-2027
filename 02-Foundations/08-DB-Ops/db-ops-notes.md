# Production DB Ops (RDS & PostgreSQL for SREs) — Deep Field Manual & Visual Guide

> **Week:** `W20` (20h) · **Domain:** Foundations / Stateful HA, Pooling, PITR, Indexing & Zero-Downtime Migrations  
> **Progress:** **0 / 3 videos watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## 1. Multi-AZ vs Read Replica vs Backups/PITR

### Definition
Production databases separate **Availability** (**Multi-AZ synchronous standby**, automatic failover, RPO ≈ `0`), **Read Scaling** (**Read Replicas**, asynchronous, eventual consistency), and **Disaster / Human-Error Recovery** (**Automated Snapshots + WAL archiving for Point-In-Time Recovery**).

### Analogy
**Bank branch:** **Multi-AZ** = locked twin safe in another building updated *before* saying "deposit complete!" · **Read Replica** = read-only scoreboard updated a second later so customers don't crowd the teller · **PITR** = continuous security video letting you rewind to `14:02:17` right before someone deleted a table!

![Production DB Ops (RDS / PostgreSQL): HA, Pooling & PITR](images/db-ops-ha-pooling-pitr.png)

---

## 2. Connection Pooling (`PgBouncer` / `RDS Proxy`), Bloat & Indexes
- **The K8s Connection Storm:** PostgreSQL forks **1 OS process per connection** (~5–10 MB RAM + lock contention!). `500 Pods × 10 pooled conns = 5,000 conns` → melts CPU on context switching!
  - **Fix:** Put **`PgBouncer` (transaction pooling mode)** or **AWS RDS Proxy** in front — multiplex 5,000 app connections down to **50–100 healthy DB backends**!
- **`MVCC` & `VACUUM`:** Updates/deletes in PostgreSQL leave **dead tuples** behind. Autovacuum cleans them and prevents catastrophic **Transaction ID (XID) Wraparound** shutdowns.
- **Zero-Downtime Index & Schema Migrations:**
  - Always use **`CREATE INDEX CONCURRENTLY`** (never blocks production writes!).
  - Use **Expand → Migrate → Contract** pattern: add nullable column → backfill in batches → deploy dual-read/write app → drop old column next release. Never rename/drop a live column in one deploy!

---

## 3. Runnable PostgreSQL SRE Diagnostic SQL
```sql
-- 1) Active queries running > 5s (spot locks & slow scans immediately!)
SELECT pid, now() - query_start AS duration, state, wait_event_type, left(query, 120)
FROM pg_stat_activity
WHERE state != 'idle' AND now() - query_start > interval '5 seconds'
ORDER BY duration DESC;

-- 2) Table bloat / dead tuples needing VACUUM
SELECT relname, n_live_tup, n_dead_tup, last_autovacuum
FROM pg_stat_user_tables ORDER BY n_dead_tup DESC LIMIT 10;

-- 3) Check replication lag (bytes & seconds) on primary/replica
SELECT client_addr, state, pg_wal_lsn_diff(pg_current_wal_lsn(), replay_lsn) AS lag_bytes
FROM pg_stat_replication;

-- 4) Safe zero-lock production index creation
CREATE INDEX CONCURRENTLY idx_orders_created_at ON orders (created_at);
```

---

## 4. Real-World Production Incident Playbooks

### Incident A — App Autoscaled to `120` Pods → Database Crashes With `too many clients already`
- **Root Cause:** Each Pod opened 10 direct PG connections (`1,200` total) exceeding `max_connections = 500`.
- **Fix & Prevention:** Deploy **PgBouncer / RDS Proxy**, cap app pool size (`2–5`), and alert on `pg_stat_activity / max_connections > 75%`.

### Incident B — `ALTER TABLE` Locked Production Writes for `4 Minutes` Causing API `504`s
- **Root Cause:** Migration ran `CREATE INDEX` without `CONCURRENTLY` (took a `SHARE` lock blocking `INSERT/UPDATE`!) or added a column with a volatile default.
- **Fix & Prevention:** Always set `SET lock_timeout = '2s';` in migrations, use **`CONCURRENTLY`**, and test migrations against a restored snapshot!

---

## 5. Senior 5-YOE Interview Questions & Model Answers

1. **Q: RDS Multi-AZ vs Read Replica — when do you use each?**  
   - **A:** **Multi-AZ** provides **High Availability** via synchronous replication to a standby in another AZ (RPO ≈ 0, auto failover in 1–2 min), and standard Multi-AZ standbys do **not** serve reads. **Read Replicas** use asynchronous replication to offload read-heavy traffic/analytics and can be promoted cross-region for DR (watch replication lag!).

2. **Q: Someone accidentally ran `DELETE FROM users;` in prod without a `WHERE` clause. How do you recover?**  
   - **A:** Use **Point-In-Time Recovery (`PITR`)** — restores your daily snapshot + replays archived WAL logs to a **NEW DB endpoint** right up to the exact second *before* the bad delete. Never overwrite the broken DB blindly; validate rows on the restored clone, then swap DNS/connection string cleanly.

3. **Q: Why do Kubernetes microservices need `PgBouncer` or `RDS Proxy` in front of PostgreSQL?**  
   - **A:** PostgreSQL uses a process-per-connection model; hundreds of autoscaling Pods quickly exhaust `max_connections` and burn CPU on scheduling/locks. Transaction-mode pooling shares a tiny pool of warm DB connections across thousands of app sockets — and RDS Proxy also cuts failover times.

4. **Q: What is `EXPLAIN (ANALYZE, BUFFERS)` and what red flag do you look for?**  
   - **A:** It executes the query and shows the real plan, rows, timing, and shared-buffer hits/reads. Major red flags: **`Seq Scan`** on million-row tables, massive `estimated` vs `actual` row mismatches (stale `ANALYZE` stats!), and `Sort Method: external merge Disk`.

5. **Q: Explain the Expand-and-Contract pattern for zero-downtime DB migrations.**  
   - **A:** Never rename or drop a column while old Pods still query it. Step 1 (**Expand**): add new column nullable; Step 2: deploy app writing both & backfill old rows; Step 3: switch reads to new column; Step 4 (**Contract**): drop old column in a later release.
