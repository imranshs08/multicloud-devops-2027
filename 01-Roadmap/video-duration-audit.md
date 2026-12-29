# Full 35-Topic YouTube Audit — Live Durations, Link Health & Overlaps

> **Audited:** `2026-12-30` · **Total Links:** `127` (`111` videos + `13` playlists + `3` web sandboxes)
> **Broken YouTube Links:** **`0 / 124`** (100% live `OK`!) · **Overlaps Flagged:** `23` in-topic video-in-playlist duplicates (`11` Networking + `12` Linux)
> **Exact Direct Videos Total:** **`118h 49m`** at `1.0×` (**`79h 12m`** at `1.5×`) · **All 13 Playlists Total:** `255h 37m` *(watch selectively, never linearly!)*

## Key Findings & Watch Strategy
- **Zero broken YouTube links:** Every video (`111/111`) and playlist (`13/13`) returned live `OK`. Two web sandboxes (`killercoda.com`, `developers.redhat.com/developer-sandbox`) return HTTP `403` only to automated scripts (normal bot protection — open fine in a browser); `learngitbranching.js.org` returned `200 OK`.
- **23 duplicate watches caught & labeled:** `11` Networking cards (`2h 23m`) are inside Messer N10-009 (corrected **20 → 24 of 87**), and `12` Linux cards (`4h 38m`) are inside Learn Linux TV's 87-video Crash Course (`26h 37m`).
- **5 huge courses to chapter-skim (never watch cover-to-cover):**
  1. **AWS** `freeCodeCamp SAA-C03` = **`50h 29m`** *(lookup weak services only; use Veeramalla `25h 10m` primary)*
  2. **Azure** all 3 playlists = **`87h 25m`** *(pick ONE primary: Master Class `23h 47m` OR Zero to Hero `21h 44m` + AZ-104 `41h 54m` for weak spots)*
  3. **Kubernetes** `Veeramalla DevOps Zero to Hero` = **`37h 43m`** *(K8s days only; core Nana + etcd = `3h 44m`)*
  4. **RAG** `freeCodeCamp RAG` = **`7h 38m`** · **Flask** `freeCodeCamp Flask` = **`6h 21m`** *(skip UI/ORM fluff)*
  5. **Python** `Veeramalla Python for DevOps` = **`23h 06m`** *(skip non-DevOps topics to protect lab time in `36h`)*

## All 35 Topics — Verified Watch Time vs. Budget

| Topic | Budget | Direct Videos (1.0×) | 1.5× Speed | Playlists | Overlaps | Guidance |
|-------|--------|----------------------|------------|-----------|----------|----------|
| [hardware](../detail.html?topic=hardware) | 4h | 10 · 1h 24m | 56:31 | 63v · 10h 10m | 0 | 11/63 A+ (1h 52m) + 10 direct = **3h 17m total** (17m 26s left) |
| [networking](../detail.html?topic=networking) | 16h | 16 · 3h 40m | 2h 26m | 87v · 12h 54m; 9v · 2h 02m | 11 in playlist | 24/87 N10-009 (4h 52m) + 5 unique = **6h 09m** (8h 12m w/ NC) |
| [linux](../detail.html?topic=linux) | 42h | 21 · 12h 45m | 8h 30m | 87v · 26h 36m | 12 in playlist | 12 cards inside Crash Course; don't double-watch! |
| [bash](../detail.html?topic=bash) | 12h | 2 · 3h 12m | 2h 08m | — | 0 | Fits comfortably inside budget |
| [git](../detail.html?topic=git) | 10h* | 1 · 22:14 | 14:49 | 11v · 16:07 | 0 | Bite-size 11v playlist is only 16:07 total! |
| [github](../detail.html?topic=github) | 10h* | 1 · 7:43 | 5:09 | — | 0 | Fits comfortably inside budget |
| [azure](../detail.html?topic=azure) | 100h | — | — | 13v · 23h 47m; 30v · 41h 54m; 30v · 21h 43m | 0 | Pick 1 primary playlist (~22–24h); don't watch all 87h! |
| [docker](../detail.html?topic=docker) | 22h | 2 · 3h 17m | 2h 11m | — | 0 | Fits comfortably inside budget |
| [kubernetes](../detail.html?topic=kubernetes) | 106h | 2 · 3h 43m | 2h 29m | 59v · 37h 43m | 0 | Nana + etcd = 3h 44m; K8s days only from 37h 43m playlist |
| [aws](../detail.html?topic=aws) | 100h | 2 · 50h 36m | 33h 44m | 40v · 25h 10m | 0 | Use Veeramalla 25h 10m; SAA-C03 (50h 29m) lookup only |
| [db-ops](../detail.html?topic=db-ops) | 20h | 3 · 28:02 | 18:41 | — | 0 | Fits comfortably inside budget |
| [nginx](../detail.html?topic=nginx) | 8h | 2 · 2h 37m | 1h 45m | — | 0 | Fits comfortably inside budget |
| [gitlab](../detail.html?topic=gitlab) | 14h | 3 · 1h 40m | 1h 07m | — | 0 | Fits comfortably inside budget |
| [maven](../detail.html?topic=maven) | 6h | 2 · 33:10 | 22:07 | — | 0 | Fits comfortably inside budget |
| [terraform](../detail.html?topic=terraform) | 40h | 1 · 11:04 | 7:23 | 13v · 14h 30m | 0 | Fits comfortably inside budget |
| [jenkins](../detail.html?topic=jenkins) | 14h | 2 · 1h 17m | 51:28 | — | 0 | Fits comfortably inside budget |
| [trivy](../detail.html?topic=trivy) | 8h | 2 · 16:44 | 11:09 | — | 0 | Fits comfortably inside budget |
| [github-actions](../detail.html?topic=github-actions) | 16h | 3 · 44:56 | 29:57 | — | 0 | Fits comfortably inside budget |
| [ansible](../detail.html?topic=ansible) | 22h | 1 · 55:51 | 37:14 | 16v · 15h 40m | 0 | Pick Geerling (15h 40m) OR Veeramalla (55:51) |
| [sonarqube](../detail.html?topic=sonarqube) | 10h | 2 · 36:34 | 24:23 | — | 0 | Fits comfortably inside budget |
| [vault](../detail.html?topic=vault) | 24h | 2 · 1h 21m | 54:00 | — | 0 | Fits comfortably inside budget |
| [helm](../detail.html?topic=helm) | 18h | 3 · 40:45 | 27:10 | — | 0 | Fits comfortably inside budget |
| [argocd](../detail.html?topic=argocd) | 22h | 3 · 1h 43m | 1h 08m | — | 0 | Fits comfortably inside budget |
| [python](../detail.html?topic=python) | 36h | 1 · 10:12 | 6:48 | 19v · 23h 06m | 0 | Chapter-skip non-DevOps videos to save lab time |
| [flask](../detail.html?topic=flask) | 12h | 2 · 6h 27m | 4h 18m | — | 0 | Skip Jinja/ORM/login sections inside 6h 21m video |
| [prometheus](../detail.html?topic=prometheus) | 16h | 2 · 32:38 | 21:45 | — | 0 | Fits comfortably inside budget |
| [grafana](../detail.html?topic=grafana) | 14h | 2 · 16:59 | 11:19 | — | 0 | Fits comfortably inside budget |
| [opentelemetry](../detail.html?topic=opentelemetry) | 14h* | 2 · 48:20 | 32:13 | — | 0 | Fits comfortably inside budget |
| [jaeger](../detail.html?topic=jaeger) | 14h* | 2 · 52:51 | 35:14 | — | 0 | Fits comfortably inside budget |
| [rag](../detail.html?topic=rag) | 40h* | 3 · 10h 23m | 6h 55m | — | 0 | FreeCodeCamp RAG 7h 38m + MCP 2h 19m + Sec 25:11 |
| [huggingface](../detail.html?topic=huggingface) | 40h* | 2 · 16:29 | 10:59 | — | 0 | Fits comfortably inside budget |
| [claude](../detail.html?topic=claude) | 40h* | 2 · 41:49 | 27:53 | — | 0 | Fits comfortably inside budget |
| [gemini](../detail.html?topic=gemini) | 40h* | 2 · 5:23 | 3:35 | — | 0 | Fits comfortably inside budget |
| [streamlit](../detail.html?topic=streamlit) | 40h* | 2 · 1h 20m | 53:51 | — | 0 | Fits comfortably inside budget |
| [openshift](../detail.html?topic=openshift) | 100h | 3 · 4h 36m | 3h 04m | — | 0 | 4h 37m total + Red Hat Developer Sandbox |

*Budget cells marked `*` are shared across sub-topics (e.g., Git+GitHub = 10h, OTel+Jaeger = 14h, GenAI/RAG/HF/Claude/Gemini/Streamlit = 40h).*

## Non-YouTube Interactive Resources
| URL | Check Result |
|-----|--------------|
| https://learngitbranching.js.org/ | `200 OK` |
| https://killercoda.com/ | HTTP `403` to script (normal bot protection; works in browser) |
| https://developers.redhat.com/developer-sandbox | HTTP `403` to script (normal bot protection; works in browser) |
