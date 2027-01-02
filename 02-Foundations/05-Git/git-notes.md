# Git (Internals, Rebase, Recovery & Team Workflows) — Deep Field Manual & Visual Guide

> **Week:** `W03` (shared 10h w/ GitHub) · **Domain:** Foundations / Source Control & Disaster Recovery  
> **Progress:** **0 / 2 videos watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## Table of Contents
1. [Git 4 Areas & Snapshot DAG Internals](#1-git-4-areas--snapshot-dag-internals)
2. [Branching, `merge` vs `rebase`, Fast-Forward & Squash](#2-branching-merge-vs-rebase)
3. [Undo Matrix: `restore`, `reset` (`--soft`/`--mixed`/`--hard`) & `revert`](#3-undo-matrix-reset-vs-revert)
4. [`cherry-pick`, `stash`, `reflog` & `bisect` Rescue Tools](#4-rescue-tools-cherry-pick-stash-reflog--bisect)
5. [Conflict Resolution, Tags, `.gitignore` & Secret Purge](#5-conflicts-tags-gitignore--secret-purge)
6. [2 Real-World Production Incident Playbooks](#6-real-world-production-incident-playbooks)
7. [Senior 5-YOE Interview Questions & Model Answers](#7-senior-5-yoe-interview-questions--model-answers)

---

## 1. Git 4 Areas & Snapshot DAG Internals

### Definition
**Git** is a distributed **content-addressable filesystem** storing project history as a **DAG (*Directed Acyclic Graph*)** of immutable commits. Each commit stores a SHA-1/256 hash, metadata, parent commit pointer(s), and a **complete tree snapshot** (unchanged files reuse existing **blob** pointers — not diff stacks!).

### Analogy
**Shipping boxes:** **Working Directory** = items loose on your desk · **Staging Area (Index)** = items neatly packed inside the open box · **Local Repo (`.git`)** = sealed, labeled archive box on your shelf · **Remote (`origin`)** = off-site warehouse.

![Git 4 Areas, Merge vs Rebase & Reset vs Revert](images/git-workflow-rebase-reset.png)

---

## 2. Branching, `merge` vs `rebase`

- **Branch** = just a tiny 41-byte file containing a commit SHA! Creating a branch is instant ($O(1)$).
- **`git fetch` vs `git pull`:** `fetch` downloads remote commits safely **without touching your branch**; `pull` = `fetch` + `merge` (prefer **`git pull --rebase`** on feature branches to avoid noisy merge commits!).
- **`git merge`:** Joins two branches creating a **merge commit** (preserves true timeline; safe on shared `main`).
- **`git rebase`:** Replays your commits **one by one with NEW SHAs** on top of `main` (clean linear history; **never rebase shared/pushed `main`**!).
- **Force-push safely:** Always **`git push --force-with-lease`** (refuses to overwrite a teammate's new commits!) — never blind `git push --force`!

```bash
# Clean PR update workflow before merging
git fetch origin
git rebase origin/main
# Resolve any conflicts -> git add <file> -> git rebase --continue
git push --force-with-lease
```

---

## 3. Undo Matrix: `reset` vs `revert`

| Command | Moves Branch? | Keeps Edits Staged? | Keeps in Working Dir? | Safe on Shared `main`? |
|---------|---------------|---------------------|------------------------|------------------------|
| **`git reset --soft HEAD~1`** | Yes | **Yes** | Yes | No (local only) |
| **`git reset --mixed HEAD~1`** | Yes | No | **Yes** | No (local only) |
| **`git reset --hard HEAD~1`** | Yes | **No (WIPED!)** | **No (WIPED!)** | No (local only) |
| **`git revert <sha>`** | Adds NEW commit | — | — | **YES! (Gold standard)** |

---

## 4. Rescue Tools: `cherry-pick`, `stash`, `reflog` & `bisect`

![Git Internals (Blob/Tree/Commit DAG), Binary Bisect & Reflog Rescue](images/git-dag-bisect-reflog-recovery.svg)

### Worked Math & Branching Model Comparison
1. **`git bisect` Binary Search Complexity:** Finding 1 broken commit across `1,024` commits takes at most $\lceil \log_2(1024) \rceil = \mathbf{10}$ automated test runs (vs `~512` average linear checks). Across `65,536` commits, it takes only **`16`** runs!
2. **Object Deduplication:** Because Git hashes blobs by content (`SHA-1/SHA-256`), committing a 1-line edit in a 5,000-file repo creates **1 new blob + a few updated tree objects**, reusing `4,999` existing blob pointers at zero extra storage cost.

| Model | Branch Lifespan | Release Cadence | Merge Conflict Risk | Best Fit |
|-------|-----------------|-----------------|---------------------|----------|
| **Trunk-Based Development** | `< 1–2 days` | Continuous (`main` always deployable) | **Very Low** | Modern SaaS, Kubernetes/GitOps, high-DORA teams |
| **Git Flow** | Days to weeks (`develop`, `release/*`) | Scheduled versioned releases | Medium–High | Packaged binaries / multi-version enterprise software |

```bash
# Hotfix 1 single commit onto release branch
git switch release/v2.1 && git cherry-pick <commit-sha>

# Park unfinished WIP (including untracked files!)
git stash push -u -m "wip: ingress timeout"
git stash list && git stash pop

# Recover a "deleted" branch or accidental git reset --hard!
git reflog                                  # finds lost SHA (~30–90 days!)
git switch -c recovered <lost-sha>

# Binary-search which commit broke production!
git bisect start && git bisect bad HEAD && git bisect good v1.9.0
# Test each checkout -> git bisect good/bad -> finds exact culprit in log2(N) steps!
git bisect reset
```

---

## 5. Conflicts, Tags, `.gitignore` & Secret Purge
- **Merge Conflicts:** `<<<<<<< HEAD` (your current branch) · `=======` · `>>>>>>> branch` (incoming). Edit to keep exact right code, remove markers, `git add`, `git commit` (or `git rebase --continue`). Abort anytime via `git merge --abort` / `git rebase --abort`.
- **Annotated Tags (`git tag -a v1.2.0 -m "msg"`):** Stored as real immutable objects (with tagger + date + optional GPG/SSH sig) — **use for releases!**
- **Tracked file added to `.gitignore` still tracks!** Remove from index only: **`git rm --cached .env`**.
- **Leaked Secret Rule:** **Rotate the secret FIRST** (assume compromised within seconds!), *then* scrub history with **`git-filter-repo`** (never just `git rm` in a new commit!).
- **SSH Commit Signing & Pre-Commit Security Guardrails:**
  ```bash
  # Sign every commit with your existing ed25519 SSH key (zero GPG setup pain!)
  git config --global gpg.format ssh
  git config --global user.signingkey ~/.ssh/id_ed25519.pub
  git config --global commit.gpgsign true

  # Block accidental secret commits locally with gitleaks before git push
  gitleaks protect --staged --redact
  ```

---

## 6. Real-World Production Incident Playbooks

### Incident A — Bad Commit Landed on `main` and Triggered Broken Deploy
- **Symptom:** Prod returning `500` after PR `#412` merged into `main`.
- **Fix & Prevention:** Run **`git revert -m 1 <merge-sha>`** (adds a clean inverse commit, triggers CI/CD rollback cleanly without breaking teammates' histories!). Never `reset --hard` + force-push `main`.

### Incident B — Engineer Ran `git reset --hard` and "Lost" 2 Days of Unpushed Commits
- **Triage:** Run **`git reflog`** immediately (Git retains unreachable commits for ~30–90 days until `git gc`!).
- **Fix:** `git switch -c rescue-work HEAD@{3}` → all commits instantly restored!

---

## 7. Senior 5-YOE Interview Questions & Model Answers

1. **Q: `git revert` vs `git reset` on a shared branch — which do you use and why?**  
   - **A:** Always **`git revert`** on shared branches like `main`. `revert` creates a **new inverse commit** preserving history so teammates' clones and CI/CD stay aligned; `reset` rewrites commit history and breaks everyone who already pulled (plus loses audit trail). Reserve `reset --soft/--mixed` strictly for unpushed local cleanup.

2. **Q: Why prefer `git push --force-with-lease` over `git push --force` after rebasing?**  
   - **A:** `--force` blindly overwrites the remote branch, silently deleting any commits a colleague pushed while you worked. `--force-with-lease` checks that the remote ref still matches what you last fetched — aborting safely if someone else updated it first.

3. **Q: How do you recover commits "lost" after `git reset --hard` or deleting a branch?**  
   - **A:** **`git reflog`** logs every local `HEAD` movement for ~30–90 days. Locate the lost commit SHA in `reflog` and run `git switch -c recovered <sha>` (or `git cherry-pick <sha>`). Only **uncommitted** edits that were never added/committed are truly lost.

4. **Q: Explain `git bisect` and how fast it finds a regression across 1,000 commits.**  
   - **A:** `git bisect` performs a **binary search** between a known `good` and `bad` commit, halving the search space each step. Across 1,024 commits, it finds the exact breaking commit in just **$\log_2(1024) = 10$ tests** — and `git bisect run ./test.sh` automates the entire search!

5. **Q: You added `.env` to `.gitignore`, yet `git status` still shows changes in `.env`. Why?**  
   - **A:** `.gitignore` only ignores **untracked** files. Because `.env` was already committed earlier, Git continues tracking it. Fix by running **`git rm --cached .env`** (removes from Git index while keeping the file on disk), commit, and **rotate any exposed secrets immediately**.

6. **Q: Compare Trunk-Based Development vs. Git Flow — why do high-performing DevOps/DORA teams prefer Trunk-Based?**  
   - **A:** Git Flow maintains long-lived `develop` and `release/*` branches that accumulate painful merge conflicts and slow down lead time for changes. Trunk-Based Development merges small, tested PRs (`<1–2` days old) continuously into `main` behind feature flags, maximizing DORA Deployment Frequency while shrinking blast radius and MTTR.

7. **Q: How does Git store snapshots internally (Blob / Tree / Commit), and why is creating a branch instantaneous?**  
   - **A:** Git stores file contents as compressed **blob** objects, directories as **tree** objects mapping filenames to blob/tree SHAs, and **commit** objects pointing to a root tree + parent SHA(s) + metadata. A branch is literally a **41-byte file** under `.git/refs/heads/` storing a single commit SHA, so branching is $O(1)$ regardless of repository size.
