# Bash Scripting (Defensive SRE Automation) — Deep Field Manual & Visual Guide

> **Weeks:** `W03` (12h) + `W23` polish · **Domain:** Foundations / Defensive Shell Automation, Text & CI Glue  
> **Progress:** **0 / 2 videos watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## Table of Contents
1. [Strict Mode (`set -euo pipefail`), Quoting & Safety Traps](#1-strict-mode-quoting--safety-traps)
2. [Conditionals (`[[ ]]` vs `[ ]`), Arrays & Safe Loops](#2-conditionals-arrays--safe-loops)
3. [Functions, Exit Codes, `trap` Cleanup & Argument Parsing (`getopts`)](#3-functions-exit-codes-trap--getopts)
4. [Production Health-Check Script (Copy-Paste & `shellcheck` Clean!)](#4-production-health-check-script)
5. [Multi-Cloud & CI/CD Bridge](#5-multi-cloud--cicd-bridge)
6. [2 Real-World Production Incident Playbooks](#6-real-world-production-incident-playbooks)
7. [Senior 5-YOE Interview Questions & Model Answers](#7-senior-5-yoe-interview-questions--model-answers)

---

## 1. Strict Mode, Quoting & Safety Traps

### Definition
**Defensive Bash scripting** writes shell automation that **fails loudly on the first error**, rejects undefined variables, catches upstream pipeline failures, properly quotes every expansion, and cleans up temporary resources even when interrupted (`SIGINT`/`SIGTERM`/`ERR`).

### Analogy
Think of **`set -euo pipefail`** like **GFCI circuit breakers in your house**: without them, a frayed wire (**failed command or empty `$DIR` variable**) silently sparks inside the wall until the whole house burns down (**`rm -rf /`**!).

![Defensive Production Bash Script Anatomy](images/bash-strict-mode-anatomy.png)

### Exact Meaning of Every Strict Flag
- **`set -e` (`errexit`):** Stops script immediately when a command returns non-zero *(note: ignored inside `if`, `while`, `&&`/`||` conditions!)*.
- **`set -u` (`nounset`):** Fails immediately if you reference an unset variable (`$TYPO` instead of silently expanding to empty string!).
- **`set -o pipefail`:** Normally `curl bad | jq .` returns `jq`'s exit code (`0`!) — **`pipefail` returns the leftmost non-zero exit code in the pipe!**
- **Golden Quoting Rule:** Always quote `"$var"`, and protect destructive commands with **`${VAR:?msg}`** (aborts if unset OR empty!).
- **`$@` vs `$*`:** Always use **`"$@"`** (preserves each argument with spaces separately!) — `"$*"` mashes all args into one single string!

---

## 2. Conditionals, Arrays & Safe Loops

- **Use `[[ ... ]]`, never `[ ... ]` in Bash:** Handles empty vars without syntax errors, supports `&&`/`||`, globbing (`[[ $env == prod* ]]`), and regex (`[[ $tag =~ ^v[0-9]+\.[0-9]+$ ]]`).
- **Never parse `ls` or `for line in $(cat file)`!** Word-splitting breaks on filenames with spaces. Always use `while IFS= read -r line; do ... done < "$file"` or `find ... -print0 | while IFS= read -r -d '' f; do ... done`.
- **Use arrays** for dynamic CLI flags (`args=(--region us-east-1 --output json); aws ec2 describe-instances "${args[@]}"`).

```bash
# Parameter expansion cheatsheet (super clean, zero subshells!)
ENV="${DEPLOY_ENV:-dev}"              # default to 'dev' if unset/empty
NAME="${TARGET_DIR:?TARGET_DIR required!}"  # hard-fail if missing
FILE="/var/log/nginx/access.log"
echo "${FILE##*/}"                    # basename -> access.log
echo "${FILE%/*}"                     # dirname  -> /var/log/nginx
echo "${FILE%.log}.bak"               # swap ext -> /var/log/nginx/access.bak
```

---

## 3. Functions, Exit Codes, `trap` & `getopts`

- Use **`local`** inside every function so you never clobber globals.
- Return status (`0–255`) with `return`; emit data on `stdout` (logs go to **`>&2`**!).
- Register **`trap cleanup EXIT INT TERM`** right after creating temp files (`mktemp`) so orphaned locks/files disappear even on `Ctrl+C` or crash!
- Check **`$?` meanings:** `0` ok · `1` general error · `2` misuse · `126` not executable · `127` command not found · **`137`** `SIGKILL`/OOM · **`143`** `SIGTERM`.

---

## 4. Production Health-Check Script (`shellcheck` Clean!) & SRE Patterns

![Production Bash SRE Patterns: flock Mutex, Backoff, jq & trap Lifecycle](images/bash-pipelines-trap-flock-jq.png)

### Worked Math: Retry Timeout Budget & Parallel `xargs -P` Speedup
1. **Bounded API Retry Budget:** Suppose a CI deploy health-check runs `curl -fsS --connect-timeout 3 --max-time 10 --retry 3 --retry-delay 2 --retry-all-errors`. Worst-case total runtime = `(1 initial + 3 retries) × 10s + (2s + 4s + 8s backoff) = 54s` — guarantees a hung downstream endpoint never burns a 6-hour CI runner timeout!
2. **Parallel Host Audits (`xargs -P`):** Checking 20 hosts sequentially at `5s` each takes **`100s`**. Running `printf '%s\0' "${hosts[@]}" | xargs -0 -n1 -P 4 ./check.sh` completes in **`25s`** (`4×` faster) while capping concurrency at 4 so you don't trip cloud API rate limits.

### Non-Blocking `flock` Cron Guard + Safe `jq -er` Snippet
```bash
#!/usr/bin/env bash
set -euo pipefail

# Prevent overlapping cron runs using an atomic kernel lock (auto-released even on SIGKILL)
exec 9>/tmp/sre-sync.lock
flock -n 9 || { printf 'Already running; exiting cleanly.\n' >&2; exit 0; }

# Extract strictly ready instances with jq (-e fails on null/empty, -r outputs raw text)
curl -fsS --connect-timeout 3 --max-time 10 --retry 3 --retry-delay 2 \
  "https://api.github.com/repos/imranshs08/multicloud-devops-2027" \
  | jq -er '{repo: .full_name, default_branch: .default_branch}'
```

```bash
#!/usr/bin/env bash
set -euo pipefail

# Defaults
DRY_RUN=false
DISK_THRESHOLD=85
TMP_FILE=""

log() { printf '[%s] %s\n' "$(date -u +%Y-%m-%dT%H:%M:%SZ)" "$*" >&2; }

cleanup() {
  if [[ -n "$TMP_FILE" && -f "$TMP_FILE" ]]; then
    rm -f -- "$TMP_FILE"
  fi
}
trap cleanup EXIT INT TERM

usage() {
  printf 'Usage: %s [-n dry-run] [-t disk_threshold_pct] <url>\n' "$0" >&2
  exit 2
}

while getopts ":nt:h" opt; do
  case "$opt" in
    n) DRY_RUN=true ;;
    t) DISK_THRESHOLD="$OPTARG" ;;
    h) usage ;;
    *) usage ;;
  esac
done
shift $((OPTIND - 1))
[[ $# -eq 1 ]] || usage
TARGET_URL="$1"

TMP_FILE="$(mktemp)"
if [[ "$DRY_RUN" == true ]]; then
  log "DRY-RUN: would check $TARGET_URL and disk >= ${DISK_THRESHOLD}%"
  exit 0
fi

# 1) Disk check (root mount)
used_pct="$(df -P / | awk 'NR==2 {gsub(/%/,"",$5); print $5}')"
if (( used_pct >= DISK_THRESHOLD )); then
  log "ALERT: root disk at ${used_pct}% (threshold ${DISK_THRESHOLD}%)"
  exit 1
fi

# 2) Endpoint HTTP check with timeout & retries
http_code="$(curl -fsS -o "$TMP_FILE" -w '%{http_code}' --max-time 5 "$TARGET_URL")"
log "OK: disk=${used_pct}% url=${TARGET_URL} http=${http_code}"
```
```bash
bash -n healthcheck.sh && shellcheck healthcheck.sh   # syntax + static lint!
bash -x healthcheck.sh https://api.github.com         # trace every line
```

---

## 5. Multi-Cloud, Security, HA & FinOps Bridge
- **When Bash stops being the right tool:** Over ~150 lines, heavy JSON parsing, nested state, or multi-API error retries → switch to **Python + Boto3 / `azure-sdk`**!
- **Security:** Never pass secrets as CLI arguments (`curl -H "Authorization: Bearer $TOK"` leaks into `ps aux`!) — pass via stdin (`--config -`) or env vars; always double-quote `"$var"` and guard destructive paths with `${DIR:?}`.
- **HA & FinOps:** Wrap scheduled maintenance scripts in **`flock -n`** + bounded `--max-time` so runaway/overlapping cron jobs never OOM production nodes or burn CI runner minutes; gate every repo script with `bash -n && shellcheck`.

---

## 6. Real-World Production Incident Playbooks

### Incident A — Nightly Cleanup Script Wiped `/etc` & `/var`!
- **Symptom:** Cron ran `rm -rf $BUILD_DIR/*` when `BUILD_DIR` failed to load from `.env`.
- **Root Cause:** Missing `set -u` + unquoted `$BUILD_DIR` expanded to `rm -rf /*`!
- **Fix & Prevention:** Enforce `set -euo pipefail`, **`rm -rf -- "${BUILD_DIR:?}/"`**, `--dry-run` flag, and mandatory `shellcheck` pre-commit check.

### Incident B — Broken Backup Reported Green (`exit 0`) for 3 Weeks!
- **Symptom:** `pg_dump mydb | gzip > backup.sql.gz` succeeded in cron; on restore test, `.gz` was **0 bytes!**
- **Root Cause:** `pg_dump` failed with auth error, **but `gzip` succeeded on empty stdin and returned `0`!**
- **Fix & Prevention:** Add **`set -o pipefail`**, verify file size (`[[ -s "$file" ]]`), and run automated restore drills monthly!

---

## 7. Senior 5-YOE Interview Questions & Model Answers

1. **Q: Explain `set -euo pipefail` and one caveat of `set -e`.**  
   - **A:** `-e` exits immediately on non-zero status, `-u` errors on unset variables, and `-o pipefail` makes a pipeline fail if *any* stage fails (not just the last command). Caveat: `-e` is **disabled inside `if`, `while`, `&&`/`||` chains**, and subshells in certain contexts — always test critical scripts explicitly and lint with `shellcheck`.

2. **Q: Why is `rm -rf "${DIR:?}/"` safer than `rm -rf $DIR/`?**  
   - **A:** If `$DIR` is unset or empty, `$DIR/` expands to `/` and tries to wipe the entire filesystem. Adding quotes prevents word splitting on spaces, and **`${DIR:?}`** forces Bash to abort immediately with a clear error message if `DIR` is unset or empty.

3. **Q: How do you safely loop over filenames that may contain spaces or newlines?**  
   - **A:** Never use `for f in $(ls ...)`. Use **`find "$dir" -type f -print0 | while IFS= read -r -d '' f; do ... done`**, which delimits records with NUL bytes (`\0`) — the only character guaranteed never to appear in a POSIX filename.

4. **Q: Why use `trap cleanup EXIT INT TERM` in production scripts?**  
   - **A:** It guarantees your cleanup function runs whether the script finishes normally (`EXIT`), fails under `set -e`, receives `Ctrl+C` (`INT`), or is stopped by `systemd`/Kubernetes (`TERM`) — preventing leaked temp files, dangling cloud locks, or partial uploads.

5. **Q: Exit code `127` vs `126` vs `137` vs `143`?**  
   - **A:** `127` = command not found (`$PATH` missing); `126` = file found but not executable (`chmod +x` or wrong CPU arch); `137` = killed by **`SIGKILL` (`128+9`)**, typically OOMKilled; `143` = terminated politely by **`SIGTERM` (`128+15`)**.

6. **Q: Why is `flock -n` far safer than checking `[ -f /tmp/job.pid ]` to stop overlapping cron jobs?**  
   - **A:** Checking and creating a `.pid` file is non-atomic (two jobs can collide in a race condition) and crashes leave stale `.pid` files behind that permanently block future runs until manually deleted. `flock -n` acquires an **atomic kernel-level file lock** on an open file descriptor — if the process crashes or receives `SIGKILL`, the kernel immediately closes the FD and releases the lock cleanly.

7. **Q: Why should you parse API JSON with `jq -er` instead of `grep`/`awk`, and why avoid passing tokens directly on a `curl` command line?**  
   - **A:** `grep`/`awk` break silently whenever JSON key order, whitespace, or escaping changes; `jq -er` parses JSON structurally, strips quotes (`-r`), and exits non-zero on `null`/`false` (`-e`) so `set -e` catches missing fields immediately. Passing tokens as CLI flags exposes them to local users via `/proc/<PID>/cmdline` and `ps aux`; feed sensitive headers over stdin (`curl -K -`) or environment-backed SDK calls instead.
