# Docker (Multi-Stage, Overlay2, Security & Debugging) — Deep Field Manual & Visual Guide

> **Weeks:** `W09` (22h) + `W28` DevSecOps · **Domain:** Containers / Build Optimization, Internals & Hardening  
> **Progress:** **0 / 2 videos watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## 1. Containers vs VMs, Image Layers & Multi-Stage Builds

### Definition
A **Docker container** is a standard Linux process isolated by **namespaces** (`pid`, `net`, `mnt`, `ipc`, `uts`, `user`) and capped by **cgroups** (`cpu`, `memory`, `blkio`), sharing the **host Linux kernel**. Images are stacked immutable **read-only layers** (`Overlay2` copy-on-write) plus one thin writable container layer removed on container stop/rm.

### Analogy
**Baking a cake:** Stage 1 (**Builder**) uses giant messy bowls, flour bags, mixers, and ovens (**SDK, compilers, `gcc`, `maven`, `npm`**). Stage 2 (**Runtime / Distroless**) puts **ONLY the finished cake** inside a clean display box — **97% smaller, faster to ship, and zero tools left inside for attackers!**

![Docker Multi-Stage Builds, Overlay2 Layers & Security](images/docker-multistage-layers.png)

### Production-Grade Multi-Stage Dockerfile (Copy-Paste Ready!)
```dockerfile
# syntax=docker/dockerfile:1
# Stage 1: Build (cached deps layer FIRST for blazing CI speed!)
FROM golang:1.23-alpine AS builder
WORKDIR /src
COPY go.mod go.sum ./
RUN go mod download
COPY . .
RUN CGO_ENABLED=0 GOOS=linux go build -trimpath -ldflags="-s -w" -o /out/server ./cmd/server

# Stage 2: Minimal distroless non-root runtime (~20 MB, ZERO shell!)
FROM gcr.io/distroless/static-debian12:nonroot
COPY --from=builder /out/server /server
USER 65532:65532
EXPOSE 8080
ENTRYPOINT ["/server"]
```
*(Remember `.dockerignore`! Exclude `.git`, `.env`, `node_modules`, `target/`, `*.tfstate`, `tests/`!)*

---

## 2. `CMD` / `ENTRYPOINT` Exec Form (`SIGTERM` Trap!) & Hardening
- **Exec form (`ENTRYPOINT ["/server"]`):** Runs your binary as **PID 1** → receives Kubernetes **`SIGTERM (15)`** directly for clean graceful shutdown!
- **Shell form (`CMD /server`):** Wraps in `/bin/sh -c "/server"` → shell swallows `SIGTERM` → Pod hangs for 30s (`terminationGracePeriodSeconds`) then gets violently **`SIGKILL`ed (exit `137`)**!
- **Security Hardening Checklist:**
  - Never run as `root` (`USER 10001` or `:nonroot`; OpenShift SCC enforces random non-root UIDs!).
  - Pass build-time tokens via **BuildKit `--mount=type=secret`**, NEVER `ENV`/`ARG` (leaks forever in `docker history`!).
  - Use `--read-only` root filesystem + `--cap-drop=ALL` + pinned base image **digest (`@sha256:...`)**.
  - Scan every image with **Trivy** before pushing to ECR/ACR!

---

## 3. Essential Commands & Multi-Cloud / K8s Bridge
```bash
docker buildx build --platform linux/amd64,linux/arm64 -t myrepo/app:1.0 .
docker history --no-trunc myrepo/app:1.0         # audit layer bloat & secrets!
docker stats --no-stream                         # live CPU/RAM/Net/Block I/O
docker inspect --format '{{.State.ExitCode}} {{.State.OOMKilled}}' <ctr>
docker system df && docker system prune -af      # reclaim dangling layers/cache!
```
- **AWS / Azure / K8s:** Images push to **ECR / ACR / Harbor**; Kubernetes runs them via **`containerd` (CRI)**, NOT the Docker daemon (`crictl ps`, `crictl logs`).

---

## 4. Real-World Production Incident Playbooks

### Incident A — Pods Always Take Exactly 30 Seconds to Restart During Rolling Deploys
- **Root Cause:** Dockerfile used **shell form** `CMD npm start` instead of exec form `CMD ["node", "server.js"]`, so `/bin/sh` swallowed `SIGTERM` until Kubernetes sent `SIGKILL` (`137`).
- **Fix:** Switch to exec form + verify graceful shutdown signal handler in app code.

### Incident B — CI Docker Build Re-downloads 800 MB of Dependencies Every Commit
- **Root Cause:** `COPY . .` came *before* `RUN pip install` / `mvn dependency:go-offline`, invalidating cache whenever any code file changed!
- **Fix:** Copy manifest files (`requirements.txt` / `package.json` / `pom.xml`) **first**, install deps, *then* `COPY . .` + enable BuildKit registry cache (`--cache-from`/`--cache-to`).

---

## 5. Senior 5-YOE Interview Questions & Model Answers

1. **Q: Why does a Docker container fail to stop cleanly and exit with `137`?**  
   - **A:** Either it hit its **cgroup memory limit (`OOMKilled`)**, OR its Dockerfile used **shell form** (`CMD app`) so `/bin/sh -c` became PID 1 and swallowed `SIGTERM (15)` — causing Docker/K8s to kill it with **`SIGKILL (9)`** (`128+9 = 137`) after the grace period. Always use **exec form** (`ENTRYPOINT ["/app"]`).

2. **Q: `ARG` vs `ENV` — and why must secrets NEVER go in either?**  
   - **A:** `ARG` exists only during `docker build`; `ENV` persists into the running container. **Both** are permanently baked into image layer metadata and visible via `docker history` / `docker inspect`. Use **BuildKit `--mount=type=secret`** at build time and Vault/ESO/Secrets Manager at runtime.

3. **Q: Explain `Overlay2` and why deleting a 500 MB file in a later `RUN` layer doesn't shrink the image.**  
   - **A:** Image layers are immutable. Deleting a file in Layer 2 simply writes a tiny **whiteout marker** hiding it — the original 500 MB still lives in Layer 1! Chain download + extract + delete inside a **single `RUN` command** (`&& rm -rf ...`) or use a **multi-stage build**.

4. **Q: What's the difference between `COPY` and `ADD`?**  
   - **A:** Always prefer **`COPY`** — predictable local copy only. `ADD` has implicit magic (auto-extracts `.tar` archives and fetches remote URLs without checksum verification), which can introduce bloat or supply-chain risks.

5. **Q: Why switch from `ubuntu:latest` to `distroless` non-root?**  
   - **A:** Distroless drops shells, `apt`, `curl`, and compilers — slashing image size by **80–95%**, cutting CVE attack surface dramatically, speeding up pod autoscaling pulls, and preventing post-exploitation *"shell inside container"* pivots.
