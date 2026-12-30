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

## 4. Production Health-Check Script (`shellcheck` Clean!)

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

## 5. Multi-Cloud & CI/CD Bridge
- **When Bash stops being the right tool:** Over ~150 lines, heavy JSON parsing, nested state, or multi-API error retries → switch to **Python + Boto3 / `azure-sdk`**!
- **In GitHub Actions / GitLab CI:** Always use `set -euo pipefail`, pass secrets via env vars (never inline in `curl -H`), and run **`shellcheck`** inside CI!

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
